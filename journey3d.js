(() => {
  const canvas = document.getElementById("journey-3d-canvas");
  const cutscene = document.getElementById("journey-cutscene");
  const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
  const frameInterval = 1000 / 30;
  const roadTrackLength = 138;

  if (canvas === null || cutscene === null) {
    return;
  }

  let gl;
  try {
    gl = canvas.getContext("webgl", {
      alpha: true,
      antialias: true,
      powerPreference: "low-power",
      preserveDrawingBuffer: false,
    });
  } catch (error) {
    console.error("Could not initialize the 3D cutscene renderer.", error);
    return;
  }

  if (gl === null) {
    console.warn("WebGL is unavailable; using the CSS cutscene fallback.");
    return;
  }

  const vertexShaderSource = `
    attribute vec3 aPosition;
    attribute vec3 aNormal;
    attribute vec3 aColor;
    uniform mat4 uModel;
    uniform mat4 uView;
    uniform mat4 uProjection;
    uniform mat3 uNormalMatrix;
    uniform vec3 uColor;
    uniform vec3 uCamera;
    varying vec3 vNormal;
    varying vec3 vWorldPosition;
    varying vec3 vColor;

    void main() {
      vec4 worldPosition = uModel * vec4(aPosition, 1.0);
      vWorldPosition = worldPosition.xyz;
      vNormal = normalize(uNormalMatrix * aNormal);
      vColor = aColor * uColor;
      gl_Position = uProjection * uView * worldPosition;
    }
  `;

  const fragmentShaderSource = `
    precision highp float;
    uniform vec3 uLightDirection;
    uniform vec3 uCamera;
    uniform vec3 uFogColor;
    uniform float uAlpha;
    uniform float uEmission;
    uniform float uMetalness;
    uniform float uRoughness;
    uniform float uClearcoat;
    uniform float uClearcoatRoughness;
    uniform float uEnvironmentIntensity;
    varying vec3 vNormal;
    varying vec3 vWorldPosition;
    varying vec3 vColor;

    void main() {
      vec3 normal = normalize(vNormal);
      vec3 lightDirection = normalize(uLightDirection);
      vec3 viewDirection = normalize(uCamera - vWorldPosition);
      float diffuse = max(dot(normal, lightDirection), 0.0);
      float wrapLight = max((dot(normal, lightDirection) + 0.28) / 1.28, 0.0);
      vec3 halfDirection = normalize(lightDirection + viewDirection);
      float roughness = clamp(uRoughness, 0.045, 1.0);
      float specularPower = mix(112.0, 5.0, roughness);
      float specular = pow(max(dot(normal, halfDirection), 0.0), specularPower) * (0.2 + (1.0 - roughness) * 0.34);
      vec3 ambient = mix(vec3(0.24, 0.29, 0.36), vec3(0.56, 0.43, 0.29), max(normal.y, 0.0));
      vec3 baseColor = vColor;
      vec3 f0 = mix(vec3(0.045), baseColor, clamp(uMetalness, 0.0, 1.0));
      vec3 litColor = baseColor * (ambient + diffuse * 0.56 + wrapLight * 0.1) * (1.0 - uMetalness * 0.7);
      vec3 reflectedDirection = reflect(-viewDirection, normal);
      float skyBlend = smoothstep(-0.28, 0.78, reflectedDirection.y);
      vec3 environmentColor = mix(vec3(0.12, 0.1, 0.085), vec3(0.9, 0.78, 0.62), skyBlend);
      litColor += environmentColor * f0 * uEnvironmentIntensity * (0.26 + 0.74 * pow(1.0 - max(dot(normal, viewDirection), 0.0), 4.0));
      litColor += f0 * specular;
      float coatPower = mix(128.0, 12.0, clamp(uClearcoatRoughness, 0.04, 1.0));
      float coat = pow(max(dot(normal, halfDirection), 0.0), coatPower) * uClearcoat;
      litColor += vec3(0.92, 0.96, 1.0) * coat * (0.2 + uEnvironmentIntensity * 0.16);
      float rim = pow(1.0 - max(dot(normal, viewDirection), 0.0), 3.0);
      litColor += vColor * uEmission;
      litColor += vec3(1.0, 0.57, 0.31) * rim * 0.11;
      litColor = (litColor * (2.51 * litColor + 0.03)) / (litColor * (2.43 * litColor + 0.59) + 0.14);
      float distanceToCamera = length(uCamera - vWorldPosition);
      float fog = smoothstep(24.0, 74.0, distanceToCamera) * 0.74;
      litColor = mix(litColor, uFogColor, fog);
      gl_FragColor = vec4(litColor, uAlpha);
    }
  `;

  function compileShader(type, source) {
    const shader = gl.createShader(type);
    if (shader === null) {
      throw new Error("WebGL could not allocate a shader.");
    }
    gl.shaderSource(shader, source);
    gl.compileShader(shader);
    if (!gl.getShaderParameter(shader, gl.COMPILE_STATUS)) {
      const message = gl.getShaderInfoLog(shader) || "Unknown shader compilation error.";
      gl.deleteShader(shader);
      throw new Error(message);
    }
    return shader;
  }

  function createProgram() {
    const program = gl.createProgram();
    if (program === null) {
      throw new Error("WebGL could not allocate a shader program.");
    }
    const vertexShader = compileShader(gl.VERTEX_SHADER, vertexShaderSource);
    const fragmentShader = compileShader(gl.FRAGMENT_SHADER, fragmentShaderSource);
    gl.attachShader(program, vertexShader);
    gl.attachShader(program, fragmentShader);
    gl.linkProgram(program);
    gl.deleteShader(vertexShader);
    gl.deleteShader(fragmentShader);
    if (!gl.getProgramParameter(program, gl.LINK_STATUS)) {
      const message = gl.getProgramInfoLog(program) || "Unknown shader link error.";
      gl.deleteProgram(program);
      throw new Error(message);
    }
    return program;
  }

  function normalize(vector) {
    const length = Math.hypot(vector[0], vector[1], vector[2]) || 1;
    return [vector[0] / length, vector[1] / length, vector[2] / length];
  }

  function boxGeometry() {
    const positions = [];
    const normals = [];
    const indices = [];
    const faces = [
      { normal: [0, 0, 1], points: [[-0.5, -0.5, 0.5], [0.5, -0.5, 0.5], [0.5, 0.5, 0.5], [-0.5, 0.5, 0.5]] },
      { normal: [0, 0, -1], points: [[0.5, -0.5, -0.5], [-0.5, -0.5, -0.5], [-0.5, 0.5, -0.5], [0.5, 0.5, -0.5]] },
      { normal: [1, 0, 0], points: [[0.5, -0.5, 0.5], [0.5, -0.5, -0.5], [0.5, 0.5, -0.5], [0.5, 0.5, 0.5]] },
      { normal: [-1, 0, 0], points: [[-0.5, -0.5, -0.5], [-0.5, -0.5, 0.5], [-0.5, 0.5, 0.5], [-0.5, 0.5, -0.5]] },
      { normal: [0, 1, 0], points: [[-0.5, 0.5, 0.5], [0.5, 0.5, 0.5], [0.5, 0.5, -0.5], [-0.5, 0.5, -0.5]] },
      { normal: [0, -1, 0], points: [[-0.5, -0.5, -0.5], [0.5, -0.5, -0.5], [0.5, -0.5, 0.5], [-0.5, -0.5, 0.5]] },
    ];

    faces.forEach((face) => {
      const offset = positions.length / 3;
      face.points.forEach((point) => {
        positions.push(point[0], point[1], point[2]);
        normals.push(face.normal[0], face.normal[1], face.normal[2]);
      });
      indices.push(offset, offset + 1, offset + 2, offset, offset + 2, offset + 3);
    });

    return { positions, normals, indices };
  }

  function roundedBoxGeometry(segments = 4, radius = 0.12) {
    const positions = [];
    const normals = [];
    const indices = [];
    const faces = [
      [[-0.5, -0.5, 0.5], [0.5, -0.5, 0.5], [0.5, 0.5, 0.5], [-0.5, 0.5, 0.5]],
      [[0.5, -0.5, -0.5], [-0.5, -0.5, -0.5], [-0.5, 0.5, -0.5], [0.5, 0.5, -0.5]],
      [[0.5, -0.5, 0.5], [0.5, -0.5, -0.5], [0.5, 0.5, -0.5], [0.5, 0.5, 0.5]],
      [[-0.5, -0.5, -0.5], [-0.5, -0.5, 0.5], [-0.5, 0.5, 0.5], [-0.5, 0.5, -0.5]],
      [[-0.5, 0.5, 0.5], [0.5, 0.5, 0.5], [0.5, 0.5, -0.5], [-0.5, 0.5, -0.5]],
      [[-0.5, -0.5, -0.5], [0.5, -0.5, -0.5], [0.5, -0.5, 0.5], [-0.5, -0.5, 0.5]],
    ];

    faces.forEach((face) => {
      const offset = positions.length / 3;
      for (let row = 0; row <= segments; row += 1) {
        const v = row / segments;
        for (let column = 0; column <= segments; column += 1) {
          const u = column / segments;
          const point = [0, 1, 2].map((axis) => (
            face[0][axis] * (1 - u) * (1 - v)
            + face[1][axis] * u * (1 - v)
            + face[2][axis] * u * v
            + face[3][axis] * (1 - u) * v
          ));
          const inner = point.map((value) => Math.max(-0.5 + radius, Math.min(0.5 - radius, value)));
          const normal = normalize(point.map((value, axis) => value - inner[axis]));
          positions.push(...inner.map((value, axis) => value + normal[axis] * radius));
          normals.push(...normal);
        }
      }

      for (let row = 0; row < segments; row += 1) {
        for (let column = 0; column < segments; column += 1) {
          const first = offset + row * (segments + 1) + column;
          const nextRow = first + segments + 1;
          indices.push(first, nextRow, first + 1, nextRow, nextRow + 1, first + 1);
        }
      }
    });

    return { positions, normals, indices };
  }

  function sphereGeometry(segments = 14, rings = 10) {
    const positions = [];
    const normals = [];
    const indices = [];

    for (let ring = 0; ring <= rings; ring += 1) {
      const v = ring / rings;
      const phi = v * Math.PI;
      for (let segment = 0; segment <= segments; segment += 1) {
        const u = segment / segments;
        const theta = u * Math.PI * 2;
        const point = [
          -Math.cos(theta) * Math.sin(phi),
          Math.cos(phi),
          Math.sin(theta) * Math.sin(phi),
        ];
        positions.push(point[0], point[1], point[2]);
        normals.push(point[0], point[1], point[2]);
      }
    }

    for (let ring = 0; ring < rings; ring += 1) {
      for (let segment = 0; segment < segments; segment += 1) {
        const first = ring * (segments + 1) + segment;
        const second = first + segments + 1;
        indices.push(first, second, first + 1, second, second + 1, first + 1);
      }
    }

    return { positions, normals, indices };
  }

  function coneGeometry(segments = 18, topRadius = 0.35, bottomRadius = 0.5) {
    const positions = [];
    const normals = [];
    const indices = [];

    for (let segment = 0; segment <= segments; segment += 1) {
      const angle = (segment / segments) * Math.PI * 2;
      const cosine = Math.cos(angle);
      const sine = Math.sin(angle);
      const slope = normalize([cosine, bottomRadius - topRadius, sine]);
      positions.push(cosine * bottomRadius, -0.5, sine * bottomRadius);
      normals.push(slope[0], slope[1], slope[2]);
      positions.push(cosine * topRadius, 0.5, sine * topRadius);
      normals.push(slope[0], slope[1], slope[2]);
    }

    for (let segment = 0; segment < segments; segment += 1) {
      const first = segment * 2;
      indices.push(first, first + 1, first + 2, first + 1, first + 3, first + 2);
    }

    const bottomCenter = positions.length / 3;
    positions.push(0, -0.5, 0);
    normals.push(0, -1, 0);
    const topCenter = positions.length / 3;
    positions.push(0, 0.5, 0);
    normals.push(0, 1, 0);
    for (let segment = 0; segment < segments; segment += 1) {
      const first = segment * 2;
      indices.push(bottomCenter, first + 2, first);
      indices.push(topCenter, first + 1, first + 3);
    }

    return { positions, normals, indices };
  }

  function robeGeometry(segments = 32) {
    const profile = [
      [-0.5, 0.45], [-0.42, 0.49], [-0.28, 0.45], [-0.08, 0.39],
      [0.14, 0.34], [0.32, 0.29], [0.45, 0.25], [0.5, 0.23],
    ];
    const positions = [];
    const normals = [];
    const indices = [];

    profile.forEach(([y, radius], ring) => {
      const previous = profile[Math.max(0, ring - 1)];
      const next = profile[Math.min(profile.length - 1, ring + 1)];
      const radiusSlope = (next[1] - previous[1]) / Math.max(next[0] - previous[0], 0.001);
      for (let segment = 0; segment <= segments; segment += 1) {
        const angle = (segment / segments) * Math.PI * 2;
        const cosine = Math.cos(angle);
        const sine = Math.sin(angle);
        const normal = normalize([cosine, -radiusSlope, sine]);
        positions.push(cosine * radius, y, sine * radius);
        normals.push(...normal);
      }
    });

    for (let ring = 0; ring < profile.length - 1; ring += 1) {
      for (let segment = 0; segment < segments; segment += 1) {
        const lower = ring * (segments + 1) + segment;
        const upper = lower + segments + 1;
        indices.push(lower, upper, lower + 1, upper, upper + 1, lower + 1);
      }
    }

    return { positions, normals, indices };
  }

  function torusGeometry(majorRadius = 0.34, tubeRadius = 0.035, segments = 24, sides = 8) {
    const positions = [];
    const normals = [];
    const indices = [];

    for (let segment = 0; segment <= segments; segment += 1) {
      const angle = (segment / segments) * Math.PI * 2;
      const cosine = Math.cos(angle);
      const sine = Math.sin(angle);
      for (let side = 0; side <= sides; side += 1) {
        const tubeAngle = (side / sides) * Math.PI * 2;
        const tubeCosine = Math.cos(tubeAngle);
        const tubeSine = Math.sin(tubeAngle);
        const ringRadius = majorRadius + tubeRadius * tubeCosine;
        positions.push(ringRadius * cosine, tubeRadius * tubeSine, ringRadius * sine);
        normals.push(tubeCosine * cosine, tubeSine, tubeCosine * sine);
      }
    }

    for (let segment = 0; segment < segments; segment += 1) {
      for (let side = 0; side < sides; side += 1) {
        const first = segment * (sides + 1) + side;
        const next = first + sides + 1;
        indices.push(first, next, first + 1, next, next + 1, first + 1);
      }
    }

    return { positions, normals, indices };
  }

  function latheGeometry(profile, segments = 96, treaded = false) {
    const positions = [];
    const normals = [];
    const indices = [];
    const ringSize = segments + 1;
    profile.forEach(([radius, y], ring) => {
      const previous = profile[Math.max(0, ring - 1)];
      const next = profile[Math.min(profile.length - 1, ring + 1)];
      const radiusSlope = (next[0] - previous[0]) / Math.max(next[1] - previous[1], 0.001);
      for (let segment = 0; segment <= segments; segment += 1) {
        const angle = (segment / segments) * Math.PI * 2;
        const groove = treaded && Math.abs(y) < 0.095
          ? 0.007 * (0.5 + 0.5 * Math.cos(angle * 24))
          : 0;
        const treadRadius = radius - groove;
        const normal = normalize([Math.cos(angle), -radiusSlope, Math.sin(angle)]);
        positions.push(Math.cos(angle) * treadRadius, y, Math.sin(angle) * treadRadius);
        normals.push(...normal);
      }
    });
    for (let ring = 0; ring < profile.length - 1; ring += 1) {
      for (let segment = 0; segment < segments; segment += 1) {
        const a = ring * ringSize + segment;
        const b = a + 1;
        const c = a + ringSize;
        const d = c + 1;
        indices.push(a, b, c, b, d, c);
      }
    }
    const firstCenter = positions.length / 3;
    positions.push(0, profile[0][1], 0);
    normals.push(0, -1, 0);
    const lastCenter = positions.length / 3;
    positions.push(0, profile[profile.length - 1][1], 0);
    normals.push(0, 1, 0);
    const lastRing = (profile.length - 1) * ringSize;
    for (let segment = 0; segment < segments; segment += 1) {
      indices.push(firstCenter, segment + 1, segment);
      indices.push(lastCenter, lastRing + segment, lastRing + segment + 1);
    }
    return { positions, normals, indices };
  }

  function radialShadowGeometry(segments = 64, rings = 8) {
    const positions = [0, 0, 0];
    const normals = [0, 1, 0];
    const colors = [0.28, 0.25, 0.22];
    const indices = [];
    for (let ring = 1; ring <= rings; ring += 1) {
      const radius = ring / rings;
      const fade = (1 - radius) * (1 - radius);
      for (let segment = 0; segment <= segments; segment += 1) {
        const angle = segment / segments * Math.PI * 2;
        positions.push(Math.cos(angle) * radius, 0, Math.sin(angle) * radius);
        normals.push(0, 1, 0);
        colors.push(0.12 + fade * 0.72, 0.1 + fade * 0.68, 0.09 + fade * 0.62);
      }
    }
    for (let segment = 0; segment < segments; segment += 1) {
      indices.push(0, 1 + segment, 2 + segment);
    }
    for (let ring = 1; ring < rings; ring += 1) {
      const innerStart = 1 + (ring - 1) * (segments + 1);
      const outerStart = innerStart + segments + 1;
      for (let segment = 0; segment < segments; segment += 1) {
        const a = innerStart + segment;
        const b = outerStart + segment;
        indices.push(a, b, a + 1, a + 1, b, b + 1);
      }
    }
    return { positions, normals, colors, indices };
  }

  function sculptedSuvBodyGeometry() {
    const sections = [
      [-2.38, 0.38, 0.82, 1.43, 0.9, 0.76],
      [-2.18, 0.37, 0.91, 1.62, 1.0, 0.84],
      [-1.7, 0.36, 1.01, 1.84, 1.08, 0.87],
      [-1.16, 0.36, 1.06, 1.91, 1.1, 0.86],
      [-0.55, 0.36, 1.09, 1.91, 1.1, 0.82],
      [0.05, 0.36, 1.12, 1.82, 1.11, 0.78],
      [0.48, 0.36, 1.15, 1.55, 1.1, 0.76],
      [0.94, 0.36, 1.14, 1.24, 1.08, 0.82],
      [1.42, 0.37, 1.08, 1.12, 1.03, 0.9],
      [1.9, 0.38, 0.99, 1.08, 0.96, 0.85],
      [2.24, 0.39, 0.9, 1.04, 0.87, 0.74],
      [2.38, 0.4, 0.83, 1.0, 0.78, 0.68],
    ];
    const perimeter = 10;
    const positions = [];
    const indices = [];
    sections.forEach(([z, bottom, shoulder, roof, bodyWidth, roofWidth]) => {
      const points = [
        [-bodyWidth * 0.88, bottom], [bodyWidth * 0.88, bottom],
        [bodyWidth, shoulder - 0.14], [bodyWidth * 0.97, shoulder],
        [roofWidth * 1.08, shoulder + 0.12], [roofWidth, roof - 0.055],
        [roofWidth * 0.76, roof], [-roofWidth * 0.76, roof],
        [-roofWidth, roof - 0.055], [-roofWidth * 1.08, shoulder + 0.12],
      ];
      points.forEach(([x, y]) => positions.push(x, y, z));
    });
    for (let section = 0; section < sections.length - 1; section += 1) {
      for (let edge = 0; edge < perimeter; edge += 1) {
        const nextEdge = (edge + 1) % perimeter;
        const a = section * perimeter + edge;
        const b = section * perimeter + nextEdge;
        const c = (section + 1) * perimeter + edge;
        const d = (section + 1) * perimeter + nextEdge;
        indices.push(a, b, c, b, d, c);
      }
    }
    const cap = (section, reverse) => {
      const center = positions.length / 3;
      const z = sections[section][0];
      const roof = sections[section][3];
      positions.push(0, (sections[section][1] + roof) * 0.5, z);
      const ring = section * perimeter;
      for (let edge = 0; edge < perimeter; edge += 1) {
        const nextEdge = (edge + 1) % perimeter;
        if (reverse) indices.push(center, ring + nextEdge, ring + edge);
        else indices.push(center, ring + edge, ring + nextEdge);
      }
    };
    cap(0, true);
    cap(sections.length - 1, false);

    const normals = new Array(positions.length).fill(0);
    for (let index = 0; index < indices.length; index += 3) {
      const ia = indices[index] * 3;
      const ib = indices[index + 1] * 3;
      const ic = indices[index + 2] * 3;
      const ab = [positions[ib] - positions[ia], positions[ib + 1] - positions[ia + 1], positions[ib + 2] - positions[ia + 2]];
      const ac = [positions[ic] - positions[ia], positions[ic + 1] - positions[ia + 1], positions[ic + 2] - positions[ia + 2]];
      const face = [
        ab[1] * ac[2] - ab[2] * ac[1],
        ab[2] * ac[0] - ab[0] * ac[2],
        ab[0] * ac[1] - ab[1] * ac[0],
      ];
      [ia, ib, ic].forEach((vertex) => {
        normals[vertex] += face[0];
        normals[vertex + 1] += face[1];
        normals[vertex + 2] += face[2];
      });
    }
    for (let vertex = 0; vertex < normals.length; vertex += 3) {
      const normal = normalize([normals[vertex], normals[vertex + 1], normals[vertex + 2]]);
      normals[vertex] = normal[0];
      normals[vertex + 1] = normal[1];
      normals[vertex + 2] = normal[2];
    }
    return { positions, normals, indices };
  }

  function palmCrownGeometry() {
    const positions = [];
    const normals = [];
    const indices = [];
    const addTriangle = (a, b, c) => {
      const firstEdge = b.map((value, index) => value - a[index]);
      const secondEdge = c.map((value, index) => value - a[index]);
      const normal = normalize([
        firstEdge[1] * secondEdge[2] - firstEdge[2] * secondEdge[1],
        firstEdge[2] * secondEdge[0] - firstEdge[0] * secondEdge[2],
        firstEdge[0] * secondEdge[1] - firstEdge[1] * secondEdge[0],
      ]);
      const start = positions.length / 3;
      [a, b, c].forEach((point) => {
        positions.push(...point);
        normals.push(...normal);
      });
      indices.push(start, start + 1, start + 2);
    };

    for (let frond = 0; frond < 8; frond += 1) {
      const angle = (Math.PI * 2 * frond) / 8;
      const direction = [Math.cos(angle), Math.sin(angle)];
      const side = [-direction[1], direction[0]];
      const path = (t) => [
        direction[0] * t * 2.1,
        0.2 * Math.sin(t * Math.PI) - 0.55 * t * t,
        direction[1] * t * 2.1,
      ];

      for (let segment = 0; segment < 8; segment += 1) {
        const startT = segment / 8;
        const endT = (segment + 1) / 8;
        const start = path(startT);
        const end = path(endT);
        const startWidth = 0.025 + Math.sin(startT * Math.PI) * 0.045;
        const endWidth = 0.025 + Math.sin(endT * Math.PI) * 0.045;
        const startLeft = [start[0] + side[0] * startWidth, start[1], start[2] + side[1] * startWidth];
        const startRight = [start[0] - side[0] * startWidth, start[1], start[2] - side[1] * startWidth];
        const endLeft = [end[0] + side[0] * endWidth, end[1], end[2] + side[1] * endWidth];
        const endRight = [end[0] - side[0] * endWidth, end[1], end[2] - side[1] * endWidth];
        addTriangle(startLeft, endLeft, startRight);
        addTriangle(startRight, endLeft, endRight);
      }

      for (let leaflet = 1; leaflet <= 8; leaflet += 1) {
        const t = leaflet / 9;
        const base = path(0.12 + t * 0.72);
        const length = 0.42 * (1 - t * 0.24);
        for (const sign of [-1, 1]) {
          const lateralX = side[0] * sign;
          const lateralZ = side[1] * sign;
          const mid = [base[0] + lateralX * length, base[1] - 0.1, base[2] + lateralZ * length];
          const tip = [
            base[0] + lateralX * length * 0.38 + direction[0] * 0.17,
            base[1] - 0.22,
            base[2] + lateralZ * length * 0.38 + direction[1] * 0.17,
          ];
          addTriangle(base, mid, tip);
        }
      }
    }

    return { positions, normals, indices };
  }

  function terrainHeight(x, z) {
    const roadBlend = Math.max(0, Math.min(1, (Math.abs(x) - 3.2) / 8));
    const smoothBlend = roadBlend * roadBlend * (3 - 2 * roadBlend);
    const hills = 0.55
      + Math.sin(x * 0.13 + z * 0.08) * 1.15
      + Math.sin(x * 0.065 - z * 0.12) * 0.72
      + Math.sin(x * 0.23 + z * 0.045) * 0.25
      + Math.sin(x * 0.38 + z * 0.22) * 0.12
      + Math.sin(x * 0.67 - z * 0.25) * 0.07;
    return -0.25 * (1 - smoothBlend) + hills * smoothBlend;
  }

  function homeDuneHeight(x, z) {
    const distance = Math.max(0, Math.min(1, (-z - 7) / 20));
    const rolling = Math.sin(x * 0.11 + z * 0.045) * 1.25
      + Math.sin(x * 0.07 - z * 0.085) * 0.72
      + Math.sin(x * 0.31 + z * 0.16) * 0.14;
    const foreground = Math.max(0, Math.min(1, (z + 7) / 30));
    const ripples = Math.sin(x * 0.17 + z * 0.11) * 0.12
      + Math.sin(x * 0.31 - z * 0.14) * 0.06;
    return -0.05 + distance * (1.7 + rolling) + foreground * ripples;
  }

  function foundationHeight(x, z, halfWidth, halfDepth) {
    let highestPoint = homeDuneHeight(x, z);
    for (let row = 0; row <= 4; row += 1) {
      for (let column = 0; column <= 4; column += 1) {
        const sampleX = x - halfWidth + (2 * halfWidth * column) / 4;
        const sampleZ = z - halfDepth + (2 * halfDepth * row) / 4;
        highestPoint = Math.max(highestPoint, homeDuneHeight(sampleX, sampleZ));
      }
    }
    return highestPoint;
  }

  function addVillageHouse(list, boxMesh, x, z, scale, wallColor, trimColor, doorColor) {
    const width = 4.4 * scale;
    const height = 2.8 * scale;
    const depth = 3.8 * scale;
    const groundY = foundationHeight(x, z, width * 0.56, depth * 0.56);
    const front = z + depth * 0.5;
    const doorX = x - width * 0.23;
    const doorSpringY = groundY + 1.32 * scale;
    const towerX = x + width * 0.28;
    const towerZ = z - depth * 0.24;

    addBox(list, boxMesh, [0.57, 0.39, 0.25], [x, groundY + 0.13 * scale, z], [width * 1.06, 0.26 * scale, depth * 1.06]);
    addBox(list, boxMesh, wallColor, [x, groundY + height * 0.5, z], [width, height, depth]);
    addBox(list, boxMesh, trimColor, [x, groundY + height + 0.12 * scale, z], [width * 1.1, 0.28 * scale, depth * 1.1]);
    addBox(list, boxMesh, doorColor, [doorX, groundY + 0.68 * scale, front + 0.055], [0.58 * scale, 1.34 * scale, 0.07 * scale]);
    [-1, 1].forEach((side) => {
      addBox(list, boxMesh, trimColor, [doorX + side * 0.34 * scale, groundY + 0.68 * scale, front + 0.105], [0.1 * scale, 1.42 * scale, 0.1 * scale]);
    });
    addStoneArch(list, boxMesh, doorX, doorSpringY, front + 0.105, 0.37 * scale, trimColor, 6);
    addBox(list, boxMesh, trimColor, [doorX, groundY + 0.08 * scale, front + 0.22], [1.05 * scale, 0.16 * scale, 0.42 * scale]);
    [-1, 1].forEach((side) => {
      const window = addBox(
        list,
        boxMesh,
        [0.8, 0.6, 0.36],
        [x + side * width * 0.24, groundY + height * 0.62, front + 0.06],
        [0.48 * scale, 0.54 * scale, 0.07 * scale],
      );
      window.emission = 0.16;
      addBox(list, boxMesh, trimColor, [x + side * width * 0.24, groundY + height * 0.62, front + 0.105], [0.07 * scale, 0.6 * scale, 0.035 * scale]);
      addBox(list, boxMesh, trimColor, [x + side * width * 0.24, groundY + height * 0.62, front + 0.105], [0.54 * scale, 0.07 * scale, 0.035 * scale]);
      addBox(list, boxMesh, doorColor, [x + side * width * 0.24, groundY + height * 0.62, front + 0.108], [0.045 * scale, 0.52 * scale, 0.025 * scale]);
      addBox(list, boxMesh, doorColor, [x + side * width * 0.24, groundY + height * 0.62, front + 0.108], [0.45 * scale, 0.045 * scale, 0.025 * scale]);
    });
    for (let merlon = 0; merlon < 5; merlon += 1) {
      const merlonX = x - width * 0.42 + merlon * width * 0.21;
      addBox(list, boxMesh, trimColor, [merlonX, groundY + height + 0.31 * scale, front + 0.02], [0.24 * scale, 0.28 * scale, 0.2 * scale]);
    }
    addBox(list, boxMesh, wallColor, [towerX, groundY + height + 0.62 * scale, towerZ], [0.48 * scale, 0.9 * scale, 0.52 * scale]);
    addBox(list, boxMesh, trimColor, [towerX, groundY + height + 1.11 * scale, towerZ], [0.66 * scale, 0.14 * scale, 0.7 * scale]);
    [-1, 0, 1].forEach((slot) => {
      addBox(list, boxMesh, [0.28, 0.19, 0.13], [towerX + slot * 0.13 * scale, groundY + height + 0.63 * scale, towerZ + 0.27 * scale], [0.045 * scale, 0.34 * scale, 0.025 * scale]);
    });
  }

  function addDatePalm(list, meshes, x, z, height) {
    const groundY = homeDuneHeight(x, z);
    const crownY = groundY + height * 0.78;
    const trunkHeight = height * 0.86;
    addObject(list, meshes.cylinder, [0.48, 0.33, 0.2], [x, groundY + trunkHeight * 0.5 - 0.05, z], [0.18, trunkHeight, 0.18], [0, 0, -0.045]);
    for (let ring = 1; ring <= 5; ring += 1) {
      const y = groundY + height * (0.12 + ring * 0.13);
      const barkColor = ring % 2 === 0 ? [0.63, 0.43, 0.26] : [0.54, 0.36, 0.21];
      addObject(list, meshes.cylinder, barkColor, [x, y, z], [0.185, 0.026, 0.185]);
    }
    addObject(list, meshes.palmCrown, [0.24, 0.39, 0.19], [x, crownY + 0.12, z], [1, 1, 1]);
    for (let fruit = 0; fruit < 5; fruit += 1) {
      const angle = fruit * Math.PI * 0.4;
      addObject(
        list,
        meshes.sphere,
        [0.69, 0.31, 0.12],
        [x + Math.cos(angle) * 0.3, crownY - 0.24, z + Math.sin(angle) * 0.3],
        [0.13, 0.17, 0.13],
      );
    }
  }

  function addRoamingGoat(list, meshes, options) {
    const {
      x,
      z,
      scale,
      coatColor,
      patchColor,
      phase,
      rangeX,
      rangeZ,
    } = options;
    const parts = [];
    const legs = [];
    const part = (mesh, color, offset, size, rotation = [0, 0, 0]) => {
      const object = addObject(
        list,
        mesh,
        color,
        [x + offset[0] * scale, homeDuneHeight(x, z) + offset[1] * scale, z + offset[2] * scale],
        size.map((value) => value * scale),
        rotation,
      );
      parts.push({ object, offset, baseRotation: [...rotation] });
      return object;
    };

    const shadow = part(meshes.sphere, [0.12, 0.08, 0.055], [0, 0.018, 0], [0.64, 0.025, 1.05]);
    shadow.alpha = 0.2;
    shadow.baseAlpha = 0.2;
    part(meshes.sphere, coatColor, [0, 0.62, -0.02], [0.47, 0.43, 0.76]);
    part(meshes.sphere, patchColor, [-0.22, 0.69, -0.12], [0.035, 0.23, 0.36]);
    part(meshes.sphere, patchColor, [0.22, 0.69, -0.12], [0.035, 0.23, 0.36]);
    [-1, 1].forEach((side) => {
      [-1, 1].forEach((end) => {
        const leg = part(meshes.cylinder, [0.28, 0.2, 0.14], [side * 0.23, 0.25, end * 0.43], [0.085, 0.45, 0.085]);
        legs.push({ object: leg, phase: (end < 0 ? Math.PI : 0) + side * 0.55 });
        part(meshes.cylinder, [0.16, 0.12, 0.09], [side * 0.23, 0.055, end * 0.43 + 0.035], [0.1, 0.1, 0.11]);
      });
    });

    const headPartsStart = parts.length;
    part(meshes.sphere, coatColor, [0, 0.84, 0.42], [0.27, 0.38, 0.3]);
    part(meshes.sphere, coatColor, [0, 1.02, 0.61], [0.25, 0.28, 0.27]);
    part(meshes.sphere, [0.57, 0.38, 0.27], [0, 0.96, 0.81], [0.16, 0.13, 0.2]);
    part(meshes.sphere, [0.13, 0.09, 0.07], [0, 0.98, 0.95], [0.07, 0.045, 0.035]);
    [-1, 1].forEach((side) => {
      part(meshes.sphere, [0.96, 0.84, 0.64], [side * 0.108, 1.065, 0.82], [0.048, 0.04, 0.03]);
      part(meshes.sphere, [0.08, 0.055, 0.035], [side * 0.108, 1.065, 0.846], [0.022, 0.027, 0.018]);
      part(meshes.cone, coatColor, [side * 0.24, 1.02, 0.46], [0.1, 0.25, 0.09], [0, 0, side * 0.92]);
      part(meshes.cone, [0.24, 0.18, 0.13], [side * 0.085, 1.25, 0.53], [0.07, 0.22, 0.07], [0, 0, side * 0.22]);
    });
    part(meshes.sphere, coatColor, [0, 0.8, 0.58], [0.13, 0.16, 0.16]);
    const headParts = parts.slice(headPartsStart);
    const tail = part(meshes.cone, coatColor, [0, 0.84, -0.65], [0.085, 0.28, 0.085], [0.42, 0, 0]);

    return {
      update(now) {
        const time = now * 0.00022 + phase;
        const nextX = x + Math.sin(time) * rangeX;
        const nextZ = z + Math.sin(time * 0.72 + phase) * rangeZ;
        const directionX = Math.cos(time) * rangeX;
        const directionZ = Math.cos(time * 0.72 + phase) * rangeZ * 0.72;
        const facing = Math.atan2(directionX, directionZ);
        const groundY = homeDuneHeight(nextX, nextZ);
        const gait = now * 0.004 + phase;
        const bob = Math.abs(Math.sin(gait * 2)) * 0.035;
        const nibble = Math.max(0, Math.sin(now * 0.0007 + phase)) * 0.055;
        const cosFacing = Math.cos(facing);
        const sinFacing = Math.sin(facing);

        parts.forEach(({ object, offset, baseRotation }) => {
          const localX = offset[0] * scale;
          const localZ = offset[2] * scale;
          object.position[0] = nextX + localX * cosFacing + localZ * sinFacing;
          object.position[1] = groundY + (object === shadow ? 0.018 : offset[1] * scale + bob);
          object.position[2] = nextZ - localX * sinFacing + localZ * cosFacing;
          object.rotation[0] = baseRotation[0];
          object.rotation[1] = baseRotation[1] + facing;
          object.rotation[2] = baseRotation[2];
        });

        headParts.forEach(({ object, offset, baseRotation }) => {
          const headYaw = Math.sin(now * 0.00045 + phase) * 0.09;
          const headDip = nibble;
          const localX = (offset[0] * Math.cos(headYaw) + offset[2] * Math.sin(headYaw)) * scale;
          const localZ = (-offset[0] * Math.sin(headYaw) + offset[2] * Math.cos(headYaw)) * scale;
          object.position[0] = nextX + localX * cosFacing + localZ * sinFacing;
          object.position[1] = groundY + (offset[1] - headDip) * scale + bob;
          object.position[2] = nextZ - localX * sinFacing + localZ * cosFacing;
          object.rotation[1] = baseRotation[1] + facing + headYaw;
        });

        legs.forEach(({ object, phase: legPhase }) => {
          object.rotation[0] = Math.sin(gait + legPhase) * 0.26;
        });
        tail.rotation[2] = Math.sin(now * 0.006 + phase) * 0.22;
      },
    };
  }

  function addMarketStall(list, meshes, x, z) {
    const groundY = homeDuneHeight(x, z);
    addBox(list, meshes.box, [0.44, 0.27, 0.16], [x, groundY + 1.05, z], [1.7, 0.12, 0.62]);
    [-1.45, 1.45].forEach((side) => {
      addBox(list, meshes.box, [0.34, 0.23, 0.14], [x + side, groundY + 1.08, z], [0.09, 1.08, 0.09]);
      addBox(list, meshes.box, [0.35, 0.23, 0.14], [x + side, groundY + 2.18, z], [0.08, 0.08, 0.08]);
    });
    addBox(list, meshes.box, [0.63, 0.25, 0.18], [x, groundY + 2.13, z], [1.75, 0.14, 0.72]);
    for (let stripe = -2; stripe <= 2; stripe += 1) {
      addBox(
        list,
        meshes.box,
        stripe % 2 === 0 ? [0.63, 0.25, 0.18] : [0.87, 0.7, 0.42],
        [x + stripe * 0.56, groundY + 2.11, z + 0.04],
        [0.28, 0.16, 0.74],
      );
    }
    [-0.86, 0, 0.86].forEach((offset, index) => {
      const basketColor = index === 1 ? [0.68, 0.4, 0.17] : [0.48, 0.56, 0.24];
      addObject(list, meshes.sphere, basketColor, [x + offset, groundY + 1.28, z + 0.12], [0.33, 0.3, 0.33]);
      addBox(list, meshes.box, [0.73, 0.54, 0.3], [x + offset, groundY + 1.06, z + 0.12], [0.38, 0.07, 0.36]);
    });
  }

  function addVillageWell(list, meshes, x, z) {
    const groundY = homeDuneHeight(x, z);
    addObject(list, meshes.cylinder, [0.57, 0.4, 0.27], [x, groundY + 0.4, z], [0.9, 0.42, 0.9]);
    addObject(list, meshes.cylinder, [0.15, 0.11, 0.08], [x, groundY + 0.64, z], [0.62, 0.075, 0.62]);
    [-0.72, 0.72].forEach((side) => {
      addBox(list, meshes.box, [0.39, 0.28, 0.18], [x + side, groundY + 1.35, z], [0.1, 0.82, 0.11]);
    });
    addBox(list, meshes.box, [0.38, 0.27, 0.17], [x, groundY + 2.12, z], [0.9, 0.12, 0.12]);
    addObject(list, meshes.cylinder, [0.3, 0.2, 0.13], [x, groundY + 1.67, z], [0.08, 0.32, 0.08]);
  }

  function terrainGeometry(heightAt, minZ, maxZ, rows = 100) {
    const positions = [];
    const normals = [];
    const colors = [];
    const indices = [];
    const columns = 88;
    const minX = -58;
    const maxX = 58;
    const stepX = (maxX - minX) / columns;
    const stepZ = (maxZ - minZ) / rows;

    for (let row = 0; row <= rows; row += 1) {
      const z = minZ + row * stepZ;
      for (let column = 0; column <= columns; column += 1) {
        const x = minX + column * stepX;
        const y = heightAt(x, z);
        const slopeX = heightAt(x + 0.1, z) - heightAt(x - 0.1, z);
        const slopeZ = heightAt(x, z + 0.1) - heightAt(x, z - 0.1);
        const normal = normalize([-slopeX, 0.2, -slopeZ]);
        const shade = Math.max(0.72, Math.min(1.18,
          0.92 + y * 0.055
          + Math.sin(x * 0.35 + z * 0.18) * 0.045
          + Math.sin(x * 0.72 - z * 0.31) * 0.025
          + Math.sin(x * 0.095 + z * 0.24) * 0.03,
        ));
        positions.push(x, y, z);
        normals.push(normal[0], normal[1], normal[2]);
            colors.push(shade, shade * 0.87, shade * 0.72);
      }
    }

    for (let row = 0; row < rows; row += 1) {
      for (let column = 0; column < columns; column += 1) {
        const first = row * (columns + 1) + column;
        const nextRow = first + columns + 1;
        indices.push(first, nextRow, first + 1, nextRow, nextRow + 1, first + 1);
      }
    }

    return { positions, normals, colors, indices };
  }

  function lookAt(eye, target) {
    const zAxis = normalize([eye[0] - target[0], eye[1] - target[1], eye[2] - target[2]]);
    const xAxis = normalize([zAxis[2], 0, -zAxis[0]]);
    const yAxis = [
      zAxis[1] * xAxis[2] - zAxis[2] * xAxis[1],
      zAxis[2] * xAxis[0] - zAxis[0] * xAxis[2],
      zAxis[0] * xAxis[1] - zAxis[1] * xAxis[0],
    ];
    const matrix = new Float32Array(16);
    matrix[0] = xAxis[0];
    matrix[1] = yAxis[0];
    matrix[2] = zAxis[0];
    matrix[4] = xAxis[1];
    matrix[5] = yAxis[1];
    matrix[6] = zAxis[1];
    matrix[8] = xAxis[2];
    matrix[9] = yAxis[2];
    matrix[10] = zAxis[2];
    matrix[12] = -(xAxis[0] * eye[0] + xAxis[1] * eye[1] + xAxis[2] * eye[2]);
    matrix[13] = -(yAxis[0] * eye[0] + yAxis[1] * eye[1] + yAxis[2] * eye[2]);
    matrix[14] = -(zAxis[0] * eye[0] + zAxis[1] * eye[1] + zAxis[2] * eye[2]);
    matrix[15] = 1;
    return matrix;
  }

  function perspective(fieldOfView, aspect, near, far) {
    const scale = 1 / Math.tan(fieldOfView / 2);
    const range = 1 / (near - far);
    const matrix = new Float32Array(16);
    matrix[0] = scale / aspect;
    matrix[5] = scale;
    matrix[10] = (far + near) * range;
    matrix[11] = -1;
    matrix[14] = 2 * far * near * range;
    return matrix;
  }

  function createModelMatrix(object) {
    const matrix = object.model;
    const [x, y, z] = object.position;
    const [rx, ry, rz] = object.rotation;
    const [sx, sy, sz] = object.scale;
    const cosX = Math.cos(rx);
    const sinX = Math.sin(rx);
    const cosY = Math.cos(ry);
    const sinY = Math.sin(ry);
    const cosZ = Math.cos(rz);
    const sinZ = Math.sin(rz);

    matrix[0] = cosZ * cosY * sx;
    matrix[1] = sinZ * cosY * sx;
    matrix[2] = -sinY * sx;
    matrix[4] = (cosZ * sinY * sinX - sinZ * cosX) * sy;
    matrix[5] = (sinZ * sinY * sinX + cosZ * cosX) * sy;
    matrix[6] = cosY * sinX * sy;
    matrix[8] = (cosZ * sinY * cosX + sinZ * sinX) * sz;
    matrix[9] = (sinZ * sinY * cosX - cosZ * sinX) * sz;
    matrix[10] = cosY * cosX * sz;
    matrix[12] = x;
    matrix[13] = y;
    matrix[14] = z;
    matrix[15] = 1;
    return matrix;
  }

  function createNormalMatrix(object) {
    const [rx, ry, rz] = object.rotation;
    const [sx, sy, sz] = object.scale;
    const cosX = Math.cos(rx);
    const sinX = Math.sin(rx);
    const cosY = Math.cos(ry);
    const sinY = Math.sin(ry);
    const cosZ = Math.cos(rz);
    const sinZ = Math.sin(rz);
    const matrix = object.normal;
    matrix.set([
      cosZ * cosY / sx,
      sinZ * cosY / sx,
      -sinY / sx,
      (cosZ * sinY * sinX - sinZ * cosX) / sy,
      (sinZ * sinY * sinX + cosZ * cosX) / sy,
      cosY * sinX / sy,
      (cosZ * sinY * cosX + sinZ * sinX) / sz,
      (sinZ * sinY * cosX - cosZ * sinX) / sz,
      cosY * cosX / sz,
    ]);
    return matrix;
  }

  function createMesh(geometry) {
    const vertexCount = geometry.positions.length / 3;
    const colors = geometry.colors || new Array(vertexCount * 3).fill(1);
    const vertexBuffer = gl.createBuffer();
    const normalBuffer = gl.createBuffer();
    const colorBuffer = gl.createBuffer();
    const indexBuffer = gl.createBuffer();
    if (vertexBuffer === null || normalBuffer === null || colorBuffer === null || indexBuffer === null) {
      throw new Error("WebGL could not allocate scene geometry.");
    }

    gl.bindBuffer(gl.ARRAY_BUFFER, vertexBuffer);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(geometry.positions), gl.STATIC_DRAW);
    gl.bindBuffer(gl.ARRAY_BUFFER, normalBuffer);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(geometry.normals), gl.STATIC_DRAW);
    gl.bindBuffer(gl.ARRAY_BUFFER, colorBuffer);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(colors), gl.STATIC_DRAW);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, indexBuffer);
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, new Uint16Array(geometry.indices), gl.STATIC_DRAW);

    return {
      vertexBuffer,
      normalBuffer,
      colorBuffer,
      indexBuffer,
      indexCount: geometry.indices.length,
    };
  }

  let program;
  let locations;
  let boundMesh = null;
  let frameHandle = null;
  let activeStage = "";
  let stageStartedAt = 0;
  let lastFrameAt = 0;
  let roadCar;
  let homeCar;
  let outsideFarmer;
  let interiorFarmer;
  let roadItems = [];
  let roadSign;
  let homeDoor;
  let homeDoorKnob;
  let homeItems = [];
  let villageItems = [];
  let interiorItems = [];
  let familyMembers = [];
  let villagePeople = [];
  let roamingAnimals = [];
  let villageChief;
  let meetingFarmer;
  let activeSpeaker = "";
  const movementKeys = new Set(["KeyW", "KeyA", "KeyS", "KeyD", "ArrowUp", "ArrowLeft", "ArrowDown", "ArrowRight"]);
  const pressedMovementKeys = new Set();
  let explorePlayerX = 0;
  let explorePlayerZ = 3;
  let explorePlayerFacing = Math.PI;
  let exploreWalkPhase = 0;
  let lastExploreUpdateAt = 0;

  window.addEventListener("keydown", (event) => {
    if (activeStage !== "explore") {
      return;
    }

    if (movementKeys.has(event.code)) {
      event.preventDefault();
      pressedMovementKeys.add(event.code);
    } else if (event.code === "KeyE" || event.code === "Enter") {
      event.preventDefault();
      window.dispatchEvent(new CustomEvent("journey:explore-confirm"));
    }
  });

  window.addEventListener("keyup", (event) => {
    pressedMovementKeys.delete(event.code);
  });

  window.addEventListener("blur", () => {
    pressedMovementKeys.clear();
  });

  function addObject(list, mesh, color, position, scale, rotation = [0, 0, 0], alpha = 1, emission = 0) {
    const object = {
      mesh,
      color,
      position: [...position],
      scale: [...scale],
      rotation: [...rotation],
      alpha,
      baseAlpha: alpha,
      emission,
      metalness: 0,
      roughness: 0.72,
      clearcoat: 0,
      clearcoatRoughness: 0.1,
      environmentIntensity: 0.25,
      model: new Float32Array(16),
      normal: new Float32Array(9),
    };
    list.push(object);
    return object;
  }

  function addBox(list, mesh, color, position, scale, rotation) {
    return addObject(list, mesh, color, position, scale, rotation);
  }

  function addStoneArch(list, boxMesh, centerX, springY, frontZ, radius, blockColor, segments = 8) {
    for (let segment = 0; segment <= segments; segment += 1) {
      const angle = Math.PI - (segment / segments) * Math.PI;
      addBox(
        list,
        boxMesh,
        blockColor,
        [centerX + Math.cos(angle) * radius, springY + Math.sin(angle) * radius, frontZ],
        [radius * 0.58, radius * 0.32, radius * 0.24],
        [0, 0, angle + Math.PI / 2],
      );
    }
  }

  function addLegacyCar(list, meshes, basePosition, hasDriver = false) {
    const parts = [];
    const wheels = [];
    const driverParts = [];
    const part = (mesh, color, offset, scale, rotation = [0, 0, 0]) => {
      const object = addObject(
        list,
        mesh,
        color,
        [basePosition[0] + offset[0], basePosition[1] + offset[1], basePosition[2] + offset[2]],
        scale,
        rotation,
      );
      parts.push({ object, offset, rotation: [...rotation] });
      return object;
    };

    part(meshes.body, [0.63, 0.48, 0.32], [0, 0.68, 0], [2.25, 0.72, 4.4]);
    part(meshes.body, [0.72, 0.56, 0.38], [0, 1.03, 1.04], [2.03, 0.34, 1.8]);
    part(meshes.body, [0.48, 0.36, 0.27], [0, 1.56, -0.28], [1.72, 0.94, 2.12]);
    const windshield = part(meshes.box, [0.2, 0.32, 0.39], [0, 1.62, 0.81], [1.46, 0.65, 0.08], [-0.14, 0, 0]);
    windshield.alpha = 0.72;
    windshield.baseAlpha = 0.72;
    const leftWindow = part(meshes.box, [0.2, 0.31, 0.37], [-0.87, 1.64, -0.28], [0.06, 0.6, 1.24]);
    leftWindow.alpha = 0.72;
    leftWindow.baseAlpha = 0.72;
    const rightWindow = part(meshes.box, [0.2, 0.31, 0.37], [0.87, 1.64, -0.28], [0.06, 0.6, 1.24]);
    rightWindow.alpha = 0.72;
    rightWindow.baseAlpha = 0.72;
    const rearWindow = part(meshes.box, [0.18, 0.27, 0.31], [0, 1.58, -1.35], [1.28, 0.55, 0.07]);
    rearWindow.alpha = 0.68;
    rearWindow.baseAlpha = 0.68;
    part(meshes.box, [0.74, 0.58, 0.39], [0, 2.04, -0.28], [1.75, 0.12, 2]);
    part(meshes.box, [0.22, 0.23, 0.22], [0, 0.43, 2.28], [2.18, 0.2, 0.18]);
    part(meshes.box, [0.22, 0.23, 0.22], [0, 0.43, -2.28], [2.12, 0.2, 0.18]);
    part(meshes.box, [0.12, 0.13, 0.14], [0, 0.79, 2.27], [0.78, 0.34, 0.08]);
    const leftHeadlight = part(meshes.box, [1, 0.82, 0.52], [-0.86, 0.91, 2.22], [0.34, 0.22, 0.09]);
    const rightHeadlight = part(meshes.box, [1, 0.82, 0.52], [0.86, 0.91, 2.22], [0.34, 0.22, 0.09]);
    leftHeadlight.emission = 0.3;
    rightHeadlight.emission = 0.3;
    for (let index = -2; index <= 2; index += 1) {
      part(meshes.box, [0.58, 0.55, 0.49], [index * 0.13, 0.79, 2.325], [0.025, 0.23, 0.025]);
    }
    part(meshes.box, [0.76, 0.73, 0.63], [0, 0.47, 2.39], [0.42, 0.12, 0.035]);
    part(meshes.box, [0.12, 0.1, 0.08], [-0.46, 1.36, 0.9], [0.42, 0.025, 0.035], [0, 0, -0.07]);
    part(meshes.box, [0.12, 0.1, 0.08], [0.46, 1.36, 0.9], [0.42, 0.025, 0.035], [0, 0, 0.07]);
    part(meshes.box, [0.27, 0.34, 0.38], [-0.78, 0.59, 2.25], [0.48, 0.16, 0.1]);
    part(meshes.box, [0.27, 0.34, 0.38], [0.78, 0.59, 2.25], [0.48, 0.16, 0.1]);
    part(meshes.box, [0.62, 0.12, 0.1], [-0.84, 0.91, -2.25], [0.26, 0.22, 0.08]);
    part(meshes.box, [0.62, 0.12, 0.1], [0.84, 0.91, -2.25], [0.26, 0.22, 0.08]);
    part(meshes.box, [0.72, 0.55, 0.37], [-1.15, 0.97, -0.28], [0.05, 0.42, 1.28]);
    part(meshes.box, [0.72, 0.55, 0.37], [1.15, 0.97, -0.28], [0.05, 0.42, 1.28]);
    part(meshes.box, [0.92, 0.8, 0.61], [-1.19, 1.2, -0.36], [0.08, 0.07, 0.28]);
    part(meshes.box, [0.92, 0.8, 0.61], [1.19, 1.2, -0.36], [0.08, 0.07, 0.28]);
    part(meshes.box, [0.12, 0.14, 0.12], [-1.16, 1.45, 0.68], [0.3, 0.12, 0.23]);
    part(meshes.box, [0.12, 0.14, 0.12], [1.16, 1.45, 0.68], [0.3, 0.12, 0.23]);
    [-1, 1].forEach((side) => {
      part(meshes.box, [0.36, 0.3, 0.23], [side * 1.14, 0.58, 0], [0.06, 0.08, 1.72]);
      part(meshes.box, [0.78, 0.64, 0.45], [side * 1.19, 1.24, 0.35], [0.09, 0.07, 0.24]);
      part(meshes.box, [0.18, 0.2, 0.21], [side * 0.58, 2.14, -0.28], [0.07, 0.08, 1.55]);
    });
    [-1, 1].forEach((front) => {
      part(meshes.box, [0.18, 0.2, 0.21], [0, 2.14, -0.28 + front * 0.82], [1.2, 0.08, 0.07]);
    });
    const driverHead = part(meshes.sphere, [0.72, 0.48, 0.33], [0.35, 1.66, 0.5], [0.23, 0.27, 0.23]);
    const driverHeadwear = part(meshes.sphere, [0.1, 0.08, 0.06], [0.35, 1.88, 0.48], [0.23, 0.07, 0.23]);
    driverParts.push({ object: driverHead }, { object: driverHeadwear });
    driverParts.forEach(({ object }) => {
      object.alpha = hasDriver ? object.baseAlpha : 0;
    });

    [-1, 1].forEach((side) => {
      [-1, 1].forEach((front) => {
        const wheel = part(
          meshes.cylinder,
          [0.12, 0.12, 0.12],
          [side * 1.08, 0.43, front * 1.38],
          [0.43, 0.28, 0.43],
          [0, 0, Math.PI / 2],
        );
        const hub = part(
          meshes.cylinder,
          [0.67, 0.59, 0.45],
          [side * 1.24, 0.43, front * 1.38],
          [0.17, 0.08, 0.17],
          [0, 0, Math.PI / 2],
        );
        const spokes = [];
        for (let spokeIndex = 0; spokeIndex < 4; spokeIndex += 1) {
          const angle = spokeIndex * Math.PI / 2;
          const spoke = part(
            meshes.box,
            [0.74, 0.69, 0.55],
            [
              side * 1.3,
              0.43 + Math.cos(angle) * 0.1,
              front * 1.38 + Math.sin(angle) * 0.1,
            ],
            [0.045, 0.16, 0.05],
            [angle, 0, 0],
          );
          spokes.push({ object: spoke, baseAngle: angle, side, front });
        }
        wheels.push({ tire: wheel, hub, spokes });
      });
    });

    const shadow = addObject(
      list,
      meshes.sphere,
      [0.13, 0.1, 0.08],
      [basePosition[0], basePosition[1] + 0.02, basePosition[2]],
      [1.55, 0.025, 2.5],
      [0, 0, 0],
      0.18,
    );
    parts.push({ object: shadow, offset: [0, 0.02, 0] });

    return {
      position: [...basePosition],
      parts,
      wheels,
      driver: { parts: driverParts },
      setPosition(x, y, z, progress = 0, travelDistance = 29) {
        this.position[0] = x;
        this.position[1] = y;
        this.position[2] = z;
        parts.forEach(({ object, offset }) => {
          object.position[0] = x + offset[0];
          object.position[1] = y + offset[1];
          object.position[2] = z + offset[2];
        });
        const rollAngle = -progress * travelDistance / 0.43;
        wheels.forEach(({ tire, hub, spokes }) => {
          tire.rotation[1] = rollAngle;
          hub.rotation[1] = rollAngle;
          spokes.forEach(({ object, baseAngle, side, front }) => {
            const angle = baseAngle + rollAngle;
            object.position[1] = y + 0.43 + Math.cos(angle) * 0.1;
            object.position[2] = z + front * 1.38 + Math.sin(angle) * 0.1;
            object.rotation[0] = angle;
          });
        });
      },
    };
  }

  function addCar(list, meshes, basePosition, hasDriver = false) {
    const parts = [];
    const wheels = [];
    const driverParts = [];
    const paintColor = [0.58, 0.23, 0.12];
    const black = [0.035, 0.045, 0.052];
    const alloy = [0.68, 0.73, 0.77];
    const part = (mesh, color, offset, scale, rotation = [0, 0, 0], alpha = 1, emission = 0) => {
      const object = addObject(
        list,
        mesh,
        color,
        [basePosition[0] + offset[0], basePosition[1] + offset[1], basePosition[2] + offset[2]],
        scale,
        rotation,
        alpha,
        emission,
      );
      parts.push({ object, offset: [...offset], rotation: [...rotation] });
      return object;
    };
    const painted = (object) => {
      object.metalness = 0.85;
      object.roughness = 0.18;
      object.clearcoat = 1;
      object.clearcoatRoughness = 0.06;
      object.environmentIntensity = 1.5;
      return object;
    };
    const glass = (offset, scale, tint, alpha, rotation = [0, 0, 0]) => {
      const pane = part(meshes.body, tint, offset, scale, rotation, alpha);
      pane.metalness = 0.22;
      pane.roughness = 0.05;
      pane.clearcoat = 1;
      pane.clearcoatRoughness = 0.035;
      pane.environmentIntensity = 1.25;
      return pane;
    };

    painted(part(meshes.suvBody, paintColor, [0, 0, 0], [1, 1, 1]));
    // Hood power domes sit on the lofted shoulder and follow the chassis roll.
    [-1, 1].forEach((side) => {
      painted(part(meshes.sphere, [0.71, 0.32, 0.17], [side * 0.43, 1.105, 1.45], [0.19, 0.035, 0.58]));
      part(meshes.box, [0.17, 0.19, 0.2], [side * 0.59, 1.58, 0.7], [0.085, 0.2, 0.12]);
      part(meshes.cylinder, [0.73, 0.78, 0.79], [side * 0.57, 1.94, -0.2], [0.035, 1.42, 0.035], [Math.PI / 2, 0, 0]);
      part(meshes.cylinder, [0.73, 0.78, 0.79], [side * 0.57, 1.94, -1.03], [0.035, 0.035, 0.035]);
    });

    // Flush, dark privacy glazing with lighter laminated windshield glass.
    glass([0, 1.49, 1.02], [1.48, 0.55, 0.055], [0.105, 0.16, 0.2], 0.92, [0.18, 0, 0]);
    glass([0, 1.47, -1.92], [1.4, 0.44, 0.055], [0.045, 0.07, 0.085], 0.86, [-0.2, 0, 0]);
    [-1, 1].forEach((side) => {
      glass([side * 0.91, 1.5, 0.53], [0.045, 0.48, 0.78], [0.19, 0.28, 0.32], 0.91);
      glass([side * 0.89, 1.52, -0.52], [0.045, 0.46, 0.82], [0.055, 0.085, 0.1], 0.86);
      glass([side * 0.86, 1.53, -1.42], [0.045, 0.39, 0.55], [0.05, 0.075, 0.09], 0.86);
      part(meshes.box, black, [side * 0.91, 1.46, -0.06], [0.07, 0.61, 0.075]);
      part(meshes.box, [0.76, 0.79, 0.8], [side * 1.06, 1.3, 0.95], [0.2, 0.12, 0.27]);
      part(meshes.box, black, [side * 1.03, 0.53, -0.05], [0.17, 0.19, 3.2]);
      part(meshes.box, [0.74, 0.78, 0.79], [side * 1.06, 0.61, -0.1], [0.09, 0.1, 2.9]);
    });
    part(meshes.box, black, [0, 1.91, -2.14], [1.68, 0.11, 0.38]);
    [-1, 1].forEach((side) => {
      part(meshes.box, black, [side * 0.49, 1.78, -1.95], [0.08, 0.25, 0.08]);
    });

    // Grille recess, satin slats, front skid, projector lenses and crisp DRLs.
    part(meshes.box, [0.018, 0.025, 0.03], [0, 0.79, 2.27], [0.82, 0.34, 0.08]);
    part(meshes.box, alloy, [0, 0.99, 2.315], [0.84, 0.045, 0.045]);
    part(meshes.box, alloy, [0, 0.59, 2.315], [0.84, 0.045, 0.045]);
    for (let slat = -4; slat <= 4; slat += 1) {
      part(meshes.box, [0.53, 0.59, 0.62], [slat * 0.09, 0.79, 2.32], [0.026, 0.27, 0.035]);
    }
    part(meshes.box, [0.73, 0.77, 0.78], [0, 0.42, 2.33], [1.72, 0.14, 0.19]);
    part(meshes.box, [0.16, 0.18, 0.2], [0, 0.34, 2.39], [1.08, 0.07, 0.065]);
    const projectorLights = [];
    [-1, 1].forEach((side) => {
      const lens = part(meshes.sphere, [0.72, 0.9, 1], [side * 0.78, 0.95, 2.3], [0.19, 0.11, 0.07], [0, 0, 0], 1, 1.25);
      lens.roughness = 0.12;
      lens.clearcoat = 1;
      part(meshes.box, [0.72, 0.94, 1], [side * 0.78, 1.105, 2.31], [0.42, 0.035, 0.045], [0, 0, side * 0.035], 1, 2.1);
      const cone = part(meshes.cone, [0.68, 0.82, 1], [side * 0.78, 0.9, 4.45], [0.26, 4.1, 0.26], [Math.PI / 2, 0, 0], 0.045, 0.32);
      projectorLights.push(cone);
    });
    const tailBar = part(meshes.box, [1, 0.025, 0.035], [0, 1.02, -2.4], [1.78, 0.075, 0.045], [0, 0, 0], 1, 2.2);
    part(meshes.box, [0.35, 0.015, 0.02], [0, 0.84, -2.36], [1.72, 0.14, 0.07]);
    [-1, 1].forEach((side) => {
      part(meshes.box, [1, 0.07, 0.035], [side * 0.8, 0.95, -2.38], [0.15, 0.3, 0.08], [0, 0, side * -0.08], 1, 1.1);
      part(meshes.cylinder, [0.61, 0.64, 0.66], [side * 0.66, 0.37, -2.37], [0.075, 0.13, 0.13], [Math.PI / 2, 0, 0]);
    });

    // Two shallow roof rails and a sporty, raised rear spoiler.
    [-1, 1].forEach((side) => {
      part(meshes.cylinder, [0.72, 0.76, 0.78], [side * 0.59, 1.94, -0.54], [0.035, 0.74, 0.035], [Math.PI / 2, 0, 0]);
      part(meshes.cylinder, [0.72, 0.76, 0.78], [side * 0.59, 1.94, -1.3], [0.035, 0.035, 0.035]);
      part(meshes.box, [0.68, 0.71, 0.74], [side * 0.66, 1.83, -2.15], [0.055, 0.2, 0.08]);
    });
    part(meshes.box, black, [0, 1.98, -2.21], [1.82, 0.1, 0.42], [0.08, 0, 0]);
    part(meshes.box, alloy, [0, 0.4, -2.4], [1.54, 0.2, 0.1]);

    const tireBlack = [0.025, 0.03, 0.035];
    const caliperRed = [0.78, 0.08, 0.035];
    [-1, 1].forEach((side) => {
      [-1, 1].forEach((end) => {
        const z = end * 1.42;
        const wheelParts = [];
        const wheelPart = (mesh, color, offset, scale, rotation = [0, 0, Math.PI / 2]) => {
          const object = part(mesh, color, offset, scale, rotation);
          wheelParts.push({ object, offset: [...offset], rotation: [...rotation] });
          return object;
        };
        part(meshes.torus, black, [side * 1.09, 0.57, z], [1.18, 0.13, 1.2], [0, 0, Math.PI / 2]);
        const tire = wheelPart(meshes.tire, tireBlack, [side * 1.12, 0.55, z], [1, 1, 1]);
        const rotor = wheelPart(meshes.cylinder, [0.42, 0.45, 0.47], [side * 1.34, 0.55, z], [0.3, 0.035, 0.3]);
        const rotorRing = wheelPart(meshes.torus, [0.62, 0.64, 0.66], [side * 1.36, 0.55, z], [0.76, 0.07, 0.76]);
        const caliper = part(meshes.box, caliperRed, [side * 1.38, 0.68, z + 0.2], [0.11, 0.19, 0.14]);
        const rim = wheelPart(meshes.cylinder, alloy, [side * 1.385, 0.55, z], [0.315, 0.055, 0.315]);
        const hub = wheelPart(meshes.cylinder, [0.82, 0.86, 0.88], [side * 1.45, 0.55, z], [0.115, 0.04, 0.115]);
        const spokes = [];
        for (let spokeIndex = 0; spokeIndex < 10; spokeIndex += 1) {
          const angle = (spokeIndex / 10) * Math.PI * 2;
          const spoke = wheelPart(
            meshes.box,
            [0.78, 0.82, 0.84],
            [side * 1.45, 0.55 + Math.cos(angle) * 0.17, z + Math.sin(angle) * 0.17],
            [0.035, 0.21, 0.045],
            [angle, 0, Math.PI / 2],
          );
          spokes.push({ object: spoke, baseAngle: angle });
        }
        wheels.push({ side, end, z, wheelParts, tire, rotor, rotorRing, caliper, rim, hub, spokes });
      });
    });

    const shadow = part(meshes.shadow, [1, 1, 1], [0, 0.025, 0], [1.85, 1, 2.75]);
    shadow.alpha = 0.28;
    shadow.baseAlpha = 0.28;
    const driverHead = part(meshes.sphere, [0.69, 0.48, 0.35], [0.35, 1.53, 0.48], [0.2, 0.24, 0.2]);
    const driverHeadwear = part(meshes.sphere, [0.1, 0.08, 0.06], [0.35, 1.73, 0.47], [0.21, 0.065, 0.21]);
    driverParts.push(driverHead, driverHeadwear);
    driverParts.forEach((object) => {
      object.alpha = hasDriver ? object.baseAlpha : 0;
    });

    let previousProgress = 0;
    let previousVelocity = 0;
    let previousTime = 0;
    let bodyRollState = 0;
    let pitchState = 0;
    let suspensionState = 0;
    return {
      position: [...basePosition],
      parts,
      wheels,
      driver: { parts: driverParts },
      setPosition(x, y, z, progress = 0, travelDistance = 29, now = performance.now()) {
        this.position[0] = x;
        this.position[1] = y;
        this.position[2] = z;
        const dt = previousTime === 0 ? 1 / 30 : Math.max(0.001, (now - previousTime) / 1000);
        const velocity = (progress - previousProgress) / dt;
        const acceleration = (velocity - previousVelocity) / dt;
        const damping = 1 - Math.exp(-dt * 5.5);
        const rollTarget = Math.sin(progress * Math.PI * 3.2) * 0.07;
        const pitchTarget = Math.max(-0.09, Math.min(0.13, -acceleration * 1.5));
        const suspensionTarget = Math.sin(progress * Math.PI * 6) * 0.018;
        bodyRollState += (rollTarget - bodyRollState) * damping;
        pitchState += (pitchTarget - pitchState) * damping;
        suspensionState += (suspensionTarget - suspensionState) * damping;
        const bodyRoll = bodyRollState;
        const pitch = pitchState;
        parts.forEach(({ object, offset, rotation }) => {
          const localY = offset[1] - 0.96;
          const rolledX = offset[0] * Math.cos(bodyRoll) - localY * Math.sin(bodyRoll);
          const rolledY = offset[0] * Math.sin(bodyRoll) + localY * Math.cos(bodyRoll) + 0.96;
          const chassisHeight = rolledY - 0.96;
          const pitchedY = 0.96 + chassisHeight * Math.cos(pitch) - offset[2] * Math.sin(pitch);
          const pitchedZ = chassisHeight * Math.sin(pitch) + offset[2] * Math.cos(pitch);
          object.position[0] = x + rolledX;
          object.position[1] = y + pitchedY + suspensionState;
          object.position[2] = z + pitchedZ;
          object.rotation[0] = rotation[0] + pitch;
          object.rotation[1] = rotation[1];
          object.rotation[2] = rotation[2] + bodyRoll;
        });
        const rollAngle = -progress * travelDistance / 0.53;
        const steerAngle = Math.sin(progress * Math.PI * 2) * 0.035;
        wheels.forEach((wheel) => {
          const { side, end, z: wheelZ, wheelParts } = wheel;
          const centerX = x + side * 1.12;
          const centerY = y + 0.55;
          const centerZ = z + wheelZ;
          wheelParts.forEach(({ object, offset, rotation }) => {
            const localY = offset[1] - 0.55;
            const localZ = offset[2] - wheelZ;
            const steeredY = localY * Math.cos(end > 0 ? steerAngle : 0) - localZ * Math.sin(end > 0 ? steerAngle : 0);
            const steeredZ = localY * Math.sin(end > 0 ? steerAngle : 0) + localZ * Math.cos(end > 0 ? steerAngle : 0);
            object.position[0] = x + offset[0];
            object.position[1] = centerY + steeredY - 0.55;
            object.position[2] = centerZ + steeredZ - wheelZ;
            object.rotation[0] = rotation[0] + rollAngle;
            object.rotation[1] = rotation[1] + (end > 0 ? steerAngle : 0);
            object.rotation[2] = rotation[2];
          });
        });
        tailBar.emission = 3 + Math.max(0, -acceleration) * 2;
        previousProgress = progress;
        previousVelocity = velocity;
        previousTime = now;
      },
    };
  }

  function addPerson(list, meshes, options) {
    const {
      x,
      z,
      scale,
      robe,
      scarf,
      style = "male",
      role = "villager",
      headwear = [0.75, 0.68, 0.55],
      trim = [0.54, 0.37, 0.22],
      skin = [0.72, 0.48, 0.33],
      expression = style === "child" ? "happy" : "calm",
      groundY = 0,
    } = options;
    let personGroundY = groundY;
    const parts = [];
    let leftArm;
    let rightArm;
    let leftHand;
    let rightHand;
    let leftLeg;
    let rightLeg;
    let leftFoot;
    let rightFoot;
    let robeObject;
    const eyes = [];
    const part = (mesh, color, offset, size, rotation = [0, 0, 0]) => {
      const object = addObject(
        list,
        mesh,
        color,
        [x + offset[0] * scale, groundY + offset[1] * scale, z + offset[2] * scale],
        size.map((value) => value * scale),
        rotation,
      );
      parts.push({ object, offset, baseRotation: [...rotation] });
      return object;
    };

    leftLeg = part(meshes.cylinder, [0.32, 0.25, 0.2], [-0.17, 0.23, 0.02], [0.15, 0.4, 0.16]);
    rightLeg = part(meshes.cylinder, [0.32, 0.25, 0.2], [0.17, 0.23, 0.02], [0.15, 0.4, 0.16]);
    leftFoot = part(meshes.box, [0.16, 0.13, 0.11], [-0.17, 0.045, 0.2], [0.2, 0.09, 0.34]);
    rightFoot = part(meshes.box, [0.16, 0.13, 0.11], [0.17, 0.045, 0.2], [0.2, 0.09, 0.34]);
    robeObject = part(meshes.robe, robe, [0, 0.87, 0], [0.96, 1.62, 0.74]);
    const robeHeight = robeObject.scale[1];
    const shadow = part(meshes.sphere, [0.13, 0.09, 0.07], [0, 0.02, 0.04], [0.44, 0.025, 0.52]);
    shadow.alpha = 0.16;
    shadow.baseAlpha = 0.16;
    const headPartsStart = parts.length;
    part(meshes.cylinder, skin, [0, 1.67, -0.015], [0.15, 0.19, 0.15]);
    part(meshes.sphere, skin, [0, 1.92, 0], [0.27, 0.32, 0.26]);
    part(meshes.sphere, skin, [-0.25, 1.92, 0], [0.045, 0.07, 0.04]);
    part(meshes.sphere, skin, [0.25, 1.92, 0], [0.045, 0.07, 0.04]);
    [-1, 1].forEach((side) => {
      const eye = part(meshes.sphere, [0.87, 0.78, 0.66], [side * 0.061, 1.99, 0.25], [0.036, 0.026, 0.014]);
      const iris = part(meshes.sphere, [0.25, 0.14, 0.09], [side * 0.061, 1.99, 0.264], [0.018, 0.02, 0.011]);
      const pupil = part(meshes.sphere, [0.035, 0.025, 0.02], [side * 0.061, 1.99, 0.274], [0.009, 0.013, 0.007]);
      part(meshes.sphere, [1, 0.92, 0.78], [side * 0.061 - 0.004, 2.0, 0.281], [0.005, 0.006, 0.003]);
      const brow = part(
        meshes.box,
        [0.24, 0.15, 0.11],
        [side * 0.061, 2.036, 0.235],
        [0.056, 0.01, 0.01],
        [0, 0, (expression === "serious" ? -side : side) * 0.12],
      );
      eyes.push({ eye, iris, pupil, brow, eyeHeight: eye.scale[1], irisHeight: iris.scale[1], pupilHeight: pupil.scale[1] });
    });
    part(meshes.sphere, skin, [0, 1.91, 0.259], [0.03, 0.042, 0.03]);
    const smile = expression === "happy" || expression === "warm" ? 1 : expression === "serious" ? -1 : 0;
    part(
      meshes.sphere,
      [0.2, 0.09, 0.07],
      [0, 1.8 + smile * 0.008, 0.258],
      [0.044, 0.009, 0.009],
    );

    if (style === "woman") {
      part(meshes.sphere, scarf, [0, 2.06, -0.12], [0.34, 0.28, 0.23]);
      part(meshes.sphere, scarf, [0, 2.13, -0.06], [0.3, 0.18, 0.23]);
      part(meshes.sphere, scarf, [0, 1.83, -0.16], [0.4, 0.29, 0.2]);
      part(meshes.cone, scarf, [-0.25, 1.88, -0.035], [0.12, 0.5, 0.13], [0, 0, -0.08]);
      part(meshes.cone, scarf, [0.25, 1.88, -0.035], [0.12, 0.5, 0.13], [0, 0, 0.08]);
    } else if (style === "male") {
      part(meshes.sphere, scarf, [0, 2.16, -0.01], [0.34, 0.14, 0.34]);
      part(meshes.sphere, scarf, [0, 1.94, -0.16], [0.29, 0.28, 0.18]);
      part(meshes.torus, headwear, [0, 2.24, 0.01], [0.82, 0.7, 0.82]);
      part(meshes.cone, scarf, [-0.21, 1.96, -0.02], [0.12, 0.44, 0.14], [0, 0, -0.08]);
      part(meshes.cone, scarf, [0.21, 1.96, -0.02], [0.12, 0.44, 0.14], [0, 0, 0.08]);
    } else {
      part(meshes.sphere, scarf, [0, 2.15, -0.01], [0.3, 0.13, 0.29]);
      part(meshes.sphere, headwear, [0, 2.23, 0.02], [0.26, 0.07, 0.25]);
    }
    const headParts = parts.slice(headPartsStart);

    part(meshes.box, trim, [0, 1.14, 0.39], [0.075, 0.72, 0.035]);
    [1.36, 1.14, 0.92].forEach((y) => {
      part(meshes.sphere, [0.82, 0.68, 0.43], [0, y, 0.415], [0.028, 0.028, 0.024]);
    });

    leftArm = part(meshes.cylinder, robe, [-0.44, 1.34, 0.04], [0.18, 0.64, 0.18], [0, 0, -0.16]);
    rightArm = part(meshes.cylinder, robe, [0.44, 1.34, 0.04], [0.18, 0.64, 0.18], [0, 0, 0.16]);
    leftHand = part(meshes.sphere, skin, [-0.54, 1.04, 0.04], [0.095, 0.105, 0.09]);
    rightHand = part(meshes.sphere, skin, [0.54, 1.04, 0.04], [0.095, 0.105, 0.09]);
    part(meshes.box, [0.19, 0.13, 0.1], [-0.15, 0.045, 0.08], [0.18, 0.09, 0.28]);
    part(meshes.box, [0.19, 0.13, 0.1], [0.15, 0.045, 0.08], [0.18, 0.09, 0.28]);
    if (role === "farmer") {
      part(meshes.box, [0.42, 0.29, 0.17], [-0.29, 1.22, 0.34], [0.11, 0.68, 0.045], [0, 0, -0.36]);
      part(meshes.sphere, [0.48, 0.31, 0.18], [-0.42, 0.83, 0.17], [0.2, 0.22, 0.17]);
      part(meshes.box, [0.62, 0.45, 0.25], [-0.42, 0.82, 0.27], [0.2, 0.09, 0.08]);
    }

    return {
      parts,
      x,
      z,
      scale,
      facing: 0,
      setPosition(nextX, nextZ, facing = this.facing, nextGroundY = personGroundY) {
        this.x = nextX;
        this.z = nextZ;
        this.facing = facing;
        personGroundY = nextGroundY;
        this.setPose();
      },
      setPose(walkPhase = 0, wavePhase = null, idlePhase = 0, gesturePhase = null) {
        const idleSway = Math.sin(idlePhase);
        const leftArmAngle = wavePhase === null
          ? -0.16 - Math.sin(walkPhase) * 0.38
            + (gesturePhase === null ? idleSway * 0.14 : Math.sin(gesturePhase + 2.2) * 0.24)
          : -0.16;
        const rightArmAngle = wavePhase === null
          ? gesturePhase === null
            ? 0.16 + Math.sin(walkPhase) * 0.38 + Math.sin(idlePhase + 1.2) * 0.14
            : 0.62 + Math.sin(gesturePhase) * 0.42
          : 2.1 + Math.sin(wavePhase) * 0.34;
        leftArm.rotation[2] = leftArmAngle;
        rightArm.rotation[2] = rightArmAngle;
        robeObject.scale[1] = robeHeight * (1 + idleSway * 0.018);
        robeObject.rotation[2] = Math.sin(idlePhase * 0.65) * 0.025;
        const blink = Math.pow(Math.max(0, Math.cos(idlePhase * 0.8)), 28);
        eyes.forEach(({ eye, iris, pupil, eyeHeight, irisHeight, pupilHeight }) => {
          eye.scale[1] = eyeHeight * (1 - blink * 0.9);
          iris.scale[1] = irisHeight * (1 - blink * 0.9);
          pupil.scale[1] = pupilHeight * (1 - blink * 0.9);
        });

        const cosFacing = Math.cos(this.facing);
        const sinFacing = Math.sin(this.facing);
        const childBounce = style === "child" ? Math.max(0, Math.sin(idlePhase * 1.8)) * 0.045 : 0;
        const bob = Math.sin(idlePhase) * 0.052 + childBounce + Math.abs(Math.sin(walkPhase * 2)) * 0.028;
        const positionLocal = (object, localX, localY, localZ) => {
          const scaledX = localX * scale;
          const scaledZ = localZ * scale;
          object.position[0] = this.x + scaledX * cosFacing + scaledZ * sinFacing;
          object.position[1] = personGroundY + localY * scale + bob;
          object.position[2] = this.z - scaledX * sinFacing + scaledZ * cosFacing;
          object.rotation[1] = this.facing;
        };
        parts.forEach(({ object, offset, baseRotation }) => {
          const localX = offset[0] * scale;
          const localZ = offset[2] * scale;
          object.position[0] = this.x + localX * cosFacing + localZ * sinFacing;
          object.position[1] = personGroundY + offset[1] * scale + bob;
          object.position[2] = this.z - localX * sinFacing + localZ * cosFacing;
          object.rotation[1] = baseRotation[1] + this.facing;
        });
        const headYaw = Math.sin(idlePhase * 0.36) * 0.085;
        const headNod = Math.sin(idlePhase * 0.58) * 0.014;
        const cosHead = Math.cos(headYaw);
        const sinHead = Math.sin(headYaw);
        headParts.forEach(({ object, offset, baseRotation }) => {
          const localX = (offset[0] * cosHead + offset[2] * sinHead) * scale;
          const localZ = (-offset[0] * sinHead + offset[2] * cosHead) * scale;
          object.position[0] = this.x + localX * cosFacing + localZ * sinFacing;
          object.position[1] = personGroundY + (offset[1] + headNod) * scale + bob;
          object.position[2] = this.z - localX * sinFacing + localZ * cosFacing;
          object.rotation[1] = baseRotation[1] + this.facing + headYaw;
        });

        const placeArm = (arm, hand, side, angle) => {
          const shoulderX = side * 0.44;
          const shoulderY = 1.63;
          const halfLength = 0.31;
          positionLocal(
            arm,
            shoulderX + Math.sin(angle) * halfLength,
            shoulderY - Math.cos(angle) * halfLength,
            0.04,
          );
          arm.rotation[2] = angle;
          positionLocal(
            hand,
            shoulderX + Math.sin(angle) * 0.62,
            shoulderY - Math.cos(angle) * 0.62,
            0.04,
          );
        };
        const placeLeg = (leg, foot, side, angle) => {
          const hipX = side * 0.17;
          const hipY = 0.43;
          const legLength = 0.4;
          positionLocal(leg, hipX, hipY - Math.cos(angle) * legLength / 2, 0.02 - Math.sin(angle) * legLength / 2);
          leg.rotation[0] = angle;
          positionLocal(foot, hipX, hipY - Math.cos(angle) * legLength + 0.045, 0.22 - Math.sin(angle) * legLength);
          foot.rotation[0] = angle * 0.35;
        };
        placeArm(leftArm, leftHand, -1, leftArmAngle);
        placeArm(rightArm, rightHand, 1, rightArmAngle);
        placeLeg(leftLeg, leftFoot, -1, Math.sin(walkPhase) * 0.34);
        placeLeg(rightLeg, rightFoot, 1, -Math.sin(walkPhase) * 0.34);
      },
    };
  }

  function createTerrain(mesh, list, withRoad, flatMesh = null) {
    addObject(list, mesh, [1, 1, 1], [0, 0, 0], [1, 1, 1]);
    if (!withRoad) {
      addBox(list, flatMesh, [0.7, 0.49, 0.34], [0, -0.2, -30], [100, 0.3, 120]);
    }
  }

  function ease(value) {
    const t = Math.max(0, Math.min(1, value));
    return t * t * (3 - 2 * t);
  }

  function setGroupOpacity(group, alpha) {
    group.parts.forEach(({ object }) => {
      object.alpha = object.baseAlpha * alpha;
    });
  }

  function setHomeDoor(openAmount) {
    const angle = -openAmount * 1.05;
    const hingeX = -3.44;
    const hingeZ = -0.55;
    homeDoor.rotation[1] = angle;
    homeDoor.position[0] = hingeX + 0.44 * Math.cos(angle);
    homeDoor.position[2] = hingeZ - 0.44 * Math.sin(angle);
    homeDoorKnob.position[0] = hingeX + 0.74 * Math.cos(angle) + 0.07 * Math.sin(angle);
    homeDoorKnob.position[1] = 0.82;
    homeDoorKnob.position[2] = hingeZ - 0.74 * Math.sin(angle) + 0.07 * Math.cos(angle);
  }

  function resize() {
    // Keep the 3D scene sharp without the heavy fill-rate cost of full Retina resolution.
    const pixelRatio = Math.min(window.devicePixelRatio || 1, 2);
    const width = Math.max(1, Math.floor(window.innerWidth * pixelRatio));
    const height = Math.max(1, Math.floor(window.innerHeight * pixelRatio));
    if (canvas.width !== width || canvas.height !== height) {
      canvas.width = width;
      canvas.height = height;
      canvas.style.width = `${window.innerWidth}px`;
      canvas.style.height = `${window.innerHeight}px`;
      gl.viewport(0, 0, width, height);
      if (activeStage !== "") {
        render(performance.now());
      }
    }
  }

  function bindMesh(mesh) {
    if (boundMesh === mesh) {
      return;
    }
    boundMesh = mesh;
    gl.bindBuffer(gl.ARRAY_BUFFER, mesh.vertexBuffer);
    gl.vertexAttribPointer(locations.position, 3, gl.FLOAT, false, 0, 0);
    gl.bindBuffer(gl.ARRAY_BUFFER, mesh.normalBuffer);
    gl.vertexAttribPointer(locations.normal, 3, gl.FLOAT, false, 0, 0);
    gl.bindBuffer(gl.ARRAY_BUFFER, mesh.colorBuffer);
    gl.vertexAttribPointer(locations.color, 3, gl.FLOAT, false, 0, 0);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, mesh.indexBuffer);
  }

  function drawObjects(objects, view, projection, camera) {
    gl.uniformMatrix4fv(locations.view, false, view);
    gl.uniformMatrix4fv(locations.projection, false, projection);
    gl.uniform3fv(locations.camera, camera);

    for (let pass = 0; pass < 2; pass += 1) {
      const transparent = pass === 1;
      gl.depthMask(!transparent);
      if (transparent) {
        gl.enable(gl.BLEND);
      } else {
        gl.disable(gl.BLEND);
      }
      objects.forEach((object) => {
        if ((object.alpha < 1) !== transparent) {
          return;
        }
        bindMesh(object.mesh);
        gl.uniformMatrix4fv(locations.model, false, createModelMatrix(object));
        gl.uniformMatrix3fv(locations.normalMatrix, false, createNormalMatrix(object));
        gl.uniform3fv(locations.colorUniform, object.color);
        gl.uniform1f(locations.alpha, object.alpha);
        gl.uniform1f(locations.emission, object.emission);
        gl.uniform1f(locations.metalness, object.metalness || 0);
        gl.uniform1f(locations.roughness, object.roughness || 0.72);
        gl.uniform1f(locations.clearcoat, object.clearcoat || 0);
        gl.uniform1f(locations.clearcoatRoughness, object.clearcoatRoughness || 0.1);
        gl.uniform1f(locations.environmentIntensity, object.environmentIntensity || 0.25);
        gl.drawElements(gl.TRIANGLES, object.mesh.indexCount, gl.UNSIGNED_SHORT, 0);
      });
    }
    gl.depthMask(true);
    gl.enable(gl.BLEND);
  }

  function updateExplorePlayer(now) {
    const delta = lastExploreUpdateAt === 0 ? 0 : Math.min((now - lastExploreUpdateAt) / 1000, 0.05);
    lastExploreUpdateAt = now;
    let horizontal = 0;
    let vertical = 0;
    if (pressedMovementKeys.has("KeyA") || pressedMovementKeys.has("ArrowLeft")) horizontal -= 1;
    if (pressedMovementKeys.has("KeyD") || pressedMovementKeys.has("ArrowRight")) horizontal += 1;
    if (pressedMovementKeys.has("KeyW") || pressedMovementKeys.has("ArrowUp")) vertical -= 1;
    if (pressedMovementKeys.has("KeyS") || pressedMovementKeys.has("ArrowDown")) vertical += 1;

    const inputLength = Math.hypot(horizontal, vertical);
    if (inputLength > 0) {
      horizontal /= inputLength;
      vertical /= inputLength;
      const speed = 3.4 * delta;
      explorePlayerX = Math.max(-16, Math.min(16, explorePlayerX + horizontal * speed));
      explorePlayerZ = Math.max(-35, Math.min(5, explorePlayerZ + vertical * speed));
      explorePlayerFacing = Math.atan2(horizontal, -vertical);
      exploreWalkPhase += delta * 13;
    } else {
      exploreWalkPhase = 0;
    }

    meetingFarmer.setPosition(
      explorePlayerX,
      explorePlayerZ,
      explorePlayerFacing,
      homeDuneHeight(explorePlayerX, explorePlayerZ),
    );
    meetingFarmer.setPose(exploreWalkPhase, null, now * 0.0018);
  }

  function render(now) {
    if (gl.isContextLost()) {
      return;
    }
    resize();
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    gl.useProgram(program);
    boundMesh = null;

    let objects;
    let eye;
    let target;
    let fogColor;
    if (activeStage === "road") {
      objects = roadItems;
      const elapsed = reduceMotion ? 7800 : now - stageStartedAt;
      const rawProgress = Math.max(0, Math.min(1, elapsed / 7800));
      const progress = reduceMotion ? 1 : ease(rawProgress);
      eye = [0, 4.8, 18];
      target = [0, 1.6, -11];
      fogColor = [0.84, 0.69, 0.55];
      roadCar.setPosition(0, -0.05, -27 + progress * 29, progress);
    } else if (activeStage === "family" || activeStage === "goodbye") {
      objects = interiorItems;
      eye = [0, 4.2, 12.5];
      target = [0, 1.6, -1.1];
      fogColor = [0.46, 0.32, 0.23];
      const speakingPerson = activeSpeaker === "farmer"
        ? familyMembers[0]
        : activeSpeaker === "wife"
          ? familyMembers[1]
          : null;
      familyMembers.forEach((person, index) => {
        const wavePhase = activeStage === "goodbye" && person === interiorFarmer
          ? now * 0.01
          : null;
        const gesturePhase = speakingPerson === person ? now * 0.0038 : null;
        person.setPose(0, wavePhase, now * 0.0018 + index * 1.4, gesturePhase);
      });
    } else if (activeStage === "explore") {
      objects = villageItems;
      updateExplorePlayer(now);
      const groundY = homeDuneHeight(explorePlayerX, explorePlayerZ);
      eye = [explorePlayerX + 0.3, groundY + 6.2, explorePlayerZ + 12];
      target = [explorePlayerX, groundY + 1.3, explorePlayerZ - 1.8];
      fogColor = [0.68, 0.57, 0.45];
      villagePeople.forEach((person, index) => {
        if (person !== meetingFarmer) {
          const gesturePhase = index === 2 ? now * 0.0012 : null;
          person.setPose(0, null, now * 0.0018 + index * 1.25, gesturePhase);
        }
      });
      roamingAnimals.forEach((animal) => animal.update(now));
    } else if (activeStage === "title" || activeStage === "chief") {
      objects = villageItems;
      eye = activeStage === "chief" ? [4.1, 3.8, 7.5] : [11, 7, 13];
      target = activeStage === "chief" ? [-0.1, 1.3, -0.5] : [0, 1.7, -7];
      fogColor = [0.68, 0.57, 0.45];
      const speakingPerson = activeStage === "chief"
        ? activeSpeaker === "village chief"
          ? villageChief
          : activeSpeaker === "farmer"
            ? meetingFarmer
            : null
        : null;
      villagePeople.forEach((person, index) => {
        const wavePhase = activeStage === "title" && index < 4 ? now * 0.006 + index * 0.9 : null;
        const gesturePhase = speakingPerson === person ? now * 0.0038 : null;
        person.setPose(0, wavePhase, now * 0.0018 + index * 1.25, gesturePhase);
      });
      roamingAnimals.forEach((animal) => animal.update(now));
    } else {
      objects = homeItems;
      eye = [7.5, 5.2, 14.5];
      target = [0, 1.4, -1.5];
      fogColor = [0.84, 0.69, 0.55];
      if (activeStage === "entering") {
        const elapsed = now - stageStartedAt;
        const crossing = reduceMotion ? 1 : ease(elapsed / 1050);
        const doorway = reduceMotion ? 1 : ease((elapsed - 1050) / 650);
        const farmerX = 1.5 - crossing * 4.3;
        const farmerZ = 0.6 - doorway * 1.25;
        const doorOpening = reduceMotion ? 1 : ease(elapsed / 700);
        setHomeDoor(doorOpening);
        const facing = -Math.PI / 2 - doorway * Math.PI / 2;
        outsideFarmer.setPosition(farmerX, farmerZ, facing);
        outsideFarmer.setPose(elapsed < 1650 && !reduceMotion ? elapsed * 0.012 : 0, null, now * 0.0018);
      } else if (activeStage === "leaving") {
        if (reduceMotion) {
          setHomeDoor(0);
          outsideFarmer.setPosition(4.7, 0.8, -Math.PI / 2);
          outsideFarmer.setPose();
          setGroupOpacity(outsideFarmer, 0);
          homeCar.setPosition(4.5, -0.05, 3.8, 0.6, 5);
          setGroupOpacity(homeCar, 1);
          setGroupOpacity(homeCar.driver, 1);
        } else {
          const elapsed = now - stageStartedAt;
          setHomeDoor(1 - ease(elapsed / 1000));
          let farmerX;
          let farmerZ;
          let facing;
          if (elapsed < 900) {
            const progress = ease(elapsed / 900);
            farmerX = -2.8;
            farmerZ = -0.65 + progress * 1.25;
            facing = 0;
          } else if (elapsed < 2600) {
            const progress = ease((elapsed - 900) / 1700);
            farmerX = -2.8 + progress * 5.6;
            farmerZ = 0.6 + progress * 2.7;
            facing = progress * Math.PI / 4;
          } else if (elapsed < 3400) {
            const progress = ease((elapsed - 2600) / 800);
            farmerX = 2.8 + progress * 2.85;
            farmerZ = 3.3;
            facing = Math.PI / 4 + progress * Math.PI / 4;
          } else if (elapsed < 4300) {
            const progress = ease((elapsed - 3400) / 900);
            farmerX = 5.65;
            farmerZ = 3.3 - progress * 2.5;
            facing = Math.PI / 2 + progress * Math.PI / 2;
          } else {
            const progress = ease((elapsed - 4300) / 500);
            farmerX = 5.65 - progress * 0.95;
            farmerZ = 0.8;
            facing = Math.PI + progress * Math.PI / 2;
          }
          const boardFade = ease((elapsed - 4800) / 600);
          const occupantProgress = ease((elapsed - 4800) / 600);
          const driveProgress = ease((elapsed - 5600) / 2000);
          outsideFarmer.setPosition(farmerX, farmerZ, facing);
          outsideFarmer.setPose(elapsed < 4800 ? elapsed * 0.011 : 0, null, now * 0.0018);
          setGroupOpacity(outsideFarmer, 1 - boardFade);
          homeCar.setPosition(4.5, -0.05, 0.8 + driveProgress * 5, driveProgress, 5);
          setGroupOpacity(homeCar, 1 - driveProgress);
          setGroupOpacity(homeCar.driver, occupantProgress * (1 - driveProgress));
        }
      }
    }

    const aspect = canvas.width / Math.max(canvas.height, 1);
    const view = lookAt(eye, target);
    const fieldOfView = activeStage === "road" ? Math.PI / 3.1
      : activeStage === "explore" ? Math.PI / 3.3
      : activeStage === "family" || activeStage === "goodbye" ? Math.PI / 3.4
        : activeStage === "chief" ? Math.PI / 3.5
        : Math.PI / 3.8;
    const projection = perspective(fieldOfView, aspect, 0.1, 140);
    gl.uniform3fv(locations.lightDirection, normalize([-0.42, 0.84, 0.34]));
    gl.uniform3fv(locations.fogColor, fogColor);
    drawObjects(objects, view, projection, eye);
  }

  function animate(now) {
    frameHandle = null;
    if (document.hidden || activeStage === "") {
      return;
    }
    if (now - lastFrameAt >= frameInterval) {
      lastFrameAt = now;
      render(now);
    }
    if ((!reduceMotion || activeStage === "explore")
      && ["road", "entering", "family", "goodbye", "leaving", "explore", "title", "chief"].includes(activeStage)) {
      frameHandle = window.requestAnimationFrame(animate);
    }
  }

  function setSpeaker(speaker) {
    activeSpeaker = typeof speaker === "string" ? speaker.toLowerCase() : "";
    if (activeStage !== "") {
      render(performance.now());
    }
  }

  function setStage(stage) {
    activeStage = stage;
    stageStartedAt = performance.now();
    if (stage !== "explore") {
      pressedMovementKeys.clear();
    }
    if (stage === "arrival" || stage === "entering") {
      activeSpeaker = "";
      setHomeDoor(0);
      outsideFarmer.setPosition(1.5, 0.6);
      homeCar.setPosition(4.5, -0.05, 0.8, 0, 5);
      setGroupOpacity(homeCar, 1);
      setGroupOpacity(homeCar.driver, 0);
    }
    if (stage === "explore") {
      explorePlayerX = 0;
      explorePlayerZ = 3;
      explorePlayerFacing = Math.PI;
      exploreWalkPhase = 0;
      lastExploreUpdateAt = 0;
      meetingFarmer.setPosition(
        explorePlayerX,
        explorePlayerZ,
        explorePlayerFacing,
        homeDuneHeight(explorePlayerX, explorePlayerZ),
      );
      setGroupOpacity(outsideFarmer, 0);
      setGroupOpacity(homeCar, 0);
      setGroupOpacity(homeCar.driver, 0);
    }
    if (stage === "title" || stage === "chief") {
      activeSpeaker = stage === "chief" ? "village chief" : "";
      meetingFarmer.setPosition(-1.55, -0.15, 0, homeDuneHeight(-1.55, -0.15));
      setGroupOpacity(outsideFarmer, 0);
      setGroupOpacity(homeCar, 0);
      setGroupOpacity(homeCar.driver, 0);
    }
    if (stage === "leaving") {
      activeSpeaker = "";
      setHomeDoor(1);
      outsideFarmer.setPosition(-2.8, -0.65, 0);
      setGroupOpacity(outsideFarmer, 1);
      homeCar.setPosition(4.5, -0.05, 0.8, 0, 5);
      setGroupOpacity(homeCar, 1);
      setGroupOpacity(homeCar.driver, 0);
    }
    if (frameHandle !== null) {
      window.cancelAnimationFrame(frameHandle);
      frameHandle = null;
    }
    render(stageStartedAt);
    if ((!reduceMotion || stage === "explore")
      && ["road", "entering", "family", "goodbye", "leaving", "explore", "title", "chief"].includes(stage)
      && !document.hidden) {
      frameHandle = window.requestAnimationFrame(animate);
    }
  }

  try {
    program = createProgram();
    gl.useProgram(program);
    locations = {
      position: gl.getAttribLocation(program, "aPosition"),
      normal: gl.getAttribLocation(program, "aNormal"),
      color: gl.getAttribLocation(program, "aColor"),
      model: gl.getUniformLocation(program, "uModel"),
      view: gl.getUniformLocation(program, "uView"),
      projection: gl.getUniformLocation(program, "uProjection"),
      normalMatrix: gl.getUniformLocation(program, "uNormalMatrix"),
      colorUniform: gl.getUniformLocation(program, "uColor"),
      camera: gl.getUniformLocation(program, "uCamera"),
      lightDirection: gl.getUniformLocation(program, "uLightDirection"),
      fogColor: gl.getUniformLocation(program, "uFogColor"),
      alpha: gl.getUniformLocation(program, "uAlpha"),
      emission: gl.getUniformLocation(program, "uEmission"),
      metalness: gl.getUniformLocation(program, "uMetalness"),
      roughness: gl.getUniformLocation(program, "uRoughness"),
      clearcoat: gl.getUniformLocation(program, "uClearcoat"),
      clearcoatRoughness: gl.getUniformLocation(program, "uClearcoatRoughness"),
      environmentIntensity: gl.getUniformLocation(program, "uEnvironmentIntensity"),
    };

    gl.enableVertexAttribArray(locations.position);
    gl.enableVertexAttribArray(locations.normal);
    gl.enableVertexAttribArray(locations.color);
    gl.enable(gl.DEPTH_TEST);
    gl.depthFunc(gl.LEQUAL);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.clearColor(0, 0, 0, 0);

    const boxMesh = createMesh(boxGeometry());
    const bodyMesh = createMesh(roundedBoxGeometry(4, 0.08));
    const sphereMesh = createMesh(sphereGeometry(32, 24));
    const cylinderMesh = createMesh(coneGeometry(24, 1, 1));
    const coneMesh = createMesh(coneGeometry(24, 0.28, 0.5));
    const robeMesh = createMesh(robeGeometry());
    const torusMesh = createMesh(torusGeometry());
    const suvBodyMesh = createMesh(sculptedSuvBodyGeometry());
    const tireMesh = createMesh(latheGeometry([
      [0.34, -0.2], [0.43, -0.185], [0.49, -0.15], [0.525, -0.105],
      [0.535, -0.055], [0.535, 0.055], [0.525, 0.105], [0.49, 0.15],
      [0.43, 0.185], [0.34, 0.2],
    ], 96, true));
    const shadowMesh = createMesh(radialShadowGeometry());
    const palmCrownMesh = createMesh(palmCrownGeometry());
    const roadTerrainMesh = createMesh(terrainGeometry(terrainHeight, -102, 38));
    const homeDunesMesh = createMesh(terrainGeometry(homeDuneHeight, -102, 38, 100));
    const meshes = {
      box: boxMesh,
      body: bodyMesh,
      sphere: sphereMesh,
      cylinder: cylinderMesh,
      cone: coneMesh,
      robe: robeMesh,
      torus: torusMesh,
      suvBody: suvBodyMesh,
      tire: tireMesh,
      shadow: shadowMesh,
      palmCrown: palmCrownMesh,
    };

    createTerrain(roadTerrainMesh, roadItems, true);
    addBox(roadItems, boxMesh, [0.25, 0.25, 0.25], [0, -0.15, -32], [8, 0.18, 140]);
    addBox(roadItems, boxMesh, [0.78, 0.67, 0.49], [-3.84, -0.048, -32], [0.09, 0.022, 140]);
    addBox(roadItems, boxMesh, [0.78, 0.67, 0.49], [3.84, -0.048, -32], [0.09, 0.022, 140]);
    for (let index = 0; index < 27; index += 1) {
      const z = -99 + index * (roadTrackLength / 27);
      const marking = addBox(roadItems, boxMesh, [0.89, 0.82, 0.67], [0, -0.045, z], [0.18, 0.024, 1.8]);
    }
    [-5.35, 5.35].forEach((x) => {
      for (let index = 0; index < 23; index += 1) {
        const z = -99 + index * 6;
        const rail = addObject(
          roadItems,
          meshes.cylinder,
          [0.6, 0.58, 0.52],
          [x, 0.52, z],
          [0.065, 6.08, 0.065],
          [Math.PI / 2, 0, 0],
        );
        const post = addBox(roadItems, boxMesh, [0.43, 0.39, 0.32], [x, 0.25, z], [0.11, 0.54, 0.13]);
        if (index % 2 === 0) {
          const reflector = addBox(roadItems, boxMesh, [0.95, 0.58, 0.27], [x, 0.83, z], [0.12, 0.2, 0.09]);
          reflector.emission = 0.16;
        }
      }
    });
    roadSign = addBox(roadItems, boxMesh, [0.18, 0.3, 0.42], [-7.2, 2.5, -18], [3.8, 1.45, 0.12]);
    addBox(roadItems, boxMesh, [0.72, 0.68, 0.58], [-7.2, 1.2, -18], [0.12, 2.0, 0.12]);
    for (let z = -96; z <= 30; z += 18) {
      const reflector = addBox(roadItems, boxMesh, [0.95, 0.35, 0.16], [-5.35, 0.84, z], [0.14, 0.12, 0.8]);
      reflector.emission = 0.12;
      const oppositeReflector = addBox(roadItems, boxMesh, [0.95, 0.35, 0.16], [5.35, 0.84, z], [0.14, 0.12, 0.8]);
      oppositeReflector.emission = 0.12;
    }
    addObject(roadItems, sphereMesh, [1, 0.73, 0.43], [12, 12, -32], [2.5, 2.5, 2.5], [0, 0, 0], 1, 0.5);
    [
      [-12, 0.15, -9, 0.55], [14, 0.1, -15, 0.7], [-18, 0.1, 5, 0.85],
      [19, 0.1, 8, 0.6], [-8, 0.05, 7, 0.7], [10, 0.05, 6, 0.8],
    ].forEach(([x, y, z, size]) => {
      const groundY = terrainHeight(x, z);
      addObject(roadItems, sphereMesh, [0.64, 0.37, 0.24], [x, groundY + y, z], [size * 1.5, size * 0.7, size * 1.1]);
    });
    roadCar = addCar(roadItems, meshes, [0, -0.05, -27], true);

    createTerrain(homeDunesMesh, homeItems, true);

    addBox(homeItems, boxMesh, [0.78, 0.58, 0.4], [0.55, -0.026, 0.1], [1.45, 0.045, 8], [0, 1.35, 0]);
    const mainHouseStart = homeItems.length;
    const mainHouseElevation = foundationHeight(-3, -2.2, 2.3, 1.9);
    addBox(homeItems, boxMesh, [0.57, 0.39, 0.25], [-3, 0.08, -2.2], [4.5, 0.16, 3.65]);
    addBox(homeItems, boxMesh, [0.78, 0.61, 0.44], [-3, 1.25, -2.2], [4.1, 2.5, 3.2]);
    addBox(homeItems, boxMesh, [0.55, 0.39, 0.27], [-3, 2.58, -2.2], [4.5, 0.18, 3.65]);
    addBox(homeItems, boxMesh, [0.61, 0.43, 0.29], [-3, 2.78, -0.38], [4.5, 0.32, 0.14]);
    addBox(homeItems, boxMesh, [0.61, 0.43, 0.29], [-3, 2.78, -4.02], [4.5, 0.32, 0.14]);
    [-5.2, -0.8].forEach((x) => {
      addBox(homeItems, boxMesh, [0.61, 0.43, 0.29], [x, 2.78, -2.2], [0.14, 0.32, 3.65]);
    });
    [-4.7, -3.85, -3, -2.15, -1.3].forEach((x) => {
      addBox(homeItems, boxMesh, [0.76, 0.55, 0.34], [x, 3.04, -0.4], [0.25, 0.24, 0.19]);
      addBox(homeItems, boxMesh, [0.76, 0.55, 0.34], [x, 3.04, -4], [0.25, 0.24, 0.19]);
    });
    [-3.35, -2.2, -1.05].forEach((z) => {
      addBox(homeItems, boxMesh, [0.76, 0.55, 0.34], [-5.2, 3.04, z], [0.19, 0.24, 0.25]);
      addBox(homeItems, boxMesh, [0.76, 0.55, 0.34], [-0.8, 3.04, z], [0.19, 0.24, 0.25]);
    });
    homeDoor = addBox(homeItems, boxMesh, [0.23, 0.15, 0.11], [-3, 0.78, -0.55], [0.88, 1.55, 0.12]);
    addBox(homeItems, boxMesh, [0.73, 0.52, 0.31], [-3.7, 1.28, -0.42], [0.16, 2.45, 0.18]);
    addBox(homeItems, boxMesh, [0.73, 0.52, 0.31], [-2.3, 1.28, -0.42], [0.16, 2.45, 0.18]);
    addStoneArch(homeItems, boxMesh, -3, 1.58, -0.42, 0.64, [0.85, 0.67, 0.42], 8);
    addBox(homeItems, boxMesh, [0.63, 0.4, 0.23], [-3, 0.12, -0.05], [1.55, 0.18, 0.55]);
    addBox(homeItems, boxMesh, [0.63, 0.4, 0.23], [-3, 0.05, 0.28], [1.82, 0.1, 0.42]);
    [-4.3, -1.7].forEach((x) => {
      const lantern = addBox(homeItems, boxMesh, [0.95, 0.61, 0.31], [x, 2.12, -0.44], [0.16, 0.24, 0.12]);
      lantern.emission = 0.2;
      addBox(homeItems, boxMesh, [0.31, 0.2, 0.12], [x, 2.29, -0.44], [0.22, 0.06, 0.16]);
      const glow = addObject(homeItems, sphereMesh, [1, 0.59, 0.25], [x, 2.12, -0.52], [0.11, 0.13, 0.1], [0, 0, 0], 1, 0.32);
      glow.baseAlpha = 1;
    });
    const leftWindow = addBox(homeItems, boxMesh, [0.92, 0.61, 0.3], [-4.25, 1.65, -0.54], [0.72, 0.68, 0.1]);
    const rightWindow = addBox(homeItems, boxMesh, [0.92, 0.61, 0.3], [-1.75, 1.65, -0.54], [0.72, 0.68, 0.1]);
    leftWindow.emission = 0.2;
    rightWindow.emission = 0.2;
    addBox(homeItems, boxMesh, [0.25, 0.18, 0.12], [-4.25, 1.65, -0.46], [0.07, 0.75, 0.08]);
    addBox(homeItems, boxMesh, [0.25, 0.18, 0.12], [-1.75, 1.65, -0.46], [0.07, 0.75, 0.08]);
    addBox(homeItems, boxMesh, [0.25, 0.18, 0.12], [-4.25, 1.65, -0.46], [0.76, 0.07, 0.08]);
    addBox(homeItems, boxMesh, [0.25, 0.18, 0.12], [-1.75, 1.65, -0.46], [0.76, 0.07, 0.08]);
    [-4.25, -1.75].forEach((x) => {
      [-0.4, 0.4].forEach((side) => {
        addBox(homeItems, boxMesh, [0.37, 0.25, 0.17], [x + side, 1.65, -0.64], [0.08, 0.86, 0.12]);
      });
      [-0.39, 0.39].forEach((vertical) => {
        addBox(homeItems, boxMesh, [0.37, 0.25, 0.17], [x, 1.65 + vertical, -0.64], [0.86, 0.08, 0.12]);
      });
    });
    addBox(homeItems, boxMesh, [0.4, 0.28, 0.19], [-3, 0.08, -0.65], [1.55, 0.12, 0.22]);
    addBox(homeItems, boxMesh, [0.4, 0.28, 0.19], [-3.95, 0.16, -0.62], [1.65, 0.22, 0.16]);
    addBox(homeItems, boxMesh, [0.4, 0.28, 0.19], [-2.05, 0.16, -0.62], [1.65, 0.22, 0.16]);
    addBox(homeItems, boxMesh, [0.42, 0.28, 0.19], [-3.48, 0.82, -0.66], [0.12, 1.7, 0.16]);
    addBox(homeItems, boxMesh, [0.42, 0.28, 0.19], [-2.52, 0.82, -0.66], [0.12, 1.7, 0.16]);
    addBox(homeItems, boxMesh, [0.42, 0.28, 0.19], [-3, 1.67, -0.66], [1.08, 0.14, 0.16]);
    addBox(homeItems, boxMesh, [0.51, 0.35, 0.23], [-3, 2.46, -0.42], [4.1, 0.12, 0.18]);
    addBox(homeItems, boxMesh, [0.35, 0.22, 0.14], [-1.7, 3.6, -2.7], [0.72, 1.4, 0.74]);
    addBox(homeItems, boxMesh, [0.55, 0.39, 0.24], [-1.7, 4.34, -2.7], [0.92, 0.16, 0.94]);
    [-0.2, 0, 0.2].forEach((offset) => {
      addBox(homeItems, boxMesh, [0.18, 0.12, 0.08], [-1.7 + offset, 3.58, -2.3], [0.055, 0.42, 0.03]);
      addBox(homeItems, boxMesh, [0.18, 0.12, 0.08], [-1.32, 3.58, -2.7 + offset], [0.03, 0.42, 0.055]);
    });
    [-1.96, -1.44].forEach((x) => {
      addBox(homeItems, boxMesh, [0.68, 0.47, 0.29], [x, 3.6, -2.29], [0.08, 1.4, 0.08]);
    });
    homeDoorKnob = addObject(homeItems, sphereMesh, [1, 0.72, 0.36], [-2.7, 0.82, -0.63], [0.08, 0.08, 0.05], [0, 0, 0], 1, 0.18);
    homeItems.slice(mainHouseStart).forEach((item) => {
      item.position[1] += mainHouseElevation;
    });

    addVillageHouse(homeItems, boxMesh, -11, -7.5, 0.82, [0.82, 0.62, 0.43], [0.57, 0.38, 0.24], [0.32, 0.2, 0.13]);
    addVillageHouse(homeItems, boxMesh, 5.5, -9, 0.84, [0.86, 0.68, 0.49], [0.58, 0.39, 0.25], [0.2, 0.34, 0.29]);
    addVillageHouse(homeItems, boxMesh, -13.5, -20, 1, [0.8, 0.6, 0.41], [0.55, 0.36, 0.23], [0.35, 0.23, 0.15]);
    addVillageHouse(homeItems, boxMesh, 10.5, -21.5, 0.94, [0.86, 0.66, 0.47], [0.6, 0.4, 0.26], [0.23, 0.37, 0.29]);
    addVillageHouse(homeItems, boxMesh, -1.5, -29, 0.78, [0.81, 0.59, 0.4], [0.55, 0.35, 0.22], [0.22, 0.34, 0.29]);
    addMarketStall(homeItems, meshes, 4.7, -5.3);
    addVillageWell(homeItems, meshes, -8.5, -5.4);

    [
      [-12, -6.5, 5.5], [8.2, -6.3, 5.3], [-16, -16.5, 6.2],
      [15.5, -16.8, 6], [1.5, -25.5, 5.8], [-8.5, -28, 5.4],
    ].forEach(([x, z, height]) => addDatePalm(homeItems, meshes, x, z, height));
    outsideFarmer = addPerson(homeItems, meshes, {
      x: 1.5,
      z: 0.6,
      scale: 1,
      robe: [0.73, 0.69, 0.56],
      scarf: [0.83, 0.77, 0.63],
      headwear: [0.1, 0.08, 0.06],
      trim: [0.59, 0.49, 0.34],
      role: "farmer",
      expression: "serious",
      groundY: -0.05,
    });
    homeCar = addCar(homeItems, meshes, [4.5, -0.05, 0.8]);
    villageItems = homeItems.slice();
    villageChief = addPerson(villageItems, meshes, {
      x: 0.8,
      z: -0.45,
      scale: 1.12,
      robe: [0.2, 0.29, 0.32],
      scarf: [0.88, 0.8, 0.65],
      headwear: [0.13, 0.11, 0.08],
      trim: [0.82, 0.64, 0.31],
      skin: [0.72, 0.52, 0.39],
      expression: "warm",
      groundY: homeDuneHeight(0.8, -0.45),
    });
    meetingFarmer = addPerson(villageItems, meshes, {
      x: -1.55,
      z: -0.15,
      scale: 1.02,
      robe: [0.76, 0.71, 0.58],
      scarf: [0.84, 0.77, 0.62],
      headwear: [0.16, 0.13, 0.1],
      trim: [0.61, 0.48, 0.31],
      role: "farmer",
      expression: "warm",
      groundY: homeDuneHeight(-1.55, -0.15),
    });
    const villageWoman = addPerson(villageItems, meshes, {
      x: 4.5,
      z: -4.4,
      scale: 0.94,
      robe: [0.51, 0.38, 0.27],
      scarf: [0.18, 0.33, 0.32],
      style: "woman",
      trim: [0.83, 0.65, 0.37],
      skin: [0.83, 0.61, 0.46],
      expression: "warm",
      groundY: homeDuneHeight(4.5, -4.4),
    });
    const villageChild = addPerson(villageItems, meshes, {
      x: -5.4,
      z: -4.2,
      scale: 0.66,
      robe: [0.72, 0.36, 0.2],
      scarf: [0.82, 0.62, 0.36],
      headwear: [0.82, 0.61, 0.36],
      style: "child",
      trim: [0.87, 0.68, 0.39],
      expression: "warm",
      groundY: homeDuneHeight(-5.4, -4.2),
    });
    const villageElder = addPerson(villageItems, meshes, {
      x: 8,
      z: -12,
      scale: 0.9,
      robe: [0.72, 0.62, 0.43],
      scarf: [0.85, 0.78, 0.64],
      headwear: [0.16, 0.12, 0.08],
      trim: [0.51, 0.39, 0.25],
      expression: "warm",
      groundY: homeDuneHeight(8, -12),
    });
    villagePeople = [villageChief, meetingFarmer, villageWoman, villageChild, villageElder];
    roamingAnimals = [
      addRoamingGoat(villageItems, meshes, {
        x: -7.6,
        z: -1.8,
        scale: 0.88,
        coatColor: [0.86, 0.77, 0.62],
        patchColor: [0.57, 0.4, 0.27],
        phase: 0.4,
        rangeX: 1.5,
        rangeZ: 0.8,
      }),
      addRoamingGoat(villageItems, meshes, {
        x: 7.7,
        z: -1.2,
        scale: 0.82,
        coatColor: [0.73, 0.55, 0.38],
        patchColor: [0.38, 0.25, 0.18],
        phase: 2.5,
        rangeX: 1.3,
        rangeZ: 0.9,
      }),
      addRoamingGoat(villageItems, meshes, {
        x: 8.6,
        z: -12,
        scale: 0.76,
        coatColor: [0.9, 0.83, 0.71],
        patchColor: [0.62, 0.48, 0.34],
        phase: 4.7,
        rangeX: 1.2,
        rangeZ: 1.4,
      }),
    ];

    addBox(interiorItems, boxMesh, [0.57, 0.39, 0.27], [0, 4.2, -5.2], [24, 12, 0.36]);
    addBox(interiorItems, boxMesh, [0.38, 0.27, 0.2], [0, -0.18, 0], [16, 0.36, 18]);
    for (let x = -7.2; x <= 7.2; x += 1.6) {
      addBox(interiorItems, boxMesh, [0.3, 0.2, 0.15], [x, 0.018, 0], [0.035, 0.035, 17.5]);
    }
    addBox(interiorItems, boxMesh, [0.49, 0.33, 0.23], [-7.8, 4, 0], [0.35, 10, 11]);
    addBox(interiorItems, boxMesh, [0.48, 0.32, 0.22], [7.8, 4, 0], [0.35, 10, 11]);
    addBox(interiorItems, boxMesh, [0.37, 0.24, 0.18], [0, 0.15, -4.95], [16, 0.24, 0.22]);
    addBox(interiorItems, boxMesh, [0.31, 0.2, 0.16], [0, 7.8, -5], [16, 0.25, 0.24]);
    [2.8, 6.25].forEach((y) => {
      addBox(interiorItems, boxMesh, [0.34, 0.22, 0.16], [0, y, -4.95], [16, 0.13, 0.2]);
    });
    addBox(interiorItems, boxMesh, [0.77, 0.48, 0.25], [3.7, 3.6, -4.92], [1.7, 1.45, 0.13]);
    addBox(interiorItems, boxMesh, [0.9, 0.64, 0.34], [3.7, 3.6, -4.8], [1.36, 1.1, 0.08]);
    addBox(interiorItems, boxMesh, [0.32, 0.2, 0.14], [3.7, 3.6, -4.72], [0.09, 1.1, 0.07]);
    addBox(interiorItems, boxMesh, [0.32, 0.2, 0.14], [3.7, 3.6, -4.72], [1.36, 0.09, 0.07]);
    addBox(interiorItems, boxMesh, [0.27, 0.17, 0.12], [0, 5.45, -1], [0.07, 1.8, 0.07]);
    addObject(interiorItems, coneMesh, [0.78, 0.47, 0.2], [0, 4.42, -1], [0.78, 0.38, 0.78]);
    addBox(interiorItems, boxMesh, [0.35, 0.15, 0.11], [0, 0.06, 1.4], [5.8, 0.1, 3.8]);
    addBox(interiorItems, boxMesh, [0.69, 0.42, 0.23], [0, 0.35, -2.2], [3, 0.5, 0.7]);

    const familyFarmer = addPerson(interiorItems, meshes, {
      x: -1.6,
      z: 0.2,
      scale: 1,
      robe: [0.76, 0.71, 0.58],
      scarf: [0.83, 0.77, 0.63],
      headwear: [0.1, 0.08, 0.06],
      trim: [0.59, 0.49, 0.34],
      role: "farmer",
      expression: "serious",
    });
    const wife = addPerson(interiorItems, meshes, {
      x: 1.2,
      z: -0.4,
      scale: 1.08,
      robe: [0.24, 0.4, 0.34],
      scarf: [0.63, 0.34, 0.22],
      style: "woman",
      trim: [0.75, 0.6, 0.4],
      skin: [0.83, 0.61, 0.46],
      expression: "warm",
    });
    const firstChild = addPerson(interiorItems, meshes, {
      x: -4,
      z: 0.25,
      scale: 0.64,
      robe: [0.58, 0.34, 0.22],
      scarf: [0.76, 0.54, 0.3],
      headwear: [0.78, 0.59, 0.35],
      style: "child",
      trim: [0.76, 0.56, 0.31],
    });
    const secondChild = addPerson(interiorItems, meshes, {
      x: 4.05,
      z: 0.35,
      scale: 0.7,
      robe: [0.3, 0.39, 0.34],
      scarf: [0.78, 0.58, 0.38],
      headwear: [0.78, 0.58, 0.38],
      style: "child",
      trim: [0.72, 0.55, 0.34],
    });
    interiorFarmer = familyFarmer;
    familyMembers = [familyFarmer, wife, firstChild, secondChild];
    wife.setPosition(1.2, -0.4);
    setGroupOpacity(interiorFarmer, 1);

    resize();
    cutscene.classList.add("webgl-ready");
    window.addEventListener("resize", resize);
    document.addEventListener("visibilitychange", () => {
      if (document.hidden && frameHandle !== null) {
        window.cancelAnimationFrame(frameHandle);
        frameHandle = null;
      } else if (!document.hidden && (!reduceMotion || activeStage === "explore")
        && ["road", "entering", "family", "goodbye", "leaving", "explore", "title", "chief"].includes(activeStage)) {
        frameHandle = window.requestAnimationFrame(animate);
      } else if (!document.hidden && activeStage !== "") {
        render(performance.now());
      }
    });
    canvas.addEventListener("webglcontextlost", (event) => {
      event.preventDefault();
      cutscene.classList.remove("webgl-ready");
      console.warn("The 3D cutscene context was lost; using the CSS fallback.");
    });

    window.journeyCutscene3D = { setStage, setSpeaker };
  } catch (error) {
    console.error("Could not build the 3D cutscene; using the CSS fallback.", error);
  }
})();

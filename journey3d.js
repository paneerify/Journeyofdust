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
      float specular = pow(max(dot(normal, halfDirection), 0.0), 28.0) * 0.16;
      vec3 ambient = mix(vec3(0.39, 0.44, 0.5), vec3(0.55, 0.45, 0.34), max(normal.y, 0.0));
      vec3 litColor = vColor * (ambient + diffuse * 0.52 + wrapLight * 0.12);
      float rim = pow(1.0 - max(dot(normal, viewDirection), 0.0), 3.0);
      litColor += vColor * specular + vColor * uEmission;
      litColor += vec3(1.0, 0.57, 0.31) * rim * 0.11;
      float luminance = dot(litColor, vec3(0.2126, 0.7152, 0.0722));
      vec3 shadowTint = vec3(0.94, 0.97, 1.04);
      vec3 highlightTint = vec3(1.06, 0.98, 0.88);
      litColor *= mix(shadowTint, highlightTint, smoothstep(0.12, 0.9, luminance));
      litColor = litColor / (vec3(1.0) + max(litColor - 0.78, 0.0) * 0.45);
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

  function pyramidGeometry() {
    const positions = [];
    const normals = [];
    const indices = [];
    const base = [
      [-0.5, -0.5, -0.5],
      [0.5, -0.5, -0.5],
      [0.5, -0.5, 0.5],
      [-0.5, -0.5, 0.5],
    ];
    const apex = [0, 0.5, 0];

    for (let side = 0; side < 4; side += 1) {
      const a = base[side];
      const b = base[(side + 1) % 4];
      const u = [b[0] - a[0], b[1] - a[1], b[2] - a[2]];
      const v = [apex[0] - a[0], apex[1] - a[1], apex[2] - a[2]];
      const normal = normalize([
        u[1] * v[2] - u[2] * v[1],
        u[2] * v[0] - u[0] * v[2],
        u[0] * v[1] - u[1] * v[0],
      ]);
      const offset = positions.length / 3;
      [a, b, apex].forEach((point) => {
        positions.push(point[0], point[1], point[2]);
        normals.push(normal[0], normal[1], normal[2]);
      });
      indices.push(offset, offset + 1, offset + 2);
    }

    const baseOffset = positions.length / 3;
    base.forEach((point) => {
      positions.push(point[0], point[1], point[2]);
      normals.push(0, -1, 0);
    });
    indices.push(baseOffset, baseOffset + 2, baseOffset + 1, baseOffset, baseOffset + 3, baseOffset + 2);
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
  let interiorItems = [];
  let familyMembers = [];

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
      model: new Float32Array(16),
      normal: new Float32Array(9),
    };
    list.push(object);
    return object;
  }

  function addBox(list, mesh, color, position, scale, rotation) {
    return addObject(list, mesh, color, position, scale, rotation);
  }

  function addCar(list, meshes, basePosition, hasDriver = false) {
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

  function addPerson(list, meshes, options) {
    const {
      x,
      z,
      scale,
      robe,
      scarf,
      style = "male",
      headwear = [0.75, 0.68, 0.55],
      trim = [0.54, 0.37, 0.22],
      skin = [0.72, 0.48, 0.33],
      expression = style === "child" ? "happy" : "calm",
      groundY = 0,
    } = options;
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
    robeObject = part(meshes.cone, robe, [0, 0.87, 0], [0.96, 1.62, 0.74]);
    const robeHeight = robeObject.scale[1];
    const shadow = part(meshes.sphere, [0.13, 0.09, 0.07], [0, 0.02, 0.04], [0.44, 0.025, 0.52]);
    shadow.alpha = 0.16;
    shadow.baseAlpha = 0.16;
    part(meshes.cylinder, skin, [0, 1.67, -0.015], [0.15, 0.19, 0.15]);
    part(meshes.sphere, skin, [0, 1.92, 0], [0.33, 0.39, 0.31]);
    part(meshes.sphere, skin, [-0.3, 1.92, 0], [0.07, 0.11, 0.08]);
    part(meshes.sphere, skin, [0.3, 1.92, 0], [0.07, 0.11, 0.08]);
    [-1, 1].forEach((side) => {
      const eye = part(meshes.sphere, [0.91, 0.78, 0.63], [side * 0.075, 1.99, 0.29], [0.075, 0.055, 0.028]);
      const iris = part(meshes.sphere, [0.25, 0.14, 0.09], [side * 0.075, 1.99, 0.318], [0.034, 0.042, 0.022]);
      const pupil = part(meshes.sphere, [0.035, 0.025, 0.02], [side * 0.075, 1.99, 0.34], [0.017, 0.027, 0.012]);
      part(meshes.sphere, [1, 0.92, 0.78], [side * 0.075 - 0.005, 2.002, 0.352], [0.009, 0.01, 0.006]);
      const brow = part(
        meshes.box,
        [0.24, 0.15, 0.11],
        [side * 0.078, 2.065, 0.27],
        [0.095, 0.022, 0.02],
        [0, 0, (expression === "serious" ? -side : side) * 0.12],
      );
      eyes.push({ eye, iris, pupil, brow, eyeHeight: eye.scale[1], irisHeight: iris.scale[1], pupilHeight: pupil.scale[1] });
    });
    part(meshes.sphere, skin, [0, 1.91, 0.3], [0.06, 0.075, 0.05]);
    const smile = expression === "happy" || expression === "warm" ? 1 : expression === "serious" ? -1 : 0;
    part(meshes.sphere, [0.19, 0.085, 0.065], [-0.045, 1.81 + smile * 0.012, 0.29], [0.036, 0.021, 0.018]);
    part(meshes.sphere, [0.19, 0.085, 0.065], [0, 1.798 - smile * 0.012, 0.305], [0.041, 0.019, 0.019]);
    part(meshes.sphere, [0.19, 0.085, 0.065], [0.045, 1.81 + smile * 0.012, 0.29], [0.036, 0.021, 0.018]);

    if (style === "woman") {
      part(meshes.sphere, scarf, [0, 2.08, -0.12], [0.43, 0.33, 0.23]);
      part(meshes.cone, scarf, [-0.3, 1.91, -0.015], [0.2, 0.53, 0.18], [0, 0, -0.08]);
      part(meshes.cone, scarf, [0.3, 1.91, -0.015], [0.2, 0.53, 0.18], [0, 0, 0.08]);
    } else if (style === "male") {
      part(meshes.sphere, scarf, [0, 2.18, -0.01], [0.42, 0.19, 0.41]);
      part(meshes.sphere, headwear, [0, 2.32, 0.01], [0.31, 0.045, 0.29]);
      part(meshes.cone, scarf, [-0.24, 1.96, -0.02], [0.16, 0.48, 0.17], [0, 0, -0.08]);
      part(meshes.cone, scarf, [0.24, 1.96, -0.02], [0.16, 0.48, 0.17], [0, 0, 0.08]);
    } else {
      part(meshes.sphere, scarf, [0, 2.18, -0.01], [0.39, 0.17, 0.38]);
      part(meshes.sphere, headwear, [0, 2.27, 0.02], [0.34, 0.09, 0.32]);
    }

    part(meshes.box, trim, [0, 1.14, 0.39], [0.075, 0.72, 0.035]);
    [1.36, 1.14, 0.92].forEach((y) => {
      part(meshes.sphere, [0.82, 0.68, 0.43], [0, y, 0.415], [0.028, 0.028, 0.024]);
    });

    leftArm = part(meshes.cylinder, robe, [-0.44, 1.34, 0.04], [0.16, 0.62, 0.16], [0, 0, -0.16]);
    rightArm = part(meshes.cylinder, robe, [0.44, 1.34, 0.04], [0.16, 0.62, 0.16], [0, 0, 0.16]);
    leftHand = part(meshes.sphere, skin, [-0.54, 1.04, 0.04], [0.13, 0.14, 0.13]);
    rightHand = part(meshes.sphere, skin, [0.54, 1.04, 0.04], [0.13, 0.14, 0.13]);
    part(meshes.box, [0.19, 0.13, 0.1], [-0.15, 0.045, 0.08], [0.18, 0.09, 0.28]);
    part(meshes.box, [0.19, 0.13, 0.1], [0.15, 0.045, 0.08], [0.18, 0.09, 0.28]);

    return {
      parts,
      x,
      z,
      scale,
      facing: 0,
      setPosition(nextX, nextZ, facing = this.facing) {
        this.x = nextX;
        this.z = nextZ;
        this.facing = facing;
        this.setPose();
      },
      setPose(walkPhase = 0, wavePhase = null, idlePhase = 0) {
        const idleSway = Math.sin(idlePhase);
        const leftArmAngle = wavePhase === null
          ? -0.16 - Math.sin(walkPhase) * 0.38 + idleSway * 0.075
          : -0.16;
        const rightArmAngle = wavePhase === null
          ? 0.16 + Math.sin(walkPhase) * 0.38 + Math.sin(idlePhase + 1.2) * 0.075
          : 2.1 + Math.sin(wavePhase) * 0.24;
        leftArm.rotation[2] = leftArmAngle;
        rightArm.rotation[2] = rightArmAngle;
        robeObject.scale[1] = robeHeight * (1 + idleSway * 0.009);
        const blink = Math.pow(Math.max(0, Math.cos(idlePhase * 0.8)), 24);
        eyes.forEach(({ eye, iris, pupil, eyeHeight, irisHeight, pupilHeight }) => {
          eye.scale[1] = eyeHeight * (1 - blink * 0.9);
          iris.scale[1] = irisHeight * (1 - blink * 0.9);
          pupil.scale[1] = pupilHeight * (1 - blink * 0.9);
        });

        const cosFacing = Math.cos(this.facing);
        const sinFacing = Math.sin(this.facing);
        const bob = Math.sin(idlePhase) * 0.018 + Math.abs(Math.sin(walkPhase * 2)) * 0.018;
        const positionLocal = (object, localX, localY, localZ) => {
          const scaledX = localX * scale;
          const scaledZ = localZ * scale;
          object.position[0] = this.x + scaledX * cosFacing + scaledZ * sinFacing;
          object.position[1] = groundY + localY * scale + bob;
          object.position[2] = this.z - scaledX * sinFacing + scaledZ * cosFacing;
          object.rotation[1] = this.facing;
        };
        parts.forEach(({ object, offset, baseRotation }) => {
          const localX = offset[0] * scale;
          const localZ = offset[2] * scale;
          object.position[0] = this.x + localX * cosFacing + localZ * sinFacing;
          object.position[1] = groundY + offset[1] * scale + bob;
          object.position[2] = this.z - localX * sinFacing + localZ * cosFacing;
          object.rotation[1] = baseRotation[1] + this.facing;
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
    const pixelRatio = Math.min(window.devicePixelRatio || 1, 1.25);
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
        gl.drawElements(gl.TRIANGLES, object.mesh.indexCount, gl.UNSIGNED_SHORT, 0);
      });
    }
    gl.depthMask(true);
    gl.enable(gl.BLEND);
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
      familyMembers.forEach((person, index) => {
        const wavePhase = activeStage === "goodbye" && person === interiorFarmer
          ? now * 0.01
          : null;
        person.setPose(0, wavePhase, now * 0.0018 + index * 1.4);
      });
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
      : activeStage === "family" || activeStage === "goodbye" ? Math.PI / 3.4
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
    if (!reduceMotion && ["road", "entering", "family", "goodbye", "leaving"].includes(activeStage)) {
      frameHandle = window.requestAnimationFrame(animate);
    }
  }

  function setStage(stage) {
    activeStage = stage;
    stageStartedAt = performance.now();
    if (stage === "arrival" || stage === "entering") {
      setHomeDoor(0);
      outsideFarmer.setPosition(1.5, 0.6);
      homeCar.setPosition(4.5, -0.05, 0.8, 0, 5);
      setGroupOpacity(homeCar, 1);
      setGroupOpacity(homeCar.driver, 0);
    }
    if (stage === "leaving") {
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
    if (!reduceMotion && ["road", "entering", "family", "goodbye", "leaving"].includes(stage) && !document.hidden) {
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
    const sphereMesh = createMesh(sphereGeometry(18, 12));
    const cylinderMesh = createMesh(coneGeometry(20, 1, 1));
    const coneMesh = createMesh(coneGeometry(18, 0.28, 0.5));
    const roofMesh = createMesh(pyramidGeometry());
    const roadTerrainMesh = createMesh(terrainGeometry(terrainHeight, -102, 38));
    const homeDunesMesh = createMesh(terrainGeometry(homeDuneHeight, -102, 38, 100));
    const meshes = { box: boxMesh, body: bodyMesh, sphere: sphereMesh, cylinder: cylinderMesh, cone: coneMesh };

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
    addBox(homeItems, boxMesh, [0.72, 0.53, 0.37], [-3, 1.25, -2.2], [4.1, 2.5, 3.2]);
    addObject(homeItems, roofMesh, [0.39, 0.22, 0.14], [-3, 3.0, -2.2], [5.1, 2.1, 4.1]);
    homeDoor = addBox(homeItems, boxMesh, [0.23, 0.15, 0.11], [-3, 0.78, -0.55], [0.88, 1.55, 0.12]);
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
    addBox(homeItems, boxMesh, [0.51, 0.35, 0.23], [-3, 2.46, -0.62], [4.1, 0.12, 0.18]);
    addBox(homeItems, boxMesh, [0.35, 0.22, 0.14], [-1.7, 3.6, -2.7], [0.56, 1.4, 0.6]);
    homeDoorKnob = addObject(homeItems, sphereMesh, [1, 0.72, 0.36], [-2.7, 0.82, -0.63], [0.08, 0.08, 0.05], [0, 0, 0], 1, 0.18);

    [
      [-8, 0.1, -3], [7, 0.1, -5], [-12, 0.1, -12], [12, 0.1, -14],
    ].forEach(([x, y, z]) => {
      const groundY = homeDuneHeight(x, z) + y;
      addObject(homeItems, coneMesh, [0.28, 0.3, 0.2], [x, groundY + 0.8, z], [0.38, 1.7, 0.38]);
      addObject(homeItems, sphereMesh, [0.27, 0.35, 0.23], [x, groundY + 1.65, z], [0.95, 0.55, 0.85]);
    });
    outsideFarmer = addPerson(homeItems, meshes, {
      x: 1.5,
      z: 0.6,
      scale: 1,
      robe: [0.73, 0.69, 0.56],
      scarf: [0.83, 0.77, 0.63],
      headwear: [0.1, 0.08, 0.06],
      trim: [0.59, 0.49, 0.34],
      expression: "serious",
      groundY: -0.05,
    });
    homeCar = addCar(homeItems, meshes, [4.5, -0.05, 0.8]);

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
      expression: "serious",
    });
    const wife = addPerson(interiorItems, meshes, {
      x: 1.2,
      z: -0.4,
      scale: 1.08,
      robe: [0.24, 0.4, 0.34],
      scarf: [0.34, 0.22, 0.16],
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
      } else if (!document.hidden && !reduceMotion && ["road", "entering", "family", "goodbye", "leaving"].includes(activeStage)) {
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

    window.journeyCutscene3D = { setStage };
  } catch (error) {
    console.error("Could not build the 3D cutscene; using the CSS fallback.", error);
  }
})();

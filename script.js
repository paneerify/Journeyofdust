const unityExperience = document.getElementById("unity-experience");
const unityCanvas = document.getElementById("unity-canvas");
const movementJoystick = document.getElementById("unity-joystick");
const drivingObjective = document.getElementById("unity-driving-objective");
const unityStatus = document.getElementById("unity-status");
const unityErrorPanel = document.getElementById("unity-load-error");
const unityErrorTitle = document.getElementById("unity-error-title");
const unityErrorDetail = document.getElementById("unity-error-detail");
const unityErrorHelp = document.getElementById("unity-error-help");
const unityRetry = document.getElementById("unity-retry");
let unityReady = false;
let unityFailed = false;
unityRetry.addEventListener("click", () => window.location.reload());
unityCanvas.addEventListener("contextmenu", (event) => event.preventDefault());
unityCanvas.addEventListener("keydown", (event) => {
  if (unityReady && event.key === "Tab") event.preventDefault();
  if (event.code === "KeyQ") {
    drivingObjective.hidden = true;
  }
});

let unityRuntimeRequested = false;

function showUnityError(error) {
  unityReady = false;
  unityFailed = true;
  releaseJoystick();
  movementJoystick.hidden = true;
  drivingObjective.hidden = true;
  unityStatus.textContent = "";
  const message = error instanceof Error ? error.message : String(error);
  unityErrorDetail.textContent = message;
  unityErrorHelp.textContent = /webgl|graphics context/i.test(message)
    ? "Use a WebGL 2 capable browser and device. If supported, enable hardware acceleration in your browser, restart it, and retry. Some virtual or remote browsers do not provide WebGL."
    : "Check your connection and retry. If the error persists, report this message to the game developer.";
  unityErrorPanel.hidden = false;
  unityErrorTitle.focus({ preventScroll: true });
  console.error("Could not start the Unity village.", error);
}

function launchUnityExperience() {
  if (window.location.protocol === "file:") {
    showUnityError(new Error("Open this game through HTTP(S), not from a local file. For local development, run python3 serve_preview.py."));
    return;
  }

  if (unityRuntimeRequested) {
    return;
  }
  unityRuntimeRequested = true;
  try {
    const probe = document.createElement("canvas");
    const gl = probe.getContext("webgl2");
    if (!gl) throw new Error("WebGL 2 is unavailable in this browser.");
    gl.getExtension("WEBGL_lose_context")?.loseContext();
  } catch (error) {
    showUnityError(error);
    return;
  }
  unityStatus.textContent = "Loading the village…";

  const loader = document.createElement("script");
  loader.src = "./web-unity/Build/WebGL.loader.js";
  loader.async = true;
  loader.addEventListener("error", () => {
    showUnityError(new Error("The Unity WebGL loader could not be downloaded."));
  }, { once: true });
  loader.addEventListener("load", () => {
    if (typeof window.createUnityInstance !== "function") {
      showUnityError(new Error("The Unity WebGL loader did not initialize."));
      return;
    }

    const config = {
      arguments: [],
      dataUrl: "./web-unity/Build/WebGL.data.gz",
      frameworkUrl: "./web-unity/Build/WebGL.framework.js.gz",
      codeUrl: "./web-unity/Build/WebGL.wasm.gz",
      streamingAssetsUrl: "./web-unity/StreamingAssets",
      companyName: "DefaultCompany",
      productName: "UnityDesktop",
      productVersion: "1.0",
      // Keep the Unity IMGUI HUD at CSS-pixel scale on high-DPI phones.
      devicePixelRatio: 1,
      showBanner(message, type) {
        if (type === "error") {
          showUnityError(new Error(message));
        } else if (type === "warning") {
          console.warn(message);
        }
      },
    };

    try {
      window.createUnityInstance(unityCanvas, config, (progress) => {
        if (!unityFailed) unityStatus.textContent = `Loading the village… ${Math.round(progress * 100)}%`;
      }).then(() => {
        if (unityFailed) return;
        unityReady = true;
        unityStatus.textContent = "";
        movementJoystick.hidden = !window.matchMedia("(pointer: coarse)").matches;
        drivingObjective.hidden = true; // Unity renders the current objective after startup.
        unityCanvas.focus({ preventScroll: true });
      }).catch(showUnityError);
    } catch (error) {
      showUnityError(error);
    }
  }, { once: true });
  document.body.appendChild(loader);
}

const joystickKeyCodes = {
  KeyW: 87,
  KeyA: 65,
  KeyS: 83,
  KeyD: 68,
  ShiftLeft: 16,
};
const joystickPressedKeys = new Set();
let joystickPointerId = null;

function setJoystickKeys(x, y) {
  const nextKeys = new Set();
  const magnitude = Math.hypot(x, y);
  if (y > 0.18) nextKeys.add("KeyW");
  if (y < -0.18) nextKeys.add("KeyS");
  if (x < -0.18) nextKeys.add("KeyA");
  if (x > 0.18) nextKeys.add("KeyD");
  if (y > 0.18 && magnitude > 0.7) nextKeys.add("ShiftLeft");

  for (const code of joystickPressedKeys) {
    if (!nextKeys.has(code)) {
      dispatchJoystickKey(code, "keyup");
      joystickPressedKeys.delete(code);
    }
  }
  for (const code of nextKeys) {
    if (!joystickPressedKeys.has(code)) {
      dispatchJoystickKey(code, "keydown");
      joystickPressedKeys.add(code);
    }
  }
}

function dispatchJoystickKey(code, type) {
  const key = code === "ShiftLeft" ? "Shift" : code.slice(-1).toLowerCase();
  const keyCode = joystickKeyCodes[code];
  unityCanvas.dispatchEvent(new KeyboardEvent(type, {
    bubbles: true,
    cancelable: true,
    code,
    key,
    keyCode,
    which: keyCode,
  }));
}

function updateJoystickFromPointer(clientX, clientY) {
  const bounds = movementJoystick.getBoundingClientRect();
  const radius = bounds.width * 0.36;
  const rawX = (clientX - (bounds.left + bounds.width / 2)) / radius;
  const rawY = ((bounds.top + bounds.height / 2) - clientY) / radius;
  const magnitude = Math.hypot(rawX, rawY);
  const scale = magnitude > 1 ? 1 / magnitude : 1;
  const x = rawX * scale;
  const y = rawY * scale;
  const travel = bounds.width * 0.3;
  movementJoystick.style.setProperty("--stick-x", `${x * travel}px`);
  movementJoystick.style.setProperty("--stick-y", `${-y * travel}px`);
  setJoystickKeys(x, y);
}

function releaseJoystick() {
  joystickPointerId = null;
  movementJoystick.classList.remove("is-active");
  movementJoystick.style.setProperty("--stick-x", "0px");
  movementJoystick.style.setProperty("--stick-y", "0px");
  setJoystickKeys(0, 0);
}

movementJoystick.addEventListener("pointerdown", (event) => {
  event.preventDefault();
  if (!unityReady || joystickPointerId !== null) return;
  joystickPointerId = event.pointerId;
  movementJoystick.classList.add("is-active");
  movementJoystick.setPointerCapture(event.pointerId);
  unityCanvas.focus({ preventScroll: true });
  updateJoystickFromPointer(event.clientX, event.clientY);
});
movementJoystick.addEventListener("pointermove", (event) => {
  if (event.pointerId === joystickPointerId) {
    event.preventDefault();
    updateJoystickFromPointer(event.clientX, event.clientY);
  }
});
movementJoystick.addEventListener("pointerup", (event) => {
  if (event.pointerId === joystickPointerId) releaseJoystick();
});
movementJoystick.addEventListener("pointercancel", (event) => {
  if (event.pointerId === joystickPointerId) releaseJoystick();
});
movementJoystick.addEventListener("lostpointercapture", (event) => {
  if (event.pointerId === joystickPointerId) releaseJoystick();
});
window.addEventListener("blur", releaseJoystick);
document.addEventListener("visibilitychange", () => {
  if (document.hidden) releaseJoystick();
});
unityCanvas.addEventListener("webglcontextlost", () => {
  showUnityError(new Error("The WebGL graphics context was lost. Retry loading the game."));
});

// Full-screen weather events are driven by the Unity weather system through JourneyDustFx.jslib.
const eventFx = document.createElement("div");
eventFx.className = "event-fx";
eventFx.setAttribute("aria-hidden", "true");
eventFx.innerHTML = `
  <div class="event-fx__tint"></div>
  <div class="event-fx__clouds"></div>
  <div class="event-fx__ground"></div>
  <div class="event-fx__particles"></div>
`;
// Unity draws its HUD inside the canvas. Limit the DOM overlay to a subtle
// peripheral vignette so weather cannot cover controls or lesson text.
eventFx.style.setProperty("pointer-events", "none");
eventFx.style.setProperty("filter", "none", "important");
eventFx.style.setProperty("mask-image", "radial-gradient(ellipse at center, transparent 0%, transparent 52%, black 100%)");
eventFx.style.setProperty("mix-blend-mode", "normal");
unityExperience.appendChild(eventFx);
const eventFxParticles = eventFx.querySelector(".event-fx__particles");
let eventFxClearTimer = null;
let eventFxShakeTimer = null;

function buildEventFxParticles(kind) {
  eventFxParticles.replaceChildren();
  const counts = { drought: 10, heatwave: 12, sandstorm: 40, rain: 44, dew: 16, salty: 20, pump: 8 };
  const count = counts[kind] || 0;
  const fragment = document.createDocumentFragment();
  for (let i = 0; i < count; i += 1) {
    const particle = document.createElement("i");
    const size = kind === "rain"
      ? 12 + Math.random() * 22
      : kind === "heatwave" || kind === "pump"
        ? 2 + Math.random() * 5
        : kind === "dew"
          ? 3 + Math.random() * 8
          : 2 + Math.random() * 7;
    particle.style.setProperty("--x", `${Math.random() * 110 - 5}%`);
    particle.style.setProperty("--y", `${Math.random() * 100}%`);
    particle.style.setProperty("--s", `${size.toFixed(1)}px`);
    particle.style.setProperty("--d", `${(kind === "rain" ? 0.75 : kind === "sandstorm" ? 1.5 : 5) + Math.random() * (kind === "rain" ? 0.55 : kind === "sandstorm" ? 1.8 : 5)}s`);
    particle.style.setProperty("--delay", `${-Math.random() * 9}s`);
    particle.style.setProperty("--drift", `${Math.random() * 28 - 14}vw`);
    particle.style.setProperty("--spin", `${Math.random() * 360}deg`);
    fragment.appendChild(particle);
  }
  eventFxParticles.appendChild(fragment);
}

function showEventFx(kind) {
  if (eventFxClearTimer !== null) {
    window.clearTimeout(eventFxClearTimer);
    eventFxClearTimer = null;
  }
  eventFx.dataset.kind = kind;
  eventFx.className = "event-fx";
  buildEventFxParticles(kind);
  // Force a style flush so the same visual can replay cleanly.
  void eventFx.offsetWidth;
  eventFx.classList.add("is-active", `is-${kind}`);
  eventFx.style.setProperty("opacity", "0.16", "important");
}

function hideEventFx() {
  eventFx.classList.remove("is-active", "is-shaking");
  eventFx.style.setProperty("opacity", "0", "important");
  eventFxClearTimer = window.setTimeout(() => {
    eventFxClearTimer = null;
    if (!eventFx.classList.contains("is-active")) {
      eventFx.className = "event-fx";
      eventFxParticles.replaceChildren();
    }
  }, 900);
}

function shakeEventFx(strength) {
  if (!eventFx.classList.contains("is-active")) return;
  eventFx.style.setProperty("--shake", String(Math.max(0.4, Number(strength) || 1)));
  eventFx.classList.remove("is-shaking");
  void eventFx.offsetWidth;
  eventFx.classList.add("is-shaking");
  if (eventFxShakeTimer !== null) window.clearTimeout(eventFxShakeTimer);
  eventFxShakeTimer = window.setTimeout(() => {
    eventFxShakeTimer = null;
    eventFx.classList.remove("is-shaking");
  }, 700);
}

window.JourneyDustFX = { show: showEventFx, hide: hideEventFx, shake: shakeEventFx };


// Restored Haima arrival from the historical title-screen design.
const titleScreen = document.querySelector(".title-screen");
const embarkButton = titleScreen.querySelector('[data-action="embark"]');
const skipIntro = document.getElementById("startup-skip");
const caption = document.getElementById("arrival-caption-text");
const announcement = document.getElementById("arrival-caption-announcement");
const arrivalMessage = "Welcome to Haima. Your family needs food tonight. Choose seeds, protect your crops, and learn how biotechnology and farming practices help each challenge.";
const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
let arrivalTimer = null;
let introStage = "title";
function startGame() {
  if (introStage === "game") return;
  introStage = "game";
  window.clearTimeout(arrivalTimer);
  titleScreen.hidden = true;
  titleScreen.inert = true;
  unityExperience.hidden = false;
  unityExperience.setAttribute("aria-hidden", "false");
  launchUnityExperience();
}
function finishArrival() {
  if (introStage !== "arrival") return;
  introStage = "ready";
  titleScreen.classList.remove("is-cutscene");
  titleScreen.classList.add("is-arrival-complete");
  embarkButton.querySelector("span").textContent = "Continue journey";
  embarkButton.disabled = false;
  embarkButton.focus({ preventScroll: true });
  arrivalTimer = window.setTimeout(startGame, 3000);
}
embarkButton.addEventListener("click", () => {
  if (introStage === "ready") { startGame(); return; }
  if (introStage !== "title") return;
  introStage = "arrival";
  embarkButton.disabled = true;
  titleScreen.classList.remove("is-start-screen");
  titleScreen.classList.add("is-cutscene");
  caption.textContent = arrivalMessage;
  announcement.textContent = arrivalMessage;
  arrivalTimer = window.setTimeout(finishArrival, reduceMotion ? 500 : 6000);
});
skipIntro.addEventListener("click", startGame);


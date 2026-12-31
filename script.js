const canvas = document.getElementById("dust-canvas");
const context = canvas.getContext("2d");
const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
const titleScreen = document.querySelector(".title-screen");
const dustFrameInterval = 1000 / 30;
const embarkButton = document.querySelector('.menu-button[data-action="embark"]');
const embarkLabel = embarkButton.querySelector("span");
const caption = document.getElementById("arrival-caption-text");
const captionAnnouncement = document.getElementById("arrival-caption-announcement");
const arrivalMessage = "Welcome to Haima, where every seed is full of opportunities and challenges.";
const arrivalDuration = reduceMotion ? 500 : 10000;
const journeyCutscene = document.getElementById("journey-cutscene");
const journeyOpening = document.getElementById("journey-opening");
const villageChiefContinueButton = document.querySelector(".village-chief-continue");
const unityExperience = document.getElementById("unity-experience");
const unityCanvas = document.getElementById("unity-canvas");
const movementJoystick = document.getElementById("unity-joystick");
const drivingObjective = document.getElementById("unity-driving-objective");
const unityStatus = document.getElementById("unity-status");
let drivingObjectiveDismissed = false;
unityCanvas.addEventListener("contextmenu", (event) => event.preventDefault());
unityCanvas.addEventListener("keydown", (event) => {
  if (event.key === "Tab") {
    event.preventDefault();
  }
  if (event.code === "KeyQ" && !drivingObjectiveDismissed) {
    drivingObjectiveDismissed = true;
    drivingObjective.hidden = true;
  }
});
const exploreControls = document.getElementById("explore-controls");
const exploreTalkButton = document.getElementById("explore-talk");
const storyDialogue = document.getElementById("story-dialogue");
const storySpeaker = document.getElementById("story-speaker");
const storyText = document.getElementById("story-text");
const dialogueLines = [
  { speaker: "Farmer", text: "I need to meet the Village chief today." },
  { speaker: "Wife", text: "Why, dear?" },
  { speaker: "Farmer", text: "He is going to assign me a new plot of land where I can farm." },
  { speaker: "Wife", text: "Oh, dear! This could be our chance to build a life here." },
  { speaker: "Farmer", text: "I need to make careful choices in this harsh region, or we might fail." },
  { speaker: "Wife", text: "Do well, love." },
];
const chiefDialogueLines = [
  { speaker: "Village Chief", text: "Welcome to Haima. Our oasis has room for a family ready to work." },
  { speaker: "Farmer", text: "We will care for the land and be good neighbors." },
  { speaker: "Village Chief", text: "Then the fertile plot by the palms is yours. May your first harvest be plentiful." },
];
const journeyTimings = reduceMotion
  ? { drive: 900, arrival: 500, entering: 500, goodbye: 1600, leaving: 1400, fade: 850 }
  : { drive: 7800, arrival: 2200, entering: 1700, goodbye: 2600, leaving: 7600, fade: 1500 };
let arrivalComplete = false;
let journeyStarted = false;
let chiefMeetingStarted = false;
let unityRuntimeRequested = false;
let exploreContinueResolve = null;
let arrivalTimer;
let typingTimer;

function wait(duration) {
  return new Promise((resolve) => window.setTimeout(resolve, duration));
}

function dialogueDuration(line) {
  const minimumDuration = line === dialogueLines[0] ? 4200 : 3000;
  return Math.max(minimumDuration, Math.min(6200, line.text.split(/\s+/).length * 240));
}

const sunriseMilestones = {
  road: [0.18, journeyTimings.drive],
  arrival: [0.28, journeyTimings.arrival],
  entering: [0.38, journeyTimings.entering],
  family: [0.62, dialogueLines.reduce((total, line) => total + dialogueDuration(line), 0)],
  goodbye: [0.7, journeyTimings.goodbye],
  leaving: [0.9, journeyTimings.leaving],
  fading: [0.96, journeyTimings.fade],
  title: [0.96, 0],
  chief: [1, chiefDialogueLines.reduce((total, line) => total + dialogueDuration(line), 0)],
};
let sunriseProgress = 0;
let sunriseFrame = null;

function colorBetween(start, end, progress) {
  const channels = start.map((value, index) => Math.round(value + (end[index] - value) * progress));
  return `rgb(${channels.join(", ")})`;
}

function setSunriseProgress(progress) {
  sunriseProgress = Math.max(0, Math.min(1, progress));
  const sunY = 25 - sunriseProgress * 14;
  const sunScale = 0.74 + sunriseProgress * 0.04;
  journeyCutscene.style.setProperty("--sun-x", "50%");
  journeyCutscene.style.setProperty("--sun-y", `${sunY}%`);
  journeyCutscene.style.setProperty("--sun-scale", sunScale.toFixed(3));
  journeyCutscene.style.setProperty("--sun-glow", `rgba(255, 153, 99, ${0.2 + sunriseProgress * 0.28})`);
  journeyCutscene.style.setProperty("--sky-top", colorBetween([61, 58, 84], [108, 121, 158], sunriseProgress));
  journeyCutscene.style.setProperty("--sky-mid", colorBetween([150, 94, 112], [235, 155, 132], sunriseProgress));
  journeyCutscene.style.setProperty("--sky-horizon", colorBetween([232, 104, 76], [255, 207, 135], sunriseProgress));
}

function animateSunriseTo(target, duration) {
  if (sunriseFrame !== null) {
    window.cancelAnimationFrame(sunriseFrame);
    sunriseFrame = null;
  }
  if (reduceMotion || duration <= 0) {
    setSunriseProgress(target);
    return;
  }

  const start = sunriseProgress;
  const startedAt = performance.now();
  const animate = (now) => {
    const rawProgress = Math.min(1, (now - startedAt) / duration);
    const easedProgress = 1 - Math.pow(1 - rawProgress, 3);
    setSunriseProgress(start + (target - start) * easedProgress);
    if (rawProgress < 1) {
      sunriseFrame = window.requestAnimationFrame(animate);
    } else {
      sunriseFrame = null;
    }
  };
  sunriseFrame = window.requestAnimationFrame(animate);
}

setSunriseProgress(0);

function setJourneyStage(stage) {
  journeyCutscene.dataset.stage = stage;
  const sunriseMilestone = sunriseMilestones[stage];
  if (sunriseMilestone !== undefined) {
    animateSunriseTo(sunriseMilestone[0], sunriseMilestone[1]);
  }
  if (window.journeyCutscene3D !== undefined) {
    window.journeyCutscene3D.setStage(stage);
  }
}

function setJourneySpeaker(speaker) {
  storyDialogue.dataset.speaker = speaker.toLowerCase();
  if (window.journeyCutscene3D !== undefined) {
    window.journeyCutscene3D.setSpeaker(speaker);
  }
}

function waitForExploreContinue() {
  return new Promise((resolve) => {
    exploreContinueResolve = resolve;
  });
}

function showUnityError(error) {
  const message = error instanceof Error ? error.message : String(error);
  unityStatus.textContent = `The village couldn't load: ${message}`;
  console.error("Could not start the Unity village.", error);
}

function launchUnityExperience() {
  unityExperience.hidden = false;
  unityExperience.setAttribute("aria-hidden", "false");
  titleScreen.inert = true;
  titleScreen.setAttribute("aria-hidden", "true");
  titleScreen.classList.add("is-story-complete");
  journeyCutscene.classList.remove("is-active");
  journeyCutscene.setAttribute("aria-hidden", "true");
  setJourneyStage("unity");

  if (window.location.protocol === "file:") {
    unityStatus.textContent = "Run python3 serve_preview.py from the project folder, then open http://127.0.0.1:8767/";
    return;
  }

  if (unityRuntimeRequested) {
    return;
  }
  unityRuntimeRequested = true;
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
        unityStatus.textContent = `Loading the village… ${Math.round(progress * 100)}%`;
      }).then(() => {
        unityStatus.textContent = "";
        unityCanvas.focus({ preventScroll: true });
      }).catch(showUnityError);
    } catch (error) {
      showUnityError(error);
    }
  }, { once: true });
  document.body.appendChild(loader);
}

function continueFromExplore() {
  if (journeyCutscene.dataset.stage !== "explore" || exploreContinueResolve === null) {
    return;
  }

  exploreControls.hidden = true;
  const resolve = exploreContinueResolve;
  exploreContinueResolve = null;
  resolve();
}

async function beginJourneyCutscene() {
  if (journeyStarted) {
    return;
  }

  journeyStarted = true;
  embarkButton.disabled = true;
  titleScreen.inert = true;
  titleScreen.setAttribute("aria-hidden", "true");
  titleScreen.classList.add("is-story-complete");
  journeyCutscene.setAttribute("aria-hidden", "false");
  journeyCutscene.classList.add("is-active");

  if (animationFrame !== null) {
    cancelAnimationFrame(animationFrame);
    animationFrame = null;
  }

  journeyCutscene.dataset.stage = "opening";
  journeyOpening.hidden = false;
  journeyOpening.setAttribute("aria-hidden", "false");
  journeyOpening.classList.add("is-visible");
  await wait(reduceMotion ? 100 : 1600);
  journeyOpening.classList.add("is-dark");
  await wait(reduceMotion ? 100 : 1300);
  journeyOpening.classList.add("has-text");
  await wait(reduceMotion ? 100 : 5600);
  journeyOpening.classList.remove("has-text");
  await wait(reduceMotion ? 100 : 750);
  launchUnityExperience();
}

async function beginVillageChiefMeeting() {
  if (chiefMeetingStarted) {
    return;
  }

  chiefMeetingStarted = true;
  villageChiefContinueButton.disabled = true;
  setJourneyStage("chief");

  for (const line of chiefDialogueLines) {
    setJourneySpeaker(line.speaker);
    storySpeaker.textContent = line.speaker;
    storyText.textContent = line.text;
    await wait(dialogueDuration(line));
  }

  await wait(900);
  launchUnityExperience();
}

function typeArrivalCaption(index = 0) {
  const nextIndex = index + 1;
  caption.textContent = arrivalMessage.slice(0, nextIndex);
  if (nextIndex < arrivalMessage.length) {
    typingTimer = window.setTimeout(() => typeArrivalCaption(nextIndex), 42);
  }
}

function finishArrival() {
  window.clearTimeout(arrivalTimer);
  window.clearTimeout(typingTimer);
  arrivalComplete = true;
  embarkButton.disabled = false;
  embarkLabel.textContent = "Continue journey";
  titleScreen.classList.remove("is-cutscene");
  titleScreen.classList.add("is-arrival-complete");
}

function beginArrival() {
  embarkButton.disabled = true;
  caption.textContent = "";
  captionAnnouncement.textContent = arrivalMessage;
  if (reduceMotion) {
    caption.textContent = arrivalMessage;
  } else {
    typeArrivalCaption();
  }
  titleScreen.classList.remove("is-start-screen");
  titleScreen.classList.add("is-cutscene");
  arrivalTimer = window.setTimeout(finishArrival, arrivalDuration);
}

let particles = [];
let animationFrame = null;
let lastDustFrame = 0;
let titleBounds = null;
let pointerFrame = null;
let pointerX = 0;
let pointerY = 0;

function resizeCanvas() {
  const ratio = Math.min(window.devicePixelRatio || 1, 2);
  canvas.width = Math.floor(window.innerWidth * ratio);
  canvas.height = Math.floor(window.innerHeight * ratio);
  canvas.style.width = `${window.innerWidth}px`;
  canvas.style.height = `${window.innerHeight}px`;
  context.setTransform(ratio, 0, 0, ratio, 0, 0);

  const count = reduceMotion
    ? 10
    : Math.min(32, Math.max(10, Math.floor(window.innerWidth / 40)));
  particles = Array.from({ length: count }, () => createParticle(true));
}

function createParticle(randomY = false) {
  const x = Math.random() * window.innerWidth;
  const sunriseGlow = x / Math.max(window.innerWidth, 1);
  const red = Math.floor(226 + 27 * (1 - sunriseGlow));
  const green = Math.floor(211 - 23 * sunriseGlow);
  const blue = Math.floor(169 - 38 * sunriseGlow);
  const alpha = Math.random() * 0.38 + 0.08;

  return {
    x,
    y: randomY ? Math.random() * window.innerHeight : window.innerHeight + 20,
    radius: Math.random() * 1.5 + 0.3,
    speed: Math.random() * 0.18 + 0.04,
    drift: (Math.random() - 0.5) * 0.12,
    color: `rgba(${red}, ${green}, ${blue}, ${alpha})`,
  };
}

function drawDust(timestamp = performance.now()) {
  animationFrame = null;

  if (document.hidden) {
    return;
  }

  if (!reduceMotion && timestamp - lastDustFrame < dustFrameInterval) {
    animationFrame = requestAnimationFrame(drawDust);
    return;
  }

  lastDustFrame = timestamp;
  context.clearRect(0, 0, window.innerWidth, window.innerHeight);

  for (let index = 0; index < particles.length; index += 1) {
    const particle = particles[index];
    particle.y -= particle.speed;
    particle.x += particle.drift;

    if (particle.y < -20 || particle.x < -20 || particle.x > window.innerWidth + 20) {
      particles[index] = createParticle(false);
    }

    context.beginPath();
    context.arc(particle.x, particle.y, particle.radius, 0, Math.PI * 2);
    context.fillStyle = particle.color;
    context.fill();
  }

  if (!reduceMotion) {
    animationFrame = requestAnimationFrame(drawDust);
  }
}

resizeCanvas();
drawDust();
window.addEventListener("resize", () => {
  resizeCanvas();
  if (titleBounds !== null) {
    titleBounds = titleScreen.getBoundingClientRect();
  }
  if (reduceMotion) {
    drawDust();
  }
});

document.addEventListener("visibilitychange", () => {
  if (document.hidden && animationFrame !== null) {
    cancelAnimationFrame(animationFrame);
    animationFrame = null;
  } else if (!document.hidden && !reduceMotion && animationFrame === null) {
    drawDust();
  }
});

if (!reduceMotion && window.matchMedia("(pointer: fine)").matches) {
  titleBounds = titleScreen.getBoundingClientRect();

  titleScreen.addEventListener("pointermove", (event) => {
    pointerX = event.clientX;
    pointerY = event.clientY;

    if (pointerFrame === null) {
      pointerFrame = requestAnimationFrame(() => {
        pointerFrame = null;
        const x = ((pointerX - titleBounds.left) / titleBounds.width - 0.5) * 2;
        const y = ((pointerY - titleBounds.top) / titleBounds.height - 0.5) * 2;

        titleScreen.style.setProperty("--far-x", `${-x * 5}px`);
        titleScreen.style.setProperty("--far-y", `${-y * 2}px`);
        titleScreen.style.setProperty("--middle-x", `${-x * 10}px`);
        titleScreen.style.setProperty("--middle-y", `${-y * 4}px`);
        titleScreen.style.setProperty("--near-x", `${-x * 16}px`);
        titleScreen.style.setProperty("--near-y", `${-y * 7}px`);
      });
    }
  });

  titleScreen.addEventListener("pointerleave", () => {
    if (pointerFrame !== null) {
      cancelAnimationFrame(pointerFrame);
      pointerFrame = null;
    }
    titleScreen.style.setProperty("--far-x", "0px");
    titleScreen.style.setProperty("--far-y", "0px");
    titleScreen.style.setProperty("--middle-x", "0px");
    titleScreen.style.setProperty("--middle-y", "0px");
    titleScreen.style.setProperty("--near-x", "0px");
    titleScreen.style.setProperty("--near-y", "0px");
  });
}

embarkButton.addEventListener("click", () => {
  if (arrivalComplete) {
    beginJourneyCutscene();
  } else {
    beginArrival();
  }
});

villageChiefContinueButton.addEventListener("click", () => {
  beginVillageChiefMeeting();
});

exploreTalkButton.addEventListener("click", continueFromExplore);
window.addEventListener("journey:explore-confirm", continueFromExplore);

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
  if (joystickPointerId !== null) return;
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
window.addEventListener("blur", releaseJoystick);

// Full-screen weather events are driven by the Unity weather system through JourneyDustFx.jslib.
const eventFx = document.createElement("div");
eventFx.className = "event-fx";
eventFx.setAttribute("aria-hidden", "true");
eventFx.innerHTML = `
  <div class="event-fx__tint"></div>
  <div class="event-fx__sun"></div>
  <div class="event-fx__shimmer"></div>
  <div class="event-fx__clouds"></div>
  <div class="event-fx__rainbow"></div>
  <div class="event-fx__ground"></div>
  <div class="event-fx__particles"></div>
  <div class="event-fx__goat"><span>🐐</span><i></i><i></i><i></i></div>
  <div class="event-fx__sign">⚠ PUMP BROKEN</div>
`;
unityExperience.appendChild(eventFx);
const eventFxParticles = eventFx.querySelector(".event-fx__particles");
const eventFxSun = eventFx.querySelector(".event-fx__sun");
let eventFxClearTimer = null;
let eventFxShakeTimer = null;

function buildEventFxParticles(kind) {
  eventFxParticles.replaceChildren();
  const counts = { heatwave: 46, sandstorm: 150, rain: 130, dew: 60, salty: 85, pump: 26 };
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
}

function hideEventFx() {
  eventFx.classList.remove("is-active", "is-shaking");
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

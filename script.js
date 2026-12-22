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
const storyDialogue = document.getElementById("story-dialogue");
const storySpeaker = document.getElementById("story-speaker");
const storyText = document.getElementById("story-text");
const dialogueLines = [
  { speaker: "Farmer", text: "I need to meet the Village chief today." },
  { speaker: "Wife", text: "Why, dear?" },
  { speaker: "Farmer", text: "He is going to assign me a new plot of land on which i should farm." },
  { speaker: "Wife", text: "Oh dear! This could be our way of life!" },
  { speaker: "Farmer", text: "Yes, but i need to make the right decisions in this harsh region, or i might fail." },
  { speaker: "Wife", text: "Do well, love." },
];
const journeyTimings = reduceMotion
  ? { drive: 900, arrival: 500, entering: 500, goodbye: 1600, leaving: 1400, fade: 850 }
  : { drive: 7800, arrival: 2200, entering: 1700, goodbye: 2600, leaving: 7600, fade: 1500 };
let arrivalComplete = false;
let journeyStarted = false;
let arrivalTimer;
let typingTimer;

function wait(duration) {
  return new Promise((resolve) => window.setTimeout(resolve, duration));
}

function setJourneyStage(stage) {
  journeyCutscene.dataset.stage = stage;
  if (window.journeyCutscene3D !== undefined) {
    window.journeyCutscene3D.setStage(stage);
  }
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
  setJourneyStage("road");

  if (animationFrame !== null) {
    cancelAnimationFrame(animationFrame);
    animationFrame = null;
  }

  await wait(journeyTimings.drive);
  setJourneyStage("arrival");
  await wait(journeyTimings.arrival);
  setJourneyStage("entering");
  await wait(journeyTimings.entering);
  setJourneyStage("family");

  for (const line of dialogueLines) {
    storyDialogue.dataset.speaker = line.speaker.toLowerCase();
    storySpeaker.textContent = line.speaker;
    storyText.textContent = line.text;
    const readingDuration = Math.max(3000, Math.min(6200, line.text.split(/\s+/).length * 240));
    await wait(readingDuration);
  }

  setJourneyStage("goodbye");
  await wait(journeyTimings.goodbye);
  setJourneyStage("leaving");
  await wait(journeyTimings.leaving);
  setJourneyStage("fading");
  await wait(journeyTimings.fade);
  setJourneyStage("title");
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
  const ratio = Math.min(window.devicePixelRatio || 1, 1.25);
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

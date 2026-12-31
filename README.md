# Journey of Dust

A browser-playable story game set in the Omani desert. You arrive in **Haima** (320 km from Adam) as a farmer trying to make it home with harvested crops and a well-fed family in 50°C+ heat — with just hope.

The game starts as an animated browser story (title screen, journey cutscene, village exploration and family dialogue), then transitions seamlessly into a playable **Unity WebGL** village: drive the SUV, walk the souq, collect seed trays and a watering can, and talk to your family and the village chief. The village chief opens the game with a three-step farming tutorial, then helps you choose a crop, a biotech seed and two biotech tools before you set out.

## Quick start

```bash
python3 serve_preview.py
```

Then open <http://127.0.0.1:8767/> and click **Begin expedition**.

> Do not open `index.html` directly as a `file://` URL — browsers require HTTP to load the Unity WebGL player. The preview server also supplies the gzip `Content-Encoding` headers required by the compressed Unity build in `web-unity/Build`.

## Weather events and Haima life

The farming day includes two guaranteed weather events. **Event 1** arrives two game hours after the first seed starts growing and is equally likely to be a **Heatwave** (crop health drains; Shade Net or Mulch reduces the damage) or a **Sandstorm** (drip pipes block, so watering is far less effective). **Event 2** follows after Event 1 and is equally likely to be **Rain** (free water and crop health), **Morning Dew** (saved water), **Goat Eats Crop** (Fence protects the crop), **Pump Broke / Drought** (repair the pump on screen to restore water), or **Salty Water** (Saline Seed reduces the damage). The Village Chief appears before each event with a rude line and a hint. If a crop is about to be lost during an event, he secretly reduces the damage by 10% once, and the end screen carries his P.S. Good events show a full-screen visual effect; bad events end with “This is real life in Haima. Farmers face this every season.”

The game synthesizes its normal loop, event music, ambient weather and UI/farming sound effects in code. The Suno links supplied for the soundtrack cannot be streamed by the WebGL build without an authenticated Suno session, so they are not loaded directly; the generated loops are the offline fallback.

| Cue | Suno reference |
|---|---|
| Normal gameplay loop | <https://suno.com/s/1QQOePfaSykmLEW4> |
| Event 1: Heatwave / Sandstorm | <https://suno.com/s/2pyrB1sLwkGDSYyp> |
| Event 2: Rain | <https://suno.com/s/K6BYyd7UspWkGrTn> |
| Event 2: Morning Dew | <https://suno.com/s/yx8BCA7xNokRhlME> |
| Event 2: Goat Eats Crop | <https://suno.com/s/m7l4KiWi5xf6olMt> |
| Event 2: Pump Broke / Drought | <https://suno.com/s/Q2tKCYwHejMBClQT> |
| Event 2: Salty Water | <https://suno.com/s/YXlBZfdn5LgRfseA> |

## Town and character assets

The town now has eight enterable lane homes, warm house interiors, a resident population, colorful bunting, flower beds, palms, and market tables. The main family and town residents use the CC0 realistic human FBX models from Mint (`mint.gg/free-3d-human-models`) alongside the procedural Omani villagers, animated with idle bob/sway and farming/weather effects. The imported models are CC0 1.0 and require no attribution.

## Controls (Unity village)

| Key | Action |
|---|---|
| `W A S D` / arrows | Drive or walk |
| `Q` | Exit the SUV / re-enter when nearby |
| `C` | Toggle first-/third-person camera on foot |
| Right mouse (hold and drag) / touch drag | Look around |
| `Shift` + `W` | Sprint |
| `E` | Interact: collect items, open the front door, talk |
| `1–5` | Select hotbar item |
| `I` | Open the bag |
| `Tab` | Controls / settings menu |

## Project structure

| Path | Purpose |
|---|---|
| `index.html`, `styles.css`, `script.js` | Title screen, story cutscenes and page logic |
| `journey3d.js` | 3D journey/exploration rendering |
| `web-unity/Build/` | Compressed Unity WebGL build loaded by the page |
| `UnityDesktop/` | Unity project source (see its [README](UnityDesktop/README.md) for Editor setup, scene generation and build instructions) |
| `assets/` | Game assets |
| `serve_preview.py` | Local preview server with WebGL gzip headers (port 8767) |

## Rebuilding the Unity player

Open `UnityDesktop` in Unity Hub (Unity 6.3.31f1 or compatible), use **Journey of Dust > Build WebGL Player**, then copy `Build/WebGL/Build` into `web-unity/Build`. Full details are in [UnityDesktop/README.md](UnityDesktop/README.md).

# Journey of Dust

A browser-playable story game set in the Omani desert. You arrive in **Haima** (320 km from Adam) as a farmer trying to make it home with harvested crops and a well-fed family in 50°C+ heat — with just hope.

The game opens straight into a playable **Unity WebGL** farm, with the player seated in the SUV beside the Haima road. Tap **GET OUT OF CAR** to step out; only then does the in-game tutorial begin. The five steps guide you to the Souq to pick seeds and tools, back to the farm to plant and water, and through the weather events to harvest food for the family. All choosing happens in the world at the Souq stalls — there is no farm-kit menu. Everything must be readable on phones and computers, and the build supports touch controls, keyboard, and mouse.

## Quick start

```bash
python3 serve_preview.py
```

On Windows, run `python serve_preview.py` instead. In VS Code, **Run Without Debugging** starts the preview task automatically.

> Then open <http://127.0.0.1:8767/>. The game starts directly in the SUV — no title screen or menu. Tap **GET OUT OF CAR** to step out and the Chief's tutorial begins.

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

## Look and feel

The player now uses a CC0 realistic human model with a skeleton that walks, and the Souq tailor swaps between the dishdasha and casual T-shirt/jeans models and re-tints the skin pixels of the model's texture (fair, light brown, medium brown or dark brown) so the chosen tone stays the same all day — only the light changes. The **?** button opens the how-to steps plus a FIELD GUIDE listing every seed, tool and weather event with its one-line effect and protection. Planting, watering and harvesting zoom the camera onto the plot with a soft vignette around the edges.

The HUD uses wooden signboard buttons with a thin gold trim and dark wood panels with a gold edge and diamond pattern, so the interface blends with the Omani farm and souq.

## Environment textures and sky

The desert ground, stucco walls and asphalt use CC0 photo textures from Poly Haven (`aerial_sand`, `white_stucco`, `asphalt_02`), and the photographic daytime sky is the CC0 `qwantani_puresky` HDRI, blended under the procedural day-night gradient. All are CC0 and require no attribution.

## Town and character assets

The town now has eight enterable lane homes, warm house interiors, a resident population, colorful bunting, flower beds, palms, and market tables. The main family and town residents use the CC0 realistic human FBX models from Mint (`mint.gg/free-3d-human-models`) alongside the procedural Omani villagers, animated with idle bob/sway and farming/weather effects. The imported models are CC0 1.0 and require no attribution.

## Controls (Unity village)

| Key | Action |
|---|---|
| `W A S D` / arrows | Drive or walk |
| `Q`, `Enter`, or **Get Out of Car** | Exit the SUV |
| `C` | Toggle first-/third-person camera on foot |
| Right mouse (hold and drag) / touch drag | Look around |
| `Shift` + `W` | Sprint |
| `E`, `Enter`, `Space`, tap, or click | Interact, collect, harvest, or select |
| `1–5` | Select hotbar item |
| `I` | Open the bag |
| `Tab` | Controls / settings menu |
| **?** | How to play (the five tutorial steps) |
| **NEED HELP** | Ask the Chief for the current objective |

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

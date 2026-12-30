# Journey of Dust

A browser-playable story game set in the Omani desert. You arrive in **Haima** (320 km from Adam) as a farmer trying to make it home with harvested crops and a well-fed family in 50°C+ heat — with just hope.

The game starts as an animated browser story (title screen, journey cutscene, village exploration and family dialogue), then transitions seamlessly into a playable **Unity WebGL** village: drive the SUV, walk the souq, collect seed trays and a watering can, and talk to your family and the village chief.

## Quick start

```bash
python3 serve_preview.py
```

Then open <http://127.0.0.1:8767/> and click **Begin expedition**.

> Do not open `index.html` directly as a `file://` URL — browsers require HTTP to load the Unity WebGL player. The preview server also supplies the gzip `Content-Encoding` headers required by the compressed Unity build in `web-unity/Build`.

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

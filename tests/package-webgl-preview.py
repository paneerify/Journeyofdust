"""Package a freshly compiled WebGL build with the existing browser wrapper."""
from pathlib import Path
import shutil

ROOT = Path(__file__).resolve().parents[1]
BUILD = ROOT / "UnityDesktop" / "Build" / "WebGL"
PREVIEW = ROOT / "ci-preview"
FILES = ("WebGL.loader.js", "WebGL.data", "WebGL.framework.js", "WebGL.wasm")

def main():
    for name in FILES:
        artifact = BUILD / "Build" / name
        if not artifact.is_file() or artifact.stat().st_size == 0:
            raise SystemExit(f"Missing or empty freshly built artifact: {artifact}")
    with (BUILD / "Build" / "WebGL.wasm").open("rb") as wasm:
        if wasm.read(4) != b"\x00asm":
            raise SystemExit("WebGL WASM does not have the expected magic bytes")

    if PREVIEW.exists():
        shutil.rmtree(PREVIEW)
    PREVIEW.mkdir()
    for name in ("index.html", "styles.css", "script.js", "journey3d.js", "serve_preview.py"):
        shutil.copy2(ROOT / name, PREVIEW / name)
    shutil.copytree(ROOT / "assets", PREVIEW / "assets")
    font = Path("UnityDesktop/Assets/Resources/Fonts/Prata-Regular.ttf")
    (PREVIEW / font).parent.mkdir(parents=True, exist_ok=True)
    shutil.copy2(ROOT / font, PREVIEW / font)
    shutil.copytree(BUILD / "Build", PREVIEW / "web-unity" / "Build")
    if (BUILD / "StreamingAssets").is_dir():
        shutil.copytree(BUILD / "StreamingAssets", PREVIEW / "web-unity" / "StreamingAssets")

    script = PREVIEW / "script.js"
    content = script.read_text(encoding="utf-8")
    for name in FILES[1:]:
        old = name + ".gz"
        if old not in content:
            raise SystemExit(f"Expected compressed URL not found: {old}")
        content = content.replace(old, name)
    script.write_text(content, encoding="utf-8")
    (PREVIEW / "START-HERE.txt").write_text(
        "Extract this artifact. Run python serve_preview.py in this folder, "
        "then open http://127.0.0.1:8767/ in Chrome or Edge. "
        "Do not open index.html directly. This is a test build, not the live site.\n",
        encoding="utf-8")
    print("Packaged fresh WebGL preview:", PREVIEW)

if __name__ == "__main__":
    main()

# Journey of Dust — playability and performance candidate

Base inspected: paneerify/Journeyofdust main at 63053b642cbdfdacf53d4525645483989696e6ab.
Proposed branch: fix/playability-performance. The existing deployed binary is unchanged.

## Source changes
- Browser startup: WebGL 2 capability and file-protocol checks, explicit loader/runtime error and retry, context-loss handling, hide controls until ready.
- Graphics: low default for WebGL, medium for standalone/editor, high selectable. Reduce shadow distance/cascades/AA, and disable HDR/color grade except at high. Limit village and sky updates on low.
- Restart: generated sun, soil, crops and droplets belong to the generated world; dispose of runtime sky and droplet materials; allow UnityEngine.Object destruction (including textures); reset input and timers.
- Input: dedicated joystick and tap finger IDs, HUD exclusion, explicit SUV exit, no pinch activation by the joystick; nearby desktop click and mobile tap interactions; reachable third-person harvesting and watering.
- UI: align dialogue shadows to real text, accessible controls button on touch screens, fit the controls menu into short viewports.
- Simulation: stop the game clock/weather while reading menus or wife dialogue, restore time scale; maintain per-crop age, keep objectives after seeds are consumed, avoid game-over while other crops/seeds remain.
- Farming: check actual barley crop for salt resistance; existing inventory provides biotech protection. Manual and assisted irrigation share a per-crop 50-liter/2-second charging gate, and do not charge when growth is capped; assisted irrigation requires possession of Drip Irrigation. This is a proposed gameplay rule since no installed-equipment mechanic exists. Sprays reuse a bounded pool instead of creating and destroying primitives each tick.

## Checks actually run outside Unity
- Git patch whitespace check and applicability against the verified source subset.
- Node syntax check for script.js.
- Seven mocked WebGL startup cases: missing WebGL, file protocol, loader download failure, missing loader function, runtime rejection, progress/success, context loss.
- C# source inspected and structural checks only. No Unity editor/license/compiler here; no real WebGL build, frame-time profiling, or device playtest. Do not merge until the following tests pass.

## Required release gates (Unity and devices)
1. Open the UnityDesktop project in the version recorded by ProjectSettings/ProjectVersion.txt. Confirm zero C# errors, run the existing scene generation validator.
2. Editor: play, drive, brake, reverse, exit and re-enter. Verify camera orientation and collision at both quality extremes.
3. Desktop browser: build WebGL, serve over HTTP; complete tutorial, collect and return items, sow nearby, water, refill, survive both events and harvest. Check objectives when last seed is used and when more than one crop exists.
4. Android Chrome and Windows Edge/Chrome: joystick and look simultaneously, pinch without moving, tap without exiting SUV, UI button never affects world; portrait and landscape controls, no clipped settings, working back/resume, and no accidentally duplicated input from touch-to-mouse events.
5. Open controls/bag/help/seed info/wife dialogue for 15 seconds each: time, weather and crop age must remain stationary, then resume normally.
6. Check irrigation cost once per crop per cooldown, no charge at caps, no free assisted watering, no growth during pump failure, mulch and shade mitigation, barley vs other crops under salt, and planting two crops at different times.
7. Restart three times, verify one generated sunlight and no stale crops, input, droplets or sky material; collect memory snapshots to detect remaining material/audio/mesh leaks.
8. Profile on the actual slow laptop and Android. Capture FPS, p95 frame time, draw calls, main thread, GPU and startup/memory at low/medium/high. Initial target is stable 30 FPS (33.3 ms/frame budget) on the target laptop and phone; 60 FPS on capable hardware. These are acceptance targets, not measured improvements.
9. Rebuild and replace matching WebGL loader, framework, data, WASM and StreamingAssets as one release; confirm compression/headers. Run a staging deployment before changing production. The existing Pages workflow deploys feature/unity-village-interactions, not the proposed fix branch; do not repoint it without deciding the release branch.
10. Remaining work after profiling: bake/static-batch world geometry, mesh/material consolidation, distance-based rendering/animation, texture/audio budgets, loading stages, systematic memory ownership, balance and educational content (actual crop yields, water capacity and all biotech tools), full responsive UI and accessibility. No claim these have been fixed.

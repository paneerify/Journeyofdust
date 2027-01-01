# Journey of Dust — browser and source gameplay review

Review target: successful Unity build eadf613c5c88fd8a9a41bac5174886d6497965d1, published under /preview/.

## Observed

- Public preview loads over HTTP 200. Cloud Chrome displays the explicit WebGL 2 unavailable error; retry returns the same message. No gameplay frame was rendered in this browser.
- GitHub Actions successfully compiled C#, validated the scene, built WebGL and packaged a verified preview. The generated scene log reports 4,150 renderers. This is a scene-object count, **not** a draw-call or FPS measurement.
- An earlier actual Unity editor run logged repeated renderer.materials edit-mode instantiation warnings from ForceOpaqueMaterials.

## Candidate follow-up fixes (source-inspected, not runtime certified)

1. Mouse watering: pass cursor coordinates to ScreenPointToRay for desktop mouse watering, retaining camera-center aiming for the mobile water button; avoid forced camera focus while desktop aim is held.
2. Imported animation: check both leg bones before dereferencing them on the farmer, imported villager, and wandering townsperson. A model may expose only one resolved leg bone.
3. Imported materials: inspect/assign shared material arrays and reuse explicit opaque conversions per source material for the generated world's lifetime. Dispose owned conversions and objective marker material during world teardown. Tint the player's imported model via a property block rather than implicitly cloning material. Other generated materials and meshes still need separate ownership review.

## Acceptance checks in a WebGL 2-capable browser

- With two nearby crops in different screen positions, hold the cursor on crop A, then B; only the aimed crop grows and water charging obeys existing cooldown. Test mobile center aim separately.
- Walk, sprint, open tailor, change outfits repeatedly, visit town; no NullReferenceException or wrong character tint. Compare imported characters and normal maps against previous preview.
- Restart 3 times and switch outfits 5 times; compare materials/native-memory snapshots. Confirm no edit-mode ForceOpaqueMaterials instantiation warning. The cache is scoped to the generated world, not a global asset cache.
- Record 30 seconds each for low/medium/high quality at spawn, dense market, and farmland. Capture frame-time median/p95, FPS, render batches, triangles, main-thread and GPU timing where supported. Initial goal is stable 30 FPS on target laptop/Android; this is a target, not a measured result.
- Profile material and collider counts; plan static mesh batching and distance-based rendering/animation only after identifying hot spots.
- Check third-person camera near walls, vehicle reverse and braking, portrait/landscape HUD, touch+look/pinch, full farming progression through a weather event, and day restart.

Do not deploy candidate changes to the root site before the Unity pipeline and manual gameplay checks pass.

## Local Chrome playtest — 2 January 2027 (Oman)
Tested the deployed eadf613 preview in the user's Chrome. Rendering, W driving, the Get Out of Car button, W walking, Shift sprinting, Tab controls/resume, and tutorial progression to step 2 worked. No warning/error entries were returned in the sampled browser console. The game started directly in the SUV. Objective text clipped; desktop displayed a joystick over the camera-view button; white untextured-looking character models and white-on-white meter labels were visible. Approaching the outside Souq wall advanced the tutorial before entering; pressing E there did not collect seeds. Full farming loop and frame timing remain untested.

Historical removal: 3c4caa2582cf77778a5d8b969e67567152193cb7 explicitly removed the title and cutscene. Reused original title markup from 2ed1c9541935e1a61354896cbfe70e391758dc05 and existing CSS assets, with Start farming → arrival → Continue journey or Skip intro. This restores the title and arrival, not the longer historical family/chief cutscene. Preserved recent loader error handling. Nine mocked startup cases passed locally. No replacement for current published build yet.

Candidate fixes: contextual touch HUD on compact or active-touch screens; coarse-pointer HTML joystick; auto-size objective text; dark backing for resource meters; tutorial only advances within Souq, marker approaches road-facing doorway. Shader albedo fallback from _BaseMap where needed and fallback rig retained on failed import. Imported texture presence still needs verification in Unity; the material changes do not guarantee the white mannequin is solved. Retest on desktop and mobile, test entry and seed pickup, and verify performance before promotion.

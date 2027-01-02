# Exhibition candidate acceptance (January 2)

The existing village, vehicle, Souq, inventory, click/tap planting and watering remain. The farm-kit button is an optional shortcut: choose a crop, simulated seed trait, and up to three technologies. It adds those items and puts the visitor beside the plot; the visitor still plants and waters. The original family cutscene is not restored in full; the arrival now states the family mission and auto-continues after 15 seconds. No root-site changes are included.

## Changed runtime design
- Unscaled gameplay clock starts once the Unity world is running. Prep 0:00–2:00; events start 2:00/2:30/3:00/3:30/4:00/4:30/5:00/5:30, each 24 seconds. Harvest window after 5:54; assessment no later than 7:15 gameplay. Opening menus does not pause the clock. Reserve 45 seconds before the eight-minute booth limit for arrival and loading; measure wall time from visitor start on the target device. Preload/prepare the device between visitors if loading exceeds the budget.
- Events: heatwave, sandstorm, drought, salinity, goat intrusion, pump failure, rain, morning dew. Repairing the pump does not skip its event. A lost original crop is recorded; assisted replacement maintains learning through subsequent events. Partial/interrupted windows are reported, not treated as witnessed.
- No success without harvesting. Results distinguish loss, assisted crop, actual manual watering, harvest health and event-specific protection/health outcomes. The simplified model is not a yield prediction.
- Reduced crop visual update frequency on low quality and property blocks for per-crop colors. Performance remains unmeasured.

## Required real-browser acceptance before promotion
1. Load the fresh artifact over HTTP(S) on the actual exhibition device. Time from start through title, arrival and load; max 8 min to educational results. Verify the full title/arrival and cold/warm starts. The extended historical family sequence still needs a separate visual review.
2. Drive, get out, enter the Souq via doorway (outside wall must not advance), collect a real seed and can, return to farm, select hotbar, click/tap soil, water aimed crop, and harvest after the eighth event. No invisible or duplicate pickups. Compare materials/animation and touch controls.
3. Another session: choose kit, drought-tolerant seed, hydrogel, shade and fence. Plant, manually water, see all eight named events without time stopping under menu, repair pump, harvest. Verify the end report matches each actual choice and health. Confirm no claim of real-world yield.
4. Loss path: no protections, do not water, verify crop loss and assisted recovery, all eight events still occur, report distinguishes original loss. Test different seed type/trait and differing event impacts.
5. Idle path: allow prep to expire, check assisted demonstration is labeled; do not claim player harvest. If tab sleeps across event windows, report missed/partial events; do not fabricate.
6. Test refresh/restart from result three times, new visitor state (inventory, clock, losses, event list, pump, selections) clean. No duplicated water/crops. Verify on desktop and Android landscape/portrait; no overlapping/clipping critical controls.
7. Profile 30 seconds at market and farm on target hardware. Target stable 30 FPS; compilation alone cannot pass this check. No deployment before passing the agreed target-device checks.

Local: Node startup mocks and a source-bound schedule model. Unity CI additionally checks the schedule invariants and compiles/builds; these are not a substitute for the playtests above.

## Additional editor integration checks
The Unity CI editor now executes the actual game methods in a temporary generated scene, before WebGL compilation: farm kit and duplicate supply guard; inside/outside Souq coordinates; plot bounds and seed consumption; irrigation cooldown; all eight event outcomes, pump repair, fence protection; mature harvest exactly once; full world reset; forced crop loss, assisted recovery and complete event list. The fixture accelerates time and calls methods directly. It does not test real browser input, rendering, collision movement, device performance, or wall-clock playback.

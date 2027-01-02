# Exhibition release candidate
Base: exact browser-playtested Unity commit 5b26f7ac1b83bc2d327be22468d32c4c770a3690.
Preserves village, startup and all eight events. Intro is 9 seconds or skippable; Unity prep deadline 95 seconds, first event at 95, 33-second spacing, 24-second events, last ends at 350, report deadline 420. Loading time depends on hardware/network; pre-load before the exhibition.

- Guided kit prompt and explicit planting/watering; automatic irrigation no longer marks manual watering.
- Distinguish fully seen, partial, missed and completed events; keep all lessons in report, including interrupted windows.
- Permanent damage, bounded rain/dew recovery, measured soil moisture and salinity, conventional baseline and multi-trait trade-off.
- Stable HUD, readable peripheral weather effects, pump countdown and repaired confirmation; fixed tutorial skip, dawn transition.
- Visible kit protections and grazing response; existing art retained.
- Harvest result distinguishes a partial yield and assisted demonstration. Next visitor reset retained.

## Release gate
Run startup + schedule Node tests, Unity scene/gameplay validation and fresh WebGL build. Then publish as a distinct preview; manually test startup, all eight events with and without protections, failure/assisted path, pump repair, harvesting, next visitor reset and graphics stability on the exhibition PC. Do not claim full release readiness before those checks.

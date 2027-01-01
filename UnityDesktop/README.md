# Journey of Dust - Unity desktop prototype

The Unity village is the playable game. You start directly in the SUV with no title screen or menu. Press the **GET OUT OF CAR** button: the tutorial only starts once you are on foot, and it is a slim, skippable top bar that advances automatically as you walk to the Souq, pick seeds, plant, water, and survive the events. The **?** button always reopens the how-to-play steps (it tells you to get out of the car first if you are still inside) and **NEED HELP** asks the Chief for the current objective. There is no "choose your farm kit" screen — all seeds and bio-tech tools are picked in the world at the Souq stalls, and the Souq cashier confirms your basket.

## Play the combined browser game

From the repository root, run `python3 serve_preview.py` and open <http://127.0.0.1:8767/>. Do not open `index.html` directly as a `file://` URL: browsers require HTTP to load the Unity WebGL player. The preview server supplies the gzip response headers required by the compressed Unity build.

On a phone, use the movement pad, tap an item to select it, tap soil to plant, and hold the water button to water. On a computer, move with **WASD** or arrow keys; click an item to select it and click the soil to plant. **Enter** or **Space** interacts. **Need Help?** opens the Chief's current step and the objective list. The HUD keeps water, crop health, and family food visible throughout play.

The page loads the Unity village immediately — no title screen, cutscene, or separate game menu. The tutorial bar shows one line per step with a **Skip** button, and the **?** and **NEED HELP** buttons stay visible in the top corner. Seeds and bio-tech tools are picked in the Souq by walking to a stall and tapping the item; tapping again puts it back. The selected item bar at the bottom shows the item's one-line effect. Water starts at 100,000 L and only drops by 50 L each time you water a plot (no passive drain); refill at the well when it runs out. The sun sets gradually between 5:30 PM and 7:00 PM, then the night prompt appears. Press **Tab** to open or close the controls menu. The camera follows behind your vehicle and character; hold the right mouse button and move, or drag with touch, to look around, and use the mouse wheel or middle click to zoom or recenter (**R** also recenters). Left-click a crop plot to sow a selected seed packet, and hold left-click with the watering can selected to water it. The camera starts in third-person; press **C** while on foot to switch between first- and third-person. Use **WASD**, the arrow keys, or the on-screen joystick to move and drive. Press **Q** to get out of the car or enter it when nearby. On foot, hold **Shift** with **W** to sprint, press **E** near seed trays or the watering can to collect, open the family home's front door, talk to the wife, or use the masjid, majlis, well, and home entrances, **1–5** to select a hotbar item, and **I** to open the bag and move items between slots. The village has ambient chatter, the SUV has an engine sound, and soft background music can be adjusted in the Tab menu. After reaching the plot, the objective tracks collecting one seed packet and the watering can. Completed objectives briefly show a check mark and fade away. Crop information appears after collecting a seed packet and the watering can, and can be reopened from the **Seed Info** button.

## Open and play

1. Install the version recorded in ProjectSettings/ProjectVersion.txt (currently 6000.3.31f1), including WebGL Build Support, using Unity Hub.
2. In Unity Hub, choose **Add project from disk** and select this `UnityDesktop` folder.
3. Let Unity import the assets. If the starter scene is missing, Unity recreates it and repairs its Build Settings entry on editor startup and before a player build.
4. Press **Play** to generate the desert scene. Drive with **WASD** or the arrow keys; press **Q** to exit the SUV, then walk to the two **Local Growers** plots to find labeled seed trays and a watering can.

The desert environment is generated from `Assets/Scripts/JourneyOfDustScene.cs`. It uses tiled sand/asphalt textures and normal maps, soft sunset shadows, and a lived-in two-storey sandstone home with wide windows that reveal a furnished upstairs bedroom, family portraits, a child's drawing, a stocked book shelf, cozy living-room furnishings, a cluttered balcony, and a small animated pet cat. Approach the front door and press **E** to open it and enter the home; press **E** near the wife to talk, then again to continue her conversation. A long souq sits on the left side of the road, farther up from the fuel station, with its entrance facing the road, a striped tent roof, warm hanging lanterns, and wooden tile flooring. A **TAILOR** stall at the far end of the souq lets you pick one of four skin tones and either the Arabic dishdasha or T-shirt and jeans; the skin tone stays constant through the day. Planting, watering and harvesting briefly zoom the camera onto the plot with a soft vignette. The seed trays line the souq's left side, leaving the right side open, with the BIO TECH trays (Drip Irrigation, Mulch, Hydrogel, Shade Net, Bio Fertilizer, Fence) farther along the souq and a CASHIER counter near the entrance. The area around the souq is level and cleared of rocks and scrub. The scene also has roadside scrub, a grounded reflective Haima sign on galvanized supports, ringed date-palm trunks with feathered fronds, and a modern performance SUV: sculpted hood with power domes, matte black cladding and wheel-arch flares, privacy glass, full-width LED tail bar that flares under braking, LED running lights with headlight spot beams, multi-spoke alloy wheels with brake rotors and red calipers, and a soft contact shadow. The body rolls through corners and dives under braking while all four wheels stay planted. The village center has four small sandstone homes, a masjid with a prayer hall and ablution basin, a shaded majlis, a communal well, striped fruit stalls, a small fuel station, public washrooms, and irrigated vegetable plots. On foot, press **E** at a home, masjid, or majlis entrance to open or close its door, or near the well to raise or lower the bucket. Vendors tend their stalls, women and girls wear hijab and flowing outer garments, men wear Omani kummah caps with visible hair and facial detail, and children have varied hair and clothing. Three goats and a saddled camel amble nearby. The villagers and animals are built from rounded procedural models, so no external model downloads are required. To recreate the bootstrap scene in the Editor, use **Journey of Dust > Create or Reset Starter Scene**. Use **Journey of Dust > Validate Scene Generation** to check the generated meshes, materials, camera, home, village architecture, souq, facilities, villagers, and animals.

## Build a desktop player

Use **Journey of Dust > Build WebGL Player** to build a browser-playable preview at `Build/WebGL/index.html`, or **Journey of Dust > Build Linux Player** to build `Build/JourneyOfDust.x86_64`. To update the integrated browser game after rebuilding, copy the contents of `Build/WebGL/Build` into the repository's `web-unity/Build` folder, and copy `Build/WebGL/StreamingAssets` too if it contains files. For another desktop platform, open **File > Build Profiles**, select the platform, and build with `Assets/Scenes/JourneyOfDust.unity`.

The project uses built-in Unity rendering and does not require third-party packages.

## Playability and performance candidate

WebGL starts in **Low** graphics mode; open **Controls** (Tab or the on-screen button) to cycle Low, Medium and High. Menus and wife dialogue pause simulation. The irrigation assistance uses the Drip Irrigation inventory item; remove it from the inventory to stop automatic irrigation. Mulch and shade net apply their existing weather protections while collected. The same water charge cooldown applies to manual and assisted irrigation and crops cannot be charged while waiting for the next growth stage.

See [the release QA checklist](../tests/PLAYABILITY-QA.md) before deploying a rebuilt WebGL player. These are candidate source changes, not a verified player build.

## Isolated CI playtest preview

The **Validate and build Journey of Dust preview** workflow runs on pushes to
`fix/playability-performance`. The browser startup checks do not need Unity.
The Unity job requires a valid GameCI-compatible license configuration in GitHub
Actions secrets; see https://game.ci/docs/github/activation/. It imports and
compiles the Unity project, runs the existing scene validator, then builds a
fresh uncompressed WebGL player and checks that its required build files exist.

Download the `journey-of-dust-webgl-preview` artifact from the successful Actions
run, extract it, and run `python serve_preview.py`. Follow
[the device QA checklist](../tests/PLAYABILITY-QA.md). The CI workflow never
publishes to GitHub Pages. Passing the workflow is not proof of runtime gameplay
or device performance.

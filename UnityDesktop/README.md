# Journey of Dust - Unity desktop prototype

The Unity village continues the browser story as its playable world. Start with **Begin expedition** and complete the village-chief conversation; the game then transitions directly into the drivable village.

## Play the combined browser game

From the repository root, run `python3 serve_preview.py` and open <http://127.0.0.1:8767/>. Do not open `index.html` directly as a `file://` URL: browsers require HTTP to load the Unity WebGL player. The preview server supplies the gzip response headers required by the compressed Unity build.

The story transitions into the Unity village in the same page, with no second player window or alternate game menu. Press **Tab** to open or close the controls menu. The camera swings smoothly behind your direction of travel while driving and walking; hold the right mouse button and move the mouse to look around manually (the camera returns behind you shortly after release). The camera starts in third-person; press **C** while on foot to switch between first- and third-person. Use **WASD**, the arrow keys, or the on-screen joystick to move and drive. Press **Q** to get out of the car or enter it when nearby. On foot, hold **Shift** with **W** to sprint, press **E** near seed trays or the watering can to collect, **1–5** to select a hotbar item, and **I** to open the bag and move items between slots. The village has ambient chatter, the SUV has an engine sound, and soft background music can be adjusted in the Tab menu. After reaching the plot, the objective tracks collecting one seed packet and the watering can. Completed objectives briefly show a check mark and fade away. Crop information appears after collecting a seed packet and the watering can, and can be reopened from the **Seed Info** button.

## Open and play

1. Install Unity 6000.7.1f1 or a compatible later Unity Editor using Unity Hub.
2. In Unity Hub, choose **Add project from disk** and select this `UnityDesktop` folder.
3. Let Unity import the assets. If the starter scene is missing, Unity recreates it and repairs its Build Settings entry on editor startup and before a player build.
4. Press **Play** to generate the desert scene. Drive with **WASD** or the arrow keys; press **Q** to exit the SUV, then walk to the two **Local Growers** plots to find labeled seed trays and a watering can.

The desert environment is generated from `Assets/Scripts/JourneyOfDustScene.cs`. It uses tiled sand/asphalt textures and normal maps, soft sunset shadows, and a lived-in two-storey sandstone home with wide windows that reveal a furnished upstairs bedroom, family portraits, a child's drawing, a stocked book shelf, cozy living-room furnishings, a cluttered balcony, and a small animated pet cat. Stop near the home and press **E** to talk with the wife; press **E** again to continue her conversation. The village center has four small sandstone homes, a masjid with a prayer hall and ablution basin, a shaded majlis, a communal well, striped fruit stalls, a small fuel station, public washrooms, and irrigated vegetable plots. On foot, press **E** at a home, masjid, or majlis entrance to open or close its door, or near the well to raise or lower the bucket. Vendors tend their stalls, women and girls wear hijab and flowing outer garments, men wear Omani kummah caps with visible hair and facial detail, and children have varied hair and clothing. Three goats and a saddled camel amble nearby. The villagers and animals are built from rounded procedural models, so no external model downloads are required. To recreate the bootstrap scene in the Editor, use **Journey of Dust > Create or Reset Starter Scene**. Use **Journey of Dust > Validate Scene Generation** to check the generated meshes, materials, camera, home, village architecture, facilities, villagers, and animals.

## Build a desktop player

Use **Journey of Dust > Build WebGL Player** to build a browser-playable preview at `Build/WebGL/index.html`, or **Journey of Dust > Build Linux Player** to build `Build/JourneyOfDust.x86_64`. To update the integrated browser game after rebuilding, copy the contents of `Build/WebGL/Build` into the repository's `web-unity/Build` folder, and copy `Build/WebGL/StreamingAssets` too if it contains files. For another desktop platform, open **File > Build Profiles**, select the platform, and build with `Assets/Scenes/JourneyOfDust.unity`.

The project uses built-in Unity rendering and does not require third-party packages.

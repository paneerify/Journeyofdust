# Journey of Dust - Unity desktop prototype

The Unity WebGL village is the playable continuation after the browser's 50°C+ opening cutscene. The earlier scripted travel and family scenes are replaced by the drivable game, where you can explore Haima and meet its villagers.

## Play the combined browser game

From the repository root, run `python3 serve_preview.py` and open <http://127.0.0.1:8767/>. Do not open `index.html` directly as a `file://` URL: browsers require HTTP to load the Unity WebGL player. The Unity build includes decompression fallback so it also works on static hosts that don't set Unity-specific response headers.

The public browser version is available at <https://paneerify.github.io/Journeyofdust/>. It deploys from the `feature/unity-village-interactions` branch when changes are pushed.

The story transitions into the Unity village in the same page, with no second player window or alternate game menu. Walk with **WASD** or the arrow keys. Press **E** beside the SUV to get in or out; while driving, **WASD** or the arrow keys steer and move the car. Stop before exiting. Press **E** at the family-home or public-washroom doors to enter, and use **E** near furnishings, the sink, or washroom stall to interact.

## Share the browser game with a collaborator

The WebGL build runs in a regular browser; collaborators do not need a Unity Web Player or Unity Editor just to play it. They can open the public Pages link above, or pull the shared repository and run `python3 serve_preview.py` from the `Journeyofdust` project folder. The local preview at <http://127.0.0.1:8767/> only runs on the computer where the server was started.

The Unity Editor is only needed to change the Unity scene or rebuild the WebGL player. After rebuilding, update the checked-in `web-unity/Build` files as described below so collaborators get the new gameplay in their browser.

## Open and play

1. Install Unity 6.3.31f1 or a compatible later Unity Editor using Unity Hub.
2. In Unity Hub, choose **Add project from disk** and select this `UnityDesktop` folder.
3. Let Unity import the assets and create the starter scene.
4. Press **Play** to generate the desert scene. Walk with **WASD** or the arrow keys and press **E** near the SUV to drive.

The desert environment is generated from `Assets/Scripts/JourneyOfDustScene.cs`. It uses tiled sand/asphalt textures and normal maps, soft sunset shadows, and a lived-in two-storey sandstone home with a furnished bedroom, family portraits, a child's drawing, a stocked book shelf, cozy living-room furnishings, a cluttered balcony, and a small animated pet cat. Enter the home to interact with the tea, toys, books, pantry, family portrait, and lantern; stop near the wife to talk. Four additional homes surround the village. The detailed SUV can be entered and driven, and the public washroom has an interior with usable sink and stall interactions. The scene also has roadside scrub, a readable Haima sign on galvanized supports, ringed date-palm trunks with feathered fronds, and a village-center dirt lane connecting striped fruit stalls, a small fuel station, and irrigated vegetable plots. Vendors tend their stalls, hijabi women talk with animated gestures, and children run around the market; the household and village neighbor remain active too. Three goats and a saddled camel amble nearby. The villagers and animals are built from rounded procedural models, so no external model downloads are required. To recreate the bootstrap scene in the Editor, use **Journey of Dust > Create or Reset Starter Scene**. Use **Journey of Dust > Validate Scene Generation** to check the generated meshes, materials, camera, homes, market, facilities, villagers, and animals.

## Build a desktop player

Use **Journey of Dust > Build WebGL Player** to build a browser-playable preview at `Build/WebGL/index.html`, or **Journey of Dust > Build Linux Player** to build `Build/JourneyOfDust.x86_64`. To update the integrated browser game after rebuilding, replace the contents of the repository's `web-unity/Build` folder with `Build/WebGL/Build`, and copy `Build/WebGL/StreamingAssets` too if it contains files. For another desktop platform, open **File > Build Profiles**, select the platform, and build with `Assets/Scenes/JourneyOfDust.unity`.

The project uses built-in Unity rendering and does not require third-party packages.

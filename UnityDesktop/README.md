# Journey of Dust - Unity desktop prototype

This is a separate Unity project; the existing browser version is unchanged.

## Open and play

1. Install Unity 6.3.31f1 or a compatible later Unity Editor using Unity Hub.
2. In Unity Hub, choose **Add project from disk** and select this `UnityDesktop` folder.
3. Let Unity import the assets and create the starter scene.
4. Press **Play** to generate the desert scene and drive with **WASD** or the arrow keys.

The desert environment is generated from `Assets/Scripts/JourneyOfDustScene.cs`. It uses tiled sand/asphalt textures and normal maps, soft sunset shadows, and a lived-in two-storey sandstone home with wide windows that reveal a furnished upstairs bedroom, family portraits, a child's drawing, a stocked book shelf, cozy living-room furnishings, a cluttered balcony, and a small animated pet cat. Stop near the home and press **E** to talk with the wife; press **E** again to continue her conversation. The scene also has roadside scrub, a grounded reflective Haima sign on galvanized supports, ringed date-palm trunks with feathered fronds, and a detailed SUV with spinning wheels. A village-center dirt lane connects striped fruit stalls, a small fuel station, public washrooms, and irrigated vegetable plots. Vendors tend their stalls, hijabi women talk with animated gestures, and children run around the market; the household and village neighbor remain active too. Three goats and a saddled camel amble nearby. The villagers and animals are built from rounded procedural models, so no external model downloads are required. To recreate the bootstrap scene in the Editor, use **Journey of Dust > Create or Reset Starter Scene**. Use **Journey of Dust > Validate Scene Generation** to check the generated meshes, materials, camera, home, market, facilities, villagers, and animals.

## Build a desktop player

Use **Journey of Dust > Build WebGL Player** to build a browser-playable preview at `Build/WebGL/index.html`, or **Journey of Dust > Build Linux Player** to build `Build/JourneyOfDust.x86_64`. For another desktop platform, open **File > Build Profiles**, select the platform, and build with `Assets/Scenes/JourneyOfDust.unity`.

The project uses built-in Unity rendering and does not require third-party packages.

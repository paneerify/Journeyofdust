using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class JourneyOfDustScene : MonoBehaviour
{
    private const string GeneratedRootName = "Generated World";
    private const float HomeX = 14f;
    private const float HomeZ = 62f;
    private const float WashroomX = 23f;
    private const float WashroomZ = 86f;
    private const float WifeInteractionDistance = 2.2f;
    private const float InteractionDistance = 2.5f;
    private const float VehicleInteractionDistance = 4f;
    private const float WalkingSpeed = 4.5f;
    private static readonly string[] WifeDialogue =
    {
        "You made it home. I kept some tea warm for you.",
        "The children are hungry, and the crops need water before the heat peaks.",
        "We'll get through it together. Please be careful out there."
    };

    private Transform vehicle;
    private VillagerRig controlledFarmer;
    private VillagerRig wife;
    private Camera sceneCamera;
    private Light homeLantern;
    private Vector3 cameraVelocity;
    private Vector3 farmerMoveDirection;
    private float driveSpeed;
    private float walkingPhase;
    private int wifeDialogueLine = -1;
    private int washroomDoorSide = 1;
    private bool isDriving;
    private bool isInsideHome;
    private bool isInsideWashroom;
    private bool homeLanternOn = true;
    private string interactionPrompt = string.Empty;
    private string interactionMessage = string.Empty;
    private float interactionMessageUntil;
    private readonly List<Transform> wheels = new List<Transform>();
    private readonly List<HomeInteraction> homeInteractions = new List<HomeInteraction>();
    private readonly List<HomeInteraction> washroomInteractions = new List<HomeInteraction>();
    private static Mesh roundedBoxMesh;
    private static Mesh palmCanopyMesh;
    private GUIStyle titleStyle;
    private GUIStyle hintStyle;
    private GUIStyle dialogueStyle;
    private GUIStyle panelStyle;
    private readonly List<AnimalRig> animals = new List<AnimalRig>();
    private readonly List<VillagerRig> villagers = new List<VillagerRig>();
    private readonly List<CatRig> cats = new List<CatRig>();

    private sealed class AnimalRig
    {
        public Transform Root;
        public Transform Body;
        public Transform Head;
        public Transform Tail;
        public Transform[] Legs;
        public Vector3 Center;
        public Vector3 BodyHome;
        public Vector3 HeadHome;
        public float RangeX;
        public float RangeZ;
        public float Phase;
        public float MoveRate;
        public float GaitRate;
        public float HeadDip;
    }

    private sealed class VillagerRig
    {
        public Transform Root;
        public Transform Torso;
        public Transform Head;
        public Transform LeftArm;
        public Transform RightArm;
        public Transform LeftLeg;
        public Transform RightLeg;
        public Vector3 Anchor;
        public Vector3 TorsoHome;
        public float Phase;
        public float WanderRadius;
        public bool IsChild;
        public bool Gestures;
    }

    private sealed class CatRig
    {
        public Transform Body;
        public Transform Head;
        public Transform Tail;
        public Vector3 BodyHome;
        public float Phase;
    }

    private sealed class HomeInteraction
    {
        public Vector3 Position;
        public string Prompt;
        public Action Action;
    }

    private void Awake()
    {
        if (transform.Find(GeneratedRootName) == null)
        {
            BuildScene();
        }

        CacheSceneObjects();
        Debug.Log("Journey of Dust scene initialized.");
    }

    private void Update()
    {
        if (vehicle == null || controlledFarmer == null)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            HandleInteraction();
        }

        if (wifeDialogueLine >= 0)
        {
            driveSpeed = 0f;
            UpdateVillageLife();
            RefreshInteractionPrompt();
            return;
        }

        if (isDriving)
        {
            UpdateVehicleControls();
        }
        else
        {
            UpdateFarmerControls();
        }

        UpdateVillageLife();
        UpdateFarmerAnimation();
        RefreshInteractionPrompt();
    }

    private bool IsWifeInRange()
    {
        if (wife == null || wife.Root == null || controlledFarmer == null)
        {
            return false;
        }

        Vector3 offset = wife.Root.position - controlledFarmer.Root.position;
        offset.y = 0f;
        return offset.sqrMagnitude <= WifeInteractionDistance * WifeInteractionDistance;
    }

    private void UpdateVehicleControls()
    {
        float throttle = 0f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            throttle += 1f;
        }
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            throttle -= 1f;
        }

        float steering = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            steering -= 1f;
        }
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            steering += 1f;
        }

        driveSpeed = Mathf.MoveTowards(driveSpeed, throttle * 12f, Time.deltaTime * 5f);
        vehicle.Rotate(Vector3.up, steering * Mathf.Clamp01(Mathf.Abs(driveSpeed) / 4f) * 45f * Time.deltaTime);
        vehicle.position += vehicle.forward * (driveSpeed * Time.deltaTime);
        foreach (Transform wheel in wheels)
        {
            wheel.Rotate(Vector3.up, driveSpeed * 45f * Time.deltaTime, Space.Self);
        }
    }

    private void UpdateFarmerControls()
    {
        float forwardInput = 0f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            forwardInput += 1f;
        }
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            forwardInput -= 1f;
        }

        float sideInput = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            sideInput -= 1f;
        }
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            sideInput += 1f;
        }

        Vector3 forward = sceneCamera.transform.forward;
        forward.y = 0f;
        forward.Normalize();
        Vector3 right = sceneCamera.transform.right;
        right.y = 0f;
        right.Normalize();
        farmerMoveDirection = forward * forwardInput + right * sideInput;
        if (farmerMoveDirection.sqrMagnitude > 1f)
        {
            farmerMoveDirection.Normalize();
        }

        Vector3 position = controlledFarmer.Root.position + farmerMoveDirection * (WalkingSpeed * Time.deltaTime);
        if (isInsideHome)
        {
            position.x = Mathf.Clamp(position.x, HomeX - 3.8f, HomeX + 3.8f);
            position.z = Mathf.Clamp(position.z, HomeZ - 3.1f, HomeZ + 3.1f);
        }
        else if (isInsideWashroom)
        {
            position.x = Mathf.Clamp(position.x, WashroomX - 2.9f, WashroomX + 2.9f);
            position.z = Mathf.Clamp(position.z, WashroomZ - 1.85f, WashroomZ + 1.85f);
        }

        position.y = GetTerrainHeight(position.x, position.z);
        controlledFarmer.Root.position = position;
        if (farmerMoveDirection.sqrMagnitude > 0.001f)
        {
            controlledFarmer.Root.rotation = Quaternion.LookRotation(farmerMoveDirection, Vector3.up);
        }
    }

    private void UpdateFarmerAnimation()
    {
        if (controlledFarmer == null || isDriving)
        {
            return;
        }

        float speed = farmerMoveDirection.magnitude;
        walkingPhase += Time.deltaTime * (speed > 0.05f ? 8f : 2f);
        float step = speed > 0.05f ? Mathf.Sin(walkingPhase) * 24f : Mathf.Sin(walkingPhase) * 2f;
        controlledFarmer.LeftLeg.localRotation = Quaternion.Euler(step, 0f, 0f);
        controlledFarmer.RightLeg.localRotation = Quaternion.Euler(-step, 0f, 0f);
        controlledFarmer.LeftArm.localRotation = Quaternion.Euler(0f, 0f, -step * 0.35f);
        controlledFarmer.RightArm.localRotation = Quaternion.Euler(0f, 0f, step * 0.35f);
    }

    private void HandleInteraction()
    {
        if (wifeDialogueLine >= 0)
        {
            wifeDialogueLine = wifeDialogueLine + 1 < WifeDialogue.Length ? wifeDialogueLine + 1 : -1;
            return;
        }

        if (isDriving)
        {
            if (Mathf.Abs(driveSpeed) > 0.45f)
            {
                ShowInteractionMessage("Stop the SUV before getting out.");
                return;
            }

            ExitVehicle();
            return;
        }

        if (isInsideHome)
        {
            if (HorizontalDistance(controlledFarmer.Root.position, new Vector3(HomeX, 0f, HomeZ - 3.35f)) <= 1f)
            {
                ExitHome();
                return;
            }

            HomeInteraction homeInteraction = GetNearestHomeInteraction();
            if (homeInteraction != null)
            {
                homeInteraction.Action();
            }
            return;
        }

        if (isInsideWashroom)
        {
            if (HorizontalDistance(
                    controlledFarmer.Root.position,
                    new Vector3(WashroomX + washroomDoorSide * 1.75f, 0f, WashroomZ - 2.34f)) <= 1f)
            {
                ExitWashroom();
                return;
            }

            HomeInteraction washroomInteraction = GetNearestWashroomInteraction();
            if (washroomInteraction != null)
            {
                washroomInteraction.Action();
            }
            return;
        }

        if (IsNearVehicle())
        {
            EnterVehicle();
            return;
        }

        if (IsWifeInRange())
        {
            wifeDialogueLine = 0;
            farmerMoveDirection = Vector3.zero;
            return;
        }

        if (IsNearHomeEntrance())
        {
            EnterHome();
            return;
        }

        if (IsNearWashroomEntrance(out int doorSide))
        {
            EnterWashroom(doorSide);
            return;
        }

        ShowInteractionMessage("There is nothing to interact with nearby.");
    }

    private void EnterVehicle()
    {
        driveSpeed = 0f;
        isDriving = true;
        controlledFarmer.Root.gameObject.SetActive(false);
        cameraVelocity = Vector3.zero;
    }

    private void ExitVehicle()
    {
        driveSpeed = 0f;
        isDriving = false;
        Vector3 exitPosition = vehicle.position - vehicle.right * 2f;
        exitPosition.y = GetTerrainHeight(exitPosition.x, exitPosition.z);
        controlledFarmer.Root.position = exitPosition;
        controlledFarmer.Root.rotation = vehicle.rotation;
        controlledFarmer.Root.gameObject.SetActive(true);
        cameraVelocity = Vector3.zero;
    }

    private void EnterHome()
    {
        isInsideHome = true;
        Vector3 entryPosition = new Vector3(HomeX, GetTerrainHeight(HomeX, HomeZ), HomeZ - 1.5f);
        controlledFarmer.Root.position = entryPosition;
        controlledFarmer.Root.rotation = Quaternion.identity;
        cameraVelocity = Vector3.zero;
    }

    private void ExitHome()
    {
        isInsideHome = false;
        Vector3 exitPosition = new Vector3(HomeX, GetTerrainHeight(HomeX, HomeZ - 5.3f), HomeZ - 5.3f);
        controlledFarmer.Root.position = exitPosition;
        controlledFarmer.Root.rotation = Quaternion.Euler(0f, 180f, 0f);
        cameraVelocity = Vector3.zero;
    }

    private void EnterWashroom(int doorSide)
    {
        isInsideWashroom = true;
        washroomDoorSide = doorSide;
        Vector3 entryPosition = new Vector3(
            WashroomX + doorSide * 1.75f,
            GetTerrainHeight(WashroomX, WashroomZ),
            WashroomZ - 0.75f);
        controlledFarmer.Root.position = entryPosition;
        controlledFarmer.Root.rotation = Quaternion.identity;
        cameraVelocity = Vector3.zero;
    }

    private void ExitWashroom()
    {
        isInsideWashroom = false;
        Vector3 exitPosition = new Vector3(
            WashroomX + washroomDoorSide * 1.75f,
            GetTerrainHeight(WashroomX + washroomDoorSide * 1.75f, WashroomZ - 3f),
            WashroomZ - 3f);
        controlledFarmer.Root.position = exitPosition;
        controlledFarmer.Root.rotation = Quaternion.Euler(0f, 180f, 0f);
        cameraVelocity = Vector3.zero;
    }

    private bool IsNearVehicle()
    {
        return HorizontalDistance(controlledFarmer.Root.position, vehicle.position) <= VehicleInteractionDistance;
    }

    private bool IsNearHomeEntrance()
    {
        return HorizontalDistance(
            controlledFarmer.Root.position,
            new Vector3(HomeX, 0f, HomeZ - 3.35f)) <= InteractionDistance;
    }

    private bool IsNearWashroomEntrance(out int doorSide)
    {
        Vector3 farmerPosition = controlledFarmer.Root.position;
        float leftDistance = HorizontalDistance(
            farmerPosition,
            new Vector3(WashroomX - 1.75f, 0f, WashroomZ - 2.34f));
        float rightDistance = HorizontalDistance(
            farmerPosition,
            new Vector3(WashroomX + 1.75f, 0f, WashroomZ - 2.34f));
        doorSide = leftDistance <= rightDistance ? -1 : 1;
        return Mathf.Min(leftDistance, rightDistance) <= InteractionDistance;
    }

    private HomeInteraction GetNearestHomeInteraction()
    {
        return GetNearestInteraction(homeInteractions, 2.3f);
    }

    private HomeInteraction GetNearestWashroomInteraction()
    {
        return GetNearestInteraction(washroomInteractions, 2.3f);
    }

    private HomeInteraction GetNearestInteraction(List<HomeInteraction> interactions, float range)
    {
        HomeInteraction nearest = null;
        float nearestDistance = range;
        foreach (HomeInteraction interaction in interactions)
        {
            float distance = HorizontalDistance(controlledFarmer.Root.position, interaction.Position);
            if (distance <= nearestDistance)
            {
                nearest = interaction;
                nearestDistance = distance;
            }
        }
        return nearest;
    }

    private void RefreshInteractionPrompt()
    {
        if (wifeDialogueLine >= 0)
        {
            interactionPrompt = string.Empty;
            return;
        }

        if (isDriving)
        {
            interactionPrompt = Mathf.Abs(driveSpeed) <= 0.45f ? "E - EXIT THE SUV" : string.Empty;
            return;
        }

        if (isInsideHome)
        {
            if (HorizontalDistance(controlledFarmer.Root.position, new Vector3(HomeX, 0f, HomeZ - 3.35f)) <= 1f)
            {
                interactionPrompt = "E - LEAVE HOME";
                return;
            }
            HomeInteraction homeInteraction = GetNearestHomeInteraction();
            interactionPrompt = homeInteraction != null ? homeInteraction.Prompt : string.Empty;
            return;
        }

        if (isInsideWashroom)
        {
            if (HorizontalDistance(
                    controlledFarmer.Root.position,
                    new Vector3(WashroomX + washroomDoorSide * 1.75f, 0f, WashroomZ - 2.34f)) <= 1f)
            {
                interactionPrompt = "E - LEAVE WASHROOM";
                return;
            }
            HomeInteraction washroomInteraction = GetNearestWashroomInteraction();
            interactionPrompt = washroomInteraction != null ? washroomInteraction.Prompt : string.Empty;
            return;
        }

        if (IsNearVehicle())
        {
            interactionPrompt = "E - GET IN THE SUV";
            return;
        }
        if (IsWifeInRange())
        {
            interactionPrompt = "E - TALK TO YOUR WIFE";
            return;
        }
        if (IsNearHomeEntrance())
        {
            interactionPrompt = "E - ENTER THE FAMILY HOME";
            return;
        }
        if (IsNearWashroomEntrance(out _))
        {
            interactionPrompt = "E - ENTER THE WASHROOM";
            return;
        }
        interactionPrompt = string.Empty;
    }

    private static float HorizontalDistance(Vector3 first, Vector3 second)
    {
        first.y = 0f;
        second.y = 0f;
        return Vector3.Distance(first, second);
    }

    private void ShowInteractionMessage(string message)
    {
        interactionMessage = message;
        interactionMessageUntil = Time.time + 4f;
    }

    private void LateUpdate()
    {
        if (vehicle == null || controlledFarmer == null || sceneCamera == null)
        {
            return;
        }

        Transform focus = isDriving ? vehicle : controlledFarmer.Root;
        float distance = isDriving ? 10f : 6.5f;
        float height = isDriving ? 5f : 3.4f;
        float lookAhead = isDriving ? 12f : 1.4f;
        if (isInsideHome)
        {
            distance = 1.5f;
            height = 2.4f;
        }
        else if (isInsideWashroom)
        {
            distance = 1.2f;
            height = 2f;
        }
        Vector3 targetPosition = focus.position - focus.forward * distance + Vector3.up * height;
        sceneCamera.transform.position = Vector3.SmoothDamp(
            sceneCamera.transform.position,
            targetPosition,
            ref cameraVelocity,
            0.3f);
        sceneCamera.transform.LookAt(focus.position + focus.forward * lookAhead + Vector3.up * 1.3f);
    }

    private void OnGUI()
    {
        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 23,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(1f, 0.91f, 0.72f) }
            };
            hintStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                normal = { textColor = new Color(1f, 0.91f, 0.78f) }
            };
            dialogueStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 17,
                wordWrap = true,
                normal = { textColor = new Color(1f, 0.94f, 0.83f) }
            };
            panelStyle = new GUIStyle(GUI.skin.box)
            {
                normal = { background = CreatePanelTexture() }
            };
        }

        GUI.Box(new Rect(22f, 20f, 280f, 58f), GUIContent.none, panelStyle);
        GUI.Label(new Rect(38f, 28f, 250f, 38f), "JOURNEY OF DUST", titleStyle);
        GUI.Box(new Rect(22f, Screen.height - 62f, 500f, 42f), GUIContent.none, panelStyle);
        string controls = isDriving
            ? "WASD / ARROWS - DRIVE   E - EXIT SUV   ESC - QUIT"
            : "WASD / ARROWS - WALK   E - INTERACT   ESC - QUIT";
        GUI.Label(new Rect(38f, Screen.height - 51f, 476f, 24f), controls, hintStyle);

        if (wifeDialogueLine >= 0)
        {
            float panelWidth = Mathf.Min(Screen.width - 44f, 680f);
            float panelX = (Screen.width - panelWidth) * 0.5f;
            float panelY = Screen.height - 214f;
            GUI.Box(new Rect(panelX, panelY, panelWidth, 132f), GUIContent.none, panelStyle);
            GUI.Label(new Rect(panelX + 20f, panelY + 10f, panelWidth - 40f, 30f), "WIFE", titleStyle);
            GUI.Label(new Rect(panelX + 20f, panelY + 47f, panelWidth - 40f, 48f), WifeDialogue[wifeDialogueLine], dialogueStyle);
            GUI.Label(new Rect(panelX + 20f, panelY + 103f, panelWidth - 40f, 22f), "E  -  CONTINUE", hintStyle);
        }
        else if (interactionMessageUntil > Time.time && !string.IsNullOrEmpty(interactionMessage))
        {
            float panelWidth = Mathf.Min(Screen.width - 44f, 560f);
            float panelX = (Screen.width - panelWidth) * 0.5f;
            GUI.Box(new Rect(panelX, Screen.height - 122f, panelWidth, 50f), GUIContent.none, panelStyle);
            GUI.Label(new Rect(panelX + 18f, Screen.height - 110f, panelWidth - 36f, 28f), interactionMessage, hintStyle);
        }
        else if (!string.IsNullOrEmpty(interactionPrompt))
        {
            const float promptWidth = 430f;
            float promptX = (Screen.width - promptWidth) * 0.5f;
            GUI.Box(new Rect(promptX, Screen.height - 122f, promptWidth, 42f), GUIContent.none, panelStyle);
            GUI.Label(new Rect(promptX + 18f, Screen.height - 111f, promptWidth - 36f, 24f), interactionPrompt, hintStyle);
        }

        if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape)
        {
            Application.Quit();
        }
    }

    private static Texture2D CreatePanelTexture()
    {
        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave
        };
        texture.SetPixel(0, 0, new Color(0.035f, 0.035f, 0.04f, 0.72f));
        texture.Apply();
        return texture;
    }

    public void BuildScene()
    {
        animals.Clear();
        villagers.Clear();
        cats.Clear();
        homeInteractions.Clear();
        washroomInteractions.Clear();
        wife = null;
        controlledFarmer = null;
        homeLantern = null;
        wifeDialogueLine = -1;
        driveSpeed = 0f;
        farmerMoveDirection = Vector3.zero;
        isDriving = false;
        isInsideHome = false;
        isInsideWashroom = false;
        homeLanternOn = true;
        interactionMessage = string.Empty;
        interactionMessageUntil = 0f;
        Transform existing = transform.Find(GeneratedRootName);
        if (existing != null)
        {
            DestroyObject(existing.gameObject);
        }

        Transform world = new GameObject(GeneratedRootName).transform;
        world.SetParent(transform, false);

        Material sand = LoadMaterial("Sand");
        Material litSand = LoadMaterial("LitSand");
        Material road = LoadMaterial("Road");
        Material roadPaint = LoadMaterial("RoadPaint");
        Material houseWall = LoadMaterial("HouseWall");
        Material roof = LoadMaterial("Roof");
        Material dark = LoadMaterial("Dark");
        Material glass = LoadMaterial("Glass");
        Material body = LoadMaterial("VehicleBody");
        Material warmMetal = LoadMaterial("WarmMetal");
        Material lamp = LoadMaterial("Headlight");
        Material tailLamp = LoadMaterial("TailLight");
        Material tire = LoadMaterial("Tire");
        Material rock = LoadMaterial("Rock");
        Material scrub = LoadMaterial("Scrub");
        Material stem = LoadMaterial("Stem");
        Material signFace = LoadMaterial("RoadSignFace");
        Material signBorder = LoadMaterial("RoadSignBorder");
        Material galvanizedSteel = LoadMaterial("GalvanizedSteel");
        Material palmTrunk = LoadMaterial("PalmTrunk");
        Material palmLeaf = LoadMaterial("PalmLeaf");
        Material goatCoat = LoadMaterial("GoatCoat");
        Material goatPatch = LoadMaterial("GoatPatch");
        Material camelCoat = LoadMaterial("CamelCoat");
        Material camelHump = LoadMaterial("CamelHump");
        Material animalEye = LoadMaterial("AnimalEye");
        Material eyeWhite = LoadMaterial("EyeWhite");
        Material hoof = LoadMaterial("Hoof");
        Material skin = LoadMaterial("Skin");
        Material robeCream = LoadMaterial("RobeCream");
        Material robeTeal = LoadMaterial("RobeTeal");
        Material robeRust = LoadMaterial("RobeRust");
        Material robeBlue = LoadMaterial("RobeBlue");
        Material scarfGold = LoadMaterial("ScarfGold");
        Material cheek = LoadMaterial("Cheek");

        SetupLighting();
        CreateBackdrop(world);
        CreateTerrain(world, sand);
        CreateRoad(world, road, roadPaint);
        CreateHome(world, houseWall, roof, dark);
        homeLantern = world.Find("Warm light inside family home").GetComponent<Light>();
        CreateHomeInteractions();
        CreateVillageHouse(world, "West edge home", new Vector3(-19f, 0f, 67f), houseWall, roof, dark, warmMetal);
        CreateVillageHouse(world, "East road home", new Vector3(30f, 0f, 65f), houseWall, roof, dark, warmMetal);
        CreateVillageHouse(world, "West market home", new Vector3(-22f, 0f, 91f), houseWall, roof, dark, warmMetal);
        CreateVillageHouse(world, "South market home", new Vector3(34f, 0f, 78f), houseWall, roof, dark, warmMetal);
        cats.Add(CreateHomeCat(world));
        wheels.Clear();
        vehicle = CreateVehicle(world, body, dark, glass, warmMetal, lamp, tailLamp, tire, wheels);
        CreateRoadsideDetails(world, rock, scrub, stem, signFace, signBorder, galvanizedSteel);
        CreateVillagePalms(world, palmTrunk, palmLeaf, stem);
        CreateVillageLife(
            world,
            goatCoat,
            goatPatch,
            camelCoat,
            camelHump,
            animalEye,
            eyeWhite,
            hoof,
            skin,
            robeCream,
            robeTeal,
            robeRust,
            robeBlue,
            scarfGold,
            cheek);
        CreateVillageCenter(world);
        CreateWashroomInteractions();
        sceneCamera = CreateCamera(world);
        Debug.Log($"Journey of Dust environment ready: {world.GetComponentsInChildren<Renderer>().Length} renderers.");
    }

    private void CacheSceneObjects()
    {
        Transform world = transform.Find(GeneratedRootName);
        if (world == null)
        {
            return;
        }

        Transform vehicleTransform = world.Find("Traveler SUV");
        vehicle = vehicleTransform;
        Camera mainCamera = Camera.main;
        sceneCamera = mainCamera != null ? mainCamera : world.GetComponentInChildren<Camera>();
    }

    private static void SetupLighting()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.34f, 0.29f, 0.25f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.73f, 0.48f, 0.34f);
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.0025f;

        GameObject lightObject = new GameObject("Desert sunset light");
        Light sun = lightObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = new Color(1f, 0.76f, 0.55f);
        sun.intensity = 1.28f;
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.82f;
        sun.shadowResolution = UnityEngine.Rendering.LightShadowResolution.High;
        lightObject.transform.rotation = Quaternion.Euler(28f, -32f, 0f);
        QualitySettings.antiAliasing = 4;
    }

    private static void CreateBackdrop(Transform parent)
    {
        Texture2D texture = Resources.Load<Texture2D>("Sunset");
        if (texture == null)
        {
            Debug.LogWarning("Sunset backdrop is missing from Assets/Resources/Sunset.png.");
            return;
        }

        const float width = 440f;
        const float height = 282f;
        Mesh mesh = new Mesh { name = "Cropped sunset backdrop" };
        mesh.vertices = new[]
        {
            new Vector3(-width / 2f, -height / 2f, 0f),
            new Vector3(width / 2f, -height / 2f, 0f),
            new Vector3(width / 2f, height / 2f, 0f),
            new Vector3(-width / 2f, height / 2f, 0f)
        };
        mesh.uv = new[]
        {
            new Vector2(0f, 0f),
            new Vector2(1f, 0f),
            new Vector2(1f, 1f),
            new Vector2(0f, 1f)
        };
        mesh.triangles = new[] { 0, 2, 1, 0, 3, 2 };
        mesh.RecalculateNormals();

        GameObject backdrop = new GameObject("Sunset backdrop");
        backdrop.transform.SetParent(parent, false);
        backdrop.transform.localPosition = new Vector3(0f, 3f, 190f);
        MeshFilter filter = backdrop.AddComponent<MeshFilter>();
        filter.sharedMesh = mesh;
        MeshRenderer renderer = backdrop.AddComponent<MeshRenderer>();
        Material backdropMaterial = Resources.Load<Material>("Materials/Backdrop");
        if (backdropMaterial == null)
        {
            throw new InvalidOperationException("Backdrop material is missing from Assets/Resources/Materials.");
        }

        Material material = new Material(backdropMaterial) { mainTexture = texture };
        renderer.sharedMaterial = material;
    }

    private static void CreateTerrain(Transform parent, Material sand)
    {
        const int columns = 140;
        const int rows = 180;
        const float minX = -100f;
        const float maxX = 100f;
        const float minZ = -25f;
        const float maxZ = 190f;
        Vector3[] vertices = new Vector3[(columns + 1) * (rows + 1)];
        Vector2[] uvs = new Vector2[vertices.Length];
        int[] triangles = new int[columns * rows * 6];
        int index = 0;

        for (int row = 0; row <= rows; row++)
        {
            float z = Mathf.Lerp(minZ, maxZ, row / (float)rows);
            for (int column = 0; column <= columns; column++)
            {
                float x = Mathf.Lerp(minX, maxX, column / (float)columns);
                int vertexIndex = row * (columns + 1) + column;
                vertices[vertexIndex] = new Vector3(x, GetTerrainHeight(x, z), z);
                uvs[vertexIndex] = new Vector2((x - minX) / 12f, (z - minZ) / 12f);
            }
        }

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                int first = row * (columns + 1) + column;
                int nextRow = first + columns + 1;
                triangles[index++] = first;
                triangles[index++] = nextRow;
                triangles[index++] = first + 1;
                triangles[index++] = nextRow;
                triangles[index++] = nextRow + 1;
                triangles[index++] = first + 1;
            }
        }

        Mesh terrain = new Mesh { name = "Rolling desert terrain" };
        terrain.vertices = vertices;
        terrain.uv = uvs;
        terrain.triangles = triangles;
        terrain.RecalculateNormals();

        GameObject terrainObject = new GameObject("Rolling desert terrain");
        terrainObject.transform.SetParent(parent, false);
        terrainObject.AddComponent<MeshFilter>().sharedMesh = terrain;
        MeshRenderer renderer = terrainObject.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = sand;
    }

    private void CreateRoad(Transform parent, Material asphalt, Material markings)
    {
        CreateBox("Desert road", parent, asphalt, new Vector3(0f, 0.01f, 78f), new Vector3(9f, 0.14f, 210f));
        CreateBox("Left road edge", parent, markings, new Vector3(-4.25f, 0.09f, 78f), new Vector3(0.11f, 0.025f, 210f));
        CreateBox("Right road edge", parent, markings, new Vector3(4.25f, 0.09f, 78f), new Vector3(0.11f, 0.025f, 210f));

        for (int i = 0; i < 22; i++)
        {
            float z = -17f + i * 8.7f;
            CreateBox("Road center dash", parent, markings, new Vector3(0f, 0.095f, z), new Vector3(0.12f, 0.025f, 3.2f));
        }
    }

    private static void CreateHome(Transform parent, Material wall, Material roof, Material dark)
    {
        Vector3 home = new Vector3(HomeX, GetTerrainHeight(HomeX, HomeZ), HomeZ);
        Material wood = LoadMaterial("PalmTrunk");
        Material cream = LoadMaterial("RobeCream");
        Material teal = LoadMaterial("RobeTeal");
        Material rust = LoadMaterial("RobeRust");
        Material blue = LoadMaterial("RobeBlue");
        Material gold = LoadMaterial("ScarfGold");
        Material brass = LoadMaterial("WarmMetal");
        Material herb = LoadMaterial("PalmLeaf");
        Material sand = LoadMaterial("LitSand");
        Material lamp = LoadMaterial("Headlight");

        CreateHomeShell(parent, wall, home);
        CreateHomeInterior(parent, home, sand, wood, roof, rust, teal, cream, gold, dark);
        CreateHomeCourtyard(parent, home, sand, wood, roof, cream, rust, teal, herb, brass, lamp, gold);
        CreateHomeUpperShell(parent, wall, home);
        CreateHomeBedroom(parent, home, wood, roof, rust, teal, cream, gold, dark, lamp, brass);
        CreateBox("Broad sandstone foundation", parent, roof, home + new Vector3(0f, 0.11f, 0f), new Vector3(10.3f, 0.22f, 8.3f));
        CreateBox("First floor roof and second floor deck", parent, roof, home + new Vector3(0f, 4.95f, 0f), new Vector3(10f, 0.36f, 8f));
        CreateBox("Upper front balcony door", parent, dark, home + new Vector3(0f, 6.5f, -3.56f), new Vector3(1.55f, 2.65f, 0.12f));
        CreateBox("Upper balcony door frame", parent, roof, home + new Vector3(0f, 7.88f, -3.67f), new Vector3(1.9f, 0.16f, 0.3f));
        CreateBox("Upper balcony door left jamb", parent, roof, home + new Vector3(-0.88f, 6.5f, -3.67f), new Vector3(0.14f, 2.65f, 0.3f));
        CreateBox("Upper balcony door right jamb", parent, roof, home + new Vector3(0.88f, 6.5f, -3.67f), new Vector3(0.14f, 2.65f, 0.3f));
        for (int side = -1; side <= 1; side += 2)
        {
            float windowX = side * 2.8f;
            CreateBox("Upper floor window sill", parent, roof, home + new Vector3(windowX, 5.49f, -3.64f), new Vector3(2.35f, 0.14f, 0.3f));
            CreateBox("Upper window awning", parent, roof, home + new Vector3(windowX, 8.13f, -3.78f), new Vector3(2.45f, 0.16f, 0.65f));
            for (int mullion = -1; mullion <= 1; mullion++)
            {
                CreateBox("Upper window mullion", parent, brass, home + new Vector3(windowX + mullion * 0.7f, 6.76f, -3.54f), new Vector3(0.06f, 2.42f, 0.07f));
            }
            CreateBox("Upper window curtain left", parent, cream, home + new Vector3(windowX - 0.94f, 6.76f, -3.14f), new Vector3(0.22f, 2.18f, 0.08f));
            CreateBox("Upper window curtain right", parent, cream, home + new Vector3(windowX + 0.94f, 6.76f, -3.14f), new Vector3(0.22f, 2.18f, 0.08f));
            CreateBox("Upper balcony flower pot", parent, roof, home + new Vector3(side * 2.35f, 5.67f, -4.2f), new Vector3(0.72f, 0.36f, 0.5f));
            for (int leaf = -1; leaf <= 1; leaf++)
            {
                CreateShape("Balcony herb", parent, herb, PrimitiveType.Sphere, home + new Vector3(side * 2.35f + leaf * 0.2f, 5.98f, -4.25f), new Vector3(0.32f, 0.42f, 0.3f));
            }
        }

        CreateBox("Upper balcony floor", parent, roof, home + new Vector3(0f, 5.25f, -4.28f), new Vector3(5.8f, 0.22f, 1.65f));
        CreateBox("Upper balcony front rail", parent, wood, home + new Vector3(0f, 6.08f, -5.02f), new Vector3(5.8f, 0.12f, 0.12f));
        CreateBox("Upper balcony lower rail", parent, wood, home + new Vector3(0f, 5.48f, -5.02f), new Vector3(5.8f, 0.1f, 0.1f));
        for (int post = -5; post <= 5; post++)
        {
            float postX = post * 0.52f;
            CreateBox("Upper balcony baluster", parent, wood, home + new Vector3(postX, 5.77f, -5.02f), new Vector3(0.1f, 0.62f, 0.1f));
        }
        for (int side = -1; side <= 1; side += 2)
        {
            CreateBox("Balcony side handrail", parent, wood, home + new Vector3(side * 2.84f, 6.08f, -4.28f), new Vector3(0.12f, 0.12f, 1.55f));
            CreateBox("Balcony side baluster", parent, wood, home + new Vector3(side * 2.84f, 5.77f, -4.28f), new Vector3(0.1f, 0.62f, 0.1f));
        }
        CreateShape("Balcony laundry line", parent, wood, PrimitiveType.Capsule, home + new Vector3(0f, 6.52f, -4.93f), new Vector3(0.035f, 2.2f, 0.035f), new Vector3(0f, 0f, 90f));
        Material[] laundryColors = { cream, teal, rust, blue };
        for (int item = 0; item < laundryColors.Length; item++)
        {
            float clothX = -1.65f + item * 0.92f;
            CreateBox("Balcony laundry", parent, laundryColors[item], home + new Vector3(clothX, 5.98f, -4.86f), new Vector3(0.72f, 1.02f, 0.08f), new Vector3(0f, 0f, (item % 2 == 0 ? -1f : 1f) * 5f));
        }
        CreateBox("Balcony laundry basket", parent, wood, home + new Vector3(2.25f, 5.52f, -4.82f), new Vector3(0.72f, 0.48f, 0.44f));
        CreateShape("Balcony folded blanket", parent, rust, PrimitiveType.Sphere, home + new Vector3(2.26f, 5.81f, -4.82f), new Vector3(0.72f, 0.2f, 0.4f));

        CreateBox("Second floor roof slab", parent, roof, home + new Vector3(0f, 9.15f, 0f), new Vector3(10f, 0.36f, 8f));
        CreateBox("Front rooftop parapet", parent, wall, home + new Vector3(0f, 9.44f, -3.75f), new Vector3(10f, 0.48f, 0.28f));
        CreateBox("Rear rooftop parapet", parent, wall, home + new Vector3(0f, 9.44f, 3.75f), new Vector3(10f, 0.48f, 0.28f));
        CreateBox("Left rooftop parapet", parent, wall, home + new Vector3(-4.85f, 9.44f, 0f), new Vector3(0.28f, 0.48f, 7.5f));
        CreateBox("Right rooftop parapet", parent, wall, home + new Vector3(4.85f, 9.44f, 0f), new Vector3(0.28f, 0.48f, 7.5f));
        CreateBox("Front door", parent, dark, home + new Vector3(0f, 1.2f, -3.56f), new Vector3(1.55f, 2.4f, 0.12f));
        CreateBox("Door lintel", parent, roof, home + new Vector3(0f, 2.48f, -3.64f), new Vector3(1.9f, 0.16f, 0.3f));
        CreateBox("Door jamb left", parent, roof, home + new Vector3(-0.88f, 1.2f, -3.64f), new Vector3(0.14f, 2.4f, 0.3f));
        CreateBox("Door jamb right", parent, roof, home + new Vector3(0.88f, 1.2f, -3.64f), new Vector3(0.14f, 2.4f, 0.3f));
        CreateStoneArch(parent, roof, home, Vector3.zero, 0.62f, 8);
        CreateBox("Upper floor door inset", parent, wood, home + new Vector3(0f, 6.45f, -3.65f), new Vector3(0.9f, 1.65f, 0.04f));
        CreateBox("Door upper inset", parent, wood, home + new Vector3(0f, 1.78f, -3.64f), new Vector3(0.95f, 0.78f, 0.04f));
        CreateBox("Door lower inset", parent, wood, home + new Vector3(0f, 0.65f, -3.64f), new Vector3(0.95f, 0.72f, 0.04f));
        CreateBox("Door brass handle", parent, brass, home + new Vector3(0.52f, 1.15f, -3.69f), new Vector3(0.09f, 0.18f, 0.08f));
        CreateBox("Window awning left", parent, roof, home + new Vector3(-2.8f, 3.68f, -3.78f), new Vector3(2.4f, 0.16f, 0.65f));
        CreateBox("Window awning right", parent, roof, home + new Vector3(2.8f, 3.68f, -3.78f), new Vector3(2.4f, 0.16f, 0.65f));
        for (int side = -1; side <= 1; side += 2)
        {
            float windowX = side * 2.8f;
            CreateBox("Ground floor window sill", parent, roof, home + new Vector3(windowX, 0.68f, -3.59f), new Vector3(2.35f, 0.16f, 0.42f));
            for (int mullion = -1; mullion <= 1; mullion++)
            {
                CreateBox("Window timber grille", parent, wood, home + new Vector3(windowX + mullion * 0.7f, 2.05f, -3.54f), new Vector3(0.06f, 2.55f, 0.08f));
            }
            CreateBox("Window curtain left", parent, cream, home + new Vector3(windowX - 0.95f, 2.05f, -3.26f), new Vector3(0.24f, 2.32f, 0.08f));
            CreateBox("Window curtain right", parent, cream, home + new Vector3(windowX + 0.95f, 2.05f, -3.26f), new Vector3(0.24f, 2.32f, 0.08f));
            CreateBox("Window curtain valance", parent, teal, home + new Vector3(windowX, 3.43f, -3.25f), new Vector3(2.0f, 0.17f, 0.1f));
            for (int shutter = -1; shutter <= 1; shutter += 2)
            {
                CreateBox("Folded wooden window shutter", parent, wood, home + new Vector3(windowX + shutter * 1.2f, 2.05f, -3.59f), new Vector3(0.26f, 2.5f, 0.12f));
            }
        }
        CreateBox("Front step", parent, dark, home + new Vector3(0f, 0.18f, -4.05f), new Vector3(2.1f, 0.36f, 1f));
        CreateBox("Lower front step", parent, roof, home + new Vector3(0f, 0.07f, -4.62f), new Vector3(2.6f, 0.14f, 0.55f));
        CreateBox("Home foundation", parent, dark, home + new Vector3(0f, 0.16f, 0f), new Vector3(9.4f, 0.32f, 7.4f));
        CreateCylinder("Rooftop water tank", parent, roof, home + new Vector3(-2.6f, 9.62f, 0.2f), new Vector3(0.68f, 0.48f, 0.68f), Vector3.zero, null, false);

        for (int i = -4; i <= 4; i += 2)
        {
            CreateBox("Terracotta roof merlon", parent, roof, home + new Vector3(i, 9.94f, -3.78f), new Vector3(0.62f, 0.52f, 0.34f));
            CreateBox("Rear roof merlon", parent, roof, home + new Vector3(i, 9.94f, 3.78f), new Vector3(0.62f, 0.52f, 0.34f));
        }
        for (int i = -2; i <= 2; i++)
        {
            CreateBox("Side roof merlon", parent, roof, home + new Vector3(-4.88f, 9.94f, i * 1.35f), new Vector3(0.34f, 0.52f, 0.62f));
            CreateBox("Opposite roof merlon", parent, roof, home + new Vector3(4.88f, 9.94f, i * 1.35f), new Vector3(0.34f, 0.52f, 0.62f));
        }

        CreateBox("Wind tower", parent, wall, home + new Vector3(2.65f, 10.3f, 0.8f), new Vector3(1.45f, 1.9f, 1.45f));
        CreateBox("Wind tower crown", parent, roof, home + new Vector3(2.65f, 11.28f, 0.8f), new Vector3(1.72f, 0.18f, 1.72f));
        for (int slot = -1; slot <= 1; slot++)
        {
            CreateBox("Wind tower vent", parent, dark, home + new Vector3(2.65f + slot * 0.31f, 10.35f, -0.02f), new Vector3(0.12f, 0.62f, 0.08f));
        }
    }

    private void CreateHomeInteractions()
    {
        homeInteractions.Add(new HomeInteraction
        {
            Position = new Vector3(HomeX, 0f, HomeZ - 0.15f),
            Prompt = "E - POUR SOME TEA",
            Action = () => ShowInteractionMessage("The tea is warm. Your family can rest together for a moment.")
        });
        homeInteractions.Add(new HomeInteraction
        {
            Position = new Vector3(HomeX - 1.25f, 0f, HomeZ - 1.42f),
            Prompt = "E - PICK UP THE TOY",
            Action = () => ShowInteractionMessage("The children left their toy beside the family rug.")
        });
        homeInteractions.Add(new HomeInteraction
        {
            Position = new Vector3(HomeX + 1.3f, 0f, HomeZ - 1.28f),
            Prompt = "E - READ A STORY",
            Action = () => ShowInteractionMessage("A well-loved storybook is ready for tonight.")
        });
        homeInteractions.Add(new HomeInteraction
        {
            Position = new Vector3(HomeX + 3.26f, 0f, HomeZ - 0.88f),
            Prompt = "E - CHECK THE KITCHEN",
            Action = () => ShowInteractionMessage("The family pantry is stocked for the evening.")
        });
        homeInteractions.Add(new HomeInteraction
        {
            Position = new Vector3(HomeX, 0f, HomeZ + 3f),
            Prompt = "E - LOOK AT THE FAMILY PORTRAIT",
            Action = () => ShowInteractionMessage("A portrait of the family who made this house a home.")
        });
        homeInteractions.Add(new HomeInteraction
        {
            Position = new Vector3(HomeX, 0f, HomeZ + 0.5f),
            Prompt = "E - TOGGLE THE HOME LANTERN",
            Action = () =>
            {
                homeLanternOn = !homeLanternOn;
                if (homeLantern != null)
                {
                    homeLantern.enabled = homeLanternOn;
                }
                ShowInteractionMessage(homeLanternOn ? "The home lantern is on." : "The home lantern is off.");
            }
        });
    }

    private void CreateWashroomInteractions()
    {
        washroomInteractions.Add(new HomeInteraction
        {
            Position = new Vector3(WashroomX - 2.45f, 0f, WashroomZ + 0.7f),
            Prompt = "E - USE THE SINK",
            Action = () => ShowInteractionMessage("You wash the dust from your hands.")
        });
        washroomInteractions.Add(new HomeInteraction
        {
            Position = new Vector3(WashroomX + 2.35f, 0f, WashroomZ + 0.8f),
            Prompt = "E - CHECK THE STALL",
            Action = () => ShowInteractionMessage("The washroom is clean and ready to use.")
        });
    }

    private static void CreateVillageHouse(
        Transform parent,
        string name,
        Vector3 center,
        Material wall,
        Material roof,
        Material dark,
        Material trim)
    {
        Transform house = new GameObject(name).transform;
        house.SetParent(parent, false);
        float ground = GetTerrainHeight(center.x, center.z);
        house.localPosition = new Vector3(center.x, ground, center.z);

        CreateBox("Sandstone house foundation", house, roof, new Vector3(0f, 0.12f, 0f), new Vector3(8.1f, 0.24f, 7.1f));
        CreateBox("House rear wall", house, wall, new Vector3(0f, 1.8f, 3.15f), new Vector3(7.5f, 3.4f, 0.28f));
        CreateBox("House west wall", house, wall, new Vector3(-3.62f, 1.8f, 0f), new Vector3(0.28f, 3.4f, 6.3f));
        CreateBox("House east wall", house, wall, new Vector3(3.62f, 1.8f, 0f), new Vector3(0.28f, 3.4f, 6.3f));
        CreateBox("House front wall left", house, wall, new Vector3(-2.45f, 1.8f, -3.15f), new Vector3(2.3f, 3.4f, 0.28f));
        CreateBox("House front wall right", house, wall, new Vector3(2.45f, 1.8f, -3.15f), new Vector3(2.3f, 3.4f, 0.28f));
        CreateBox("House front wall over door", house, wall, new Vector3(0f, 2.85f, -3.15f), new Vector3(1.7f, 1.3f, 0.28f));
        CreateBox("House roof", house, roof, new Vector3(0f, 3.58f, 0f), new Vector3(8f, 0.3f, 7f));
        CreateBox("House front door", house, dark, new Vector3(0f, 1.05f, -3.28f), new Vector3(1.45f, 2.1f, 0.1f));
        CreateBox("House door lintel", house, trim, new Vector3(0f, 2.22f, -3.34f), new Vector3(1.8f, 0.16f, 0.22f));

        for (int side = -1; side <= 1; side += 2)
        {
            float windowX = side * 2.45f;
            CreateBox("House front window", house, dark, new Vector3(windowX, 1.9f, -3.32f), new Vector3(1.32f, 1.2f, 0.08f));
            CreateBox("House window sill", house, trim, new Vector3(windowX, 1.25f, -3.37f), new Vector3(1.52f, 0.12f, 0.2f));
            CreateBox("House window mullion", house, trim, new Vector3(windowX, 1.9f, -3.39f), new Vector3(0.06f, 1.2f, 0.07f));
        }

        CreateBox("House front step", house, roof, new Vector3(0f, 0.16f, -3.78f), new Vector3(2.05f, 0.32f, 1.05f));
        CreateBox("House roof front parapet", house, wall, new Vector3(0f, 3.82f, -3.34f), new Vector3(7.9f, 0.25f, 0.24f));
        CreateBox("House rooftop water tank", house, roof, new Vector3(2.4f, 4.28f, 1.6f), new Vector3(1.45f, 0.72f, 1.4f));
        for (int side = -1; side <= 1; side += 2)
        {
            CreateShape("House courtyard water jar", house, trim, PrimitiveType.Sphere, new Vector3(side * 4.7f, 0.55f, -3.65f), new Vector3(0.62f, 0.92f, 0.62f));
        }
    }

    private static void CreateHomeShell(Transform parent, Material wall, Vector3 home)
    {
        CreateBox("Rear house wall", parent, wall, home + new Vector3(0f, 2.4f, 3.35f), new Vector3(9f, 4.8f, 0.3f));
        CreateBox("Left house wall", parent, wall, home + new Vector3(-4.35f, 2.4f, 0f), new Vector3(0.3f, 4.8f, 7f));
        CreateBox("Right house wall", parent, wall, home + new Vector3(4.35f, 2.4f, 0f), new Vector3(0.3f, 4.8f, 7f));
        float frontZ = -3.35f;
        CreateBox("Left front wall pier", parent, wall, home + new Vector3(-4.175f, 2.4f, frontZ), new Vector3(0.65f, 4.8f, 0.3f));
        CreateBox("Left door and window pier", parent, wall, home + new Vector3(-1.2625f, 2.4f, frontZ), new Vector3(0.975f, 4.8f, 0.3f));
        CreateBox("Right door and window pier", parent, wall, home + new Vector3(1.2625f, 2.4f, frontZ), new Vector3(0.975f, 4.8f, 0.3f));
        CreateBox("Right front wall pier", parent, wall, home + new Vector3(4.175f, 2.4f, frontZ), new Vector3(0.65f, 4.8f, 0.3f));
        for (int side = -1; side <= 1; side += 2)
        {
            CreateBox("Lower wall below living room window", parent, wall, home + new Vector3(side * 2.8f, 0.325f, frontZ), new Vector3(2.1f, 0.65f, 0.3f));
            CreateBox("Wall above living room window", parent, wall, home + new Vector3(side * 2.8f, 4.175f, frontZ), new Vector3(2.1f, 1.25f, 0.3f));
        }
        CreateBox("Wall above front entry", parent, wall, home + new Vector3(0f, 3.6f, frontZ), new Vector3(1.55f, 2.4f, 0.3f));
    }

    private static void CreateHomeUpperShell(Transform parent, Material wall, Vector3 home)
    {
        CreateBox("Upper rear house wall", parent, wall, home + new Vector3(0f, 7.05f, 3.35f), new Vector3(9f, 3.8f, 0.3f));
        CreateBox("Upper left house wall", parent, wall, home + new Vector3(-4.35f, 7.05f, 0f), new Vector3(0.3f, 3.8f, 7f));
        CreateBox("Upper right house wall", parent, wall, home + new Vector3(4.35f, 7.05f, 0f), new Vector3(0.3f, 3.8f, 7f));

        const float frontZ = -3.35f;
        CreateBox("Upper left front wall pier", parent, wall, home + new Vector3(-4.175f, 7.05f, frontZ), new Vector3(0.65f, 3.8f, 0.3f));
        CreateBox("Upper left window pier", parent, wall, home + new Vector3(-1.2625f, 7.05f, frontZ), new Vector3(0.975f, 3.8f, 0.3f));
        CreateBox("Upper right window pier", parent, wall, home + new Vector3(1.2625f, 7.05f, frontZ), new Vector3(0.975f, 3.8f, 0.3f));
        CreateBox("Upper right front wall pier", parent, wall, home + new Vector3(4.175f, 7.05f, frontZ), new Vector3(0.65f, 3.8f, 0.3f));

        for (int side = -1; side <= 1; side += 2)
        {
            float windowX = side * 2.8f;
            CreateBox("Upper wall below bedroom window", parent, wall, home + new Vector3(windowX, 5.3f, frontZ), new Vector3(2.1f, 0.3f, 0.3f));
            CreateBox("Upper wall above bedroom window", parent, wall, home + new Vector3(windowX, 8.5f, frontZ), new Vector3(2.1f, 0.9f, 0.3f));
        }

        CreateBox("Upper wall above balcony door", parent, wall, home + new Vector3(0f, 8.3875f, frontZ), new Vector3(1.55f, 1.125f, 0.3f));
    }

    private static void CreateHomeInterior(
        Transform parent,
        Vector3 home,
        Material floor,
        Material wood,
        Material roof,
        Material rug,
        Material cushions,
        Material curtains,
        Material gold,
        Material dark)
    {
        CreateBox("Warm home floor", parent, floor, home + new Vector3(0f, 0.28f, 0f), new Vector3(8.35f, 0.12f, 6.35f));
        CreateBox("Crooked family rug", parent, rug, home + new Vector3(0.1f, 0.39f, -0.05f), new Vector3(4.2f, 0.07f, 3.7f), new Vector3(0f, -3f, 0f));
        CreateBox("Rug woven border front", parent, gold, home + new Vector3(0.1f, 0.43f, -1.82f), new Vector3(4.1f, 0.025f, 0.08f));
        CreateBox("Rug woven border back", parent, gold, home + new Vector3(0.1f, 0.43f, 1.72f), new Vector3(4.1f, 0.025f, 0.08f));

        CreateRoundedBox("Family majlis sofa left", parent, cushions, home + new Vector3(-2.65f, 0.62f, 2.08f), new Vector3(2.35f, 0.58f, 1.08f));
        CreateRoundedBox("Family majlis sofa right", parent, cushions, home + new Vector3(2.65f, 0.62f, 2.08f), new Vector3(2.35f, 0.58f, 1.08f));
        CreateBox("Left sofa back", parent, wood, home + new Vector3(-2.65f, 1.02f, 2.55f), new Vector3(2.35f, 0.78f, 0.24f));
        CreateBox("Right sofa back", parent, wood, home + new Vector3(2.65f, 1.02f, 2.55f), new Vector3(2.35f, 0.78f, 0.24f));
        for (int seat = -1; seat <= 1; seat++)
        {
            CreateShape("Loose majlis cushion", parent, seat == 0 ? curtains : rug, PrimitiveType.Sphere, home + new Vector3(-2.65f + seat * 0.58f, 0.92f, 1.95f), new Vector3(0.62f, 0.36f, 0.42f));
            CreateShape("Loose majlis cushion", parent, seat == 1 ? curtains : rug, PrimitiveType.Sphere, home + new Vector3(2.65f + seat * 0.58f, 0.92f, 1.95f), new Vector3(0.62f, 0.36f, 0.42f));
        }

        CreateBox("Family portrait frame", parent, wood, home + new Vector3(0f, 3.08f, 3.17f), new Vector3(1.82f, 1.3f, 0.12f));
        CreateBox("Family portrait background", parent, dark, home + new Vector3(0f, 3.08f, 3.095f), new Vector3(1.58f, 1.06f, 0.035f));
        for (int member = -1; member <= 1; member++)
        {
            float x = member * 0.42f;
            Material clothes = member == 0 ? roof : (member < 0 ? curtains : rug);
            CreateShape("Smiling family portrait", parent, clothes, PrimitiveType.Capsule, home + new Vector3(x, 2.94f, 3.06f), new Vector3(0.28f, 0.36f, 0.06f));
            CreateShape("Family portrait face", parent, floor, PrimitiveType.Sphere, home + new Vector3(x, 3.32f, 3.05f), new Vector3(0.23f, 0.24f, 0.06f));
        }
        CreateBox("Living room keepsake shelf", parent, wood, home + new Vector3(2.45f, 2.08f, 3.12f), new Vector3(2.1f, 0.14f, 0.42f));
        CreateShape("Family keepsake vase", parent, roof, PrimitiveType.Cylinder, home + new Vector3(1.85f, 2.37f, 3.08f), new Vector3(0.22f, 0.36f, 0.22f));
        CreateShape("Child's drawing on wall", parent, curtains, PrimitiveType.Cube, home + new Vector3(-2.8f, 3.06f, 3.14f), new Vector3(0.92f, 0.76f, 0.06f));
        CreateShape("Child's drawing sun", parent, gold, PrimitiveType.Sphere, home + new Vector3(-3.02f, 3.23f, 3.08f), new Vector3(0.18f, 0.18f, 0.05f));
        CreateShape("Child's drawing house", parent, roof, PrimitiveType.Cube, home + new Vector3(-2.62f, 2.97f, 3.08f), new Vector3(0.26f, 0.26f, 0.05f));

        CreateRoundedBox("Low family tea table", parent, wood, home + new Vector3(0f, 0.54f, -0.15f), new Vector3(1.55f, 0.34f, 0.98f));
        CreateBox("Tea table brass tray", parent, gold, home + new Vector3(0f, 0.72f, -0.15f), new Vector3(1.15f, 0.04f, 0.72f));
        CreateShape("Tea cup", parent, curtains, PrimitiveType.Cylinder, home + new Vector3(-0.32f, 0.82f, -0.17f), new Vector3(0.16f, 0.1f, 0.16f));
        CreateShape("Tea pot", parent, roof, PrimitiveType.Sphere, home + new Vector3(0.3f, 0.87f, -0.12f), new Vector3(0.4f, 0.36f, 0.34f));
        CreateBox("Kitchen counter", parent, wood, home + new Vector3(3.43f, 0.89f, -0.15f), new Vector3(0.82f, 1.1f, 2.7f));
        CreateBox("Kitchen counter top", parent, gold, home + new Vector3(3.4f, 1.49f, -0.15f), new Vector3(0.96f, 0.1f, 2.85f));
        CreateShape("Kitchen storage pot", parent, rug, PrimitiveType.Sphere, home + new Vector3(3.26f, 1.78f, -0.88f), new Vector3(0.38f, 0.48f, 0.38f));
        CreateBox("Laundry basket", parent, wood, home + new Vector3(3.15f, 0.66f, 1.55f), new Vector3(0.78f, 0.65f, 0.78f));
        CreateShape("Laundry spilling over basket", parent, curtains, PrimitiveType.Sphere, home + new Vector3(3.18f, 1.02f, 1.55f), new Vector3(0.8f, 0.24f, 0.72f));
        CreateShape("Child's toy ball", parent, rug, PrimitiveType.Sphere, home + new Vector3(-1.25f, 0.53f, -1.42f), new Vector3(0.38f, 0.38f, 0.38f));
        CreateBox("Unstacked story books", parent, cushions, home + new Vector3(1.35f, 0.43f, -1.35f), new Vector3(0.72f, 0.16f, 0.58f), new Vector3(0f, 13f, 5f));
        CreateBox("Top story book", parent, gold, home + new Vector3(1.3f, 0.6f, -1.28f), new Vector3(0.6f, 0.12f, 0.5f), new Vector3(0f, -8f, -3f));
        CreateHomeLantern(parent, home + new Vector3(0f, 3.75f, 0.5f), curtains, gold, dark, true);
    }

    private static void CreateHomeBedroom(
        Transform parent,
        Vector3 home,
        Material wood,
        Material pottery,
        Material rug,
        Material blanket,
        Material cream,
        Material gold,
        Material dark,
        Material lamp,
        Material brass)
    {
        CreateBox("Family bedroom rug", parent, rug, home + new Vector3(-0.2f, 5.19f, 0.35f), new Vector3(4.3f, 0.05f, 3.6f));
        CreateBox("Family bed frame", parent, wood, home + new Vector3(-2.45f, 5.4f, 0.98f), new Vector3(2.55f, 0.38f, 2.55f));
        CreateBox("Family mattress", parent, cream, home + new Vector3(-2.45f, 5.61f, 0.98f), new Vector3(2.42f, 0.16f, 2.4f));
        CreateBox("Family quilt", parent, blanket, home + new Vector3(-2.45f, 5.72f, 0.36f), new Vector3(2.38f, 0.08f, 1.05f));
        CreateBox("Crocheted bed throw", parent, rug, home + new Vector3(-1.7f, 5.78f, -0.18f), new Vector3(0.8f, 0.1f, 0.62f), new Vector3(0f, 0f, -5f));
        CreateBox("Bedroom headboard", parent, wood, home + new Vector3(-2.45f, 5.96f, 2.28f), new Vector3(2.68f, 1.05f, 0.16f));
        for (int pillow = -1; pillow <= 1; pillow++)
        {
            CreateShape("Bedroom pillow", parent, pillow == 0 ? rug : cream, PrimitiveType.Sphere, home + new Vector3(-2.45f + pillow * 0.68f, 5.82f, 1.92f), new Vector3(0.62f, 0.2f, 0.42f));
        }

        CreateBox("Bedroom bedside table", parent, wood, home + new Vector3(-0.72f, 5.52f, 2.12f), new Vector3(0.72f, 0.66f, 0.72f));
        CreateBox("Bedside drawer front", parent, pottery, home + new Vector3(-0.72f, 5.55f, 1.74f), new Vector3(0.58f, 0.2f, 0.05f));
        CreateShape("Bedside lamp base", parent, brass, PrimitiveType.Cylinder, home + new Vector3(-0.72f, 5.91f, 2.12f), new Vector3(0.16f, 0.08f, 0.16f));
        CreateShape("Bedside lamp shade", parent, cream, PrimitiveType.Cylinder, home + new Vector3(-0.72f, 6.12f, 2.12f), new Vector3(0.3f, 0.2f, 0.3f));
        CreateHomeLantern(parent, home + new Vector3(0f, 7.95f, 0.65f), lamp, brass, wood, true);

        CreateBox("Family wardrobe", parent, wood, home + new Vector3(3.55f, 6.2f, 1.05f), new Vector3(1.28f, 2.05f, 1.1f));
        CreateBox("Wardrobe left door", parent, pottery, home + new Vector3(3.25f, 6.2f, 0.48f), new Vector3(0.55f, 1.92f, 0.06f));
        CreateBox("Wardrobe right door", parent, pottery, home + new Vector3(3.85f, 6.2f, 0.48f), new Vector3(0.55f, 1.92f, 0.06f));
        CreateShape("Wardrobe handle", parent, gold, PrimitiveType.Sphere, home + new Vector3(3.52f, 6.2f, 0.42f), new Vector3(0.07f, 0.12f, 0.06f));
        CreateShape("Wardrobe handle", parent, gold, PrimitiveType.Sphere, home + new Vector3(3.72f, 6.2f, 0.42f), new Vector3(0.07f, 0.12f, 0.06f));

        CreateBox("Family book shelf", parent, wood, home + new Vector3(1.28f, 6.25f, 2.95f), new Vector3(1.7f, 1.55f, 0.42f));
        CreateBox("Bedroom shelf middle", parent, gold, home + new Vector3(1.28f, 6.15f, 2.7f), new Vector3(1.56f, 0.08f, 0.36f));
        CreateBox("Bedroom shelf top", parent, gold, home + new Vector3(1.28f, 6.72f, 2.7f), new Vector3(1.56f, 0.08f, 0.36f));
        for (int book = -2; book <= 2; book++)
        {
            Material bookColor = book % 2 == 0 ? blanket : rug;
            CreateBox("Bedroom story book", parent, bookColor, home + new Vector3(1.28f + book * 0.22f, 6.39f, 2.7f), new Vector3(0.16f, 0.38f, 0.22f), new Vector3(0f, 0f, book * 3f));
        }
        CreateShape("Child's stuffed toy", parent, rug, PrimitiveType.Sphere, home + new Vector3(-0.9f, 5.48f, -0.65f), new Vector3(0.4f, 0.42f, 0.4f));
        CreateBox("Family laundry basket upstairs", parent, wood, home + new Vector3(3.45f, 5.52f, -0.9f), new Vector3(0.72f, 0.62f, 0.72f));
        CreateShape("Folded family laundry", parent, blanket, PrimitiveType.Sphere, home + new Vector3(3.45f, 5.86f, -0.9f), new Vector3(0.72f, 0.18f, 0.68f));
        CreateBox("Family bedroom photo frame", parent, wood, home + new Vector3(-0.15f, 7.42f, 3.17f), new Vector3(1.25f, 0.92f, 0.1f));
        CreateBox("Family bedroom photo", parent, rug, home + new Vector3(-0.15f, 7.42f, 3.105f), new Vector3(1.03f, 0.7f, 0.035f));
    }

    private static void CreateHomeCourtyard(
        Transform parent,
        Vector3 home,
        Material sand,
        Material wood,
        Material pottery,
        Material cream,
        Material rug,
        Material cushion,
        Material plants,
        Material brass,
        Material lamp,
        Material gold)
    {
        CreateGroundPatch(parent, "Home's swept front courtyard", sand, new Vector3(HomeX, 0f, HomeZ - 5.15f), 11f, 5.3f, 0.035f, 5);
        CreateBox("Woven porch rug", parent, rug, home + new Vector3(0f, 0.09f, -5.78f), new Vector3(2.1f, 0.08f, 1.65f), new Vector3(0f, 2f, 0f));
        CreateBox("Porch rug gold stripe", parent, gold, home + new Vector3(0f, 0.14f, -5.78f), new Vector3(1.82f, 0.025f, 0.08f));
        CreateBox("Porch rug cross stripe", parent, gold, home + new Vector3(0f, 0.145f, -5.78f), new Vector3(0.08f, 0.025f, 1.35f));

        for (int side = -1; side <= 1; side += 2)
        {
            float benchX = side * 3.55f;
            float benchZ = -5.35f;
            for (int leg = -1; leg <= 1; leg += 2)
            {
                CreateBox("Porch bench leg", parent, wood, home + new Vector3(benchX + leg * 0.62f, 0.23f, benchZ), new Vector3(0.14f, 0.46f, 0.14f));
            }
            CreateRoundedBox("Porch bench seat", parent, wood, home + new Vector3(benchX, 0.48f, benchZ), new Vector3(1.55f, 0.18f, 0.58f));
            CreateRoundedBox("Porch bench cushion", parent, side < 0 ? cushion : cream, home + new Vector3(benchX, 0.62f, benchZ), new Vector3(1.38f, 0.15f, 0.48f));
            CreateBox("Porch bench back", parent, wood, home + new Vector3(benchX, 0.91f, benchZ + 0.2f), new Vector3(1.55f, 0.62f, 0.14f));

            float windowX = side * 2.8f;
            CreateBox("Window herb planter", parent, wood, home + new Vector3(windowX, 0.4f, -3.92f), new Vector3(1.62f, 0.42f, 0.58f));
            for (int plant = -1; plant <= 1; plant++)
            {
                CreateShape("Homegrown porch herb", parent, plants, PrimitiveType.Sphere, home + new Vector3(windowX + plant * 0.42f, 0.72f, -4.05f), new Vector3(0.38f, 0.48f, 0.34f));
            }

            CreateHomeLantern(parent, home + new Vector3(side * 1.28f, 2.65f, -3.88f), lamp, brass, wood, false);
        }

        for (int side = -1; side <= 1; side += 2)
        {
            CreateShape("Water storage jar", parent, pottery, PrimitiveType.Sphere, home + new Vector3(side * 1.47f, 0.48f, -4.63f), new Vector3(0.64f, 0.86f, 0.64f));
            CreateShape("Water jar neck", parent, pottery, PrimitiveType.Cylinder, home + new Vector3(side * 1.47f, 0.91f, -4.63f), new Vector3(0.25f, 0.2f, 0.25f));
            CreateShape("Family sandals", parent, wood, PrimitiveType.Capsule, home + new Vector3(side * 0.28f, 0.1f, -4.95f), new Vector3(0.13f, 0.05f, 0.3f), new Vector3(0f, 0f, side * 5f));
        }
    }

    private static void CreateHomeLantern(Transform parent, Vector3 position, Material glass, Material metal, Material bracket, bool interior)
    {
        CreateBox("Home lantern bracket", parent, bracket, position + new Vector3(0f, 0.2f, 0.18f), new Vector3(0.12f, 0.1f, 0.4f));
        CreateBox("Home lantern frame", parent, metal, position, new Vector3(0.38f, 0.54f, 0.3f));
        CreateBox("Home lantern glow glass", parent, glass, position + new Vector3(0f, -0.02f, -0.02f), new Vector3(0.25f, 0.37f, 0.24f));
        CreateBox("Home lantern cap", parent, metal, position + new Vector3(0f, 0.3f, 0f), new Vector3(0.5f, 0.1f, 0.38f));
        GameObject lightObject = new GameObject(interior ? "Warm light inside family home" : "Porch lantern light");
        lightObject.transform.SetParent(parent, false);
        lightObject.transform.localPosition = position + new Vector3(0f, 0f, -0.12f);
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.58f, 0.3f);
        light.intensity = interior ? 1.15f : 0.55f;
        light.range = interior ? 9f : 4.5f;
        light.shadows = LightShadows.None;
    }

    private static CatRig CreateHomeCat(Transform parent)
    {
        Material fur = LoadMaterial("GoatCoat");
        Material patches = LoadMaterial("GoatPatch");
        Material eyes = LoadMaterial("AnimalEye");
        Material eyeWhite = LoadMaterial("EyeWhite");
        Material nose = LoadMaterial("Cheek");
        Material collar = LoadMaterial("RobeRust");
        Material bell = LoadMaterial("WarmMetal");

        GameObject cat = new GameObject("Family pet cat");
        cat.transform.SetParent(parent, false);
        float ground = GetTerrainHeight(HomeX + 4.4f, HomeZ - 5.7f);
        cat.transform.localPosition = new Vector3(HomeX + 4.4f, ground + 0.025f, HomeZ - 5.7f);
        cat.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        Transform body = CreateShape("Cat curled body", cat.transform, fur, PrimitiveType.Sphere, new Vector3(0f, 0.28f, 0f), new Vector3(0.64f, 0.44f, 0.82f));
        CreateShape("Cat ginger flank patch", cat.transform, patches, PrimitiveType.Sphere, new Vector3(0.23f, 0.38f, -0.08f), new Vector3(0.16f, 0.3f, 0.56f));
        CreateShape("Cat front paws", cat.transform, fur, PrimitiveType.Sphere, new Vector3(0f, 0.08f, 0.31f), new Vector3(0.5f, 0.17f, 0.42f));

        Transform head = new GameObject("Cat head pivot").transform;
        head.SetParent(cat.transform, false);
        head.localPosition = new Vector3(0f, 0.54f, 0.37f);
        CreateShape("Cat face", head, fur, PrimitiveType.Sphere, Vector3.zero, new Vector3(0.52f, 0.48f, 0.46f));
        for (int side = -1; side <= 1; side += 2)
        {
            Transform ear = CreateShape("Cat pointed ear", head, patches, PrimitiveType.Capsule, new Vector3(side * 0.17f, 0.3f, 0.02f), new Vector3(0.16f, 0.28f, 0.14f));
            ear.localRotation = Quaternion.Euler(0f, 0f, side * -14f);
            CreateShape("Cat eye white", head, eyeWhite, PrimitiveType.Sphere, new Vector3(side * 0.12f, 0.07f, 0.21f), new Vector3(0.13f, 0.15f, 0.06f));
            CreateShape("Cat eye", head, eyes, PrimitiveType.Sphere, new Vector3(side * 0.12f, 0.07f, 0.25f), new Vector3(0.065f, 0.11f, 0.04f));
            CreateShape("Cat cheek", head, fur, PrimitiveType.Sphere, new Vector3(side * 0.1f, -0.1f, 0.19f), new Vector3(0.2f, 0.16f, 0.16f));
            Transform whiskers = CreateShape("Cat whiskers", head, eyeWhite, PrimitiveType.Capsule, new Vector3(side * 0.27f, -0.08f, 0.19f), new Vector3(0.025f, 0.24f, 0.025f), new Vector3(0f, 0f, side * 84f));
            whiskers.localRotation = Quaternion.Euler(0f, 0f, side * 84f);
        }
        CreateShape("Cat pink nose", head, nose, PrimitiveType.Sphere, new Vector3(0f, -0.06f, 0.29f), new Vector3(0.11f, 0.08f, 0.06f));
        CreateShape("Cat collar", cat.transform, collar, PrimitiveType.Capsule, new Vector3(0f, 0.49f, 0.31f), new Vector3(0.28f, 0.08f, 0.26f));
        CreateShape("Cat bell", cat.transform, bell, PrimitiveType.Sphere, new Vector3(0f, 0.43f, 0.49f), new Vector3(0.09f, 0.1f, 0.08f));

        Transform tail = new GameObject("Cat tail pivot").transform;
        tail.SetParent(cat.transform, false);
        tail.localPosition = new Vector3(0f, 0.32f, -0.34f);
        CreateShape("Cat curled tail", tail, patches, PrimitiveType.Capsule, new Vector3(0f, 0.14f, -0.26f), new Vector3(0.13f, 0.42f, 0.13f), new Vector3(22f, 0f, 0f));
        return new CatRig
        {
            Body = body,
            Head = head,
            Tail = tail,
            BodyHome = body.localPosition,
            Phase = 1.1f
        };
    }

    private static void CreateStoneArch(Transform parent, Material material, Vector3 home, Vector3 center, float radius, int segments)
    {
        float springHeight = 2.42f;
        float frontDepth = -3.82f;
        for (int segment = 0; segment <= segments; segment++)
        {
            float angle = Mathf.PI - segment / (float)segments * Mathf.PI;
            Vector3 position = home + center + new Vector3(
                Mathf.Cos(angle) * radius,
                springHeight + Mathf.Sin(angle) * radius,
                frontDepth);
            float tangentAngle = (angle + Mathf.PI / 2f) * Mathf.Rad2Deg;
            CreateRoundedBox(
                "Carved entry arch stone",
                parent,
                material,
                position,
                new Vector3(radius * 0.58f, radius * 0.3f, 0.2f),
                new Vector3(0f, 0f, tangentAngle));
        }
    }

    private void CreateVillageLife(
        Transform parent,
        Material goatCoat,
        Material goatPatch,
        Material camelCoat,
        Material camelHump,
        Material animalEye,
        Material eyeWhite,
        Material hoof,
        Material skin,
        Material robeCream,
        Material robeTeal,
        Material robeRust,
        Material robeBlue,
        Material scarfGold,
        Material cheek)
    {
        controlledFarmer = CreateVillager(
            parent, "Farmer", new Vector3(-2.8f, 0f, -9.5f),
            robeCream, scarfGold, skin, animalEye, eyeWhite, cheek, false, false, false, 0.4f, 0f);
        controlledFarmer.Root.localRotation = Quaternion.identity;
        villagers.Add(controlledFarmer);
        wife = CreateVillager(
            parent, "Wife", new Vector3(HomeX + 0.6f, 0f, HomeZ - 5.6f),
            robeTeal, scarfGold, skin, animalEye, eyeWhite, cheek, true, false, true, 1.8f, 0f);
        villagers.Add(wife);
        villagers.Add(CreateVillager(
            parent, "Playing child", new Vector3(HomeX + 3.2f, 0f, HomeZ - 5.1f),
            robeRust, robeCream, skin, animalEye, eyeWhite, cheek, false, true, false, 3.2f, 1.15f));
        villagers.Add(CreateVillager(
            parent, "Village neighbor", new Vector3(HomeX + 6.4f, 0f, HomeZ - 0.8f),
            robeBlue, robeCream, skin, animalEye, eyeWhite, cheek, false, false, true, 4.7f, 0f));

        animals.Add(CreateGoat(
            parent, "Cream village goat", new Vector3(HomeX - 6.4f, 0f, HomeZ + 1.7f),
            goatCoat, goatPatch, animalEye, hoof, 0.9f, 1.45f, 0.8f, 0.6f));
        animals.Add(CreateGoat(
            parent, "Chestnut village goat", new Vector3(HomeX + 7.8f, 0f, HomeZ - 7f),
            goatPatch, goatCoat, animalEye, hoof, 0.84f, 1.25f, 0.75f, 2.5f));
        animals.Add(CreateGoat(
            parent, "Little village goat", new Vector3(HomeX - 2.8f, 0f, HomeZ + 13f),
            robeCream, camelCoat, animalEye, hoof, 0.78f, 1.2f, 1.2f, 4.3f));
        animals.Add(CreateCamel(
            parent, new Vector3(HomeX - 4f, 0f, HomeZ + 5f),
            camelCoat, camelHump, robeTeal, scarfGold, animalEye, hoof, 0.7f));
    }

    private void CreateVillageCenter(Transform parent)
    {
        Material dirt = LoadMaterial("VillageDirt");
        Material cropSoil = LoadMaterial("CropSoil");
        Material cropLeaf = LoadMaterial("CropLeaf");
        Material irrigationWater = LoadMaterial("IrrigationWater");
        Material fruitRed = LoadMaterial("FruitRed");
        Material fruitOrange = LoadMaterial("FruitOrange");
        Material fruitYellow = LoadMaterial("FruitYellow");
        Material fruitGreen = LoadMaterial("FruitGreen");
        Material fruitDate = LoadMaterial("FruitDate");
        Material wall = LoadMaterial("HouseWall");
        Material wood = LoadMaterial("PalmTrunk");
        Material roof = LoadMaterial("Roof");
        Material dark = LoadMaterial("Dark");
        Material glass = LoadMaterial("Glass");
        Material sign = LoadMaterial("RoadSignFace");
        Material metal = LoadMaterial("WarmMetal");
        Material cream = LoadMaterial("RobeCream");
        Material teal = LoadMaterial("RobeTeal");
        Material rust = LoadMaterial("RobeRust");
        Material blue = LoadMaterial("RobeBlue");
        Material scarf = LoadMaterial("ScarfGold");
        Material skin = LoadMaterial("Skin");
        Material eyes = LoadMaterial("AnimalEye");
        Material eyeWhite = LoadMaterial("EyeWhite");
        Material cheeks = LoadMaterial("Cheek");
        Material[] fruitMaterials = { fruitRed, fruitOrange, fruitYellow, fruitGreen, fruitDate };

        CreateDirtPath(parent, dirt, new Vector3(-4.5f, 0f, 78f), new Vector3(22f, 0f, 78f), 4f);
        CreateDirtPath(parent, dirt, new Vector3(-4.5f, 0f, 78f), new Vector3(-17f, 0f, 78f), 4f);
        CreateDirtPath(parent, dirt, new Vector3(6f, 0f, 78f), new Vector3(6f, 0f, 82.4f), 2.4f);
        CreateDirtPath(parent, dirt, new Vector3(12f, 0f, 78f), new Vector3(12f, 0f, 82.4f), 2.4f);
        CreateDirtPath(parent, dirt, new Vector3(20f, 0f, 78f), new Vector3(20f, 0f, 91.5f), 3f);

        CreateFuelStation(parent, dirt, cream, rust, roof, dark, glass, metal, sign, new Vector3(-12f, 0f, 78f));
        CreateFruitStall(parent, "West fruit stall", new Vector3(6f, 0f, 85f), wood, dirt, cream, rust, teal, sign, fruitMaterials);
        CreateFruitStall(parent, "East fruit stall", new Vector3(12f, 0f, 85f), wood, dirt, cream, teal, rust, sign, fruitMaterials);
        CreatePublicWashrooms(parent, new Vector3(23f, 0f, 86f), wall, roof, dark, teal, sign);
        CreateCropPlot(parent, "West vegetable plot", new Vector3(24f, 0f, 99f), cropSoil, cropLeaf, irrigationWater, wood, sign);
        CreateCropPlot(parent, "East vegetable plot", new Vector3(34f, 0f, 99f), cropSoil, cropLeaf, irrigationWater, wood, sign);

        villagers.Add(CreateVillager(
            parent, "Fruit vendor one", new Vector3(6f, 0f, 87f),
            cream, scarf, skin, eyes, eyeWhite, cheeks, false, false, true, 5.2f, 0f));
        villagers.Add(CreateVillager(
            parent, "Fruit vendor two", new Vector3(12f, 0f, 87f),
            blue, cream, skin, eyes, eyeWhite, cheeks, false, false, true, 2.1f, 0f));

        VillagerRig womanOne = CreateVillager(
            parent, "Woman in teal hijab", new Vector3(16f, 0f, 80f),
            teal, scarf, skin, eyes, eyeWhite, cheeks, true, false, true, 1.3f, 0f);
        womanOne.Root.localRotation = Quaternion.Euler(0f, 90f, 0f);
        villagers.Add(womanOne);
        VillagerRig womanTwo = CreateVillager(
            parent, "Woman in rust hijab", new Vector3(19f, 0f, 80f),
            rust, cream, skin, eyes, eyeWhite, cheeks, true, false, true, 3.8f, 0f);
        womanTwo.Root.localRotation = Quaternion.Euler(0f, 270f, 0f);
        villagers.Add(womanTwo);

        villagers.Add(CreateVillager(
            parent, "Market child runner one", new Vector3(7f, 0f, 79f),
            rust, cream, skin, eyes, eyeWhite, cheeks, false, true, false, 0.7f, 1.8f));
        villagers.Add(CreateVillager(
            parent, "Market child runner two", new Vector3(17f, 0f, 83f),
            blue, scarf, skin, eyes, eyeWhite, cheeks, false, true, false, 2.9f, 1.7f));
        villagers.Add(CreateVillager(
            parent, "Fuel attendant", new Vector3(-10f, 0f, 80f),
            blue, scarf, skin, eyes, eyeWhite, cheeks, false, false, false, 0.9f, 0f));
    }

    private static void CreateDirtPath(
        Transform parent,
        Material material,
        Vector3 start,
        Vector3 end,
        float width,
        float heightOffset = 0.045f)
    {
        Vector3 direction = new Vector3(end.x - start.x, 0f, end.z - start.z);
        float distance = direction.magnitude;
        if (distance <= 0.01f)
        {
            throw new ArgumentException("Village paths need a positive length.", nameof(end));
        }
        if (width <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(width), "Village paths need a positive width.");
        }

        direction /= distance;
        Vector3 side = new Vector3(-direction.z, 0f, direction.x) * (width * 0.5f);
        int segments = Mathf.Max(1, Mathf.CeilToInt(distance / 2f));
        Vector3[] vertices = new Vector3[(segments + 1) * 2];
        Vector2[] uvs = new Vector2[vertices.Length];
        int[] triangles = new int[segments * 6];
        for (int segment = 0; segment <= segments; segment++)
        {
            float t = segment / (float)segments;
            float x = Mathf.Lerp(start.x, end.x, t);
            float z = Mathf.Lerp(start.z, end.z, t);
            int vertex = segment * 2;
            vertices[vertex] = new Vector3(x + side.x, GetTerrainHeight(x + side.x, z + side.z) + heightOffset, z + side.z);
            vertices[vertex + 1] = new Vector3(x - side.x, GetTerrainHeight(x - side.x, z - side.z) + heightOffset, z - side.z);
            uvs[vertex] = new Vector2(0f, t * distance * 0.5f);
            uvs[vertex + 1] = new Vector2(1f, t * distance * 0.5f);
            if (segment == 0)
            {
                continue;
            }

            int first = (segment - 1) * 2;
            int triangle = (segment - 1) * 6;
            triangles[triangle] = first;
            triangles[triangle + 1] = first + 2;
            triangles[triangle + 2] = first + 3;
            triangles[triangle + 3] = first;
            triangles[triangle + 4] = first + 3;
            triangles[triangle + 5] = first + 1;
        }

        Mesh mesh = new Mesh { name = "Village dirt road" };
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        GameObject path = new GameObject("Village dirt road");
        path.transform.SetParent(parent, false);
        path.AddComponent<MeshFilter>().sharedMesh = mesh;
        path.AddComponent<MeshRenderer>().sharedMaterial = material;
    }

    private static void CreateFuelStation(
        Transform parent,
        Material ground,
        Material cream,
        Material rust,
        Material roof,
        Material dark,
        Material glass,
        Material metal,
        Material sign,
        Vector3 center)
    {
        float groundHeight = GetTerrainHeight(center.x, center.z);
        CreateGroundPatch(parent, "Fuel station forecourt", ground, center, 14f, 11f, 0.035f, 5);
        Transform station = new GameObject("Village fuel station").transform;
        station.SetParent(parent, false);
        station.localPosition = new Vector3(center.x, groundHeight, center.z);
        CreateBox("Fuel station canopy", station, cream, new Vector3(0f, 5.1f, 0f), new Vector3(10f, 0.38f, 6.4f));
        CreateBox("Fuel canopy red fascia", station, rust, new Vector3(0f, 4.82f, -3.08f), new Vector3(10f, 0.2f, 0.22f));
        CreateBox("Fuel canopy front edge", station, roof, new Vector3(0f, 4.7f, -3.18f), new Vector3(10f, 0.12f, 0.22f));
        for (int side = -1; side <= 1; side += 2)
        {
            for (int row = -1; row <= 1; row += 2)
            {
                float columnX = side * 4.65f;
                float columnZ = row * 2.85f;
                float localGround = GetTerrainHeight(center.x + columnX, center.z + columnZ) - groundHeight;
                float columnHeight = 4.91f - localGround;
                CreateBox("Fuel canopy column", station, cream, new Vector3(columnX, localGround + columnHeight * 0.5f, columnZ), new Vector3(0.24f, columnHeight, 0.24f));
                CreateBox("Fuel column foot", station, roof, new Vector3(columnX, localGround + 0.15f, columnZ), new Vector3(0.56f, 0.3f, 0.56f));
            }
        }

        CreateBox("Fuel station name board", station, rust, new Vector3(0f, 5.5f, -3.27f), new Vector3(2.7f, 0.78f, 0.18f));
        CreateSignText(station, "Fuel station sign", "FUEL", new Vector3(0f, 5.5f, -3.38f), 64, 0.2f);
        CreateFuelPump(station, -1.45f, dark, glass, rust, metal, cream);
        CreateFuelPump(station, 1.45f, dark, glass, rust, metal, cream);
    }

    private static void CreateFuelPump(Transform parent, float x, Material dark, Material glass, Material rust, Material metal, Material cream)
    {
        CreateBox("Fuel pump island", parent, cream, new Vector3(x, 0.17f, -0.15f), new Vector3(2f, 0.32f, 1.8f));
        CreateRoundedBox("Fuel pump body", parent, rust, new Vector3(x, 1.12f, -0.15f), new Vector3(0.86f, 1.65f, 0.64f));
        CreateBox("Fuel pump display", parent, glass, new Vector3(x, 1.54f, -0.49f), new Vector3(0.58f, 0.38f, 0.045f));
        CreateBox("Fuel pump keypad", parent, cream, new Vector3(x, 1.05f, -0.49f), new Vector3(0.42f, 0.3f, 0.045f));
        CreateShape("Fuel nozzle", parent, dark, PrimitiveType.Capsule, new Vector3(x + 0.55f, 1.05f, -0.12f), new Vector3(0.12f, 0.2f, 0.12f), new Vector3(0f, 0f, 34f));
        CreateShape("Fuel hose", parent, dark, PrimitiveType.Capsule, new Vector3(x + 0.48f, 0.96f, 0.16f), new Vector3(0.075f, 0.35f, 0.075f), new Vector3(18f, 0f, -20f));
        CreateBox("Fuel pump base trim", parent, metal, new Vector3(x, 0.34f, -0.15f), new Vector3(0.98f, 0.12f, 0.76f));
    }

    private static void CreateFruitStall(
        Transform parent,
        string name,
        Vector3 center,
        Material wood,
        Material dirt,
        Material cream,
        Material stripe,
        Material accent,
        Material sign,
        Material[] fruitMaterials)
    {
        Transform stall = new GameObject(name).transform;
        stall.SetParent(parent, false);
        stall.localPosition = new Vector3(center.x, GetTerrainHeight(center.x, center.z), center.z);
        CreateGroundPatch(stall, "Stall compacted-earth floor", dirt, Vector3.zero, 5.2f, 3.2f, 0.025f, 2);
        CreateBox("Fruit counter", stall, wood, new Vector3(0f, 0.78f, 0.15f), new Vector3(4.5f, 1.12f, 1.5f));
        CreateBox("Counter front panels", stall, accent, new Vector3(0f, 0.78f, -0.62f), new Vector3(4.2f, 0.92f, 0.08f));
        for (int side = -1; side <= 1; side += 2)
        {
            for (int row = -1; row <= 1; row += 2)
            {
                CreateBox("Stall timber post", stall, wood, new Vector3(side * 2.1f, 2.15f, row * 1.18f), new Vector3(0.14f, 2.65f, 0.14f));
            }
        }

        CreateBox("Fruit stall signboard", stall, sign, new Vector3(0f, 2.52f, -1.28f), new Vector3(3.2f, 0.48f, 0.12f));
        CreateSignText(stall, "Fresh fruit stall sign", "FRESH FRUIT", new Vector3(0f, 2.53f, -1.36f), 32, 0.09f);
        for (int stripeIndex = 0; stripeIndex < 6; stripeIndex++)
        {
            float stripeX = -2.05f + stripeIndex * 0.82f;
            Material stripeMaterial = stripeIndex % 2 == 0 ? cream : stripe;
            CreateBox("Striped fruit stall awning", stall, stripeMaterial, new Vector3(stripeX, 3.08f, 0f), new Vector3(0.84f, 0.16f, 2.8f));
            CreateBox("Awning front valance", stall, stripeMaterial, new Vector3(stripeX, 2.91f, -1.31f), new Vector3(0.84f, 0.34f, 0.14f));
        }

        for (int crate = 0; crate < 3; crate++)
        {
            float crateX = (crate - 1) * 1.35f;
            CreateBox("Open produce crate", stall, wood, new Vector3(crateX, 1.48f, -0.12f), new Vector3(1.18f, 0.42f, 0.94f));
            for (int item = 0; item < 6; item++)
            {
                int row = item / 3;
                int column = item % 3;
                Material fruit = fruitMaterials[(crate + item) % fruitMaterials.Length];
                CreateShape(
                    "Fresh market fruit",
                    stall,
                    fruit,
                    PrimitiveType.Sphere,
                    new Vector3(crateX + (column - 1) * 0.27f, 1.76f + row * 0.08f, -0.42f + row * 0.52f),
                    new Vector3(0.32f, 0.29f, 0.32f));
            }
        }
    }

    private static void CreatePublicWashrooms(
        Transform parent,
        Vector3 center,
        Material wall,
        Material roof,
        Material doors,
        Material trim,
        Material sign)
    {
        Transform building = new GameObject("Public washrooms").transform;
        building.SetParent(parent, false);
        building.localPosition = new Vector3(center.x, GetTerrainHeight(center.x, center.z), center.z);
        CreateBox("Washroom plinth", building, roof, new Vector3(0f, 0.12f, 0f), new Vector3(7.2f, 0.24f, 5f));
        CreateBox("Washroom floor", building, roof, new Vector3(0f, 0.28f, 0f), new Vector3(6.75f, 0.12f, 4.5f));
        CreateBox("Washroom rear wall", building, wall, new Vector3(0f, 1.75f, 2.25f), new Vector3(6.8f, 3.25f, 0.18f));
        CreateBox("Washroom left wall", building, wall, new Vector3(-3.35f, 1.75f, 0f), new Vector3(0.18f, 3.25f, 4.5f));
        CreateBox("Washroom right wall", building, wall, new Vector3(3.35f, 1.75f, 0f), new Vector3(0.18f, 3.25f, 4.5f));
        CreateBox("Washroom front left pier", building, wall, new Vector3(-2.95f, 1.75f, -2.25f), new Vector3(0.9f, 3.25f, 0.18f));
        CreateBox("Washroom front center pier", building, wall, new Vector3(0f, 1.75f, -2.25f), new Vector3(2.02f, 3.25f, 0.18f));
        CreateBox("Washroom front right pier", building, wall, new Vector3(2.95f, 1.75f, -2.25f), new Vector3(0.9f, 3.25f, 0.18f));
        for (int side = -1; side <= 1; side += 2)
        {
            CreateBox("Washroom door lintel", building, wall, new Vector3(side * 1.75f, 2.95f, -2.25f), new Vector3(1.48f, 0.85f, 0.18f));
        }
        CreateBox("Washroom roof", building, trim, new Vector3(0f, 3.48f, 0f), new Vector3(7.4f, 0.24f, 5.1f));
        CreateBox("Washroom roof coping", building, roof, new Vector3(0f, 3.64f, 0f), new Vector3(7.55f, 0.12f, 5.2f));
        CreateBox("Washroom divider", building, roof, new Vector3(0f, 1.5f, 0f), new Vector3(0.16f, 2.9f, 4.35f));
        CreateBox("Ladies washroom door", building, doors, new Vector3(-2.35f, 1.32f, -2.1f), new Vector3(1.48f, 2.45f, 0.12f), new Vector3(0f, 55f, 0f));
        CreateBox("Gents washroom door", building, doors, new Vector3(2.35f, 1.32f, -2.1f), new Vector3(1.48f, 2.45f, 0.12f), new Vector3(0f, -55f, 0f));
        CreateBox("Ladies washroom sign", building, sign, new Vector3(-1.75f, 2.85f, -2.43f), new Vector3(1.7f, 0.45f, 0.1f));
        CreateBox("Gents washroom sign", building, sign, new Vector3(1.75f, 2.85f, -2.43f), new Vector3(1.7f, 0.45f, 0.1f));
        CreateSignText(building, "Ladies washroom label", "WOMEN", new Vector3(-1.75f, 2.85f, -2.5f), 28, 0.08f);
        CreateSignText(building, "Gents washroom label", "MEN", new Vector3(1.75f, 2.85f, -2.5f), 28, 0.08f);
        CreateBox("Public washrooms header board", building, sign, new Vector3(0f, 4.02f, -2.57f), new Vector3(5.2f, 0.64f, 0.14f));
        CreateSignText(building, "Public washrooms heading", "PUBLIC WASHROOMS", new Vector3(0f, 4.02f, -2.66f), 34, 0.1f);
        CreateBox("Washroom high vent left", building, doors, new Vector3(-2.65f, 2.52f, -2.34f), new Vector3(0.55f, 0.24f, 0.08f));
        CreateBox("Washroom high vent right", building, doors, new Vector3(2.65f, 2.52f, -2.34f), new Vector3(0.55f, 0.24f, 0.08f));

        CreateShape("Ladies washroom sink basin", building, trim, PrimitiveType.Cylinder, new Vector3(-2.45f, 1.02f, 1.35f), new Vector3(0.78f, 0.13f, 0.48f));
        CreateShape("Ladies washroom sink pedestal", building, wall, PrimitiveType.Cylinder, new Vector3(-2.45f, 0.63f, 1.35f), new Vector3(0.22f, 0.43f, 0.22f));
        CreateShape("Ladies washroom toilet bowl", building, trim, PrimitiveType.Cylinder, new Vector3(-2.25f, 0.62f, 0.25f), new Vector3(0.56f, 0.42f, 0.64f));
        CreateBox("Ladies washroom toilet tank", building, wall, new Vector3(-2.25f, 1.02f, 0.72f), new Vector3(0.62f, 0.74f, 0.28f));
        CreateShape("Gents washroom sink basin", building, trim, PrimitiveType.Cylinder, new Vector3(2.45f, 1.02f, 1.35f), new Vector3(0.78f, 0.13f, 0.48f));
        CreateShape("Gents washroom sink pedestal", building, wall, PrimitiveType.Cylinder, new Vector3(2.45f, 0.63f, 1.35f), new Vector3(0.22f, 0.43f, 0.22f));
        CreateShape("Gents washroom toilet bowl", building, trim, PrimitiveType.Cylinder, new Vector3(2.25f, 0.62f, 0.25f), new Vector3(0.56f, 0.42f, 0.64f));
        CreateBox("Gents washroom toilet tank", building, wall, new Vector3(2.25f, 1.02f, 0.72f), new Vector3(0.62f, 0.74f, 0.28f));
    }

    private static void CreateCropPlot(
        Transform parent,
        string name,
        Vector3 center,
        Material soil,
        Material leaves,
        Material water,
        Material wood,
        Material sign)
    {
        Transform plot = new GameObject(name).transform;
        plot.SetParent(parent, false);
        plot.localPosition = Vector3.zero;
        CreateGroundPatch(plot, "Cultivated soil bed", soil, center, 8.5f, 9.2f, 0.07f, 6);
        for (int row = -1; row <= 1; row++)
        {
            float rowX = center.x + row * 2.25f;
            for (int plant = 0; plant < 5; plant++)
            {
                float plantZ = center.z - 3.3f + plant * 1.6f;
                float ground = GetTerrainHeight(rowX, plantZ) + 0.16f;
                CreateShape("Crop stem", plot, leaves, PrimitiveType.Capsule, new Vector3(rowX, ground + 0.18f, plantZ), new Vector3(0.12f, 0.24f, 0.12f));
                CreateShape("Leafy vegetable", plot, leaves, PrimitiveType.Sphere, new Vector3(rowX, ground + 0.38f, plantZ), new Vector3(0.55f, 0.28f, 0.48f));
            }
        }

        for (int channel = -1; channel <= 1; channel += 2)
        {
            CreateDirtPath(
                plot,
                water,
                new Vector3(center.x + channel * 1.12f, 0f, center.z - 4.1f),
                new Vector3(center.x + channel * 1.12f, 0f, center.z + 4.1f),
                0.12f,
                0.1f);
        }

        float signGround = GetTerrainHeight(center.x, center.z - 5f);
        for (int side = -1; side <= 1; side += 2)
        {
            CreateBox("Growers sign post", plot, wood, new Vector3(center.x + side * 0.95f, signGround + 0.46f, center.z - 5.15f), new Vector3(0.12f, 0.92f, 0.12f));
        }
        CreateBox("Local growers plot sign", plot, wood, new Vector3(center.x, signGround + 0.82f, center.z - 5.15f), new Vector3(2.4f, 0.9f, 0.14f));
        CreateSignText(plot, "Local growers sign text", "LOCAL GROWERS", new Vector3(center.x, signGround + 0.83f, center.z - 5.24f), 24, 0.075f);
    }

    private static void CreateGroundPatch(
        Transform parent,
        string name,
        Material material,
        Vector3 center,
        float width,
        float depth,
        float heightOffset,
        int subdivisions)
    {
        int columns = Mathf.Max(1, subdivisions);
        int rows = Mathf.Max(1, subdivisions);
        Vector3[] vertices = new Vector3[(columns + 1) * (rows + 1)];
        Vector2[] uvs = new Vector2[vertices.Length];
        int[] triangles = new int[columns * rows * 6];
        int triangle = 0;
        for (int row = 0; row <= rows; row++)
        {
            float v = row / (float)rows;
            float z = center.z - depth * 0.5f + v * depth;
            for (int column = 0; column <= columns; column++)
            {
                float u = column / (float)columns;
                float x = center.x - width * 0.5f + u * width;
                int vertex = row * (columns + 1) + column;
                Vector3 worldPoint = parent.TransformPoint(new Vector3(x, 0f, z));
                float worldHeight = GetTerrainHeight(worldPoint.x, worldPoint.z) + heightOffset;
                vertices[vertex] = parent.InverseTransformPoint(new Vector3(worldPoint.x, worldHeight, worldPoint.z));
                uvs[vertex] = new Vector2(u * width, v * depth);
                if (row == rows || column == columns)
                {
                    continue;
                }

                int nextRow = vertex + columns + 1;
                triangles[triangle++] = vertex;
                triangles[triangle++] = nextRow;
                triangles[triangle++] = vertex + 1;
                triangles[triangle++] = nextRow;
                triangles[triangle++] = nextRow + 1;
                triangles[triangle++] = vertex + 1;
            }
        }

        Mesh mesh = new Mesh { name = name };
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        GameObject patch = new GameObject(name);
        patch.transform.SetParent(parent, false);
        patch.AddComponent<MeshFilter>().sharedMesh = mesh;
        patch.AddComponent<MeshRenderer>().sharedMaterial = material;
    }

    private static VillagerRig CreateVillager(
        Transform parent,
        string name,
        Vector3 position,
        Material robe,
        Material headCover,
        Material skin,
        Material eyes,
        Material eyeWhite,
        Material cheeks,
        bool wearsHijab,
        bool isChild,
        bool gestures,
        float phase,
        float wanderRadius)
    {
        GameObject rootObject = new GameObject(name);
        rootObject.transform.SetParent(parent, false);
        float ground = GetTerrainHeight(position.x, position.z);
        rootObject.transform.localPosition = new Vector3(position.x, ground, position.z);
        rootObject.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        rootObject.transform.localScale = Vector3.one * (isChild ? 0.76f : 1f);

        Transform torso = CreateShape(
            $"{name} soft robe", rootObject.transform, robe, PrimitiveType.Capsule,
            new Vector3(0f, 0.88f, 0f), new Vector3(0.68f, 0.76f, 0.46f));
        CreateShape(
            $"{name} robe sash", rootObject.transform, headCover, PrimitiveType.Cylinder,
            new Vector3(0f, 0.85f, 0f), new Vector3(0.37f, 0.045f, 0.29f));
        CreateShape(
            $"{name} robe detail", rootObject.transform, headCover, PrimitiveType.Cube,
            new Vector3(0f, 1.15f, 0.235f), new Vector3(0.07f, 0.65f, 0.035f));

        Transform head = new GameObject($"{name} head pivot").transform;
        head.SetParent(rootObject.transform, false);
        head.localPosition = new Vector3(0f, 1.72f, 0f);
        CreateShape($"{name} neck", head, skin, PrimitiveType.Capsule, new Vector3(0f, -0.08f, 0f), new Vector3(0.2f, 0.19f, 0.2f));
        CreateShape($"{name} face", head, skin, PrimitiveType.Sphere, new Vector3(0f, 0.15f, 0.015f), new Vector3(0.39f, 0.45f, 0.36f));
        if (wearsHijab)
        {
            CreateShape($"{name} hijab back", head, headCover, PrimitiveType.Sphere, new Vector3(0f, 0.13f, -0.105f), new Vector3(0.45f, 0.53f, 0.34f));
            CreateShape($"{name} hijab drape", head, headCover, PrimitiveType.Sphere, new Vector3(0f, -0.23f, -0.08f), new Vector3(0.48f, 0.35f, 0.33f));
        }
        else
        {
            CreateShape($"{name} soft head wrap", head, headCover, PrimitiveType.Sphere, new Vector3(0f, 0.43f, -0.015f), new Vector3(0.44f, 0.19f, 0.4f));
        }

        for (int side = -1; side <= 1; side += 2)
        {
            CreateShape($"{name} eye", head, eyes, PrimitiveType.Sphere, new Vector3(side * 0.105f, 0.17f, 0.315f), new Vector3(0.075f, 0.085f, 0.04f));
            CreateShape($"{name} eye glint", head, eyeWhite, PrimitiveType.Sphere, new Vector3(side * 0.105f - 0.018f, 0.195f, 0.35f), new Vector3(0.025f, 0.027f, 0.012f));
            CreateShape($"{name} cheek", head, cheeks, PrimitiveType.Sphere, new Vector3(side * 0.18f, -0.015f, 0.29f), new Vector3(0.085f, 0.045f, 0.025f));
        }
        CreateShape($"{name} nose", head, skin, PrimitiveType.Sphere, new Vector3(0f, 0.06f, 0.34f), new Vector3(0.065f, 0.085f, 0.06f));
        CreateShape($"{name} smile", head, eyes, PrimitiveType.Sphere, new Vector3(0f, -0.105f, 0.326f), new Vector3(0.12f, 0.025f, 0.018f));

        Transform leftArm = CreateVillagerArm(rootObject.transform, name, -1, robe, skin);
        Transform rightArm = CreateVillagerArm(rootObject.transform, name, 1, robe, skin);
        Material footwear = LoadMaterial("Hoof");
        Transform leftLeg = CreateVillagerLeg(rootObject.transform, name, -1, robe, footwear);
        Transform rightLeg = CreateVillagerLeg(rootObject.transform, name, 1, robe, footwear);
        return new VillagerRig
        {
            Root = rootObject.transform,
            Torso = torso,
            Head = head,
            LeftArm = leftArm,
            RightArm = rightArm,
            LeftLeg = leftLeg,
            RightLeg = rightLeg,
            Anchor = rootObject.transform.localPosition,
            TorsoHome = torso.localPosition,
            Phase = phase,
            WanderRadius = wanderRadius,
            IsChild = isChild,
            Gestures = gestures
        };
    }

    private static Transform CreateVillagerArm(Transform parent, string name, int side, Material sleeve, Material skin)
    {
        Transform pivot = new GameObject($"{name} arm pivot").transform;
        pivot.SetParent(parent, false);
        pivot.localPosition = new Vector3(side * 0.38f, 1.45f, 0f);
        CreateShape($"{name} sleeve", pivot, sleeve, PrimitiveType.Capsule, new Vector3(0f, -0.22f, 0f), new Vector3(0.18f, 0.28f, 0.18f));
        CreateShape($"{name} hand", pivot, skin, PrimitiveType.Sphere, new Vector3(0f, -0.47f, 0.015f), new Vector3(0.14f, 0.15f, 0.13f));
        return pivot;
    }

    private static Transform CreateVillagerLeg(Transform parent, string name, int side, Material legMaterial, Material footwear)
    {
        Transform pivot = new GameObject($"{name} leg pivot").transform;
        pivot.SetParent(parent, false);
        pivot.localPosition = new Vector3(side * 0.16f, 0.45f, 0f);
        CreateShape($"{name} lower leg", pivot, legMaterial, PrimitiveType.Capsule, new Vector3(0f, -0.17f, 0f), new Vector3(0.14f, 0.2f, 0.14f));
        CreateShape($"{name} sandal", pivot, footwear, PrimitiveType.Sphere, new Vector3(0f, -0.39f, 0.06f), new Vector3(0.18f, 0.08f, 0.27f));
        return pivot;
    }

    private static AnimalRig CreateGoat(
        Transform parent,
        string name,
        Vector3 center,
        Material coat,
        Material patch,
        Material eyes,
        Material hoof,
        float scale,
        float rangeX,
        float rangeZ,
        float phase)
    {
        GameObject rootObject = new GameObject(name);
        rootObject.transform.SetParent(parent, false);
        rootObject.transform.localPosition = new Vector3(center.x, GetTerrainHeight(center.x, center.z), center.z);
        rootObject.transform.localScale = Vector3.one * scale;
        Transform body = CreateShape("Round goat body", rootObject.transform, coat, PrimitiveType.Sphere, new Vector3(0f, 0.76f, 0f), new Vector3(0.92f, 0.66f, 1.38f));
        CreateShape("Goat shoulder", rootObject.transform, coat, PrimitiveType.Sphere, new Vector3(0f, 0.84f, 0.43f), new Vector3(0.62f, 0.62f, 0.68f));
        CreateShape("Goat flank patch", rootObject.transform, patch, PrimitiveType.Sphere, new Vector3(0.31f, 0.82f, -0.15f), new Vector3(0.12f, 0.36f, 0.62f));
        CreateShape("Goat far flank patch", rootObject.transform, patch, PrimitiveType.Sphere, new Vector3(-0.31f, 0.82f, -0.15f), new Vector3(0.12f, 0.36f, 0.62f));

        Transform[] legs = new Transform[4];
        int legIndex = 0;
        for (int side = -1; side <= 1; side += 2)
        {
            for (int end = -1; end <= 1; end += 2)
            {
                legs[legIndex++] = CreateAnimalLeg(
                    rootObject.transform,
                    "Goat leg",
                    coat,
                    hoof,
                    new Vector3(side * 0.28f, 0.48f, end * 0.48f),
                    0.46f,
                    0.14f);
            }
        }

        Transform head = new GameObject("Goat head pivot").transform;
        head.SetParent(rootObject.transform, false);
        head.localPosition = new Vector3(0f, 1.08f, 0.6f);
        CreateShape("Goat face", head, coat, PrimitiveType.Sphere, new Vector3(0f, 0.05f, 0.02f), new Vector3(0.46f, 0.42f, 0.42f));
        CreateShape("Goat muzzle", head, patch, PrimitiveType.Sphere, new Vector3(0f, -0.12f, 0.28f), new Vector3(0.25f, 0.17f, 0.24f));
        CreateShape("Goat nose", head, eyes, PrimitiveType.Sphere, new Vector3(0f, -0.1f, 0.4f), new Vector3(0.09f, 0.055f, 0.045f));
        for (int side = -1; side <= 1; side += 2)
        {
            CreateShape("Goat eye", head, eyes, PrimitiveType.Sphere, new Vector3(side * 0.14f, 0.12f, 0.32f), new Vector3(0.065f, 0.075f, 0.045f));
            Transform ear = CreateShape("Goat ear", head, coat, PrimitiveType.Capsule, new Vector3(side * 0.3f, 0.18f, -0.02f), new Vector3(0.12f, 0.22f, 0.12f));
            ear.localRotation = Quaternion.Euler(0f, 0f, side * 55f);
            Transform horn = CreateShape("Goat horn", head, patch, PrimitiveType.Capsule, new Vector3(side * 0.12f, 0.34f, -0.08f), new Vector3(0.1f, 0.22f, 0.1f));
            horn.localRotation = Quaternion.Euler(-14f, 0f, side * -17f);
        }
        Transform tail = CreateShape("Goat tail", rootObject.transform, coat, PrimitiveType.Capsule, new Vector3(0f, 0.95f, -0.68f), new Vector3(0.09f, 0.17f, 0.09f), new Vector3(30f, 0f, 0f));
        return new AnimalRig
        {
            Root = rootObject.transform,
            Body = body,
            Head = head,
            Tail = tail,
            Legs = legs,
            Center = center,
            BodyHome = body.localPosition,
            HeadHome = head.localPosition,
            RangeX = rangeX,
            RangeZ = rangeZ,
            Phase = phase,
            MoveRate = 0.22f,
            GaitRate = 2.8f,
            HeadDip = 0.12f
        };
    }

    private static AnimalRig CreateCamel(
        Transform parent,
        Vector3 center,
        Material coat,
        Material humpMaterial,
        Material blanket,
        Material blanketTrim,
        Material eyes,
        Material hoof,
        float phase)
    {
        GameObject rootObject = new GameObject("Roaming Arabian camel");
        rootObject.transform.SetParent(parent, false);
        rootObject.transform.localPosition = new Vector3(center.x, GetTerrainHeight(center.x, center.z), center.z);
        Transform body = CreateShape("Camel body", rootObject.transform, coat, PrimitiveType.Sphere, new Vector3(0f, 1.35f, 0f), new Vector3(1.28f, 0.86f, 1.88f));
        CreateShape("Camel hump", rootObject.transform, humpMaterial, PrimitiveType.Sphere, new Vector3(0f, 1.92f, -0.22f), new Vector3(0.72f, 0.78f, 0.82f));
        CreateRoundedBox("Camel woven saddle", rootObject.transform, blanket, new Vector3(0f, 2.24f, -0.22f), new Vector3(0.92f, 0.18f, 0.9f));
        CreateBox("Camel saddle trim", rootObject.transform, blanketTrim, new Vector3(0f, 2.15f, -0.22f), new Vector3(0.96f, 0.07f, 0.94f));
        CreateShape("Camel curved neck", rootObject.transform, coat, PrimitiveType.Capsule, new Vector3(0f, 1.75f, 0.73f), new Vector3(0.34f, 0.78f, 0.35f), new Vector3(24f, 0f, 0f));

        Transform[] legs = new Transform[4];
        int legIndex = 0;
        for (int side = -1; side <= 1; side += 2)
        {
            for (int end = -1; end <= 1; end += 2)
            {
                legs[legIndex++] = CreateAnimalLeg(
                    rootObject.transform,
                    "Camel leg",
                    coat,
                    hoof,
                    new Vector3(side * 0.4f, 0.92f, end * 0.63f),
                    0.92f,
                    0.19f);
            }
        }

        Transform head = new GameObject("Camel head pivot").transform;
        head.SetParent(rootObject.transform, false);
        head.localPosition = new Vector3(0f, 2.48f, 1.1f);
        CreateShape("Camel face", head, coat, PrimitiveType.Sphere, new Vector3(0f, 0.02f, 0.05f), new Vector3(0.48f, 0.42f, 0.52f));
        CreateShape("Camel muzzle", head, coat, PrimitiveType.Sphere, new Vector3(0f, -0.1f, 0.35f), new Vector3(0.31f, 0.2f, 0.34f));
        for (int side = -1; side <= 1; side += 2)
        {
            CreateShape("Camel eye", head, eyes, PrimitiveType.Sphere, new Vector3(side * 0.17f, 0.11f, 0.32f), new Vector3(0.07f, 0.075f, 0.05f));
            Transform ear = CreateShape("Camel ear", head, coat, PrimitiveType.Capsule, new Vector3(side * 0.24f, 0.3f, -0.02f), new Vector3(0.1f, 0.2f, 0.1f));
            ear.localRotation = Quaternion.Euler(0f, 0f, side * 35f);
        }
        Transform tail = CreateShape("Camel tail", rootObject.transform, coat, PrimitiveType.Capsule, new Vector3(0f, 1.42f, -0.92f), new Vector3(0.1f, 0.26f, 0.1f), new Vector3(35f, 0f, 0f));
        return new AnimalRig
        {
            Root = rootObject.transform,
            Body = body,
            Head = head,
            Tail = tail,
            Legs = legs,
            Center = center,
            BodyHome = body.localPosition,
            HeadHome = head.localPosition,
            RangeX = 1.6f,
            RangeZ = 1.15f,
            Phase = phase,
            MoveRate = 0.12f,
            GaitRate = 1.8f,
            HeadDip = 0.16f
        };
    }

    private static Transform CreateAnimalLeg(
        Transform parent,
        string name,
        Material legMaterial,
        Material hoofMaterial,
        Vector3 position,
        float length,
        float width)
    {
        Transform pivot = new GameObject(name).transform;
        pivot.SetParent(parent, false);
        pivot.localPosition = position;
        CreateShape($"{name} lower", pivot, legMaterial, PrimitiveType.Capsule, new Vector3(0f, -length * 0.5f, 0f), new Vector3(width, length * 0.5f, width));
        CreateShape($"{name} hoof", pivot, hoofMaterial, PrimitiveType.Sphere, new Vector3(0f, -length + 0.03f, 0.04f), new Vector3(width * 1.5f, 0.1f, width * 1.9f));
        return pivot;
    }

    private void UpdateVillageLife()
    {
        float time = Time.time;
        foreach (AnimalRig animal in animals)
        {
            float path = time * animal.MoveRate + animal.Phase;
            float x = animal.Center.x + Mathf.Sin(path) * animal.RangeX;
            float z = animal.Center.z + Mathf.Sin(path * 0.72f + animal.Phase) * animal.RangeZ;
            float directionX = Mathf.Cos(path) * animal.RangeX;
            float directionZ = Mathf.Cos(path * 0.72f + animal.Phase) * animal.RangeZ * 0.72f;
            Vector3 direction = new Vector3(directionX, 0f, directionZ);
            animal.Root.localPosition = new Vector3(x, GetTerrainHeight(x, z), z);
            if (direction.sqrMagnitude > 0.001f)
            {
                animal.Root.localRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            }

            float gait = time * animal.GaitRate + animal.Phase;
            float bounce = Mathf.Abs(Mathf.Sin(gait * 2f)) * 0.035f;
            animal.Body.localPosition = animal.BodyHome + Vector3.up * bounce;
            animal.Head.localPosition = animal.HeadHome + Vector3.down * (Mathf.Max(0f, Mathf.Sin(time * 0.7f + animal.Phase)) * animal.HeadDip);
            animal.Head.localRotation = Quaternion.Euler(
                Mathf.Sin(gait * 0.35f) * 4f,
                Mathf.Sin(time * 0.45f + animal.Phase) * 12f,
                0f);
            animal.Tail.localRotation = Quaternion.Euler(30f, 0f, Mathf.Sin(time * 2.2f + animal.Phase) * 14f);
            for (int leg = 0; leg < animal.Legs.Length; leg++)
            {
                float swing = Mathf.Sin(gait + (leg % 2 == 0 ? 0f : Mathf.PI) + (leg < 2 ? 0f : Mathf.PI)) * 18f;
                animal.Legs[leg].localRotation = Quaternion.Euler(swing, 0f, 0f);
            }
        }

        foreach (VillagerRig villager in villagers)
        {
            if (villager == controlledFarmer)
            {
                continue;
            }

            float phase = time * (villager.IsChild ? 2.2f : 0.9f) + villager.Phase;
            if (villager.WanderRadius > 0f)
            {
                float path = time * (villager.IsChild ? 0.95f : 0.34f) + villager.Phase;
                float x = villager.Anchor.x + Mathf.Sin(path) * villager.WanderRadius;
                float z = villager.Anchor.z + Mathf.Cos(path * 0.8f) * villager.WanderRadius * 0.62f;
                Vector3 direction = new Vector3(Mathf.Cos(path), 0f, -Mathf.Sin(path * 0.8f));
                villager.Root.localPosition = new Vector3(x, GetTerrainHeight(x, z), z);
                villager.Root.localRotation = Quaternion.LookRotation(direction, Vector3.up);
            }

            float bounce = villager.IsChild ? Mathf.Abs(Mathf.Sin(phase * 1.4f)) * 0.06f : Mathf.Sin(phase) * 0.022f;
            villager.Torso.localPosition = villager.TorsoHome + Vector3.up * bounce;
            villager.Head.localRotation = Quaternion.Euler(
                Mathf.Sin(phase * 0.55f) * 3f,
                Mathf.Sin(phase * 0.38f) * 12f,
                Mathf.Sin(phase * 0.42f) * 2f);
            float gesture = villager.Gestures ? Mathf.Max(0f, Mathf.Sin(phase * 0.55f)) : 0f;
            villager.LeftArm.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(phase * 0.7f) * 7f + gesture * 12f);
            villager.RightArm.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(phase * 0.7f) * 7f - gesture * 24f);
            float step = villager.IsChild ? Mathf.Sin(phase * 1.6f) * 29f : Mathf.Sin(phase * 0.45f) * 4f;
            villager.LeftLeg.localRotation = Quaternion.Euler(step, 0f, 0f);
            villager.RightLeg.localRotation = Quaternion.Euler(-step, 0f, 0f);
        }

        foreach (CatRig cat in cats)
        {
            float phase = time * 1.2f + cat.Phase;
            cat.Body.localPosition = cat.BodyHome + Vector3.up * (Mathf.Sin(phase * 1.4f) * 0.015f);
            cat.Head.localRotation = Quaternion.Euler(
                Mathf.Sin(phase * 0.55f) * 3f,
                Mathf.Sin(phase * 0.8f) * 14f,
                Mathf.Sin(phase * 0.45f) * 2f);
            cat.Tail.localRotation = Quaternion.Euler(0f, Mathf.Sin(phase * 1.7f) * 28f, 0f);
        }
    }

    private static Transform CreateVehicle(
        Transform parent,
        Material body,
        Material dark,
        Material glass,
        Material metal,
        Material lights,
        Material tailLights,
        Material tire,
        List<Transform> animatedWheels)
    {
        GameObject root = new GameObject("Traveler SUV");
        root.transform.SetParent(parent, false);
        root.transform.position = new Vector3(0f, 0.15f, -8f);

        CreateRoundedBox("Chassis", root.transform, dark, new Vector3(0f, 0.75f, 0f), new Vector3(2.35f, 0.45f, 4.35f));
        CreateRoundedBox("Body", root.transform, body, new Vector3(0f, 1.12f, 0f), new Vector3(2.45f, 0.72f, 4.6f));
        CreateRoundedBox("Hood", root.transform, body, new Vector3(0f, 1.58f, 1.38f), new Vector3(2.18f, 0.34f, 1.55f));
        CreateRoundedBox("Cabin", root.transform, body, new Vector3(0f, 1.88f, -0.55f), new Vector3(1.92f, 1.02f, 2.12f));
        CreateBox("Windshield", root.transform, glass, new Vector3(0f, 2f, 0.53f), new Vector3(1.68f, 0.7f, 0.08f), new Vector3(-12f, 0f, 0f));
        CreateBox("Rear window", root.transform, glass, new Vector3(0f, 2f, -1.62f), new Vector3(1.55f, 0.66f, 0.08f), new Vector3(12f, 0f, 0f));
        CreateBox("Left side window", root.transform, glass, new Vector3(-0.98f, 1.98f, -0.55f), new Vector3(0.07f, 0.62f, 1.4f));
        CreateBox("Right side window", root.transform, glass, new Vector3(0.98f, 1.98f, -0.55f), new Vector3(0.07f, 0.62f, 1.4f));
        CreateBox("Roof rack left rail", root.transform, metal, new Vector3(-0.74f, 2.48f, -0.52f), new Vector3(0.08f, 0.1f, 1.82f));
        CreateBox("Roof rack right rail", root.transform, metal, new Vector3(0.74f, 2.48f, -0.52f), new Vector3(0.08f, 0.1f, 1.82f));
        CreateBox("Roof rack crossbar front", root.transform, metal, new Vector3(0f, 2.48f, 0.38f), new Vector3(1.48f, 0.1f, 0.08f));
        CreateBox("Roof rack crossbar rear", root.transform, metal, new Vector3(0f, 2.48f, -1.42f), new Vector3(1.48f, 0.1f, 0.08f));
        CreateRoundedBox("Front bumper", root.transform, dark, new Vector3(0f, 0.65f, 2.34f), new Vector3(2.35f, 0.22f, 0.2f));
        CreateRoundedBox("Rear bumper", root.transform, dark, new Vector3(0f, 0.65f, -2.34f), new Vector3(2.35f, 0.22f, 0.2f));
        CreateBox("Headlight left", root.transform, lights, new Vector3(-0.88f, 1.25f, 2.33f), new Vector3(0.42f, 0.25f, 0.1f));
        CreateBox("Headlight right", root.transform, lights, new Vector3(0.88f, 1.25f, 2.33f), new Vector3(0.42f, 0.25f, 0.1f));
        CreateBox("Front grille", root.transform, dark, new Vector3(0f, 1.02f, 2.36f), new Vector3(0.9f, 0.42f, 0.08f));
        for (int i = 0; i < 4; i++)
        {
            CreateBox("Grille slat", root.transform, metal, new Vector3(0f, 0.88f + i * 0.09f, 2.41f), new Vector3(0.78f, 0.025f, 0.035f));
        }
        CreateBox("Tail light left", root.transform, tailLights, new Vector3(-0.95f, 1.18f, -2.32f), new Vector3(0.18f, 0.42f, 0.08f));
        CreateBox("Tail light right", root.transform, tailLights, new Vector3(0.95f, 1.18f, -2.32f), new Vector3(0.18f, 0.42f, 0.08f));
        CreateBox("Left mirror arm", root.transform, dark, new Vector3(-1.22f, 1.75f, 0.55f), new Vector3(0.32f, 0.08f, 0.08f));
        CreateBox("Right mirror arm", root.transform, dark, new Vector3(1.22f, 1.75f, 0.55f), new Vector3(0.32f, 0.08f, 0.08f));
        CreateBox("Left mirror", root.transform, body, new Vector3(-1.4f, 1.78f, 0.55f), new Vector3(0.24f, 0.2f, 0.28f));
        CreateBox("Right mirror", root.transform, body, new Vector3(1.4f, 1.78f, 0.55f), new Vector3(0.24f, 0.2f, 0.28f));
        CreateCylinder("Spare tire", root.transform, tire, new Vector3(0f, 1.35f, -2.5f), new Vector3(0.9f, 0.27f, 0.9f), new Vector3(90f, 0f, 0f), animatedWheels, false);
        CreateCylinder("Spare tire hub", root.transform, metal, new Vector3(0f, 1.35f, -2.66f), new Vector3(0.38f, 0.12f, 0.38f), new Vector3(90f, 0f, 0f), animatedWheels, false);
        CreateRoundedBox("Left door handle", root.transform, metal, new Vector3(-1.24f, 1.43f, -0.45f), new Vector3(0.08f, 0.07f, 0.42f));
        CreateRoundedBox("Right door handle", root.transform, metal, new Vector3(1.24f, 1.43f, -0.45f), new Vector3(0.08f, 0.07f, 0.42f));

        for (int side = -1; side <= 1; side += 2)
        {
            for (int axle = -1; axle <= 1; axle += 2)
            {
                Vector3 wheelPosition = new Vector3(side * 1.18f, 0.55f, axle * 1.43f);
                CreateCylinder("All-terrain wheel", root.transform, tire, wheelPosition, new Vector3(0.82f, 0.28f, 0.82f), new Vector3(0f, 0f, 90f), animatedWheels);
                CreateCylinder("Wheel hub", root.transform, metal, wheelPosition + new Vector3(side * 0.04f, 0f, 0f), new Vector3(0.36f, 0.3f, 0.36f), new Vector3(0f, 0f, 90f), animatedWheels);
            }
        }

        return root.transform;
    }

    private static void CreateRoadsideDetails(
        Transform parent,
        Material rockMaterial,
        Material scrubMaterial,
        Material stemMaterial,
        Material signFaceMaterial,
        Material signBorderMaterial,
        Material steelMaterial)
    {
        CreateRoadsideSign(parent, signFaceMaterial, signBorderMaterial, steelMaterial);

        for (int i = 0; i < 28; i++)
        {
            float side = i % 2 == 0 ? -1f : 1f;
            float x = side * (6f + Mathf.Abs(Mathf.Sin(i * 4.3f)) * 15f);
            float z = 8f + (i / 2) * 9f + Mathf.Cos(i * 2.9f) * 3f;
            float size = 0.6f + Mathf.Abs(Mathf.Sin(i * 5.2f)) * 1.25f;
            float groundHeight = GetTerrainHeight(x, z);

            if (i % 3 == 0)
            {
                CreateScrubCluster(parent, scrubMaterial, stemMaterial, new Vector3(x, groundHeight, z), size);
            }
            else
            {
                GameObject rock = CreateRock(parent, rockMaterial, i, new Vector3(x, groundHeight + size * 0.42f, z));
                rock.transform.localScale = new Vector3(size * 1.55f, size * 0.8f, size * 1.2f);
                rock.transform.rotation = Quaternion.Euler(i * 7f, i * 19f, i * 11f);
            }
        }
    }

    private static void CreateRoadsideSign(Transform parent, Material faceMaterial, Material borderMaterial, Material steelMaterial)
    {
        const float signX = -7.2f;
        const float signZ = 18f;
        const float signWidth = 4.8f;
        const float signHeight = 1.95f;
        float groundY = GetTerrainHeight(signX, signZ);
        float centerY = groundY + 3.65f;

        CreateBox(
            "Reflective white sign border",
            parent,
            borderMaterial,
            new Vector3(signX, centerY, signZ + 0.06f),
            new Vector3(signWidth, signHeight, 0.24f));
        CreateBox(
            "Green Haima sign panel",
            parent,
            faceMaterial,
            new Vector3(signX, centerY, signZ - 0.075f),
            new Vector3(signWidth - 0.14f, signHeight - 0.14f, 0.12f));

        for (int side = -1; side <= 1; side += 2)
        {
            float postX = signX + side * 1.75f;
            CreateBox(
                "Galvanized roadside sign post",
                parent,
                steelMaterial,
                new Vector3(postX, groundY + 2.4f, signZ + 0.2f),
                new Vector3(0.14f, 4.8f, 0.14f));
            CreateBox(
                "Sign post ground plate",
                parent,
                steelMaterial,
                new Vector3(postX, groundY + 0.08f, signZ + 0.2f),
                new Vector3(0.34f, 0.12f, 0.34f));
            CreateBox(
                "Sign mounting clamp",
                parent,
                steelMaterial,
                new Vector3(postX, centerY - 0.58f, signZ + 0.19f),
                new Vector3(0.27f, 0.12f, 0.2f));

            for (int vertical = -1; vertical <= 1; vertical += 2)
            {
                CreateCylinder(
                    "Sign panel fixing bolt",
                    parent,
                    steelMaterial,
                    new Vector3(signX + side * 2.15f, centerY + vertical * 0.77f, signZ - 0.15f),
                    new Vector3(0.045f, 0.035f, 0.045f),
                    new Vector3(90f, 0f, 0f),
                    null,
                    false);
            }
        }

        CreateBox(
            "Rear sign mounting rail",
            parent,
            steelMaterial,
            new Vector3(signX, centerY - 0.58f, signZ + 0.2f),
            new Vector3(4.7f, 0.12f, 0.16f));

        float textZ = signZ - 0.17f;
        CreateSignText(parent, "Welcome to Haima heading", "WELCOME TO", new Vector3(signX, centerY + 0.59f, textZ), 48, 0.075f);
        CreateSignText(parent, "Haima sign name", "HAIMA", new Vector3(signX, centerY + 0.02f, textZ), 96, 0.12f);
        CreateSignText(parent, "Adam distance", "ADAM  -  320 KM", new Vector3(signX, centerY - 0.62f, textZ), 48, 0.065f);
    }

    private static void CreateSignText(
        Transform parent,
        string objectName,
        string content,
        Vector3 position,
        int fontSize,
        float characterSize)
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
        {
            throw new InvalidOperationException("Unity's built-in Arial font is unavailable for the Haima sign.");
        }

        GameObject textObject = new GameObject(objectName);
        textObject.transform.SetParent(parent, false);
        textObject.transform.localPosition = position;
        textObject.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        textObject.transform.localScale = new Vector3(-1f, 1f, 1f);
        TextMesh text = textObject.AddComponent<TextMesh>();
        text.font = font;
        text.text = content;
        text.fontSize = fontSize;
        text.characterSize = characterSize;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.fontStyle = FontStyle.Bold;
        text.color = Color.white;
        text.richText = false;
        textObject.GetComponent<MeshRenderer>().sharedMaterial = font.material;
    }

    private static void CreateVillagePalms(Transform parent, Material trunkMaterial, Material leafMaterial, Material ringMaterial)
    {
        Vector3[] positions =
        {
            new Vector3(7f, 0f, 52f),
            new Vector3(22f, 0f, 53f),
            new Vector3(7f, 0f, 71f),
            new Vector3(22f, 0f, 72f),
            new Vector3(14f, 0f, 81f)
        };
        float[] heights = { 7.8f, 8.5f, 7.4f, 8.1f, 8.8f };
        float[] rotations = { 28f, 142f, 204f, 318f, 76f };

        for (int i = 0; i < positions.Length; i++)
        {
            CreateDatePalm(parent, trunkMaterial, leafMaterial, ringMaterial, positions[i], heights[i], rotations[i]);
        }
    }

    private static void CreateDatePalm(
        Transform parent,
        Material trunkMaterial,
        Material leafMaterial,
        Material ringMaterial,
        Vector3 position,
        float height,
        float rotation)
    {
        GameObject palm = new GameObject("Date palm");
        palm.transform.SetParent(parent, false);
        palm.transform.localPosition = new Vector3(position.x, GetTerrainHeight(position.x, position.z), position.z);
        palm.transform.localRotation = Quaternion.Euler(0f, rotation, 0f);

        float trunkHeight = height * 0.84f;
        CreateCylinder(
            "Ringed palm trunk",
            palm.transform,
            trunkMaterial,
            new Vector3(0f, trunkHeight * 0.5f, 0f),
            new Vector3(0.42f, trunkHeight * 0.5f, 0.42f),
            new Vector3(0f, 0f, -2f),
            null,
            false);

        for (int i = 1; i <= 8; i++)
        {
            float bandY = trunkHeight * i / 9f;
            CreateCylinder(
                "Palm trunk growth ring",
                palm.transform,
                ringMaterial,
                new Vector3(0f, bandY, 0f),
                new Vector3(0.44f, 0.025f, 0.44f),
                Vector3.zero,
                null,
                false);
        }

        GameObject canopy = new GameObject("Feathered palm fronds");
        canopy.transform.SetParent(palm.transform, false);
        canopy.transform.localPosition = new Vector3(0f, height * 0.84f, 0f);
        MeshFilter filter = canopy.AddComponent<MeshFilter>();
        filter.sharedMesh = GetPalmCanopyMesh();
        canopy.AddComponent<MeshRenderer>().sharedMaterial = leafMaterial;
    }

    private static Mesh GetPalmCanopyMesh()
    {
        if (palmCanopyMesh != null)
        {
            return palmCanopyMesh;
        }

        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        const int frondCount = 9;
        const int frondSegments = 12;

        for (int frond = 0; frond < frondCount; frond++)
        {
            float angle = frond * Mathf.PI * 2f / frondCount;
            Vector3 direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            Vector3 side = new Vector3(-direction.z, 0f, direction.x);

            for (int segment = 0; segment < frondSegments; segment++)
            {
                float startT = (float)segment / frondSegments;
                float endT = (float)(segment + 1) / frondSegments;
                Vector3 start = GetFrondCenter(direction, startT);
                Vector3 end = GetFrondCenter(direction, endT);
                float startWidth = Mathf.Lerp(0.095f, 0.018f, startT);
                float endWidth = Mathf.Lerp(0.095f, 0.018f, endT);

                AddDoubleSidedTriangle(vertices, triangles, start - side * startWidth, start + side * startWidth, end + side * endWidth);
                AddDoubleSidedTriangle(vertices, triangles, start - side * startWidth, end + side * endWidth, end - side * endWidth);
            }

            for (int leaflet = 1; leaflet <= 9; leaflet++)
            {
                float t = leaflet / 10f;
                Vector3 attachment = GetFrondCenter(direction, 0.12f + t * 0.72f);
                float leafletLength = Mathf.Lerp(0.62f, 0.28f, t);
                Vector3 droop = Vector3.down * Mathf.Lerp(0.08f, 0.34f, t);
                Vector3 leftTip = attachment + side * leafletLength + droop;
                Vector3 rightTip = attachment - side * leafletLength + droop;
                Vector3 leftMid = Vector3.Lerp(attachment, leftTip, 0.58f) + direction * 0.08f;
                Vector3 rightMid = Vector3.Lerp(attachment, rightTip, 0.58f) + direction * 0.08f;

                AddDoubleSidedTriangle(vertices, triangles, attachment, leftMid, leftTip);
                AddDoubleSidedTriangle(vertices, triangles, attachment, rightMid, rightTip);
            }
        }

        palmCanopyMesh = new Mesh
        {
            name = "Feathered date-palm canopy",
            vertices = vertices.ToArray(),
            triangles = triangles.ToArray()
        };
        palmCanopyMesh.RecalculateNormals();
        palmCanopyMesh.RecalculateBounds();
        return palmCanopyMesh;
    }

    private static Vector3 GetFrondCenter(Vector3 direction, float t)
    {
        float distance = 2.35f * t;
        float height = 0.16f + 0.46f * t - 0.8f * t * t;
        return new Vector3(direction.x * distance, height, direction.z * distance);
    }

    private static void AddDoubleSidedTriangle(List<Vector3> vertices, List<int> triangles, Vector3 a, Vector3 b, Vector3 c)
    {
        int first = vertices.Count;
        vertices.Add(a);
        vertices.Add(b);
        vertices.Add(c);
        triangles.Add(first);
        triangles.Add(first + 1);
        triangles.Add(first + 2);
        triangles.Add(first);
        triangles.Add(first + 2);
        triangles.Add(first + 1);
    }

    private static Camera CreateCamera(Transform parent)
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(parent, false);
        cameraObject.transform.position = new Vector3(0f, 5f, -18f);
        cameraObject.transform.rotation = Quaternion.Euler(7f, 0f, 0f);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 52f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 300f;
        camera.allowHDR = true;
        camera.allowMSAA = true;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.26f, 0.3f, 0.38f);
        return camera;
    }

    private static GameObject CreateCylinder(
        string name,
        Transform parent,
        Material material,
        Vector3 position,
        Vector3 scale,
        Vector3 rotation,
        List<Transform> animatedWheels,
        bool animate = true)
    {
        GameObject cylinder = CreatePrimitive(name, PrimitiveType.Cylinder, parent, material);
        cylinder.transform.localPosition = position;
        cylinder.transform.localScale = scale;
        cylinder.transform.localRotation = Quaternion.Euler(rotation);
        if (animate)
        {
            animatedWheels.Add(cylinder.transform);
        }

        return cylinder;
    }

    private static GameObject CreateRock(Transform parent, Material material, int seed, Vector3 position)
    {
        GameObject rock = CreatePrimitive("Desert rock", PrimitiveType.Sphere, parent, material);
        MeshFilter filter = rock.GetComponent<MeshFilter>();
        Mesh mesh = Instantiate(filter.sharedMesh);
        mesh.name = $"Weathered rock {seed}";

        Vector3[] vertices = mesh.vertices;
        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 vertex = vertices[i];
            float noise = Mathf.PerlinNoise(vertex.x * 4f + seed * 0.17f, vertex.z * 4f + seed * 0.31f);
            float detail = Mathf.PerlinNoise(vertex.y * 11f + seed, vertex.x * 11f + seed * 0.5f);
            vertices[i] = Vector3.Scale(vertex, new Vector3(
                0.82f + noise * 0.38f,
                0.72f + detail * 0.32f,
                0.86f + detail * 0.28f));
        }

        mesh.vertices = vertices;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        filter.sharedMesh = mesh;
        rock.transform.position = position;
        return rock;
    }

    private static void CreateScrubCluster(Transform parent, Material foliage, Material stems, Vector3 position, float size)
    {
        GameObject cluster = new GameObject("Desert scrub");
        cluster.transform.SetParent(parent, false);
        cluster.transform.position = position;

        for (int i = 0; i < 4; i++)
        {
            float angle = i * 1.57f;
            Vector3 direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            GameObject stem = CreatePrimitive("Dry scrub branch", PrimitiveType.Cylinder, cluster.transform, stems);
            stem.transform.localPosition = direction * (size * 0.18f) + Vector3.up * (size * 0.27f);
            stem.transform.localRotation = Quaternion.Euler(direction.z * 24f, 0f, -direction.x * 24f);
            stem.transform.localScale = new Vector3(size * 0.045f, size * 0.42f, size * 0.045f);

            GameObject leaves = CreatePrimitive("Dusty scrub foliage", PrimitiveType.Sphere, cluster.transform, foliage);
            leaves.transform.localPosition = direction * (size * 0.4f) + Vector3.up * (size * 0.58f);
            leaves.transform.localScale = new Vector3(size * 0.48f, size * 0.22f, size * 0.42f);
        }
    }

    private static float GetTerrainHeight(float x, float z)
    {
        float roadBlend = Mathf.SmoothStep(0f, 1f, (Mathf.Abs(x) - 5f) / 18f);
        float broadNoise = Mathf.PerlinNoise((x + 140f) * 0.018f, (z + 70f) * 0.018f);
        float fineNoise = Mathf.PerlinNoise((x + 80f) * 0.055f, (z + 130f) * 0.055f);
        float rolling = (broadNoise - 0.5f) * 7.5f
            + (fineNoise - 0.5f) * 1.15f
            + Mathf.Sin(x * 0.055f + z * 0.025f) * 1.2f;
        float rawHeight = rolling * roadBlend;

        float homeHeight = GetRawTerrainHeight(HomeX, HomeZ);
        float distanceFromHome = Vector2.Distance(new Vector2(x, z), new Vector2(HomeX, HomeZ));
        float homePad = 1f - Mathf.SmoothStep(8f, 18f, distanceFromHome);
        return Mathf.Lerp(rawHeight, homeHeight, homePad);
    }

    private static float GetRawTerrainHeight(float x, float z)
    {
        float roadBlend = Mathf.SmoothStep(0f, 1f, (Mathf.Abs(x) - 5f) / 18f);
        float broadNoise = Mathf.PerlinNoise((x + 140f) * 0.018f, (z + 70f) * 0.018f);
        float fineNoise = Mathf.PerlinNoise((x + 80f) * 0.055f, (z + 130f) * 0.055f);
        float rolling = (broadNoise - 0.5f) * 7.5f
            + (fineNoise - 0.5f) * 1.15f
            + Mathf.Sin(x * 0.055f + z * 0.025f) * 1.2f;
        return rolling * roadBlend;
    }

    private static GameObject CreateBox(string name, Transform parent, Material material, Vector3 position, Vector3 scale, Vector3 rotation = default)
    {
        GameObject box = CreatePrimitive(name, PrimitiveType.Cube, parent, material);
        box.transform.localPosition = position;
        box.transform.localScale = scale;
        box.transform.localRotation = Quaternion.Euler(rotation);
        return box;
    }

    private static GameObject CreateRoundedBox(
        string name,
        Transform parent,
        Material material,
        Vector3 position,
        Vector3 scale,
        Vector3 rotation = default)
    {
        GameObject box = new GameObject(name);
        box.transform.SetParent(parent, false);
        box.transform.localPosition = position;
        box.transform.localScale = scale;
        box.transform.localRotation = Quaternion.Euler(rotation);
        box.AddComponent<MeshFilter>().sharedMesh = GetRoundedBoxMesh();
        box.AddComponent<MeshRenderer>().sharedMaterial = material;
        return box;
    }

    private static Mesh GetRoundedBoxMesh()
    {
        if (roundedBoxMesh != null)
        {
            return roundedBoxMesh;
        }

        const int segments = 3;
        const float radius = 0.14f;
        Vector3[] faceNormals =
        {
            Vector3.forward, Vector3.back, Vector3.up, Vector3.down, Vector3.right, Vector3.left
        };
        List<Vector3> vertices = new List<Vector3>();
        List<Vector3> normals = new List<Vector3>();
        List<int> triangles = new List<int>();

        foreach (Vector3 faceNormal in faceNormals)
        {
            Vector3 uAxis = Mathf.Abs(faceNormal.y) > 0.5f ? Vector3.right : Vector3.up;
            Vector3 vAxis = Vector3.Cross(faceNormal, uAxis).normalized;
            int faceOffset = vertices.Count;

            for (int row = 0; row <= segments; row++)
            {
                float v = row / (float)segments - 0.5f;
                for (int column = 0; column <= segments; column++)
                {
                    float u = column / (float)segments - 0.5f;
                    Vector3 point = faceNormal * 0.5f + uAxis * u + vAxis * v;
                    Vector3 inner = new Vector3(
                        Mathf.Clamp(point.x, -0.5f + radius, 0.5f - radius),
                        Mathf.Clamp(point.y, -0.5f + radius, 0.5f - radius),
                        Mathf.Clamp(point.z, -0.5f + radius, 0.5f - radius));
                    Vector3 normal = (point - inner).normalized;
                    vertices.Add(inner + normal * radius);
                    normals.Add(normal);
                }
            }

            for (int row = 0; row < segments; row++)
            {
                for (int column = 0; column < segments; column++)
                {
                    int first = faceOffset + row * (segments + 1) + column;
                    int nextRow = first + segments + 1;
                    triangles.Add(first);
                    triangles.Add(first + 1);
                    triangles.Add(nextRow + 1);
                    triangles.Add(first);
                    triangles.Add(nextRow + 1);
                    triangles.Add(nextRow);
                }
            }
        }

        roundedBoxMesh = new Mesh { name = "Soft-edged vehicle body" };
        roundedBoxMesh.SetVertices(vertices);
        roundedBoxMesh.SetNormals(normals);
        roundedBoxMesh.SetTriangles(triangles, 0);
        roundedBoxMesh.RecalculateBounds();
        return roundedBoxMesh;
    }

    private static GameObject CreatePrimitive(string name, PrimitiveType type, Transform parent, Material material)
    {
        GameObject instance = GameObject.CreatePrimitive(type);
        instance.name = name;
        instance.transform.SetParent(parent, false);
        Collider collider = instance.GetComponent<Collider>();
        if (collider != null)
        {
            collider.enabled = false;
        }
        instance.GetComponent<Renderer>().sharedMaterial = material;
        return instance;
    }

    private static Transform CreateShape(
        string name,
        Transform parent,
        Material material,
        PrimitiveType type,
        Vector3 position,
        Vector3 scale,
        Vector3 rotation = default)
    {
        GameObject shape = CreatePrimitive(name, type, parent, material);
        shape.transform.localPosition = position;
        shape.transform.localScale = scale;
        shape.transform.localRotation = Quaternion.Euler(rotation);
        return shape.transform;
    }

    private static Material LoadMaterial(string resourceName)
    {
        Material material = Resources.Load<Material>($"Materials/{resourceName}");
        if (material == null)
        {
            throw new InvalidOperationException($"Required material 'Materials/{resourceName}' is missing.");
        }

        return material;
    }

    private static void DestroyObject(GameObject target)
    {
        if (Application.isPlaying)
        {
            Destroy(target);
        }
        else
        {
            DestroyImmediate(target);
        }
    }
}

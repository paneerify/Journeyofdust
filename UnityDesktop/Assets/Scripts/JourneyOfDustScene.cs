using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class JourneyOfDustScene : MonoBehaviour
{
    private const string GeneratedRootName = "Generated World";
    private const float HomeX = 14f;
    private const float HomeZ = 62f;
    private const float SouqCenterX = -15.5f;
    private const float SouqCenterZ = 142f;
    private const float WifeInteractionDistance = 6.5f;
    private const float ObjectiveCompletionDuration = 2.4f;
    private const float ObjectiveFadeDuration = 0.75f;
    private const float WaterCapacityLitres = 100000f;
    private const float GameHourDuration = 30f;
    private const float GameDayDuration = 8f * 60f;
    private const float DayStartHour = 6f;
    private const float SunsetHour = 19f;
    private const float DayEndFadeDuration = 2f;
    private const float EndingFadeHoldDuration = 0.4f;
    private const float EndingFadeInDuration = 1.4f;
    private const float EndingChiefArrivalDuration = 4.5f;
    private const float EndingWinCameraMoveStart = 6.7f;
    private const float EndingFailureCameraMoveStart = 13.2f;
    private const float EndingCameraMoveDuration = 4.2f;
    private const float EndingSunriseStartTime = 6.6f;
    private const float EndingSunriseDuration = 5.8f;
    private const float EndingWinSummaryDelay = 12.2f;
    private const float EndingFailureSummaryDelay = 18.4f;
    private const float TutorialBannerWidthReductionCm = 4f;
    private const float MinCameraZoom = 0.55f;
    private const float MaxCameraZoom = 1.6f;
    private const float Event1Delay = 2f * GameHourDuration;
    private const float Event2Delay = 2f * GameHourDuration;
    private const float EventWarningLeadTime = 8f;
    private const float ChiefPreEventLeadTime = 3.5f;
    private const float EventDuration = 30f;
    private const float CropDamageWindowDuration = 5f;
    private const float FieldSupplyFadeDuration = 0.9f;
    private const float GrowthStageInterval = 1.5f * GameHourDuration;
    private const float WaterPerWatering = 50f;
    private const float WaterChargeCooldown = 2f;
    private const float NightHour = 22f;
    private const int SaltWaterGridCells = 32;
    private const float SaltWaterMinX = 12f;
    private const float SaltWaterMaxX = 48f;
    private const float SaltWaterMinZ = 78f;
    private const float SaltWaterMaxZ = 120f;
    private static readonly Color HudCream = new Color(1f, 0.93f, 0.78f);
    private static readonly Color ChoiceSelectedTint = new Color(1f, 0.78f, 0.38f);
    private static readonly string[] ChiefAfterWinLines =
    {
        "Hmph! Not that bad... I secretly helped you during the hard part. Don't tell anyone!"
    };
    private const string Event1WarningText = "Sky is changing... something is coming.";
    private const string BadEventFooterText = "This is real life in Haima. Farmers face this every season.";
    private const string ChiefSecretPostscript = "P.S. The Chief was secretly helping you during the hard part all along.";
    private static readonly string[] TutorialSteps =
    {
        "Walk to Souq",
        "Tap seeds to pick them",
        "Back on farm, tap soil to plant",
        "Tap water to water crops",
        "Survive events and feed family"
    };
    private static readonly Dictionary<FarmItemType, string> ItemTooltips = new Dictionary<FarmItemType, string>
    {
        { FarmItemType.BarleySeeds, "Grows fast, needs less water" },
        { FarmItemType.PotatoSeeds, "Needs more water" },
        { FarmItemType.TomatoSeeds, "Needs regular water" },
        { FarmItemType.CucumberSeeds, "Needs lots of water" },
        { FarmItemType.PomegranateSeeds, "Needs less water, high value" },
        { FarmItemType.WheatSeeds, "Sturdy staple crop for Haima" },
        { FarmItemType.SalineSeeds, "Plant Saline Seeds to resist salty water" },
        { FarmItemType.DripIrrigation, "Saves water, waters slowly" },
        { FarmItemType.Mulch, "Keeps soil wet, less water needed" },
        { FarmItemType.Hydrogel, "Stores water in soil" },
        { FarmItemType.ShadeNet, "Protects from hot sun" },
        { FarmItemType.BioFertilizer, "Makes crops grow faster" },
        { FarmItemType.Fence, "Protects from animals / sand" },
        { FarmItemType.WateringCan, "Hold to spray water on crops" }
    };
    private static readonly string[] ChiefDialogue =
    {
        "Hmph! Find the marked plot. Collect seeds and a watering can.",
        "Plant a seed. Tap or click the soil.",
        "Refill at the well. Water the crop and save water.",
        "The heat is here. Keep the crop healthy.",
        "A second event is coming. Stay ready.",
        "Harvest your crop. Your family needs food."
    };
    private static readonly string[] WifeDialogue =
    {
        "Welcome home. Please bring food for the children.",
        "Water the crop carefully. Our well is not endless.",
        "Harvest when the crop is ready. We can do this."
    };

    private Transform vehicle;
    private Rigidbody vehicleBody;
    private Transform vehicleBodyVisual;
    private Renderer vehicleTailBarRenderer;
    private float vehicleBodyRoll;
    private float vehicleBodyPitch;
    private float vehicleLastDriveSpeed;
    private Transform driverDoorPivot;
    private Transform homeDoorPivot;
    private VillagerRig wife;
    private VillagerRig villageChief;
    private int chiefDialogueIndex = -1;
    private readonly List<Transform> sprinklerHeads = new List<Transform>();
    private Material irrigationHoseMaterial;
    private readonly List<Light> streetlightLights = new List<Light>();
    private float nextSprinklerSprayTime;
    private VillagerRig farmer;
    private CharacterController farmerController;
    private Camera sceneCamera;
    private Vector3 cameraVelocity;
    private Renderer[] farmerRenderers;
    private AudioSource musicAudioSource;
    private AudioSource engineAudioSource;
    private float driveSpeed;
    private float throttleInput;
    private float steeringInput;
    private const float DefaultCameraPitch = 14f;
    private const float MinCameraPitch = -25f;
    private const float MaxCameraPitch = 80f;
    private const float MouseLookSensitivity = 0.28f;
    private const float TouchLookSensitivity = 0.36f;
    private const float CameraLookSmoothing = 0.075f;
    private const float CameraLookMomentumDamping = 7f;
    private const float MaxLookMomentum = 420f;
    private float cameraYaw;
    private float cameraPitch = DefaultCameraPitch;
    private float targetCameraYaw;
    private float targetCameraPitch = DefaultCameraPitch;
    private float cameraYawVelocity;
    private float cameraPitchVelocity;
    private float lookYawMomentum;
    private float lookPitchMomentum;
    private float cameraAutoFollowResumeAt;
    private float cameraZoom = 1f;
    private float targetCameraZoom = 1f;
    private float cameraZoomVelocity;
    private Light sunLight;
    private Material dayNightSkyMaterial;
    private JourneyColorGrade journeyColorGrade;
    private ParticleSystem droughtDust;
    private Material droughtDustMaterial;
    private GameObject droughtCrackedGround;
    private Material droughtCrackedGroundMaterial;
    private float droughtAtmosphereStrength;
    private float droughtAtmosphereTarget;
    private float saltyWaterAtmosphereStrength;
    private float saltyWaterAtmosphereTarget;
    private float saltyWaterFloodProgress;
    private float rainAtmosphereStrength;
    private float rainAtmosphereTarget;
    private float morningDewAtmosphereStrength;
    private float morningDewAtmosphereTarget;
    private Mesh saltyWaterMesh;
    private MeshRenderer saltyWaterRenderer;
    private Vector3[] saltyWaterVertices;
    private Vector2[] saltyWaterUvs;
    private Color[] saltyWaterVertexColors;
    private float[] saltyWaterGroundHeights;
    private LineRenderer saltyWaterFoam;
    private float saltyWaterMinimumLevel;
    private float saltyWaterMaximumLevel;
    private readonly List<int> saltyWaterTriangles = new List<int>(SaltWaterGridCells * SaltWaterGridCells * 6);
    private Material saltyWaterMaterial;
    private Material saltCrustMaterial;
    private Material rainParticleMaterial;
    private Material marineMistMaterial;
    private Material rainbowMaterial;
    private GameObject saltCrustRoot;
    private ParticleSystem rainParticles;
    private ParticleSystem marineMist;
    private readonly Light[] morningDewPlotLights = new Light[2];
    private readonly LineRenderer[] rainbows = new LineRenderer[7];
    private bool lookDragging;
    private int lookTouchFingerId = -1;
    private Vector2 lookLastPointer;
    private float onFootInputForward;
    private float onFootInputSide;
    private float onFootInputReferenceYaw;
    private float musicVolume = 0.28f;
    private float farmerGaitPhase;
    private float homeDoorAngle;
    private float homeEntryTimer;
    private VehicleMode vehicleMode;
    private float vehicleModeTimer;
    private int wifeDialogueLine = -1;
    private WeatherEvent activeEvent = WeatherEvent.None;
    private WeatherEvent lastEvent = WeatherEvent.None;
    private WeatherEvent plannedEvent2 = WeatherEvent.None;
    private bool event2ChiefLineShown;
    private int activeEventNumber;
    private float cropStartedAt = -1f;
    private float event1StartsAt = -1f;
    private float event2StartsAt = -1f;
    private float eventStartsAt = -1f;
    private float eventEndsAt = -1f;
    private bool event1Done;
    private bool event2Done;
    private bool eventWarningShown;
    private bool eventChiefLineShown;
    private bool event1Resolved;
    private bool event2Resolved;
    private bool pumpBroken;
    private bool pumpRepaired;
    private bool playerWon;
    private bool playerLostCrop;
    private int plantedCropCount;
    private int harvestedCropCount;
    private int lostCropCount;
    private readonly List<string> weatherEventsExperienced = new List<string>();
    private readonly List<string> cropLossCauses = new List<string>();
    private float endingCutsceneElapsed;
    private bool endingSunriseActive;
    private bool endingActorsSeated;
    private bool endingCameraStaged;
    private Vector3 endingChiefStartLocalPosition;
    private Vector3 endingChiefTargetLocalPosition;
    private Vector3 endingFarmerTargetLocalPosition;
    private Vector3 endingCameraStartPosition;
    private Vector3 endingCameraSkyPosition;
    private Quaternion endingCameraStartRotation;
    private readonly bool[] fencedPlots = new bool[2];
    private readonly GameObject[] fenceVisuals = new GameObject[2];
    private readonly HashSet<FarmItemType>[] fieldSupplies =
    {
        new HashSet<FarmItemType>(),
        new HashSet<FarmItemType>()
    };
    private readonly List<FieldSupplyPlacement> fieldSupplyPlacements = new List<FieldSupplyPlacement>();
    private int eventGoatPlotIndex = -1;
    private bool chiefEventPlaced;
    private float chiefReturnAt;
    private Vector3 chiefHomeLocalPosition;
    private float eventTickTimer;
    private float eventShake;
    private float eventGoatTimer = -1f;
    private GameObject eventGoat;
    private bool eventGoatBitten;
    private string warningText;
    private float warningUntil;
    private string chiefBannerText;
    private float chiefBannerUntil;
    private string eventFooterText;
    private float eventFooterUntil;
    private string eventBannerTitle;
    private AudioSource eventMusicSource;
    private AudioSource eventSfxSource;
    private AudioSource sfxAudioSource;
    private readonly Dictionary<string, AudioClip> sfxClips = new Dictionary<string, AudioClip>();
    private readonly Dictionary<WeatherEvent, AudioClip> eventMusicCache = new Dictionary<WeatherEvent, AudioClip>();
    private float nextWaterSfxTime;
    private float nextSprinklerSfxTime;
    private int lastGrowthStageNotified;
    private readonly List<Transform> wheels = new List<Transform>();
    private static Mesh roundedBoxMesh;
    private static Mesh palmCanopyMesh;
    private static Mesh organicSphereMesh;
    private static Mesh organicCapsuleMesh;
    private GUIStyle titleStyle;
    private GUIStyle brandStyle;
    private GUIStyle hintStyle;
    private GUIStyle dialogueStyle;
    private GUIStyle controlsStyle;
    private GUIStyle tutorialButtonStyle;
    private GUIStyle tutorialSkipStyle;
    private GUIStyle tutorialStepStyle;
    private GUIStyle sectionStyle;
    private GUIStyle tooltipStyle;
    private GUIStyle objectiveTickStyle;
    private GUIStyle guideLineStyle;
    private GUIStyle hintShadowStyle;
    private GUIStyle dialogueShadowStyle;
    private GUIStyle objectiveShadowStyle;
    private GUIStyle eventTitleShadowStyle;
    private GUIStyle eventBannerShadowStyle;
    private GUIStyle meterLabelShadowStyle;
    private GUIStyle meterValueShadowStyle;
    private GUIStyle panelStyle;
    private GUIStyle inventorySlotStyle;
    private GUIStyle actionSlotStyle;
    private GUIStyle selectedInventorySlotStyle;
    private GUIStyle objectiveInventorySlotStyle;
    private GUIStyle movingInventorySlotStyle;
    private GUIStyle meterLabelStyle;
    private GUIStyle meterValueStyle;
    private GUIStyle objectiveHudStyle;
    private GUIStyle objectiveScrollStyle;
    private GUIStyle objectiveScrollShadowStyle;
    private GUIStyle maxInventoryStyle;
    private GUIStyle eventTitleStyle;
    private GUIStyle eventBannerStyle;
    private GUIStyle endTitleStyle;
    private readonly List<AnimalRig> animals = new List<AnimalRig>();
    private readonly List<VillagerRig> villagers = new List<VillagerRig>();
    private readonly List<CatRig> cats = new List<CatRig>();
    private readonly List<ImportedTownsperson> importedTownspeople = new List<ImportedTownsperson>();
    private readonly List<WavingDecor> wavingDecor = new List<WavingDecor>();
    private Transform farmerImportedModel;
    private Vector3 farmerImportedBasePosition;
    private readonly List<FarmPickup> farmPickups = new List<FarmPickup>();
    private readonly List<VillageInteraction> villageInteractions = new List<VillageInteraction>();
    private readonly List<GrowingCrop> growingCrops = new List<GrowingCrop>();
    private readonly FarmItemType[] inventory = new FarmItemType[15];
    private readonly Collider[] collisionBuffer = new Collider[512];
    private readonly RaycastHit[] sweepBuffer = new RaycastHit[512];
    private int selectedInventorySlot;
    private int inventoryMoveSlot = -1;
    private bool inventoryOpen;
    private bool controlsOpen;
    private bool tutorialOpen;
    private int helpPanelMode;
    private bool helpOpen;
    private bool tailorOpen;
    private int playerSkinIndex = 2;
    private int playerOutfitIndex;
    private Material playerSkinMaterial;
    private Material playerRobeMaterial;
    private Material playerLegMaterial;
    private string playerImportedResource;
    private readonly List<Texture2D> playerTintedTextures = new List<Texture2D>();
    private static readonly Color[] PlayerSkinTones =
    {
        new Color(0.93f, 0.76f, 0.63f),
        new Color(0.82f, 0.62f, 0.46f),
        new Color(0.68f, 0.47f, 0.32f),
        new Color(0.42f, 0.27f, 0.17f)
    };
    private static readonly string[] PlayerSkinNames = { "Fair", "Light brown", "Medium brown", "Dark brown" };
    private static readonly string[] PlayerOutfitNames = { "Arabic dishdasha", "T-shirt + jeans" };
    private bool hasWateredAnyCrop;
    private bool souqCashierDone;
    private Transform objectiveMarker;
    private Material objectiveMarkerMaterial;
    private Vector3 objectiveFocusPoint;
    private float objectiveFocusUntil;
    private static Texture2D vignetteTexture;
    private Vector2 helpScrollPosition;
    private bool hasExitedCar;
    private int tutorialStep;
    private bool firstPersonView;
    private bool homeDoorOpen;
    private bool enteringHome;
    private bool insideHome;
    private bool cropInfoOpen;
    private bool cropInfoAvailable;
    private FarmItemType cropInfoType;
    private int nearestPickup = -1;
    private int nearestVillageInteraction = -1;
    private bool foundPlot;
    private bool plotObjectiveCompleted;
    private bool suppliesObjectiveCompleted;
    private int lastObjectiveStage;
    private float nextObjectiveNudgeTime;
    private string objectiveCompletionText;
    private float objectiveCompletionUntil;
    private Vector2 objectiveScrollPosition;
    private float notificationUntil;
    private float gameplayElapsedSeconds;
    private float dayEndFadeElapsed;
    private float waterLitres = WaterCapacityLitres;
    private float familyFoodKg;
    private string notification;
    private bool notificationIsCropLoss;
    private readonly Queue<string> cropLossNotifications = new Queue<string>();
    private bool gameplayEnded;
    private GameObject heldItem;
    private GameObject[] heldItemModels;
    private float nextWaterDropTime;
    private Vector2 lastTouchPosition;
    private Vector2 touchStartPosition;
    private bool touchStartedOnJoystick;
    private bool touchMoved;
    private Vector2 mobileMoveInput;
    private bool mobileInteractPressed;
    private bool mobileGetInOutPressed;
    private bool mobileWaterHeld;
    private bool mobileWaterButtonHeld;
    private int mobilePickupIndex = -1;
    private Vector3 homeEntryStart;
    private Vector3 homeEntryTarget;

    private enum VehicleMode
    {
        Driving,
        OpeningDriverDoor,
        SteppingOut,
        ClosingDriverDoor,
        OnFoot,
        OpeningForEntry,
        SteppingIn,
        ClosingAfterEntry
    }

    private enum FarmItemType
    {
        None,
        WheatSeeds,
        BarleySeeds,
        TomatoSeeds,
        CucumberSeeds,
        PomegranateSeeds,
        WheatCrop,
        BarleyCrop,
        TomatoCrop,
        CucumberCrop,
        PomegranateCrop,
        WateringCan,
        DripIrrigation,
        Mulch,
        Hydrogel,
        ShadeNet,
        BioFertilizer,
        Fence,
        PotatoSeeds,
        PotatoCrop,
        SalineSeeds
    }

    private sealed class FieldSupplyPlacement
    {
        public FarmItemType Item;
        public int PlotIndex;
        public GameObject Visual;
    }

    private sealed class GrowingCrop
    {
        public FarmItemType SeedType;
        public Vector3 Position;
        public float Growth;
        public float Health = 100f;
        public float LastGrowthCap;
        public GameObject Root;
        public GameObject Soil;
        public Renderer[] Renderers;
        public Color[] OriginalColors;
        public float NextWaterChargeAt;
        public bool IsSaline;
    }

    private enum WeatherEvent
    {
        None,
        Heatwave,
        Sandstorm,
        Rain,
        MorningDew,
        Goat,
        PumpBroke,
        SaltyWater
    }

    private sealed class FarmPickup
    {
        public FarmItemType Type;
        public string DisplayName;
        public GameObject Root;
        public Vector3 Position;
        public bool Taken;
    }

    private sealed class VillageInteraction
    {
        public Vector3 Position;
        public string Prompt;
        public string ClosePrompt;
        public string Message;
        public string CloseMessage;
        public GameObject Door;
        public Transform MovingPart;
        public Vector3 DefaultPosition;
        public Vector3 AlternatePosition;
        public bool IsOpen;
        public bool IsCashier;
        public bool IsTailor;
    }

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
        public bool EagerlyWaiting;
        public Transform ImportedModel;
        public Vector3 ImportedBaseLocalPosition;
        public Transform ImportedLeftArm;
        public Transform ImportedRightArm;
        public Transform ImportedLeftLeg;
        public Transform ImportedRightLeg;
        public Quaternion ImportedLeftArmRest;
        public Quaternion ImportedRightArmRest;
        public Quaternion ImportedLeftLegRest;
        public Quaternion ImportedRightLegRest;
    }

    private sealed class ImportedTownsperson
    {
        public Transform Root;
        public Vector3 BaseLocalPosition;
        public float BaseYaw;
        public float Phase;
        public Transform LeftArm;
        public Transform RightArm;
        public Transform LeftLeg;
        public Transform RightLeg;
        public Quaternion LeftArmRest;
        public Quaternion RightArmRest;
        public Quaternion LeftLegRest;
        public Quaternion RightLegRest;
        public float WalkRadius;
        public float WalkRate;
    }

    private sealed class WavingDecor
    {
        public Transform Root;
        public Quaternion BaseRotation;
        public float Phase;
        public float Amplitude;
    }

    private sealed class CatRig
    {
        public Transform Body;
        public Transform Head;
        public Transform Tail;
        public Vector3 BodyHome;
        public float Phase;
    }

    private void Awake()
    {
        Transform generatedRoot = transform.Find(GeneratedRootName);
        if (generatedRoot == null || farmer == null || farmer.Root == null || !farmer.Root.IsChildOf(generatedRoot))
        {
            BuildScene();
        }
        else
        {
            CacheSceneObjects();
        }

        tutorialOpen = false;
        tutorialStep = 0;
        helpPanelMode = 0;
        Debug.Log("Journey of Dust scene initialized.");
    }

    private void Update()
    {
        if (helpOpen || tailorOpen)
        {
            driveSpeed = 0f;
            throttleInput = 0f;
            steeringInput = 0f;
            UpdateAudio();
            return;
        }

        UpdateGameplayClock(Time.unscaledDeltaTime);
        if (gameplayEnded)
        {
            UpdateEventAtmosphere(Time.unscaledDeltaTime);
            UpdateEndingCutscene(Time.unscaledDeltaTime);
            UpdateAudio();
            return;
        }

        UpdateWeatherEvents(Time.unscaledDeltaTime);
        UpdateEventAtmosphere(Time.unscaledDeltaTime);
        if (gameplayElapsedSeconds >= GameDayDuration)
        {
            driveSpeed = 0f;
            throttleInput = 0f;
            steeringInput = 0f;
            UpdateAudio();
            return;
        }

        UpdateAudio();

        if (vehicle == null || farmer == null)
        {
            return;
        }

        UpdateHomeDoor(Time.deltaTime);
        ReadMobileInput();
        if (enteringHome)
        {
            UpdateHomeEntry(Time.deltaTime);
            UpdateVillageLife();
            return;
        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            controlsOpen = !controlsOpen;
        }

        if (vehicleMode == VehicleMode.OnFoot && !controlsOpen)
        {
            if (Input.GetKeyDown(KeyCode.C))
            {
                firstPersonView = !firstPersonView;
                cameraVelocity = Vector3.zero;
                UpdateFarmerVisibility();
            }

            if (Input.GetKeyDown(KeyCode.I))
            {
                inventoryOpen = !inventoryOpen;
            }

            for (int slot = 0; slot < 5; slot++)
            {
                if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + slot))
                    || Input.GetKeyDown((KeyCode)((int)KeyCode.Keypad1 + slot)))
                {
                    selectedInventorySlot = slot;
                    inventoryMoveSlot = -1;
                    UpdateCropInfoSelection();
                    UpdateHeldItem();
                }
            }
        }

        if (controlsOpen || cropInfoOpen || inventoryOpen)
        {
            driveSpeed = 0f;
            throttleInput = 0f;
            steeringInput = 0f;
            UpdateVillageLife();
            return;
        }

        if (wifeDialogueLine >= 0 && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || mobileInteractPressed))
        {
            mobileInteractPressed = false;
            wifeDialogueLine = wifeDialogueLine + 1 < WifeDialogue.Length ? wifeDialogueLine + 1 : -1;
        }

        if (wifeDialogueLine >= 0)
        {
            driveSpeed = 0f;
            throttleInput = 0f;
            steeringInput = 0f;
            UpdateVillageLife();
            return;
        }

        if (vehicleMode != VehicleMode.Driving && vehicleMode != VehicleMode.OnFoot)
        {
            UpdateVehicleTransition(Time.deltaTime);
            UpdateVillageLife();
            return;
        }

        if (vehicleMode == VehicleMode.Driving)
        {
            if (Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || mobileGetInOutPressed)
            {
                mobileGetInOutPressed = false;
                driveSpeed = 0f;
                throttleInput = 0f;
                vehicleMode = VehicleMode.OpeningDriverDoor;
                vehicleModeTimer = 0f;
                UpdateVillageLife();
                return;
            }

            throttleInput = (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) || mobileMoveInput.y > 0.2f ? 1f : 0f)
                - (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) || mobileMoveInput.y < -0.2f ? 1f : 0f);
            steeringInput = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) || mobileMoveInput.x > 0.2f ? 1f : 0f)
                - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) || mobileMoveInput.x < -0.2f ? 1f : 0f);
        }
        else
        {
            throttleInput = 0f;
            steeringInput = 0f;
            UpdateOnFoot(Time.deltaTime);

            if ((Input.GetKeyDown(KeyCode.Q) || mobileGetInOutPressed) && IsFarmerNearVehicle())
            {
                if (plantedCropCount > 0)
                {
                    ShowNotification("Stay on foot and follow the objective marker.");
                }
                else
                {
                    vehicleMode = VehicleMode.OpeningForEntry;
                    vehicleModeTimer = 0f;
                }
            }

            nearestPickup = FindNearestPickup();
            nearestVillageInteraction = FindNearestVillageInteraction();
            if (mobilePickupIndex >= 0) nearestPickup = mobilePickupIndex;
            if ((Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || mobileInteractPressed) && wifeDialogueLine < 0)
            {
                if (IsNearWell() && IsSelected(FarmItemType.WateringCan))
                {
                    waterLitres = WaterCapacityLitres;
                    ShowNotification("Well tank refilled. Use water carefully.");
                }
                else if (IsNearHomeDoor())
                {
                    if (insideHome)
                    {
                        ExitHome();
                    }
                    else
                    {
                        BeginHomeEntry();
                    }
                }
                else if (nearestPickup >= 0)
                {
                    CollectPickup(nearestPickup);
                }
                else if (TryHarvestNearestCrop())
                {
                    // Harvested crop added to the backpack.
                }
                else if (nearestVillageInteraction >= 0)
                {
                    InteractWithVillage(nearestVillageInteraction);
                }
                else if (IsChiefInRange())
                {
                    chiefDialogueIndex = (chiefDialogueIndex + 1) % ChiefDialogue.Length;
                    ShowChiefBanner(ChiefDialogue[chiefDialogueIndex], 6f);
                    PlaySfx("chief");
                }
                else if (IsWifeInRange())
                {
                    wifeDialogueLine = 0;
                    PlaySfx("talk");
                }
            }
        }

        mobileInteractPressed = false;
        mobileGetInOutPressed = false;
        UpdateFarming(Time.deltaTime);
        if (vehicleMode == VehicleMode.OnFoot && !controlsOpen && !cropInfoOpen && !inventoryOpen
            && IsSelected(FarmItemType.WateringCan) && (Input.GetMouseButton(0) || mobileWaterHeld))
        {
            SprinkleWater();
        }
        if (vehicleMode == VehicleMode.OnFoot && !controlsOpen && !cropInfoOpen && !inventoryOpen
            && Input.GetMouseButtonDown(0) && !IsPointerOverHud(Input.mousePosition))
        {
            if (IsFieldSupplyItem(inventory[selectedInventorySlot]))
            {
                TryApplySelectedProtectionAtScreenPoint(Input.mousePosition);
            }
            else
            {
                TrySowAtScreenPoint(Input.mousePosition);
            }
        }

        UpdateCropLossNotifications();

        UpdateObjectiveProgress();
        UpdateTutorial();
        UpdateObjectiveMarker();
        UpdateVillageLife();
    }

    private void FixedUpdate()
    {
        if (gameplayElapsedSeconds >= GameDayDuration
            || gameplayEnded
            || vehicleMode != VehicleMode.Driving
            || vehicleBody == null)
        {
            return;
        }

        float targetSpeed = throttleInput * 10f;
        float acceleration = Mathf.Abs(throttleInput) > 0.01f ? 6f : 10f;
        driveSpeed = Mathf.MoveTowards(driveSpeed, targetSpeed, Time.fixedDeltaTime * acceleration);

        Quaternion nextRotation = vehicleBody.rotation * Quaternion.Euler(
            0f,
            steeringInput * Mathf.Clamp01(Mathf.Abs(driveSpeed) / 3f) * 36f * Time.fixedDeltaTime,
            0f);
        Vector3 nextPosition = vehicleBody.position + nextRotation * Vector3.forward * (driveSpeed * Time.fixedDeltaTime);
        float groundHeight = GetTerrainHeight(nextPosition.x, nextPosition.z) + 0.15f;
        nextPosition.y = Mathf.MoveTowards(vehicleBody.position.y, groundHeight, Time.fixedDeltaTime * 1.5f);

        if (CanMoveVehicle(nextPosition, nextRotation))
        {
            vehicleBody.MoveRotation(nextRotation);
            vehicleBody.MovePosition(nextPosition);
        }
        else
        {
            driveSpeed = 0f;
        }

        foreach (Transform wheel in wheels)
        {
            wheel.Rotate(Vector3.up, driveSpeed * 45f * Time.fixedDeltaTime, Space.Self);
        }
    }

    private void ReadMobileInput()
    {
        mobileWaterHeld = mobileWaterButtonHeld;
        mobileMoveInput = Vector2.zero;
        mobilePickupIndex = -1;
        if (Input.touchCount == 0)
        {
            touchStartedOnJoystick = false;
            return;
        }

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            Vector2 p = touch.position;
            if (touch.phase == TouchPhase.Began)
            {
                lastTouchPosition = p;
                touchStartPosition = p;
                touchMoved = false;
                touchStartedOnJoystick = p.x < Screen.width * 0.25f && p.y < Screen.height * 0.3f;
                if (!IsMobileHudPoint(p))
                {
                    lastTouchPosition = p;
                }
            }
            if (touchStartedOnJoystick && p.x < Screen.width * 0.48f && p.y < Screen.height * 0.62f)
            {
                Vector2 delta = (p - new Vector2(Screen.width * 0.15f, Screen.height * 0.17f)) / (Screen.height * 0.11f);
                mobileMoveInput = Vector2.ClampMagnitude(delta, 1f);
            }
            else if (touch.phase == TouchPhase.Stationary || touch.phase == TouchPhase.Moved)
            {
                if (touch.phase == TouchPhase.Moved && (p - touchStartPosition).sqrMagnitude > 324f) touchMoved = true;
                if (IsSelected(FarmItemType.WateringCan) && p.x > Screen.width * 0.55f && p.y < Screen.height * 0.82f)
                {
                    mobileWaterHeld = true;
                }
            }
            if (touch.phase == TouchPhase.Ended)
            {
                if (touchStartedOnJoystick)
                {
                    touchStartedOnJoystick = false;
                }
                else if (!touchMoved && !IsMobileHudPoint(p))
                {
                    HandleMobileTap(p);
                }
            }
        }
    }

    private void HandleMobileTap(Vector2 screenPoint)
    {
        if (vehicleMode == VehicleMode.Driving)
        {
            mobileGetInOutPressed = true;
            return;
        }
        if (vehicleMode != VehicleMode.OnFoot || controlsOpen || inventoryOpen || cropInfoOpen)
        {
            return;
        }
        int tappedPickup = FindPickupAtScreenPoint(screenPoint);
        if (IsNearHomeDoor())
        {
            mobileInteractPressed = true;
        }
        else if (tappedPickup >= 0)
        {
            mobilePickupIndex = tappedPickup;
            nearestPickup = tappedPickup;
            mobileInteractPressed = true;
        }
        else if (IsFieldSupplyItem(inventory[selectedInventorySlot]))
        {
            TryApplySelectedProtectionAtScreenPoint(screenPoint);
        }
        else if (TryHarvestAtScreenPoint(screenPoint))
        {
            return;
        }
        else
        {
            TrySowAtScreenPoint(screenPoint);
        }
    }

    private void UpdateFarming(float deltaTime)
    {
        if (sprinklerHeads.Count > 0
            && activeEvent != WeatherEvent.Sandstorm
            && activeEvent != WeatherEvent.SaltyWater)
        {
            foreach (Transform head in sprinklerHeads)
            {
                if (head != null)
                {
                    head.Rotate(Vector3.up, 220f * deltaTime, Space.World);
                }
            }

            if (Time.time >= nextSprinklerSprayTime)
            {
                nextSprinklerSprayTime = Time.time + 0.22f;
                foreach (Transform head in sprinklerHeads)
                {
                    if (head == null)
                    {
                        continue;
                    }

                    for (int drop = 0; drop < 3; drop++)
                    {
                        float angle = UnityEngine.Random.Range(0f, 360f);
                        Vector3 offset = Quaternion.Euler(0f, angle, 0f) * Vector3.forward * UnityEngine.Random.Range(0.6f, 1.6f);
                        GameObject grain = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        grain.name = "Sprinkler droplet";
                        grain.transform.position = head.position + offset + Vector3.down * UnityEngine.Random.Range(0.05f, 0.4f);
                        grain.transform.localScale = Vector3.one * UnityEngine.Random.Range(0.03f, 0.06f);
                        grain.GetComponent<Collider>().enabled = false;
                        grain.GetComponent<Renderer>().material.color = new Color(0.4f, 0.78f, 0.98f);
                        Destroy(grain, 0.35f);
                    }

                    bool pumpDown = pumpBroken && !pumpRepaired;
                    foreach (GrowingCrop watered in growingCrops)
                    {
                        if (watered.Growth < 1f && Vector3.Distance(watered.Position, head.position) < 6f)
                        {
                            if (pumpDown || waterLitres <= 0f)
                            {
                                continue;
                            }
                            float sprinkleGain = deltaTime * 0.09f;
                            if (activeEvent == WeatherEvent.Sandstorm) sprinkleGain *= 0.35f;
                            GrowCrop(watered, sprinkleGain);
                        }
                    }
                }
            }
        }

        for (int i = growingCrops.Count - 1; i >= 0; i--)
        {
            GrowingCrop crop = growingCrops[i];
            if (crop.Root == null)
            {
                growingCrops.RemoveAt(i);
                continue;
            }
            float scale = Mathf.Lerp(0.12f, 0.58f, Mathf.Clamp01(crop.Growth));
            float healthRatio = Mathf.Clamp01(crop.Health / 100f);
            bool badWeather = IsBadEvent(activeEvent) && !IsCropProtected(crop, activeEvent);
            float droop = (badWeather ? 7.5f + Mathf.Sin(Time.time * 6f + crop.Position.x) * 1.4f : 0f)
                + (1f - healthRatio) * 22f;
            scale *= Mathf.Lerp(0.7f, 1f, healthRatio);
            crop.Root.transform.localScale = new Vector3(scale, scale * (badWeather ? 0.93f : 1f), scale);
            crop.Root.transform.localRotation = Quaternion.Euler(droop, 0f, 0f);
            float stress = 1f - healthRatio;
            if (badWeather) stress = Mathf.Max(stress, 0.35f);
            Color stressTint = activeEvent == WeatherEvent.SaltyWater
                ? new Color(0.9f, 0.76f, 0.3f)
                : new Color(0.42f, 0.25f, 0.1f);
            for (int rendererIndex = 0; rendererIndex < crop.Renderers.Length; rendererIndex++)
            {
                Renderer renderer = crop.Renderers[rendererIndex];
                if (renderer != null)
                {
                    Color original = crop.OriginalColors[rendererIndex];
                    original.a = 1f;
                    Color grownColor = Color.Lerp(new Color(0.25f, 0.16f, 0.08f), original, Mathf.Clamp01(crop.Growth * 1.6f));
                    if (activeEvent == WeatherEvent.Rain || activeEvent == WeatherEvent.MorningDew)
                    {
                        grownColor = Color.Lerp(grownColor, new Color(0.16f, 0.7f, 0.2f), 0.24f);
                    }
                    grownColor = Color.Lerp(grownColor, stressTint, Mathf.Clamp01(stress * 0.6f));
                    Material material = renderer.material;
                    material.color = grownColor;
                    if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", grownColor);
                    if (material.HasProperty("_Color")) material.SetColor("_Color", grownColor);
                }
            }
            if (crop.Soil != null)
            {
                Color soilColor = new Color(0.12f, 0.075f, 0.045f);
                if (activeEvent == WeatherEvent.SaltyWater) soilColor = Color.Lerp(soilColor, new Color(0.93f, 0.92f, 0.86f), 0.72f);
                else if (activeEvent == WeatherEvent.PumpBroke) soilColor = new Color(0.36f, 0.25f, 0.14f);
                else if (activeEvent == WeatherEvent.Heatwave) soilColor = new Color(0.24f, 0.13f, 0.07f);
                else if (activeEvent == WeatherEvent.Rain) soilColor = new Color(0.07f, 0.055f, 0.04f);
                Renderer soilRenderer = crop.Soil.GetComponent<Renderer>();
                if (soilRenderer != null)
                {
                    soilRenderer.material.color = soilColor;
                }
            }
        }
    }

    private bool TryGetFarmPlotPoint(Vector2 screenPoint, out Vector3 point)
    {
        point = Vector3.zero;
        if (sceneCamera == null) return false;
        Ray ray = sceneCamera.ScreenPointToRay(screenPoint);
        float groundY = GetTerrainHeight(24f, 99f) + 0.07f;
        if (!new Plane(Vector3.up, new Vector3(0f, groundY, 0f)).Raycast(ray, out float distance) || distance < 0f)
        {
            return false;
        }
        point = ray.GetPoint(distance);
        for (int iteration = 0; iteration < 4; iteration++)
        {
            groundY = GetTerrainHeight(point.x, point.z) + 0.07f;
            if (!new Plane(Vector3.up, new Vector3(0f, groundY, 0f)).Raycast(ray, out distance) || distance < 0f)
            {
                return false;
            }
            point = ray.GetPoint(distance);
        }
        point.y = GetTerrainHeight(point.x, point.z);
        return GetFarmPlotIndex(point) >= 0;
    }

    private static int GetFarmPlotIndex(Vector3 point)
    {
        bool inWestPlot = Mathf.Abs(point.x - 24f) <= 4.25f && Mathf.Abs(point.z - 99f) <= 4.6f;
        if (inWestPlot) return 0;
        bool inEastPlot = Mathf.Abs(point.x - 34f) <= 4.25f && Mathf.Abs(point.z - 99f) <= 4.6f;
        return inEastPlot ? 1 : -1;
    }

    private bool TrySowAtScreenPoint(Vector2 screenPoint)
    {
        FarmItemType seed = inventory[selectedInventorySlot];
        if (!IsSeedItem(seed) || !TryGetFarmPlotPoint(screenPoint, out Vector3 point))
        {
            return false;
        }
        foreach (GrowingCrop existing in growingCrops)
        {
            if (Vector3.Distance(existing.Position, point) < 0.8f)
            {
                return false;
            }
        }
        point.y += 0.2f;
        targetCameraZoom = 0.78f;
        FocusObjectiveCamera(point, 1.8f);
        GameObject soil = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        soil.name = "Sown " + GetItemDisplayName(seed);
        soil.transform.position = point;
        soil.transform.localScale = new Vector3(0.58f, 0.035f, 0.58f);
        soil.GetComponent<Collider>().enabled = false;
        soil.GetComponent<Renderer>().material.color = new Color(0.12f, 0.075f, 0.045f);
        GameObject sprout = new GameObject("Growing " + GetItemDisplayName(seed));
        sprout.transform.position = point + Vector3.up * 0.15f;
        CreateCropVisual(sprout.transform, GetCropVisualSeed(seed));
        foreach (Collider collider in sprout.GetComponentsInChildren<Collider>()) collider.enabled = false;
        Renderer[] cropRenderers = sprout.GetComponentsInChildren<Renderer>();
        Color[] originalColors = new Color[cropRenderers.Length];
        for (int i = 0; i < cropRenderers.Length; i++) originalColors[i] = cropRenderers[i].material.color;
        GrowingCrop planted = new GrowingCrop
        {
            SeedType = seed,
            Position = point,
            Root = sprout,
            Soil = soil,
            Renderers = cropRenderers,
            OriginalColors = originalColors,
            IsSaline = seed == FarmItemType.SalineSeeds
        };
        planted.Growth = Mathf.Min(planted.Growth, GetCropGrowthCap(planted));
        growingCrops.Add(planted);
        plantedCropCount++;
        if (cropStartedAt < 0f)
        {
            BeginWeatherSchedule();
        }
        playerLostCrop = false;
        lastGrowthStageNotified = 0;
        inventory[selectedInventorySlot] = FarmItemType.None;
        UpdateHeldItem();
        PlaySfx("sow");
        ShowNotification(GetItemDisplayName(seed) + " sown. Water it in 4 stages to help it grow.");
        return true;
    }

    private GrowingCrop FindCropAtScreenPoint(Vector2 screenPoint)
    {
        if (sceneCamera == null) return null;
        GrowingCrop nearest = null;
        float nearestDistance = Mathf.Max(36f, Screen.height * 0.055f);
        foreach (GrowingCrop crop in growingCrops)
        {
            if (crop == null || crop.Root == null) continue;
            Vector3 screenCrop = sceneCamera.WorldToScreenPoint(crop.Position + Vector3.up * 0.45f);
            if (screenCrop.z <= 0f) continue;
            float distance = Vector2.Distance(screenPoint, new Vector2(screenCrop.x, screenCrop.y));
            if (distance <= nearestDistance)
            {
                nearest = crop;
                nearestDistance = distance;
            }
        }
        return nearest;
    }

    private void TryApplySelectedProtectionAtScreenPoint(Vector2 screenPoint)
    {
        FarmItemType item = inventory[selectedInventorySlot];
        if (!IsFieldSupplyItem(item))
        {
            return;
        }
        if (!TryGetFarmPlotPoint(screenPoint, out Vector3 fieldPoint))
        {
            ShowNotification("Click the soil inside a farm plot to cover that whole field with " + GetItemDisplayName(item) + ".");
            return;
        }
        int plotIndex = GetFarmPlotIndex(fieldPoint);
        if (fieldSupplies[plotIndex].Contains(item))
        {
            ShowNotification("This field already has " + GetItemDisplayName(item) + ".");
            return;
        }

        GameObject visual;
        if (item == FarmItemType.Fence)
        {
            CreatePlotFence(plotIndex);
            visual = fenceVisuals[plotIndex];
            fencedPlots[plotIndex] = true;
        }
        else
        {
            visual = CreateFieldSupplyVisual(plotIndex, item);
        }
        fieldSupplies[plotIndex].Add(item);
        fieldSupplyPlacements.Add(new FieldSupplyPlacement
        {
            Item = item,
            PlotIndex = plotIndex,
            Visual = visual
        });
        foreach (GrowingCrop crop in growingCrops)
        {
            if (GetFarmPlotIndex(crop.Position) == plotIndex) HealCrop(crop, 30f);
        }
        ConsumeSelectedSupply();
        ShowNotification(GetItemDisplayName(item) + " placed across the whole field.");
    }

    private void ConsumeSelectedSupply()
    {
        inventory[selectedInventorySlot] = FarmItemType.None;
        UpdateHeldItem();
    }

    private GameObject CreateFieldSupplyVisual(int plotIndex, FarmItemType item)
    {
        Transform world = transform.Find(GeneratedRootName);
        if (world == null) throw new InvalidOperationException("The generated world is missing while placing field supplies.");
        GameObject visual = new GameObject(GetItemDisplayName(item) + " field supply");
        visual.transform.SetParent(world, false);
        float centerX = plotIndex == 0 ? 24f : 34f;
        float ground = GetTerrainHeight(centerX, 99f);
        visual.transform.localPosition = world.InverseTransformPoint(new Vector3(centerX, ground, 99f));

        switch (item)
        {
            case FarmItemType.Mulch:
                CreateFieldPebbleLayer(visual.transform, "Mulch soil pebble", LoadMaterial("CropSoil"), LoadMaterial("Sand"));
                break;

            case FarmItemType.ShadeNet:
                CreateShadeNetFieldVisual(visual.transform);
                break;

            case FarmItemType.DripIrrigation:
                CreateDripLineFieldVisual(visual.transform);
                break;

            case FarmItemType.Hydrogel:
                CreateHydrogelFieldVisual(visual.transform);
                break;

            case FarmItemType.BioFertilizer:
                CreateFieldPebbleLayer(visual.transform, "Bio fertilizer grain", LoadMaterial("CropLeaf"), LoadMaterial("CropSoil"));
                break;

            default:
                Destroy(visual);
                throw new ArgumentOutOfRangeException(nameof(item), item, "This item cannot be placed as a field supply.");
        }
        DisableColliders(visual);
        return visual;
    }

    private static void CreateFieldPebbleLayer(Transform parent, string shapeName, Material primary, Material secondary)
    {
        for (int row = -5; row <= 5; row++)
        {
            for (int column = -5; column <= 5; column++)
            {
                float pattern = Mathf.Sin((row + 8) * 1.7f + (column + 4) * 2.3f);
                float size = 0.12f + (pattern + 1f) * 0.035f;
                Vector3 position = new Vector3(
                    column * 0.74f + Mathf.Sin(row * 2.1f + column) * 0.12f,
                    0.06f + size * 0.12f,
                    row * 0.74f + Mathf.Cos(column * 1.8f - row) * 0.12f);
                Material material = (row + column) % 3 == 0 ? secondary : primary;
                CreateShape(
                    shapeName,
                    parent,
                    material,
                    PrimitiveType.Sphere,
                    position,
                    new Vector3(size * 1.55f, size * 0.48f, size),
                    new Vector3(0f, (row * 31 + column * 17) % 180, 0f));
            }
        }
    }

    private static void CreateShadeNetFieldVisual(Transform parent)
    {
        Material net = LoadMaterial("PalmLeaf");
        Material weave = LoadMaterial("Dark");
        Material post = LoadMaterial("PalmTrunk");
        for (int line = -9; line <= 9; line++)
        {
            float offset = line * 0.45f;
            CreateProtectionBox(parent, "Shade net weave", net,
                new Vector3(0f, 2.63f, offset), new Vector3(8.1f, 0.018f, 0.025f));
            CreateProtectionBox(parent, "Shade net weave", weave,
                new Vector3(offset, 2.63f, 0f), new Vector3(0.025f, 0.018f, 8.8f));
        }
        for (int sideX = -1; sideX <= 1; sideX += 2)
        {
            for (int sideZ = -1; sideZ <= 1; sideZ += 2)
            {
                CreateProtectionBox(parent, "Shade net support", post,
                    new Vector3(sideX * 3.95f, 1.3f, sideZ * 4.3f), new Vector3(0.11f, 2.6f, 0.11f));
            }
        }
    }

    private static void CreateDripLineFieldVisual(Transform parent)
    {
        Material pipe = LoadMaterial("Dark");
        Material emitter = LoadMaterial("WarmMetal");
        Material water = LoadMaterial("IrrigationWater");
        for (int line = -1; line <= 1; line++)
        {
            CreateProtectionBox(parent, "Drip irrigation pipe", pipe,
                new Vector3(0f, 0.09f, line * 2.4f), new Vector3(7.7f, 0.09f, 0.09f));
            for (int emitterIndex = -4; emitterIndex <= 4; emitterIndex++)
            {
                float x = emitterIndex * 0.85f;
                CreateShape("Drip irrigation emitter", parent, emitter, PrimitiveType.Cylinder,
                    new Vector3(x, 0.13f, line * 2.4f), new Vector3(0.07f, 0.07f, 0.07f));
                CreateShape("Drip irrigation outlet", parent, water, PrimitiveType.Sphere,
                    new Vector3(x, 0.05f, line * 2.4f), new Vector3(0.08f, 0.04f, 0.08f));
            }
        }
    }

    private static void CreateHydrogelFieldVisual(Transform parent)
    {
        Material waterGel = LoadMaterial("IrrigationWater");
        for (int patch = 0; patch < 9; patch++)
        {
            int row = patch / 3;
            int column = patch % 3;
            CreateShape("Hydrogel glossy soil patch", parent, waterGel, PrimitiveType.Sphere,
                new Vector3((column - 1) * 2.35f, 0.035f, (row - 1) * 2.5f),
                new Vector3(1.35f, 0.035f, 0.78f),
                new Vector3(0f, (patch * 37) % 180, 0f));
        }
    }

    private void CreatePlotFence(int plotIndex)
    {
        Transform world = transform.Find(GeneratedRootName);
        if (world == null) return;
        float centerX = plotIndex == 0 ? 24f : 34f;
        float centerZ = 99f;
        float halfWidth = 4.2f;
        float halfDepth = 4.55f;
        GameObject fence = new GameObject(plotIndex == 0 ? "West plot fence" : "East plot fence");
        fence.transform.SetParent(world, false);
        fenceVisuals[plotIndex] = fence;
        Material wood = LoadMaterial("PalmTrunk");
        float ground = GetTerrainHeight(centerX, centerZ);
        for (int sideX = -1; sideX <= 1; sideX += 2)
        {
            for (int sideZ = -1; sideZ <= 1; sideZ += 2)
            {
                CreateProtectionBox(fence.transform, "Fence post", wood,
                    new Vector3(centerX + sideX * halfWidth, ground + 0.65f, centerZ + sideZ * halfDepth),
                    new Vector3(0.16f, 1.3f, 0.16f));
            }
            float x = centerX;
            for (int rail = 0; rail < 3; rail++)
            {
                CreateProtectionBox(fence.transform, "Fence rail", wood,
                    new Vector3(x, ground + 0.28f + rail * 0.38f, centerZ + sideX * halfDepth),
                    new Vector3(halfWidth * 2f, 0.12f, 0.12f));
                CreateProtectionBox(fence.transform, "Fence rail", wood,
                    new Vector3(centerX + sideX * halfWidth, ground + 0.28f + rail * 0.38f, centerZ),
                    new Vector3(0.12f, 0.12f, halfDepth * 2f));
            }
        }
    }

    private static void CreateProtectionBox(Transform parent, string name, Material material, Vector3 position, Vector3 scale)
    {
        GameObject box = CreateBox(name, parent, material, position, scale);
        DisableColliders(box);
    }

    private static void DisableColliders(GameObject root)
    {
        foreach (Collider collider in root.GetComponentsInChildren<Collider>(true))
        {
            collider.enabled = false;
        }
    }

    private void CreateCropVisual(Transform root, FarmItemType seed)
    {
        Color green = new Color(0.24f, 0.62f, 0.18f);
        Color lightGreen = new Color(0.62f, 0.75f, 0.25f);
        Color darkGreen = new Color(0.055f, 0.22f, 0.08f);
        Color earth = new Color(0.34f, 0.21f, 0.14f);

        if (seed == FarmItemType.WheatSeeds)
        {
            Color gold = new Color(0.88f, 0.68f, 0.37f);
            for (int stalk = 0; stalk < 6; stalk++)
            {
                float angle = stalk * 2.4f;
                Vector3 basePoint = new Vector3(Mathf.Cos(angle) * 0.25f, 0.08f, Mathf.Sin(angle) * 0.25f);
                Vector3 headPoint = basePoint + new Vector3(Mathf.Cos(angle) * 0.1f, 1.75f + (stalk % 3) * 0.08f, Mathf.Sin(angle) * 0.1f);
                AddCropSegment(root, "Wheat stalk", basePoint, headPoint, 0.045f, gold);
                for (int row = 0; row < 8; row++)
                {
                    float y = 1.12f + row * 0.085f;
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Vector3 grain = new Vector3(headPoint.x + side * 0.075f, y, headPoint.z);
                        AddCropPart(root, "Wheat grain", PrimitiveType.Sphere, grain, new Vector3(0.12f, 0.095f, 0.09f), gold, new Vector3(0f, 0f, side * -22f));
                    }
                }
            }
            return;
        }

        if (seed == FarmItemType.BarleySeeds)
        {
            AddCropPart(root, "Barley dirt clump", PrimitiveType.Sphere, new Vector3(0f, 0.02f, 0f), new Vector3(1.7f, 0.2f, 1.35f), earth);
            for (int pebble = 0; pebble < 12; pebble++)
            {
                float angle = pebble * 2.4f;
                Vector3 p = new Vector3(Mathf.Cos(angle) * (0.48f + (pebble % 3) * 0.1f), 0.13f, Mathf.Sin(angle) * (0.38f + (pebble % 2) * 0.12f));
                AddCropPart(root, "Barley soil pebble", PrimitiveType.Sphere, p, new Vector3(0.09f, 0.06f, 0.08f), new Color(0.48f, 0.46f, 0.4f));
            }
            for (int stalk = 0; stalk < 7; stalk++)
            {
                float angle = stalk * Mathf.PI * 2f / 7f;
                Vector3 start = new Vector3(Mathf.Cos(angle) * 0.16f, 0.12f, Mathf.Sin(angle) * 0.16f);
                Vector3 top = new Vector3(Mathf.Cos(angle) * 0.34f, 1.62f + (stalk % 2) * 0.08f, Mathf.Sin(angle) * 0.34f);
                AddCropSegment(root, "Barley golden stalk", start, top, 0.04f, new Color(0.77f, 0.6f, 0.29f));
                for (int leaf = 0; leaf < 3; leaf++)
                {
                    float y = 0.25f + leaf * 0.19f;
                    Vector3 a = new Vector3(start.x, y, start.z);
                    Vector3 b = a + new Vector3(Mathf.Cos(angle + leaf) * 0.62f, 0.25f + leaf * 0.04f, Mathf.Sin(angle + leaf) * 0.62f);
                    AddCropSegment(root, "Arching barley leaf", a, b, 0.045f, new Color(0.68f, 0.72f, 0.28f));
                }
                for (int grain = 0; grain < 7; grain++)
                {
                    float y = 1.08f + grain * 0.09f;
                    Vector3 kernel = new Vector3(top.x, y, top.z);
                    AddCropPart(root, "Barley grain", PrimitiveType.Sphere, kernel + Vector3.right * 0.07f, new Vector3(0.1f, 0.12f, 0.095f), new Color(0.91f, 0.69f, 0.32f));
                    AddCropPart(root, "Barley grain", PrimitiveType.Sphere, kernel + Vector3.left * 0.07f, new Vector3(0.1f, 0.12f, 0.095f), new Color(0.91f, 0.69f, 0.32f));
                }
                for (int awn = -2; awn <= 2; awn++)
                {
                    AddCropSegment(root, "Barley awn", top + new Vector3(awn * 0.018f, 0.45f, 0f), top + new Vector3(awn * 0.07f, 0.8f, 0f), 0.012f, new Color(0.83f, 0.65f, 0.36f));
                }
            }
            return;
        }

        if (seed == FarmItemType.CucumberSeeds)
        {
            AddCropPart(root, "Cucumber soil mound", PrimitiveType.Sphere, new Vector3(0f, 0.12f, 0f), new Vector3(1.1f, 0.34f, 0.9f), new Color(0.37f, 0.23f, 0.16f));
            AddCropPart(root, "Cucumber wooden stake", PrimitiveType.Cube, new Vector3(0f, 1.05f, 0f), new Vector3(0.09f, 2.1f, 0.09f), new Color(0.76f, 0.59f, 0.35f));
            Vector3[] vinePoints =
            {
                new Vector3(0f, 0.28f, -0.03f), new Vector3(0.16f, 0.7f, -0.02f), new Vector3(-0.1f, 1.04f, -0.02f),
                new Vector3(0.14f, 1.39f, -0.02f), new Vector3(-0.08f, 1.75f, -0.02f)
            };
            for (int i = 0; i < vinePoints.Length - 1; i++) AddCropSegment(root, "Cucumber climbing vine", vinePoints[i], vinePoints[i + 1], 0.055f, lightGreen);
            for (int leaf = 0; leaf < 6; leaf++)
            {
                float y = 0.55f + leaf * 0.2f;
                float side = leaf % 2 == 0 ? -1f : 1f;
                AddCropPart(root, "Broad cucumber leaf", PrimitiveType.Sphere, new Vector3(side * 0.39f, y, 0.02f), new Vector3(0.48f, 0.09f, 0.34f), new Color(0.49f + (leaf % 2) * 0.06f, 0.72f, 0.25f), new Vector3(0f, 0f, side * 24f));
                AddCropSegment(root, "Cucumber leaf vein", new Vector3(side * 0.1f, y, 0.08f), new Vector3(side * 0.68f, y + 0.05f, 0.08f), 0.016f, new Color(0.64f, 0.74f, 0.34f));
                if (leaf < 3)
                {
                    float fruitSide = leaf == 1 ? 1f : -1f;
                    Vector3 fruitPos = new Vector3(fruitSide * 0.48f, 1.48f - leaf * 0.36f, -0.1f);
                    AddCropPart(root, "Bumpy dark cucumber", PrimitiveType.Capsule, fruitPos, new Vector3(0.2f, 0.42f, 0.18f), darkGreen, new Vector3(0f, 0f, fruitSide * 12f));
                    for (int bump = 0; bump < 7; bump++)
                    {
                        float a = bump * 2.4f;
                        Vector3 bumpPos = fruitPos + new Vector3(Mathf.Cos(a) * 0.1f, (bump % 3 - 1) * 0.18f, Mathf.Sin(a) * 0.08f);
                        AddCropPart(root, "Cucumber skin bump", PrimitiveType.Sphere, bumpPos, Vector3.one * 0.035f, new Color(0.18f, 0.39f, 0.13f));
                    }
                    AddFlower(root, fruitPos + Vector3.down * 0.39f, new Color(1f, 0.78f, 0.17f));
                }
            }
            AddCropPart(root, "Cucumber budding fruit", PrimitiveType.Capsule, new Vector3(0.24f, 0.88f, -0.18f), new Vector3(0.1f, 0.22f, 0.1f), green);
            AddCropSegment(root, "Curly cucumber tendril one", new Vector3(-0.1f, 1.34f, 0f), new Vector3(-0.45f, 1.62f, 0f), 0.025f, lightGreen);
            AddCropSegment(root, "Curly cucumber tendril two", new Vector3(0.13f, 1.67f, 0f), new Vector3(0.52f, 1.91f, 0f), 0.025f, lightGreen);
            AddCropSegment(root, "Cucumber tendril curl one", new Vector3(0.52f, 1.9f, 0f), new Vector3(0.66f, 1.94f, 0f), 0.022f, lightGreen);
            AddCropSegment(root, "Cucumber tendril curl two", new Vector3(0.66f, 1.94f, 0f), new Vector3(0.68f, 1.8f, 0f), 0.022f, lightGreen);
            AddCropSegment(root, "Cucumber tendril curl three", new Vector3(0.68f, 1.8f, 0f), new Vector3(0.55f, 1.82f, 0f), 0.022f, lightGreen);
            return;
        }

        if (seed == FarmItemType.PomegranateSeeds)
        {
            Color bark = new Color(0.24f, 0.25f, 0.25f);
            AddCropSegment(root, "Pomegranate tree trunk", Vector3.up * 0.12f, Vector3.up * 1.25f, 0.12f, bark);
            for (int branch = 0; branch < 6; branch++)
            {
                float angle = branch * Mathf.PI / 3f;
                Vector3 end = new Vector3(Mathf.Cos(angle) * 0.55f, 1.72f + (branch % 2) * 0.12f, Mathf.Sin(angle) * 0.55f);
                AddCropSegment(root, "Pomegranate tree branch", Vector3.up * 0.84f, end, 0.055f, bark);
                AddCropPart(root, "Pomegranate canopy foliage", PrimitiveType.Sphere, end, new Vector3(0.48f, 0.43f, 0.46f), new Color(0.16f, 0.39f, 0.17f));
                if (branch % 2 == 0)
                {
                    AddCropPart(root, "Pomegranate fruit in canopy", PrimitiveType.Sphere, end + new Vector3(-0.12f, -0.08f, 0.12f), Vector3.one * 0.14f, new Color(0.77f, 0.25f, 0.08f));
                }
            }
            for (int thorn = 0; thorn < 12; thorn++)
            {
                float angle = thorn * 2.4f;
                Vector3 at = new Vector3(Mathf.Cos(angle) * 0.55f, 1.6f + (thorn % 3) * 0.12f, Mathf.Sin(angle) * 0.5f);
                AddCropPart(root, "Pomegranate canopy tip", PrimitiveType.Capsule, at, new Vector3(0.07f, 0.12f, 0.07f), new Color(0.24f, 0.42f, 0.18f));
            }
            AddHangingPomegranate(root, new Vector3(-0.42f, 0.98f, -0.1f));
            AddHangingPomegranate(root, new Vector3(0.42f, 1.08f, 0.12f));
            return;
        }

        if (seed == FarmItemType.PotatoSeeds)
        {
            Color potatoGreen = new Color(0.2f, 0.47f, 0.17f);
            for (int branch = 0; branch < 6; branch++)
            {
                float angle = branch * Mathf.PI * 2f / 6f;
                Vector3 basePoint = new Vector3(0f, 0.12f, 0f);
                Vector3 endPoint = new Vector3(Mathf.Cos(angle) * 0.38f, 0.82f + (branch % 2) * 0.12f, Mathf.Sin(angle) * 0.38f);
                AddCropSegment(root, "Potato stem", basePoint, endPoint, 0.045f, potatoGreen);
                AddLeaf(root, Vector3.Lerp(basePoint, endPoint, 0.65f), new Vector3(Mathf.Cos(angle) * 0.32f, 0.13f, Mathf.Sin(angle) * 0.32f), new Color(0.3f, 0.56f, 0.2f));
                AddCropPart(root, "Potato tuber", PrimitiveType.Sphere, new Vector3(Mathf.Cos(angle + 0.5f) * 0.28f, 0.12f, Mathf.Sin(angle + 0.5f) * 0.28f), new Vector3(0.22f, 0.17f, 0.19f), new Color(0.62f, 0.45f, 0.26f));
            }
            return;
        }

        Color tomatoGreen = new Color(0.24f, 0.52f, 0.19f);
        for (int branch = 0; branch < 7; branch++)
        {
            float angle = branch * Mathf.PI * 2f / 7f;
            Vector3 basePoint = new Vector3(0f, 0.15f, 0f);
            Vector3 endPoint = new Vector3(Mathf.Cos(angle) * 0.55f, 1.35f + (branch % 3) * 0.13f, Mathf.Sin(angle) * 0.55f);
            AddCropSegment(root, "Branching tomato stem", basePoint, endPoint, 0.045f, tomatoGreen);
            for (int leaf = 0; leaf < 3; leaf++)
            {
                float t = 0.3f + leaf * 0.22f;
                Vector3 center = Vector3.Lerp(basePoint, endPoint, t);
                float side = leaf % 2 == 0 ? -1f : 1f;
                Color tomatoLeaf = leaf % 2 == 0 ? new Color(0.48f, 0.61f, 0.25f) : new Color(0.27f, 0.49f, 0.2f);
                AddLeaf(root, center, new Vector3(side * 0.38f, 0.12f, 0.04f), tomatoLeaf);
                for (int lobe = -1; lobe <= 1; lobe++)
                    AddCropPart(root, "Jagged mottled tomato leaf lobe", PrimitiveType.Sphere, center + new Vector3(side * 0.38f, lobe * 0.09f, lobe * 0.08f), new Vector3(0.2f, 0.055f, 0.12f), leaf % 2 == 0 ? new Color(0.56f, 0.63f, 0.26f) : new Color(0.34f, 0.52f, 0.21f));
            }
            for (int tomato = 0; tomato < 2; tomato++)
            {
                Vector3 fruit = endPoint + new Vector3((tomato - 0.5f) * 0.2f, -0.25f - tomato * 0.14f, 0.08f);
                AddCropPart(root, "Ripe tomato", PrimitiveType.Sphere, fruit, Vector3.one * (0.2f + tomato * 0.035f), tomato % 2 == 0 ? new Color(0.94f, 0.31f, 0.11f) : new Color(0.79f, 0.15f, 0.07f));
                AddCropPart(root, "Tomato calyx", PrimitiveType.Cylinder, fruit + Vector3.up * 0.13f, new Vector3(0.11f, 0.035f, 0.11f), tomatoGreen);
            }
        }
    }

    private static GameObject AddCropPart(Transform parent, string name, PrimitiveType primitive, Vector3 position, Vector3 scale, Color color, Vector3 euler = default(Vector3))
    {
        GameObject part = GameObject.CreatePrimitive(primitive);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        part.transform.localRotation = Quaternion.Euler(euler);
        part.GetComponent<Renderer>().material.color = color;
        return part;
    }

    private static void AddCropSegment(Transform parent, string name, Vector3 start, Vector3 end, float radius, Color color)
    {
        Vector3 direction = end - start;
        GameObject segment = AddCropPart(parent, name, PrimitiveType.Capsule, (start + end) * 0.5f,
            new Vector3(radius, direction.magnitude * 0.5f + radius, radius), color);
        segment.transform.localRotation = Quaternion.FromToRotation(Vector3.up, direction.normalized);
    }

    private static void AddLeaf(Transform root, Vector3 stem, Vector3 offset, Color color)
    {
        AddCropSegment(root, "Leaf stalk", stem, stem + offset * 0.55f, 0.025f, color);
        Vector3 center = stem + offset;
        AddCropPart(root, "Pointed leaf", PrimitiveType.Sphere, center, new Vector3(0.39f, 0.065f, 0.2f), color,
            new Vector3(0f, Mathf.Atan2(offset.z, offset.x) * Mathf.Rad2Deg, -offset.y * 22f));
        AddCropSegment(root, "Leaf vein", stem + offset * 0.55f, center + offset.normalized * 0.19f, 0.012f, new Color(0.62f, 0.72f, 0.3f));
    }

    private static void AddFlower(Transform root, Vector3 center, Color color)
    {
        for (int petal = 0; petal < 5; petal++)
        {
            float angle = petal * Mathf.PI * 2f / 5f;
            Vector3 offset = new Vector3(Mathf.Cos(angle) * 0.07f, 0f, Mathf.Sin(angle) * 0.07f);
            AddCropPart(root, "Yellow crop blossom", PrimitiveType.Sphere, center + offset, new Vector3(0.07f, 0.04f, 0.05f), color);
        }
    }

    private static void AddHangingPomegranate(Transform root, Vector3 position)
    {
        AddCropSegment(root, "Pomegranate fruit stem", position + Vector3.up * 0.23f, position + Vector3.up * 0.42f, 0.025f, new Color(0.2f, 0.42f, 0.16f));
        AddCropPart(root, "Hanging pomegranate", PrimitiveType.Sphere, position, new Vector3(0.25f, 0.28f, 0.24f), new Color(0.72f, 0.16f, 0.2f));
        AddCropPart(root, "Green shoulder on pomegranate", PrimitiveType.Sphere, position + new Vector3(0f, 0.12f, -0.08f), new Vector3(0.17f, 0.12f, 0.16f), new Color(0.3f, 0.48f, 0.18f));
        AddCropPart(root, "Pomegranate crown", PrimitiveType.Cylinder, position + Vector3.up * 0.25f, new Vector3(0.11f, 0.035f, 0.11f), new Color(0.25f, 0.42f, 0.18f));
    }

    private void SprinkleWater()
    {
        if (Time.time < nextWaterDropTime) return;
        nextWaterDropTime = Time.time + 0.12f;
        if (pumpBroken && !pumpRepaired)
        {
            ShowNotification("The pump is broken. Repair it before watering.");
            return;
        }
        if (waterLitres <= 0f)
        {
            ShowNotification("Water finished! Go to Well to refill");
            return;
        }
        if (Time.time >= nextWaterSfxTime)
        {
            nextWaterSfxTime = Time.time + 0.26f;
            PlaySfx("water");
        }
        Ray ray = new Ray(sceneCamera.transform.position, sceneCamera.transform.forward);
        float closest = 7f;
        GrowingCrop target = null;
        foreach (GrowingCrop crop in growingCrops)
        {
            Vector3 offset = crop.Position - ray.origin;
            float along = Vector3.Dot(offset, ray.direction);
            if (along > 0f && along < closest && Vector3.Distance(ray.GetPoint(along), crop.Position) < 0.8f)
            {
                closest = along;
                target = crop;
            }
        }
        Vector3 spout = heldItem != null && heldItem.activeSelf
            ? heldItem.transform.TransformPoint(new Vector3(0.25f, 0.03f, 0f))
            : farmer.Root.position + Vector3.up * 1.15f + farmer.Root.forward * 0.35f;
        Vector3 sprayEnd = ray.GetPoint(target == null ? 3.2f : closest);
        for (int grain = 0; grain < 5; grain++)
        {
            float t = (grain + 1f) / 6f;
            GameObject drop = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            drop.name = "Fine water spray grain";
            drop.transform.position = Vector3.Lerp(spout, sprayEnd, t) + UnityEngine.Random.insideUnitSphere * 0.035f;
            drop.transform.localScale = Vector3.one * UnityEngine.Random.Range(0.018f, 0.034f);
            drop.GetComponent<Collider>().enabled = false;
            drop.GetComponent<Renderer>().material.color = new Color(0.24f, 0.7f, 0.95f);
            Destroy(drop, 0.16f);
        }
        if (target != null)
        {
            targetCameraZoom = 0.78f;
            FocusObjectiveCamera(target.Position, 1.4f);
            if (activeEvent == WeatherEvent.SaltyWater && !target.IsSaline)
            {
                if (Time.time >= target.NextWaterChargeAt)
                {
                    target.NextWaterChargeAt = Time.time + WaterChargeCooldown;
                    waterLitres = Mathf.Max(0f, waterLitres - WaterPerWatering);
                    ShowNotification("Salty water burns ordinary crop roots. Plant Saline Seeds instead.");
                }
                LoseCrop(target);
                return;
            }
            float gain = 0.055f;
            if (target.Growth < 1f)
            {
                if (Time.time >= target.NextWaterChargeAt)
                {
                    target.NextWaterChargeAt = Time.time + WaterChargeCooldown;
                    waterLitres = Mathf.Max(0f, waterLitres - WaterPerWatering);
                    hasWateredAnyCrop = true;
                    ShowNotification($"Water used: -{WaterPerWatering:0}L   Water left: {Mathf.RoundToInt(waterLitres):N0}L / {Mathf.RoundToInt(WaterCapacityLitres):N0}L");
                }
                GrowCrop(target, gain);
                if (target.Growth >= 1f)
                {
                    ShowNotification("Crop mature! Press E to harvest.");
                }
            }
        }
    }

    private bool TryHarvestNearestCrop()
    {
        GrowingCrop nearest = FindNearestMatureCrop();
        return nearest != null && HarvestCrop(nearest);
    }

    private GrowingCrop FindNearestMatureCrop()
    {
        GrowingCrop nearest = null;
        float distance = 2.7f;
        foreach (GrowingCrop crop in growingCrops)
        {
            float candidate = Vector3.Distance(farmer.Root.position, crop.Position);
            if (crop.Growth >= 1f && candidate < distance)
            {
                nearest = crop;
                distance = candidate;
            }
        }
        return nearest;
    }

    private bool TryHarvestAtScreenPoint(Vector2 screenPoint)
    {
        Ray ray = sceneCamera.ScreenPointToRay(screenPoint);
        GrowingCrop nearest = null;
        float distance = 3.2f;
        foreach (GrowingCrop crop in growingCrops)
        {
            float along = Vector3.Dot(crop.Position - ray.origin, ray.direction);
            if (crop.Growth >= 1f && along > 0f && along < distance && Vector3.Distance(ray.GetPoint(along), crop.Position) < 0.8f)
            { nearest = crop; distance = along; }
        }
        return nearest != null && HarvestCrop(nearest);
    }

    private bool HarvestCrop(GrowingCrop crop)
    {
        int slot = Array.IndexOf(inventory, FarmItemType.None);
        if (slot < 0) { ShowNotification("MAX INVENTORY"); return true; }
        inventory[slot] = GetCropItem(crop.SeedType);
        harvestedCropCount++;
        targetCameraZoom = 0.78f;
        FocusObjectiveCamera(crop.Position, 2.2f);
        Destroy(crop.Root);
        Destroy(crop.Soil);
        growingCrops.Remove(crop);
        ShowNotification(GetItemDisplayName(inventory[slot]) + " added to your inventory.");
        PlaySfx("harvest");
        if (!playerWon)
        {
            playerWon = true;
            familyFoodKg = 180f;
            chiefBannerText = ChiefAfterWinLines[0];
            chiefBannerUntil = Time.time + 7f;
            PlaySfx("win");
        }
        return true;
    }

    private static FarmItemType GetCropItem(FarmItemType seed)
    {
        switch (seed)
        {
            case FarmItemType.WheatSeeds: return FarmItemType.WheatCrop;
            case FarmItemType.BarleySeeds: return FarmItemType.BarleyCrop;
            case FarmItemType.SalineSeeds: return FarmItemType.BarleyCrop;
            case FarmItemType.TomatoSeeds: return FarmItemType.TomatoCrop;
            case FarmItemType.CucumberSeeds: return FarmItemType.CucumberCrop;
            case FarmItemType.PotatoSeeds: return FarmItemType.PotatoCrop;
            default: return FarmItemType.PomegranateCrop;
        }
    }

    private bool IsSelected(FarmItemType item) { return inventory[selectedInventorySlot] == item; }
    private bool IsPointerOverHud(Vector2 p)
    {
        float hotbarWidth = HotbarSlotWidth() * 5f + HotbarGap * 4f;
        float hotbarLeft = HotbarStartX(hotbarWidth);
        // Input.mousePosition uses bottom-left origin, so the hotbar band is near y = 0.
        bool overHotbar = p.x >= hotbarLeft - 10f && p.x <= hotbarLeft + hotbarWidth + 10f
            && p.y <= HotbarButtonHeight + 26f;
        bool overSeedInfo = p.x >= Screen.width - 124f
            && Mathf.Abs(p.y - Screen.height * 0.5f) <= 32f;
        bool overMeters = p.x >= Screen.width - 310f && p.y >= Screen.height - 158f;
        return overHotbar || overSeedInfo || overMeters;
    }

    private bool IsMobileHudPoint(Vector2 p)
    {
        bool overMovePad = p.x < Screen.width * 0.25f && p.y < 170f;
        bool overActionButtons = p.x > Screen.width - 160f && p.y < 205f;
        return overMovePad || overActionButtons;
    }

    private void UpdateOnFoot(float deltaTime)
    {
        float forwardInput = (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) || mobileMoveInput.y > 0.2f ? 1f : 0f)
            - (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) || mobileMoveInput.y < -0.2f ? 1f : 0f);
        float sideInput = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) || mobileMoveInput.x > 0.2f ? 1f : 0f)
            - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) || mobileMoveInput.x < -0.2f ? 1f : 0f);

        // Keep the movement reference fixed while the same keys are held so the camera can
        // swing behind the travel direction without the character curving into a circle.
        bool trackCameraLive = firstPersonView || lookDragging;
        if (trackCameraLive || forwardInput != onFootInputForward || sideInput != onFootInputSide)
        {
            onFootInputReferenceYaw = cameraYaw;
            onFootInputForward = forwardInput;
            onFootInputSide = sideInput;
        }

        Quaternion inputFrame = Quaternion.Euler(0f, onFootInputReferenceYaw, 0f);
        Vector3 forward = inputFrame * Vector3.forward;
        Vector3 right = inputFrame * Vector3.right;
        Vector3 movement = forward * forwardInput + right * sideInput;
        if (movement.sqrMagnitude > 1f)
        {
            movement.Normalize();
        }

        if (plantedCropCount > 0
            && movement.sqrMagnitude > 0.001f
            && !insideHome
            && GetObjectiveMarkerTarget(out Vector3 guidanceTarget))
        {
            Vector3 directionToObjective = guidanceTarget - farmer.Root.position;
            directionToObjective.y = 0f;
            float distanceToObjective = directionToObjective.magnitude;
            if (distanceToObjective > 5.5f)
            {
                directionToObjective /= distanceToObjective;
                float movementTowardObjective = Vector3.Dot(movement, directionToObjective);
                if (movementTowardObjective < 0.15f)
                {
                    Vector3 sidewaysMovement = movement - directionToObjective * movementTowardObjective;
                    movement = (sidewaysMovement * 0.65f + directionToObjective * 0.9f).normalized;
                    if (Time.time >= nextObjectiveNudgeTime)
                    {
                        ShowNotification("Follow the objective marker to continue.");
                        nextObjectiveNudgeTime = Time.time + 4f;
                    }
                }
            }
        }

        if (movement.sqrMagnitude > 0.001f)
        {
            farmer.Root.rotation = Quaternion.LookRotation(movement, Vector3.up);
        }

        bool sprinting = forwardInput > 0f
            && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
        float moveSpeed = sprinting ? 6.4f : 4f;
        farmerController.Move(movement * moveSpeed * deltaTime + Vector3.down * 2f * deltaTime);
        if (insideHome)
        {
            Vector3 constrainedPosition = farmer.Root.position;
            constrainedPosition.x = Mathf.Clamp(constrainedPosition.x, HomeX - 3.8f, HomeX + 3.8f);
            constrainedPosition.z = Mathf.Clamp(constrainedPosition.z, HomeZ - 3.1f, HomeZ + 3.1f);
            if ((constrainedPosition - farmer.Root.position).sqrMagnitude > 0.0001f)
            {
                farmerController.enabled = false;
                farmer.Root.position = constrainedPosition;
                farmerController.enabled = true;
            }
        }

        Vector3 position = farmer.Root.position;
        foundPlot |= Vector2.Distance(new Vector2(position.x, position.z), new Vector2(24f, 99f)) < 12f
            || Vector2.Distance(new Vector2(position.x, position.z), new Vector2(34f, 99f)) < 12f;
        float stride = 0f;
        if (movement.sqrMagnitude > 0.001f)
        {
            farmerGaitPhase += deltaTime * (sprinting ? 12f : 8.5f);
            stride = Mathf.Sin(farmerGaitPhase) * (sprinting ? 36f : 27f);
        }
        if (farmerImportedModel != null)
        {
            float visualBob = movement.sqrMagnitude > 0.001f
                ? Mathf.Abs(Mathf.Sin(farmerGaitPhase)) * (sprinting ? 0.045f : 0.028f)
                : Mathf.Sin(Time.time * 1.6f) * 0.006f;
            farmerImportedModel.localPosition = farmerImportedBasePosition + Vector3.up * visualBob;
            if (farmer.ImportedLeftLeg != null)
            {
                float swing = movement.sqrMagnitude > 0.001f ? Mathf.Sin(farmerGaitPhase) * (sprinting ? 30f : 22f) : 0f;
                farmer.ImportedLeftLeg.localRotation = farmer.ImportedLeftLegRest * Quaternion.Euler(swing, 0f, 0f);
                farmer.ImportedRightLeg.localRotation = farmer.ImportedRightLegRest * Quaternion.Euler(-swing, 0f, 0f);
                if (farmer.ImportedLeftArm != null)
                {
                    farmer.ImportedLeftArm.localRotation = farmer.ImportedLeftArmRest * Quaternion.Euler(-swing * 0.7f, 0f, 0f);
                }
                if (farmer.ImportedRightArm != null)
                {
                    farmer.ImportedRightArm.localRotation = farmer.ImportedRightArmRest * Quaternion.Euler(swing * 0.7f, 0f, 0f);
                }
            }
        }
        farmer.LeftLeg.localRotation = Quaternion.Euler(stride, 0f, 0f);
        farmer.RightLeg.localRotation = Quaternion.Euler(-stride, 0f, 0f);
        farmer.LeftArm.localRotation = Quaternion.Euler(-stride * 0.72f, 0f, 0f);
        if (heldItem == null || !heldItem.activeSelf)
        {
            farmer.RightArm.localRotation = Quaternion.Euler(stride * 0.72f, 0f, 0f);
        }
    }

    private void UpdateVehicleTransition(float deltaTime)
    {
        vehicleModeTimer += deltaTime;
        float progress = Mathf.Clamp01(vehicleModeTimer / 0.5f);

        switch (vehicleMode)
        {
            case VehicleMode.OpeningDriverDoor:
                SetDriverDoorAngle(progress * -68f);
                if (progress >= 1f)
                {
                    PlaceFarmerBesideVehicle();
                    vehicleMode = VehicleMode.SteppingOut;
                    vehicleModeTimer = 0f;
                }
                break;
            case VehicleMode.SteppingOut:
                farmer.Root.rotation = vehicle.rotation;
                farmerController.Move(-vehicle.right * 2f * deltaTime + Vector3.down * 2f * deltaTime);
                if (vehicleModeTimer >= 0.55f)
                {
                    vehicleMode = VehicleMode.ClosingDriverDoor;
                    vehicleModeTimer = 0f;
                }
                break;
            case VehicleMode.ClosingDriverDoor:
                SetDriverDoorAngle(Mathf.Lerp(-68f, 0f, progress));
                if (progress >= 1f)
                {
                    vehicleMode = VehicleMode.OnFoot;
                    vehicleModeTimer = 0f;
                    if (!hasExitedCar)
                    {
                        hasExitedCar = true;
                        tutorialOpen = true;
                        tutorialStep = 0;
                        ShowChiefBanner("Hmph! The Souq is up the road. Follow the golden marker and pick your seeds.", 6f);
                    }
                }
                break;
            case VehicleMode.OpeningForEntry:
                SetDriverDoorAngle(progress * -68f);
                if (progress >= 1f)
                {
                    vehicleMode = VehicleMode.SteppingIn;
                    vehicleModeTimer = 0f;
                }
                break;
            case VehicleMode.SteppingIn:
                farmerController.Move(vehicle.right * 2f * deltaTime + Vector3.down * 2f * deltaTime);
                if (vehicleModeTimer >= 0.55f)
                {
                    farmer.Root.gameObject.SetActive(false);
                    UpdateHeldItem();
                    vehicleMode = VehicleMode.ClosingAfterEntry;
                    vehicleModeTimer = 0f;
                }
                break;
            case VehicleMode.ClosingAfterEntry:
                SetDriverDoorAngle(Mathf.Lerp(-68f, 0f, progress));
                if (progress >= 1f)
                {
                    vehicleMode = VehicleMode.Driving;
                    vehicleModeTimer = 0f;
                }
                break;
        }
    }

    private void PlaceFarmerBesideVehicle()
    {
        farmer.Root.gameObject.SetActive(true);
        farmerController.enabled = false;
        Vector3 exitPosition = vehicle.TransformPoint(new Vector3(-1.62f, 0f, 0.1f));
        exitPosition.y = GetTerrainHeight(exitPosition.x, exitPosition.z) + 0.03f;
        farmer.Root.position = exitPosition;
        farmer.Root.rotation = vehicle.rotation;
        farmerController.enabled = true;
        UpdateHeldItem();
    }

    private void SetDriverDoorAngle(float angle)
    {
        if (driverDoorPivot != null)
        {
            driverDoorPivot.localRotation = Quaternion.Euler(0f, angle, 0f);
        }
    }

    private bool IsFarmerNearVehicle()
    {
        if (farmer == null || farmer.Root == null || vehicle == null)
        {
            return false;
        }

        Vector3 offset = farmer.Root.position - vehicle.position;
        offset.y = 0f;
        return offset.sqrMagnitude <= 3.2f * 3.2f;
    }

    private int FindNearestPickup()
    {
        int nearest = -1;
        float nearestDistance = 2.4f * 2.4f;
        Vector3 playerPosition = farmer.Root.position;
        foreach (FarmPickup pickup in farmPickups)
        {
            Vector3 offset = pickup.Position - playerPosition;
            offset.y = 0f;
            float distance = offset.sqrMagnitude;
            if (distance <= nearestDistance)
            {
                nearestDistance = distance;
                nearest = farmPickups.IndexOf(pickup);
            }
        }

        return nearest;
    }

    private int FindNearestVillageInteraction()
    {
        int nearest = -1;
        float nearestDistance = 4f * 4f;
        Vector3 playerPosition = farmer.Root.position;
        for (int i = 0; i < villageInteractions.Count; i++)
        {
            Vector3 offset = villageInteractions[i].Position - playerPosition;
            offset.y = 0f;
            float distance = offset.sqrMagnitude;
            if (distance <= nearestDistance)
            {
                nearestDistance = distance;
                nearest = i;
            }
        }

        return nearest;
    }

    private bool IsNearWell()
    {
        if (farmer == null || farmer.Root == null)
        {
            return false;
        }

        Vector3 well = new Vector3(-30f, farmer.Root.position.y, 94f);
        Vector3 offset = farmer.Root.position - well;
        return offset.sqrMagnitude <= 5.2f * 5.2f;
    }

    private void InteractWithVillage(int interactionIndex)
    {
        if (interactionIndex < 0 || interactionIndex >= villageInteractions.Count)
        {
            return;
        }

        VillageInteraction interaction = villageInteractions[interactionIndex];
        if (interaction.IsTailor)
        {
            tailorOpen = true;
            PlaySfx("click");
            return;
        }

        if (interaction.IsCashier)
        {
            if (!HasCollectedSeedPacket())
            {
                ShowNotification("Pick a seed at the Souq stall first.");
                return;
            }
            souqCashierDone = true;
            PlaySfx("collect");
            ShowNotification("Basket confirmed. Head back to the farm and plant your seeds.");
            return;
        }

        if (interaction.Door != null)
        {
            interaction.IsOpen = !interaction.IsOpen;
            interaction.Door.SetActive(!interaction.IsOpen);
            ShowNotification(interaction.IsOpen ? interaction.Message : interaction.CloseMessage);
            return;
        }

        if (interaction.MovingPart != null)
        {
            interaction.IsOpen = !interaction.IsOpen;
            interaction.MovingPart.localPosition = interaction.IsOpen
                ? interaction.AlternatePosition
                : interaction.DefaultPosition;
            ShowNotification(interaction.IsOpen ? interaction.Message : interaction.CloseMessage);
            return;
        }

        ShowNotification(interaction.Message);
    }



    private int FindPickupAtScreenPoint(Vector2 screenPoint)
    {
        Ray ray = sceneCamera.ScreenPointToRay(screenPoint);
        int nearest = -1;
        float nearestAlong = 40f;
        for (int i = 0; i < farmPickups.Count; i++)
        {
            Vector3 offset = farmPickups[i].Position - ray.origin;
            float along = Vector3.Dot(offset, ray.direction);
            if (along > 0f && along < nearestAlong && Vector3.Distance(ray.GetPoint(along), farmPickups[i].Position + Vector3.up * 0.8f) < 1.7f)
            {
                nearest = i;
                nearestAlong = along;
            }
        }
        return nearest;
    }



    private void CollectPickup(int pickupIndex)
    {
        if (pickupIndex < 0 || pickupIndex >= farmPickups.Count)
        {
            return;
        }

        FarmPickup pickup = farmPickups[pickupIndex];
        bool inBasket = pickup.Taken && Array.IndexOf(inventory, pickup.Type) >= 0;
        if (inBasket)
        {
            int takenSlot = Array.IndexOf(inventory, pickup.Type);
            inventory[takenSlot] = FarmItemType.None;
            pickup.Taken = false;
            if (pickup.Root != null) pickup.Root.SetActive(true);
            UpdateCropInfoSelection();
            UpdateHeldItem();
            PlaySfx("collect");
            ShowNotification("Put back " + pickup.DisplayName + ".");
            return;
        }

        int emptySlot = Array.IndexOf(inventory, FarmItemType.None);
        if (emptySlot < 0)
        {
            ShowNotification("MAX INVENTORY");
            return;
        }

        inventory[emptySlot] = pickup.Type;
        pickup.Taken = true;
        selectedInventorySlot = emptySlot < 5 ? emptySlot : selectedInventorySlot;
        if (IsSeedItem(pickup.Type))
        {
            cropInfoType = pickup.Type;
        }
        UpdateCropInfoSelection();
        if (!cropInfoAvailable && HasCollectedSeedPacket() && HasCollected(FarmItemType.WateringCan))
        {
            cropInfoAvailable = true;
            cropInfoOpen = true;
        }
        UpdateHeldItem();
        PlaySfx("collect");
        string tooltip;
        if (ItemTooltips.TryGetValue(pickup.Type, out tooltip))
        {
            ShowNotification($"Collected {pickup.DisplayName} - {tooltip}.");
        }
        else
        {
            ShowNotification($"Collected {pickup.DisplayName}.");
        }
    }

    private bool HasCollected(FarmItemType item)
    {
        return Array.IndexOf(inventory, item) >= 0;
    }

    private bool HasCollectedSeedPacket()
    {
        for (int i = 0; i < inventory.Length; i++)
        {
            if (IsSeedItem(inventory[i]))
            {
                return true;
            }
        }

        return false;
    }

    private void UpdateObjectiveProgress()
    {
        if (foundPlot && !plotObjectiveCompleted)
        {
            plotObjectiveCompleted = true;
        }

        if (plotObjectiveCompleted
            && !suppliesObjectiveCompleted
            && HasCollectedSeedPacket()
            && HasCollected(FarmItemType.WateringCan))
        {
            suppliesObjectiveCompleted = true;
        }

        int currentStage = GetObjectiveStage();
        if (currentStage > lastObjectiveStage)
        {
            ShowObjectiveCompletion("Objective: " + GetObjectiveName(lastObjectiveStage));
            lastObjectiveStage = currentStage;
        }
    }

    private int GetObjectiveStage()
    {
        if (!hasExitedCar) return 0;
        if (!foundPlot) return 1;
        if (!suppliesObjectiveCompleted) return 2;
        if (growingCrops.Count == 0 && !playerWon) return 3;
        if (!event1Done) return 4;
        if (!event2Done) return 5;
        return playerWon ? 7 : 6;
    }

    private static string GetObjectiveName(int stage)
    {
        switch (stage)
        {
            case 0: return "Get out of the car";
            case 1: return "Find the farm plot";
            case 2: return "Collect seed + can";
            case 3: return "Plant seeds";
            case 4: return "Survive Event 1";
            case 5: return "Survive Event 2";
            case 6: return "Harvest and feed your family";
            default: return "Family fed";
        }
    }

    private void ShowObjectiveCompletion(string completedObjective)
    {
        objectiveCompletionText = completedObjective;
        objectiveCompletionUntil = Time.time + ObjectiveCompletionDuration;
    }

    private static bool IsSeedItem(FarmItemType item)
    {
        return item == FarmItemType.PotatoSeeds
            || item == FarmItemType.SalineSeeds
            || (item >= FarmItemType.WheatSeeds && item <= FarmItemType.PomegranateSeeds);
    }

    private static bool IsFieldSupplyItem(FarmItemType item)
    {
        return item == FarmItemType.DripIrrigation
            || item == FarmItemType.Mulch
            || item == FarmItemType.Hydrogel
            || item == FarmItemType.ShadeNet
            || item == FarmItemType.BioFertilizer
            || item == FarmItemType.Fence;
    }

    private static FarmItemType GetCropVisualSeed(FarmItemType seed)
    {
        return seed == FarmItemType.SalineSeeds ? FarmItemType.BarleySeeds : seed;
    }

    private static string GetCropDisplayName(FarmItemType seed)
    {
        if (seed == FarmItemType.SalineSeeds) return "Saline barley";
        string name = GetItemDisplayName(seed);
        return name.EndsWith(" Seeds") ? name.Substring(0, name.Length - " Seeds".Length) : name;
    }

    private void UpdateCropInfoSelection()
    {
        FarmItemType selectedItem = inventory[selectedInventorySlot];
        if (IsSeedItem(selectedItem))
        {
            cropInfoType = selectedItem;
        }
    }

    private void UpdateFarmerVisibility()
    {
        if (farmerRenderers == null)
        {
            return;
        }

        foreach (Renderer renderer in farmerRenderers)
        {
            if (renderer != null)
            {
                renderer.enabled = !firstPersonView;
            }
        }
    }

    private void ShowNotification(string message)
    {
        if (notificationIsCropLoss && Time.time < notificationUntil)
        {
            return;
        }
        notification = message;
        notificationIsCropLoss = false;
        notificationUntil = Time.time + 2.5f;
    }

    private void ShowCropLossNotification(string message)
    {
        if (notificationIsCropLoss && Time.time < notificationUntil)
        {
            cropLossNotifications.Enqueue(message);
            return;
        }
        notification = message;
        notificationIsCropLoss = true;
        notificationUntil = Time.time + 3.5f;
    }

    private void UpdateCropLossNotifications()
    {
        if (Time.time < notificationUntil) return;
        if (cropLossNotifications.Count > 0)
        {
            ShowCropLossNotification(cropLossNotifications.Dequeue());
        }
        else
        {
            notification = null;
            notificationIsCropLoss = false;
        }
    }

    private float CurrentHour24()
    {
        return DayStartHour + gameplayElapsedSeconds / GameHourDuration;
    }

    private static bool IsBadEvent(WeatherEvent weatherEvent)
    {
        return weatherEvent == WeatherEvent.Heatwave
            || weatherEvent == WeatherEvent.Sandstorm
            || weatherEvent == WeatherEvent.Goat
            || weatherEvent == WeatherEvent.PumpBroke
            || weatherEvent == WeatherEvent.SaltyWater;
    }

    private static string GetEventProtectionHint(WeatherEvent weatherEvent)
    {
        switch (weatherEvent)
        {
            case WeatherEvent.Heatwave: return "Shade Net or Mulch protects the whole field. 25 seconds to prepare; damage starts in the last 5.";
            case WeatherEvent.Sandstorm: return "Mulch protects the whole field; drip lines remain blocked. Damage starts in the last 5 seconds.";
            case WeatherEvent.Rain: return "Free water and a healthier crop. Nothing to protect.";
            case WeatherEvent.MorningDew: return "Cool dew gives one growth stage for free.";
            case WeatherEvent.Goat: return "Fence the field. The goat approaches slowly and enters only in the final 5 seconds.";
            case WeatherEvent.PumpBroke: return "Repair the pump. Crops take damage only in the final 5 seconds.";
            case WeatherEvent.SaltyWater: return "Choose Saline Seeds when planting. Crop damage starts only in the final 5 seconds.";
            default: return string.Empty;
        }
    }

    private static string GetEventDisplayName(WeatherEvent weatherEvent)
    {
        switch (weatherEvent)
        {
            case WeatherEvent.Heatwave: return "HEATWAVE";
            case WeatherEvent.Sandstorm: return "SANDSTORM";
            case WeatherEvent.Rain: return "RAIN";
            case WeatherEvent.MorningDew: return "MORNING DEW";
            case WeatherEvent.Goat: return "GOAT EATS CROP";
            case WeatherEvent.PumpBroke: return "PUMP BROKE / DROUGHT";
            case WeatherEvent.SaltyWater: return "SALTY WATER";
            default: return string.Empty;
        }
    }

    private static string GetEventFxName(WeatherEvent weatherEvent)
    {
        switch (weatherEvent)
        {
            case WeatherEvent.Heatwave: return "heatwave";
            case WeatherEvent.Sandstorm: return "sandstorm";
            case WeatherEvent.Rain: return "rain";
            case WeatherEvent.MorningDew: return "dew";
            case WeatherEvent.Goat: return "goat";
            case WeatherEvent.PumpBroke: return "pump";
            case WeatherEvent.SaltyWater: return "salty";
            default: return string.Empty;
        }
    }

    private string GetChiefPreEventLine(WeatherEvent weatherEvent)
    {
        switch (weatherEvent)
        {
            case WeatherEvent.None:
                return "Hmph! You can't even grow one plant. Look at the sky, something is coming... you should have put up shade.";
            case WeatherEvent.Rain:
                return "Hmph! You got lucky today. Don't get too happy, it won't happen again.";
            case WeatherEvent.MorningDew:
                return "Hmph! You think the sky is being kind? Don't get used to it. The cool morning is the only break you get.";
            case WeatherEvent.Goat:
                return fencedPlots[0] || fencedPlots[1]
                    ? "Hmph! A goat still came sniffing around. At least a fenced plot is safe."
                    : "Are you serious? You farmed without a fence, of course the goat came.";
            case WeatherEvent.PumpBroke:
                return "I told you to check the pump!... Fine, I already called the mechanic.";
            case WeatherEvent.SaltyWater:
                return "Hmph! You pumped water without tasting it? Of course the well turned salty.";
            default:
                return "Hmph! Something is coming. Try not to lose everything before dinner.";
        }
    }

    private void BeginWeatherSchedule()
    {
        cropStartedAt = Time.time;
        float remaining = Mathf.Max(0f, GameDayDuration - gameplayElapsedSeconds);
        event1StartsAt = Time.time + Mathf.Min(Event1Delay, Mathf.Max(2f, remaining - 5.5f * GameHourDuration));
        event2StartsAt = -1f;
        event1Done = false;
        event2Done = false;
        eventWarningShown = false;
        eventChiefLineShown = false;
        event2ChiefLineShown = false;
        plannedEvent2 = WeatherEvent.None;
    }

    private void UpdateWeatherEvents(float deltaTime)
    {
        if (activeEvent != WeatherEvent.None)
        {
            if (gameplayElapsedSeconds >= GameDayDuration)
            {
                EndWeatherEvent();
                return;
            }
            UpdateActiveEvent(deltaTime);
            if (chiefEventPlaced && Time.time >= chiefReturnAt)
            {
                RestoreChief();
            }
            return;
        }

        if (event1Done && !event2Done && event2StartsAt < 0f)
        {
            float remaining = Mathf.Max(0f, GameDayDuration - gameplayElapsedSeconds);
            event2StartsAt = Time.time + Mathf.Min(Event2Delay, Mathf.Max(1f, remaining - 2.2f * GameHourDuration));
            plannedEvent2 = PickRandomEvent2();
            event2ChiefLineShown = false;
        }

        if (!event1Done && event1StartsAt > 0f)
        {
            if (!eventWarningShown && event1StartsAt - Time.time <= EventWarningLeadTime)
            {
                eventWarningShown = true;
                ShowWarning(Event1WarningText, ChiefPreEventLeadTime + 1.5f);
                PlaySfx("warning");
            }
            if (!eventChiefLineShown && event1StartsAt - Time.time <= ChiefPreEventLeadTime)
            {
                eventChiefLineShown = true;
                ShowChiefBanner(GetChiefPreEventLine(WeatherEvent.None), 6f);
                PlaceChiefForEvent();
                chiefReturnAt = Mathf.Max(event1StartsAt + 6f, Time.time + 5f);
            }
            if (Time.time >= event1StartsAt)
            {
                WeatherEvent chosen = UnityEngine.Random.value < 0.5f ? WeatherEvent.Heatwave : WeatherEvent.Sandstorm;
                StartWeatherEvent(chosen, 1);
            }
        }
        else if (!event2Done && event2StartsAt > 0f)
        {
            if (plannedEvent2 == WeatherEvent.None)
            {
                plannedEvent2 = PickRandomEvent2();
            }
            if (!event2ChiefLineShown && event2StartsAt - Time.time <= ChiefPreEventLeadTime)
            {
                event2ChiefLineShown = true;
                chiefBannerText = GetChiefPreEventLine(plannedEvent2);
                chiefBannerUntil = Mathf.Max(Time.time + 5.5f, event2StartsAt + 5.5f);
                PlaceChiefForEvent();
                chiefReturnAt = Mathf.Max(event2StartsAt + 6f, Time.time + 5f);
            }
            if (Time.time >= event2StartsAt)
            {
                StartWeatherEvent(plannedEvent2, 2);
            }
        }
    }

    private static WeatherEvent PickRandomEvent2()
    {
        int roll = UnityEngine.Random.Range(0, 5);
        return roll == 0 ? WeatherEvent.Rain
            : roll == 1 ? WeatherEvent.MorningDew
            : roll == 2 ? WeatherEvent.Goat
            : roll == 3 ? WeatherEvent.PumpBroke
            : WeatherEvent.SaltyWater;
    }

    private void StartWeatherEvent(WeatherEvent weatherEvent, int eventNumber)
    {
        activeEvent = weatherEvent;
        lastEvent = weatherEvent;
        activeEventNumber = eventNumber;
        weatherEventsExperienced.Add(GetEventDisplayName(weatherEvent));
        eventStartsAt = Time.time;
        eventEndsAt = Time.time + EventDuration;
        droughtAtmosphereTarget = weatherEvent == WeatherEvent.PumpBroke ? 1f : 0f;
        saltyWaterAtmosphereTarget = weatherEvent == WeatherEvent.SaltyWater ? 1f : 0f;
        if (weatherEvent == WeatherEvent.SaltyWater)
        {
            saltyWaterFloodProgress = 0f;
        }
        rainAtmosphereTarget = weatherEvent == WeatherEvent.Rain ? 1f : 0f;
        morningDewAtmosphereTarget = weatherEvent == WeatherEvent.MorningDew ? 1f : 0f;
        eventTickTimer = 0f;
        eventBannerTitle = GetEventDisplayName(weatherEvent);
        eventWarningShown = true;
        eventChiefLineShown = true;
        warningUntil = 0f;
        ShowWarning(null, 0f);
        chiefBannerText = GetChiefPreEventLine(weatherEvent);
        chiefBannerUntil = Time.time + 6f;
        if (eventNumber == 2)
        {
            PlaceChiefForEvent();
            chiefReturnAt = Time.time + 6f;
        }

        pumpBroken = weatherEvent == WeatherEvent.PumpBroke;
        pumpRepaired = false;
        eventGoatBitten = false;
        eventGoatTimer = -1f;
        if (weatherEvent == WeatherEvent.Goat)
        {
            SpawnEventGoat();
            eventGoatTimer = 0f;
        }
        if (weatherEvent == WeatherEvent.Rain)
        {
            waterLitres = WaterCapacityLitres;
            foreach (GrowingCrop crop in growingCrops)
            {
                if (crop != null && crop.Root != null) HealCrop(crop, 22f);
            }
        }
        else if (weatherEvent == WeatherEvent.MorningDew)
        {
            waterLitres = Mathf.Min(WaterCapacityLitres, waterLitres + WaterCapacityLitres);
            foreach (GrowingCrop crop in growingCrops)
            {
                if (crop != null && crop.Root != null)
                {
                    HealCrop(crop, 10f);
                    crop.Growth = Mathf.Min(1f, crop.Growth + 0.25f);
                }
            }
        }

        if (musicAudioSource != null)
        {
            musicAudioSource.Pause();
        }
        PlayEventMusic(weatherEvent);
        PlayEventAmbient(weatherEvent);
        PlaySfx("eventStart");
        WebFxShow(weatherEvent);
    }

    private void EndWeatherEvent()
    {
        if (activeEvent == WeatherEvent.None)
        {
            return;
        }

        WeatherEvent ended = activeEvent;
        bool bad = IsBadEvent(ended);
        droughtAtmosphereTarget = 0f;
        saltyWaterAtmosphereTarget = 0f;
        rainAtmosphereTarget = 0f;
        morningDewAtmosphereTarget = 0f;
        FadeEventFieldSupplies(ended);
        if (activeEventNumber == 1)
        {
            event1Done = true;
        }
        else if (activeEventNumber == 2)
        {
            event2Done = true;
        }
        activeEvent = WeatherEvent.None;
        activeEventNumber = 0;
        eventBannerTitle = null;
        eventEndsAt = -1f;
        pumpBroken = false;
        pumpRepaired = false;
        if (eventGoat != null)
        {
            Destroy(eventGoat);
            eventGoat = null;
        }
        eventGoatTimer = -1f;
        eventGoatPlotIndex = -1;
        eventFooterText = bad ? BadEventFooterText : null;
        eventFooterUntil = bad ? Time.time + 7f : 0f;
        StopEventMusic();
        if (musicAudioSource != null)
        {
            musicAudioSource.UnPause();
        }
        WebFxHide();
        RestoreChief();

        if (bad) PlaySfx("badEnd"); else PlaySfx("goodEnd");
        if (lastEvent == WeatherEvent.PumpBroke && !bad)
        {
            ShowNotification("The mechanic fixed the pump. Water is flowing again.");
        }

        if (lastEvent == WeatherEvent.Rain || lastEvent == WeatherEvent.MorningDew)
        {
            ShowNotification(lastEvent == WeatherEvent.Rain
                ? "Rain! Free water, and the crop is drinking it in."
                : "Morning dew saved a day of water.");
        }
    }

    private void FadeEventFieldSupplies(WeatherEvent ended)
    {
        for (int i = fieldSupplyPlacements.Count - 1; i >= 0; i--)
        {
            FieldSupplyPlacement placement = fieldSupplyPlacements[i];
            if (!ShouldFadeFieldSupply(placement.Item, ended))
            {
                continue;
            }

            fieldSupplies[placement.PlotIndex].Remove(placement.Item);
            if (placement.Item == FarmItemType.Fence)
            {
                fencedPlots[placement.PlotIndex] = false;
                fenceVisuals[placement.PlotIndex] = null;
            }
            if (placement.Visual != null)
            {
                StartCoroutine(FadeFieldSupplyVisual(placement.Visual));
            }
            fieldSupplyPlacements.RemoveAt(i);
        }
    }

    private static bool ShouldFadeFieldSupply(FarmItemType item, WeatherEvent weatherEvent)
    {
        if (weatherEvent == WeatherEvent.Heatwave)
        {
            return item == FarmItemType.ShadeNet || item == FarmItemType.Mulch;
        }
        if (weatherEvent == WeatherEvent.Sandstorm)
        {
            return item == FarmItemType.Mulch;
        }
        return weatherEvent == WeatherEvent.Goat && item == FarmItemType.Fence;
    }

    private IEnumerator FadeFieldSupplyVisual(GameObject visual)
    {
        const float duration = FieldSupplyFadeDuration;
        Renderer[] renderers = visual.GetComponentsInChildren<Renderer>(true);
        List<Material> materials = new List<Material>();
        List<string> colorProperties = new List<string>();
        List<Color> originalColors = new List<Color>();
        foreach (Renderer renderer in renderers)
        {
            foreach (Material material in renderer.materials)
            {
                string colorProperty = material.HasProperty("_BaseColor") ? "_BaseColor"
                    : material.HasProperty("_Color") ? "_Color" : null;
                if (colorProperty == null)
                {
                    continue;
                }
                PrepareMaterialForFade(material);
                materials.Add(material);
                colorProperties.Add(colorProperty);
                originalColors.Add(material.GetColor(colorProperty));
            }
        }

        Vector3 originalScale = visual.transform.localScale;
        float elapsed = 0f;
        while (elapsed < duration && visual != null)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            for (int i = 0; i < materials.Count; i++)
            {
                Color color = originalColors[i];
                color.a *= 1f - progress;
                materials[i].SetColor(colorProperties[i], color);
            }
            visual.transform.localScale = originalScale * (1f - progress * 0.9f);
            yield return null;
        }
        if (visual != null)
        {
            Destroy(visual);
        }
    }

    private static void PrepareMaterialForFade(Material material)
    {
        material.SetOverrideTag("RenderType", "Transparent");
        material.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
        material.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
        material.SetInt("_ZWrite", 0);
        if (material.HasProperty("_Surface"))
        {
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.DisableKeyword("_ALPHATEST_ON");
        }
        else if (material.HasProperty("_Mode"))
        {
            material.SetFloat("_Mode", 2f);
            material.EnableKeyword("_ALPHABLEND_ON");
            material.DisableKeyword("_ALPHATEST_ON");
            material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        }
        material.renderQueue = (int)RenderQueue.Transparent;
    }

    private void UpdateActiveEvent(float deltaTime)
    {
        if (Time.time >= eventEndsAt)
        {
            EndWeatherEvent();
            return;
        }

        if (eventGoatTimer >= 0f)
        {
            UpdateEventGoat(deltaTime);
        }

        eventTickTimer += deltaTime;
        while (eventTickTimer >= 0.5f)
        {
            eventTickTimer -= 0.5f;
            if (IsBadEvent(activeEvent) && Time.time < eventEndsAt - CropDamageWindowDuration)
            {
                continue;
            }
            if (growingCrops.Count == 0)
            {
                continue;
            }
            for (int i = growingCrops.Count - 1; i >= 0; i--)
            {
                GrowingCrop crop = growingCrops[i];
                if (crop == null || crop.Root == null)
                {
                    continue;
                }
                if (IsBadEvent(activeEvent))
                {
                    if (IsCropProtected(crop, activeEvent))
                    {
                        HealCrop(crop, 1.2f);
                    }
                    else
                    {
                        ApplyCropDamage(crop, GetEventCropDamage(activeEvent));
                    }
                }
                else if (activeEvent == WeatherEvent.Rain)
                {
                    HealCrop(crop, 1.4f);
                    float rainCap = GetCropGrowthCap(crop);
                    if (crop.Growth < rainCap)
                    {
                        crop.Growth = Mathf.Min(rainCap, crop.Growth + 0.012f);
                    }
                }
                else if (activeEvent == WeatherEvent.MorningDew)
                {
                    HealCrop(crop, 0.7f);
                }
            }
        }
    }

    private static float GetGrowthCap(float cropAge)
    {
        float stage = Mathf.Floor(Mathf.Max(0f, cropAge) / GrowthStageInterval) + 1f;
        return Mathf.Min(1f, stage * 0.25f);
    }

    private float GetCropGrowthCap(GrowingCrop crop)
    {
        float age = cropStartedAt >= 0f ? Time.time - cropStartedAt : 0f;
        float cap = GetGrowthCap(age);
        if (!event1Done) cap = Mathf.Min(cap, 0.55f);
        if (!event2Done) cap = Mathf.Min(cap, 0.88f);
        return Mathf.Max(crop.Growth, cap);
    }

    private bool IsCropProtected(GrowingCrop crop, WeatherEvent weatherEvent)
    {
        if (crop == null) return false;
        int plotIndex = GetFarmPlotIndex(crop.Position);
        switch (weatherEvent)
        {
            case WeatherEvent.Heatwave:
                return HasFieldSupply(plotIndex, FarmItemType.ShadeNet)
                    || HasFieldSupply(plotIndex, FarmItemType.Mulch);
            case WeatherEvent.Sandstorm:
                return HasFieldSupply(plotIndex, FarmItemType.Mulch);
            case WeatherEvent.SaltyWater:
                return crop.IsSaline;
            case WeatherEvent.Goat:
                return plotIndex >= 0 && fencedPlots[plotIndex];
            case WeatherEvent.PumpBroke:
                return pumpRepaired;
            default:
                return false;
        }
    }

    private bool HasFieldSupply(int plotIndex, FarmItemType item)
    {
        return plotIndex >= 0 && plotIndex < fieldSupplies.Length && fieldSupplies[plotIndex].Contains(item);
    }

    private static float GetEventCropDamage(WeatherEvent weatherEvent)
    {
        switch (weatherEvent)
        {
            case WeatherEvent.Heatwave:
            case WeatherEvent.Sandstorm:
            case WeatherEvent.SaltyWater:
            case WeatherEvent.Goat:
            case WeatherEvent.PumpBroke:
                return 12f;
            default: return 0f;
        }
    }

    private void GrowCrop(GrowingCrop crop, float amount)
    {
        if (crop == null || crop.Root == null)
        {
            return;
        }
        float cap = GetCropGrowthCap(crop);
        float before = crop.Growth;
        crop.Growth = Mathf.Min(cap, crop.Growth + amount);
        if (crop.Growth < 1f && before < cap && crop.Growth >= cap - 0.0001f)
        {
            int stage = Mathf.Clamp(Mathf.RoundToInt(cap * 4f), 1, 3);
            if (lastGrowthStageNotified != stage && Time.time >= nextSprinklerSfxTime)
            {
                lastGrowthStageNotified = stage;
                nextSprinklerSfxTime = Time.time + 2f;
                ShowNotification("Crop stage " + stage + " complete. It needs time to grow before the next stage.");
            }
        }
    }

    private void HealCrop(GrowingCrop crop, float amount)
    {
        if (crop == null) return;
        crop.Health = Mathf.Min(100f, crop.Health + amount);
    }

    private void ApplyCropDamage(GrowingCrop crop, float damage)
    {
        if (crop == null || crop.Root == null) return;
        crop.Health = Mathf.Max(0f, crop.Health - damage);
        if (crop.Health <= 0f)
        {
            LoseCrop(crop);
        }
    }

    private void LoseCrop(GrowingCrop crop)
    {
        if (crop == null || !growingCrops.Contains(crop)) return;
        string cropName = GetCropDisplayName(crop.SeedType);
        WeatherEvent cause = activeEvent;
        lostCropCount++;
        if (cause != WeatherEvent.None)
        {
            cropLossCauses.Add(GetEventDisplayName(cause));
        }
        if (crop.Root != null) Destroy(crop.Root);
        if (crop.Soil != null) Destroy(crop.Soil);
        growingCrops.Remove(crop);
        ShowCropLossNotification(cropName + " has been destroyed due to " + GetEventDisplayName(cause));
        if (growingCrops.Count == 0 && !playerWon)
        {
            playerLostCrop = true;
        }
        PlaySfx("lose");
    }

    private void SpawnEventGoat()
    {
        Transform world = transform.Find(GeneratedRootName);
        if (world == null) return;
        Material goatCoat = LoadMaterial("GoatCoat");
        Material goatPatch = LoadMaterial("GoatPatch");
        Material eye = LoadMaterial("AnimalEye");
        Material hoof = LoadMaterial("Hoof");
        eventGoatPlotIndex = 0;
        foreach (GrowingCrop crop in growingCrops)
        {
            int cropPlot = GetFarmPlotIndex(crop.Position);
            if (cropPlot >= 0 && !fencedPlots[cropPlot])
            {
                eventGoatPlotIndex = cropPlot;
                break;
            }
        }
        if (growingCrops.Count > 0 && eventGoatPlotIndex == 0)
        {
            int firstCropPlot = GetFarmPlotIndex(growingCrops[0].Position);
            if (firstCropPlot >= 0 && fencedPlots[firstCropPlot])
            {
                eventGoatPlotIndex = firstCropPlot;
            }
        }
        float centerX = eventGoatPlotIndex == 0 ? 24f : 34f;
        Vector3 start = new Vector3(centerX, 0f, 112f);
        eventGoat = CreateGoat(world, "Event goat", start, goatCoat, goatPatch, eye, hoof, 0.95f, 0f, 0f, 0f).Root.gameObject;
        eventGoat.transform.localPosition = new Vector3(start.x, GetTerrainHeight(start.x, start.z), start.z);
    }

    private void UpdateEventGoat(float deltaTime)
    {
        eventGoatTimer += deltaTime;
        if (eventGoat == null) return;
        int plotIndex = Mathf.Clamp(eventGoatPlotIndex, 0, fencedPlots.Length - 1);
        float centerX = plotIndex == 0 ? 24f : 34f;
        Vector3 fieldCenter = new Vector3(centerX, 0f, 99f);
        Vector3 start = fieldCenter + new Vector3(0f, 0f, 13f);
        Vector3 gate = fieldCenter + new Vector3(0f, 0f, 4.8f);
        GrowingCrop targetCrop = null;
        foreach (GrowingCrop crop in growingCrops)
        {
            if (GetFarmPlotIndex(crop.Position) == plotIndex && !IsCropProtected(crop, WeatherEvent.Goat))
            {
                targetCrop = crop;
                break;
            }
        }

        Vector3 grazingPoint = targetCrop != null ? targetCrop.Position : fieldCenter;
        float fieldEntryAt = EventDuration - CropDamageWindowDuration;
        Vector3 position;
        if (eventGoatTimer < fieldEntryAt)
        {
            float approach = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(eventGoatTimer / fieldEntryAt));
            position = Vector3.Lerp(start, gate, approach);
        }
        else if (fencedPlots[plotIndex])
        {
            position = gate;
        }
        else
        {
            float entryProgress = Mathf.SmoothStep(
                0f,
                1f,
                Mathf.Clamp01((eventGoatTimer - fieldEntryAt) / CropDamageWindowDuration));
            position = Vector3.Lerp(gate, grazingPoint, entryProgress);
            if (eventGoatTimer >= EventDuration - 1f)
            {
                eventShake = Mathf.Max(eventShake, 0.08f);
            }
        }

        eventGoat.transform.localPosition = new Vector3(position.x, GetTerrainHeight(position.x, position.z), position.z);
        Vector3 direction = eventGoatTimer < fieldEntryAt ? gate - start : grazingPoint - gate;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f)
        {
            eventGoat.transform.localRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
        }
        if (!eventGoatBitten && eventGoatTimer >= EventDuration - 1f)
        {
            eventGoatBitten = true;
            ShowNotification(fencedPlots[plotIndex]
                ? "The fence held. The goat could not enter the field."
                : "The goat reached the unfenced field!");
        }
    }

    private void PlaceChiefForEvent()
    {
        if (villageChief == null || villageChief.Root == null || sceneCamera == null) return;
        if (!chiefEventPlaced)
        {
            chiefHomeLocalPosition = villageChief.Root.localPosition;
            chiefEventPlaced = true;
        }
        Transform focus = vehicleMode == VehicleMode.Driving && vehicle != null
            ? vehicle
            : farmer != null && farmer.Root != null ? farmer.Root : sceneCamera.transform;
        Vector3 center = focus.position;
        Vector3 forward = sceneCamera.transform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.01f) forward = Vector3.forward;
        forward.Normalize();
        Vector3 spot = center + forward * 4.2f + sceneCamera.transform.right * 1.25f;
        Transform world = transform.Find(GeneratedRootName);
        Vector3 local = world != null ? world.InverseTransformPoint(new Vector3(spot.x, GetTerrainHeight(spot.x, spot.z), spot.z)) : spot;
        villageChief.Root.localPosition = local;
        Vector3 look = center - spot;
        look.y = 0f;
        if (look.sqrMagnitude > 0.01f)
        {
            Quaternion rot = Quaternion.LookRotation(look.normalized, Vector3.up);
            villageChief.Root.localRotation = world != null ? Quaternion.Inverse(world.rotation) * rot : rot;
        }
    }

    private void RestoreChief()
    {
        if (!chiefEventPlaced || villageChief == null || villageChief.Root == null) return;
        villageChief.Root.localPosition = chiefHomeLocalPosition;
        villageChief.Root.localRotation = Quaternion.Euler(0f, 180f, 0f);
        chiefEventPlaced = false;
    }

    private void ShowWarning(string text, float duration)
    {
        warningText = text;
        warningUntil = string.IsNullOrEmpty(text) ? 0f : Time.time + duration;
    }

    private void ShowChiefBanner(string text, float duration)
    {
        chiefBannerText = text;
        chiefBannerUntil = Time.time + duration;
    }

    private void RepairPump()
    {
        if (!pumpBroken || pumpRepaired) return;
        pumpRepaired = true;
        pumpBroken = false;
        foreach (GrowingCrop crop in growingCrops)
        {
            HealCrop(crop, 30f);
        }
        PlaySfx("repair");
        ShowNotification("Pump repaired. Water is flowing again.");
    }

    private void PlayEventMusic(WeatherEvent weatherEvent)
    {
        if (eventMusicSource == null) return;
        AudioClip clip = null;
        if (!eventMusicCache.TryGetValue(weatherEvent, out clip) || clip == null)
        {
            string resourceName;
            switch (weatherEvent)
            {
                case WeatherEvent.Goat: resourceName = "GoatPanicSwing"; break;
                case WeatherEvent.PumpBroke: resourceName = "DroughtHeartbeat"; break;
                case WeatherEvent.Rain: resourceName = "FirstRain"; break;
                case WeatherEvent.MorningDew: resourceName = "FirstLightOnThePlains"; break;
                case WeatherEvent.SaltyWater: resourceName = "SaltyWell"; break;
                case WeatherEvent.Heatwave:
                case WeatherEvent.Sandstorm: resourceName = "DuneFever"; break;
                default: throw new ArgumentOutOfRangeException(nameof(weatherEvent), weatherEvent, "No event music is mapped for this weather event.");
            }
            clip = Resources.Load<AudioClip>("Audio/Music/" + resourceName);
            if (clip == null)
            {
                throw new InvalidOperationException("Missing event music resource: Audio/Music/" + resourceName);
            }
            eventMusicCache[weatherEvent] = clip;
        }
        eventMusicSource.Stop();
        eventMusicSource.clip = clip;
        eventMusicSource.loop = true;
        eventMusicSource.volume = 0f;
        eventMusicSource.Play();
    }

    private void PlayEventAmbient(WeatherEvent weatherEvent)
    {
        if (eventSfxSource == null) return;
        AudioClip clip = null;
        string key = "ambient_" + weatherEvent;
        if (!sfxClips.TryGetValue(key, out clip) || clip == null)
        {
            clip = CreateEventAmbientClip(weatherEvent);
            sfxClips[key] = clip;
        }
        eventSfxSource.clip = clip;
        eventSfxSource.loop = true;
        eventSfxSource.volume = 0f;
        eventSfxSource.Play();
    }

    private void StopEventMusic()
    {
        if (eventMusicSource != null)
        {
            eventMusicSource.Stop();
            eventMusicSource.volume = 0f;
        }
        if (eventSfxSource != null)
        {
            eventSfxSource.Stop();
            eventSfxSource.volume = 0f;
        }
    }

    private void PlaySfx(string key)
    {
        if (sfxAudioSource == null) return;
        AudioClip clip;
        if (sfxClips.TryGetValue(key, out clip) && clip != null)
        {
            sfxAudioSource.PlayOneShot(clip, Mathf.Clamp01(0.55f + musicVolume * 0.5f));
        }
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void JourneyDustFxShow(string kind);
    [DllImport("__Internal")] private static extern void JourneyDustFxHide();
    [DllImport("__Internal")] private static extern void JourneyDustFxShake(float strength);
    [DllImport("__Internal")] private static extern void JourneyDustFxReload();
#endif

    private static void WebFxShow(WeatherEvent weatherEvent)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        JourneyDustFxShow(GetEventFxName(weatherEvent));
#endif
    }

    private static void WebFxHide()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        JourneyDustFxHide();
#endif
    }

    private static void WebFxShake(float strength)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        JourneyDustFxShake(strength);
#endif
    }

    private static void WebFxReload()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        JourneyDustFxReload();
#endif
    }

    private void UpdateAudio()
    {
        if (musicAudioSource != null)
        {
            musicAudioSource.volume = activeEvent == WeatherEvent.None ? musicVolume : 0f;
        }
        if (eventMusicSource != null)
        {
            eventMusicSource.volume = activeEvent == WeatherEvent.None ? 0f : Mathf.Clamp01(musicVolume * 1.45f);
        }
        if (eventSfxSource != null)
        {
            eventSfxSource.volume = activeEvent == WeatherEvent.None ? 0f : Mathf.Clamp01(0.25f + musicVolume * 0.45f);
        }

        if (engineAudioSource == null)
        {
            return;
        }

        bool engineShouldRun = vehicleMode == VehicleMode.Driving && Mathf.Abs(driveSpeed) > 0.15f;
        if (!engineShouldRun)
        {
            engineAudioSource.volume = 0f;
            if (engineAudioSource.isPlaying)
            {
                engineAudioSource.Stop();
            }
            return;
        }

        if (!engineAudioSource.isPlaying)
        {
            engineAudioSource.Play();
        }

        float speed = Mathf.Clamp01(Mathf.Abs(driveSpeed) / 10f);
        engineAudioSource.volume = Mathf.Lerp(0.055f, 0.32f, speed);
        engineAudioSource.pitch = Mathf.Lerp(0.78f, 1.65f, speed);
    }

    private static string GetItemDisplayName(FarmItemType item)
    {
        switch (item)
        {
            case FarmItemType.WheatSeeds: return "Wheat Seeds";
            case FarmItemType.BarleySeeds: return "Barley Seeds";
            case FarmItemType.TomatoSeeds: return "Tomato Seeds";
            case FarmItemType.CucumberSeeds: return "Cucumber Seeds";
            case FarmItemType.PomegranateSeeds: return "Pomegranate Seeds";
            case FarmItemType.SalineSeeds: return "Saline Seeds";
            case FarmItemType.WheatCrop: return "Wheat Crop";
            case FarmItemType.BarleyCrop: return "Barley Crop";
            case FarmItemType.TomatoCrop: return "Tomato Crop";
            case FarmItemType.CucumberCrop: return "Cucumber Crop";
            case FarmItemType.PomegranateCrop: return "Pomegranate Crop";
            case FarmItemType.WateringCan: return "Watering Can";
            case FarmItemType.DripIrrigation: return "Drip Irrigation";
            case FarmItemType.Mulch: return "Mulch";
            case FarmItemType.Hydrogel: return "Hydrogel";
            case FarmItemType.ShadeNet: return "Shade Net";
            case FarmItemType.BioFertilizer: return "Bio Fertilizer";
            case FarmItemType.Fence: return "Fence";
            case FarmItemType.PotatoSeeds: return "Potato Seeds";
            case FarmItemType.PotatoCrop: return "Potato Crop";
            default: return string.Empty;
        }
    }

    private bool CanMoveVehicle(Vector3 position, Quaternion rotation)
    {
        Vector3 center = position + Vector3.up * 1.25f;
        int overlapCount = Physics.OverlapBoxNonAlloc(
            center,
            new Vector3(1.28f, 1.08f, 2.5f),
            collisionBuffer,
            rotation,
            ~0,
            QueryTriggerInteraction.Ignore);

        if (overlapCount >= collisionBuffer.Length)
        {
            return false;
        }

        for (int i = 0; i < overlapCount; i++)
        {
            if (IsVehicleSafeCollider(collisionBuffer[i]))
            {
                continue;
            }

            return false;
        }

        Vector3 from = vehicleBody.position + Vector3.up * 1.25f;
        Vector3 movement = position - vehicleBody.position;
        float distance = movement.magnitude;
        if (distance > 0f)
        {
            int sweepCount = Physics.BoxCastNonAlloc(
                from,
                new Vector3(1.28f, 1.08f, 2.5f),
                movement / distance,
                sweepBuffer,
                rotation,
                distance,
                ~0,
                QueryTriggerInteraction.Ignore);
            if (sweepCount >= sweepBuffer.Length)
            {
                return false;
            }

            for (int i = 0; i < sweepCount; i++)
            {
                if (!IsVehicleSafeCollider(sweepBuffer[i].collider))
                {
                    return false;
                }
            }
        }

        return true;
    }

    private bool IsVehicleSafeCollider(Collider hit)
    {
        if (hit == null)
        {
            return true;
        }

        if (hit.transform == vehicle || hit.transform.IsChildOf(vehicle))
        {
            return true;
        }

        if (hit.name == "Rolling desert terrain"
            || hit.name == "Desert road"
            || hit.name == "Left road edge"
            || hit.name == "Right road edge"
            || hit.name == "Road center dash")
        {
            return true;
        }

        return IsPassThroughPlantName(hit.name);
    }

    private static bool IsPassThroughPlantName(string objectName)
    {
        string lowerName = objectName.ToLowerInvariant();
        return lowerName.Contains("scrub")
            || lowerName.Contains("foliage")
            || lowerName.Contains("plant")
            || lowerName.Contains("herb")
            || lowerName.Contains("crop")
            || lowerName.Contains("vegetable")
            || lowerName.Contains("leaf")
            || lowerName.Contains("frond")
            || lowerName.Contains("palm")
            || lowerName.Contains("flower")
            || lowerName.Contains("bloom")
            || lowerName.Contains("bush");
    }

    private bool IsChiefInRange()
    {
        if (villageChief == null || villageChief.Root == null || vehicleMode != VehicleMode.OnFoot)
        {
            return false;
        }

        Vector3 offset = villageChief.Root.position - farmer.Root.position;
        offset.y = 0f;
        return offset.sqrMagnitude <= 5.5f * 5.5f;
    }

    private bool IsWifeInRange()
    {
        if (wife == null || wife.Root == null || vehicle == null)
        {
            return false;
        }

        Transform player = farmer != null && farmer.Root.gameObject.activeSelf ? farmer.Root : vehicle;
        Vector3 offset = wife.Root.position - player.position;
        offset.y = 0f;
        return offset.sqrMagnitude <= WifeInteractionDistance * WifeInteractionDistance;
    }

    private void UpdateCameraLook(bool allowLook, Transform followTarget)
    {
        float deltaTime = Mathf.Max(Time.unscaledDeltaTime, 0.0001f);
        bool draggingNow = false;
        Vector2 pointer = Vector2.zero;
        float sensitivity = MouseLookSensitivity;

        if (allowLook && Input.touchCount >= 2)
        {
            lookTouchFingerId = -1;
            lookDragging = false;
        }
        else if (allowLook && Input.touchCount > 0)
        {
            bool foundTouch = false;
            Touch activeTouch = default;
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                if (lookTouchFingerId == -1)
                {
                    if (touch.phase == TouchPhase.Began)
                    {
                        bool onMovePad = touch.position.x < Screen.width * 0.25f && touch.position.y < Screen.height * 0.3f;
                        if (onMovePad || IsMobileHudPoint(touch.position))
                        {
                            continue;
                        }
                        lookTouchFingerId = touch.fingerId;
                        lookLastPointer = touch.position;
                        lookYawMomentum = 0f;
                        lookPitchMomentum = 0f;
                    }
                }

                if (touch.fingerId == lookTouchFingerId)
                {
                    activeTouch = touch;
                    foundTouch = true;
                    break;
                }
            }

            if (foundTouch)
            {
                if (activeTouch.phase == TouchPhase.Ended || activeTouch.phase == TouchPhase.Canceled)
                {
                    lookTouchFingerId = -1;
                }
                else if (activeTouch.phase == TouchPhase.Moved || activeTouch.phase == TouchPhase.Stationary)
                {
                    draggingNow = true;
                    pointer = activeTouch.position;
                    sensitivity = TouchLookSensitivity;
                }
            }
            else
            {
                lookTouchFingerId = -1;
            }
        }
        else
        {
            if (lookTouchFingerId != -1)
            {
                lookTouchFingerId = -1;
            }

            if (allowLook && Input.GetMouseButton(1))
            {
                if (!lookDragging)
                {
                    lookDragging = true;
                    lookLastPointer = Input.mousePosition;
                    lookYawMomentum = 0f;
                    lookPitchMomentum = 0f;
                }

                draggingNow = true;
                pointer = Input.mousePosition;
            }
            else
            {
                lookDragging = false;
            }
        }

        if (allowLook && draggingNow)
        {
            Vector2 delta = pointer - lookLastPointer;
            lookLastPointer = pointer;
            float yawDelta = delta.x * sensitivity;
            float pitchDelta = delta.y * sensitivity;
            targetCameraYaw += yawDelta;
            targetCameraPitch = Mathf.Clamp(targetCameraPitch - pitchDelta, MinCameraPitch, MaxCameraPitch);
            lookYawMomentum = Mathf.Clamp(
                Mathf.Lerp(lookYawMomentum, yawDelta / deltaTime, 0.35f),
                -MaxLookMomentum,
                MaxLookMomentum);
            lookPitchMomentum = Mathf.Clamp(
                Mathf.Lerp(lookPitchMomentum, -pitchDelta / deltaTime, 0.35f),
                -MaxLookMomentum,
                MaxLookMomentum);
        }
        else if (allowLook)
        {
            targetCameraYaw += lookYawMomentum * deltaTime;
            targetCameraPitch = Mathf.Clamp(
                targetCameraPitch + lookPitchMomentum * deltaTime,
                MinCameraPitch,
                MaxCameraPitch);
            float damping = Mathf.Exp(-CameraLookMomentumDamping * deltaTime);
            lookYawMomentum *= damping;
            lookPitchMomentum *= damping;
        }
        else
        {
            lookDragging = false;
            lookTouchFingerId = -1;
            lookYawMomentum = 0f;
            lookPitchMomentum = 0f;
        }

        if (draggingNow)
        {
            cameraAutoFollowResumeAt = Time.time + 1.6f;
        }

        // The camera turns to stay behind the car or the farmer as soon as they move,
        // so no manual recentering (R) is needed during normal play.
        bool actorMoving = followTarget == vehicle
            ? Mathf.Abs(driveSpeed) > 0.4f
            : (Mathf.Abs(onFootInputForward) > 0.05f || Mathf.Abs(onFootInputSide) > 0.05f);
        if (allowLook && !draggingNow && actorMoving && Time.time >= cameraAutoFollowResumeAt)
        {
            float followYaw = followTarget == vehicle ? vehicle.eulerAngles.y : followTarget.eulerAngles.y;
            float followRate = followTarget == vehicle ? 42f : 70f;
            targetCameraYaw = Mathf.MoveTowardsAngle(targetCameraYaw, followYaw, followRate * deltaTime);
            lookYawMomentum = 0f;
            lookPitchMomentum = 0f;
        }

        if (allowLook && (Input.GetKeyDown(KeyCode.R) || Input.GetMouseButtonDown(2)))
        {
            targetCameraYaw = followTarget.eulerAngles.y;
            targetCameraPitch = DefaultCameraPitch;
            targetCameraZoom = 1f;
            lookYawMomentum = 0f;
            lookPitchMomentum = 0f;
        }

        if (allowLook)
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.0001f)
            {
                targetCameraZoom = Mathf.Clamp(targetCameraZoom - scroll * 0.9f, MinCameraZoom, MaxCameraZoom);
            }

            if (Input.GetKey(KeyCode.Equals) || Input.GetKey(KeyCode.KeypadPlus))
            {
                targetCameraZoom = Mathf.Clamp(targetCameraZoom - deltaTime * 1.4f, MinCameraZoom, MaxCameraZoom);
            }

            if (Input.GetKey(KeyCode.Minus) || Input.GetKey(KeyCode.KeypadMinus))
            {
                targetCameraZoom = Mathf.Clamp(targetCameraZoom + deltaTime * 1.4f, MinCameraZoom, MaxCameraZoom);
            }
        }

        cameraZoom = Mathf.SmoothDamp(
            cameraZoom,
            targetCameraZoom,
            ref cameraZoomVelocity,
            0.15f,
            Mathf.Infinity,
            deltaTime);
        targetCameraYaw = Mathf.Repeat(targetCameraYaw + 180f, 360f) - 180f;
        cameraYaw = Mathf.SmoothDampAngle(
            cameraYaw,
            targetCameraYaw,
            ref cameraYawVelocity,
            CameraLookSmoothing,
            Mathf.Infinity,
            deltaTime);
        cameraPitch = Mathf.Clamp(
            Mathf.SmoothDampAngle(
                cameraPitch,
                targetCameraPitch,
                ref cameraPitchVelocity,
                CameraLookSmoothing,
                Mathf.Infinity,
                deltaTime),
            MinCameraPitch,
            MaxCameraPitch);
    }

    private bool IsNearHomeDoor()
    {
        if (vehicleMode != VehicleMode.OnFoot || farmer == null || !farmer.Root.gameObject.activeSelf)
        {
            return false;
        }

        Vector3 playerPosition = farmer.Root.position;
        if (!insideHome
            && (playerPosition.z > HomeZ - 3.35f || Mathf.Abs(playerPosition.x - HomeX) > 1.8f))
        {
            return false;
        }

        Vector3 target = new Vector3(HomeX, 0f, HomeZ - (insideHome ? 3.15f : 3.56f));
        Vector3 offset = playerPosition - target;
        offset.y = 0f;
        float interactionRange = insideHome ? 1.35f : 2.5f;
        return offset.sqrMagnitude <= interactionRange * interactionRange;
    }

    private void BeginHomeEntry()
    {
        homeDoorOpen = true;
        enteringHome = true;
        homeEntryTimer = 0f;
        homeEntryStart = farmer.Root.position;
        homeEntryTarget = new Vector3(
            HomeX,
            GetTerrainHeight(HomeX, HomeZ) + 0.36f,
            HomeZ - 1.6f);
        farmerController.enabled = false;
    }

    private void UpdateHomeDoor(float deltaTime)
    {
        if (homeDoorPivot == null)
        {
            return;
        }

        float targetAngle = homeDoorOpen ? -105f : 0f;
        homeDoorAngle = Mathf.MoveTowardsAngle(homeDoorAngle, targetAngle, 220f * deltaTime);
        homeDoorPivot.localRotation = Quaternion.Euler(0f, homeDoorAngle, 0f);
    }

    private void UpdateHomeEntry(float deltaTime)
    {
        if (Mathf.Abs(Mathf.DeltaAngle(homeDoorAngle, -105f)) > 1f)
        {
            return;
        }

        const float entryDuration = 0.8f;
        homeEntryTimer += deltaTime;
        float progress = Mathf.Clamp01(homeEntryTimer / entryDuration);
        farmer.Root.position = Vector3.Lerp(homeEntryStart, homeEntryTarget, Mathf.SmoothStep(0f, 1f, progress));
        farmer.Root.rotation = Quaternion.identity;

        if (progress >= 1f)
        {
            farmerController.enabled = true;
            insideHome = true;
            enteringHome = false;
            cameraYaw = 0f;
            cameraPitch = 14f;
            cameraVelocity = Vector3.zero;
        }
    }

    private void ExitHome()
    {
        insideHome = false;
        homeDoorOpen = false;
        farmerController.enabled = false;
        farmer.Root.position = new Vector3(
            HomeX,
            GetTerrainHeight(HomeX, HomeZ - 5.3f) + 0.03f,
            HomeZ - 5.3f);
        farmer.Root.rotation = Quaternion.Euler(0f, 180f, 0f);
        farmerController.enabled = true;
        cameraYaw = 180f;
        cameraVelocity = Vector3.zero;


    }

    private void UpdateVehicleSuspension()
    {
        float deltaTime = Time.deltaTime;
        if (vehicleBodyVisual == null || deltaTime <= 0.0001f)
        {
            return;
        }

        float acceleration = Mathf.Clamp((driveSpeed - vehicleLastDriveSpeed) / deltaTime, -14f, 14f);
        vehicleLastDriveSpeed = driveSpeed;
        float speedFactor = Mathf.Clamp(driveSpeed / 10f, -1f, 1f);
        // Body rolls outward through corners and dives on braking / squats on acceleration.
        float targetRoll = steeringInput * speedFactor * 5.5f;
        float targetPitch = Mathf.Clamp(-acceleration * 0.35f, -2.5f, 4.5f);
        float blend = 1f - Mathf.Exp(-6f * deltaTime);
        vehicleBodyRoll = Mathf.Lerp(vehicleBodyRoll, targetRoll, blend);
        vehicleBodyPitch = Mathf.Lerp(vehicleBodyPitch, targetPitch, blend);
        vehicleBodyVisual.localRotation = Quaternion.Euler(vehicleBodyPitch, 0f, vehicleBodyRoll);

        if (vehicleTailBarRenderer != null)
        {
            bool braking = throttleInput < -0.05f && driveSpeed > 0.15f;
            Color target = braking ? new Color(1f, 0.4f, 0.3f, 1f) : new Color(0.72f, 0.1f, 0.08f, 1f);
            vehicleTailBarRenderer.material.color = Color.Lerp(vehicleTailBarRenderer.material.color, target, 1f - Mathf.Exp(-12f * deltaTime));
        }
    }

    private void LateUpdate()
    {
        if (vehicle == null || sceneCamera == null || farmer == null || farmer.Root == null)
        {
            return;
        }

        if (gameplayEnded)
        {
            return;
        }

        UpdateVehicleSuspension();
        Transform followTarget = vehicleMode == VehicleMode.Driving || !farmer.Root.gameObject.activeSelf
            ? vehicle
            : farmer.Root;
        bool allowLook = !helpOpen && !tailorOpen && !controlsOpen && !cropInfoOpen && !inventoryOpen && wifeDialogueLine < 0;
        UpdateCameraLook(allowLook, followTarget);

        if (followTarget == farmer.Root && firstPersonView)
        {
            sceneCamera.transform.position = followTarget.position + Vector3.up * 1.67f;
            sceneCamera.transform.rotation = Quaternion.Euler(cameraPitch, cameraYaw, 0f);
            return;
        }

        bool objectiveFocus = Time.time < objectiveFocusUntil && vehicleMode == VehicleMode.OnFoot;
        Vector3 focus = objectiveFocus
            ? objectiveFocusPoint + Vector3.up * 0.45f
            : followTarget.position + Vector3.up * (followTarget == vehicle ? 1.3f : 1.35f);
        float distance = objectiveFocus
            ? 4.4f
            : (followTarget == vehicle ? 10f : insideHome ? 1.5f : 7f) * cameraZoom;
        Quaternion orbit = Quaternion.Euler(cameraPitch, cameraYaw, 0f);
        Vector3 targetPosition = focus + orbit * Vector3.back * distance;
        sceneCamera.transform.position = Vector3.SmoothDamp(
            sceneCamera.transform.position,
            targetPosition,
            ref cameraVelocity,
            0.3f);
        sceneCamera.transform.LookAt(focus);
    }

    private static void DrawLabelWithShadow(Rect rect, string text, GUIStyle style, GUIStyle shadowStyle)
    {
        if (shadowStyle != null)
        {
            GUI.Label(new Rect(rect.x + 1f, rect.y + 1f, rect.width, rect.height), text, shadowStyle);
        }
        GUI.Label(rect, text, style);
    }

    private void OnGUI()
    {
        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 30,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(1f, 0.96f, 0.86f) }
            };
            brandStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                alignment = TextAnchor.MiddleLeft,
                normal = { textColor = new Color(1f, 0.91f, 0.72f) }
            };
            Font prataFont = Resources.Load<Font>("Fonts/Prata-Regular");
            if (prataFont != null)
            {
                brandStyle.font = prataFont;
            }
            hintStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };
            dialogueStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 24,
                wordWrap = true,
                normal = { textColor = new Color(1f, 0.98f, 0.94f) }
            };
            controlsStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                wordWrap = true,
                normal = { textColor = Color.white }
            };
            tutorialStepStyle = new GUIStyle(controlsStyle)
            {
                fontSize = 15,
                alignment = TextAnchor.MiddleLeft
            };
            tutorialButtonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold
            };
            tutorialSkipStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 15
            };
            tutorialButtonStyle.hover = tutorialButtonStyle.normal;
            tutorialButtonStyle.active = tutorialButtonStyle.normal;
            tutorialButtonStyle.focused = tutorialButtonStyle.normal;
            tutorialSkipStyle.hover = tutorialSkipStyle.normal;
            tutorialSkipStyle.active = tutorialSkipStyle.normal;
            tutorialSkipStyle.focused = tutorialSkipStyle.normal;
            sectionStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(1f, 0.82f, 0.48f) }
            };
            tooltipStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Italic,
                wordWrap = false,
                clipping = TextClipping.Clip,
                normal = { textColor = new Color(0.86f, 0.93f, 1f) }
            };
            panelStyle = new GUIStyle(GUI.skin.box)
            {
                normal = { background = CreateArabicPanelTexture() },
                border = new RectOffset(8, 8, 8, 8)
            };
            inventorySlotStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                wordWrap = true,
                alignment = TextAnchor.MiddleCenter
            };
            selectedInventorySlotStyle = new GUIStyle(inventorySlotStyle)
            {
                fontStyle = FontStyle.Bold
            };
            objectiveInventorySlotStyle = new GUIStyle(inventorySlotStyle)
            {
                fontStyle = FontStyle.Bold
            };
            Texture2D woodSign = CreateWoodSignTexture(new Color(0.33f, 0.21f, 0.12f), new Color(0.19f, 0.11f, 0.06f), new Color(0.86f, 0.69f, 0.33f));
            Texture2D goldenSign = CreateWoodSignTexture(new Color(0.66f, 0.45f, 0.17f), new Color(0.44f, 0.28f, 0.09f), new Color(1f, 0.94f, 0.64f));
            RectOffset signBorder = new RectOffset(10, 10, 10, 10);
            inventorySlotStyle.border = signBorder;
            selectedInventorySlotStyle.border = signBorder;
            objectiveInventorySlotStyle.border = signBorder;
            Texture2D stoneSign = CreateStoneSignTexture(new Color(0.44f, 0.46f, 0.48f), new Color(0.2f, 0.22f, 0.24f), new Color(0.84f, 0.72f, 0.42f));
            actionSlotStyle = new GUIStyle(inventorySlotStyle)
            {
                border = signBorder,
                normal = new GUIStyleState { background = stoneSign, textColor = Color.white }
            };
            actionSlotStyle.hover = actionSlotStyle.normal;
            actionSlotStyle.active = actionSlotStyle.normal;
            actionSlotStyle.focused = actionSlotStyle.normal;
            inventorySlotStyle.normal = new GUIStyleState
            {
                background = woodSign,
                textColor = Color.white
            };
            inventorySlotStyle.hover = inventorySlotStyle.normal;
            inventorySlotStyle.active = inventorySlotStyle.normal;
            inventorySlotStyle.focused = inventorySlotStyle.normal;
            GUIStyleState selectedState = new GUIStyleState
            {
                background = goldenSign,
                textColor = Color.white
            };
            selectedInventorySlotStyle.normal = selectedState;
            selectedInventorySlotStyle.hover = selectedState;
            selectedInventorySlotStyle.active = selectedState;
            selectedInventorySlotStyle.focused = selectedState;
            objectiveInventorySlotStyle.normal = selectedState;
            objectiveInventorySlotStyle.hover = selectedState;
            objectiveInventorySlotStyle.active = selectedState;
            objectiveInventorySlotStyle.focused = selectedState;
            movingInventorySlotStyle = new GUIStyle(inventorySlotStyle)
            {
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(1f, 0.82f, 0.35f) }
            };
            GUIStyle[] buttonStyles =
            {
                tutorialButtonStyle,
                tutorialSkipStyle,
                inventorySlotStyle,
                actionSlotStyle,
                selectedInventorySlotStyle,
                objectiveInventorySlotStyle,
                movingInventorySlotStyle
            };
            foreach (GUIStyle buttonStyle in buttonStyles)
            {
                buttonStyle.hover = buttonStyle.normal;
                buttonStyle.active = buttonStyle.normal;
                buttonStyle.focused = buttonStyle.normal;
            }
            guideLineStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                wordWrap = true,
                normal = { textColor = new Color(0.98f, 0.95f, 0.88f) }
            };
            objectiveTickStyle = new GUIStyle(hintStyle)
            {
                fontSize = 26,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(1f, 0.88f, 0.4f) }
            };
            Font hudFont = Resources.Load<Font>("Fonts/Prata-Regular");
            meterLabelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 17,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };
            meterValueStyle = new GUIStyle(meterLabelStyle)
            {
                fontSize = 17,
                alignment = TextAnchor.MiddleRight
            };
            objectiveHudStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                wordWrap = true,
                normal = { textColor = new Color(1f, 0.98f, 0.9f) }
            };
            objectiveScrollStyle = new GUIStyle(objectiveHudStyle)
            {
                fontSize = 13,
                wordWrap = true,
                alignment = TextAnchor.MiddleLeft
            };
            objectiveScrollShadowStyle = new GUIStyle(objectiveScrollStyle)
            {
                normal = { textColor = new Color(0f, 0f, 0f, 0.78f) }
            };
            maxInventoryStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 19,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.red }
            };
            if (hudFont != null)
            {
                meterLabelStyle.font = hudFont;
                meterValueStyle.font = hudFont;
            }
            eventTitleStyle = new GUIStyle(titleStyle)
            {
                fontSize = 26,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(1f, 0.88f, 0.5f) }
            };
            eventBannerStyle = new GUIStyle(dialogueStyle)
            {
                fontSize = 24,
                normal = { textColor = Color.white }
            };
            endTitleStyle = new GUIStyle(titleStyle)
            {
                fontSize = 32,
                alignment = TextAnchor.MiddleCenter
            };
            Color shadowInk = new Color(0f, 0f, 0f, 0.78f);
            hintShadowStyle = new GUIStyle(hintStyle) { normal = { textColor = shadowInk } };
            dialogueShadowStyle = new GUIStyle(dialogueStyle) { normal = { textColor = shadowInk } };
            objectiveShadowStyle = new GUIStyle(objectiveHudStyle) { normal = { textColor = shadowInk } };
            eventTitleShadowStyle = new GUIStyle(eventTitleStyle) { normal = { textColor = shadowInk } };
            eventBannerShadowStyle = new GUIStyle(eventBannerStyle) { normal = { textColor = shadowInk } };
            meterLabelShadowStyle = new GUIStyle(meterLabelStyle) { normal = { textColor = shadowInk } };
            meterValueShadowStyle = new GUIStyle(meterValueStyle) { normal = { textColor = shadowInk } };
            GUIStyle[] stableStyles =
            {
                titleStyle, brandStyle, hintStyle, dialogueStyle, controlsStyle,
                tutorialButtonStyle, tutorialSkipStyle, tutorialStepStyle, sectionStyle,
                tooltipStyle, objectiveTickStyle, guideLineStyle, hintShadowStyle,
                dialogueShadowStyle, objectiveShadowStyle, eventTitleShadowStyle,
                eventBannerShadowStyle, meterLabelShadowStyle, meterValueShadowStyle,
                panelStyle, inventorySlotStyle, actionSlotStyle, selectedInventorySlotStyle,
                objectiveInventorySlotStyle, movingInventorySlotStyle, meterLabelStyle,
                meterValueStyle, objectiveHudStyle, objectiveScrollStyle,
                objectiveScrollShadowStyle, maxInventoryStyle, eventTitleStyle,
                eventBannerStyle, endTitleStyle
            };
            foreach (GUIStyle style in stableStyles)
            {
                style.hover = style.normal;
                style.active = style.normal;
                style.focused = style.normal;
                style.onHover = style.onNormal;
                style.onActive = style.onNormal;
                style.onFocused = style.onNormal;
            }
        }

        DrawEventOverlays();

        if (vehicleMode == VehicleMode.OnFoot && Time.time < objectiveFocusUntil && !helpOpen && !tailorOpen)
        {
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), GetVignetteTexture());
        }

        bool showHelpButtons = !helpOpen && !tailorOpen && !controlsOpen && !gameplayEnded;
        float helpButtonHeight = 46f;
        float howToWidth = 56f;
        float needHelpWidth = Mathf.Min(152f, Screen.width * 0.32f);
        Rect howToButton = new Rect(Mathf.Max(8f, Screen.width - howToWidth - 12f), 12f, howToWidth, helpButtonHeight);
        Rect needHelpButton = new Rect(Mathf.Max(8f, howToButton.x - needHelpWidth - 8f), 12f, needHelpWidth, helpButtonHeight);
        if (showHelpButtons && GUI.Button(howToButton, "?", inventorySlotStyle))
        {
            helpPanelMode = 0;
            helpOpen = true;
        }
        if (showHelpButtons && GUI.Button(needHelpButton, "NEED HELP", inventorySlotStyle))
        {
            helpPanelMode = 1;
            helpOpen = true;
        }

        if (helpOpen)
        {
            DrawHelpPanel();
            DrawDayEndFade();
            return;
        }

        if (tailorOpen)
        {
            DrawTailorPanel();
            DrawDayEndFade();
            return;
        }

        if (tutorialOpen && activeEvent == WeatherEvent.None
            && (string.IsNullOrEmpty(warningText) || Time.time >= warningUntil)
            && (string.IsNullOrEmpty(chiefBannerText) || Time.time >= chiefBannerUntil)
            && (string.IsNullOrEmpty(eventFooterText) || Time.time >= eventFooterUntil)
            && (string.IsNullOrEmpty(notification) || Time.time >= notificationUntil))
        {
            DrawTutorialBanner();
        }

        float brandWidth = Mathf.Min(260f, Screen.width - 44f);
        Rect brand = new Rect(22f, 20f, brandWidth, 48f);
        GUI.Box(brand, GUIContent.none, panelStyle);
        GUI.Label(new Rect(brand.x + 12f, brand.y + 8f, brand.width - 24f, 32f), "JOURNEY OF DUST", brandStyle);
        bool topOverlayVisible = activeEvent != WeatherEvent.None
            || (!string.IsNullOrEmpty(warningText) && Time.time < warningUntil)
            || (!string.IsNullOrEmpty(eventFooterText) && Time.time < eventFooterUntil)
            || (!string.IsNullOrEmpty(chiefBannerText) && Time.time < chiefBannerUntil)
            || (!string.IsNullOrEmpty(notification) && Time.time < notificationUntil);
        if (Screen.width >= 700f && !topOverlayVisible)
        {
            Rect controlsHint = new Rect(22f, 70f, 244f, 34f);
            GUI.Box(controlsHint, GUIContent.none, panelStyle);
            DrawLabelWithShadow(new Rect(34f, 75f, 222f, 26f), "TAB - CONTROLS", hintStyle, hintShadowStyle);
        }
        if (gameplayEnded)
        {
            DrawDayEndFade();
            DrawEndSummary();
            return;
        }

        if (controlsOpen)
        {
            DrawControlsMenu();
            DrawDayEndFade();
            return;
        }

        bool chiefDialogueVisible = !string.IsNullOrEmpty(chiefBannerText) && Time.time < chiefBannerUntil;

        if (wifeDialogueLine >= 0)
        {
            float dialogueWidth = Mathf.Min(Screen.width - 48f, 620f);
            float dialogueX = (Screen.width - dialogueWidth) * 0.5f;
            float dialogueY = Screen.height * 0.48f;
            GUIStyle centeredTitle = new GUIStyle(titleStyle) { alignment = TextAnchor.MiddleCenter };
            GUIStyle centeredDialogue = new GUIStyle(dialogueStyle) { alignment = TextAnchor.MiddleCenter };
            GUIStyle centeredHint = new GUIStyle(hintStyle) { alignment = TextAnchor.MiddleCenter };
            GUI.Box(new Rect(dialogueX - 18f, dialogueY - 14f, dialogueWidth + 36f, 150f), GUIContent.none, panelStyle);
            DrawLabelWithShadow(new Rect(dialogueX, dialogueY, dialogueWidth, 36f), "WIFE", centeredTitle, eventTitleShadowStyle);
            DrawLabelWithShadow(new Rect(dialogueX, dialogueY + 40f, dialogueWidth, 80f), WifeDialogue[wifeDialogueLine], centeredDialogue, dialogueShadowStyle);
            if (Input.touchSupported || Application.isMobilePlatform)
            {
                float continueWidth = Mathf.Max(104f, Mathf.Min(184f, Screen.width - 214f));
                Rect continueDialogue = new Rect(12f, dialogueY + 110f, continueWidth, 52f);
                if (GUI.Button(continueDialogue, "CONTINUE", selectedInventorySlotStyle)) mobileInteractPressed = true;
            }
            else
            {
                GUI.Label(new Rect(dialogueX, dialogueY + 108f, dialogueWidth, 24f), "PRESS ENTER", centeredHint);
            }
        }
        else if (!inventoryOpen && !cropInfoOpen && vehicleMode == VehicleMode.OnFoot && IsNearHomeDoor())
        {
            DrawPrompt(insideHome ? "Press 'E' to leave the house." : "Press 'E' to open the door.");
        }
        else if (!inventoryOpen && !cropInfoOpen && vehicleMode == VehicleMode.OnFoot && nearestPickup >= 0)
        {
            FarmPickup pickup = farmPickups[nearestPickup];
            DrawPrompt($"Press 'E' to {(pickup.Taken && Array.IndexOf(inventory, pickup.Type) >= 0 ? "put back" : "collect")} {pickup.DisplayName}.");
        }
        else if (!inventoryOpen && !cropInfoOpen && vehicleMode == VehicleMode.OnFoot && FindNearestMatureCrop() != null)
        {
            DrawPrompt("Press 'E' to harvest your mature crop.");
        }
        else if (!inventoryOpen && !cropInfoOpen && vehicleMode == VehicleMode.OnFoot && nearestVillageInteraction >= 0)
        {
            VillageInteraction interaction = villageInteractions[nearestVillageInteraction];
            string prompt = interaction.IsOpen
                ? interaction.ClosePrompt
                : interaction.Prompt;
            DrawPrompt(prompt);
        }
        else if (!inventoryOpen && !cropInfoOpen && vehicleMode == VehicleMode.OnFoot && IsChiefInRange())
        {
            DrawPrompt("Press 'E' to talk to the village chief.");
        }
        else if (!inventoryOpen && !cropInfoOpen && vehicleMode == VehicleMode.OnFoot && IsWifeInRange())
        {
            DrawPrompt("Press 'E' to talk to your wife.");
        }
        else if (!inventoryOpen && !cropInfoOpen && vehicleMode == VehicleMode.OnFoot && IsFarmerNearVehicle())
        {
            DrawPrompt("Press 'Q' to get back in the car.");
        }

        bool showingObjectiveCompletion = !string.IsNullOrEmpty(objectiveCompletionText)
            && Time.time < objectiveCompletionUntil;
        if (vehicleMode == VehicleMode.OnFoot && wifeDialogueLine < 0 && !chiefDialogueVisible && !inventoryOpen && !cropInfoOpen)
        {
            bool mobileObjective = Input.touchSupported || Application.isMobilePlatform;
            float objectiveWidth = Mathf.Min(220f, Screen.width - 28f);
            float objectiveHeight = showingObjectiveCompletion ? (mobileObjective ? 88f : 70f) : 52f;
            float objectiveX = Screen.width - objectiveWidth - 12f;
            float objectiveY = Screen.height - 230f;
            if (mobileObjective)
            {
                bool mobileLandscape = Screen.width >= Screen.height;
                objectiveY = mobileLandscape
                    ? (activeEvent != WeatherEvent.None ? Screen.height - 90f : 160f)
                    : Mathf.Max(160f, Screen.height - 390f);
                objectiveX = 12f;
                objectiveWidth = Mathf.Max(104f, Mathf.Min(184f, Screen.width - 214f));
            }
            Rect objective = new Rect(objectiveX, objectiveY, objectiveWidth, objectiveHeight);
            Color previousGuiColor = GUI.color;
            if (showingObjectiveCompletion)
            {
                float remaining = objectiveCompletionUntil - Time.time;
                float alpha = Mathf.Clamp01(remaining / ObjectiveFadeDuration);
                GUI.color = new Color(previousGuiColor.r, previousGuiColor.g, previousGuiColor.b, previousGuiColor.a * alpha);
            }
            if (showingObjectiveCompletion)
            {
                GUI.Box(objective, GUIContent.none, panelStyle);
                GUI.Label(new Rect(objective.x + 8f, objective.y + 1f, 30f, 30f), "\u2713", objectiveTickStyle);
                DrawLabelWithShadow(new Rect(objective.x + 38f, objective.y + 4f, objective.width - 46f, 28f),
                    "DONE!", objectiveHudStyle, objectiveShadowStyle);
                GUI.color = previousGuiColor;
                string nextObjective = GetCurrentObjectiveText();
                Rect nextRect = mobileObjective
                    ? new Rect(objective.x, objective.y + 33f, objective.width, 52f)
                    : new Rect(objective.x + 30f, objective.y + 31f, objective.width - 30f, 36f);
                DrawScrollableObjectiveText(
                    new Rect(nextRect.x + 10f, nextRect.y + 2f, nextRect.width - 20f, nextRect.height - 4f),
                    "NEXT: " + nextObjective);
            }
            else
            {
                GUI.Box(objective, GUIContent.none, panelStyle);
                DrawScrollableObjectiveText(
                    new Rect(objective.x + 10f, objective.y + 8f, objective.width - 20f, objective.height - 12f),
                    "OBJECTIVE: " + GetCurrentObjectiveText());
            }
            GUI.color = previousGuiColor;
        }

        if (vehicleMode == VehicleMode.OnFoot)
        {
            if (wifeDialogueLine < 0 && !inventoryOpen && !chiefDialogueVisible)
            {
                DrawSelectedItemBar();
            }

            DrawHotbar();
            if (inventoryOpen)
            {
                DrawBackpack();
            }
        }

        if (!helpOpen && !controlsOpen && !gameplayEnded && IsNightTime())
        {
            float nightWidth = Mathf.Min(500f, Screen.width - 32f);
            Rect nightRect = new Rect((Screen.width - nightWidth) * 0.5f, 128f, nightWidth, 92f);
            GUI.Box(nightRect, GUIContent.none, panelStyle);
            GUIStyle nightStyle = new GUIStyle(hintStyle) { alignment = TextAnchor.MiddleCenter };
            DrawLabelWithShadow(new Rect(nightRect.x + 8f, nightRect.y + 8f, nightRect.width - 16f, 30f),
                "It's night - rest to start the next day", nightStyle, hintShadowStyle);
            Rect restButton = new Rect(nightRect.x + (nightRect.width - 190f) * 0.5f, nightRect.y + 40f, 190f, 42f);
            if (GUI.Button(restButton, "REST UNTIL MORNING", selectedInventorySlotStyle))
            {
                RestartDay();
                return;
            }
        }

        bool notificationVisible = !string.IsNullOrEmpty(notification) && Time.time < notificationUntil;
        bool eventMessageVisible = activeEvent != WeatherEvent.None
            || (!string.IsNullOrEmpty(warningText) && Time.time < warningUntil)
            || (!string.IsNullOrEmpty(eventFooterText) && Time.time < eventFooterUntil);
        if (vehicleMode == VehicleMode.OnFoot && cropInfoAvailable && !cropInfoOpen && wifeDialogueLine < 0
            && !chiefDialogueVisible && !eventMessageVisible && !notificationVisible && !tutorialOpen && Screen.height >= 520f)
        {
            float meterWidth = Mathf.Min(192f, Screen.width * 0.5f - 4f);
            float leftAreaWidth = Screen.width - meterWidth - 32f;
            float infoWidth = Mathf.Clamp(leftAreaWidth - 24f, 104f, 160f);
            Rect infoButton = new Rect(12f, 102f, infoWidth, 46f);
            if (GUI.Button(infoButton, "[SEED] INFO", inventorySlotStyle))
            {
                cropInfoOpen = true;
            }
        }

        if (cropInfoOpen)
        {
            DrawCropInfoMenu();
        }

        if (!cropInfoOpen && !chiefDialogueVisible && wifeDialogueLine < 0 && !inventoryOpen)
        {
            DrawSurvivalMeters();
        }

        if (!string.IsNullOrEmpty(notification) && Time.time < notificationUntil)
        {
            bool longMessage = notification.Length > 60;
            bool eventOverlayVisible = activeEvent != WeatherEvent.None
                || (!string.IsNullOrEmpty(warningText) && Time.time < warningUntil)
                || (!string.IsNullOrEmpty(eventFooterText) && Time.time < eventFooterUntil)
                || chiefDialogueVisible;
            if (!eventOverlayVisible || notificationIsCropLoss)
            {
                float metersWidth = Mathf.Min(192f, Screen.width * 0.5f - 4f);
                float leftAreaWidth = Screen.width - metersWidth - 32f;
                float noticeWidth = notificationIsCropLoss
                    ? Mathf.Min(420f, Screen.width - 24f)
                    : Mathf.Min(longMessage ? 330f : 280f, leftAreaWidth);
                float noticeHeight = notificationIsCropLoss
                    ? 58f
                    : leftAreaWidth < 220f ? 48f : longMessage ? 58f : 30f;
                float noticeX = notificationIsCropLoss
                    ? (Screen.width - noticeWidth) * 0.5f
                    : (leftAreaWidth - noticeWidth) * 0.5f;
                float noticeY = notificationIsCropLoss && eventOverlayVisible ? 252f : 86f;
                Rect notice = new Rect(noticeX, noticeY, noticeWidth, noticeHeight);
                if (notificationIsCropLoss && eventOverlayVisible)
                {
                    GUI.Box(notice, GUIContent.none, panelStyle);
                }
                GUIStyle noticeStyle = new GUIStyle(longMessage ? dialogueStyle : notification == "MAX INVENTORY" ? maxInventoryStyle : hintStyle)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontStyle = FontStyle.Italic,
                    fontSize = notificationIsCropLoss ? 17 : Mathf.Min(leftAreaWidth < 220f ? 14 : 18, longMessage ? dialogueStyle.fontSize : hintStyle.fontSize),
                    wordWrap = true
                };
                GUIStyle noticeShadow = new GUIStyle(noticeStyle) { normal = { textColor = new Color(0f, 0f, 0f, 0.78f) } };
                DrawLabelWithShadow(notice, notification, noticeStyle, noticeShadow);
            }
        }

        if ((Input.touchSupported || Application.isMobilePlatform) && wifeDialogueLine < 0 && !chiefDialogueVisible)
        {
#if !UNITY_WEBGL || UNITY_EDITOR
            if (Screen.height > Screen.width)
            {
                GUI.Box(new Rect(Screen.width * 0.04f, Mathf.Max(270f, Screen.height - 270f), 112f, 112f), "MOVE", inventorySlotStyle);
            }
#endif
            bool mobileLandscape = Screen.width >= Screen.height;
            Rect cameraButton = mobileLandscape
                ? new Rect(12f, Screen.height - 140f, Mathf.Max(104f, Mathf.Min(184f, Screen.width - 214f)), 42f)
                : new Rect(Screen.width - 138f, Screen.height - 216f, 126f, 62f);
            if (vehicleMode == VehicleMode.OnFoot && GUI.Button(cameraButton, "[CAM] VIEW", inventorySlotStyle))
            {
                firstPersonView = !firstPersonView;
                cameraVelocity = Vector3.zero;
                UpdateFarmerVisibility();
            }
            if (vehicleMode == VehicleMode.OnFoot)
            {
                Rect action = new Rect(Screen.width - 196f, Screen.height - 130f, 180f, 54f);
                if (IsFarmerNearVehicle())
                {
                    mobileWaterButtonHeld = false;
                    if (GUI.Button(action, "[CAR] ENTER CAR", actionSlotStyle)) mobileGetInOutPressed = true;
                }
                else if (IsNearWell() && IsSelected(FarmItemType.WateringCan))
                {
                    mobileWaterButtonHeld = false;
                    if (GUI.Button(action, "[WELL] REFILL WATER", actionSlotStyle)) mobileInteractPressed = true;
                }
                else if (IsSelected(FarmItemType.WateringCan))
                {
                    mobileWaterButtonHeld = GUI.RepeatButton(action, "[DROP] WATER", selectedInventorySlotStyle);
                }
                else
                {
                    mobileWaterButtonHeld = false;
                    string actionLabel = IsNearHomeDoor() ? "[DOOR] ENTER / EXIT" : nearestPickup >= 0 ? "[BOX] COLLECT" : FindNearestMatureCrop() != null ? "[BASKET] HARVEST" : nearestVillageInteraction >= 0 ? "[DOOR] USE" : "[E] INTERACT";
                    if (GUI.Button(action, actionLabel, actionSlotStyle)) mobileInteractPressed = true;
                }
            }
            else if (vehicleMode == VehicleMode.Driving)
            {
                if (GUI.Button(new Rect(Screen.width - 196f, Screen.height - 130f, 180f, 54f), "GET OUT OF CAR", selectedInventorySlotStyle)) mobileGetInOutPressed = true;
            }
        }
        else if (!(Input.touchSupported || Application.isMobilePlatform) && vehicleMode == VehicleMode.Driving)
        {
            Rect exitButton = new Rect(Mathf.Max(12f, Screen.width - 236f), Screen.height - 68f, Mathf.Min(224f, Screen.width - 24f), 54f);
            if (GUI.Button(exitButton, "GET OUT OF CAR", selectedInventorySlotStyle)) mobileGetInOutPressed = true;
        }

        if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape)
        {
            Application.Quit();
        }

        DrawDayEndFade();
    }

    private void UpdateGameplayClock(float deltaTime)
    {
        if (gameplayEnded)
        {
            return;
        }

        if (gameplayElapsedSeconds < GameDayDuration)
        {
            gameplayElapsedSeconds = Mathf.Min(GameDayDuration, gameplayElapsedSeconds + deltaTime);
            UpdateDaySky();
        }
        else
        {
            dayEndFadeElapsed += deltaTime;
            if (dayEndFadeElapsed >= DayEndFadeDuration)
            {
                gameplayEnded = true;
                driveSpeed = 0f;
                throttleInput = 0f;
                steeringInput = 0f;
                BeginEndingCutscene();
            }
        }
    }

    private void BeginEndingCutscene()
    {
        endingCutsceneElapsed = 0f;
        endingSunriseActive = playerWon;
        endingActorsSeated = false;
        endingCameraStaged = false;
        helpOpen = false;
        controlsOpen = false;
        inventoryOpen = false;
        cropInfoOpen = false;
        tailorOpen = false;
        warningText = null;
        chiefBannerText = null;
        eventFooterText = null;
        eventBannerTitle = null;
        notification = null;
        notificationIsCropLoss = false;
        notificationUntil = 0f;
        cropLossNotifications.Clear();

        if (activeEvent != WeatherEvent.None)
        {
            EndWeatherEvent();
        }

        Transform world = transform.Find(GeneratedRootName);
        if (world == null || farmer == null || villageChief == null || sceneCamera == null)
        {
            Debug.LogError("Unable to stage the 10 PM ending cutscene because a required scene object is missing.");
            return;
        }

        RestoreChief();
        if (farmerController != null)
        {
            farmerController.enabled = false;
        }
        farmer.Root.gameObject.SetActive(true);
        firstPersonView = false;
        UpdateFarmerVisibility();
        vehicleMode = VehicleMode.OnFoot;
        insideHome = false;
        enteringHome = false;

        float sceneX;
        float sceneZ;
        float cameraHeight;
        float cameraDistance;
        if (playerWon)
        {
            sceneX = 6f;
            sceneZ = 82.1f;
            cameraHeight = 3.4f;
            cameraDistance = 11.5f;
            endingFarmerTargetLocalPosition = new Vector3(
                sceneX - 0.72f,
                GetTerrainHeight(sceneX - 0.72f, sceneZ),
                sceneZ);
            endingChiefTargetLocalPosition = new Vector3(
                sceneX + 0.72f,
                GetTerrainHeight(sceneX + 0.72f, sceneZ),
                sceneZ);
            endingChiefStartLocalPosition = new Vector3(
                sceneX - 4.6f,
                GetTerrainHeight(sceneX - 4.6f, sceneZ),
                sceneZ - 0.4f);
        }
        else
        {
            sceneX = HomeX;
            sceneZ = HomeZ - 4.7f;
            cameraHeight = 3.4f;
            cameraDistance = 14f;
            float farmerGround = GetTerrainHeight(HomeX - 0.62f, sceneZ);
            float chiefGround = GetTerrainHeight(HomeX + 0.62f, sceneZ);
            endingFarmerTargetLocalPosition = new Vector3(HomeX - 0.62f, farmerGround + 0.18f, sceneZ);
            endingChiefTargetLocalPosition = new Vector3(HomeX + 0.62f, chiefGround + 0.18f, sceneZ);
            endingChiefStartLocalPosition = new Vector3(
                HomeX - 5f,
                GetTerrainHeight(HomeX - 5f, sceneZ),
                sceneZ);
        }

        farmer.Root.localPosition = endingFarmerTargetLocalPosition;
        farmer.Root.localRotation = Quaternion.Euler(0f, 180f, 0f);
        villageChief.Root.localPosition = endingChiefStartLocalPosition;
        villageChief.Root.localRotation = Quaternion.Euler(0f, 180f, 0f);
        if (playerWon)
        {
            Transform nameTag = world.Find("Village chief name tag");
            if (nameTag != null)
            {
                nameTag.gameObject.SetActive(false);
            }
            Transform staff = world.Find("Village chief staff");
            if (staff != null)
            {
                staff.gameObject.SetActive(false);
            }
        }
        if (!playerWon)
        {
            PositionEndingFamily(world);
        }
        farmer.LeftLeg.localRotation = Quaternion.identity;
        farmer.RightLeg.localRotation = Quaternion.identity;
        farmer.LeftArm.localRotation = Quaternion.identity;
        farmer.RightArm.localRotation = Quaternion.identity;
        villageChief.LeftLeg.localRotation = Quaternion.identity;
        villageChief.RightLeg.localRotation = Quaternion.identity;
        villageChief.LeftArm.localRotation = Quaternion.identity;
        villageChief.RightArm.localRotation = Quaternion.identity;

        if (!playerWon)
        {
            CreateProtectionBox(
                world,
                "Ending doorstep",
                LoadMaterial("HouseWall"),
                new Vector3(HomeX, GetTerrainHeight(HomeX, sceneZ) + 0.09f, sceneZ),
                new Vector3(3.2f, 0.18f, 0.85f));
        }

        Vector3 cameraPosition = world.TransformPoint(new Vector3(
            sceneX,
            GetTerrainHeight(sceneX, sceneZ) + cameraHeight,
            sceneZ - cameraDistance));
        Vector3 cameraTarget = world.TransformPoint(new Vector3(
            sceneX,
            GetTerrainHeight(sceneX, sceneZ) + 1.35f,
            sceneZ));
        sceneCamera.transform.position = cameraPosition;
        sceneCamera.transform.rotation = Quaternion.LookRotation(cameraTarget - cameraPosition);
        sceneCamera.fieldOfView = 52f;
        endingCameraStartPosition = sceneCamera.transform.position;
        endingCameraSkyPosition = endingCameraStartPosition + Vector3.up * (playerWon ? 10f : 8f);
        endingCameraStartRotation = sceneCamera.transform.rotation;
        endingCameraStaged = true;

        if (endingSunriseActive)
        {
            UpdateDaySky();
        }
    }

    private void PositionEndingFamily(Transform world)
    {
        SetEndingFamilyMember(wife, HomeX - 4f, HomeZ - 5.7f);
        for (int i = 0; i < villagers.Count; i++)
        {
            VillagerRig member = villagers[i];
            if (member == null || member.Root == null)
            {
                continue;
            }

            if (member.Root.name == "Daughter waiting")
            {
                SetEndingFamilyMember(member, HomeX - 2.8f, HomeZ - 5.7f);
            }
            else if (member.Root.name == "Son waiting")
            {
                SetEndingFamilyMember(member, HomeX + 4.1f, HomeZ - 5.7f);
            }
        }

        SetEndingFamilyGroundItem(world, "Wife empty serving bowl", HomeX - 4f, HomeZ - 6f, 0.08f);
        SetEndingFamilyGroundItem(world, "Daughter empty bowl", HomeX - 2.8f, HomeZ - 6f, 0.05f);
        SetEndingFamilyGroundItem(world, "Son empty bowl", HomeX + 4.1f, HomeZ - 6f, 0.05f);
        Transform waitingLabel = world.Find("Family waiting label");
        if (waitingLabel != null)
        {
            waitingLabel.gameObject.SetActive(false);
        }
    }

    private static void SetEndingFamilyMember(VillagerRig member, float x, float z)
    {
        if (member == null || member.Root == null)
        {
            return;
        }

        member.Root.localPosition = new Vector3(x, GetTerrainHeight(x, z), z);
        member.Root.localRotation = Quaternion.Euler(0f, 180f, 0f);
    }

    private static void SetEndingFamilyGroundItem(Transform world, string name, float x, float z, float height)
    {
        Transform item = world.Find(name);
        if (item != null)
        {
            item.localPosition = new Vector3(x, GetTerrainHeight(x, z) + height, z);
        }
    }

    private void UpdateEndingCutscene(float deltaTime)
    {
        endingCutsceneElapsed += deltaTime;
        if (endingSunriseActive)
        {
            UpdateDaySky();
        }

        if (villageChief == null || villageChief.Root == null)
        {
            return;
        }

        float approachProgress = Mathf.SmoothStep(
            0f,
            1f,
            Mathf.Clamp01((endingCutsceneElapsed - 0.7f) / EndingChiefArrivalDuration));
        villageChief.Root.localPosition = Vector3.Lerp(
            endingChiefStartLocalPosition,
            endingChiefTargetLocalPosition,
            approachProgress);
        float walkSwing = Mathf.Sin(endingCutsceneElapsed * 8f) * 20f * (1f - approachProgress);
        villageChief.LeftLeg.localRotation = Quaternion.Euler(walkSwing, 0f, 0f);
        villageChief.RightLeg.localRotation = Quaternion.Euler(-walkSwing, 0f, 0f);
        villageChief.LeftArm.localRotation = Quaternion.Euler(-walkSwing * 0.65f, 0f, 0f);

        if (playerWon)
        {
            float gesture = endingCutsceneElapsed < 5.2f ? 1f : endingCutsceneElapsed < EndingWinCameraMoveStart ? 0.45f : 0f;
            villageChief.RightArm.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(0f, 48f, gesture));
        }
        else if (!endingActorsSeated && approachProgress >= 1f)
        {
            farmer.LeftLeg.localRotation = Quaternion.Euler(-78f, 0f, 0f);
            farmer.RightLeg.localRotation = Quaternion.Euler(-78f, 0f, 0f);
            villageChief.LeftLeg.localRotation = Quaternion.Euler(-78f, 0f, 0f);
            villageChief.RightLeg.localRotation = Quaternion.Euler(-78f, 0f, 0f);
            villageChief.RightArm.localRotation = Quaternion.Euler(0f, 0f, 68f);
            endingActorsSeated = true;
        }

        if (!endingCameraStaged || sceneCamera == null)
        {
            return;
        }

        float cameraMoveStart = playerWon ? EndingWinCameraMoveStart : EndingFailureCameraMoveStart;
        float cameraProgress = Mathf.SmoothStep(
            0f,
            1f,
            Mathf.Clamp01((endingCutsceneElapsed - cameraMoveStart) / EndingCameraMoveDuration));
        sceneCamera.transform.position = Vector3.Lerp(
            endingCameraStartPosition,
            endingCameraSkyPosition,
            cameraProgress);
        Vector3 skyDirection = playerWon && sunLight != null
            ? -(sunLight.transform.rotation * Vector3.forward)
            : Vector3.up;
        Vector3 skyUp = Mathf.Abs(Vector3.Dot(skyDirection.normalized, Vector3.up)) > 0.95f
            ? Vector3.forward
            : Vector3.up;
        Quaternion skyRotation = Quaternion.LookRotation(skyDirection, skyUp);
        sceneCamera.transform.rotation = Quaternion.Slerp(
            endingCameraStartRotation,
            skyRotation,
            cameraProgress);
    }

    private string GetEndingFailureExplanation()
    {
        string events = weatherEventsExperienced.Count > 0
            ? string.Join(", ", weatherEventsExperienced.ToArray())
            : "no random events";
        string causes = cropLossCauses.Count > 0
            ? string.Join(", ", cropLossCauses.ToArray())
            : "the day's conditions";

        if (lostCropCount > 0)
        {
            return "You planted " + plantedCropCount + " crop(s), lost " + lostCropCount +
                " to " + causes + ", and harvested none. The day brought " + events +
                ". You had " + Mathf.RoundToInt(waterLitres).ToString("N0") + " L of water left at 10 PM.";
        }
        if (growingCrops.Count > 0)
        {
            return "You made it through " + events + ", but " + growingCrops.Count +
                " crop(s) were still growing at 10 PM, so none were ready to harvest. " +
                "You had " + Mathf.RoundToInt(waterLitres).ToString("N0") + " L of water left.";
        }
        if (plantedCropCount == 0)
        {
            return "No crops were planted before the 10 PM deadline. The events you faced were " +
                events + ", and " + Mathf.RoundToInt(waterLitres).ToString("N0") + " L of water remained.";
        }
        return "You planted " + plantedCropCount + " crop(s), but none remained to harvest by 10 PM. " +
            "The events you faced were " + events + ".";
    }

    private void DrawSurvivalMeters()
    {
        float hour24 = DayStartHour + gameplayElapsedSeconds / GameHourDuration;
        int wholeHour = Mathf.FloorToInt(hour24) % 24;
        int minutes = Mathf.FloorToInt((hour24 - Mathf.Floor(hour24)) * 60f);
        int displayHour = wholeHour % 12;
        if (displayHour == 0) displayHour = 12;

        bool hasCan = HasCollected(FarmItemType.WateringCan);
        bool canSelected = hasCan && IsSelected(FarmItemType.WateringCan);
        string[] labels = { "WATER", "CAN", "TIME" };
        string[] values =
        {
            $"{Mathf.RoundToInt(waterLitres):N0} / {Mathf.RoundToInt(WaterCapacityLitres):N0} L",
            !hasCan ? "NOT FOUND" : canSelected ? "READY" : "COLLECTED",
            $"{displayHour}:{minutes:00} {(wholeHour < 12 ? "AM" : "PM")}"
        };
        float[] fill = { waterLitres / WaterCapacityLitres, !hasCan ? 0f : canSelected ? 1f : 0.68f, gameplayElapsedSeconds / GameDayDuration };
        Color[] colors = { new Color(0.25f, 0.68f, 0.92f), new Color(0.46f, 0.78f, 0.48f), new Color(0.88f, 0.68f, 0.38f) };
        float width = Mathf.Min(330f, Screen.width * 0.68f - 4f);
        float x = Screen.width - width - 16f;
        float top = Screen.width < 620f ? 66f : 84f;
        for (int i = 0; i < labels.Length; i++)
        {
            DrawMeter(new Rect(x, top + i * 50f, width, 44f), labels[i], values[i], fill[i], colors[i]);
        }
    }

    private void DrawMeter(Rect rect, string label, string value, float fill, Color fillColor)
    {
        DrawLabelWithShadow(new Rect(rect.x + 2f, rect.y + 1f, rect.width * 0.24f, 24f), label, meterLabelStyle, meterLabelShadowStyle);
        DrawLabelWithShadow(new Rect(rect.x + rect.width * 0.26f, rect.y + 1f, rect.width * 0.72f - 2f, 24f), value, meterValueStyle, meterValueShadowStyle);

        Rect track = new Rect(rect.x + 2f, rect.y + 30f, rect.width - 4f, 7f);
        Color previousColor = GUI.color;
        GUI.color = new Color(0.78f, 0.69f, 0.52f, 0.26f);
        GUI.DrawTexture(track, Texture2D.whiteTexture);
        GUI.color = fillColor;
        GUI.DrawTexture(new Rect(track.x, track.y, track.width * Mathf.Clamp01(fill), track.height), Texture2D.whiteTexture);
        GUI.color = previousColor;
    }

    private void DrawScrollableObjectiveText(Rect viewport, string text)
    {
        float contentWidth = Mathf.Max(1f, viewport.width - 18f);
        float textHeight = objectiveScrollStyle.CalcHeight(new GUIContent(text), contentWidth);
        float contentHeight = Mathf.Max(viewport.height, textHeight + 4f);
        Rect content = new Rect(0f, 0f, contentWidth, contentHeight);
        objectiveScrollPosition = GUI.BeginScrollView(
            viewport,
            objectiveScrollPosition,
            content,
            false,
            contentHeight > viewport.height);
        DrawLabelWithShadow(
            new Rect(0f, 0f, contentWidth, contentHeight),
            text,
            objectiveScrollStyle,
            objectiveScrollShadowStyle);
        GUI.EndScrollView();
    }

    private string GetCurrentObjectiveText()
    {
        if (!hasExitedCar) return "Get out of the car";
        if (plantedCropCount == 0 && !HasCollectedSeedPacket()) return "Go to the Souq and pick seeds";
        if (growingCrops.Count == 0 && !playerWon) return "Back on farm, plant a seed";
        if (!hasWateredAnyCrop && !playerWon) return "Tap water to water crops";
        if (!event1Done) return activeEventNumber == 1 ? "Survive Event 1" : "Survive events and feed family";
        if (!event2Done) return activeEventNumber == 2 ? "Survive Event 2" : "Survive events and feed family";
        if (!playerWon) return "Harvest for your family";
        return "Family fed. Nice work!";
    }

    private bool IsNearSouq()
    {
        if (farmer == null || farmer.Root == null) return false;
        Vector3 position = farmer.Root.position;
        return Vector2.Distance(new Vector2(position.x, position.z), new Vector2(SouqCenterX, SouqCenterZ)) < 26f;
    }

    private void UpdateTutorial()
    {
        if (!tutorialOpen) return;
        switch (tutorialStep)
        {
            case 0:
                if (IsNearSouq()) tutorialStep = 1;
                break;
            case 1:
                if (HasCollectedSeedPacket()) tutorialStep = 2;
                break;
            case 2:
                if (growingCrops.Count > 0) tutorialStep = 3;
                break;
            case 3:
                if (hasWateredAnyCrop) tutorialStep = 4;
                break;
            case 4:
                if (playerWon) FinishTutorial();
                break;
            default:
                FinishTutorial();
                break;
        }

        if (tutorialOpen && tutorialStep >= TutorialSteps.Length)
        {
            FinishTutorial();
        }
    }

    private bool GetObjectiveMarkerTarget(out Vector3 target)
    {
        target = Vector3.zero;
        if (!hasExitedCar || farmer == null || farmer.Root == null) return false;
        if (plantedCropCount == 0 && !HasCollectedSeedPacket())
        {
            // Point at the souq entrance until the player is inside, then at the seed trays.
            bool inside = Mathf.Abs(farmer.Root.position.x - SouqCenterX) < 8.2f
                && Mathf.Abs(farmer.Root.position.z - SouqCenterZ) < 20f;
            Vector3 point = inside
                ? new Vector3(SouqCenterX, 0f, SouqCenterZ - 16.3f)
                : new Vector3(SouqCenterX + 9.6f, 0f, SouqCenterZ);
            point.y = GetTerrainHeight(point.x, point.z) + 0.09f;
            target = point;
            return true;
        }

        if (growingCrops.Count == 0 && !playerWon)
        {
            if (!HasCollected(FarmItemType.WateringCan))
            {
                target = new Vector3(34f, GetTerrainHeight(34f, 92.8f) + 0.09f, 92.8f);
                return true;
            }

            target = new Vector3(24f, GetTerrainHeight(24f, 99f) + 0.09f, 99f);
            return true;
        }

        GrowingCrop focus = null;
        if (!hasWateredAnyCrop)
        {
            foreach (GrowingCrop crop in growingCrops)
            {
                if (crop.Growth < 1f) { focus = crop; break; }
            }
        }
        if (focus == null)
        {
            foreach (GrowingCrop crop in growingCrops)
            {
                if (crop.Growth >= 1f) { focus = crop; break; }
            }
        }
        if (focus == null && growingCrops.Count > 0)
        {
            focus = growingCrops[0];
        }
        if (focus != null)
        {
            target = new Vector3(focus.Position.x, GetTerrainHeight(focus.Position.x, focus.Position.z) + 0.09f, focus.Position.z);
            return true;
        }

        if (plantedCropCount > 0 && playerWon)
        {
            target = new Vector3(HomeX, GetTerrainHeight(HomeX, HomeZ - 4.7f) + 0.09f, HomeZ - 4.7f);
            return true;
        }

        return false;
    }

    private void EnsureObjectiveMarker()
    {
        if (objectiveMarker != null) return;
        Transform world = transform.Find(GeneratedRootName);
        if (world == null) return;
        objectiveMarkerMaterial = new Material(LoadMaterial("Headlight"))
        {
            name = "Objective golden marker",
            color = new Color(1f, 0.78f, 0.28f)
        };
        objectiveMarker = new GameObject("Objective marker").transform;
        objectiveMarker.SetParent(world, false);
        CreateShape("Objective marker ring", objectiveMarker, objectiveMarkerMaterial, PrimitiveType.Cylinder, new Vector3(0f, 0.08f, 0f), new Vector3(1.8f, 0.03f, 1.8f));
        CreateShape("Objective marker beam", objectiveMarker, objectiveMarkerMaterial, PrimitiveType.Cylinder, new Vector3(0f, 1.3f, 0f), new Vector3(0.1f, 1.3f, 0.1f));
        CreateShape("Objective marker arrow", objectiveMarker, objectiveMarkerMaterial, PrimitiveType.Cube, new Vector3(0f, 2.6f, 0f), new Vector3(0.34f, 0.34f, 0.34f), new Vector3(0f, 45f, 45f));
        foreach (Collider collider in objectiveMarker.GetComponentsInChildren<Collider>(true))
        {
            collider.enabled = false;
        }
    }

    private void UpdateObjectiveMarker()
    {
        bool show = GetObjectiveMarkerTarget(out Vector3 target);
        if (!show)
        {
            if (objectiveMarker != null) objectiveMarker.gameObject.SetActive(false);
            return;
        }
        EnsureObjectiveMarker();
        if (objectiveMarker == null) return;
        objectiveMarker.gameObject.SetActive(true);
        objectiveMarker.position = target;
        float pulse = 1f + Mathf.Sin(Time.time * 4f) * 0.08f;
        Transform ring = objectiveMarker.Find("Objective marker ring");
        if (ring != null) ring.localScale = new Vector3(1.8f * pulse, 0.03f, 1.8f * pulse);
        Transform arrow = objectiveMarker.Find("Objective marker arrow");
        if (arrow != null)
        {
            arrow.localPosition = new Vector3(0f, 2.6f + Mathf.Sin(Time.time * 3f) * 0.2f, 0f);
            arrow.Rotate(Vector3.up, 90f * Time.deltaTime, Space.World);
        }
    }

    private void DrawDayEndFade()
    {
        if (gameplayElapsedSeconds < GameDayDuration)
        {
            return;
        }

        Color previousColor = GUI.color;
        float alpha = gameplayEnded
            ? 1f - Mathf.SmoothStep(
                0f,
                1f,
                Mathf.Clamp01((endingCutsceneElapsed - EndingFadeHoldDuration) / EndingFadeInDuration))
            : Mathf.Clamp01(dayEndFadeElapsed / DayEndFadeDuration);
        GUI.color = new Color(0f, 0f, 0f, alpha);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = previousColor;
    }

    private void DrawEventOverlays()
    {
        if (helpOpen || controlsOpen || cropInfoOpen || inventoryOpen || gameplayEnded)
        {
            return;
        }

        Color previousColor = GUI.color;
        float meterWidth = Mathf.Min(192f, Screen.width * 0.5f - 4f);
        float leftAreaWidth = Screen.width - meterWidth - 32f;

        bool warningVisible = !string.IsNullOrEmpty(warningText) && Time.time < warningUntil;
        bool chiefVisible = !string.IsNullOrEmpty(chiefBannerText) && Time.time < chiefBannerUntil;
        if (warningVisible && activeEvent == WeatherEvent.None)
        {
            float pulse = 0.78f + Mathf.Sin(Time.time * 9f) * 0.22f;
            float width = Mathf.Min(440f, leftAreaWidth);
            Rect warning = new Rect((leftAreaWidth - width) * 0.5f, 84f, width, 54f);
            GUI.color = new Color(1f, 0.72f + pulse * 0.2f, 0.3f, 0.96f);
            GUI.Box(warning, GUIContent.none, panelStyle);
            GUI.color = new Color(1f, 0.94f, 0.82f, 1f);
            GUIStyle warningStyle = new GUIStyle(eventTitleStyle)
            {
                fontSize = Mathf.Clamp(Mathf.FloorToInt(width / 19f), 13, 20),
                wordWrap = true
            };
            GUI.Label(new Rect(warning.x + 8f, warning.y + 6f, warning.width - 16f, 42f), warningText, warningStyle);
            GUI.color = previousColor;
        }

        if (activeEvent != WeatherEvent.None)
        {
            float width = Mathf.Min(470f, leftAreaWidth);
            Rect title = new Rect((leftAreaWidth - width) * 0.5f, 84f, width, 96f);
            GUI.Box(title, GUIContent.none, panelStyle);
            string subtitle = IsBadEvent(activeEvent) ? "  -  hold on, farmer" : "  -  the sky helps the farm";
            GUIStyle activeEventStyle = new GUIStyle(eventTitleStyle)
            {
                fontSize = Mathf.Clamp(Mathf.FloorToInt(width / 19f), 13, 22),
                wordWrap = true
            };
            DrawLabelWithShadow(new Rect(title.x + 8f, title.y + 6f, title.width - 16f, 40f), eventBannerTitle + subtitle, activeEventStyle, eventTitleShadowStyle);
            GUIStyle protectionHintStyle = new GUIStyle(hintStyle)
            {
                fontSize = Mathf.Min(hintStyle.fontSize, 14),
                wordWrap = true
            };
            DrawLabelWithShadow(new Rect(title.x + 10f, title.y + 48f, title.width - 20f, 42f), GetEventProtectionHint(activeEvent), protectionHintStyle, hintShadowStyle);

            if (activeEvent == WeatherEvent.PumpBroke && !pumpRepaired && !chiefVisible)
            {
                float buttonWidth = Mathf.Min(210f, leftAreaWidth);
                Rect repair = new Rect((leftAreaWidth - buttonWidth) * 0.5f, 188f, buttonWidth, 60f);
                Color oldBackground = GUI.backgroundColor;
                GUI.backgroundColor = new Color(1f, 0.45f, 0.3f, 1f);
                if (GUI.Button(repair, "REPAIR PUMP", tutorialButtonStyle))
                {
                    RepairPump();
                }
                GUI.backgroundColor = oldBackground;
            }
        }

        if (activeEvent == WeatherEvent.None && !warningVisible && !chiefVisible
            && !string.IsNullOrEmpty(eventFooterText) && Time.time < eventFooterUntil)
        {
            float width = Mathf.Min(440f, leftAreaWidth);
            Rect footer = new Rect((leftAreaWidth - width) * 0.5f, 86f, width, 52f);
            GUI.Box(footer, GUIContent.none, panelStyle);
            Color oldColor = GUI.color;
            GUI.color = new Color(1f, 0.78f, 0.52f, 1f);
            GUIStyle footerStyle = new GUIStyle(eventTitleStyle)
            {
                fontSize = Mathf.Clamp(Mathf.FloorToInt(width / 19f), 13, 20),
                wordWrap = true
            };
            GUI.Label(new Rect(footer.x + 8f, footer.y + 5f, footer.width - 16f, 42f), eventFooterText, footerStyle);
            GUI.color = oldColor;
        }

        if (chiefVisible && wifeDialogueLine < 0)
        {
            float width = Mathf.Min(620f, Screen.width - 48f);
            float x = (Screen.width - width) * 0.5f;
            float y = Mathf.Max(100f, (Screen.height - 94f) * 0.5f);
            GUIStyle centeredChiefTitle = new GUIStyle(sectionStyle) { alignment = TextAnchor.MiddleCenter };
            GUIStyle centeredChiefLine = new GUIStyle(eventBannerStyle) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Italic };
            GUI.Box(new Rect(x - 18f, y - 16f, width + 36f, 132f), GUIContent.none, panelStyle);
            DrawLabelWithShadow(new Rect(x, y, width, 32f), "VILLAGE CHIEF", centeredChiefTitle, eventTitleShadowStyle);
            DrawLabelWithShadow(new Rect(x, y + 34f, width, 76f), chiefBannerText, centeredChiefLine, eventBannerShadowStyle);
        }

        GUI.color = previousColor;
    }

    private void DrawEndSummary()
    {
        float summaryDelay = playerWon ? EndingWinSummaryDelay : EndingFailureSummaryDelay;
        if (endingCutsceneElapsed < summaryDelay)
        {
            DrawEndingDialogue();
            return;
        }

        float width = Mathf.Min(700f, Screen.width - 32f);
        float height = Mathf.Min(220f, Screen.height - 32f);
        Rect panel = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
        Color oldBackground = GUI.backgroundColor;
        GUI.backgroundColor = new Color(0.07f, 0.08f, 0.08f, 0.97f);
        GUI.Box(panel, GUIContent.none, panelStyle);
        GUI.backgroundColor = oldBackground;

        string heading = playerWon ? "You survived and your family ate!" : "... The kids starved...";
        GUIStyle endingTitle = new GUIStyle(endTitleStyle) { alignment = TextAnchor.MiddleCenter };
        GUI.Label(new Rect(panel.x + 24f, panel.y + 30f, panel.width - 48f, 74f), heading, endingTitle);
        Rect again = new Rect(
            (Screen.width - 180f) * 0.5f,
            panel.y + panel.height - 78f,
            180f,
            58f);
        if (GUI.Button(again, "PLAY AGAIN", tutorialButtonStyle))
        {
            RestartDay();
        }
    }

    private void DrawEndingDialogue()
    {
        if (endingCutsceneElapsed < EndingFadeHoldDuration + EndingFadeInDuration)
        {
            return;
        }

        string heading;
        string body;
        if (playerWon)
        {
            if (endingCutsceneElapsed < 5.2f)
            {
                heading = "VILLAGE CHIEF";
                body = "Hmph! The desert thought it could break you. You proved it wrong.";
            }
            else if (endingCutsceneElapsed < EndingWinCameraMoveStart)
            {
                heading = "VILLAGE CHIEF";
                body = "You get to go home and feed your kids!";
            }
            else
            {
                return;
            }
        }
        else if (endingCutsceneElapsed < 10.5f)
        {
            heading = "VILLAGE CHIEF";
            body = GetEndingFailureExplanation();
        }
        else if (endingCutsceneElapsed < EndingFailureCameraMoveStart)
        {
            heading = "VILLAGE CHIEF";
            body = "It's okay, We can always try again tomorrow";
        }
        else
        {
            return;
        }

        float width = Mathf.Min(900f, Screen.width - 32f);
        float height = Mathf.Min(174f, Screen.height - 24f);
        Rect panel = new Rect((Screen.width - width) * 0.5f, Screen.height - height - 20f, width, height);
        Color oldBackground = GUI.backgroundColor;
        GUI.backgroundColor = new Color(0.06f, 0.07f, 0.07f, 0.92f);
        GUI.Box(panel, GUIContent.none, panelStyle);
        GUI.backgroundColor = oldBackground;

        GUI.Label(new Rect(panel.x + 22f, panel.y + 16f, panel.width - 44f, 34f), heading, endTitleStyle);
        GUIStyle centeredDialogue = new GUIStyle(dialogueStyle)
        {
            alignment = TextAnchor.MiddleCenter,
            wordWrap = true
        };
        GUI.Label(new Rect(panel.x + 28f, panel.y + 56f, panel.width - 56f, panel.height - 68f), body, centeredDialogue);
    }

    private void DrawControlsMenu()
    {
        float width = Mathf.Min(560f, Screen.width - 40f);
        float height = 410f;
        Rect panel = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
        GUI.Box(panel, GUIContent.none, panelStyle);
        GUI.Label(new Rect(panel.x + 24f, panel.y + 20f, panel.width - 48f, 38f), "CONTROLS", titleStyle);
        string controls = vehicleMode == VehicleMode.Driving
            ? "WASD / Arrow keys  -  Drive\nHold right mouse button and move, or drag with touch, to look around\nMouse wheel (desktop only)  -  Zoom; middle click or R recenters\nQ  -  Get out of the car\nC  -  Switch between first-person and third-person view on foot\nTAB  -  Close this menu"
            : "WASD / Arrow keys  -  Walk\nHold right mouse button and move, or drag with touch, to look around\nMouse wheel (desktop only)  -  Zoom; middle click or R recenters\nW + Shift  -  Sprint\nC  -  Switch between first-person and third-person view\nQ  -  Enter the car when nearby\nE  -  Collect, open doors, use village places, or talk\n1-5  -  Select a hotbar item\nI  -  Open or close your bag\nTAB  -  Close this menu";
        GUI.Label(new Rect(panel.x + 24f, panel.y + 72f, panel.width - 48f, 202f), controls, controlsStyle);
        GUI.Label(new Rect(panel.x + 24f, panel.y + 280f, 100f, 24f), "MUSIC", hintStyle);
        float adjustedMusicVolume = GUI.HorizontalSlider(
            new Rect(panel.x + 112f, panel.y + 281f, panel.width - 184f, 24f),
            musicVolume,
            0f,
            1f);
        if (!Mathf.Approximately(adjustedMusicVolume, musicVolume))
        {
            musicVolume = adjustedMusicVolume;
            if (musicAudioSource != null)
            {
                musicAudioSource.volume = musicVolume;
            }
        }
        GUI.Label(
            new Rect(panel.x + panel.width - 64f, panel.y + 280f, 40f, 24f),
            $"{Mathf.RoundToInt(musicVolume * 100f)}%",
            hintStyle);
        if (GUI.Button(new Rect(panel.x + panel.width - 156f, panel.y + panel.height - 72f, 132f, 60f), "RESUME", selectedInventorySlotStyle))
        {
            controlsOpen = false;
        }
        if (GUI.Button(new Rect(panel.x + 24f, panel.y + panel.height - 72f, 150f, 60f), "RESTART DAY", tutorialSkipStyle))
        {
            controlsOpen = false;
            RestartDay();
        }
    }

    private void FinishTutorial()
    {
        tutorialOpen = false;
    }

    private void DrawTutorialBanner()
    {
        bool narrow = Screen.width < 620f;
        float availableWidth = Mathf.Max(0f, Screen.width - 24f);
        float originalWidth = Mathf.Min(620f, availableWidth);
        float pixelsPerCm = (Screen.dpi > 0f ? Screen.dpi : 96f) / 2.54f;
        float minimumWidth = Mathf.Min(280f, availableWidth);
        float width = Mathf.Max(minimumWidth, originalWidth - TutorialBannerWidthReductionCm * pixelsPerCm);
        float height = narrow ? 76f : 46f;
        float y = narrow ? 264f : 112f;
        Rect bar = new Rect((Screen.width - width) * 0.5f, y, width, height);
        GUI.Box(bar, GUIContent.none, panelStyle);
        float skipWidth = 64f;
        DrawLabelWithShadow(
            new Rect(bar.x + 12f, bar.y + 6f, bar.width - skipWidth - 22f, height - 12f),
            "STEP " + (tutorialStep + 1) + "/" + TutorialSteps.Length + ": " + TutorialSteps[tutorialStep],
            tutorialStepStyle, objectiveShadowStyle);
        if (GUI.Button(new Rect(bar.x + bar.width - skipWidth - 8f, bar.y + 6f, skipWidth, height - 12f), "Skip", tutorialSkipStyle))
        {
            FinishTutorial();
        }
    }

    private void DrawHelpPanel()
    {
        Color previous = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.6f);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = previous;
        bool chiefMode = helpPanelMode == 1;
        float width = Mathf.Min(620f, Screen.width - 28f);
        float height = Mathf.Min(chiefMode ? 300f : 560f, Screen.height - 28f);
        Rect panel = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
        GUI.Box(panel, GUIContent.none, panelStyle);

        string heading = chiefMode ? "CHIEF SAYS" : "HOW TO PLAY";
        GUI.Label(new Rect(panel.x + 22f, panel.y + 16f, panel.width - 44f, 40f), heading, titleStyle);

        if (!chiefMode && !hasExitedCar)
        {
            GUI.Label(
                new Rect(panel.x + 22f, panel.y + 76f, panel.width - 44f, 60f),
                "First get out of car to start.",
                dialogueStyle);
        }
        else if (chiefMode)
        {
            GUI.Label(
                new Rect(panel.x + 22f, panel.y + 72f, panel.width - 44f, 40f),
                "NOW: " + GetCurrentObjectiveText(),
                objectiveHudStyle);
            GUI.Label(
                new Rect(panel.x + 22f, panel.y + 122f, panel.width - 44f, 90f),
                GetChiefObjectiveInstruction(),
                dialogueStyle);
        }
        else
        {
            float contentWidth = Mathf.Max(140f, panel.width - 56f);
            Rect scrollRect = new Rect(panel.x + 20f, panel.y + 64f, panel.width - 40f, panel.height - 128f);
            helpScrollPosition = GUI.BeginScrollView(scrollRect, helpScrollPosition, new Rect(0f, 0f, contentWidth, 1500f), false, true);
            float rowY = 0f;
            for (int i = 0; i < TutorialSteps.Length; i++)
            {
                string marker = i < tutorialStep || !tutorialOpen ? "\u2713" : (i == tutorialStep ? "\u25B6" : " ");
                GUI.Label(new Rect(0f, rowY, contentWidth, 26f), marker + "  " + (i + 1) + ". " + TutorialSteps[i], tutorialStepStyle);
                rowY += 30f;
            }
            rowY += 10f;
            GUI.Label(new Rect(0f, rowY, contentWidth, 30f), "FIELD GUIDE - SEEDS", sectionStyle);
            rowY += 32f;
            foreach (KeyValuePair<FarmItemType, string> entry in ItemTooltips)
            {
                if (!IsSeedItem(entry.Key)) continue;
                GUI.Label(new Rect(0f, rowY, contentWidth, 44f), GetItemDisplayName(entry.Key) + " - " + entry.Value, guideLineStyle);
                rowY += 44f;
            }
            rowY += 10f;
            GUI.Label(new Rect(0f, rowY, contentWidth, 30f), "FIELD GUIDE - TOOLS AND BIOTECH", sectionStyle);
            rowY += 32f;
            foreach (KeyValuePair<FarmItemType, string> entry in ItemTooltips)
            {
                if (IsSeedItem(entry.Key)) continue;
                GUI.Label(new Rect(0f, rowY, contentWidth, 44f), GetItemDisplayName(entry.Key) + " - " + entry.Value, guideLineStyle);
                rowY += 44f;
            }
            rowY += 10f;
            GUI.Label(new Rect(0f, rowY, contentWidth, 30f), "FIELD GUIDE - WEATHER EVENTS", sectionStyle);
            rowY += 32f;
            WeatherEvent[] guideEvents =
            {
                WeatherEvent.Heatwave, WeatherEvent.Sandstorm, WeatherEvent.Rain,
                WeatherEvent.MorningDew, WeatherEvent.Goat, WeatherEvent.PumpBroke, WeatherEvent.SaltyWater
            };
            foreach (WeatherEvent guideEvent in guideEvents)
            {
                GUI.Label(new Rect(0f, rowY, contentWidth, 44f), GetEventDisplayName(guideEvent) + " - " + GetEventProtectionHint(guideEvent), guideLineStyle);
                rowY += 44f;
            }
            GUI.EndScrollView();
        }

        if (GUI.Button(new Rect(panel.x + panel.width - 132f, panel.y + panel.height - 62f, 112f, 46f), "Close", selectedInventorySlotStyle))
        {
            helpOpen = false;
        }
    }

    private string GetChiefObjectiveInstruction()
    {
        if (!hasExitedCar) return "Get out of the car first. Then walk to the Souq.";
        if (plantedCropCount == 0 && !HasCollectedSeedPacket()) return "Walk to the glowing Souq marker and tap the seeds you want.";
        if (!HasCollected(FarmItemType.WateringCan)) return "Pick up the watering can beside the east farm plot.";
        if (growingCrops.Count == 0) return "The farm is on the right side of the road past the Souq, marked HAIMA FARM. Select a seed and tap the soil.";
        if (!hasWateredAnyCrop) return "Select the watering can and tap your crop to water it.";
        if (!playerWon) return "Survive the events, then harvest your crop to feed your family.";
        return "Your family is fed. Nice work.";
    }

    private void DrawCropInfoMenu()
    {
        float width = Mathf.Min(500f, Screen.width - 40f);
        float height = 218f;
        Rect panel = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
        GUI.Box(panel, GUIContent.none, panelStyle);
        GUI.Label(new Rect(panel.x + 22f, panel.y + 20f, panel.width - 100f, 36f), GetItemDisplayName(cropInfoType), titleStyle);
        if (GUI.Button(new Rect(panel.x + panel.width - 84f, panel.y + 12f, 64f, 60f), "CLOSE", inventorySlotStyle))
        {
            cropInfoOpen = false;
        }
        GUI.Label(
            new Rect(panel.x + 24f, panel.y + 76f, panel.width - 48f, 112f),
            GetCropInformation(cropInfoType),
            dialogueStyle);
    }

    private static string GetCropInformation(FarmItemType item)
    {
        switch (item)
        {
            case FarmItemType.WheatSeeds: return "Wheat - Drought-resistant, Needs little water, Grows slowly.";
            case FarmItemType.BarleySeeds: return "Barley - A sturdy staple crop that grows quickly.";
            case FarmItemType.SalineSeeds: return "Saline Seeds - Plant these to resist salty water.";
            case FarmItemType.TomatoSeeds: return "Tomato - heat-resistant, offers high value but require careful watering.";
            case FarmItemType.CucumberSeeds: return "Cucumber - reduces risk of crop loss, needs shade.";
            case FarmItemType.PomegranateSeeds: return "Omani Pomegranate - valuable special crop, high reward.";
            case FarmItemType.PotatoSeeds: return "Potato - stores water well, grows best with Hydrogel and Mulch.";
            default: return "Choose a seed packet to view its crop information.";
        }
    }

    private bool IsNightTime()
    {
        if (gameplayElapsedSeconds >= GameDayDuration) return true;
        float hour24 = DayStartHour + gameplayElapsedSeconds / GameHourDuration;
        return hour24 >= NightHour;
    }

    private void DrawSelectedItemBar()
    {
        if (Screen.width < 620f) return;
        FarmItemType selectedItem = inventory[selectedInventorySlot];
        if (selectedItem == FarmItemType.None) return;
        string text = "Selected: " + GetItemDisplayName(selectedItem);
        string tooltip;
        if (ItemTooltips.TryGetValue(selectedItem, out tooltip))
        {
            text += "  -  " + tooltip;
        }
        float infoWidth = Mathf.Min(520f, Screen.width - 320f);
        if (infoWidth < 220f) infoWidth = Mathf.Min(520f, Screen.width - 32f);
        Rect infoRect = new Rect((Screen.width - infoWidth) * 0.5f, Screen.height - HotbarButtonHeight - 58f, infoWidth, 34f);
        GUI.Box(infoRect, GUIContent.none, panelStyle);
        GUIStyle selectedStyle = new GUIStyle(hintStyle) { alignment = TextAnchor.MiddleCenter };
        DrawLabelWithShadow(new Rect(infoRect.x + 8f, infoRect.y + 4f, infoRect.width - 16f, 28f), text, selectedStyle, hintShadowStyle);
    }

    private void FocusObjectiveCamera(Vector3 point, float duration)
    {
        objectiveFocusPoint = point;
        objectiveFocusUntil = Time.time + duration;
    }

    private static Texture2D GetVignetteTexture()
    {
        if (vignetteTexture != null) return vignetteTexture;
        const int size = 96;
        vignetteTexture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave,
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        Color[] pixels = new Color[size * size];
        Vector2 centre = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - centre.x) / centre.x;
                float dy = (y - centre.y) / centre.y;
                float radius = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 1.15f, radius));
                pixels[y * size + x] = new Color(0f, 0f, 0f, alpha * 0.55f);
            }
        }
        vignetteTexture.SetPixels(pixels);
        vignetteTexture.Apply(false, true);
        return vignetteTexture;
    }

    private void ApplyPlayerAppearance()
    {
        if (farmer == null || farmer.Root == null) return;
        int toneIndex = Mathf.Clamp(playerSkinIndex, 0, PlayerSkinTones.Length - 1);
        if (playerSkinMaterial != null)
        {
            playerSkinMaterial.color = PlayerSkinTones[toneIndex];
        }
        bool arabic = playerOutfitIndex == 0;
        if (playerRobeMaterial != null)
        {
            playerRobeMaterial.color = arabic ? new Color(0.94f, 0.92f, 0.86f) : new Color(0.16f, 0.44f, 0.54f);
        }
        if (playerLegMaterial != null)
        {
            playerLegMaterial.color = arabic ? new Color(0.94f, 0.92f, 0.86f) : new Color(0.16f, 0.23f, 0.42f);
        }
        if (farmer.Head != null)
        {
            foreach (Renderer renderer in farmer.Head.GetComponentsInChildren<Renderer>(true))
            {
                string partName = renderer.gameObject.name;
                if (partName.Contains("kummah") || partName.Contains("turban"))
                {
                    renderer.enabled = arabic;
                }
            }
        }

        string wantedModel = arabic ? "middle-aged-man" : "man-in-casual-clothes";
        if (farmer.ImportedModel != null && playerImportedResource != wantedModel)
        {
            DestroyObject(farmer.ImportedModel.gameObject);
            farmer.ImportedModel = null;
            AttachImportedVillagerVisual(farmer, wantedModel, 1.78f);
            farmerImportedModel = farmer.ImportedModel;
            farmerImportedBasePosition = farmer.ImportedBaseLocalPosition;
            playerImportedResource = wantedModel;
        }
        ApplyImportedSkinTint();
    }

    private void ApplyImportedSkinTint()
    {
        if (farmer == null || farmer.ImportedModel == null) return;
        // Tint the whole photo-textured model gently toward the chosen complexion instead of
        // recolouring pixels, which used to merge beige clothing into bare skin.
        Color target = PlayerSkinTones[Mathf.Clamp(playerSkinIndex, 0, PlayerSkinTones.Length - 1)];
        Color tint = new Color(
            Mathf.Lerp(1f, target.r / 0.78f, 0.45f),
            Mathf.Lerp(1f, target.g / 0.62f, 0.45f),
            Mathf.Lerp(1f, target.b / 0.45f, 0.45f));
        foreach (Renderer renderer in farmer.ImportedModel.GetComponentsInChildren<Renderer>(true))
        {
            if (renderer == null) continue;
            Material material = renderer.material;
            if (material == null) continue;
            material.color = tint;
        }
    }

    private static bool IsSkinPixel(Color pixel)
    {
        float max = Mathf.Max(pixel.r, Mathf.Max(pixel.g, pixel.b));
        if (max < 0.2f) return false;
        return pixel.r > 0.32f
            && pixel.r > pixel.g
            && pixel.g >= pixel.b
            && (pixel.r - pixel.b) > 0.1f
            && (pixel.r - pixel.g) < 0.32f
            && (pixel.g - pixel.b) < 0.32f;
    }

    private static Texture2D CreateSkinTintedTexture(Texture2D source, Color targetSkin)
    {
        if (source == null) return null;
        int width = Mathf.Min(source.width, 1024);
        int height = Mathf.Min(source.height, 1024);
        RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        Graphics.Blit(source, temporary);
        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = temporary;
        Texture2D copy = new Texture2D(width, height, TextureFormat.RGBA32, false);
        copy.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        copy.Apply();
        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(temporary);

        Color[] pixels = copy.GetPixels();
        Color skinSum = Color.black;
        int skinCount = 0;
        for (int i = 0; i < pixels.Length; i++)
        {
            if (!IsSkinPixel(pixels[i])) continue;
            skinSum += pixels[i];
            skinCount++;
        }
        if (skinCount > 64)
        {
            Color baseSkin = skinSum / skinCount;
            float scaleR = Mathf.Clamp(targetSkin.r / Mathf.Max(0.05f, baseSkin.r), 0.5f, 2.4f);
            float scaleG = Mathf.Clamp(targetSkin.g / Mathf.Max(0.05f, baseSkin.g), 0.5f, 2.4f);
            float scaleB = Mathf.Clamp(targetSkin.b / Mathf.Max(0.05f, baseSkin.b), 0.5f, 2.4f);
            for (int i = 0; i < pixels.Length; i++)
            {
                Color pixel = pixels[i];
                if (!IsSkinPixel(pixel)) continue;
                pixel.r = Mathf.Clamp01(pixel.r * scaleR);
                pixel.g = Mathf.Clamp01(pixel.g * scaleG);
                pixel.b = Mathf.Clamp01(pixel.b * scaleB);
                pixels[i] = pixel;
            }
            copy.SetPixels(pixels);
            copy.Apply();
        }
        copy.name = "Player tinted texture";
        return copy;
    }

    private void DrawTailorPanel()
    {
        Color previous = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.6f);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = previous;
        float width = Mathf.Min(600f, Screen.width - 28f);
        float height = Mathf.Min(400f, Screen.height - 28f);
        Rect panel = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
        GUI.Box(panel, GUIContent.none, panelStyle);
        GUI.Label(new Rect(panel.x + 22f, panel.y + 14f, panel.width - 44f, 40f), "SOUQ TAILOR", titleStyle);
        GUI.Label(new Rect(panel.x + 22f, panel.y + 58f, panel.width - 44f, 26f), "SKIN TONE", sectionStyle);
        float gap = 8f;
        float rowWidth = panel.width - 44f;
        float skinWidth = (rowWidth - gap * (PlayerSkinNames.Length - 1)) / PlayerSkinNames.Length;
        for (int i = 0; i < PlayerSkinNames.Length; i++)
        {
            Rect rect = new Rect(panel.x + 22f + i * (skinWidth + gap), panel.y + 88f, skinWidth, 46f);
            GUIStyle style = i == playerSkinIndex ? selectedInventorySlotStyle : inventorySlotStyle;
            if (GUI.Button(rect, (i == playerSkinIndex ? "\u2713 " : string.Empty) + PlayerSkinNames[i], style))
            {
                playerSkinIndex = i;
                ApplyPlayerAppearance();
            }
        }
        GUI.Label(new Rect(panel.x + 22f, panel.y + 148f, panel.width - 44f, 26f), "CLOTHES", sectionStyle);
        float outfitWidth = (rowWidth - gap) / 2f;
        for (int i = 0; i < PlayerOutfitNames.Length; i++)
        {
            Rect rect = new Rect(panel.x + 22f + i * (outfitWidth + gap), panel.y + 178f, outfitWidth, 46f);
            GUIStyle style = i == playerOutfitIndex ? selectedInventorySlotStyle : inventorySlotStyle;
            if (GUI.Button(rect, (i == playerOutfitIndex ? "\u2713 " : string.Empty) + PlayerOutfitNames[i], style))
            {
                playerOutfitIndex = i;
                ApplyPlayerAppearance();
            }
        }
        GUI.Label(
            new Rect(panel.x + 22f, panel.y + 238f, panel.width - 44f, 46f),
            "Your skin tone stays the same through the day; only the light changes.",
            hintStyle);
        if (GUI.Button(new Rect(panel.x + panel.width - 132f, panel.y + panel.height - 62f, 112f, 46f), "DONE", selectedInventorySlotStyle))
        {
            tailorOpen = false;
        }
    }

    private void DrawPrompt(string text)
    {
        if (Input.touchSupported || Application.isMobilePlatform)
        {
            return;
        }
        float promptWidth = Mathf.Min(390f, Screen.width - 32f);
        float promptX = (Screen.width - promptWidth) * 0.5f;
        GUI.Box(new Rect(promptX, Screen.height - 150f, promptWidth, 48f), GUIContent.none, panelStyle);
        DrawLabelWithShadow(new Rect(promptX + 12f, Screen.height - 143f, promptWidth - 24f, 30f), text, hintStyle, hintShadowStyle);
    }

    private const float HotbarGap = 10f;
    private const float HotbarButtonHeight = 52f;

    private float HotbarSlotWidth()
    {
        float available = Screen.width - 28f - HotbarGap * 4f;
        if (Screen.width < 820f) available -= 150f;
        return Mathf.Clamp(available / 5f, 58f, 152f);
    }

    private float HotbarStartX(float totalWidth)
    {
        float reservedLeft = Screen.width < 820f ? 158f : 10f;
        float startX = Mathf.Max(reservedLeft, (Screen.width - totalWidth) * 0.5f);
        if (startX + totalWidth > Screen.width - 8f)
        {
            startX = Mathf.Max(8f, Screen.width - totalWidth - 8f);
        }
        return startX;
    }

    private Rect GetHotbarRect(int slot)
    {
        float slotWidth = HotbarSlotWidth();
        float totalWidth = slotWidth * 5f + HotbarGap * 4f;
        float startX = HotbarStartX(totalWidth);
        float y = Screen.height - HotbarButtonHeight - 14f;
        return new Rect(startX + slot * (slotWidth + HotbarGap), y, slotWidth, HotbarButtonHeight);
    }

    private void DrawHotbar()
    {
        for (int i = 0; i < 5; i++)
        {
            DrawInventorySlot(i, GetHotbarRect(i), i + 1);
        }
    }

    private void DrawBackpack()
    {
        float slotWidth = HotbarSlotWidth();
        float totalWidth = slotWidth * 5f + HotbarGap * 4f;
        float startX = HotbarStartX(totalWidth);
        float rowHeight = 56f;
        float y = Screen.height - HotbarButtonHeight - 14f - rowHeight * 2f - HotbarGap * 2f - 30f;
        GUI.Box(
            new Rect(startX - 10f, y - 30f, totalWidth + 20f, rowHeight * 2f + HotbarGap + 40f),
            GUIContent.none,
            panelStyle);
        GUI.Label(new Rect(startX, y - 27f, totalWidth, 24f), "BAG - CLICK A SLOT, THEN ANOTHER TO MOVE OR SWAP", hintStyle);
        for (int i = 5; i < inventory.Length; i++)
        {
            int backpackIndex = i - 5;
            int row = backpackIndex / 5;
            int column = backpackIndex % 5;
            DrawInventorySlot(
                i,
                new Rect(startX + column * (slotWidth + HotbarGap), y + row * (rowHeight + HotbarGap), slotWidth, rowHeight),
                i + 1);
        }
    }

    private static string GetHotbarLabel(FarmItemType item)
    {
        string name = GetItemDisplayName(item);
        if (name.EndsWith(" Seeds")) name = name.Substring(0, name.Length - " Seeds".Length);
        else if (name.EndsWith(" Crop")) name = name.Substring(0, name.Length - " Crop".Length);
        return name;
    }

    private void DrawInventorySlot(int slot, Rect rect, int labelNumber)
    {
        bool selected = slot == selectedInventorySlot;
        string itemName = GetHotbarLabel(inventory[slot]);
        string label = selected ? "✓ " + itemName : itemName;
        if (inventoryOpen && inventoryMoveSlot == slot)
        {
            label = "MOVE\n" + itemName;
        }

        bool objectiveSuggested = !suppliesObjectiveCompleted
            && (IsSeedItem(inventory[slot]) || inventory[slot] == FarmItemType.WateringCan);
        GUIStyle style = inventoryOpen && inventoryMoveSlot == slot
            ? movingInventorySlotStyle
            : selected ? selectedInventorySlotStyle : objectiveSuggested ? objectiveInventorySlotStyle : inventorySlotStyle;
        if (GUI.Button(rect, label, style))
        {
            if (inventoryOpen)
            {
                if (inventoryMoveSlot < 0)
                {
                    inventoryMoveSlot = slot;
                }
                else if (inventoryMoveSlot == slot)
                {
                    inventoryMoveSlot = -1;
                }
                else
                {
                    FarmItemType item = inventory[slot];
                    inventory[slot] = inventory[inventoryMoveSlot];
                    inventory[inventoryMoveSlot] = item;
                    if (slot < 5)
                    {
                        selectedInventorySlot = slot;
                        UpdateCropInfoSelection();
                    }
                    inventoryMoveSlot = -1;
                    UpdateHeldItem();
                }
            }
            else if (slot < 5)
            {
                selectedInventorySlot = slot;
                UpdateCropInfoSelection();
                UpdateHeldItem();
            }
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

    private static Texture2D CreateStoneSignTexture(Color stone, Color shade, Color trim)
    {
        const int size = 64;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave,
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float noise = Mathf.PerlinNoise(x * 0.19f + 3.1f, y * 0.19f + 1.7f);
                Color pixel = Color.Lerp(stone, shade, noise * 0.6f);
                int edge = Mathf.Min(Mathf.Min(x, size - 1 - x), Mathf.Min(y, size - 1 - y));
                if (edge == 0) pixel = trim;
                else if (edge == 1) pixel = Color.Lerp(pixel, trim, 0.5f);
                else if (edge <= 5 && (((x + y) % 8) < 2 || ((x - y + 64) % 8) < 2)) pixel = Color.Lerp(pixel, trim, 0.4f);
                pixel.a = 1f;
                pixels[y * size + x] = pixel;
            }
        }
        texture.SetPixels(pixels);
        texture.Apply(false, true);
        return texture;
    }

    private static Texture2D CreateArabicPanelTexture()
    {
        const int size = 32;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave,
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        Color baseColor = new Color(0.13f, 0.09f, 0.06f, 0.93f);
        Color pattern = new Color(0.34f, 0.23f, 0.13f, 0.93f);
        Color gold = new Color(0.84f, 0.66f, 0.31f, 0.96f);
        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Color pixel = baseColor;
                float u = ((x / (float)size) * 3f) % 1f;
                float v = ((y / (float)size) * 3f) % 1f;
                float diamond = Mathf.Abs(u - 0.5f) + Mathf.Abs(v - 0.5f);
                if (diamond > 0.44f && diamond < 0.5f)
                {
                    pixel = pattern;
                }
                int edge = Mathf.Min(Mathf.Min(x, size - 1 - x), Mathf.Min(y, size - 1 - y));
                if (edge == 0) pixel = gold;
                else if (edge == 1) pixel = Color.Lerp(baseColor, gold, 0.35f);
                pixels[y * size + x] = pixel;
            }
        }
        texture.SetPixels(pixels);
        texture.Apply(false, true);
        return texture;
    }

    private static Texture2D CreateWoodSignTexture(Color wood, Color grain, Color trim)
    {
        const int size = 64;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave,
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float wave = Mathf.Sin(x * 0.55f + Mathf.Sin(y * 0.19f) * 2.4f);
                Color pixel = Color.Lerp(wood, grain, 0.5f + 0.22f * wave);
                int edge = Mathf.Min(Mathf.Min(x, size - 1 - x), Mathf.Min(y, size - 1 - y));
                if (edge == 0) pixel = trim;
                else if (edge == 1) pixel = Color.Lerp(pixel, trim, 0.5f);
                else if (edge <= 5 && (((x + y) % 8) < 2 || ((x - y + 64) % 8) < 2)) pixel = Color.Lerp(pixel, trim, 0.4f);
                else if (edge == 6) pixel = Color.Lerp(pixel, grain, 0.6f);
                pixel.a = 1f;
                pixels[y * size + x] = pixel;
            }
        }
        texture.SetPixels(pixels);
        texture.Apply(false, true);
        return texture;
    }

    private static Texture2D CreateRoundedMeterTexture(Color topColor, Color bottomColor, Color borderColor, bool rounded = true)
    {
        const int textureSize = 64;
        const float borderWidth = 4f;
        float radius = rounded ? 14f : 2f;
        Texture2D texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave,
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        Color[] pixels = new Color[textureSize * textureSize];
        Vector2 center = new Vector2((textureSize - 1) * 0.5f, (textureSize - 1) * 0.5f);
        Vector2 halfSize = new Vector2(center.x - 0.5f, center.y - 0.5f);

        for (int y = 0; y < textureSize; y++)
        {
            float verticalBlend = y / (float)(textureSize - 1);
            Color fill = Color.Lerp(bottomColor, topColor, verticalBlend);
            for (int x = 0; x < textureSize; x++)
            {
                Vector2 point = new Vector2(Mathf.Abs(x - center.x), Mathf.Abs(y - center.y));
                Vector2 outside = new Vector2(Mathf.Max(point.x - (halfSize.x - radius), 0f), Mathf.Max(point.y - (halfSize.y - radius), 0f));
                float distance = outside.magnitude + Mathf.Min(Mathf.Max(point.x - (halfSize.x - radius), point.y - (halfSize.y - radius)), 0f) - radius;
                if (distance > 0.5f)
                {
                    pixels[y * textureSize + x] = new Color(0f, 0f, 0f, 0f);
                }
                else if (distance >= -borderWidth)
                {
                    pixels[y * textureSize + x] = borderColor;
                }
                else
                {
                    pixels[y * textureSize + x] = fill;
                }
            }
        }

        texture.SetPixels(pixels);
        texture.Apply(false, true);
        return texture;
    }

    private static Texture2D CreateRoundedMetreTexture(Color topColor, Color bottomColor, Color borderColor, bool rounded = true)
    {
        return CreateRoundedMeterTexture(topColor, bottomColor, borderColor, rounded);
    }

    private void RestartDay()
    {
        PlaySfx("click");
        BuildScene();
    }

    public void BuildScene()
    {
        DestroyIrrigationHoseMaterial();
        Destroy(droughtCrackedGroundMaterial);
        Destroy(droughtDustMaterial);
        Destroy(saltyWaterMesh);
        Destroy(saltyWaterMaterial);
        Destroy(saltCrustMaterial);
        Destroy(rainParticleMaterial);
        Destroy(marineMistMaterial);
        Destroy(rainbowMaterial);
        droughtCrackedGroundMaterial = null;
        droughtDustMaterial = null;
        droughtCrackedGround = null;
        droughtDust = null;
        saltyWaterMesh = null;
        saltyWaterRenderer = null;
        saltyWaterVertices = null;
        saltyWaterUvs = null;
        saltyWaterVertexColors = null;
        saltyWaterGroundHeights = null;
        saltyWaterMaterial = null;
        saltCrustMaterial = null;
        rainParticleMaterial = null;
        marineMistMaterial = null;
        rainbowMaterial = null;
        saltCrustRoot = null;
        rainParticles = null;
        marineMist = null;
        Array.Clear(morningDewPlotLights, 0, morningDewPlotLights.Length);
        Array.Clear(rainbows, 0, rainbows.Length);
        saltyWaterFoam = null;
        saltyWaterMinimumLevel = 0f;
        saltyWaterMaximumLevel = 0f;
        saltyWaterTriangles.Clear();
        journeyColorGrade = null;
        droughtAtmosphereStrength = 0f;
        droughtAtmosphereTarget = 0f;
        saltyWaterAtmosphereStrength = 0f;
        saltyWaterAtmosphereTarget = 0f;
        saltyWaterFloodProgress = 0f;
        rainAtmosphereStrength = 0f;
        rainAtmosphereTarget = 0f;
        morningDewAtmosphereStrength = 0f;
        morningDewAtmosphereTarget = 0f;
        animals.Clear();
        villagers.Clear();
        cats.Clear();
        importedTownspeople.Clear();
        wavingDecor.Clear();
        sprinklerHeads.Clear();
        streetlightLights.Clear();
        growingCrops.Clear();
        Array.Clear(fencedPlots, 0, fencedPlots.Length);
        Array.Clear(fenceVisuals, 0, fenceVisuals.Length);
        foreach (HashSet<FarmItemType> supplies in fieldSupplies)
        {
            supplies.Clear();
        }
        fieldSupplyPlacements.Clear();
        eventGoatPlotIndex = -1;
        farmerImportedModel = null;
        farmPickups.Clear();
        villageInteractions.Clear();
        Array.Clear(inventory, 0, inventory.Length);
        wife = null;
        farmer = null;
        farmerController = null;
        vehicleBody = null;
        driverDoorPivot = null;
        homeDoorPivot = null;
        heldItem = null;
        heldItemModels = null;
        farmerRenderers = null;
        vehicleMode = VehicleMode.Driving;
        vehicleModeTimer = 0f;
        vehicleBodyVisual = null;
        vehicleTailBarRenderer = null;
        vehicleBodyRoll = 0f;
        vehicleBodyPitch = 0f;
        vehicleLastDriveSpeed = 0f;
        cameraYaw = 0f;
        cameraPitch = DefaultCameraPitch;
        targetCameraYaw = 0f;
        targetCameraPitch = DefaultCameraPitch;
        cameraYawVelocity = 0f;
        cameraPitchVelocity = 0f;
        lookYawMomentum = 0f;
        lookPitchMomentum = 0f;
        cameraZoom = 1f;
        targetCameraZoom = 1f;
        cameraZoomVelocity = 0f;
        lookDragging = false;
        lookTouchFingerId = -1;
        lookLastPointer = Vector2.zero;
        onFootInputForward = 0f;
        onFootInputSide = 0f;
        onFootInputReferenceYaw = 0f;
        firstPersonView = false;
        controlsOpen = false;
        tutorialOpen = false;
        tutorialStep = 0;
        helpPanelMode = 0;
        tailorOpen = false;
        playerSkinIndex = 2;
        playerOutfitIndex = 0;
        playerSkinMaterial = null;
        playerRobeMaterial = null;
        playerLegMaterial = null;
        playerImportedResource = null;
        foreach (Texture2D tinted in playerTintedTextures)
        {
            if (tinted != null) DestroyObject(tinted);
        }
        playerTintedTextures.Clear();
        hasWateredAnyCrop = false;
        souqCashierDone = false;
        objectiveMarker = null;
        objectiveMarkerMaterial = null;
        objectiveFocusUntil = 0f;
        cropInfoOpen = false;
        cropInfoAvailable = false;
        cropInfoType = FarmItemType.None;
        inventoryOpen = false;
        foundPlot = false;
        plotObjectiveCompleted = false;
        suppliesObjectiveCompleted = false;
        lastObjectiveStage = 0;
        objectiveCompletionText = null;
        objectiveCompletionUntil = 0f;
        nearestPickup = -1;
        nearestVillageInteraction = -1;
        wifeDialogueLine = -1;
        homeDoorAngle = 0f;
        homeEntryTimer = 0f;
        homeDoorOpen = false;
        enteringHome = false;
        insideHome = false;
        activeEvent = WeatherEvent.None;
        activeEventNumber = 0;
        cropStartedAt = -1f;
        event1StartsAt = -1f;
        event2StartsAt = -1f;
        eventStartsAt = -1f;
        eventEndsAt = -1f;
        event1Done = false;
        event2Done = false;
        eventWarningShown = false;
        eventChiefLineShown = false;
        event2ChiefLineShown = false;
        plannedEvent2 = WeatherEvent.None;
        pumpBroken = false;
        pumpRepaired = false;
        playerWon = false;
        plantedCropCount = 0;
        harvestedCropCount = 0;
        lostCropCount = 0;
        weatherEventsExperienced.Clear();
        cropLossCauses.Clear();
        endingCutsceneElapsed = 0f;
        endingSunriseActive = false;
        endingActorsSeated = false;
        endingCameraStaged = false;
        endingChiefStartLocalPosition = Vector3.zero;
        endingChiefTargetLocalPosition = Vector3.zero;
        endingFarmerTargetLocalPosition = Vector3.zero;
        endingCameraStartPosition = Vector3.zero;
        endingCameraSkyPosition = Vector3.zero;
        endingCameraStartRotation = Quaternion.identity;
        nextObjectiveNudgeTime = 0f;
        hasExitedCar = false;
        helpOpen = false;
        familyFoodKg = 0f;
        mobileWaterButtonHeld = false;
        playerLostCrop = false;
        chiefEventPlaced = false;
        eventGoat = null;
        eventGoatTimer = -1f;
        warningText = null;
        warningUntil = 0f;
        chiefBannerText = null;
        chiefBannerUntil = 0f;
        eventFooterText = null;
        eventFooterUntil = 0f;
        eventBannerTitle = null;
        eventMusicCache.Clear();
        sfxClips.Clear();
        lastGrowthStageNotified = 0;
        gameplayElapsedSeconds = 0f;
        dayEndFadeElapsed = 0f;
        gameplayEnded = false;
        waterLitres = WaterCapacityLitres;
        notification = null;
        notificationIsCropLoss = false;
        cropLossNotifications.Clear();
        notificationUntil = 0f;
        Transform existing = transform.Find(GeneratedRootName);
        if (existing != null)
        {
            existing.gameObject.SetActive(false);
            existing.SetParent(null, true);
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
        Material fruitRed = LoadMaterial("FruitRed");

        ApplyRealisticMaterials();
        SetupLighting();
        CreateSunriseSkybox();
        CreateTerrain(world, sand);
        CreateRoad(world, road, roadPaint);
        CreateHome(world, houseWall, roof, dark);
        cats.Add(CreateHomeCat(world));
        wheels.Clear();
        vehicle = CreateVehicle(world, body, dark, glass, warmMetal, lamp, tailLamp, tire, wheels);
        vehicleBody = vehicle.GetComponent<Rigidbody>();
        driverDoorPivot = vehicle.Find("Driver door hinge");
        vehicleBodyVisual = vehicle.Find("SUV body shell");
        vehicleTailBarRenderer = null;
        if (vehicleBodyVisual != null)
        {
            Transform tailBar = vehicleBodyVisual.Find("Tail light bar");
            if (tailBar != null) vehicleTailBarRenderer = tailBar.GetComponent<Renderer>();
        }
        CreateRoadsideDetails(world, rock, scrub, stem, signFace, signBorder, galvanizedSteel);
        CreateStreetlights(world);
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
        CreateDroughtCrackedGround(world);
        CreateDroughtDust(world);
        CreateSaltyWaterSystem(world);
        CreateRainSystem(world);
        CreateMorningDewLights(world);
        CreateRainbows(world);
        playerRobeMaterial = new Material(robeCream);
        playerLegMaterial = new Material(robeCream);
        Material playerHeadCover = new Material(robeCream);
        farmer = CreateVillager(
            world,
            "Player Farmer",
            new Vector3(0f, 0f, -8f),
            playerRobeMaterial,
            playerHeadCover,
            skin,
            animalEye,
            eyeWhite,
            cheek,
            false,
            false,
            false,
            0f,
            0f,
            playerLegMaterial);
        if (farmer.Head != null)
        {
            foreach (Renderer renderer in farmer.Head.GetComponentsInChildren<Renderer>(true))
            {
                if (renderer.gameObject.name == "Player Farmer face")
                {
                    playerSkinMaterial = renderer.sharedMaterial;
                    break;
                }
            }
        }
        farmer.Root.localRotation = Quaternion.identity;
        farmer.Root.localScale = new Vector3(0.98f, 1.03f, 0.98f);
        farmerController = farmer.Root.gameObject.AddComponent<CharacterController>();
        farmerController.height = 1.8f;
        farmerController.radius = 0.32f;
        farmerController.center = new Vector3(0f, 0.9f, 0f);
        farmerController.stepOffset = 0.35f;
        farmerController.slopeLimit = 50f;
        foreach (Collider collider in farmer.Root.GetComponentsInChildren<Collider>(true))
        {
            if (collider != farmerController)
            {
                collider.enabled = false;
            }
        }
        farmerImportedModel = null;
        AttachImportedVillagerVisual(farmer, "middle-aged-man", 1.78f);
        farmerImportedModel = farmer.ImportedModel;
        farmerImportedBasePosition = farmer.ImportedBaseLocalPosition;
        playerImportedResource = "middle-aged-man";
        ApplyPlayerAppearance();
        farmerRenderers = farmer.Root.GetComponentsInChildren<Renderer>(true);
        CreateHeldItemModels(robeCream, robeRust, robeTeal, robeBlue, warmMetal, fruitRed, dark, glass, palmLeaf, roof);
        farmer.Root.gameObject.SetActive(false);
        sceneCamera = CreateCamera(world);
        journeyColorGrade = sceneCamera.GetComponent<JourneyColorGrade>();
        cameraYaw = vehicle.eulerAngles.y;
        targetCameraYaw = cameraYaw;
        targetCameraPitch = cameraPitch;
        if (Application.isPlaying)
        {
            SetupAudio(world);
        }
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
        journeyColorGrade = sceneCamera != null ? sceneCamera.GetComponent<JourneyColorGrade>() : null;
    }

    private static void SetupLighting()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.5f, 0.58f, 0.72f);
        RenderSettings.ambientEquatorColor = new Color(0.52f, 0.45f, 0.37f);
        RenderSettings.ambientGroundColor = new Color(0.3f, 0.24f, 0.18f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.78f, 0.62f, 0.46f);
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.0022f;

        GameObject lightObject = new GameObject("Desert sunset light");
        Light sun = lightObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = new Color(1f, 0.87f, 0.74f);
        sun.intensity = 1.22f;
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.92f;
        sun.shadowResolution = UnityEngine.Rendering.LightShadowResolution.VeryHigh;
        sun.shadowBias = 0.04f;
        sun.shadowNormalBias = 0.35f;
        lightObject.transform.rotation = Quaternion.Euler(28f, -32f, 0f);
        RenderSettings.sun = sun;
        QualitySettings.shadowDistance = 130f;
        QualitySettings.shadowCascades = 4;
        QualitySettings.shadowResolution = UnityEngine.ShadowResolution.VeryHigh;
        QualitySettings.shadowProjection = ShadowProjection.StableFit;
        QualitySettings.antiAliasing = 4;
    }

    private void CreateSunriseSkybox()
    {
        Shader skyShader = Shader.Find("JourneyOfDust/DayNightSkybox");
        if (skyShader == null)
        {
            Material sunriseSkybox = Resources.Load<Material>("Materials/SunsetSkybox");
            if (sunriseSkybox != null)
            {
                RenderSettings.skybox = sunriseSkybox;
            }

            return;
        }

        dayNightSkyMaterial = new Material(skyShader)
        {
            name = "Day Night Sky"
        };
        Texture2D skyPhoto = Resources.Load<Texture2D>("Textures/DesertSky");
        if (skyPhoto != null)
        {
            dayNightSkyMaterial.SetTexture("_SkyTexture", skyPhoto);
            dayNightSkyMaterial.SetFloat("_SkyExposure", 0.85f);
            dayNightSkyMaterial.SetFloat("_SkyPhotoBlend", 1f);
        }
        RenderSettings.skybox = dayNightSkyMaterial;

        GameObject sunObject = GameObject.Find("Desert sunset light");
        if (sunObject != null)
        {
            sunLight = sunObject.GetComponent<Light>();
        }

        UpdateDaySky();
    }

    private struct SkyStage
    {
        public float Hour;
        public Color Top;
        public Color Horizon;
        public Color Ground;
        public Color Sun;
        public Color Fog;
        public Color Ambient;
        public Color Light;
        public float LightIntensity;
        public float Stars;
    }

    private static readonly SkyStage[] SkyStages =
    {
        new SkyStage
        {
            Hour = DayStartHour,
            Top = new Color(0.2f, 0.33f, 0.64f),
            Horizon = new Color(1f, 0.64f, 0.46f),
            Ground = new Color(0.42f, 0.29f, 0.22f),
            Sun = new Color(1f, 0.76f, 0.5f),
            Fog = new Color(0.93f, 0.68f, 0.54f),
            Ambient = new Color(0.44f, 0.36f, 0.36f),
            Light = new Color(1f, 0.7f, 0.48f),
            LightIntensity = 1.05f,
            Stars = 0.2f
        },
        new SkyStage
        {
            Hour = 9f,
            Top = new Color(0.13f, 0.46f, 0.94f),
            Horizon = new Color(0.68f, 0.9f, 1f),
            Ground = new Color(0.56f, 0.44f, 0.33f),
            Sun = new Color(1f, 0.96f, 0.84f),
            Fog = new Color(0.76f, 0.89f, 0.99f),
            Ambient = new Color(0.48f, 0.5f, 0.54f),
            Light = new Color(1f, 0.95f, 0.86f),
            LightIntensity = 1.35f,
            Stars = 0f
        },
        new SkyStage
        {
            Hour = 13f,
            Top = new Color(0.08f, 0.4f, 0.92f),
            Horizon = new Color(0.6f, 0.86f, 1f),
            Ground = new Color(0.6f, 0.48f, 0.36f),
            Sun = new Color(1f, 0.98f, 0.9f),
            Fog = new Color(0.72f, 0.87f, 0.98f),
            Ambient = new Color(0.52f, 0.54f, 0.56f),
            Light = new Color(1f, 0.97f, 0.9f),
            LightIntensity = 1.45f,
            Stars = 0f
        },
        new SkyStage
        {
            Hour = 17.5f,
            Top = new Color(0.2f, 0.48f, 0.88f),
            Horizon = new Color(1f, 0.8f, 0.46f),
            Ground = new Color(0.5f, 0.36f, 0.27f),
            Sun = new Color(1f, 0.84f, 0.5f),
            Fog = new Color(0.93f, 0.72f, 0.5f),
            Ambient = new Color(0.46f, 0.38f, 0.33f),
            Light = new Color(1f, 0.8f, 0.54f),
            LightIntensity = 1.15f,
            Stars = 0f
        },
        new SkyStage
        {
            Hour = SunsetHour,
            Top = new Color(0.2f, 0.24f, 0.52f),
            Horizon = new Color(1f, 0.46f, 0.28f),
            Ground = new Color(0.28f, 0.2f, 0.19f),
            Sun = new Color(1f, 0.54f, 0.28f),
            Fog = new Color(0.8f, 0.46f, 0.34f),
            Ambient = new Color(0.3f, 0.25f, 0.27f),
            Light = new Color(1f, 0.56f, 0.36f),
            LightIntensity = 0.72f,
            Stars = 0.3f
        },
        new SkyStage
        {
            Hour = 19.6f,
            Top = new Color(0.05f, 0.08f, 0.28f),
            Horizon = new Color(0.28f, 0.2f, 0.4f),
            Ground = new Color(0.08f, 0.08f, 0.14f),
            Sun = new Color(0.5f, 0.4f, 0.5f),
            Fog = new Color(0.14f, 0.12f, 0.22f),
            Ambient = new Color(0.2f, 0.19f, 0.27f),
            Light = new Color(0.55f, 0.6f, 0.88f),
            LightIntensity = 0.32f,
            Stars = 0.8f
        },
        new SkyStage
        {
            Hour = 20.4f,
            Top = new Color(0.06f, 0.07f, 0.26f),
            Horizon = new Color(0.42f, 0.22f, 0.44f),
            Ground = new Color(0.09f, 0.08f, 0.13f),
            Sun = new Color(0.65f, 0.42f, 0.45f),
            Fog = new Color(0.18f, 0.15f, 0.24f),
            Ambient = new Color(0.18f, 0.17f, 0.24f),
            Light = new Color(0.55f, 0.6f, 0.84f),
            LightIntensity = 0.24f,
            Stars = 0.85f
        },
        new SkyStage
        {
            Hour = 22f,
            Top = new Color(0.02f, 0.03f, 0.13f),
            Horizon = new Color(0.07f, 0.1f, 0.22f),
            Ground = new Color(0.04f, 0.04f, 0.08f),
            Sun = new Color(0.4f, 0.45f, 0.65f),
            Fog = new Color(0.05f, 0.07f, 0.14f),
            Ambient = new Color(0.1f, 0.11f, 0.18f),
            Light = new Color(0.45f, 0.52f, 0.8f),
            LightIntensity = 0.16f,
            Stars = 1f
        }
    };

    private static SkyStage SampleSkyStage(float hour)
    {
        if (hour <= SkyStages[0].Hour)
        {
            return SkyStages[0];
        }

        for (int i = 1; i < SkyStages.Length; i++)
        {
            SkyStage next = SkyStages[i];
            if (hour <= next.Hour)
            {
                SkyStage previous = SkyStages[i - 1];
                float t = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(previous.Hour, next.Hour, hour));
                return new SkyStage
                {
                    Hour = hour,
                    Top = Color.Lerp(previous.Top, next.Top, t),
                    Horizon = Color.Lerp(previous.Horizon, next.Horizon, t),
                    Ground = Color.Lerp(previous.Ground, next.Ground, t),
                    Sun = Color.Lerp(previous.Sun, next.Sun, t),
                    Fog = Color.Lerp(previous.Fog, next.Fog, t),
                    Ambient = Color.Lerp(previous.Ambient, next.Ambient, t),
                    Light = Color.Lerp(previous.Light, next.Light, t),
                    LightIntensity = Mathf.Lerp(previous.LightIntensity, next.LightIntensity, t),
                    Stars = Mathf.Lerp(previous.Stars, next.Stars, t)
                };
            }
        }

        return SkyStages[SkyStages.Length - 1];
    }

    private static SkyStage BlendSkyStages(SkyStage from, SkyStage to, float amount)
    {
        return new SkyStage
        {
            Hour = Mathf.Lerp(from.Hour, to.Hour, amount),
            Top = Color.Lerp(from.Top, to.Top, amount),
            Horizon = Color.Lerp(from.Horizon, to.Horizon, amount),
            Ground = Color.Lerp(from.Ground, to.Ground, amount),
            Sun = Color.Lerp(from.Sun, to.Sun, amount),
            Fog = Color.Lerp(from.Fog, to.Fog, amount),
            Ambient = Color.Lerp(from.Ambient, to.Ambient, amount),
            Light = Color.Lerp(from.Light, to.Light, amount),
            LightIntensity = Mathf.Lerp(from.LightIntensity, to.LightIntensity, amount),
            Stars = Mathf.Lerp(from.Stars, to.Stars, amount)
        };
    }

    private void UpdateDaySky()
    {
        bool cinematicSunrise = endingSunriseActive && gameplayEnded;
        float sunriseProgress = cinematicSunrise
            ? Mathf.SmoothStep(
                0f,
                1f,
                Mathf.Clamp01((endingCutsceneElapsed - EndingSunriseStartTime) / EndingSunriseDuration))
            : 0f;
        float hour24 = cinematicSunrise
            ? Mathf.Lerp(22f, DayStartHour + 1.5f, sunriseProgress)
            : DayStartHour + gameplayElapsedSeconds / GameHourDuration;
        float daylightSpan = SunsetHour - DayStartHour;
        float dayFraction = (hour24 - DayStartHour) / daylightSpan;
        float elevation = cinematicSunrise
            ? Mathf.Lerp(-80f, 18f, sunriseProgress)
            : dayFraction >= 0f && dayFraction <= 1f
                ? Mathf.Sin(Mathf.PI * dayFraction) * 66f
                : -Mathf.Clamp((hour24 - SunsetHour) * 26f, 0f, 80f) - 2f;
        float azimuth = Mathf.Lerp(-105f, 105f, Mathf.Clamp01(dayFraction));
        Quaternion sunRotation = cinematicSunrise
            ? Quaternion.Slerp(
                Quaternion.Euler(-80f, 105f, 0f),
                Quaternion.Euler(18f, -105f, 0f),
                sunriseProgress)
            : Quaternion.Euler(elevation, azimuth, 0f);

        if (sunLight != null)
        {
            sunLight.transform.rotation = sunRotation;
        }

        SkyStage stage = cinematicSunrise
            ? BlendSkyStages(SkyStages[SkyStages.Length - 1], SampleSkyStage(DayStartHour + 1.5f), sunriseProgress)
            : SampleSkyStage(hour24);
        float droughtStrength = Mathf.Clamp01(droughtAtmosphereStrength);
        stage.Top = Color.Lerp(stage.Top, new Color(0.62f, 0.55f, 0.43f), droughtStrength * 0.58f);
        stage.Horizon = Color.Lerp(stage.Horizon, new Color(0.88f, 0.72f, 0.53f), droughtStrength * 0.52f);
        stage.Fog = Color.Lerp(stage.Fog, new Color(0.76f, 0.64f, 0.49f), droughtStrength * 0.62f);
        stage.Ambient = Color.Lerp(stage.Ambient, new Color(0.45f, 0.38f, 0.28f), droughtStrength * 0.52f);
        stage.Light = Color.Lerp(stage.Light, new Color(1f, 0.83f, 0.59f), droughtStrength * 0.4f);
        float saltStrength = Mathf.Clamp01(saltyWaterAtmosphereStrength);
        stage.Top = Color.Lerp(stage.Top, new Color(0.49f, 0.59f, 0.66f), saltStrength * 0.62f);
        stage.Horizon = Color.Lerp(stage.Horizon, new Color(0.67f, 0.73f, 0.75f), saltStrength * 0.56f);
        stage.Fog = Color.Lerp(stage.Fog, new Color(0.67f, 0.75f, 0.77f), saltStrength * 0.86f);
        stage.Ambient = Color.Lerp(stage.Ambient, new Color(0.47f, 0.55f, 0.57f), saltStrength * 0.58f);
        stage.Light = Color.Lerp(stage.Light, new Color(0.73f, 0.81f, 0.84f), saltStrength * 0.52f);
        float rainStrength = Mathf.Clamp01(rainAtmosphereStrength);
        stage.Top = Color.Lerp(stage.Top, new Color(0.25f, 0.32f, 0.4f), rainStrength * 0.78f);
        stage.Horizon = Color.Lerp(stage.Horizon, new Color(0.44f, 0.5f, 0.55f), rainStrength * 0.74f);
        stage.Fog = Color.Lerp(stage.Fog, new Color(0.41f, 0.48f, 0.54f), rainStrength * 0.8f);
        stage.Ambient = Color.Lerp(stage.Ambient, new Color(0.36f, 0.42f, 0.48f), rainStrength * 0.68f);
        stage.Light = Color.Lerp(stage.Light, new Color(0.58f, 0.66f, 0.74f), rainStrength * 0.56f);
        float dewStrength = Mathf.Clamp01(morningDewAtmosphereStrength);
        stage.Top = Color.Lerp(stage.Top, new Color(0.88f, 0.61f, 0.7f), dewStrength * 0.63f);
        stage.Horizon = Color.Lerp(stage.Horizon, new Color(1f, 0.76f, 0.62f), dewStrength * 0.54f);
        stage.Fog = Color.Lerp(stage.Fog, new Color(0.88f, 0.66f, 0.62f), dewStrength * 0.52f);
        stage.Ambient = Color.Lerp(stage.Ambient, new Color(0.78f, 0.61f, 0.62f), dewStrength * 0.42f);
        stage.Light = Color.Lerp(stage.Light, new Color(1f, 0.9f, 0.64f), dewStrength * 0.52f);

        if (sunLight != null)
        {
            sunLight.color = stage.Light;
            float lightIntensity = Mathf.Lerp(stage.LightIntensity, stage.LightIntensity * 0.9f, droughtStrength);
            lightIntensity = Mathf.Lerp(lightIntensity, stage.LightIntensity * 0.58f, rainStrength);
            lightIntensity = Mathf.Lerp(lightIntensity, stage.LightIntensity * 1.08f, dewStrength);
            sunLight.intensity = lightIntensity;
        }

        RenderSettings.ambientSkyColor = Color.Lerp(stage.Ambient, stage.Top, 0.4f) * 1.25f;
        RenderSettings.ambientEquatorColor = stage.Ambient * 1.05f;
        RenderSettings.ambientGroundColor = Color.Lerp(stage.Ambient, stage.Ground, 0.55f) * 0.8f;
        RenderSettings.fogColor = stage.Fog;
        float fogDensity = Mathf.Lerp(0.0022f, 0.0034f, droughtStrength);
        fogDensity = Mathf.Lerp(fogDensity, 0.0085f, saltStrength);
        fogDensity = Mathf.Lerp(fogDensity, 0.0105f, rainStrength);
        RenderSettings.fogDensity = fogDensity;

        float nightGlow = cinematicSunrise
            ? 1f - sunriseProgress
            : Mathf.Clamp01((hour24 - 18.3f) / 1.2f);
        for (int i = 0; i < streetlightLights.Count; i++)
        {
            if (streetlightLights[i] != null)
            {
                streetlightLights[i].intensity = nightGlow * 2.6f;
            }
        }

        if (dayNightSkyMaterial != null)
        {
            Vector3 sunDirection = -(sunRotation * Vector3.forward);
            dayNightSkyMaterial.SetColor("_SkyTop", stage.Top);
            dayNightSkyMaterial.SetColor("_SkyHorizon", stage.Horizon);
            dayNightSkyMaterial.SetColor("_GroundColor", stage.Ground);
            dayNightSkyMaterial.SetColor("_SunColor", stage.Sun);
            dayNightSkyMaterial.SetVector("_SunDir", sunDirection);
            dayNightSkyMaterial.SetFloat("_SunVisibility", Mathf.Clamp01(elevation / 6f));
            Vector3 moonDirection = -sunDirection;
            dayNightSkyMaterial.SetVector("_MoonDir", moonDirection);
            dayNightSkyMaterial.SetFloat("_MoonVisibility", Mathf.Clamp01((-elevation + 4f) / 14f));
            dayNightSkyMaterial.SetFloat("_Stars", stage.Stars);
            dayNightSkyMaterial.SetFloat("_OvercastStrength", rainStrength);
        }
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
        terrainObject.AddComponent<MeshCollider>().sharedMesh = terrain;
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

        // Invisible barriers so the SUV stays on the stretch of road where the village lives.
        GameObject roadEndBarrier = new GameObject("Road end invisible barrier");
        roadEndBarrier.transform.SetParent(parent, false);
        roadEndBarrier.transform.localPosition = new Vector3(0f, 2.5f, 186f);
        roadEndBarrier.AddComponent<BoxCollider>().size = new Vector3(26f, 5f, 1.5f);
        GameObject roadStartBarrier = new GameObject("Road start invisible barrier");
        roadStartBarrier.transform.SetParent(parent, false);
        roadStartBarrier.transform.localPosition = new Vector3(0f, 2.5f, -29f);
        roadStartBarrier.AddComponent<BoxCollider>().size = new Vector3(26f, 5f, 1.5f);
    }

    private void CreateHome(Transform parent, Material wall, Material roof, Material dark)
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
        CreateHomeLantern(parent, home + new Vector3(0f, 3.65f, 0.45f), lamp, brass);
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
        homeDoorPivot = new GameObject("Front door hinge").transform;
        homeDoorPivot.SetParent(parent, false);
        homeDoorPivot.localPosition = home + new Vector3(-0.775f, 0f, -3.56f);
        CreateBox("Front door", homeDoorPivot, dark, new Vector3(0.775f, 1.2f, 0f), new Vector3(1.55f, 2.4f, 0.12f));
        CreateBox("Door upper inset", homeDoorPivot, wood, new Vector3(0.775f, 1.78f, -0.08f), new Vector3(0.95f, 0.78f, 0.04f));
        CreateBox("Door lower inset", homeDoorPivot, wood, new Vector3(0.775f, 0.65f, -0.08f), new Vector3(0.95f, 0.72f, 0.04f));
        CreateBox("Door brass handle", homeDoorPivot, brass, new Vector3(1.29f, 1.15f, -0.13f), new Vector3(0.09f, 0.18f, 0.08f));
        CreateBox("Door lintel", parent, roof, home + new Vector3(0f, 2.48f, -3.64f), new Vector3(1.9f, 0.16f, 0.3f));
        CreateBox("Door jamb left", parent, roof, home + new Vector3(-0.88f, 1.2f, -3.64f), new Vector3(0.14f, 2.4f, 0.3f));
        CreateBox("Door jamb right", parent, roof, home + new Vector3(0.88f, 1.2f, -3.64f), new Vector3(0.14f, 2.4f, 0.3f));
        CreateStoneArch(parent, roof, home, Vector3.zero, 0.62f, 8);
        CreateBox("Upper floor door inset", parent, wood, home + new Vector3(0f, 6.45f, -3.65f), new Vector3(0.9f, 1.65f, 0.04f));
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

    private static void CreateHomeLantern(Transform parent, Vector3 position, Material glow, Material brass)
    {
        CreateShape("Majlis lantern chain", parent, brass, PrimitiveType.Cylinder, position + new Vector3(0f, 0.62f, 0f), new Vector3(0.035f, 0.22f, 0.035f));
        CreateShape("Majlis lantern crown", parent, brass, PrimitiveType.Cylinder, position + new Vector3(0f, 0.3f, 0f), new Vector3(0.3f, 0.08f, 0.3f));
        CreateShape("Majlis lantern glow", parent, glow, PrimitiveType.Sphere, position, new Vector3(0.22f, 0.32f, 0.22f));
        CreateShape("Majlis lantern base", parent, brass, PrimitiveType.Cylinder, position + new Vector3(0f, -0.34f, 0f), new Vector3(0.25f, 0.07f, 0.25f));

        for (int corner = -1; corner <= 1; corner += 2)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                CreateBox(
                    "Majlis lantern brass grille",
                    parent,
                    brass,
                    position + new Vector3(corner * 0.2f, 0f, side * 0.2f),
                    new Vector3(0.035f, 0.62f, 0.035f));
            }
        }

        GameObject lightObject = new GameObject("Warm light inside family home");
        lightObject.transform.SetParent(parent, false);
        lightObject.transform.localPosition = position;
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.62f, 0.34f);
        light.intensity = 1.25f;
        light.range = 9f;
        light.shadows = LightShadows.None;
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
        wife = CreateVillager(
            parent, "Wife", new Vector3(HomeX + 0.3f, 0f, HomeZ - 5.55f),
            robeTeal, scarfGold, skin, animalEye, eyeWhite, cheek, true, false, true, 1.8f, 0f);
        wife.EagerlyWaiting = true;
        AttachImportedVillagerVisual(wife, "realistic-woman", 1.62f);
        villagers.Add(wife);
        VillagerRig daughter = CreateVillager(
            parent, "Daughter waiting", new Vector3(HomeX - 1.35f, 0f, HomeZ - 5.05f),
            robeRust, robeCream, skin, animalEye, eyeWhite, cheek, true, true, true, 3.2f, 0f);
        daughter.EagerlyWaiting = true;
        AttachImportedVillagerVisual(daughter, "realistic-young-woman", 1.3f);
        villagers.Add(daughter);
        VillagerRig son = CreateVillager(
            parent, "Son waiting", new Vector3(HomeX + 1.85f, 0f, HomeZ - 5.05f),
            robeBlue, robeCream, skin, animalEye, eyeWhite, cheek, false, true, true, 4.9f, 0f);
        son.EagerlyWaiting = true;
        AttachImportedVillagerVisual(son, "realistic-human", 1.18f);
        villagers.Add(son);
        CreateShape("Wife empty serving bowl", parent, robeCream, PrimitiveType.Cylinder, new Vector3(HomeX + 0.3f, GetTerrainHeight(HomeX + 0.3f, HomeZ - 5.9f) + 0.08f, HomeZ - 5.95f), new Vector3(0.28f, 0.045f, 0.28f));
        CreateShape("Daughter empty bowl", parent, robeRust, PrimitiveType.Cylinder, new Vector3(HomeX - 1.15f, GetTerrainHeight(HomeX - 1.15f, HomeZ - 5.5f) + 0.05f, HomeZ - 5.55f), new Vector3(0.16f, 0.03f, 0.16f));
        CreateShape("Son empty bowl", parent, robeBlue, PrimitiveType.Cylinder, new Vector3(HomeX + 1.65f, GetTerrainHeight(HomeX + 1.65f, HomeZ - 5.5f) + 0.05f, HomeZ - 5.55f), new Vector3(0.16f, 0.03f, 0.16f));
        CreateSignText(parent, "Family waiting label", "YOUR FAMILY IS WAITING", new Vector3(HomeX, GetTerrainHeight(HomeX, HomeZ - 5.6f) + 2.7f, HomeZ - 5.6f), 34, 0.075f);
        villagers.Add(CreateVillager(
            parent, "Village neighbor", new Vector3(HomeX + 7.4f, 0f, HomeZ + 0.8f),
            robeBlue, robeCream, skin, animalEye, eyeWhite, cheek, false, false, true, 4.7f, 0f));

        villagers.Add(CreateVillager(
            parent, "Town elder by the well", new Vector3(-27f, 0f, 90f),
            robeCream, scarfGold, skin, animalEye, eyeWhite, cheek, false, false, true, 5.4f, 1.1f));
        villagers.Add(CreateVillager(
            parent, "Town water carrier", new Vector3(-33f, 0f, 89f),
            robeBlue, scarfGold, skin, animalEye, eyeWhite, cheek, false, false, true, 6.1f, 0.8f));
        villagers.Add(CreateVillager(
            parent, "Town girl running", new Vector3(10f, 0f, 84f),
            robeRust, robeCream, skin, animalEye, eyeWhite, cheek, true, true, true, 7.3f, 1.7f));
        villagers.Add(CreateVillager(
            parent, "Town boy playing", new Vector3(21f, 0f, 88f),
            robeTeal, robeCream, skin, animalEye, eyeWhite, cheek, false, true, true, 8.6f, 1.5f));
        villagers.Add(CreateVillager(
            parent, "Townsperson at the stalls", new Vector3(4f, 0f, 88f),
            robeCream, scarfGold, skin, animalEye, eyeWhite, cheek, false, false, true, 9.4f, 0.7f));
        villagers.Add(CreateVillager(
            parent, "Townsperson from the lane", new Vector3(-38f, 0f, 96f),
            robeBlue, robeCream, skin, animalEye, eyeWhite, cheek, false, false, true, 10.2f, 0.9f));

        AddStyledTownsperson(parent, "Townsperson in cream dishdasha", new Vector3(-8f, 0f, 79f), 115f, robeCream, scarfGold, false, 11.1f, skin, animalEye, eyeWhite, cheek);
        AddStyledTownsperson(parent, "Townswoman in teal abaya", new Vector3(-3f, 0f, 75f), 205f, robeTeal, scarfGold, true, 11.8f, skin, animalEye, eyeWhite, cheek);
        AddStyledTownsperson(parent, "Town elder", new Vector3(-24f, 0f, 77f), 85f, robeBlue, robeCream, false, 12.5f, skin, animalEye, eyeWhite, cheek);
        AddStyledTownsperson(parent, "Town elder by the orchard", new Vector3(-34f, 0f, 96f), 45f, robeRust, scarfGold, false, 13.2f, skin, animalEye, eyeWhite, cheek);
        AddStyledTownsperson(parent, "Townsperson in blue dishdasha", new Vector3(-18f, 0f, 107f), 170f, robeBlue, robeCream, false, 13.9f, skin, animalEye, eyeWhite, cheek);
        AddStyledTownsperson(parent, "Townsperson in cream dishdasha", new Vector3(4f, 0f, 83f), 255f, robeCream, scarfGold, false, 14.6f, skin, animalEye, eyeWhite, cheek);
        AddStyledTownsperson(parent, "Townswoman in rust abaya", new Vector3(14f, 0f, 88f), 300f, robeRust, scarfGold, true, 15.3f, skin, animalEye, eyeWhite, cheek);
        AddStyledTownsperson(parent, "Townswoman in gold-trimmed abaya", new Vector3(22f, 0f, 81f), 200f, robeTeal, robeCream, true, 16f, skin, animalEye, eyeWhite, cheek);
        AddStyledTownsperson(parent, "Townsperson in teal dishdasha", new Vector3(30f, 0f, 78f), 125f, robeTeal, robeCream, false, 16.7f, skin, animalEye, eyeWhite, cheek);
        AddStyledTownsperson(parent, "Young townswoman", new Vector3(40f, 0f, 86f), 245f, robeRust, scarfGold, true, 17.4f, skin, animalEye, eyeWhite, cheek);
        AddStyledTownsperson(parent, "Townswoman by the farm road", new Vector3(-44f, 0f, 101f), 160f, robeBlue, scarfGold, true, 18.1f, skin, animalEye, eyeWhite, cheek);
        AddStyledTownsperson(parent, "Townsperson by the canal", new Vector3(47f, 0f, 102f), 205f, robeCream, scarfGold, false, 18.8f, skin, animalEye, eyeWhite, cheek);
        AddStyledTownsperson(parent, "Townsperson in rust dishdasha", new Vector3(-20f, 0f, 61f), 20f, robeRust, robeCream, false, 19.5f, skin, animalEye, eyeWhite, cheek);
        AddStyledTownsperson(parent, "Townswoman by the palms", new Vector3(35f, 0f, 60f), 330f, robeTeal, scarfGold, true, 20.2f, skin, animalEye, eyeWhite, cheek);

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
        Material irrigationWater = LoadMaterial("IrrigationWater");
        irrigationHoseMaterial = new Material(irrigationWater)
        {
            name = "Irrigation Hose",
            color = new Color(0.06f, 0.48f, 0.95f)
        };
        Material fruitRed = LoadMaterial("FruitRed");
        Material fruitOrange = LoadMaterial("FruitOrange");
        Material fruitYellow = LoadMaterial("FruitYellow");
        Material fruitGreen = LoadMaterial("FruitGreen");
        Material fruitDate = LoadMaterial("FruitDate");
        Material wall = LoadMaterial("HouseWall");
        Material wood = LoadMaterial("PalmTrunk");
        Material palmLeaf = LoadMaterial("PalmLeaf");
        Material roof = LoadMaterial("Roof");
        Material dark = LoadMaterial("Dark");
        Material glass = LoadMaterial("Glass");
        Material sign = LoadMaterial("RoadSignFace");
        Material steel = LoadMaterial("GalvanizedSteel");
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
        Material lamp = LoadMaterial("Headlight");
        Material[] fruitMaterials = { fruitRed, fruitOrange, fruitYellow, fruitGreen, fruitDate };

        CreateDirtPath(parent, dirt, new Vector3(-4.5f, 0f, 78f), new Vector3(22f, 0f, 78f), 4f);
        CreateDirtPath(parent, dirt, new Vector3(-4.5f, 0f, 78f), new Vector3(-17f, 0f, 78f), 4f);
        CreateDirtPath(parent, dirt, new Vector3(-4.5f, 0f, 78f), new Vector3(-27f, 0f, 78f), 3f);
        CreateDirtPath(parent, dirt, new Vector3(-27f, 0f, 78f), new Vector3(-27f, 0f, 81f), 2.6f);
        CreateDirtPath(parent, dirt, new Vector3(-27f, 0f, 78f), new Vector3(-36f, 0f, 99f), 2.8f);
        CreateDirtPath(parent, dirt, new Vector3(-4.5f, 0f, 78f), new Vector3(-20f, 0f, 64.5f), 2.4f);
        CreateDirtPath(parent, dirt, new Vector3(4.5f, 0f, 78f), new Vector3(29f, 0f, 64.5f), 2.4f);
        CreateDirtPath(parent, dirt, new Vector3(-27f, 0f, 78f), new Vector3(-39f, 0f, 77.5f), 2.4f);
        CreateDirtPath(parent, dirt, new Vector3(20f, 0f, 78f), new Vector3(39f, 0f, 74f), 2.4f);
        CreateDirtPath(parent, dirt, new Vector3(6f, 0f, 78f), new Vector3(6f, 0f, 82.4f), 2.4f);
        CreateDirtPath(parent, dirt, new Vector3(12f, 0f, 78f), new Vector3(12f, 0f, 82.4f), 2.4f);
        CreateDirtPath(parent, dirt, new Vector3(20f, 0f, 78f), new Vector3(20f, 0f, 91.5f), 3f);
        CreateDirtPath(parent, dirt, new Vector3(-4.55f, 0f, SouqCenterZ), new Vector3(SouqCenterX + 9.1f, 0f, SouqCenterZ), 2.4f);

        CreateVillageMasjid(parent, new Vector3(-39f, 0f, 106f), wall, roof, dark, wood, glass, metal, cream, teal);
        CreateVillageMajlis(parent, new Vector3(-27f, 0f, 84f), wall, roof, dark, wood, metal, cream, rust, teal);
        CreateVillageWell(parent, new Vector3(-30f, 0f, 94f), roof, dark, wood, metal, glass, teal);
        CreateVillageHouse(parent, "West edge home", new Vector3(-20f, 0f, 68f), wall, roof, dark, wood, cream, teal, metal);
        CreateVillageHouse(parent, "East road home", new Vector3(29f, 0f, 68f), wall, roof, dark, wood, rust, cream, metal);
        CreateVillageHouse(parent, "West market home", new Vector3(-39f, 0f, 82f), wall, roof, dark, wood, teal, cream, metal);
        CreateVillageHouse(parent, "South market home", new Vector3(39f, 0f, 78f), wall, roof, dark, wood, cream, rust, metal);
        CreateVillageHouse(parent, "Northwest lane home", new Vector3(-49f, 0f, 96f), wall, roof, dark, wood, teal, cream, metal);
        CreateVillageHouse(parent, "Northeast lane home", new Vector3(49f, 0f, 102f), wall, roof, dark, wood, rust, teal, metal);
        CreateVillageHouse(parent, "Southwest lane home", new Vector3(-22f, 0f, 55f), wall, roof, dark, wood, cream, teal, metal);
        CreateVillageHouse(parent, "Southeast lane home", new Vector3(36f, 0f, 54f), wall, roof, dark, wood, teal, cream, metal);
        CreateTownBeautification(parent, wall, wood, palmLeaf, roof, cream, teal, rust, blue, fruitYellow, fruitRed);
        CreateFuelStation(parent, dirt, cream, rust, roof, dark, glass, metal, sign, new Vector3(-12f, 0f, 78f));
        CreateOmaniSouq(
            parent,
            new Vector3(SouqCenterX, 0f, SouqCenterZ),
            dirt,
            wall,
            wood,
            roof,
            cream,
            rust,
            sign,
            metal,
            lamp);
        CreateFruitStall(parent, "West fruit stall", new Vector3(6f, 0f, 85f), wood, dirt, cream, rust, teal, sign, fruitMaterials);
        CreateFruitStall(parent, "East fruit stall", new Vector3(12f, 0f, 85f), wood, dirt, cream, teal, rust, sign, fruitMaterials);
        CreatePublicWashrooms(parent, new Vector3(23f, 0f, 86f), wall, roof, dark, teal, sign);
        CreateCropPlot(parent, "West vegetable plot", new Vector3(24f, 0f, 99f), cropSoil, irrigationWater, irrigationHoseMaterial, wood, sign);
        CreateCropPlot(parent, "East vegetable plot", new Vector3(34f, 0f, 99f), cropSoil, irrigationWater, irrigationHoseMaterial, wood, sign);
        CreateFarmRoadSign(parent, wood, sign, steel, cream);
        villageChief = CreateVillager(
            parent, "Village chief", new Vector3(5.4f, 0f, 82.5f),
            cream, cream, skin, eyes, eyeWhite, cheeks, false, false, true, 2.4f, 0f);
        AttachImportedVillagerVisual(villageChief, "realistic-old-man", 1.72f);
        villagers.Add(villageChief);
        float chiefGround = GetTerrainHeight(5.4f, 82.5f);
        CreateSignText(parent, "Village chief name tag", "VILLAGE CHIEF", new Vector3(5.4f, chiefGround + 2.25f, 82.5f), 40, 0.13f);
        Transform chiefStaff = CreateShape("Village chief staff", parent, wood, PrimitiveType.Cylinder, new Vector3(6.0f, chiefGround + 0.85f, 82.5f), new Vector3(0.07f, 0.95f, 0.07f));
        CreateShape("Village chief staff head", chiefStaff, cream, PrimitiveType.Sphere, new Vector3(0f, 1.05f, 0f), new Vector3(0.2f, 0.16f, 0.2f));
        float seedTrayZ = SouqCenterZ - 16.3f;
        CreateSeedPickup(parent, "Wheat Seeds", FarmItemType.WheatSeeds, new Vector3(SouqCenterX - 6.4f, 0f, seedTrayZ), wood, cream, fruitYellow);
        CreateSeedPickup(parent, "Barley Seeds", FarmItemType.BarleySeeds, new Vector3(SouqCenterX - 3.2f, 0f, seedTrayZ), wood, cream, fruitGreen);
        CreateSeedPickup(parent, "Tomato Seeds", FarmItemType.TomatoSeeds, new Vector3(SouqCenterX, 0f, seedTrayZ), wood, rust, fruitRed);
        CreateSeedPickup(parent, "Cucumber Seeds", FarmItemType.CucumberSeeds, new Vector3(SouqCenterX + 3.2f, 0f, seedTrayZ), wood, teal, fruitGreen);
        CreateSeedPickup(parent, "Omani Pomegranate Seeds", FarmItemType.PomegranateSeeds, new Vector3(SouqCenterX + 6.4f, 0f, seedTrayZ), wood, rust, fruitRed);
        CreateSeedPickup(parent, "Saline Seeds", FarmItemType.SalineSeeds,
            new Vector3(SouqCenterX, 0f, seedTrayZ + 3.2f), wood, cream, fruitYellow);
        FarmItemType[] bioTechItems =
        {
            FarmItemType.DripIrrigation,
            FarmItemType.Mulch,
            FarmItemType.Hydrogel,
            FarmItemType.ShadeNet,
            FarmItemType.BioFertilizer,
            FarmItemType.Fence
        };
        string[] bioTechNames =
        {
            "Drip Irrigation",
            "Mulch",
            "Hydrogel",
            "Shade Net",
            "Bio Fertilizer",
            "Fence"
        };
        float bioTechTrayZ = SouqCenterZ + 13.5f;
        for (int i = 0; i < bioTechItems.Length; i++)
        {
            CreateBioTechPickup(
                parent,
                bioTechNames[i],
                bioTechItems[i],
                new Vector3(SouqCenterX - 6.4f + i * 2.56f, 0f, bioTechTrayZ),
                wood,
                dark,
                steel,
                roof,
                glass,
                teal,
                palmLeaf,
                cream);
        }

        CreateSouqCategorySign(parent, "Souq BIO TECH wall signboard", "BIO TECH", true, sign, steel);
        CreateSouqCategorySign(parent, "Souq SEEDS wall signboard", "SEEDS", false, sign, steel);
        CreateWateringCanPickup(parent, new Vector3(34f, 0f, 92.8f), wood, metal, dark);
        CreateSouqCashier(parent, wood, cream, sign, metal);
        CreateSouqTailor(parent, wood, cream, sign, metal, teal, blue);

        VillagerRig vendorOne = CreateVillager(
            parent, "Fruit vendor one", new Vector3(6f, 0f, 87f),
            cream, scarf, skin, eyes, eyeWhite, cheeks, false, false, true, 5.2f, 0f);
        AttachImportedVillagerVisual(vendorOne, "realistic-man", 1.74f);
        villagers.Add(vendorOne);
        VillagerRig vendorTwo = CreateVillager(
            parent, "Fruit vendor two", new Vector3(12f, 0f, 87f),
            blue, cream, skin, eyes, eyeWhite, cheeks, false, false, true, 2.1f, 0f);
        AttachImportedVillagerVisual(vendorTwo, "realistic-woman", 1.64f);
        villagers.Add(vendorTwo);

        VillagerRig womanOne = CreateVillager(
            parent, "Woman in teal hijab", new Vector3(16f, 0f, 80f),
            teal, scarf, skin, eyes, eyeWhite, cheeks, true, false, true, 1.3f, 0f);
        womanOne.Root.localRotation = Quaternion.Euler(0f, 90f, 0f);
        AttachImportedVillagerVisual(womanOne, "realistic-female-character", 1.62f, 90f);
        villagers.Add(womanOne);
        VillagerRig womanTwo = CreateVillager(
            parent, "Woman in rust hijab", new Vector3(19f, 0f, 80f),
            rust, cream, skin, eyes, eyeWhite, cheeks, true, false, true, 3.8f, 0f);
        womanTwo.Root.localRotation = Quaternion.Euler(0f, 270f, 0f);
        AttachImportedVillagerVisual(womanTwo, "realistic-woman", 1.64f, 270f);
        villagers.Add(womanTwo);

        villagers.Add(CreateVillager(
            parent, "Market child runner one", new Vector3(7f, 0f, 79f),
            rust, cream, skin, eyes, eyeWhite, cheeks, false, true, false, 0.7f, 1.8f));
        villagers.Add(CreateVillager(
            parent, "Market girl runner", new Vector3(17f, 0f, 83f),
            blue, scarf, skin, eyes, eyeWhite, cheeks, true, true, false, 2.9f, 1.7f));
        villagers.Add(CreateVillager(
            parent, "Fuel attendant", new Vector3(-10f, 0f, 80f),
            blue, scarf, skin, eyes, eyeWhite, cheeks, false, false, false, 0.9f, 0f));

        string[] shopperModels = { "realistic-man", "realistic-woman", "man-in-casual-clothes", "realistic-old-man", "realistic-human" };
        float[] shopperHeights = { 1.75f, 1.62f, 1.78f, 1.68f, 1.76f };
        VillagerRig[] shopperRigs =
        {
            CreateSouqShopper(parent, "Souq shopper one", new Vector3(SouqCenterX - 6f, 0f, SouqCenterZ), cream, scarf, skin, eyes, eyeWhite, cheeks, false, 0.2f, 1.3f),
            CreateSouqShopper(parent, "Souq shopper two", new Vector3(SouqCenterX - 3f, 0f, SouqCenterZ), teal, scarf, skin, eyes, eyeWhite, cheeks, true, 1.6f, 1.3f),
            CreateSouqShopper(parent, "Souq shopper three", new Vector3(SouqCenterX, 0f, SouqCenterZ), blue, cream, skin, eyes, eyeWhite, cheeks, false, 3.1f, 1.3f),
            CreateSouqShopper(parent, "Souq shopper four", new Vector3(SouqCenterX + 3f, 0f, SouqCenterZ), rust, scarf, skin, eyes, eyeWhite, cheeks, false, 4.7f, 1.3f),
            CreateSouqShopper(parent, "Souq shopper five", new Vector3(SouqCenterX + 6f, 0f, SouqCenterZ), blue, cream, skin, eyes, eyeWhite, cheeks, true, 5.9f, 1.3f)
        };
        for (int shopper = 0; shopper < shopperRigs.Length; shopper++)
        {
            AttachImportedVillagerVisual(shopperRigs[shopper], shopperModels[shopper], shopperHeights[shopper]);
            villagers.Add(shopperRigs[shopper]);
        }
    }

    private VillagerRig CreateSouqShopper(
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
        float phase,
        float wanderRadius)
    {
        VillagerRig shopper = CreateVillager(
            parent,
            name,
            position,
            robe,
            headCover,
            skin,
            eyes,
            eyeWhite,
            cheeks,
            wearsHijab,
            false,
            true,
            phase,
            wanderRadius);
        foreach (Collider collider in shopper.Root.GetComponentsInChildren<Collider>(true))
        {
            collider.enabled = false;
        }

        return shopper;
    }

    private static void CreateOmaniSouq(
        Transform parent,
        Vector3 center,
        Material dirt,
        Material wall,
        Material wood,
        Material roof,
        Material cream,
        Material rust,
        Material sign,
        Material brass,
        Material lamp)
    {
        Transform souq = new GameObject("Omani souq").transform;
        souq.SetParent(parent, false);
        souq.localPosition = new Vector3(center.x, GetTerrainHeight(center.x, center.z), center.z);

        CreateBox("Souq level floor base", souq, dirt, new Vector3(0f, 0.12f, 0f), new Vector3(18.5f, 0.24f, 42.5f));
        for (int row = 0; row < 14; row++)
        {
            float tileZ = -18.2f + row * 2.8f;
            for (int column = 0; column < 6; column++)
            {
                float tileX = -7f + column * 2.8f;
                CreateBox(
                    "Souq wooden floor tile",
                    souq,
                    wood,
                    new Vector3(tileX, 0.26f, tileZ),
                    new Vector3(2.65f, 0.04f, 2.65f));
            }
        }

        CreateBox("Souq road-facing threshold", souq, roof, new Vector3(8.95f, 0.16f, 0f), new Vector3(0.9f, 0.32f, 6f));

        for (int side = -1; side <= 1; side += 2)
        {
            if (side < 0)
            {
                CreateBox(
                    "Souq concrete side wall",
                    souq,
                    wall,
                    new Vector3(side * 8.8f, 2.375f, 0f),
                    new Vector3(0.55f, 4.75f, 41f));
            }
            else
            {
                for (int section = -1; section <= 1; section += 2)
                {
                    CreateBox(
                        "Souq concrete side wall",
                        souq,
                        wall,
                        new Vector3(side * 8.8f, 2.375f, section * 11.75f),
                        new Vector3(0.55f, 4.75f, 17.5f));
                }

                for (int jamb = -1; jamb <= 1; jamb += 2)
                {
                    CreateBox(
                        "Souq road-facing entrance jamb",
                        souq,
                        wood,
                        new Vector3(side * 8.42f, 2.4f, jamb * 3f),
                        new Vector3(0.3f, 4.8f, 0.42f));
                }

                CreateBox(
                    "Souq road-facing entrance lintel",
                    souq,
                    roof,
                    new Vector3(side * 8.8f, 4.15f, 0f),
                    new Vector3(0.65f, 0.4f, 6.4f));
            }

            for (int bay = -2; bay <= 2; bay++)
            {
                float bayZ = bay * 7.5f;
                if (side > 0 && Mathf.Abs(bayZ) <= 3f)
                {
                    continue;
                }

                CreateBox(
                    "Souq timber wall pier",
                    souq,
                    wood,
                    new Vector3(side * 8.42f, 2.4f, bayZ),
                    new Vector3(0.3f, 4.8f, 0.42f));
            }

            for (int support = -2; support <= 2; support++)
            {
                if (side > 0 && support == 0)
                {
                    continue;
                }

                CreateBox(
                    "Souq tent support post",
                    souq,
                    wood,
                    new Vector3(side * 8.45f, 2.4f, support * 9f),
                    new Vector3(0.28f, 4.8f, 0.28f));
            }
        }

        for (int end = -1; end <= 1; end += 2)
        {
            float endZ = end * 20.25f;
            CreateBox(
                "Souq end wall",
                souq,
                wall,
                new Vector3(0f, 2.375f, endZ),
                new Vector3(18.5f, 4.75f, 0.55f));
        }

        CreateBox("Souq entrance signboard", souq, sign, new Vector3(9.18f, 3.78f, 0f), new Vector3(0.18f, 0.72f, 6.2f));
        CreateSignText(souq, "Omani souq sign", "SOUQ AL-BALAD", new Vector3(9.29f, 3.78f, 0f), 42, 0.12f);
        Transform souqSignLettering = souq.Find("Omani souq sign");
        if (souqSignLettering != null)
        {
            souqSignLettering.localRotation = Quaternion.Euler(0f, 90f, 0f);
        }
        souq.Find("Omani souq sign").localRotation = Quaternion.Euler(0f, 90f, 0f);
        CreateBox("Souq central ridge beam", souq, wood, new Vector3(0f, 6.05f, 0f), new Vector3(0.45f, 0.42f, 42f));

        for (int panel = 0; panel < 8; panel++)
        {
            float x = -7.875f + panel * 2.25f;
            float roofY = 6.15f - Mathf.Abs(x) * 0.19f;
            CreateBox(
                "Striped souq tent canopy",
                souq,
                panel % 2 == 0 ? cream : rust,
                new Vector3(x, roofY, 0f),
                new Vector3(2.35f, 0.18f, 42f),
                new Vector3(0f, 0f, x < 0f ? 11f : -11f));
        }

        for (int lantern = 0; lantern < 6; lantern++)
        {
            CreateSouqLantern(souq, brass, lamp, -15f + lantern * 6f);
        }
    }

    private static void CreateSouqLantern(Transform parent, Material brass, Material glow, float z)
    {
        Transform lantern = new GameObject("Omani patterned hanging lantern").transform;
        lantern.SetParent(parent, false);
        lantern.localPosition = new Vector3(0f, 0f, z);

        CreateShape("Lantern ceiling anchor", lantern, brass, PrimitiveType.Cylinder, new Vector3(0f, 5.76f, 0f), new Vector3(0.12f, 0.07f, 0.12f));
        CreateShape("Lantern hanging chain", lantern, brass, PrimitiveType.Cylinder, new Vector3(0f, 5.48f, 0f), new Vector3(0.035f, 0.22f, 0.035f));
        CreateShape("Lantern upper crown", lantern, brass, PrimitiveType.Cylinder, new Vector3(0f, 5.02f, 0f), new Vector3(0.28f, 0.08f, 0.28f));
        CreateShape("Lantern glowing glass", lantern, glow, PrimitiveType.Sphere, new Vector3(0f, 4.63f, 0f), new Vector3(0.2f, 0.34f, 0.2f));
        CreateShape("Lantern lower band", lantern, brass, PrimitiveType.Cylinder, new Vector3(0f, 4.26f, 0f), new Vector3(0.24f, 0.07f, 0.24f));
        CreateShape("Lantern hanging finial", lantern, brass, PrimitiveType.Sphere, new Vector3(0f, 4.11f, 0f), new Vector3(0.09f, 0.12f, 0.09f));

        for (int bar = 0; bar < 8; bar++)
        {
            float angle = bar * Mathf.PI / 4f;
            Vector3 position = new Vector3(Mathf.Cos(angle) * 0.22f, 4.63f, Mathf.Sin(angle) * 0.22f);
            CreateShape("Lantern geometric brass grille", lantern, brass, PrimitiveType.Capsule, position, new Vector3(0.025f, 0.18f, 0.025f));
        }

        GameObject lightObject = new GameObject("Warm yellow souq light");
        lightObject.transform.SetParent(lantern, false);
        lightObject.transform.localPosition = new Vector3(0f, 4.63f, 0f);
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.72f, 0.32f);
        light.intensity = 2f;
        light.range = 9f;
        light.shadows = LightShadows.None;
    }

    private void CreateVillageMasjid(
        Transform parent,
        Vector3 center,
        Material wall,
        Material roof,
        Material dark,
        Material wood,
        Material glass,
        Material brass,
        Material cream,
        Material teal)
    {
        float ground = GetTerrainHeight(center.x, center.z);
        Transform masjid = new GameObject("Village masjid").transform;
        masjid.SetParent(parent, false);
        masjid.localPosition = new Vector3(center.x, ground, center.z);

        CreateBox("Masjid sandstone foundation", masjid, roof, new Vector3(0f, 0.16f, 0f), new Vector3(18f, 0.32f, 14f));
        CreateBox("Masjid western wall", masjid, wall, new Vector3(-8.75f, 2.1f, 0f), new Vector3(0.5f, 4.2f, 14f));
        CreateBox("Masjid eastern wall", masjid, wall, new Vector3(8.75f, 2.1f, 0f), new Vector3(0.5f, 4.2f, 14f));
        CreateBox("Masjid qibla wall", masjid, wall, new Vector3(0f, 2.1f, 6.75f), new Vector3(18f, 4.2f, 0.5f));
        CreateBox("Masjid front west wall", masjid, wall, new Vector3(-6.15f, 2f, -6.75f), new Vector3(5.7f, 4f, 0.5f));
        CreateBox("Masjid front east wall", masjid, wall, new Vector3(6.15f, 2f, -6.75f), new Vector3(5.7f, 4f, 0.5f));
        CreateBox("Masjid flat roof", masjid, roof, new Vector3(0f, 4.18f, 0f), new Vector3(18.5f, 0.32f, 14.5f));

        for (int side = -1; side <= 1; side += 2)
        {
            for (int depth = -1; depth <= 1; depth += 2)
            {
                CreateShape(
                    "Masjid courtyard column",
                    masjid,
                    roof,
                    PrimitiveType.Cylinder,
                    new Vector3(side * 4.9f, 2f, depth * 5.2f),
                    new Vector3(0.34f, 2.15f, 0.34f));
                CreateShape(
                    "Masjid column capital",
                    masjid,
                    brass,
                    PrimitiveType.Cylinder,
                    new Vector3(side * 4.9f, 3.96f, depth * 5.2f),
                    new Vector3(0.5f, 0.14f, 0.5f));
            }
        }

        CreateBox("Masjid entrance lintel", masjid, roof, new Vector3(0f, 4.03f, -6.78f), new Vector3(6.8f, 0.34f, 0.7f));
        CreateBox("Masjid west entrance jamb", masjid, roof, new Vector3(-3.3f, 2f, -6.8f), new Vector3(0.35f, 4f, 0.65f));
        CreateBox("Masjid east entrance jamb", masjid, roof, new Vector3(3.3f, 2f, -6.8f), new Vector3(0.35f, 4f, 0.65f));

        GameObject doors = new GameObject("Masjid double doors");
        doors.transform.SetParent(masjid, false);
        CreateBox("Masjid left door leaf", doors.transform, wood, new Vector3(-1.05f, 1.35f, -6.72f), new Vector3(2.05f, 2.7f, 0.18f));
        CreateBox("Masjid right door leaf", doors.transform, wood, new Vector3(1.05f, 1.35f, -6.72f), new Vector3(2.05f, 2.7f, 0.18f));
        CreateBox("Masjid door left inset", doors.transform, brass, new Vector3(-1.05f, 1.38f, -6.61f), new Vector3(1.45f, 1.85f, 0.035f));
        CreateBox("Masjid door right inset", doors.transform, brass, new Vector3(1.05f, 1.38f, -6.61f), new Vector3(1.45f, 1.85f, 0.035f));
        CreateBox("Masjid entrance step", masjid, roof, new Vector3(0f, 0.22f, -7.3f), new Vector3(5.6f, 0.22f, 1.2f));

        CreateShape("Masjid dome drum", masjid, cream, PrimitiveType.Cylinder, new Vector3(0f, 4.52f, 0f), new Vector3(7.6f, 0.42f, 7.6f));
        CreateShape("Masjid central dome", masjid, teal, PrimitiveType.Sphere, new Vector3(0f, 6.05f, 0f), new Vector3(7.1f, 2.65f, 6.9f));
        CreateShape("Masjid dome finial stem", masjid, brass, PrimitiveType.Cylinder, new Vector3(0f, 7.55f, 0f), new Vector3(0.14f, 0.48f, 0.14f));
        CreateShape("Masjid dome finial", masjid, brass, PrimitiveType.Sphere, new Vector3(0f, 8.08f, 0f), new Vector3(0.42f, 0.5f, 0.42f));

        Vector3 minaret = new Vector3(6.1f, 0f, 4.4f);
        CreateShape("Masjid minaret base", masjid, roof, PrimitiveType.Cylinder, minaret + Vector3.up * 0.7f, new Vector3(2.25f, 0.7f, 2.25f));
        CreateShape("Masjid minaret shaft", masjid, wall, PrimitiveType.Cylinder, minaret + Vector3.up * 5.1f, new Vector3(1.35f, 4.5f, 1.35f));
        for (int band = 0; band < 3; band++)
        {
            float height = 2.2f + band * 2.5f;
            CreateShape("Masjid minaret sandstone band", masjid, brass, PrimitiveType.Cylinder, minaret + Vector3.up * height, new Vector3(1.55f - band * 0.1f, 0.12f, 1.55f - band * 0.1f));
        }
        CreateShape("Masjid minaret balcony", masjid, roof, PrimitiveType.Cylinder, minaret + Vector3.up * 8.1f, new Vector3(2f, 0.18f, 2f));
        CreateShape("Masjid minaret upper shaft", masjid, wall, PrimitiveType.Cylinder, minaret + Vector3.up * 9.25f, new Vector3(0.95f, 1.1f, 0.95f));
        CreateShape("Masjid minaret cap", masjid, teal, PrimitiveType.Sphere, minaret + Vector3.up * 10.65f, new Vector3(1.2f, 1.4f, 1.2f));
        CreateShape("Masjid minaret finial", masjid, brass, PrimitiveType.Sphere, minaret + Vector3.up * 11.55f, new Vector3(0.3f, 0.38f, 0.3f));

        CreateBox("Masjid mihrab niche", masjid, teal, new Vector3(0f, 2f, 6.42f), new Vector3(2.2f, 2.8f, 0.08f));
        CreateBox("Masjid mihrab border", masjid, brass, new Vector3(0f, 3.5f, 6.34f), new Vector3(2.7f, 0.12f, 0.08f));
        for (int rug = 0; rug < 5; rug++)
        {
            float rugX = -6f + rug * 3f;
            CreateDecorationBox("Masjid prayer rug", masjid, rug % 2 == 0 ? teal : cream, new Vector3(rugX, 0.34f, 0f), new Vector3(2.4f, 0.035f, 9.2f));
            CreateDecorationBox("Masjid prayer rug border", masjid, brass, new Vector3(rugX, 0.365f, 0f), new Vector3(0.045f, 0.015f, 8.9f));
        }

        CreateShape("Masjid ablution basin", masjid, glass, PrimitiveType.Cylinder, new Vector3(-5.4f, 0.35f, -9.1f), new Vector3(1.8f, 0.32f, 1.8f));
        CreateShape("Masjid ablution water", masjid, teal, PrimitiveType.Cylinder, new Vector3(-5.4f, 0.53f, -9.1f), new Vector3(1.45f, 0.035f, 1.45f));
        CreateBox("Masjid shaded bench", masjid, wood, new Vector3(5.5f, 0.48f, -9f), new Vector3(3.5f, 0.16f, 0.7f));
        for (int lantern = -1; lantern <= 1; lantern += 2)
        {
            CreateShape("Masjid entrance lantern", masjid, brass, PrimitiveType.Cube, new Vector3(lantern * 3.7f, 2.55f, -7f), new Vector3(0.35f, 0.56f, 0.32f));
        }

        villageInteractions.Add(new VillageInteraction
        {
            Position = masjid.position + new Vector3(0f, 0f, -8.8f),
            Prompt = "Press 'E' to open the masjid doors.",
            ClosePrompt = "Press 'E' to close the masjid doors.",
            Message = "The masjid doors are open. Please be respectful inside.",
            CloseMessage = "The masjid doors are closed.",
            Door = doors
        });
    }

    private void CreateVillageMajlis(
        Transform parent,
        Vector3 center,
        Material wall,
        Material roof,
        Material dark,
        Material wood,
        Material brass,
        Material cream,
        Material rust,
        Material teal)
    {
        float ground = GetTerrainHeight(center.x, center.z);
        Transform majlis = new GameObject("Village majlis").transform;
        majlis.SetParent(parent, false);
        majlis.localPosition = new Vector3(center.x, ground, center.z);

        CreateBox("Majlis raised sandstone floor", majlis, roof, new Vector3(0f, 0.16f, 0f), new Vector3(10f, 0.32f, 7f));
        CreateBox("Majlis rear wall", majlis, wall, new Vector3(0f, 2f, 3.3f), new Vector3(10f, 4f, 0.4f));
        CreateBox("Majlis west half wall", majlis, wall, new Vector3(-4.8f, 1.1f, 0f), new Vector3(0.4f, 2.2f, 6.5f));
        CreateBox("Majlis east half wall", majlis, wall, new Vector3(4.8f, 1.1f, 0f), new Vector3(0.4f, 2.2f, 6.5f));
        CreateBox("Majlis shaded roof", majlis, wood, new Vector3(0f, 4.05f, 0f), new Vector3(10.6f, 0.35f, 7.6f));

        for (int side = -1; side <= 1; side += 2)
        {
            for (int depth = -1; depth <= 1; depth += 2)
            {
                CreateShape("Majlis timber post", majlis, wood, PrimitiveType.Cylinder, new Vector3(side * 4.3f, 2f, depth * 3f), new Vector3(0.25f, 2f, 0.25f));
            }
        }

        CreateBox("Majlis front entry curtain", majlis, teal, new Vector3(0f, 1.65f, -3.18f), new Vector3(3.4f, 3.3f, 0.12f));
        CreateBox("Majlis west cushioned bench", majlis, rust, new Vector3(-3.2f, 0.66f, 1f), new Vector3(2.2f, 0.42f, 1.1f));
        CreateBox("Majlis east cushioned bench", majlis, cream, new Vector3(3.2f, 0.66f, 1f), new Vector3(2.2f, 0.42f, 1.1f));
        CreateBox("Majlis tea table", majlis, wood, new Vector3(0f, 0.52f, -0.5f), new Vector3(1.6f, 0.18f, 1.1f));
        CreateBox("Majlis tea tray", majlis, dark, new Vector3(0f, 0.63f, -0.5f), new Vector3(0.9f, 0.04f, 0.55f));
        CreateShape("Majlis coffee dallah", majlis, brass, PrimitiveType.Cylinder, new Vector3(0f, 0.9f, -0.5f), new Vector3(0.22f, 0.22f, 0.22f));
        CreateBox("Majlis woven rug", majlis, rust, new Vector3(0f, 0.34f, -0.4f), new Vector3(4.5f, 0.035f, 3.8f));

        villageInteractions.Add(new VillageInteraction
        {
            Position = majlis.position + new Vector3(0f, 0f, -4.1f),
            Prompt = "Press 'E' to open the majlis entrance.",
            ClosePrompt = "Press 'E' to close the majlis entrance.",
            Message = "The majlis is open for neighbors to gather.",
            CloseMessage = "The majlis entrance is closed.",
            Door = majlis.Find("Majlis front entry curtain").gameObject
        });
    }

    private void CreateVillageWell(
        Transform parent,
        Vector3 center,
        Material stone,
        Material dark,
        Material wood,
        Material metal,
        Material water,
        Material shade)
    {
        float ground = GetTerrainHeight(center.x, center.z);
        Transform well = new GameObject("Village well").transform;
        well.SetParent(parent, false);
        well.localPosition = new Vector3(center.x, ground, center.z);

        CreateShape("Village well stone rim", well, stone, PrimitiveType.Cylinder, new Vector3(0f, 0.55f, 0f), new Vector3(2.6f, 0.52f, 2.6f));
        CreateShape("Village well dark opening", well, dark, PrimitiveType.Cylinder, new Vector3(0f, 0.83f, 0f), new Vector3(1.9f, 0.04f, 1.9f));
        CreateShape("Village well water", well, water, PrimitiveType.Cylinder, new Vector3(0f, 0.88f, 0f), new Vector3(1.45f, 0.035f, 1.45f));
        for (int side = -1; side <= 1; side += 2)
        {
            CreateShape("Village well timber post", well, wood, PrimitiveType.Cylinder, new Vector3(side * 1.15f, 1.65f, 0f), new Vector3(0.16f, 1.4f, 0.16f));
        }
        CreateShape("Village well crossbar", well, wood, PrimitiveType.Cylinder, new Vector3(0f, 2.95f, 0f), new Vector3(0.13f, 1.45f, 0.13f), new Vector3(0f, 0f, 90f));
        CreateShape("Village well pulley", well, metal, PrimitiveType.Cylinder, new Vector3(0f, 2.78f, 0f), new Vector3(0.28f, 0.1f, 0.28f), new Vector3(0f, 0f, 90f));
        Transform bucket = CreateShape("Village well bucket", well, metal, PrimitiveType.Cylinder, new Vector3(0.22f, 1.45f, 0f), new Vector3(0.32f, 0.36f, 0.32f));
        CreateBox("Village well shade canopy", well, shade, new Vector3(0f, 3.1f, 0f), new Vector3(4.4f, 0.16f, 4.2f));
        CreateBox("Village well low seat", well, wood, new Vector3(2.2f, 0.42f, 1.2f), new Vector3(1.8f, 0.28f, 0.62f));

        villageInteractions.Add(new VillageInteraction
        {
            Position = well.position + new Vector3(0f, 0f, -2f),
            Prompt = "Press 'E' to draw water from the village well.",
            ClosePrompt = "Press 'E' to lower the bucket into the village well.",
            Message = "You draw a cool bucket of water from the shaded village well.",
            CloseMessage = "You lower the bucket back into the village well.",
            MovingPart = bucket,
            DefaultPosition = bucket.localPosition,
            AlternatePosition = new Vector3(bucket.localPosition.x, 0.75f, bucket.localPosition.z)
        });
    }

    private void CreateTownBeautification(
        Transform parent,
        Material wall,
        Material wood,
        Material leaf,
        Material roof,
        Material cream,
        Material teal,
        Material rust,
        Material blue,
        Material yellow,
        Material red)
    {
        Material[] festiveColors =
        {
            new Material(cream) { color = new Color(0.95f, 0.2f, 0.28f) },
            new Material(cream) { color = new Color(1f, 0.7f, 0.12f) },
            new Material(cream) { color = new Color(0.1f, 0.72f, 0.56f) },
            new Material(cream) { color = new Color(0.16f, 0.5f, 0.95f) },
            new Material(cream) { color = new Color(0.86f, 0.3f, 0.86f) },
            new Material(cream) { color = new Color(1f, 0.92f, 0.32f) }
        };
        Material flowerLeaf = new Material(leaf) { color = new Color(0.2f, 0.62f, 0.24f) };

        float[] buntingZ = { 66f, 76f, 88f, 112f, 132f, 150f };
        for (int i = 0; i < buntingZ.Length; i++)
        {
            CreateBuntingLine(
                parent,
                new Vector3(-5.15f, 5.3f, buntingZ[i]),
                new Vector3(5.15f, 5.3f, buntingZ[i]),
                11,
                0.75f + (i % 2) * 0.15f,
                festiveColors,
                wood);
        }

        Vector3[] bedPositions =
        {
            new Vector3(-6.2f, 0f, 80.5f), new Vector3(7.8f, 0f, 80.5f),
            new Vector3(-9.2f, 0f, 124f), new Vector3(8.4f, 0f, 124f),
            new Vector3(-35f, 0f, 89f), new Vector3(42f, 0f, 93f),
            new Vector3(-17f, 0f, 61.5f), new Vector3(31f, 0f, 60.5f)
        };
        for (int i = 0; i < bedPositions.Length; i++)
        {
            Vector3 position = bedPositions[i];
            float ground = GetTerrainHeight(position.x, position.z);
            CreateBox("Town flower bed planter", parent, wood, new Vector3(position.x, ground + 0.14f, position.z), new Vector3(2.3f, 0.28f, 0.82f));
            for (int bloom = -4; bloom <= 4; bloom++)
            {
                float x = position.x + bloom * 0.24f;
                float z = position.z + (bloom % 2) * 0.18f;
                Material bloomMaterial = festiveColors[(i + bloom + 60) % festiveColors.Length];
                CreateShape("Town flower leaf", parent, flowerLeaf, PrimitiveType.Sphere, new Vector3(x, ground + 0.42f, z), new Vector3(0.28f, 0.32f, 0.24f));
                Transform flower = CreateShape("Town flower bloom", parent, bloomMaterial, PrimitiveType.Sphere, new Vector3(x, ground + 0.63f + (bloom % 3) * 0.04f, z), new Vector3(0.2f, 0.17f, 0.2f));
                wavingDecor.Add(new WavingDecor
                {
                    Root = flower,
                    BaseRotation = flower.localRotation,
                    Phase = i * 0.8f + bloom * 0.45f,
                    Amplitude = 4f
                });
            }
        }

        Vector3[] palmPositions =
        {
            new Vector3(-8.8f, 0f, 126f), new Vector3(8.8f, 0f, 126f),
            new Vector3(-31f, 0f, 86f), new Vector3(30f, 0f, 89f),
            new Vector3(-46f, 0f, 90f), new Vector3(45f, 0f, 97f)
        };
        float[] palmHeights = { 7.4f, 7.9f, 8.2f, 7.6f, 8.4f, 7.8f };
        float[] palmRotations = { 20f, 140f, 210f, 310f, 70f, 250f };
        for (int i = 0; i < palmPositions.Length; i++)
        {
            CreateDatePalm(parent, wood, leaf, roof, palmPositions[i], palmHeights[i], palmRotations[i]);
        }

        Vector3[] stallPositions =
        {
            new Vector3(-13f, 0f, 74f), new Vector3(13f, 0f, 74f)
        };
        for (int i = 0; i < stallPositions.Length; i++)
        {
            Vector3 p = stallPositions[i];
            float g = GetTerrainHeight(p.x, p.z);
            CreateBox("Town market table top", parent, wood, new Vector3(p.x, g + 0.86f, p.z), new Vector3(2.6f, 0.16f, 1.1f));
            for (int leg = -1; leg <= 1; leg += 2)
            {
                CreateBox("Town market table leg", parent, wood, new Vector3(p.x + leg * 1.05f, g + 0.43f, p.z), new Vector3(0.16f, 0.86f, 0.94f));
            }
            Material awning = i == 0 ? new Material(yellow) { color = new Color(1f, 0.62f, 0.16f) } : new Material(yellow) { color = new Color(0.18f, 0.62f, 0.72f) };
            CreateBox("Town market striped awning", parent, awning, new Vector3(p.x, g + 2.45f, p.z), new Vector3(3.1f, 0.12f, 1.8f), new Vector3(8f, 0f, 0f));
            Material[] produce = { festiveColors[0], festiveColors[1], festiveColors[2], festiveColors[4] };
            for (int basket = 0; basket < 4; basket++)
            {
                CreateShape("Town market produce basket", parent, wood, PrimitiveType.Cylinder, new Vector3(p.x - 0.9f + basket * 0.6f, g + 1.03f, p.z), new Vector3(0.42f, 0.15f, 0.42f));
                for (int item = 0; item < 4; item++)
                {
                    CreateShape("Town market fruit", parent, produce[(basket + item) % produce.Length], PrimitiveType.Sphere, new Vector3(p.x - 0.9f + basket * 0.6f + (item - 1.5f) * 0.1f, g + 1.2f, p.z + (item % 2) * 0.1f - 0.05f), new Vector3(0.18f, 0.17f, 0.18f));
                }
            }
        }
    }

    private void CreateBuntingLine(
        Transform parent,
        Vector3 start,
        Vector3 end,
        int flagCount,
        float sag,
        Material[] colors,
        Material stringMaterial)
    {
        Vector3 previous = start;
        for (int i = 1; i <= flagCount; i++)
        {
            float t = i / (float)flagCount;
            Vector3 point = Vector3.Lerp(start, end, t) + Vector3.down * (Mathf.Sin(t * Mathf.PI) * sag);
            Vector3 segment = point - previous;
            if (segment.magnitude > 0.01f)
            {
                GameObject line = CreateBox("Bunting string", parent, stringMaterial, (previous + point) * 0.5f, new Vector3(0.028f, 0.028f, segment.magnitude), Quaternion.LookRotation(segment).eulerAngles);
                Collider lineCollider = line.GetComponent<Collider>();
                if (lineCollider != null) lineCollider.enabled = false;
            }
            float flagSize = 0.24f + Mathf.Abs(Mathf.Sin(i * 1.9f)) * 0.05f;
            GameObject flag = CreateBox(
                "Colourful bunting flag",
                parent,
                colors[i % colors.Length],
                point + Vector3.down * (flagSize * 0.62f),
                new Vector3(flagSize * 1.05f, flagSize * 1.32f, 0.028f),
                new Vector3(0f, 0f, Mathf.Sin(i * 1.3f) * 7f));
            Collider flagCollider = flag.GetComponent<Collider>();
            if (flagCollider != null) flagCollider.enabled = false;
            wavingDecor.Add(new WavingDecor
            {
                Root = flag.transform,
                BaseRotation = flag.transform.localRotation,
                Phase = i * 0.73f + start.z * 0.11f,
                Amplitude = 11f
            });
            previous = point;
        }
    }

    private void CreateVillageHouse(
        Transform parent,
        string name,
        Vector3 center,
        Material wall,
        Material roof,
        Material dark,
        Material wood,
        Material doorMaterial,
        Material shutterMaterial,
        Material metal)
    {
        float ground = GetTerrainHeight(center.x, center.z);
        Transform house = new GameObject(name).transform;
        house.SetParent(parent, false);
        house.localPosition = new Vector3(center.x, ground, center.z);

        Color[] pastels =
        {
            new Color(0.9f, 0.84f, 0.72f),
            new Color(0.78f, 0.65f, 0.5f),
            new Color(0.94f, 0.9f, 0.82f),
            new Color(0.72f, 0.55f, 0.4f),
            new Color(0.86f, 0.74f, 0.58f),
            new Color(0.8f, 0.66f, 0.52f),
            new Color(0.91f, 0.85f, 0.76f)
        };
        Color[] trims =
        {
            new Color(0.42f, 0.3f, 0.22f),
            new Color(0.16f, 0.38f, 0.4f),
            new Color(0.62f, 0.34f, 0.2f),
            new Color(0.2f, 0.27f, 0.42f),
            new Color(0.45f, 0.28f, 0.24f),
            new Color(0.26f, 0.36f, 0.26f)
        };
        int seed = 0;
        for (int i = 0; i < name.Length; i++)
        {
            seed = seed * 31 + name[i];
        }

        int paletteIndex = Mathf.Abs(seed) % pastels.Length;
        int trimIndex = Mathf.Abs(seed / 7) % trims.Length;
        Material paintedWall = new Material(wall) { color = pastels[paletteIndex] };
        Material trimPaint = new Material(wall) { color = trims[trimIndex] };
        Material trimPaint2 = new Material(wall) { color = trims[(trimIndex + 2) % trims.Length] };
        Material leafGreen = new Material(wall) { color = new Color(0.22f, 0.55f, 0.24f) };
        Material bloomRed = new Material(wall) { color = new Color(0.95f, 0.28f, 0.34f) };
        Material bloomYellow = new Material(wall) { color = new Color(0.98f, 0.82f, 0.22f) };
        Material bloomPink = new Material(wall) { color = new Color(0.95f, 0.45f, 0.72f) };
        Material[] blooms = { bloomRed, bloomYellow, bloomPink };

        CreateBox("House foundation", house, roof, new Vector3(0f, 0.14f, 0f), new Vector3(7.5f, 0.28f, 6.4f));
        CreateBox("House back wall", house, paintedWall, new Vector3(0f, 1.55f, 3f), new Vector3(7.1f, 2.85f, 0.3f));
        CreateBox("House west side wall", house, paintedWall, new Vector3(-3.4f, 1.55f, 0f), new Vector3(0.3f, 2.85f, 6.2f));
        CreateBox("House east side wall", house, paintedWall, new Vector3(3.4f, 1.55f, 0f), new Vector3(0.3f, 2.85f, 6.2f));
        CreateBox("House front west wall", house, paintedWall, new Vector3(-2.32f, 1.48f, -3f), new Vector3(2.15f, 2.7f, 0.3f));
        CreateBox("House front east wall", house, paintedWall, new Vector3(2.32f, 1.48f, -3f), new Vector3(2.15f, 2.7f, 0.3f));
        CreateBox("House front lintel", house, roof, new Vector3(0f, 2.78f, -3f), new Vector3(2.5f, 0.32f, 0.42f));
        CreateBox("House roof slab", house, roof, new Vector3(0f, 3.02f, 0f), new Vector3(7.7f, 0.32f, 6.6f));
        CreateBox("House roof parapet front", house, paintedWall, new Vector3(0f, 3.35f, -3.2f), new Vector3(7.5f, 0.32f, 0.22f));

        // Painted Omani-style trim: frieze, corner pilasters, tile band and roof crenellations.
        CreateBox("House painted frieze", house, trimPaint, new Vector3(0f, 2.56f, -3.17f), new Vector3(7.16f, 0.2f, 0.08f));
        CreateBox("House west corner pilaster", house, trimPaint, new Vector3(-3.48f, 1.5f, -3.12f), new Vector3(0.2f, 2.9f, 0.18f));
        CreateBox("House east corner pilaster", house, trimPaint, new Vector3(3.48f, 1.5f, -3.12f), new Vector3(0.2f, 2.9f, 0.18f));
        for (int tile = 0; tile < 10; tile++)
        {
            Material tilePaint = tile % 2 == 0 ? trimPaint : trimPaint2;
            CreateBox("House painted tile", house, tilePaint, new Vector3(-3.15f + tile * 0.7f, 2.56f, -3.19f), new Vector3(0.4f, 0.16f, 0.05f));
        }

        for (int tooth = -4; tooth <= 4; tooth++)
        {
            CreateBox("House roof crenellation", house, trimPaint, new Vector3(tooth * 0.86f, 3.62f, -3.2f), new Vector3(0.44f, 0.28f, 0.22f));
        }

        GameObject door = new GameObject($"{name} front door");
        door.transform.SetParent(house, false);
        CreateBox("House wooden door", door.transform, doorMaterial, new Vector3(0f, 1.15f, -3.03f), new Vector3(1.7f, 2.3f, 0.12f));
        CreateBox("House door inset", door.transform, shutterMaterial, new Vector3(0f, 1.2f, -2.95f), new Vector3(1.25f, 1.65f, 0.04f));
        CreateShape("House door handle", door.transform, metal, PrimitiveType.Sphere, new Vector3(0.55f, 1.1f, -2.91f), new Vector3(0.09f, 0.09f, 0.05f));
        CreateBox("House entry step", house, roof, new Vector3(0f, 0.18f, -3.5f), new Vector3(2.5f, 0.2f, 0.9f));
        CreateBox("House door frame left", house, trimPaint, new Vector3(-0.98f, 1.16f, -3.13f), new Vector3(0.14f, 2.4f, 0.12f));
        CreateBox("House door frame right", house, trimPaint, new Vector3(0.98f, 1.16f, -3.13f), new Vector3(0.14f, 2.4f, 0.12f));
        CreateBox("House door frame top", house, trimPaint, new Vector3(0f, 2.44f, -3.13f), new Vector3(2.1f, 0.2f, 0.14f));

        for (int side = -1; side <= 1; side += 2)
        {
            float windowX = side * 2.25f;
            CreateBox("House front window glass", house, dark, new Vector3(windowX, 1.65f, -3.18f), new Vector3(1.15f, 1.2f, 0.08f));
            CreateBox("House front window awning", house, shutterMaterial, new Vector3(windowX, 2.35f, -3.38f), new Vector3(1.55f, 0.16f, 0.55f));
            CreateBox("House window awning stripe", house, trimPaint2, new Vector3(windowX, 2.19f, -3.5f), new Vector3(1.55f, 0.1f, 0.3f));
            for (int bar = -1; bar <= 1; bar++)
            {
                CreateBox("House window grille", house, wood, new Vector3(windowX + bar * 0.34f, 1.65f, -3.24f), new Vector3(0.055f, 1.08f, 0.06f));
            }

            CreateBox("House window shutter left", house, shutterMaterial, new Vector3(windowX - 0.72f, 1.65f, -3.23f), new Vector3(0.18f, 1.25f, 0.1f));
            CreateBox("House window shutter right", house, shutterMaterial, new Vector3(windowX + 0.72f, 1.65f, -3.23f), new Vector3(0.18f, 1.25f, 0.1f));
            CreateBox("House window frame top", house, trimPaint, new Vector3(windowX, 2.3f, -3.2f), new Vector3(1.42f, 0.1f, 0.1f));
            CreateBox("House window frame bottom", house, trimPaint, new Vector3(windowX, 1.0f, -3.2f), new Vector3(1.42f, 0.1f, 0.1f));

            // Flower box with colourful blooms.
            CreateBox("House window flower box", house, trimPaint2, new Vector3(windowX, 0.86f, -3.36f), new Vector3(1.1f, 0.18f, 0.24f));
            for (int bloom = -2; bloom <= 2; bloom++)
            {
                Material bloomMaterial = blooms[(Mathf.Abs(seed + bloom + side * 3) + 3) % blooms.Length];
                CreateShape("House flower leaves", house, leafGreen, PrimitiveType.Sphere, new Vector3(windowX + bloom * 0.2f, 1.0f, -3.34f), new Vector3(0.16f, 0.14f, 0.14f));
                CreateShape("House flower bloom", house, bloomMaterial, PrimitiveType.Sphere, new Vector3(windowX + bloom * 0.2f, 1.1f, -3.34f), new Vector3(0.11f, 0.11f, 0.11f));
            }

            CreateShape("House entry lantern", house, metal, PrimitiveType.Cube, new Vector3(side * 1.65f, 2.15f, -3.55f), new Vector3(0.3f, 0.48f, 0.28f));
            CreateShape("House lantern glow", house, bloomYellow, PrimitiveType.Sphere, new Vector3(side * 1.65f, 2.15f, -3.57f), new Vector3(0.18f, 0.3f, 0.16f));
        }

        // Rooftop life: water tank, satellite dish and a wall-mounted AC unit.
        CreateCylinder("House rooftop water tank", house, roof, new Vector3(-2.6f, 3.78f, 1.5f), new Vector3(0.62f, 0.46f, 0.62f), Vector3.zero, null, false);
        CreateBox("House rooftop tank base", house, dark, new Vector3(-2.6f, 3.24f, 1.5f), new Vector3(1.1f, 0.14f, 1.1f));
        Transform dish = new GameObject("House satellite dish").transform;
        dish.SetParent(house, false);
        dish.localPosition = new Vector3(2.3f, 3.62f, 1.9f);
        dish.localRotation = Quaternion.Euler(-32f, -28f, 0f);
        CreateShape("House dish reflector", dish, metal, PrimitiveType.Cylinder, new Vector3(0f, 0.4f, 0f), new Vector3(0.95f, 0.035f, 0.95f), new Vector3(90f, 0f, 0f));
        CreateShape("House dish feed arm", dish, metal, PrimitiveType.Cylinder, new Vector3(0f, 0.62f, 0f), new Vector3(0.04f, 0.26f, 0.04f));
        CreateShape("House dish feed horn", dish, dark, PrimitiveType.Sphere, new Vector3(0f, 0.86f, 0f), new Vector3(0.11f, 0.11f, 0.11f));
        CreateBox("House dish mast", house, metal, new Vector3(2.3f, 3.28f, 1.9f), new Vector3(0.1f, 0.5f, 0.1f));
        CreateBox("House AC unit", house, shutterMaterial, new Vector3(3.56f, 2.5f, -1.6f), new Vector3(0.3f, 0.6f, 0.95f));
        for (int vent = -2; vent <= 2; vent++)
        {
            CreateBox("House AC vent", house, dark, new Vector3(3.72f, 2.5f, -1.6f + vent * 0.15f), new Vector3(0.04f, 0.46f, 0.06f));
        }
        CreateDecorationBox("House woven floor mat", house, shutterMaterial, new Vector3(0f, 0.34f, -0.15f), new Vector3(3.6f, 0.035f, 2.8f));
        GameObject houseLightObject = new GameObject("House warm interior light");
        houseLightObject.transform.SetParent(house, false);
        houseLightObject.transform.localPosition = new Vector3(0f, 2.15f, 0.2f);
        Light houseLight = houseLightObject.AddComponent<Light>();
        houseLight.type = LightType.Point;
        houseLight.color = new Color(1f, 0.66f, 0.38f);
        houseLight.intensity = 0.95f;
        houseLight.range = 6.5f;
        houseLight.shadows = LightShadows.None;
        CreateBox("House interior bench", house, wood, new Vector3(-2.3f, 0.62f, 1.7f), new Vector3(1.5f, 0.34f, 0.65f));
        CreateBox("House interior shelf", house, wood, new Vector3(2.7f, 1.05f, 2.45f), new Vector3(0.32f, 1.8f, 0.8f));
        CreateShape("House water jar", house, roof, PrimitiveType.Capsule, new Vector3(-2.7f, 0.65f, 2.2f), new Vector3(0.35f, 0.55f, 0.35f));

        villageInteractions.Add(new VillageInteraction
        {
            Position = house.position + new Vector3(0f, 0f, -4.1f),
            Prompt = $"Press 'E' to open the {name.ToLowerInvariant()} door.",
            ClosePrompt = $"Press 'E' to close the {name.ToLowerInvariant()} door.",
            Message = $"You open the {name.ToLowerInvariant()} door.",
            CloseMessage = $"You close the {name.ToLowerInvariant()} door.",
            Door = door
        });
    }

    private void CreateSeedPickup(
        Transform parent,
        string displayName,
        FarmItemType item,
        Vector3 position,
        Material wood,
        Material packetMaterial,
        Material packetAccent)
    {
        float ground = GetTerrainHeight(position.x, position.z) + 0.24f;
        Transform tray = new GameObject($"{displayName} seed tray").transform;
        tray.SetParent(parent, false);
        tray.localPosition = new Vector3(position.x, ground, position.z);
        tray.localRotation = Quaternion.Euler(0f, 180f, 0f);

        CreateBox("Seed tray base", tray, wood, new Vector3(0f, 0.18f, 0f), new Vector3(2f, 0.28f, 1.25f));
        CreateBox("Seed tray front lip", tray, wood, new Vector3(0f, 0.38f, -0.56f), new Vector3(2f, 0.18f, 0.12f));
        CreateBox("Seed tray back lip", tray, wood, new Vector3(0f, 0.38f, 0.56f), new Vector3(2f, 0.18f, 0.12f));
        CreateBox("Seed tray left lip", tray, wood, new Vector3(-0.94f, 0.38f, 0f), new Vector3(0.12f, 0.18f, 1.05f));
        CreateBox("Seed tray right lip", tray, wood, new Vector3(0.94f, 0.38f, 0f), new Vector3(0.12f, 0.18f, 1.05f));
        CreateBox("Seed tray label board", tray, wood, new Vector3(0f, 1.02f, -0.72f), new Vector3(2.15f, 0.56f, 0.12f));
        CreateSignText(tray, $"{displayName} tray label", displayName.ToUpperInvariant(), new Vector3(0f, 1.02f, -0.79f), 18, 0.05f);
        Transform trayLabel = tray.Find($"{displayName} tray label");
        if (trayLabel != null)
        {
            trayLabel.localScale = Vector3.one;
        }

        GameObject packet = CreateBox(
            $"{displayName} seed packet",
            tray,
            packetMaterial,
            new Vector3(0f, 0.58f, 0.04f),
            new Vector3(0.46f, 0.48f, 0.12f));
        CreateBox(
            "Seed packet color panel",
            packet.transform,
            packetAccent,
            new Vector3(0f, 0.08f, -0.54f),
            new Vector3(0.34f, 0.14f, 0.035f));

        farmPickups.Add(new FarmPickup
        {
            Type = item,
            DisplayName = displayName,
            Root = packet,
            Position = new Vector3(position.x, ground, position.z)
        });
    }

    private void CreateBioTechPickup(
        Transform parent,
        string displayName,
        FarmItemType item,
        Vector3 position,
        Material wood,
        Material dark,
        Material steel,
        Material organic,
        Material waterGel,
        Material shadeNet,
        Material fertilizer,
        Material packetLabel)
    {
        float ground = GetTerrainHeight(position.x, position.z) + 0.24f;
        Transform tray = new GameObject($"{displayName} bio-tech tray").transform;
        tray.SetParent(parent, false);
        tray.localPosition = new Vector3(position.x, ground, position.z);

        CreateBox("Bio-tech tray base", tray, wood, new Vector3(0f, 0.18f, 0f), new Vector3(2f, 0.28f, 1.25f));
        CreateBox("Bio-tech tray front lip", tray, wood, new Vector3(0f, 0.38f, -0.56f), new Vector3(2f, 0.18f, 0.12f));
        CreateBox("Bio-tech tray back lip", tray, wood, new Vector3(0f, 0.38f, 0.56f), new Vector3(2f, 0.18f, 0.12f));
        CreateBox("Bio-tech tray left lip", tray, wood, new Vector3(-0.94f, 0.38f, 0f), new Vector3(0.12f, 0.18f, 1.05f));
        CreateBox("Bio-tech tray right lip", tray, wood, new Vector3(0.94f, 0.38f, 0f), new Vector3(0.12f, 0.18f, 1.05f));
        CreateBox("Bio-tech tray label board", tray, wood, new Vector3(0f, 1.02f, -0.72f), new Vector3(2.15f, 0.56f, 0.12f));
        CreateSignText(tray, $"{displayName} bio-tech label", displayName.ToUpperInvariant(), new Vector3(0f, 1.02f, -0.79f), 18, 0.05f);

        Transform stock = new GameObject($"{displayName} stock").transform;
        stock.SetParent(tray, false);
        stock.localPosition = new Vector3(0f, 0.4f, 0f);
        switch (item)
        {
            case FarmItemType.DripIrrigation:
                for (int pipe = -1; pipe <= 1; pipe++)
                {
                    CreateShape(
                        "Drip irrigation pipe",
                        stock,
                        dark,
                        PrimitiveType.Cylinder,
                        new Vector3(0f, 0.18f, pipe * 0.24f),
                        new Vector3(0.065f, 0.62f, 0.065f),
                        new Vector3(0f, 0f, 90f));
                }
                for (int emitter = -2; emitter <= 2; emitter++)
                {
                    CreateShape(
                        "Drip irrigation emitter",
                        stock,
                        steel,
                        PrimitiveType.Cylinder,
                        new Vector3(emitter * 0.22f, 0.08f, 0f),
                        new Vector3(0.035f, 0.08f, 0.035f));
                }
                break;

            case FarmItemType.Mulch:
                CreateShape("Mulch organic material", stock, organic, PrimitiveType.Sphere, new Vector3(0f, 0.1f, 0f), new Vector3(0.8f, 0.18f, 0.45f));
                CreateShape("Mulch bark piece", stock, dark, PrimitiveType.Sphere, new Vector3(-0.28f, 0.22f, 0.08f), new Vector3(0.38f, 0.12f, 0.18f));
                CreateShape("Mulch straw piece", stock, packetLabel, PrimitiveType.Capsule, new Vector3(0.22f, 0.2f, -0.08f), new Vector3(0.055f, 0.28f, 0.055f), new Vector3(0f, 0f, 65f));
                CreateShape("Mulch leaf piece", stock, shadeNet, PrimitiveType.Sphere, new Vector3(0.06f, 0.27f, 0.14f), new Vector3(0.24f, 0.07f, 0.14f));
                break;

            case FarmItemType.Hydrogel:
                for (int gel = 0; gel < 5; gel++)
                {
                    float x = (gel - 2) * 0.22f;
                    float z = gel % 2 == 0 ? 0.13f : -0.13f;
                    CreateShape(
                        "Hydrogel water bead",
                        stock,
                        waterGel,
                        PrimitiveType.Sphere,
                        new Vector3(x, 0.2f + (gel % 3) * 0.035f, z),
                        new Vector3(0.22f, 0.22f, 0.22f));
                }
                break;

            case FarmItemType.ShadeNet:
                CreateBox("Folded shade net", stock, shadeNet, new Vector3(0f, 0.1f, 0f), new Vector3(1.3f, 0.08f, 0.78f));
                for (int line = -3; line <= 3; line++)
                {
                    float offset = line * 0.14f;
                    CreateBox("Shade net weave", stock, dark, new Vector3(0f, 0.15f, offset), new Vector3(1.3f, 0.018f, 0.025f));
                    if (line < 3)
                    {
                        CreateBox("Shade net weave", stock, dark, new Vector3(offset, 0.15f, 0f), new Vector3(0.025f, 0.018f, 0.78f));
                    }
                }
                break;

            case FarmItemType.BioFertilizer:
                for (int packet = -1; packet <= 1; packet++)
                {
                    CreateShape(
                        "Green bio-fertilizer packet",
                        stock,
                        fertilizer,
                        PrimitiveType.Cube,
                        new Vector3(packet * 0.48f, 0.28f, 0f),
                        new Vector3(0.34f, 0.52f, 0.13f));
                    CreateBox(
                        "Bio-fertilizer packet label",
                        stock,
                        packetLabel,
                        new Vector3(packet * 0.48f, 0.32f, -0.075f),
                        new Vector3(0.24f, 0.13f, 0.035f));
                }
                break;

            case FarmItemType.Fence:
                for (int post = -1; post <= 1; post++)
                {
                    CreateShape(
                        "Fence post",
                        stock,
                        dark,
                        PrimitiveType.Cylinder,
                        new Vector3(post * 0.42f, 0.3f, 0f),
                        new Vector3(0.085f, 0.3f, 0.085f));
                }
                for (int rail = 0; rail < 2; rail++)
                {
                    CreateBox(
                        "Fence rail",
                        stock,
                        steel,
                        new Vector3(0f, 0.22f + rail * 0.2f, 0f),
                        new Vector3(0.98f, 0.05f, 0.05f));
                }
                break;
        }

        foreach (Collider collider in stock.GetComponentsInChildren<Collider>(true))
        {
            collider.enabled = false;
        }

        farmPickups.Add(new FarmPickup
        {
            Type = item,
            DisplayName = displayName,
            Root = stock.gameObject,
            Position = new Vector3(position.x, ground, position.z)
        });
    }

    private static void CreateSouqCategorySign(
        Transform parent,
        string objectName,
        string title,
        bool northWall,
        Material sign,
        Material steel)
    {
        float ground = GetTerrainHeight(SouqCenterX, SouqCenterZ);
        float towardCenter = northWall ? -1f : 1f;
        float wallZ = northWall ? 19.65f : -19.65f;
        float centerY = 3.9f;
        Transform signRoot = new GameObject(objectName).transform;
        signRoot.SetParent(parent, false);
        signRoot.localPosition = new Vector3(SouqCenterX, ground, SouqCenterZ);

        CreateBox("Category signboard", signRoot, sign, new Vector3(0f, centerY, wallZ), new Vector3(14.8f, 1.08f, 0.18f));
        float frontZ = wallZ + towardCenter * 0.105f;
        CreateBox("Welded steel sign top rail", signRoot, steel, new Vector3(0f, centerY + 0.54f, frontZ), new Vector3(14.95f, 0.08f, 0.08f));
        CreateBox("Welded steel sign bottom rail", signRoot, steel, new Vector3(0f, centerY - 0.54f, frontZ), new Vector3(14.95f, 0.08f, 0.08f));
        for (int side = -1; side <= 1; side += 2)
        {
            CreateBox("Welded steel sign side rail", signRoot, steel, new Vector3(side * 7.4f, centerY, frontZ), new Vector3(0.08f, 1.08f, 0.08f));
        }
        for (int mount = -1; mount <= 1; mount++)
        {
            CreateBox(
                "Welded wall sign mount",
                signRoot,
                steel,
                new Vector3(mount * 5f, centerY, wallZ - towardCenter * 0.16f),
                new Vector3(0.18f, 0.34f, 0.42f));
        }

        string textName = $"{objectName} lettering";
        CreateSignText(signRoot, textName, title, new Vector3(0f, centerY, frontZ + towardCenter * 0.01f), 68, 0.12f);
    }

    private void CreateWateringCanPickup(Transform parent, Vector3 position, Material wood, Material warmMetal, Material dark)
    {
        float ground = GetTerrainHeight(position.x, position.z);
        GameObject can = new GameObject("Watering can pickup");
        can.transform.SetParent(parent, false);
        can.transform.localPosition = new Vector3(position.x, ground, position.z);
        CreateBox("Watering can wooden stand", can.transform, wood, new Vector3(0f, 0.12f, 0f), new Vector3(1.25f, 0.22f, 0.8f));
        CreateShape("Watering can body", can.transform, warmMetal, PrimitiveType.Cylinder, new Vector3(0f, 0.62f, 0f), new Vector3(0.72f, 0.42f, 0.56f), new Vector3(0f, 0f, 90f));
        CreateShape("Watering can top", can.transform, warmMetal, PrimitiveType.Cylinder, new Vector3(0f, 1.02f, 0f), new Vector3(0.24f, 0.08f, 0.24f));
        CreateShape("Watering can handle", can.transform, dark, PrimitiveType.Capsule, new Vector3(0f, 1.12f, -0.08f), new Vector3(0.08f, 0.34f, 0.08f), new Vector3(0f, 0f, 90f));
        CreateShape("Watering can spout", can.transform, warmMetal, PrimitiveType.Capsule, new Vector3(0.48f, 0.72f, 0f), new Vector3(0.12f, 0.34f, 0.12f), new Vector3(0f, 0f, -60f));
        farmPickups.Add(new FarmPickup
        {
            Type = FarmItemType.WateringCan,
            DisplayName = "Watering Can",
            Root = can,
            Position = new Vector3(position.x, ground, position.z)
        });
    }

    private void CreateFarmRoadSign(Transform parent, Material wood, Material sign, Material steel, Material cream)
    {
        float x = 7.8f;
        float z = 88f;
        float ground = GetTerrainHeight(x, z);
        Transform post = new GameObject("Haima farm roadside sign").transform;
        post.SetParent(parent, false);
        post.localPosition = new Vector3(x, ground, z);
        CreateBox("Farm sign post", post, wood, new Vector3(0f, 1.6f, 0f), new Vector3(0.18f, 3.2f, 0.18f));
        CreateBox("Farm sign border", post, steel, new Vector3(0f, 3.3f, 0.06f), new Vector3(3.1f, 1.5f, 0.1f));
        CreateBox("Farm sign board", post, sign, new Vector3(0f, 3.3f, -0.02f), new Vector3(2.9f, 1.3f, 0.14f));
        CreateSignText(post, "Farm sign title", "HAIMA FARM", new Vector3(0f, 3.52f, -0.12f), 42, 0.1f);
        CreateSignText(post, "Farm sign direction", ">>>", new Vector3(0f, 3.0f, -0.12f), 40, 0.11f);
    }

    private void CreateSouqCashier(Transform parent, Material wood, Material cream, Material sign, Material metal)
    {
        Vector3 position = new Vector3(SouqCenterX + 5.2f, 0f, SouqCenterZ - 18.4f);
        float ground = GetTerrainHeight(position.x, position.z);
        Transform cashier = new GameObject("Souq cashier counter").transform;
        cashier.SetParent(parent, false);
        cashier.localPosition = new Vector3(position.x, ground, position.z);

        CreateBox("Cashier counter", cashier, wood, new Vector3(0f, 0.52f, 0f), new Vector3(2.6f, 1.02f, 1.1f));
        CreateBox("Cashier counter top", cashier, cream, new Vector3(0f, 1.08f, 0f), new Vector3(2.76f, 0.1f, 1.24f));
        CreateBox("Cashier counter trim", cashier, metal, new Vector3(0f, 1.14f, -0.6f), new Vector3(2.76f, 0.05f, 0.06f));
        CreateBox("Cashier sign board", cashier, sign, new Vector3(0f, 2.1f, -0.42f), new Vector3(2.1f, 0.5f, 0.08f));
        CreateSignText(cashier, "Cashier sign", "CASHIER", new Vector3(0f, 2.1f, -0.47f), 34, 0.08f);
        for (int post = -1; post <= 1; post += 2)
        {
            CreateBox("Cashier sign post", cashier, wood, new Vector3(post * 0.9f, 1.6f, -0.42f), new Vector3(0.09f, 0.8f, 0.09f));
        }

        villageInteractions.Add(new VillageInteraction
        {
            Position = new Vector3(position.x, ground, position.z - 0.9f),
            Prompt = "Press 'E' to tap DONE at the cashier.",
            ClosePrompt = "Press 'E' to tap DONE at the cashier.",
            Message = "Shopping done. Take your basket back to the farm.",
            CloseMessage = "Shopping done. Take your basket back to the farm.",
            IsCashier = true
        });
    }

    private void CreateSouqTailor(Transform parent, Material wood, Material cream, Material sign, Material metal, Material teal, Material blue)
    {
        Vector3 position = new Vector3(SouqCenterX - 5.6f, 0f, SouqCenterZ + 17.4f);
        float ground = GetTerrainHeight(position.x, position.z);
        Transform stall = new GameObject("Souq tailor stall").transform;
        stall.SetParent(parent, false);
        stall.localPosition = new Vector3(position.x, ground, position.z);

        CreateBox("Tailor counter", stall, wood, new Vector3(0f, 0.52f, 0f), new Vector3(2.6f, 1.02f, 1.1f));
        CreateBox("Tailor counter top", stall, cream, new Vector3(0f, 1.08f, 0f), new Vector3(2.76f, 0.1f, 1.24f));
        CreateBox("Tailor rack bar", stall, metal, new Vector3(0f, 2.35f, 0.1f), new Vector3(2.5f, 0.06f, 0.06f));
        for (int post = -1; post <= 1; post += 2)
        {
            CreateBox("Tailor rack post", stall, wood, new Vector3(post * 1.2f, 1.3f, 0.1f), new Vector3(0.08f, 2.1f, 0.08f));
        }
        CreateBox("Tailor hanging dishdasha", stall, cream, new Vector3(-0.6f, 1.9f, 0.1f), new Vector3(0.5f, 0.9f, 0.08f));
        CreateBox("Tailor hanging thobe", stall, teal, new Vector3(0f, 1.9f, 0.1f), new Vector3(0.5f, 0.9f, 0.08f));
        CreateBox("Tailor hanging shirt", stall, blue, new Vector3(0.6f, 1.9f, 0.1f), new Vector3(0.5f, 0.9f, 0.08f));
        CreateBox("Tailor sign board", stall, sign, new Vector3(0f, 3.0f, -0.42f), new Vector3(2.1f, 0.5f, 0.08f));
        CreateSignText(stall, "Tailor sign", "TAILOR", new Vector3(0f, 3.0f, -0.47f), 34, 0.08f);

        villageInteractions.Add(new VillageInteraction
        {
            Position = new Vector3(position.x, ground, position.z - 0.9f),
            Prompt = "Press 'E' to choose your skin tone and clothes at the tailor.",
            ClosePrompt = "Press 'E' to choose your skin tone and clothes at the tailor.",
            Message = "Tailor ready.",
            CloseMessage = "Tailor ready.",
            IsTailor = true
        });
    }

    private void CreateHeldItemModels(
        Material packetCream,
        Material packetRust,
        Material packetTeal,
        Material packetBlue,
        Material metal,
        Material fruitRed,
        Material dark,
        Material glass,
        Material palmLeaf,
        Material roof)
    {
        Material[] packetMaterials = { null, packetCream, packetCream, packetRust, packetTeal, fruitRed };
        heldItemModels = new GameObject[Enum.GetValues(typeof(FarmItemType)).Length];
        for (int item = 1; item < heldItemModels.Length; item++)
        {
            FarmItemType itemType = (FarmItemType)item;
            GameObject model = new GameObject($"{GetItemDisplayName(itemType)} held model");
            model.transform.SetParent(farmer.RightArm, false);
            model.transform.localPosition = new Vector3(0f, -0.49f, 0.12f);
            if (itemType == FarmItemType.WateringCan)
            {
                CreateShape("Held watering can body", model.transform, metal, PrimitiveType.Cylinder, Vector3.zero, new Vector3(0.28f, 0.19f, 0.22f), new Vector3(0f, 0f, 90f));
                CreateShape("Held watering can handle", model.transform, packetBlue, PrimitiveType.Capsule, new Vector3(0f, 0.18f, -0.05f), new Vector3(0.05f, 0.16f, 0.05f), new Vector3(0f, 0f, 90f));
                CreateShape("Held watering can spout", model.transform, metal, PrimitiveType.Capsule, new Vector3(0.25f, 0.03f, 0f), new Vector3(0.05f, 0.18f, 0.05f), new Vector3(0f, 0f, -60f));
            }
            else if (IsSeedItem(itemType))
            {
                Material seedPacketMaterial = itemType == FarmItemType.PotatoSeeds || itemType == FarmItemType.SalineSeeds
                    ? packetCream
                    : packetMaterials[item];
                CreateBox("Held seed packet", model.transform, seedPacketMaterial, new Vector3(0f, 0.03f, 0f), new Vector3(0.22f, 0.28f, 0.07f));
                CreateBox("Held seed packet label", model.transform, packetCream, new Vector3(0f, 0.02f, 0.039f), new Vector3(0.14f, 0.08f, 0.008f));
            }
            else if (itemType == FarmItemType.DripIrrigation)
            {
                CreateShape("Held drip irrigation pipe", model.transform, dark, PrimitiveType.Cylinder, Vector3.zero, new Vector3(0.06f, 0.24f, 0.06f), new Vector3(0f, 0f, 90f));
                CreateShape("Held irrigation pipe coupling", model.transform, metal, PrimitiveType.Cylinder, new Vector3(0.19f, 0f, 0f), new Vector3(0.08f, 0.05f, 0.08f), new Vector3(0f, 0f, 90f));
            }
            else if (itemType == FarmItemType.Mulch)
            {
                CreateShape("Held organic mulch", model.transform, roof, PrimitiveType.Sphere, Vector3.zero, new Vector3(0.34f, 0.15f, 0.24f));
                CreateShape("Held mulch straw", model.transform, packetCream, PrimitiveType.Capsule, new Vector3(0.08f, 0.08f, 0f), new Vector3(0.03f, 0.16f, 0.03f), new Vector3(0f, 0f, 55f));
            }
            else if (itemType == FarmItemType.Hydrogel)
            {
                for (int gel = -1; gel <= 1; gel++)
                {
                    CreateShape("Held hydrogel bead", model.transform, glass, PrimitiveType.Sphere, new Vector3(gel * 0.13f, 0.04f, 0f), new Vector3(0.16f, 0.16f, 0.16f));
                }
            }
            else if (itemType == FarmItemType.ShadeNet)
            {
                CreateBox("Held folded shade net", model.transform, palmLeaf, Vector3.zero, new Vector3(0.34f, 0.18f, 0.07f));
                CreateBox("Held shade net weave", model.transform, dark, new Vector3(0f, 0.02f, 0.04f), new Vector3(0.3f, 0.015f, 0.01f));
            }
            else if (itemType == FarmItemType.BioFertilizer)
            {
                CreateBox("Held green bio-fertilizer packet", model.transform, palmLeaf, Vector3.zero, new Vector3(0.22f, 0.28f, 0.07f));
                CreateBox("Held bio-fertilizer label", model.transform, packetCream, new Vector3(0f, 0.02f, 0.039f), new Vector3(0.14f, 0.08f, 0.008f));
            }
            else if (itemType == FarmItemType.Fence)
            {
                CreateBox("Held fence post", model.transform, roof, Vector3.zero, new Vector3(0.09f, 0.34f, 0.09f));
                CreateBox("Held fence rail", model.transform, roof, new Vector3(0f, 0.06f, 0f), new Vector3(0.34f, 0.07f, 0.05f));
            }

            foreach (Collider collider in model.GetComponentsInChildren<Collider>(true))
            {
                collider.enabled = false;
            }

            model.SetActive(false);
            heldItemModels[item] = model;
        }

        UpdateHeldItem();
    }

    private void UpdateHeldItem()
    {
        if (heldItemModels == null)
        {
            return;
        }

        foreach (GameObject model in heldItemModels)
        {
            if (model != null)
            {
                model.SetActive(false);
            }
        }

        int item = (int)inventory[selectedInventorySlot];
        heldItem = item > 0 && item < heldItemModels.Length ? heldItemModels[item] : null;
        if (heldItem != null && farmer != null && farmer.Root.gameObject.activeSelf)
        {
            heldItem.SetActive(true);
        }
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
        CreateBox("Washroom block", building, wall, new Vector3(0f, 1.75f, 0f), new Vector3(6.8f, 3.25f, 4.6f));
        CreateBox("Washroom roof", building, trim, new Vector3(0f, 3.48f, 0f), new Vector3(7.4f, 0.24f, 5.1f));
        CreateBox("Washroom roof coping", building, roof, new Vector3(0f, 3.64f, 0f), new Vector3(7.55f, 0.12f, 5.2f));
        CreateBox("Washroom divider", building, roof, new Vector3(0f, 1.5f, -2.25f), new Vector3(0.16f, 2.9f, 0.14f));
        CreateBox("Ladies washroom door", building, doors, new Vector3(-1.75f, 1.32f, -2.34f), new Vector3(1.48f, 2.45f, 0.12f));
        CreateBox("Gents washroom door", building, doors, new Vector3(1.75f, 1.32f, -2.34f), new Vector3(1.48f, 2.45f, 0.12f));
        CreateBox("Ladies washroom sign", building, sign, new Vector3(-1.75f, 2.85f, -2.43f), new Vector3(1.7f, 0.45f, 0.1f));
        CreateBox("Gents washroom sign", building, sign, new Vector3(1.75f, 2.85f, -2.43f), new Vector3(1.7f, 0.45f, 0.1f));
        CreateSignText(building, "Ladies washroom label", "WOMEN", new Vector3(-1.75f, 2.85f, -2.5f), 28, 0.08f);
        CreateSignText(building, "Gents washroom label", "MEN", new Vector3(1.75f, 2.85f, -2.5f), 28, 0.08f);
        CreateBox("Public washrooms header board", building, sign, new Vector3(0f, 4.02f, -2.57f), new Vector3(5.2f, 0.64f, 0.14f));
        CreateSignText(building, "Public washrooms heading", "PUBLIC WASHROOMS", new Vector3(0f, 4.02f, -2.66f), 34, 0.1f);
        for (int side = -1; side <= 1; side += 2)
        {
            CreateBox("Washroom high vent", building, doors, new Vector3(side * 2.65f, 2.52f, -2.34f), new Vector3(0.55f, 0.24f, 0.08f));
        }
    }

    private void CreateCropPlot(
        Transform parent,
        string name,
        Vector3 center,
        Material soil,
        Material water,
        Material hoseMaterial,
        Material wood,
        Material sign)
    {
        Transform plot = new GameObject(name).transform;
        plot.SetParent(parent, false);
        plot.localPosition = Vector3.zero;

        Transform sprinkler = new GameObject($"{name} sprinkler").transform;
        sprinkler.SetParent(plot, false);
        sprinkler.localPosition = new Vector3(center.x, GetTerrainHeight(center.x, center.z), center.z);
        CreateShape("Sprinkler post", sprinkler, wood, PrimitiveType.Cylinder, new Vector3(0f, 0.55f, 0f), new Vector3(0.14f, 0.55f, 0.14f));
        CreateShape("Sprinkler base", sprinkler, wood, PrimitiveType.Cylinder, new Vector3(0f, 0.06f, 0f), new Vector3(0.42f, 0.06f, 0.42f));
        Transform sprinklerHead = new GameObject("Sprinkler rotating head").transform;
        sprinklerHead.SetParent(sprinkler, false);
        sprinklerHead.localPosition = new Vector3(0f, 1.14f, 0f);
        CreateShape("Sprinkler head hub", sprinklerHead, water, PrimitiveType.Sphere, new Vector3(0f, 0f, 0f), new Vector3(0.24f, 0.16f, 0.24f));
        for (int arm = 0; arm < 3; arm++)
        {
            float angle = arm * 120f;
            Vector3 direction = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
            CreateShape(
                "Sprinkler spray arm",
                sprinklerHead,
                water,
                PrimitiveType.Capsule,
                direction * 0.42f,
                new Vector3(0.1f, 0.2f, 0.1f),
                new Vector3(90f, angle, 0f));
            CreateShape(
                "Sprinkler nozzle",
                sprinklerHead,
                water,
                PrimitiveType.Sphere,
                direction * 0.72f,
                new Vector3(0.11f, 0.11f, 0.11f));
        }

        sprinklerHeads.Add(sprinklerHead);
        CreateIrrigationHose(plot, center, hoseMaterial);
        CreateGroundPatch(plot, "Cultivated soil bed", soil, center, 8.5f, 9.2f, 0.07f, 6);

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
        CreateSignText(plot, "Local growers sign text", "HAIMA FARM", new Vector3(center.x, signGround + 0.83f, center.z - 5.24f), 26, 0.085f);

        // Tall banner pole so the farm is easy to spot from the road.
        float poleX = center.x + 4.7f;
        float poleZ = center.z - 4.7f;
        float poleGround = GetTerrainHeight(poleX, poleZ);
        CreateShape("Farm flag pole", plot, wood, PrimitiveType.Cylinder, new Vector3(poleX, poleGround + 3.4f, poleZ), new Vector3(0.12f, 3.4f, 0.12f));
        CreateBox("Farm flag cloth", plot, sign, new Vector3(poleX + 0.62f, poleGround + 6.1f, poleZ), new Vector3(1.24f, 0.72f, 0.06f));
        CreateBox("Farm flag cloth lower", plot, sign, new Vector3(poleX + 0.46f, poleGround + 5.4f, poleZ), new Vector3(0.92f, 0.4f, 0.06f));
    }

    private void CreateDroughtCrackedGround(Transform parent)
    {
        droughtCrackedGroundMaterial = new Material(LoadMaterial("CropSoil"))
        {
            name = "Drought cracked soil",
            color = new Color(0.24f, 0.12f, 0.055f)
        };
        if (droughtCrackedGroundMaterial.HasProperty("_Glossiness"))
        {
            droughtCrackedGroundMaterial.SetFloat("_Glossiness", 0f);
        }
        if (droughtCrackedGroundMaterial.HasProperty("_Metallic"))
        {
            droughtCrackedGroundMaterial.SetFloat("_Metallic", 0f);
        }

        droughtCrackedGround = new GameObject("Drought cracked field soil");
        droughtCrackedGround.transform.SetParent(parent, false);
        float[,] segments =
        {
            { -3.4f, -3.1f, 2.4f, -18f },
            { -1.1f, -2.7f, 2.1f, 34f },
            { 1.2f, -3.4f, 2.8f, -42f },
            { 3.1f, -1.8f, 2.1f, 22f },
            { -3.5f, 0.3f, 2.3f, 28f },
            { -1.2f, 0.1f, 2.7f, -28f },
            { 1.6f, 0.2f, 2.5f, 38f },
            { 3.2f, 2.2f, 2.2f, -36f },
            { -2.8f, 3.2f, 2.3f, 42f },
            { 0.1f, 3.4f, 2.5f, -18f },
            { 1.7f, 2.5f, 2.3f, 25f }
        };

        float[] plotCenters = { 24f, 34f };
        for (int plotIndex = 0; plotIndex < plotCenters.Length; plotIndex++)
        {
            float centerX = plotCenters[plotIndex];
            float centerZ = 99f;
            float ground = GetTerrainHeight(centerX, centerZ) + 0.1f;
            Transform plotCracks = new GameObject("Drought cracks " + (plotIndex + 1)).transform;
            plotCracks.SetParent(droughtCrackedGround.transform, false);
            plotCracks.localPosition = new Vector3(centerX, ground, centerZ);
            plotCracks.localScale = new Vector3(0.001f, 1f, 0.001f);

            for (int segment = 0; segment < segments.GetLength(0); segment++)
            {
                float x = segments[segment, 0];
                float z = segments[segment, 1];
                float surfaceOffset = GetTerrainHeight(centerX + x, centerZ + z) + 0.1f - ground;
                GameObject crack = CreateDecorationBox(
                    "Dry soil fracture",
                    plotCracks,
                    droughtCrackedGroundMaterial,
                    new Vector3(x, surfaceOffset, z),
                    new Vector3(segments[segment, 2], 0.035f, 0.055f));
                crack.transform.localRotation = Quaternion.Euler(0f, segments[segment, 3], 0f);
            }
        }
    }

    private void CreateDroughtDust(Transform parent)
    {
        GameObject dustObject = new GameObject("Drought airborne dust");
        dustObject.transform.SetParent(parent, false);
        droughtDust = dustObject.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = droughtDust.main;
        main.loop = true;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 180;
        main.startLifetime = new ParticleSystem.MinMaxCurve(2.2f, 4f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.08f, 0.35f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.18f);
        main.startColor = new Color(0.72f, 0.59f, 0.39f, 0.28f);

        ParticleSystem.EmissionModule emission = droughtDust.emission;
        emission.rateOverTime = 0f;
        ParticleSystem.ShapeModule shape = droughtDust.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 6.5f;
        ParticleSystem.VelocityOverLifetimeModule velocity = droughtDust.velocityOverLifetime;
        velocity.enabled = true;
        velocity.x = new ParticleSystem.MinMaxCurve(-0.25f, 0.25f);
        velocity.y = new ParticleSystem.MinMaxCurve(0.04f, 0.3f);
        velocity.z = new ParticleSystem.MinMaxCurve(-0.25f, 0.25f);

        Shader particleShader = Shader.Find("Sprites/Default");
        if (particleShader != null)
        {
            droughtDustMaterial = new Material(particleShader) { name = "Drought dust particles" };
            droughtDust.GetComponent<ParticleSystemRenderer>().material = droughtDustMaterial;
        }
    }

    private void CreateSaltyWaterSystem(Transform parent)
    {
        saltyWaterMaterial = CreateAtmosphereMaterial(
            "Salty water surface",
            new Color(0.28f, 0.47f, 0.55f, 0.7f),
            0.52f);
        saltCrustMaterial = CreateAtmosphereMaterial(
            "Crystalline salt crust",
            new Color(0.91f, 0.9f, 0.78f, 0.84f),
            0.08f);

        GameObject waterObject = new GameObject("Salty water flood surface");
        waterObject.transform.SetParent(parent, false);
        MeshFilter filter = waterObject.AddComponent<MeshFilter>();
        saltyWaterRenderer = waterObject.AddComponent<MeshRenderer>();
        saltyWaterRenderer.sharedMaterial = saltyWaterMaterial;
        saltyWaterRenderer.shadowCastingMode = ShadowCastingMode.Off;
        saltyWaterRenderer.receiveShadows = false;
        saltyWaterRenderer.enabled = false;

        int width = SaltWaterGridCells + 1;
        int vertexCount = width * width;
        saltyWaterVertices = new Vector3[vertexCount];
        saltyWaterUvs = new Vector2[vertexCount];
        saltyWaterVertexColors = new Color[vertexCount];
        saltyWaterGroundHeights = new float[vertexCount];
        float minimumGround = float.MaxValue;
        float maximumGround = float.MinValue;
        for (int zIndex = 0; zIndex < width; zIndex++)
        {
            float z = Mathf.Lerp(SaltWaterMinZ, SaltWaterMaxZ, zIndex / (float)SaltWaterGridCells);
            for (int xIndex = 0; xIndex < width; xIndex++)
            {
                float x = Mathf.Lerp(SaltWaterMinX, SaltWaterMaxX, xIndex / (float)SaltWaterGridCells);
                int index = zIndex * width + xIndex;
                float ground = GetTerrainHeight(x, z);
                saltyWaterVertices[index] = new Vector3(x, ground - 0.6f, z);
                saltyWaterUvs[index] = new Vector2(xIndex / (float)SaltWaterGridCells, zIndex / (float)SaltWaterGridCells);
                saltyWaterGroundHeights[index] = ground;
                minimumGround = Mathf.Min(minimumGround, ground);
                maximumGround = Mathf.Max(maximumGround, ground);
            }
        }

        saltyWaterMinimumLevel = minimumGround - 0.45f;
        saltyWaterMaximumLevel = maximumGround + 0.4f;
        saltyWaterTriangles.Clear();
        for (int zIndex = 0; zIndex < SaltWaterGridCells; zIndex++)
        {
            for (int xIndex = 0; xIndex < SaltWaterGridCells; xIndex++)
            {
                int bottomLeft = zIndex * width + xIndex;
                int bottomRight = bottomLeft + 1;
                int topLeft = bottomLeft + width;
                int topRight = topLeft + 1;
                saltyWaterTriangles.Add(bottomLeft);
                saltyWaterTriangles.Add(topLeft);
                saltyWaterTriangles.Add(bottomRight);
                saltyWaterTriangles.Add(bottomRight);
                saltyWaterTriangles.Add(topLeft);
                saltyWaterTriangles.Add(topRight);
            }
        }

        saltyWaterMesh = new Mesh { name = "Salty water flood mesh" };
        saltyWaterMesh.MarkDynamic();
        saltyWaterMesh.vertices = saltyWaterVertices;
        saltyWaterMesh.uv = saltyWaterUvs;
        saltyWaterMesh.colors = saltyWaterVertexColors;
        saltyWaterMesh.SetTriangles(saltyWaterTriangles, 0, false);
        saltyWaterMesh.RecalculateNormals();
        filter.sharedMesh = saltyWaterMesh;

        saltCrustRoot = new GameObject("Salt deposits around the farm");
        saltCrustRoot.transform.SetParent(parent, false);
        for (int plot = 0; plot < 2; plot++)
        {
            float centerX = plot == 0 ? 24f : 34f;
            for (int deposit = 0; deposit < 24; deposit++)
            {
                float angle = deposit * Mathf.PI * 2f / 24f;
                float radius = 5.1f + Mathf.Repeat(deposit * 0.37f, 1f) * 1.25f;
                float x = centerX + Mathf.Cos(angle) * radius;
                float z = 99f + Mathf.Sin(angle) * radius;
                GameObject crystal = CreatePrimitive(
                    "Salt crust crystal patch",
                    PrimitiveType.Sphere,
                    saltCrustRoot.transform,
                    saltCrustMaterial);
                crystal.transform.localPosition = new Vector3(x, GetTerrainHeight(x, z) + 0.025f, z);
                crystal.transform.localRotation = Quaternion.Euler(0f, deposit * 21f, 0f);
                crystal.transform.localScale = new Vector3(
                    0.38f + Mathf.Repeat(deposit * 0.61f, 1f) * 0.45f,
                    0.025f,
                    0.15f + Mathf.Repeat(deposit * 0.29f, 1f) * 0.19f);
                Renderer crystalRenderer = crystal.GetComponent<Renderer>();
                if (crystalRenderer != null)
                {
                    crystalRenderer.shadowCastingMode = ShadowCastingMode.Off;
                    crystalRenderer.receiveShadows = false;
                }
            }
        }

        GameObject foamObject = new GameObject("Salty shoreline foam");
        foamObject.transform.SetParent(parent, false);
        saltyWaterFoam = foamObject.AddComponent<LineRenderer>();
        saltyWaterFoam.useWorldSpace = false;
        saltyWaterFoam.sharedMaterial = saltCrustMaterial;
        saltyWaterFoam.startWidth = 0.48f;
        saltyWaterFoam.endWidth = 0.28f;
        saltyWaterFoam.numCornerVertices = 4;
        saltyWaterFoam.positionCount = 25;
        saltyWaterFoam.enabled = false;
    }

    private void CreateRainSystem(Transform parent)
    {
        rainParticleMaterial = CreateParticleMaterial("Rain streak particle material");
        marineMistMaterial = CreateParticleMaterial("Marine salt mist material");

        GameObject rainObject = new GameObject("Rain over the farm");
        rainObject.transform.SetParent(parent, false);
        rainObject.transform.localPosition = new Vector3(29f, GetTerrainHeight(29f, 99f) + 15f, 99f);
        rainParticles = rainObject.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule rainMain = rainParticles.main;
        rainMain.loop = true;
        rainMain.playOnAwake = false;
        rainMain.simulationSpace = ParticleSystemSimulationSpace.World;
        rainMain.maxParticles = 950;
        rainMain.startLifetime = new ParticleSystem.MinMaxCurve(1.15f, 1.85f);
        rainMain.startSpeed = new ParticleSystem.MinMaxCurve(9f, 13f);
        rainMain.startSize = new ParticleSystem.MinMaxCurve(0.025f, 0.055f);
        rainMain.startColor = new Color(0.54f, 0.68f, 0.76f, 0.7f);
        ParticleSystem.EmissionModule rainEmission = rainParticles.emission;
        rainEmission.rateOverTime = 0f;
        ParticleSystem.ShapeModule rainShape = rainParticles.shape;
        rainShape.shapeType = ParticleSystemShapeType.Box;
        rainShape.scale = new Vector3(44f, 0.1f, 42f);
        ParticleSystem.VelocityOverLifetimeModule rainVelocity = rainParticles.velocityOverLifetime;
        rainVelocity.enabled = true;
        rainVelocity.x = new ParticleSystem.MinMaxCurve(-0.2f, 0.2f);
        rainVelocity.y = new ParticleSystem.MinMaxCurve(-1f, -0.5f);
        rainVelocity.z = new ParticleSystem.MinMaxCurve(-0.1f, 0.1f);
        ParticleSystemRenderer rainRenderer = rainParticles.GetComponent<ParticleSystemRenderer>();
        rainRenderer.renderMode = ParticleSystemRenderMode.Stretch;
        rainRenderer.lengthScale = 4.5f;
        rainRenderer.velocityScale = 0.08f;
        rainRenderer.sharedMaterial = rainParticleMaterial;

        GameObject mistObject = new GameObject("Coastal salt spray and mist");
        mistObject.transform.SetParent(parent, false);
        mistObject.transform.localPosition = new Vector3(29f, GetTerrainHeight(29f, 99f) + 1.5f, 99f);
        marineMist = mistObject.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule mistMain = marineMist.main;
        mistMain.loop = true;
        mistMain.playOnAwake = false;
        mistMain.simulationSpace = ParticleSystemSimulationSpace.World;
        mistMain.maxParticles = 80;
        mistMain.startLifetime = new ParticleSystem.MinMaxCurve(5f, 9f);
        mistMain.startSpeed = new ParticleSystem.MinMaxCurve(0.05f, 0.22f);
        mistMain.startSize = new ParticleSystem.MinMaxCurve(2.5f, 5f);
        mistMain.startColor = new Color(0.74f, 0.82f, 0.84f, 0.13f);
        ParticleSystem.EmissionModule mistEmission = marineMist.emission;
        mistEmission.rateOverTime = 0f;
        ParticleSystem.ShapeModule mistShape = marineMist.shape;
        mistShape.shapeType = ParticleSystemShapeType.Box;
        mistShape.scale = new Vector3(34f, 2f, 35f);
        ParticleSystem.VelocityOverLifetimeModule mistVelocity = marineMist.velocityOverLifetime;
        mistVelocity.enabled = true;
        mistVelocity.x = new ParticleSystem.MinMaxCurve(-0.15f, 0.2f);
        mistVelocity.y = new ParticleSystem.MinMaxCurve(0.01f, 0.08f);
        ParticleSystemRenderer mistRenderer = marineMist.GetComponent<ParticleSystemRenderer>();
        mistRenderer.sharedMaterial = marineMistMaterial;
    }

    private void CreateMorningDewLights(Transform parent)
    {
        for (int plot = 0; plot < morningDewPlotLights.Length; plot++)
        {
            float x = plot == 0 ? 24f : 34f;
            GameObject lightObject = new GameObject("Morning dew plot spotlight " + (plot + 1));
            lightObject.transform.SetParent(parent, false);
            lightObject.transform.localPosition = new Vector3(x, GetTerrainHeight(x, 99f) + 15f, 99f);
            lightObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Light plotLight = lightObject.AddComponent<Light>();
            plotLight.type = LightType.Spot;
            plotLight.color = new Color(1f, 0.9f, 0.62f);
            plotLight.intensity = 0f;
            plotLight.range = 34f;
            plotLight.spotAngle = 46f;
            plotLight.shadows = LightShadows.None;
            morningDewPlotLights[plot] = plotLight;
        }
    }

    private void CreateRainbows(Transform parent)
    {
        rainbowMaterial = CreateParticleMaterial("Distant rainbow material");
        GameObject rainbowRoot = new GameObject("Distant rainbow at the end of the road");
        rainbowRoot.transform.SetParent(parent, false);
        rainbowRoot.transform.localPosition = new Vector3(0f, GetTerrainHeight(0f, 154f), 154f);
        Color[] colors =
        {
            new Color(0.9f, 0.16f, 0.12f, 0.68f),
            new Color(1f, 0.48f, 0.08f, 0.68f),
            new Color(1f, 0.88f, 0.18f, 0.68f),
            new Color(0.2f, 0.75f, 0.39f, 0.68f),
            new Color(0.15f, 0.54f, 0.91f, 0.68f),
            new Color(0.3f, 0.29f, 0.78f, 0.68f),
            new Color(0.66f, 0.25f, 0.75f, 0.68f)
        };
        for (int arc = 0; arc < rainbows.Length; arc++)
        {
            GameObject arcObject = new GameObject("Rainbow color arc " + (arc + 1));
            arcObject.transform.SetParent(rainbowRoot.transform, false);
            LineRenderer line = arcObject.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.sharedMaterial = rainbowMaterial;
            line.startWidth = 0.42f;
            line.endWidth = 0.42f;
            line.numCornerVertices = 5;
            line.numCapVertices = 3;
            line.positionCount = 25;
            line.startColor = colors[arc];
            line.endColor = colors[arc];
            for (int point = 0; point < line.positionCount; point++)
            {
                float t = point / (float)(line.positionCount - 1);
                float x = Mathf.Lerp(-9f, 9f, t);
                float radius = 9f - arc * 0.34f;
                float normalizedX = x / 9f;
                float y = 7f + Mathf.Sqrt(Mathf.Max(0f, 1f - normalizedX * normalizedX)) * radius;
                line.SetPosition(point, new Vector3(x, y, 0f));
            }
            line.enabled = false;
            rainbows[arc] = line;
        }
    }

    private static Material CreateAtmosphereMaterial(string name, Color color, float smoothness)
    {
        Shader shader = Shader.Find("Standard");
        if (shader == null)
        {
            Debug.LogError("The Standard shader is required to create " + name + ".");
            return null;
        }

        Material material = new Material(shader) { name = name };
        material.SetFloat("_Mode", 3f);
        material.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
        material.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
        material.SetInt("_ZWrite", 0);
        material.DisableKeyword("_ALPHATEST_ON");
        material.EnableKeyword("_ALPHABLEND_ON");
        material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        material.renderQueue = (int)RenderQueue.Transparent;
        material.color = color;
        material.SetFloat("_Glossiness", smoothness);
        return material;
    }

    private static Material CreateParticleMaterial(string name)
    {
        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null)
        {
            Debug.LogError("The Sprites/Default shader is required to create " + name + ".");
            return null;
        }
        return new Material(shader) { name = name };
    }

    private void UpdateEventAtmosphere(float deltaTime)
    {
        droughtAtmosphereStrength = Mathf.MoveTowards(
            droughtAtmosphereStrength,
            droughtAtmosphereTarget,
            Mathf.Max(0f, deltaTime) / 1.4f);
        saltyWaterAtmosphereStrength = Mathf.MoveTowards(
            saltyWaterAtmosphereStrength,
            saltyWaterAtmosphereTarget,
            Mathf.Max(0f, deltaTime) / 1.4f);
        if (activeEvent == WeatherEvent.SaltyWater && eventEndsAt > 0f)
        {
            saltyWaterFloodProgress = Mathf.Clamp01(1f - (eventEndsAt - Time.time) / EventDuration);
        }
        rainAtmosphereStrength = Mathf.MoveTowards(
            rainAtmosphereStrength,
            rainAtmosphereTarget,
            Mathf.Max(0f, deltaTime) / 1.4f);
        morningDewAtmosphereStrength = Mathf.MoveTowards(
            morningDewAtmosphereStrength,
            morningDewAtmosphereTarget,
            Mathf.Max(0f, deltaTime) / 1.4f);

        if (journeyColorGrade != null)
        {
            journeyColorGrade.SetWeatherStrengths(
                droughtAtmosphereStrength,
                saltyWaterAtmosphereStrength,
                rainAtmosphereStrength,
                morningDewAtmosphereStrength);
        }

        if (droughtCrackedGround != null)
        {
            float scale = Mathf.Max(0.001f, droughtAtmosphereStrength);
            for (int i = 0; i < droughtCrackedGround.transform.childCount; i++)
            {
                Transform plotCracks = droughtCrackedGround.transform.GetChild(i);
                plotCracks.localScale = new Vector3(scale, 1f, scale);
            }
        }

        if (droughtDust != null)
        {
            ParticleSystem.EmissionModule emission = droughtDust.emission;
            emission.rateOverTime = 28f * droughtAtmosphereStrength;
            if (droughtAtmosphereStrength > 0.01f)
            {
                if (!droughtDust.isPlaying)
                {
                    droughtDust.Play();
                }

                Transform focus = vehicleMode == VehicleMode.Driving ? vehicle : farmer != null ? farmer.Root : null;
                if (focus != null)
                {
                    droughtDust.transform.position = focus.position + Vector3.up * 1.4f;
                }
            }
            else if (droughtDust.isPlaying)
            {
                droughtDust.Stop(false, ParticleSystemStopBehavior.StopEmitting);
            }
        }

        UpdateSaltyWaterVisuals();
        UpdateEventParticles(rainParticles, rainAtmosphereStrength, 360f, rainParticleMaterial, new Color(0.58f, 0.7f, 0.8f, 0.72f));
        UpdateEventParticles(marineMist, saltyWaterAtmosphereStrength, 12f, marineMistMaterial, new Color(0.74f, 0.82f, 0.84f, 0.13f));
        for (int plot = 0; plot < morningDewPlotLights.Length; plot++)
        {
            if (morningDewPlotLights[plot] != null)
            {
                morningDewPlotLights[plot].intensity = 5.5f * morningDewAtmosphereStrength;
            }
        }
        for (int arc = 0; arc < rainbows.Length; arc++)
        {
            if (rainbows[arc] != null)
            {
                rainbows[arc].enabled = rainAtmosphereStrength > 0.02f;
                float width = 0.42f * rainAtmosphereStrength;
                rainbows[arc].startWidth = width;
                rainbows[arc].endWidth = width;
                Color tint = rainbows[arc].startColor;
                tint.a = 0.68f * rainAtmosphereStrength;
                rainbows[arc].startColor = tint;
                rainbows[arc].endColor = tint;
            }
        }

        UpdateDaySky();
    }

    private void UpdateSaltyWaterVisuals()
    {
        if (saltyWaterMesh == null || saltyWaterVertices == null || saltyWaterGroundHeights == null)
        {
            return;
        }

        float strength = saltyWaterAtmosphereStrength;
        float waterLevel = Mathf.Lerp(saltyWaterMinimumLevel, saltyWaterMaximumLevel, saltyWaterFloodProgress);
        int width = SaltWaterGridCells + 1;
        for (int index = 0; index < saltyWaterVertices.Length; index++)
        {
            int xIndex = index % width;
            int zIndex = index / width;
            float x = Mathf.Lerp(SaltWaterMinX, SaltWaterMaxX, xIndex / (float)SaltWaterGridCells);
            float z = Mathf.Lerp(SaltWaterMinZ, SaltWaterMaxZ, zIndex / (float)SaltWaterGridCells);
            float ground = saltyWaterGroundHeights[index];
            float wave = Mathf.Sin(Time.time * 1.7f + x * 0.31f + z * 0.22f) * 0.065f;
            bool submerged = waterLevel > ground - 0.16f;
            saltyWaterVertices[index].y = submerged ? waterLevel + wave : ground - 0.6f;
            float shoreAlpha = submerged ? Mathf.Clamp01((waterLevel - ground + 0.4f) * 2.2f) : 0f;
            saltyWaterVertexColors[index] = new Color(1f, 1f, 1f, shoreAlpha);
        }
        saltyWaterMesh.vertices = saltyWaterVertices;
        saltyWaterMesh.colors = saltyWaterVertexColors;
        saltyWaterMesh.RecalculateNormals();
        saltyWaterRenderer.enabled = strength > 0.015f;
        if (saltyWaterMaterial != null)
        {
            Color waterColor = new Color(0.26f, 0.47f, 0.56f, 0.73f * strength);
            saltyWaterMaterial.color = waterColor;
        }
        if (saltCrustMaterial != null)
        {
            Color crustColor = new Color(0.94f, 0.92f, 0.8f, 0.9f * strength);
            saltCrustMaterial.color = crustColor;
        }

        if (saltyWaterFoam != null)
        {
            saltyWaterFoam.enabled = strength > 0.035f;
            if (saltyWaterFoam.enabled)
            {
                for (int point = 0; point < saltyWaterFoam.positionCount; point++)
                {
                    float x = Mathf.Lerp(SaltWaterMinX, SaltWaterMaxX, point / (float)(saltyWaterFoam.positionCount - 1));
                    float z = FindSaltyShorelineZ(x, waterLevel);
                    saltyWaterFoam.SetPosition(point, new Vector3(x, GetTerrainHeight(x, z) + 0.16f, z));
                }
            }
        }
    }

    private static float FindSaltyShorelineZ(float x, float waterLevel)
    {
        float lastZ = SaltWaterMaxZ;
        for (float z = SaltWaterMaxZ; z >= SaltWaterMinZ; z -= 0.5f)
        {
            if (GetTerrainHeight(x, z) <= waterLevel)
            {
                return z;
            }
            lastZ = z;
        }
        return lastZ;
    }

    private static void UpdateEventParticles(
        ParticleSystem particles,
        float strength,
        float emissionRate,
        Material material,
        Color startColor)
    {
        if (particles == null)
        {
            return;
        }
        ParticleSystem.MainModule main = particles.main;
        startColor.a *= strength;
        main.startColor = startColor;
        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = emissionRate * strength;
        ParticleSystemRenderer renderer = particles.GetComponent<ParticleSystemRenderer>();
        if (renderer != null && material != null)
        {
            renderer.sharedMaterial = material;
        }

        if (strength > 0.015f)
        {
            if (!particles.isPlaying)
            {
                particles.Play();
            }
        }
        else if (particles.isPlaying)
        {
            particles.Stop(false, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    private static void CreateIrrigationHose(Transform parent, Vector3 center, Material material)
    {
        const int pointCount = 13;
        const float startOffset = -0.22f;
        const float endOffset = -4.1f;
        GameObject hoseObject = new GameObject("Irrigation hose");
        hoseObject.transform.SetParent(parent, false);

        LineRenderer hose = hoseObject.AddComponent<LineRenderer>();
        hose.useWorldSpace = false;
        hose.sharedMaterial = material;
        hose.startWidth = 0.24f;
        hose.endWidth = 0.24f;
        hose.numCornerVertices = 4;
        hose.numCapVertices = 6;
        hose.positionCount = pointCount;

        for (int point = 0; point < pointCount; point++)
        {
            float t = point / (float)(pointCount - 1);
            float z = center.z + Mathf.Lerp(startOffset, endOffset, t);
            hose.SetPosition(
                point,
                new Vector3(center.x, GetTerrainHeight(center.x, z) + 0.13f, z));
        }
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
        float wanderRadius,
        Material legMaterial = null)
    {
        GameObject rootObject = new GameObject(name);
        rootObject.transform.SetParent(parent, false);
        float ground = GetTerrainHeight(position.x, position.z);
        rootObject.transform.localPosition = new Vector3(position.x, ground, position.z);
        rootObject.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

        float heightScale = Mathf.Lerp(0.9f, 1.1f, Mathf.Repeat(phase * 1.37f, 1f));
        float build = Mathf.Lerp(0.88f, 1.14f, Mathf.Repeat(phase * 0.73f + 0.21f, 1f));
        float baseScale = isChild ? 0.74f : heightScale;
        rootObject.transform.localScale = new Vector3(baseScale * build, baseScale, baseScale * build);

        Material hair = LoadMaterial("Hair");
        Material lips = LoadMaterial("Lip");
        Material iris = LoadMaterial("Iris");
        Material skinTone = new Material(skin);
        float tone = Mathf.Repeat(phase * 0.61f + 0.17f, 1f);
        skinTone.color = Color.Lerp(new Color(0.88f, 0.64f, 0.47f), new Color(0.52f, 0.34f, 0.22f), tone);

        Transform torso = CreateOrganicShape(
            $"{name} soft robe", rootObject.transform, robe, PrimitiveType.Capsule,
            new Vector3(0f, 0.88f, 0f), new Vector3(0.68f, 0.76f, 0.46f));
        CreateOrganicShape($"{name} shoulders", rootObject.transform, robe, PrimitiveType.Sphere, new Vector3(0f, 1.34f, 0f), new Vector3(0.78f, 0.32f, 0.46f));
        if (wearsHijab)
        {
            CreateOrganicShape(
                $"{name} flowing abaya hem",
                rootObject.transform,
                robe,
                PrimitiveType.Cylinder,
                new Vector3(0f, 0.53f, 0f),
                new Vector3(0.43f, 0.38f, 0.36f));
        }
        else if (!isChild)
        {
            CreateOrganicShape(
                $"{name} kandura skirt",
                rootObject.transform,
                robe,
                PrimitiveType.Cylinder,
                new Vector3(0f, 0.55f, 0f),
                new Vector3(0.46f, 0.45f, 0.4f));
        }
        CreateOrganicShape(
            $"{name} robe sash", rootObject.transform, headCover, PrimitiveType.Cylinder,
            new Vector3(0f, 0.85f, 0f), new Vector3(0.37f, 0.045f, 0.29f));
        CreateOrganicShape(
            $"{name} robe collar", rootObject.transform, headCover, PrimitiveType.Cylinder,
            new Vector3(0f, 1.5f, 0f), new Vector3(0.25f, 0.05f, 0.21f));
        CreateOrganicShape(
            $"{name} robe detail", rootObject.transform, headCover, PrimitiveType.Cube,
            new Vector3(0f, 1.15f, 0.235f), new Vector3(0.07f, 0.65f, 0.035f));

        Transform head = new GameObject($"{name} head pivot").transform;
        head.SetParent(rootObject.transform, false);
        head.localPosition = new Vector3(0f, 1.72f, 0f);
        head.localScale = Vector3.one * Mathf.Lerp(0.94f, 1.09f, Mathf.Repeat(phase * 0.43f + 0.5f, 1f));
        CreateOrganicShape($"{name} neck", head, skinTone, PrimitiveType.Capsule, new Vector3(0f, -0.09f, 0f), new Vector3(0.21f, 0.2f, 0.21f));
        CreateOrganicShape($"{name} face", head, skinTone, PrimitiveType.Sphere, new Vector3(0f, 0.16f, 0.015f), new Vector3(0.39f, 0.44f, 0.36f));
        CreateOrganicShape($"{name} jaw", head, skinTone, PrimitiveType.Sphere, new Vector3(0f, 0.0f, 0.06f), new Vector3(0.33f, 0.28f, 0.31f));
        CreateOrganicShape($"{name} chin", head, skinTone, PrimitiveType.Sphere, new Vector3(0f, -0.07f, 0.13f), new Vector3(0.16f, 0.11f, 0.13f));

        if (wearsHijab)
        {
            CreateOrganicShape($"{name} hijab back", head, headCover, PrimitiveType.Sphere, new Vector3(0f, 0.13f, -0.105f), new Vector3(0.45f, 0.53f, 0.34f));
            CreateOrganicShape($"{name} hijab drape", head, headCover, PrimitiveType.Sphere, new Vector3(0f, -0.24f, -0.08f), new Vector3(0.5f, 0.39f, 0.36f));
            for (int side = -1; side <= 1; side += 2)
            {
                CreateOrganicShape(
                    $"{name} shoulder veil",
                    head,
                    headCover,
                    PrimitiveType.Capsule,
                    new Vector3(side * 0.24f, -0.48f, -0.01f),
                    new Vector3(0.13f, 0.36f, 0.17f),
                    new Vector3(0f, 0f, side * -10f));
                CreateOrganicShape(
                    $"{name} hijab frame",
                    head,
                    headCover,
                    PrimitiveType.Capsule,
                    new Vector3(side * 0.2f, 0.13f, 0.06f),
                    new Vector3(0.07f, 0.3f, 0.09f),
                    new Vector3(0f, 0f, side * -6f));
            }
        }
        else
        {
            int hairStyle = Mathf.FloorToInt(Mathf.Repeat(phase * 0.37f, 1f) * 4f);
            float hairBump = hairStyle == 0 ? 0.17f : hairStyle == 1 ? 0.2f : 0.15f;
            CreateOrganicShape($"{name} short hair", head, hair, PrimitiveType.Sphere, new Vector3(0f, 0.31f, -0.025f), new Vector3(0.41f, hairBump, 0.37f));
            for (int side = -1; side <= 1; side += 2)
            {
                CreateOrganicShape(
                    $"{name} side hair",
                    head,
                    hair,
                    PrimitiveType.Capsule,
                    new Vector3(side * 0.18f, 0.11f, 0.015f),
                    new Vector3(0.06f, hairStyle == 2 ? 0.26f : 0.16f, 0.07f),
                    new Vector3(0f, 0f, side * 8f));
                if (hairStyle == 2)
                {
                    CreateOrganicShape(
                        $"{name} sideburn",
                        head,
                        hair,
                        PrimitiveType.Capsule,
                        new Vector3(side * 0.165f, 0.05f, 0.1f),
                        new Vector3(0.04f, 0.14f, 0.05f));
                }
            }

            if (!isChild)
            {
                if (phase > 2.1f)
                {
                    CreateOrganicShape($"{name} turban wrap", head, headCover, PrimitiveType.Sphere, new Vector3(0f, 0.42f, -0.02f), new Vector3(0.47f, 0.2f, 0.44f));
                    CreateOrganicShape($"{name} turban fold", head, headCover, PrimitiveType.Capsule, new Vector3(0.06f, 0.47f, -0.02f), new Vector3(0.16f, 0.22f, 0.16f), new Vector3(0f, 0f, 70f));
                }
                else
                {
                    CreateOrganicShape($"{name} Omani kummah", head, headCover, PrimitiveType.Sphere, new Vector3(0f, 0.42f, -0.025f), new Vector3(0.43f, 0.17f, 0.4f));
                    CreateOrganicShape($"{name} kummah woven band", head, headCover, PrimitiveType.Cylinder, new Vector3(0f, 0.32f, -0.025f), new Vector3(0.43f, 0.035f, 0.4f));
                }

                if (name != "Player Farmer" && name != "Village chief" && (phase < 1f || phase > 3.5f))
                {
                    CreateOrganicShape($"{name} trimmed beard", head, hair, PrimitiveType.Sphere, new Vector3(0f, -0.11f, 0.095f), new Vector3(0.27f, 0.13f, 0.15f));
                    CreateOrganicShape($"{name} moustache", head, hair, PrimitiveType.Capsule, new Vector3(0f, 0.045f, 0.19f), new Vector3(0.105f, 0.035f, 0.035f), new Vector3(0f, 0f, 90f));
                }
                else if (name != "Player Farmer" && name != "Village chief" && phase > 1.5f && phase < 2.5f)
                {
                    CreateOrganicShape($"{name} goatee", head, hair, PrimitiveType.Sphere, new Vector3(0f, -0.13f, 0.15f), new Vector3(0.14f, 0.12f, 0.09f));
                }
            }
            else
            {
                CreateOrganicShape($"{name} front fringe", head, hair, PrimitiveType.Sphere, new Vector3(0f, 0.28f, 0.13f), new Vector3(0.27f, 0.1f, 0.13f));
                for (int side = -1; side <= 1; side += 2)
                {
                    CreateOrganicShape($"{name} tuft", head, hair, PrimitiveType.Sphere, new Vector3(side * 0.16f, 0.36f, 0.02f), new Vector3(0.11f, 0.1f, 0.11f));
                }
            }
        }

        if (name == "Player Farmer")
        {
            CreateOrganicShape($"{name} close-cut beard", head, hair, PrimitiveType.Sphere,
                new Vector3(0f, -0.105f, 0.12f), new Vector3(0.255f, 0.19f, 0.14f));
            CreateOrganicShape($"{name} moustache", head, hair, PrimitiveType.Capsule,
                new Vector3(0f, 0.025f, 0.195f), new Vector3(0.105f, 0.04f, 0.04f), new Vector3(0f, 0f, 90f));
        }
        else if (name == "Village chief")
        {
            CreateOrganicShape($"{name} white beard", head, eyeWhite, PrimitiveType.Sphere,
                new Vector3(0f, -0.13f, 0.12f), new Vector3(0.29f, 0.28f, 0.17f));
            for (int side = -1; side <= 1; side += 2)
            {
                CreateOrganicShape($"{name} ghutra drape", head, headCover, PrimitiveType.Capsule,
                    new Vector3(side * 0.3f, -0.02f, -0.09f), new Vector3(0.17f, 0.43f, 0.16f),
                    new Vector3(0f, 0f, side * -7f));
                CreateOrganicShape($"{name} beard side", head, eyeWhite, PrimitiveType.Capsule,
                    new Vector3(side * 0.17f, -0.12f, 0.12f), new Vector3(0.1f, 0.19f, 0.13f),
                    new Vector3(0f, 0f, side * -12f));
            }
            CreateOrganicShape($"{name} moustache", head, eyeWhite, PrimitiveType.Capsule,
                new Vector3(0f, 0.025f, 0.195f), new Vector3(0.12f, 0.045f, 0.04f), new Vector3(0f, 0f, 90f));
            CreateOrganicShape($"{name} black agal", head, LoadMaterial("Dark"), PrimitiveType.Sphere,
                new Vector3(0f, 0.49f, -0.025f), new Vector3(0.47f, 0.065f, 0.44f));
            Material bishtMaterial = LoadMaterial("RobeRust");
            CreateOrganicShape($"{name} bisht shoulder mantle", rootObject.transform, bishtMaterial,
                PrimitiveType.Sphere, new Vector3(0f, 1.39f, -0.015f), new Vector3(0.83f, 0.27f, 0.49f));
            for (int side = -1; side <= 1; side += 2)
            {
                CreateOrganicShape($"{name} bisht front panel", rootObject.transform, bishtMaterial,
                    PrimitiveType.Capsule, new Vector3(side * 0.29f, 0.9f, 0.255f),
                    new Vector3(0.18f, 0.56f, 0.09f), new Vector3(0f, 0f, side * -7f));
            }
        }

        float eyeSize = Mathf.Lerp(0.92f, 1.16f, Mathf.Repeat(phase * 0.57f + 0.1f, 1f));
        float noseLength = Mathf.Lerp(0.9f, 1.28f, Mathf.Repeat(phase * 0.83f + 0.4f, 1f));
        for (int side = -1; side <= 1; side += 2)
        {
            CreateOrganicShape($"{name} ear", head, skinTone, PrimitiveType.Sphere, new Vector3(side * 0.2f, 0.12f, 0.015f), new Vector3(0.095f, 0.13f, 0.09f));
            CreateOrganicShape($"{name} ear lobe", head, skinTone, PrimitiveType.Sphere, new Vector3(side * 0.19f, 0.045f, 0.03f), new Vector3(0.07f, 0.06f, 0.06f));
            CreateOrganicShape($"{name} eyebrow", head, hair, PrimitiveType.Cube, new Vector3(side * 0.097f, 0.278f, 0.185f), new Vector3(0.125f * eyeSize, 0.033f, 0.035f), new Vector3(0f, 0f, side * 8f));
            CreateOrganicShape($"{name} eye white", head, eyeWhite, PrimitiveType.Sphere, new Vector3(side * 0.097f, 0.182f, 0.164f), new Vector3(0.094f * eyeSize, 0.058f * eyeSize, 0.038f));
            CreateOrganicShape($"{name} iris", head, iris, PrimitiveType.Sphere, new Vector3(side * 0.097f, 0.182f, 0.185f), new Vector3(0.043f * eyeSize, 0.043f * eyeSize, 0.018f));
            CreateOrganicShape($"{name} pupil", head, eyes, PrimitiveType.Sphere, new Vector3(side * 0.097f, 0.182f, 0.193f), new Vector3(0.023f * eyeSize, 0.023f * eyeSize, 0.012f));
            CreateOrganicShape($"{name} eye glint", head, eyeWhite, PrimitiveType.Sphere, new Vector3(side * 0.097f - 0.012f, 0.193f, 0.201f), new Vector3(0.012f, 0.013f, 0.008f));
            CreateOrganicShape($"{name} upper eyelid", head, skinTone, PrimitiveType.Capsule, new Vector3(side * 0.097f, 0.213f, 0.171f), new Vector3(0.098f * eyeSize, 0.013f, 0.03f), new Vector3(0f, 0f, 90f));
            CreateOrganicShape($"{name} lower eyelid", head, skinTone, PrimitiveType.Capsule, new Vector3(side * 0.097f, 0.152f, 0.169f), new Vector3(0.086f * eyeSize, 0.009f, 0.024f), new Vector3(0f, 0f, 90f));
            if (wearsHijab)
            {
                CreateOrganicShape($"{name} eyelash", head, hair, PrimitiveType.Capsule, new Vector3(side * 0.1f, 0.216f, 0.189f), new Vector3(0.08f * eyeSize, 0.009f, 0.018f), new Vector3(0f, 0f, side * 6f));
            }
            CreateOrganicShape($"{name} cheek", head, cheeks, PrimitiveType.Sphere, new Vector3(side * 0.105f, -0.015f, 0.093f), new Vector3(0.052f, 0.034f, 0.024f));
        }
        CreateOrganicShape($"{name} nose bridge", head, skinTone, PrimitiveType.Capsule, new Vector3(0f, 0.12f, 0.195f), new Vector3(0.05f, 0.085f * noseLength, 0.05f), new Vector3(10f, 0f, 0f));
        CreateOrganicShape($"{name} nose", head, skinTone, PrimitiveType.Sphere, new Vector3(0f, 0.055f, 0.2f), new Vector3(0.06f, 0.06f, 0.05f));
        CreateOrganicShape($"{name} upper lip", head, lips, PrimitiveType.Sphere, new Vector3(0f, -0.015f, 0.176f), new Vector3(0.075f, 0.022f, 0.018f));
        CreateOrganicShape($"{name} lower lip", head, lips, PrimitiveType.Sphere, new Vector3(0f, -0.04f, 0.172f), new Vector3(0.065f, 0.022f, 0.018f));
        CreateOrganicShape($"{name} philtrum", head, skinTone, PrimitiveType.Capsule, new Vector3(0f, 0.025f, 0.193f), new Vector3(0.028f, 0.035f, 0.02f));

        Transform leftArm = CreateVillagerArm(rootObject.transform, name, -1, robe, skinTone);
        Transform rightArm = CreateVillagerArm(rootObject.transform, name, 1, robe, skinTone);
        Material footwear = LoadMaterial("Hoof");
        Material effectiveLegs = legMaterial != null ? legMaterial : robe;
        Transform leftLeg = CreateVillagerLeg(rootObject.transform, name, -1, effectiveLegs, footwear);
        Transform rightLeg = CreateVillagerLeg(rootObject.transform, name, 1, effectiveLegs, footwear);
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
        pivot.localPosition = new Vector3(side * 0.4f, 1.44f, 0f);
        CreateOrganicShape($"{name} shoulder cap", pivot, sleeve, PrimitiveType.Sphere, new Vector3(0f, 0.02f, 0f), new Vector3(0.22f, 0.2f, 0.22f));
        CreateOrganicShape($"{name} sleeve", pivot, sleeve, PrimitiveType.Capsule, new Vector3(side * 0.02f, -0.2f, 0.01f), new Vector3(0.17f, 0.24f, 0.17f), new Vector3(0f, 0f, side * -7f));
        CreateOrganicShape($"{name} forearm", pivot, sleeve, PrimitiveType.Capsule, new Vector3(side * 0.05f, -0.43f, 0.05f), new Vector3(0.15f, 0.19f, 0.15f), new Vector3(-16f, 0f, side * -4f));
        CreateOrganicShape($"{name} hand", pivot, skin, PrimitiveType.Sphere, new Vector3(side * 0.06f, -0.61f, 0.11f), new Vector3(0.13f, 0.16f, 0.11f));
        for (int finger = -1; finger <= 2; finger++)
        {
            CreateOrganicShape(
                $"{name} finger",
                pivot,
                skin,
                PrimitiveType.Capsule,
                new Vector3(side * 0.06f + finger * 0.032f, -0.705f + Mathf.Abs(finger) * 0.008f, 0.125f),
                new Vector3(0.035f, 0.06f - Mathf.Abs(finger + 0.5f) * 0.008f, 0.035f),
                new Vector3(-10f, 0f, 0f));
        }
        CreateOrganicShape($"{name} thumb", pivot, skin, PrimitiveType.Capsule, new Vector3(side * 0.13f, -0.62f, 0.16f), new Vector3(0.04f, 0.065f, 0.04f), new Vector3(-28f, 0f, side * -30f));
        return pivot;
    }

    private static Transform CreateVillagerLeg(Transform parent, string name, int side, Material legMaterial, Material footwear)
    {
        Transform pivot = new GameObject($"{name} leg pivot").transform;
        pivot.SetParent(parent, false);
        pivot.localPosition = new Vector3(side * 0.17f, 0.5f, 0f);
        CreateOrganicShape($"{name} thigh", pivot, legMaterial, PrimitiveType.Capsule, new Vector3(0f, -0.14f, 0f), new Vector3(0.17f, 0.2f, 0.17f));
        CreateOrganicShape($"{name} lower leg", pivot, legMaterial, PrimitiveType.Capsule, new Vector3(0f, -0.34f, 0.02f), new Vector3(0.14f, 0.18f, 0.14f));
        CreateOrganicShape($"{name} sandal", pivot, footwear, PrimitiveType.Sphere, new Vector3(0f, -0.5f, 0.07f), new Vector3(0.18f, 0.075f, 0.28f));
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
            float phase = time * (villager.IsChild ? 2.2f : 0.9f) + villager.Phase;
            bool walking = villager.WanderRadius > 0f;
            float gaitPhase = time * (villager.IsChild ? 7.2f : 5.8f) + villager.Phase;
            if (villager.WanderRadius > 0f)
            {
                float path = time * (villager.IsChild ? 0.95f : 0.34f) + villager.Phase;
                float x = villager.Anchor.x + Mathf.Sin(path) * villager.WanderRadius;
                float z = villager.Anchor.z + Mathf.Cos(path * 0.8f) * villager.WanderRadius * 0.62f;
                Vector3 direction = new Vector3(Mathf.Cos(path), 0f, -Mathf.Sin(path * 0.8f));
                villager.Root.localPosition = new Vector3(x, GetTerrainHeight(x, z), z);
                villager.Root.localRotation = Quaternion.LookRotation(direction, Vector3.up);
            }

            villager.Head.localRotation = Quaternion.Euler(
                Mathf.Sin(phase * 0.55f) * 3f,
                Mathf.Sin(phase * 0.38f) * 12f,
                Mathf.Sin(phase * 0.42f) * 2f);
            float gesture = villager.Gestures ? Mathf.Max(0f, Mathf.Sin(phase * 0.55f)) : 0f;
            if (villager.EagerlyWaiting)
            {
                gesture = Mathf.Max(gesture, 0.35f + 0.65f * Mathf.Max(0f, Mathf.Sin(phase * 1.25f)));
            }
            float step = walking ? Mathf.Sin(gaitPhase) * (villager.IsChild ? 30f : 24f) : 0f;
            villager.LeftArm.localRotation = Quaternion.Euler(-step * 0.72f, 0f, gesture * 12f);
            villager.RightArm.localRotation = Quaternion.Euler(step * 0.72f, 0f, -gesture * 24f);
            villager.LeftLeg.localRotation = Quaternion.Euler(step, 0f, 0f);
            villager.RightLeg.localRotation = Quaternion.Euler(-step, 0f, 0f);
            if (villager.ImportedModel != null && villager.ImportedLeftLeg != null)
            {
                villager.ImportedLeftLeg.localRotation = villager.ImportedLeftLegRest * Quaternion.Euler(step, 0f, 0f);
                villager.ImportedRightLeg.localRotation = villager.ImportedRightLegRest * Quaternion.Euler(-step, 0f, 0f);
                if (villager.ImportedLeftArm != null)
                {
                    villager.ImportedLeftArm.localRotation = villager.ImportedLeftArmRest * Quaternion.Euler(-step * 0.7f, 0f, 0f);
                }
                if (villager.ImportedRightArm != null)
                {
                    villager.ImportedRightArm.localRotation = villager.ImportedRightArmRest * Quaternion.Euler(step * 0.7f, 0f, 0f);
                }
            }
        }

        foreach (ImportedTownsperson person in importedTownspeople)
        {
            if (person.Root == null) continue;
            float idle = time * 1.15f + person.Phase;
            if (person.LeftLeg != null)
            {
                float path = time * person.WalkRate + person.Phase;
                float x = person.BaseLocalPosition.x + Mathf.Sin(path) * person.WalkRadius;
                float z = person.BaseLocalPosition.z + Mathf.Cos(path * 0.8f) * person.WalkRadius * 0.55f;
                Vector3 direction = new Vector3(Mathf.Cos(path), 0f, -Mathf.Sin(path * 0.8f) * 0.8f);
                float gait = time * 4.6f + person.Phase;
                person.Root.localPosition = new Vector3(x, GetTerrainHeight(x, z) + Mathf.Abs(Mathf.Sin(gait)) * 0.02f, z);
                if (direction.sqrMagnitude > 0.0001f)
                {
                    person.Root.localRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
                }
                float swing = Mathf.Sin(gait) * 25f;
                person.LeftLeg.localRotation = person.LeftLegRest * Quaternion.Euler(swing, 0f, 0f);
                person.RightLeg.localRotation = person.RightLegRest * Quaternion.Euler(-swing, 0f, 0f);
                if (person.LeftArm != null)
                {
                    person.LeftArm.localRotation = person.LeftArmRest * Quaternion.Euler(-swing * 0.6f, 0f, 0f);
                }
                if (person.RightArm != null)
                {
                    person.RightArm.localRotation = person.RightArmRest * Quaternion.Euler(swing * 0.6f, 0f, 0f);
                }
            }
            else
            {
                person.Root.localPosition = person.BaseLocalPosition + Vector3.up * (Mathf.Sin(idle) * 0.008f);
                person.Root.localRotation = Quaternion.Euler(0f, person.BaseYaw + Mathf.Sin(idle * 0.55f) * 5f, 0f);
            }
        }

        foreach (WavingDecor decor in wavingDecor)
        {
            if (decor.Root == null) continue;
            float wave = Mathf.Sin(time * 3.2f + decor.Phase) * decor.Amplitude;
            decor.Root.localRotation = decor.BaseRotation * Quaternion.Euler(0f, wave * 0.4f, wave);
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
        Rigidbody rigidbody = root.AddComponent<Rigidbody>();
        rigidbody.isKinematic = true;
        rigidbody.useGravity = false;
        rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
        BoxCollider vehicleCollider = root.AddComponent<BoxCollider>();
        vehicleCollider.center = new Vector3(0f, 1.25f, 0f);
        vehicleCollider.size = new Vector3(2.5f, 2.5f, 4.8f);

        // Everything that leans and dives with the suspension lives under this shell.
        Transform shell = new GameObject("SUV body shell").transform;
        shell.SetParent(root.transform, false);

        // Matte black lower cladding, rocker panels and side steps.
        CreateRoundedBox("Chassis", shell, dark, new Vector3(0f, 0.72f, 0f), new Vector3(2.02f, 0.42f, 4.5f));
        for (int side = -1; side <= 1; side += 2)
        {
            CreateRoundedBox("Lower body cladding", shell, dark, new Vector3(side * 0.96f, 0.78f, 0f), new Vector3(0.16f, 0.4f, 4.32f));
            CreateBox("Side step", shell, dark, new Vector3(side * 1.05f, 0.52f, -0.05f), new Vector3(0.24f, 0.07f, 1.95f));
            CreateRoundedBox("Wheel arch flare front", shell, dark, new Vector3(side * 0.98f, 0.94f, 1.45f), new Vector3(0.32f, 0.34f, 1.16f));
            CreateRoundedBox("Wheel arch flare rear", shell, dark, new Vector3(side * 0.98f, 0.94f, -1.45f), new Vector3(0.32f, 0.34f, 1.16f));
        }

        // Painted upper body, sculpted hood with power domes and a long roofline.
        CreateRoundedBox("Body", shell, body, new Vector3(0f, 1.1f, 0f), new Vector3(1.96f, 0.74f, 4.58f));
        CreateRoundedBox("Shoulder line", shell, body, new Vector3(0f, 1.47f, 0f), new Vector3(1.86f, 0.3f, 4.44f));
        CreateRoundedBox("Hood", shell, body, new Vector3(0f, 1.62f, 1.58f), new Vector3(1.78f, 0.18f, 1.38f), new Vector3(2.5f, 0f, 0f));
        for (int side = -1; side <= 1; side += 2)
        {
            CreateRoundedBox("Hood power dome", shell, body, new Vector3(side * 0.44f, 1.73f, 1.6f), new Vector3(0.2f, 0.055f, 1.1f), new Vector3(2.5f, 0f, 0f));
        }
        CreateRoundedBox("Cabin", shell, body, new Vector3(0f, 1.96f, -0.52f), new Vector3(1.7f, 0.86f, 2.42f));
        CreateRoundedBox("Roof panel", shell, body, new Vector3(0f, 2.4f, -0.58f), new Vector3(1.6f, 0.1f, 2.2f));
        for (int side = -1; side <= 1; side += 2)
        {
            CreateBox("Roof rail", shell, metal, new Vector3(side * 0.72f, 2.48f, -0.62f), new Vector3(0.06f, 0.06f, 1.92f));
        }
        CreateRoundedBox("Rear roof spoiler", shell, body, new Vector3(0f, 2.36f, -1.92f), new Vector3(1.58f, 0.08f, 0.42f), new Vector3(12f, 0f, 0f));

        // Privacy glass: dark side and rear glazing, lighter windscreen.
        Material privacyGlass = new Material(glass) { color = new Color(0.05f, 0.07f, 0.09f) };
        CreateBox("Windshield", shell, glass, new Vector3(0f, 2.02f, 0.68f), new Vector3(1.56f, 0.74f, 0.06f), new Vector3(-29f, 0f, 0f));
        CreateBox("Rear window", shell, privacyGlass, new Vector3(0f, 2.02f, -1.8f), new Vector3(1.46f, 0.6f, 0.06f), new Vector3(20f, 0f, 0f));
        for (int side = -1; side <= 1; side += 2)
        {
            CreateBox("Rear side glass", shell, privacyGlass, new Vector3(side * 0.84f, 2.03f, -1.16f), new Vector3(0.05f, 0.5f, 0.86f));
            CreateBox("Front side glass", shell, glass, new Vector3(side * 0.84f, 2.03f, -0.12f), new Vector3(0.05f, 0.5f, 0.94f));
            CreateBox("B pillar", shell, dark, new Vector3(side * 0.85f, 2.03f, -0.64f), new Vector3(0.06f, 0.52f, 0.1f));
        }

        // Front end: bold grille with recessed slats, skid plate, LED running lights and projectors.
        CreateRoundedBox("Front bumper", shell, dark, new Vector3(0f, 0.82f, 2.32f), new Vector3(1.94f, 0.36f, 0.24f));
        CreateRoundedBox("Front grille", shell, dark, new Vector3(0f, 1.24f, 2.3f), new Vector3(1.14f, 0.44f, 0.14f));
        for (int slat = 0; slat < 5; slat++)
        {
            CreateBox("Grille slat", shell, metal, new Vector3(0f, 1.07f + slat * 0.085f, 2.375f), new Vector3(0.98f, 0.03f, 0.03f));
        }
        CreateBox("Grille surround", shell, metal, new Vector3(0f, 1.24f, 2.36f), new Vector3(1.24f, 0.04f, 0.04f));
        CreateBox("Lower skid plate", shell, metal, new Vector3(0f, 0.62f, 2.34f), new Vector3(1.5f, 0.16f, 0.14f));
        for (int side = -1; side <= 1; side += 2)
        {
            CreateBox("LED daytime running light", shell, lights, new Vector3(side * 0.74f, 1.42f, 2.32f), new Vector3(0.42f, 0.06f, 0.06f), new Vector3(0f, side * -9f, 0f));
            CreateShape("Headlight projector", shell, lights, PrimitiveType.Sphere, new Vector3(side * 0.68f, 1.28f, 2.31f), new Vector3(0.2f, 0.16f, 0.12f));

            Light beam = new GameObject("Headlight beam").AddComponent<Light>();
            beam.transform.SetParent(shell, false);
            beam.transform.localPosition = new Vector3(side * 0.68f, 1.28f, 2.36f);
            beam.transform.localRotation = Quaternion.Euler(4f, 0f, 0f);
            beam.type = LightType.Spot;
            beam.range = 26f;
            beam.spotAngle = 42f;
            beam.color = new Color(1f, 0.94f, 0.82f);
            beam.intensity = 1.25f;
            beam.shadows = LightShadows.None;
        }

        // Rear: full-width LED light bar, diffuser and dual exhaust tips.
        CreateRoundedBox("Rear bumper", shell, dark, new Vector3(0f, 0.82f, -2.32f), new Vector3(1.94f, 0.36f, 0.24f));
        CreateBox("Tail light bar", shell, new Material(tailLights), new Vector3(0f, 1.4f, -2.31f), new Vector3(1.62f, 0.1f, 0.07f));
        for (int side = -1; side <= 1; side += 2)
        {
            CreateBox("Tail lamp", shell, tailLights, new Vector3(side * 0.82f, 1.28f, -2.3f), new Vector3(0.14f, 0.34f, 0.07f));
            CreateCylinder("Exhaust tip", shell, metal, new Vector3(side * 0.52f, 0.66f, -2.4f), new Vector3(0.11f, 0.14f, 0.11f), new Vector3(90f, 0f, 0f), null, false);
        }
        CreateRoundedBox("Rear diffuser", shell, dark, new Vector3(0f, 0.64f, -2.36f), new Vector3(1.2f, 0.16f, 0.12f));

        // Mirrors and door handles.
        for (int side = -1; side <= 1; side += 2)
        {
            CreateBox("Mirror arm", shell, dark, new Vector3(side * 1.02f, 1.72f, 0.62f), new Vector3(0.16f, 0.07f, 0.07f));
            CreateRoundedBox("Wing mirror", shell, body, new Vector3(side * 1.13f, 1.76f, 0.6f), new Vector3(0.2f, 0.16f, 0.26f));
            CreateBox("Door handle", shell, metal, new Vector3(side * 1.01f, 1.42f, -0.44f), new Vector3(0.06f, 0.06f, 0.42f));
        }

        // The driver door stays a direct child of the vehicle root so the exit animation finds it.
        Transform driverDoor = new GameObject("Driver door hinge").transform;
        driverDoor.SetParent(root.transform, false);
        driverDoor.localPosition = new Vector3(-1.0f, 1.2f, -1.12f);
        CreateBox("Driver door", driverDoor, body, new Vector3(-0.02f, 0f, 0.56f), new Vector3(0.1f, 0.84f, 1.12f));
        CreateBox("Driver door window", driverDoor, privacyGlass, new Vector3(-0.01f, 0.48f, 0.54f), new Vector3(0.06f, 0.42f, 0.92f));
        CreateBox("Door pull", driverDoor, metal, new Vector3(-0.06f, 0.16f, 0.8f), new Vector3(0.06f, 0.06f, 0.3f));

        // Wheels: meaty tires with tread, multi-spoke alloys and brake rotors with red calipers.
        Material caliper = new Material(dark) { color = new Color(0.72f, 0.1f, 0.08f) };
        Material rotor = new Material(metal) { color = new Color(0.45f, 0.46f, 0.48f) };
        for (int side = -1; side <= 1; side += 2)
        {
            for (int axle = -1; axle <= 1; axle += 2)
            {
                Vector3 wheelPosition = new Vector3(side * 1.02f, 0.6f, axle * 1.45f);
                Transform wheel = new GameObject("Wheel pivot").transform;
                wheel.SetParent(root.transform, false);
                wheel.localPosition = wheelPosition;
                wheel.localRotation = Quaternion.Euler(0f, 0f, 90f);
                animatedWheels.Add(wheel);

                CreateShape("Tire", wheel, tire, PrimitiveType.Cylinder, Vector3.zero, new Vector3(0.92f, 0.26f, 0.92f));
                for (int lug = 0; lug < 14; lug++)
                {
                    float angle = lug * (360f / 14f) * Mathf.Deg2Rad;
                    CreateBox("Tire tread", wheel, dark, new Vector3(Mathf.Cos(angle) * 0.45f, 0f, Mathf.Sin(angle) * 0.45f), new Vector3(0.07f, 0.5f, 0.12f), new Vector3(0f, -angle * Mathf.Rad2Deg, 0f));
                }
                CreateShape("Alloy rim", wheel, metal, PrimitiveType.Cylinder, Vector3.zero, new Vector3(0.64f, 0.27f, 0.64f));
                CreateShape("Rim centre cap", wheel, dark, PrimitiveType.Cylinder, Vector3.zero, new Vector3(0.2f, 0.29f, 0.2f));
                for (int spoke = 0; spoke < 5; spoke++)
                {
                    float angle = spoke * 72f * Mathf.Deg2Rad;
                    CreateBox("Alloy spoke", wheel, metal, new Vector3(Mathf.Cos(angle) * 0.26f, 0.02f, Mathf.Sin(angle) * 0.26f), new Vector3(0.36f, 0.06f, 0.09f), new Vector3(0f, -angle * Mathf.Rad2Deg, 0f));
                }
                CreateShape("Brake rotor", wheel, rotor, PrimitiveType.Cylinder, new Vector3(0f, 0.055f, 0f), new Vector3(0.5f, 0.02f, 0.5f));
                CreateBox("Brake caliper", root.transform, caliper, wheelPosition + new Vector3(side * 0.02f, 0.1f, axle * -0.3f), new Vector3(0.12f, 0.24f, 0.2f));
            }
        }

        return root.transform;
    }

    private void CreateStreetlights(Transform parent)
    {
        Material pole = LoadMaterial("WarmMetal");
        Material lampGlow = LoadMaterial("Headlight");
        for (int i = 0; i < 11; i++)
        {
            float z = 6f + i * 14.5f;
            float side = i % 2 == 0 ? 1f : -1f;
            float x = side * 5.4f;
            float ground = GetTerrainHeight(x, z);
            Transform streetlight = new GameObject($"Streetlight {i + 1}").transform;
            streetlight.SetParent(parent, false);
            streetlight.localPosition = new Vector3(x, ground, z);
            CreateShape("Streetlight pole", streetlight, pole, PrimitiveType.Cylinder, new Vector3(0f, 2.7f, 0f), new Vector3(0.15f, 2.7f, 0.15f));
            CreateShape("Streetlight base", streetlight, pole, PrimitiveType.Cylinder, new Vector3(0f, 0.18f, 0f), new Vector3(0.42f, 0.18f, 0.42f));
            CreateShape("Streetlight arm", streetlight, pole, PrimitiveType.Cube, new Vector3(-side * 0.72f, 5.35f, 0f), new Vector3(1.5f, 0.1f, 0.12f));
            CreateShape("Streetlight lamp", streetlight, lampGlow, PrimitiveType.Sphere, new Vector3(-side * 1.45f, 5.18f, 0f), new Vector3(0.4f, 0.24f, 0.4f));
            Light lampLight = new GameObject("Streetlight glow").AddComponent<Light>();
            lampLight.transform.SetParent(streetlight, false);
            lampLight.transform.localPosition = new Vector3(-side * 1.45f, 4.95f, 0f);
            lampLight.type = LightType.Point;
            lampLight.range = 15f;
            lampLight.color = new Color(1f, 0.82f, 0.55f);
            lampLight.intensity = 0f;
            lampLight.shadows = LightShadows.None;
            streetlightLights.Add(lampLight);
        }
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
            if (IsInsideSouqClearance(x, z, size))
            {
                continue;
            }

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

    private static bool IsInsideSouqClearance(float x, float z, float margin = 0f)
    {
        return Mathf.Abs(x - SouqCenterX) <= 11f + margin
            && Mathf.Abs(z - SouqCenterZ) <= 22.5f + margin;
    }

    private static void CreateRoadsideSign(Transform parent, Material faceMaterial, Material borderMaterial, Material steelMaterial)
    {
        const float signX = -7.4f;
        const float signZ = 18f;
        const float signWidth = 7.4f;
        const float signHeight = 3.4f;
        float groundY = GetTerrainHeight(signX, signZ);
        float centerY = groundY + 4.25f;

        // Reflective white frame, green panel and an inner pinstripe like a real highway sign.
        CreateBox("Reflective white sign border", parent, borderMaterial, new Vector3(signX, centerY, signZ + 0.06f), new Vector3(signWidth, signHeight, 0.24f));
        CreateBox("Green Haima sign panel", parent, faceMaterial, new Vector3(signX, centerY, signZ - 0.075f), new Vector3(signWidth - 0.22f, signHeight - 0.22f, 0.12f));
        CreateBox("Sign inner pinstripe top", parent, borderMaterial, new Vector3(signX, centerY + signHeight * 0.5f - 0.3f, signZ - 0.15f), new Vector3(signWidth - 0.62f, 0.05f, 0.05f));
        CreateBox("Sign inner pinstripe bottom", parent, borderMaterial, new Vector3(signX, centerY - signHeight * 0.5f + 0.3f, signZ - 0.15f), new Vector3(signWidth - 0.62f, 0.05f, 0.05f));
        CreateBox("Sign inner pinstripe left", parent, borderMaterial, new Vector3(signX - signWidth * 0.5f + 0.3f, centerY, signZ - 0.15f), new Vector3(0.05f, signHeight - 0.62f, 0.05f));
        CreateBox("Sign inner pinstripe right", parent, borderMaterial, new Vector3(signX + signWidth * 0.5f - 0.3f, centerY, signZ - 0.15f), new Vector3(0.05f, signHeight - 0.62f, 0.05f));

        for (int side = -1; side <= 1; side += 2)
        {
            float postX = signX + side * 2.65f;
            CreateBox("Galvanized roadside sign post", parent, steelMaterial, new Vector3(postX, groundY + 2.6f, signZ + 0.24f), new Vector3(0.16f, 5.2f, 0.16f));
            CreateBox("Sign post ground plate", parent, steelMaterial, new Vector3(postX, groundY + 0.09f, signZ + 0.24f), new Vector3(0.42f, 0.14f, 0.42f));
            CreateBox("Sign post concrete footing", parent, steelMaterial, new Vector3(postX, groundY + 0.2f, signZ + 0.24f), new Vector3(0.52f, 0.28f, 0.52f));
            for (int clamp = -1; clamp <= 1; clamp += 2)
            {
                CreateBox("Sign mounting clamp", parent, steelMaterial, new Vector3(postX, centerY + clamp * 0.7f, signZ + 0.22f), new Vector3(0.3f, 0.14f, 0.22f));
            }

            for (int vertical = -1; vertical <= 1; vertical += 2)
            {
                CreateCylinder(
                    "Sign panel fixing bolt",
                    parent,
                    steelMaterial,
                    new Vector3(signX + side * 3.3f, centerY + vertical * 1.25f, signZ - 0.17f),
                    new Vector3(0.055f, 0.04f, 0.055f),
                    new Vector3(90f, 0f, 0f),
                    null,
                    false);
            }
        }

        CreateBox("Rear sign mounting rail", parent, steelMaterial, new Vector3(signX, centerY + 0.7f, signZ + 0.24f), new Vector3(6.9f, 0.14f, 0.18f));
        CreateBox("Rear sign mounting rail lower", parent, steelMaterial, new Vector3(signX, centerY - 0.7f, signZ + 0.24f), new Vector3(6.9f, 0.14f, 0.18f));

        float textZ = signZ - 0.155f;
        CreateSignText(parent, "Welcome to Haima heading", "WELCOME TO", new Vector3(signX, centerY + 1.24f, textZ), 48, 0.19f);
        CreateSignText(parent, "Haima sign name", "HAIMA", new Vector3(signX, centerY + 0.04f, textZ), 80, 0.215f);
        CreateSignText(parent, "Adam distance", "ADAM  -  320 KM", new Vector3(signX - 0.55f, centerY - 1.1f, textZ), 44, 0.15f);

        // Highway-style direction arrow on the right of the distance line.
        Transform arrow = new GameObject("Haima sign arrow").transform;
        arrow.SetParent(parent, false);
        arrow.localPosition = new Vector3(signX + 2.45f, centerY - 1.1f, textZ - 0.01f);
        CreateBox("Sign arrow shaft", arrow, borderMaterial, new Vector3(0f, 0f, 0f), new Vector3(0.72f, 0.13f, 0.05f));
        CreateBox("Sign arrow head upper", arrow, borderMaterial, new Vector3(0.46f, 0.17f, 0f), new Vector3(0.46f, 0.13f, 0.05f), new Vector3(0f, 0f, 38f));
        CreateBox("Sign arrow head lower", arrow, borderMaterial, new Vector3(0.46f, -0.17f, 0f), new Vector3(0.46f, 0.13f, 0.05f), new Vector3(0f, 0f, -38f));

        // Warm ground floodlight strip under the board so it reads at dawn and dusk.
        CreateBox("Sign floodlight housing", parent, steelMaterial, new Vector3(signX, centerY - signHeight * 0.5f - 0.18f, signZ - 0.2f), new Vector3(2.6f, 0.1f, 0.26f));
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

    private void SetupAudio(Transform world)
    {
        if (sceneCamera.GetComponent<AudioListener>() == null)
        {
            sceneCamera.gameObject.AddComponent<AudioListener>();
        }

        AudioClip mainTheme = Resources.Load<AudioClip>("Audio/Music/MorningOnTheFarm");
        if (mainTheme == null)
        {
            throw new InvalidOperationException("Missing background music resource: Audio/Music/MorningOnTheFarm");
        }
        musicAudioSource = CreateLoopingAudioSource(
            world.gameObject,
            mainTheme,
            false,
            musicVolume,
            0f,
            0f);

        GameObject crowdObject = new GameObject("Town crowd ambience");
        crowdObject.transform.SetParent(world, false);
        crowdObject.transform.localPosition = new Vector3(22f, 1.5f, 82f);
        CreateLoopingAudioSource(
            crowdObject,
            CreateCrowdChatterClip(),
            true,
            0.32f,
            8f,
            90f);

        engineAudioSource = CreateLoopingAudioSource(
            vehicle.gameObject,
            CreateEngineLoopClip(),
            true,
            0f,
            5f,
            42f);
        engineAudioSource.Stop();

        sfxAudioSource = world.gameObject.AddComponent<AudioSource>();
        sfxAudioSource.playOnAwake = false;
        sfxAudioSource.spatialBlend = 0f;
        sfxAudioSource.volume = 1f;

        eventMusicSource = world.gameObject.AddComponent<AudioSource>();
        eventMusicSource.playOnAwake = false;
        eventMusicSource.loop = true;
        eventMusicSource.spatialBlend = 0f;
        eventMusicSource.volume = 0f;

        eventSfxSource = world.gameObject.AddComponent<AudioSource>();
        eventSfxSource.playOnAwake = false;
        eventSfxSource.loop = true;
        eventSfxSource.spatialBlend = 0f;
        eventSfxSource.volume = 0f;

        sfxClips["click"] = CreateSfxTone("UI click", 940f, 620f, 0.07f, 0.35f, 0.05f, 0f);
        sfxClips["collect"] = CreateSfxTone("Pickup pop", 620f, 1010f, 0.16f, 0.42f, 0.02f, 0f);
        sfxClips["sow"] = CreateSfxTone("Seed into soil", 190f, 75f, 0.2f, 0.5f, 0.55f, 0f);
        sfxClips["water"] = CreateSfxTone("Water splash", 760f, 330f, 0.2f, 0.24f, 0.9f, 0f);
        sfxClips["harvest"] = CreateSfxTone("Harvest chime", 523f, 1046f, 0.42f, 0.4f, 0f, 0f);
        sfxClips["warning"] = CreateSfxTone("Weather warning", 130f, 310f, 0.75f, 0.46f, 0.1f, 5f);
        sfxClips["eventStart"] = CreateSfxTone("Event stinger", 98f, 245f, 0.9f, 0.55f, 0.26f, 2f);
        sfxClips["goodEnd"] = CreateSfxTone("Good event end", 659f, 1318f, 0.55f, 0.42f, 0f, 0f);
        sfxClips["badEnd"] = CreateSfxTone("Bad event end", 245f, 78f, 0.8f, 0.5f, 0.28f, 0f);
        sfxClips["win"] = CreateSfxTone("Harvest win", 523f, 1568f, 0.7f, 0.48f, 0f, 3f);
        sfxClips["lose"] = CreateSfxTone("Crop lost", 330f, 70f, 0.9f, 0.52f, 0.15f, 1f);
        sfxClips["secret"] = CreateSfxTone("Secret breeze", 1400f, 2200f, 0.45f, 0.22f, 0f, 6f);
        sfxClips["chief"] = CreateSfxTone("Chief grumble", 135f, 92f, 0.34f, 0.42f, 0.35f, 16f);
        sfxClips["talk"] = CreateSfxTone("Wife voice", 330f, 290f, 0.16f, 0.25f, 0.05f, 5f);
        sfxClips["repair"] = CreateSfxTone("Pump repair", 160f, 620f, 0.45f, 0.42f, 0.35f, 0f);
        sfxClips["goat"] = CreateGoatBleatClip();
    }

    private static AudioClip CreateSfxTone(string name, float startFrequency, float endFrequency, float duration, float amplitude, float noiseAmount, float vibratoRate)
    {
        const int sampleRate = 22050;
        int count = Mathf.Max(1, (int)(duration * sampleRate));
        float[] samples = new float[count];
        uint noiseState = (uint)(name.Length * 2654435761u + 17u);
        float phase = 0f;
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)sampleRate;
            float progress = t / duration;
            float frequency = Mathf.Lerp(startFrequency, endFrequency, progress);
            if (vibratoRate > 0f) frequency *= 1f + Mathf.Sin(t * Mathf.PI * 2f * vibratoRate) * 0.07f;
            phase += frequency / sampleRate;
            float wave = Mathf.Sin(phase * Mathf.PI * 2f) + Mathf.Sin(phase * Mathf.PI * 4f) * 0.18f;
            float envelope = Mathf.Clamp01(t / 0.012f) * Mathf.Exp(-3.2f * progress) * (1f - progress * 0.35f);
            float noise = NextNoise(ref noiseState) * noiseAmount * Mathf.Exp(-5f * progress);
            samples[i] = (wave * 0.72f + noise) * envelope * amplitude;
        }
        return CreateProceduralClip(name, samples, sampleRate);
    }

    private static AudioClip CreateGoatBleatClip()
    {
        const int sampleRate = 22050;
        const float duration = 0.75f;
        int count = (int)(duration * sampleRate);
        float[] samples = new float[count];
        uint noiseState = 991u;
        float phase = 0f;
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)sampleRate;
            float progress = t / duration;
            float frequency = 310f - progress * 80f + Mathf.Sin(t * 2f * Mathf.PI * 26f) * 38f;
            phase += frequency / sampleRate;
            float wave = Mathf.Sin(phase * Mathf.PI * 2f) + Mathf.Sin(phase * Mathf.PI * 4f) * 0.45f + Mathf.Sin(phase * Mathf.PI * 6f) * 0.2f;
            float envelope = Mathf.Sin(Mathf.Clamp01(progress) * Mathf.PI) * (1f - progress * 0.15f);
            samples[i] = (wave * 0.62f + NextNoise(ref noiseState) * 0.16f) * envelope * 0.62f;
        }
        return CreateProceduralClip("Goat bleat", samples, sampleRate);
    }

    private static void AddEventTone(float[] samples, int sampleRate, float start, float frequency, float duration, float amplitude, float brightness = 1f)
    {
        int first = Mathf.Max(0, (int)(start * sampleRate));
        int count = Mathf.Min(samples.Length - first, (int)(duration * sampleRate));
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)sampleRate;
            float envelope = Mathf.Clamp01(t / 0.015f) * Mathf.Exp(-3.4f * t / duration);
            float w = 2f * Mathf.PI * frequency * t;
            float wave = Mathf.Sin(w)
                + Mathf.Sin(w * 2f) * 0.32f * brightness * Mathf.Exp(-3f * t)
                + Mathf.Sin(w * 3f) * 0.12f * brightness * Mathf.Exp(-6f * t);
            samples[first + i] += wave * envelope * amplitude;
        }
    }

    private static void AddEventDrone(float[] samples, int sampleRate, float frequency, float amplitude, float wobble)
    {
        for (int i = 0; i < samples.Length; i++)
        {
            float t = i / (float)sampleRate;
            float fade = Mathf.Min(1f, t / 0.8f) * Mathf.Min(1f, (samples.Length / (float)sampleRate - t) / 0.8f);
            float wave = Mathf.Sin(2f * Mathf.PI * frequency * t + Mathf.Sin(t * wobble) * 0.25f)
                + Mathf.Sin(2f * Mathf.PI * frequency * 2f * t) * 0.2f;
            samples[i] += wave * 0.2f * amplitude * Mathf.Max(0f, fade);
        }
    }

    private static AudioClip CreateEventMusicClip(WeatherEvent weatherEvent)
    {
        const int sampleRate = 22050;
        float duration = 8f;
        uint noiseState = (uint)((int)weatherEvent * 7919 + 12345);
        float[] samples = new float[(int)(duration * sampleRate)];
        if (weatherEvent == WeatherEvent.Heatwave || weatherEvent == WeatherEvent.Sandstorm)
        {
            duration = 8f;
            samples = new float[(int)(duration * sampleRate)];
            AddEventDrone(samples, sampleRate, weatherEvent == WeatherEvent.Heatwave ? 65.4f : 49f, 0.8f, 3.2f);
            float[] phrase = { 146.8f, 174.6f, 196f, 220f, 196f, 174.6f, 155.6f, 130.8f };
            for (int step = 0; step < 16; step++)
            {
                AddDrumHit(samples, sampleRate, step * 0.5f, step % 4 == 0 ? 58f : 42f, 0.58f, 8f, 0.3f, ref noiseState);
                AddEventTone(samples, sampleRate, step * 0.5f, phrase[step % phrase.Length] * (step % 2 == 0 ? 1f : 1.5f), 0.5f, 0.28f, 1.4f);
            }
        }
        else if (weatherEvent == WeatherEvent.Rain)
        {
            duration = 10f;
            samples = new float[(int)(duration * sampleRate)];
            float[] notes = { 261.6f, 329.6f, 392f, 523.3f, 440f, 392f, 523.3f, 659.3f, 587.3f, 523.3f };
            for (int i = 0; i < 20; i++) AddEventTone(samples, sampleRate, i * 0.5f, notes[i % notes.Length], 1.1f, 0.28f, 0.6f);
            for (int i = 0; i < 200; i++)
            {
                int at = UnityEngine.Random.Range(0, samples.Length);
                samples[at] += NextNoise(ref noiseState) * 0.09f;
            }
        }
        else if (weatherEvent == WeatherEvent.MorningDew)
        {
            duration = 10f;
            samples = new float[(int)(duration * sampleRate)];
            float[] notes = { 523.3f, 659.3f, 784f, 1046.5f, 880f, 784f, 659.3f, 880f, 1046.5f, 1318.5f };
            for (int i = 0; i < 20; i++) AddEventTone(samples, sampleRate, i * 0.5f, notes[i % notes.Length], 1.4f, 0.26f, 0.35f);
        }
        else if (weatherEvent == WeatherEvent.Goat)
        {
            duration = 8f;
            samples = new float[(int)(duration * sampleRate)];
            float[] notes = { 130.8f, 196f, 130.8f, 196f, 146.8f, 220f, 116.5f, 174.6f };
            for (int step = 0; step < 20; step++)
            {
                AddEventTone(samples, sampleRate, step * 0.4f, notes[step % notes.Length], 0.34f, 0.45f, 1.3f);
                AddEventTone(samples, sampleRate, step * 0.4f + 0.2f, notes[step % notes.Length] * 2f, 0.18f, 0.16f, 0.7f);
                if (step % 2 == 0) AddDrumHit(samples, sampleRate, step * 0.4f, 80f, 0.3f, 14f, 0.08f, ref noiseState);
            }
        }
        else if (weatherEvent == WeatherEvent.PumpBroke)
        {
            duration = 9f;
            samples = new float[(int)(duration * sampleRate)];
            AddEventDrone(samples, sampleRate, 43.6f, 1f, 1.2f);
            for (int step = 0; step < 9; step++)
            {
                AddEventTone(samples, sampleRate, step * 1f, 220f - step * 5f, 0.28f, 0.36f, 2.2f);
                AddEventTone(samples, sampleRate, step * 1f + 0.06f, 170f, 0.55f, 0.16f, 0.2f);
                AddDrumHit(samples, sampleRate, step * 1f + 0.9f, 36f, 0.4f, 9f, 0.15f, ref noiseState);
            }
        }
        else if (weatherEvent == WeatherEvent.SaltyWater)
        {
            duration = 10f;
            samples = new float[(int)(duration * sampleRate)];
            AddEventDrone(samples, sampleRate, 73.4f, 0.45f, 4.5f);
            float[] notes = { 196f, 233.1f, 277.2f, 311.1f, 277.2f, 233.1f, 207.7f, 185f, 196f, 277.2f };
            for (int i = 0; i < 20; i++) AddEventTone(samples, sampleRate, i * 0.5f, notes[i % notes.Length], 0.75f, 0.33f, 1.2f);
        }
        else
        {
            duration = 6f;
            samples = new float[(int)(duration * sampleRate)];
            AddEventDrone(samples, sampleRate, 65f, 0.5f, 2f);
        }

        float peak = 0.001f;
        for (int i = 0; i < samples.Length; i++) peak = Mathf.Max(peak, Mathf.Abs(samples[i]));
        float normalize = peak > 0.9f ? 0.9f / peak : 1f;
        for (int i = 0; i < samples.Length; i++) samples[i] *= normalize;
        return CreateProceduralClip("Event music " + weatherEvent, samples, sampleRate);
    }

    private static AudioClip CreateEventAmbientClip(WeatherEvent weatherEvent)
    {
        const int sampleRate = 22050;
        float duration = 4f;
        int count = (int)(duration * sampleRate);
        float[] samples = new float[count];
        uint state = (uint)((int)weatherEvent * 104729 + 31);
        float low = 0f;
        float smooth = weatherEvent == WeatherEvent.Sandstorm ? 0.22f : weatherEvent == WeatherEvent.Rain ? 0.11f : 0.035f;
        for (int i = 0; i < count; i++)
        {
            float noise = NextNoise(ref state);
            low += (noise - low) * smooth;
            float value = low;
            if (weatherEvent == WeatherEvent.Rain) value = low * 1.8f + noise * 0.035f;
            else if (weatherEvent == WeatherEvent.Sandstorm) value = low * 0.9f + noise * 0.12f;
            else if (weatherEvent == WeatherEvent.Heatwave) value = low * 1.5f;
            else if (weatherEvent == WeatherEvent.MorningDew) value = low * 0.45f + Mathf.Sin(i / (float)sampleRate * 2f * Mathf.PI * 880f) * 0.012f;
            else if (weatherEvent == WeatherEvent.Goat) value = low * 0.3f;
            else if (weatherEvent == WeatherEvent.PumpBroke) value = Mathf.Sin(i / (float)sampleRate * 2f * Mathf.PI * 50f) * 0.035f + low * 0.2f;
            else if (weatherEvent == WeatherEvent.SaltyWater) value = low * 0.7f;
            float fade = Mathf.Min(1f, i / (float)(sampleRate * 0.3f)) * Mathf.Min(1f, (count - i) / (float)(sampleRate * 0.3f));
            samples[i] = value * fade;
        }
        return CreateProceduralClip("Event ambience " + weatherEvent, samples, sampleRate);
    }

    private static AudioSource CreateLoopingAudioSource(
        GameObject owner,
        AudioClip clip,
        bool spatial,
        float volume,
        float minDistance,
        float maxDistance)
    {
        AudioSource source = owner.AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = spatial ? 1f : 0f;
        source.dopplerLevel = 0f;
        source.volume = volume;
        source.minDistance = minDistance;
        source.maxDistance = maxDistance;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.Play();
        return source;
    }

    private static void AddPluckedNote(float[] samples, int sampleRate, float startTime, float frequency, float amplitude, float decay, float brightness)
    {
        int start = (int)(startTime * sampleRate);
        int length = (int)(1.9f * sampleRate);
        for (int i = 0; i < length && start + i < samples.Length; i++)
        {
            float t = i / (float)sampleRate;
            float attack = Mathf.Clamp01(t / 0.008f);
            float env = Mathf.Exp(-decay * t) * attack;
            float w = 2f * Mathf.PI * frequency * t;
            float tone = Mathf.Sin(w)
                + Mathf.Sin(w * 2f) * 0.34f * brightness * Mathf.Exp(-4f * t)
                + Mathf.Sin(w * 3f) * 0.16f * brightness * Mathf.Exp(-7f * t)
                + Mathf.Sin(w * 4f) * 0.07f * brightness * Mathf.Exp(-10f * t);
            samples[start + i] += tone * env * amplitude;
        }
    }

    private static void AddDrumHit(float[] samples, int sampleRate, float startTime, float frequency, float amplitude, float decay, float noiseAmount, ref uint noiseState)
    {
        int start = (int)(startTime * sampleRate);
        int length = (int)(0.4f * sampleRate);
        for (int i = 0; i < length && start + i < samples.Length; i++)
        {
            float t = i / (float)sampleRate;
            float env = Mathf.Exp(-decay * t);
            float body = Mathf.Sin(2f * Mathf.PI * (frequency + frequency * 0.45f * Mathf.Exp(-28f * t)) * t);
            float noise = NextNoise(ref noiseState) * noiseAmount * Mathf.Exp(-55f * t);
            samples[start + i] += (body + noise) * env * amplitude;
        }
    }

    private static AudioClip CreateAmbientMusicClip()
    {
        const int sampleRate = 22050;
        const float beat = 0.52f;
        const int bars = 8;
        const int beatsPerBar = 4;
        float duration = bars * beatsPerBar * beat;
        float[] bassRoots = { 73.42f, 58.27f, 87.31f, 65.41f, 73.42f, 58.27f, 49.00f, 55.00f };
        float[][] chords =
        {
            new[] { 146.83f, 174.61f, 220.00f },
            new[] { 116.54f, 146.83f, 174.61f },
            new[] { 174.61f, 220.00f, 261.63f },
            new[] { 130.81f, 164.81f, 196.00f },
            new[] { 146.83f, 174.61f, 220.00f },
            new[] { 116.54f, 146.83f, 174.61f },
            new[] { 98.00f, 116.54f, 146.83f },
            new[] { 110.00f, 138.59f, 164.81f }
        };
        float[] melody =
        {
            293.66f, 0f, 349.23f, 440.00f, 0f, 349.23f, 329.63f, 293.66f,
            349.23f, 0f, 293.66f, 0f, 349.23f, 392.00f, 0f, 349.23f,
            440.00f, 0f, 523.25f, 440.00f, 0f, 392.00f, 349.23f, 0f,
            392.00f, 0f, 329.63f, 392.00f, 0f, 440.00f, 392.00f, 0f,
            293.66f, 0f, 349.23f, 440.00f, 0f, 587.33f, 523.25f, 440.00f,
            466.16f, 0f, 440.00f, 349.23f, 0f, 392.00f, 349.23f, 0f,
            392.00f, 0f, 466.16f, 392.00f, 0f, 349.23f, 329.63f, 293.66f,
            329.63f, 0f, 277.18f, 329.63f, 0f, 440.00f, 0f, 0f
        };
        const float eighth = 0.26f;

        float[] samples = new float[sampleRate * (int)duration];
        uint noiseState = 0x9e3779b9u;

        for (int bar = 0; bar < bars; bar++)
        {
            float barStart = bar * beatsPerBar * beat;
            float[] chord = chords[bar];
            for (int step = 0; step < 8; step++)
            {
                float time = barStart + step * eighth;
                float note = chord[step % 3 == 0 ? 0 : step % 3 == 1 ? 1 : 2] * 2f;
                AddPluckedNote(samples, sampleRate, time, note, 0.07f, 5.5f, 0.55f);
            }

            AddPluckedNote(samples, sampleRate, barStart, bassRoots[bar], 0.27f, 3.2f, 0.12f);
            AddPluckedNote(samples, sampleRate, barStart + 2f * beat, bassRoots[bar], 0.21f, 3.2f, 0.12f);

            for (int beatIndex = 0; beatIndex < beatsPerBar; beatIndex++)
            {
                float time = barStart + beatIndex * beat;
                if (beatIndex == 0 || beatIndex == 2)
                {
                    AddDrumHit(samples, sampleRate, time, 60f, 0.2f, 9f, 0.06f, ref noiseState);
                }
                else
                {
                    AddDrumHit(samples, sampleRate, time, 190f, 0.08f, 26f, 0.16f, ref noiseState);
                }
            }
        }

        for (int bar = 0; bar < bars; bar++)
        {
            float barStart = bar * beatsPerBar * beat;
            float[] chord = chords[bar];
            int barSamples = (int)((beatsPerBar * beat) * sampleRate);
            int start = (int)(barStart * sampleRate);
            for (int i = 0; i < barSamples && start + i < samples.Length; i++)
            {
                float local = i / (float)sampleRate;
                float t = barStart + local;
                float envelope = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(local / 0.5f))
                    * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((barSamples / (float)sampleRate - local) / 0.5f));
                float pad = Mathf.Sin(2f * Mathf.PI * chord[0] * 0.5f * t) * 0.5f
                    + Mathf.Sin(2f * Mathf.PI * chord[1] * 0.5f * t) * 0.32f
                    + Mathf.Sin(2f * Mathf.PI * chord[2] * 0.5f * t) * 0.24f;
                samples[start + i] += pad * envelope * 0.13f;
            }
        }

        for (int noteIndex = 0; noteIndex < melody.Length; noteIndex++)
        {
            float frequency = melody[noteIndex];
            if (frequency <= 0f)
            {
                continue;
            }

            AddPluckedNote(samples, sampleRate, noteIndex * eighth, frequency, 0.22f, 3.2f, 0.85f);
            AddPluckedNote(samples, sampleRate, noteIndex * eighth, frequency * 2f, 0.045f, 5f, 0.45f);
        }

        int fadeSamples = (int)(0.06f * sampleRate);
        for (int i = 0; i < samples.Length; i++)
        {
            float edgeFade = 1f;
            if (i < fadeSamples)
            {
                edgeFade = i / (float)fadeSamples;
            }
            else if (i > samples.Length - fadeSamples)
            {
                edgeFade = (samples.Length - i) / (float)fadeSamples;
            }

            samples[i] = Mathf.Clamp(samples[i] * edgeFade * 0.86f, -1f, 1f);
        }

        return CreateProceduralClip("Desert village melody", samples, sampleRate);
    }

    private static AudioClip CreateCrowdChatterClip()
    {
        const int sampleRate = 22050;
        const float duration = 8f;
        float[] voicePitches = { 112f, 148f, 178f, 124f, 202f };
        float[] syllableRates = { 1.23f, 1.61f, 1.42f, 1.87f, 1.34f };
        float[] voiceOffsets = { 0.1f, 0.63f, 0.34f, 0.82f, 0.48f };
        float[] samples = new float[sampleRate * (int)duration];
        uint randomState = 0x5eed1234u;
        float lowNoise = 0f;
        for (int i = 0; i < samples.Length; i++)
        {
            float time = i / (float)sampleRate;
            float noise = NextNoise(ref randomState);
            lowNoise += (noise - lowNoise) * 0.035f;
            float murmur = lowNoise * 0.12f + noise * 0.025f;
            for (int voice = 0; voice < voicePitches.Length; voice++)
            {
                float syllablePhase = (time * syllableRates[voice] + voiceOffsets[voice]) % 1f;
                float syllable = Mathf.Sin(Mathf.PI * syllablePhase);
                syllable *= syllable;
                float vibrato = Mathf.Sin(2f * Mathf.PI * (1.7f + voice * 0.13f) * time + voiceOffsets[voice]) * 2.5f;
                float pitch = voicePitches[voice] + vibrato;
                float voiceSound = Mathf.Sin(2f * Mathf.PI * pitch * time)
                    + Mathf.Sin(2f * Mathf.PI * pitch * 2.1f * time) * 0.28f
                    + Mathf.Sin(2f * Mathf.PI * pitch * 3.4f * time) * 0.12f;
                murmur += syllable * (voiceSound * 0.035f + lowNoise * 0.09f);
            }

            float edgeFade = Mathf.Clamp01(time / 0.2f) * Mathf.Clamp01((duration - time) / 0.2f);
            samples[i] = Mathf.Clamp(murmur * edgeFade, -1f, 1f);
        }

        return CreateProceduralClip("Distant town conversations", samples, sampleRate);
    }

    private static AudioClip CreateEngineLoopClip()
    {
        const int sampleRate = 22050;
        const float duration = 1f;
        float[] samples = new float[sampleRate * (int)duration];
        for (int i = 0; i < samples.Length; i++)
        {
            float time = i / (float)sampleRate;
            float phase = 2f * Mathf.PI * 58f * time;
            float ignition = 1f + Mathf.Sin(2f * Mathf.PI * 3f * time) * 0.08f;
            samples[i] = (Mathf.Sin(phase) * 0.48f
                + Mathf.Sin(phase * 2f + 0.12f) * 0.24f
                + Mathf.Sin(phase * 3f + 0.25f) * 0.12f) * ignition;
        }

        return CreateProceduralClip("Low, steady SUV engine", samples, sampleRate);
    }

    private static float NextNoise(ref uint state)
    {
        state ^= state << 13;
        state ^= state >> 17;
        state ^= state << 5;
        return (state & 0x7fffffffu) / (float)0x7fffffffu * 2f - 1f;
    }

    private static AudioClip CreateProceduralClip(string name, float[] samples, int sampleRate)
    {
        AudioClip clip = AudioClip.Create(name, samples.Length, 1, sampleRate, false);
        if (!clip.SetData(samples, 0))
        {
            throw new InvalidOperationException($"Could not create the '{name}' audio loop.");
        }

        return clip;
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
        camera.clearFlags = CameraClearFlags.Skybox;
        camera.backgroundColor = new Color(0.26f, 0.3f, 0.38f);
        cameraObject.AddComponent<JourneyColorGrade>();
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
        float terrainHeight = Mathf.Lerp(rawHeight, homeHeight, homePad);
        float souqDistance = Mathf.Max(
            Mathf.Abs(x - SouqCenterX) / 11f,
            Mathf.Abs(z - SouqCenterZ) / 22.5f);
        float souqFlatten = 1f - Mathf.SmoothStep(0.95f, 1.12f, souqDistance);
        float souqHeight = GetRawTerrainHeight(SouqCenterX, SouqCenterZ);
        return Mathf.Lerp(terrainHeight, souqHeight, souqFlatten);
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

    private static GameObject CreateDecorationBox(string name, Transform parent, Material material, Vector3 position, Vector3 scale)
    {
        GameObject decoration = CreateBox(name, parent, material, position, scale);
        Collider collider = decoration.GetComponent<Collider>();
        if (collider != null)
        {
            collider.enabled = false;
        }

        return decoration;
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
        if (parent.name != "Traveler SUV")
        {
            box.AddComponent<MeshCollider>().sharedMesh = GetRoundedBoxMesh();
        }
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

    private static Mesh GetOrganicSphereMesh()
    {
        if (organicSphereMesh != null)
        {
            return organicSphereMesh;
        }

        const int longitude = 28;
        const int latitude = 18;
        List<Vector3> vertices = new List<Vector3>();
        List<Vector3> normals = new List<Vector3>();
        List<Vector2> uvs = new List<Vector2>();
        List<int> triangles = new List<int>();
        for (int ring = 0; ring <= latitude; ring++)
        {
            float theta = Mathf.PI * ring / latitude;
            float y = Mathf.Cos(theta) * 0.5f;
            float radius = Mathf.Sin(theta) * 0.5f;
            for (int segment = 0; segment <= longitude; segment++)
            {
                float phi = Mathf.PI * 2f * segment / longitude;
                Vector3 point = new Vector3(Mathf.Cos(phi) * radius, y, Mathf.Sin(phi) * radius);
                vertices.Add(point);
                normals.Add(point.normalized);
                uvs.Add(new Vector2(segment / (float)longitude, 1f - ring / (float)latitude));
            }
        }
        int stride = longitude + 1;
        for (int ring = 0; ring < latitude; ring++)
        {
            for (int segment = 0; segment < longitude; segment++)
            {
                int a = ring * stride + segment;
                int b = a + stride;
                triangles.Add(a);
                triangles.Add(a + 1);
                triangles.Add(b);
                triangles.Add(a + 1);
                triangles.Add(b + 1);
                triangles.Add(b);
            }
        }
        organicSphereMesh = new Mesh { name = "High resolution organic sphere" };
        organicSphereMesh.SetVertices(vertices);
        organicSphereMesh.SetNormals(normals);
        organicSphereMesh.SetUVs(0, uvs);
        organicSphereMesh.SetTriangles(triangles, 0);
        organicSphereMesh.RecalculateBounds();
        return organicSphereMesh;
    }

    private static Mesh GetOrganicCapsuleMesh()
    {
        if (organicCapsuleMesh != null)
        {
            return organicCapsuleMesh;
        }

        const int longitude = 24;
        const int rings = 28;
        List<Vector3> vertices = new List<Vector3>();
        List<Vector3> normals = new List<Vector3>();
        List<Vector2> uvs = new List<Vector2>();
        List<int> triangles = new List<int>();
        for (int ring = 0; ring <= rings; ring++)
        {
            float t = ring / (float)rings;
            float y = 1f - 2f * t;
            float cap = Mathf.Abs(y) - 0.5f;
            float radius = cap > 0f ? Mathf.Sqrt(Mathf.Max(0f, 0.25f - cap * cap)) : 0.5f;
            for (int segment = 0; segment <= longitude; segment++)
            {
                float phi = Mathf.PI * 2f * segment / longitude;
                float cx = Mathf.Cos(phi);
                float cz = Mathf.Sin(phi);
                vertices.Add(new Vector3(cx * radius, y, cz * radius));
                Vector3 normal = new Vector3(cx * radius, cap > 0f ? Mathf.Sign(y) * cap : 0f, cz * radius);
                normals.Add(normal.sqrMagnitude > 0.00001f ? normal.normalized : new Vector3(0f, Mathf.Sign(y), 0f));
                uvs.Add(new Vector2(segment / (float)longitude, 1f - t));
            }
        }
        int stride = longitude + 1;
        for (int ring = 0; ring < rings; ring++)
        {
            for (int segment = 0; segment < longitude; segment++)
            {
                int a = ring * stride + segment;
                int b = a + stride;
                triangles.Add(a);
                triangles.Add(a + 1);
                triangles.Add(b);
                triangles.Add(a + 1);
                triangles.Add(b + 1);
                triangles.Add(b);
            }
        }
        organicCapsuleMesh = new Mesh { name = "High resolution organic capsule" };
        organicCapsuleMesh.SetVertices(vertices);
        organicCapsuleMesh.SetNormals(normals);
        organicCapsuleMesh.SetUVs(0, uvs);
        organicCapsuleMesh.SetTriangles(triangles, 0);
        organicCapsuleMesh.RecalculateBounds();
        return organicCapsuleMesh;
    }

    private static Transform CreateOrganicShape(
        string name,
        Transform parent,
        Material material,
        PrimitiveType type,
        Vector3 position,
        Vector3 scale,
        Vector3 rotation = default)
    {
        GameObject shape;
        if (type == PrimitiveType.Cube || type == PrimitiveType.Cylinder)
        {
            shape = GameObject.CreatePrimitive(type);
            shape.name = name;
            Collider collider = shape.GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = false;
            }
            shape.GetComponent<MeshRenderer>().sharedMaterial = material;
        }
        else
        {
            shape = new GameObject(name);
            shape.AddComponent<MeshFilter>().sharedMesh = type == PrimitiveType.Capsule
                ? GetOrganicCapsuleMesh()
                : GetOrganicSphereMesh();
            shape.AddComponent<MeshRenderer>().sharedMaterial = material;
        }
        shape.transform.SetParent(parent, false);
        shape.transform.localPosition = position;
        shape.transform.localScale = scale;
        shape.transform.localRotation = Quaternion.Euler(rotation);
        return shape.transform;
    }

    private static void DisableRenderers(Transform root)
    {
        foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
        {
            renderer.enabled = false;
        }
    }

    private static Transform CreateImportedHuman(Transform parent, string resourceName, float worldHeight, float yaw)
    {
        GameObject prefab = Resources.Load<GameObject>("Characters/" + resourceName);
        if (prefab == null)
        {
            return null;
        }

        GameObject instance = UnityEngine.Object.Instantiate(prefab);
        instance.name = "Realistic person " + resourceName;
        instance.transform.position = Vector3.zero;
        instance.transform.rotation = Quaternion.identity;
        instance.transform.localScale = Vector3.one;
        foreach (Collider collider in instance.GetComponentsInChildren<Collider>(true))
        {
            collider.enabled = false;
        }

        Renderer[] renderers = instance.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
        {
            UnityEngine.Object.Destroy(instance);
            return null;
        }

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }

        float parentScale = Mathf.Max(0.001f, parent.lossyScale.y);
        float scale = worldHeight / Mathf.Max(0.001f, bounds.size.y * parentScale);
        instance.transform.SetParent(parent, false);
        instance.transform.localScale = Vector3.one * scale;
        instance.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        instance.transform.localPosition = new Vector3(0f, -bounds.min.y * scale, 0f);
        ForceOpaqueMaterials(renderers);
        return instance.transform;
    }

    private static void ForceOpaqueMaterials(Renderer[] renderers)
    {
        Shader standard = Shader.Find("Standard");
        foreach (Renderer renderer in renderers)
        {
            if (renderer == null) continue;
            Material[] materials = renderer.materials;
            for (int i = 0; i < materials.Length; i++)
            {
                Material source = materials[i];
                if (source == null) continue;
                bool transparent = source.renderQueue >= 3000
                    || source.GetTag("RenderType", false) == "Transparent"
                    || (source.shader != null && source.shader.name.ToLowerInvariant().Contains("transparent"));
                if (!transparent && source.shader != null && source.shader.name.Contains("Standard")) continue;
                if (standard == null) continue;
                Material opaque = new Material(standard) { name = source.name + " (opaque)" };
                if (source.HasProperty("_MainTex")) opaque.mainTexture = source.mainTexture;
                if (source.HasProperty("_BumpMap") && source.GetTexture("_BumpMap") != null)
                {
                    opaque.SetTexture("_BumpMap", source.GetTexture("_BumpMap"));
                    opaque.SetFloat("_BumpScale", 0.8f);
                    opaque.EnableKeyword("_NORMALMAP");
                }
                Color tint = source.HasProperty("_Color") ? source.color : Color.white;
                tint.a = 1f;
                opaque.color = tint;
                opaque.SetFloat("_Metallic", 0f);
                opaque.SetFloat("_Glossiness", 0.26f);
                materials[i] = opaque;
            }
            renderer.materials = materials;
        }
    }

    private static void AttachImportedVillagerVisual(VillagerRig villager, string resourceName, float worldHeight, float yaw = 0f)
    {
        if (villager == null || villager.Root == null) return;
        Transform importedModel = CreateImportedHuman(villager.Root, resourceName, worldHeight, yaw);
        if (importedModel == null)
        {
            foreach (Renderer renderer in villager.Root.GetComponentsInChildren<Renderer>(true))
            {
                if (renderer != null) renderer.enabled = true;
            }
            Debug.LogWarning("Could not load character model Characters/" + resourceName + "; keeping the stylized fallback.");
            return;
        }

        villager.ImportedModel = importedModel;
        villager.ImportedBaseLocalPosition = importedModel.localPosition;
        villager.ImportedLeftArm = FindSkeletonBone(importedModel, "leftarm", "leftupperarm", "leftshoulder");
        villager.ImportedRightArm = FindSkeletonBone(importedModel, "rightarm", "rightupperarm", "rightshoulder");
        villager.ImportedLeftLeg = FindSkeletonBone(importedModel, "leftupleg", "leftthigh", "leftleg");
        villager.ImportedRightLeg = FindSkeletonBone(importedModel, "rightupleg", "rightthigh", "rightleg");
        if (villager.ImportedLeftArm != null) villager.ImportedLeftArmRest = villager.ImportedLeftArm.localRotation;
        if (villager.ImportedRightArm != null) villager.ImportedRightArmRest = villager.ImportedRightArm.localRotation;
        if (villager.ImportedLeftLeg != null) villager.ImportedLeftLegRest = villager.ImportedLeftLeg.localRotation;
        if (villager.ImportedRightLeg != null) villager.ImportedRightLegRest = villager.ImportedRightLeg.localRotation;

        foreach (Renderer renderer in villager.Root.GetComponentsInChildren<Renderer>(true))
        {
            if (renderer != null
                && renderer.transform != importedModel
                && !renderer.transform.IsChildOf(importedModel))
            {
                renderer.enabled = false;
            }
        }
    }

    private static Transform FindSkeletonBone(Transform root, params string[] candidates)
    {
        Transform[] all = root.GetComponentsInChildren<Transform>(true);
        foreach (string candidate in candidates)
        {
            foreach (Transform bone in all)
            {
                string normalized = bone.name.ToLowerInvariant()
                    .Replace("mixamorig", string.Empty)
                    .Replace(":", string.Empty)
                    .Replace("_", string.Empty)
                    .Replace(" ", string.Empty)
                    .Replace(".", string.Empty);
                if (normalized == candidate)
                {
                    return bone;
                }
            }
        }
        return null;
    }

    private void AddStyledTownsperson(
        Transform parent,
        string name,
        Vector3 position,
        float yaw,
        Material robe,
        Material headCover,
        bool wearsHijab,
        float phase,
        Material skin,
        Material eyes,
        Material eyeWhite,
        Material cheeks)
    {
        VillagerRig villager = CreateVillager(
            parent, name, position, robe, headCover, skin, eyes, eyeWhite, cheeks,
            wearsHijab, false, true, phase, 0.9f);
        villager.Root.localRotation = Quaternion.Euler(0f, yaw, 0f);
        villagers.Add(villager);
    }

    private static GameObject CreatePrimitive(string name, PrimitiveType type, Transform parent, Material material)
    {
        GameObject instance = GameObject.CreatePrimitive(type);
        instance.name = name;
        instance.transform.SetParent(parent, false);
        Collider collider = instance.GetComponent<Collider>();
        if (collider != null)
        {
            collider.enabled = !IsPassThroughPlantName(name);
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

    private static void TuneMaterial(string resourceName, float metallic, float smoothness, float bumpScale = -1f)
    {
        Material material = Resources.Load<Material>($"Materials/{resourceName}");
        if (material == null) return;
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", smoothness);
        if (bumpScale >= 0f && material.HasProperty("_BumpScale")) material.SetFloat("_BumpScale", bumpScale);
    }

    private static void ApplyPhotoTexture(string materialName, string albedoFile, string normalFile, float tiling, float bumpScale)
    {
        Material material = Resources.Load<Material>($"Materials/{materialName}");
        if (material == null) return;
        if (materialName == "Sand" || materialName == "LitSand")
        {
            material.color = new Color(0.9f, 0.77f, 0.6f);
        }
        Texture2D albedo = Resources.Load<Texture2D>($"Textures/{albedoFile}");
        if (albedo != null)
        {
            material.mainTexture = albedo;
            material.mainTextureScale = new Vector2(tiling, tiling);
        }
        Texture2D normal = Resources.Load<Texture2D>($"Textures/{normalFile}");
        if (normal != null)
        {
            material.SetTexture("_BumpMap", normal);
            material.SetFloat("_BumpScale", bumpScale);
            material.EnableKeyword("_NORMALMAP");
        }
    }

    private static void ApplyRealisticMaterials()
    {
        ApplyPhotoTexture("Sand", "DesertSandDiff", "DesertSandNorm", 1f, 1.05f);
        ApplyPhotoTexture("LitSand", "DesertSandDiff", "DesertSandNorm", 1f, 1.05f);
        ApplyPhotoTexture("HouseWall", "StuccoWallDiff", "StuccoWallNorm", 2f, 0.85f);
        ApplyPhotoTexture("Road", "RoadAsphaltDiff", "RoadAsphaltNorm", 2f, 0.9f);
        TuneMaterial("Sand", 0f, 0.04f, 0.6f);
        TuneMaterial("LitSand", 0f, 0.1f, 0.6f);
        TuneMaterial("Road", 0f, 0.26f, 0.5f);
        TuneMaterial("RoadPaint", 0f, 0.2f);
        TuneMaterial("HouseWall", 0f, 0.07f, 0.6f);
        TuneMaterial("Roof", 0.02f, 0.12f, 0.5f);
        TuneMaterial("Dark", 0f, 0.18f);
        TuneMaterial("Glass", 0.1f, 0.93f);
        TuneMaterial("VehicleBody", 0.55f, 0.84f, 0.3f);
        TuneMaterial("WarmMetal", 0.75f, 0.6f);
        TuneMaterial("GalvanizedSteel", 0.7f, 0.45f);
        TuneMaterial("Tire", 0f, 0.16f, 0.8f);
        TuneMaterial("PalmTrunk", 0f, 0.12f, 0.6f);
        TuneMaterial("PalmLeaf", 0f, 0.16f);
        TuneMaterial("Rock", 0f, 0.12f, 0.7f);
        TuneMaterial("Skin", 0f, 0.34f, 0.25f);
        TuneMaterial("Hair", 0f, 0.3f, 0.4f);
        TuneMaterial("RobeCream", 0f, 0.08f);
        TuneMaterial("RobeTeal", 0f, 0.08f);
        TuneMaterial("RobeRust", 0f, 0.08f);
        TuneMaterial("RobeBlue", 0f, 0.08f);
        TuneMaterial("ScarfGold", 0f, 0.16f);
        TuneMaterial("CropSoil", 0f, 0.14f, 0.7f);
        TuneMaterial("VillageDirt", 0f, 0.06f, 0.6f);
        TuneMaterial("CropLeaf", 0f, 0.22f);
        TuneMaterial("CamelCoat", 0f, 0.1f);
        TuneMaterial("GoatCoat", 0f, 0.12f);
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

    private void OnDestroy()
    {
        DestroyIrrigationHoseMaterial();
    }

    private void DestroyIrrigationHoseMaterial()
    {
        if (irrigationHoseMaterial == null)
        {
            return;
        }

        if (Application.isPlaying)
        {
            Destroy(irrigationHoseMaterial);
        }
        else
        {
            DestroyImmediate(irrigationHoseMaterial);
        }

        irrigationHoseMaterial = null;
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

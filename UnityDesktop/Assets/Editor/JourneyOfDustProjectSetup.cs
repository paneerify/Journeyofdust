using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class JourneyOfDustProjectSetup
{
    private const string ScenePath = "Assets/Scenes/JourneyOfDust.unity";

    static JourneyOfDustProjectSetup()
    {
        EditorApplication.delayCall += EnsureStarterScene;
    }

    [MenuItem("Journey of Dust/Create or Reset Starter Scene")]
    public static void CreateStarterScene()
    {
        EnsureMaterialAssets();
        Directory.CreateDirectory(Path.Combine(Application.dataPath, "Scenes"));
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject root = new GameObject("Journey of Dust");
        root.AddComponent<JourneyOfDustScene>();
        if (!EditorSceneManager.SaveScene(scene, ScenePath))
        {
            throw new InvalidOperationException($"Could not save the starter scene at {ScenePath}.");
        }
        AssetDatabase.SaveAssets();

        EnsureStarterSceneIncluded();
        Debug.Log("Journey of Dust starter scene created. Press Play to explore and drive the SUV.");
    }

    [MenuItem("Journey of Dust/Validate Scene Generation")]
    public static void ValidateSceneGeneration()
    {
        EnsureStarterScene();
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject root = new GameObject("Journey of Dust validation");
        root.AddComponent<JourneyOfDustScene>().BuildScene();

        Renderer[] renderers = root.GetComponentsInChildren<Renderer>();
        Camera[] cameras = root.GetComponentsInChildren<Camera>();
        if (renderers.Length == 0 || cameras.Length != 1)
        {
            throw new InvalidOperationException("The generated scene is missing renderers or its camera.");
        }

        foreach (Renderer renderer in renderers)
        {
            if (renderer.sharedMaterial == null)
            {
                throw new InvalidOperationException($"Generated object '{renderer.name}' has no material.");
            }
        }

        int goatCount = 0;
        int villagerCount = 0;
        int fruitStallCount = 0;
        int fruitVendorCount = 0;
        int cropPlotCount = 0;
        int irrigationHoseCount = 0;
        int marketChildCount = 0;
        int souqShopperCount = 0;
        int hijabiWomenCount = 0;
        int villageHouseCount = 0;
        int bioTechTrayCount = 0;
        var expectedBioTechTrays = new HashSet<string>(StringComparer.Ordinal)
        {
            "Drip Irrigation bio-tech tray", "Mulch bio-tech tray", "Hydrogel bio-tech tray",
            "Shade Net bio-tech tray", "Bio Fertilizer bio-tech tray", "Fence bio-tech tray"
        };
        var actualBioTechTrays = new HashSet<string>(StringComparer.Ordinal);

        bool hasCamel = false;
        bool hasFuelStation = false;
        bool hasWashrooms = false;
        bool hasTwoStoreyHome = false;
        bool hasBalcony = false;
        bool hasPetCat = false;
        bool hasFamilyBedroom = false;
        bool hasFamilyPortrait = false;
        bool hasWife = false;
        bool hasControlledFarmer = false;
        bool hasLadiesWashroomDoor = false;
        bool hasGentsWashroomDoor = false;
        bool hasMasjid = false;
        bool hasMajlis = false;
        bool hasVillageWell = false;
        bool hasMasjidDoor = false;
        bool hasMajlisEntrance = false;
        bool hasWellBucket = false;
        int villageHouseDoorCount = 0;
        bool hasMaleHeadwear = false;
        bool hasFemaleHeadCover = false;
        bool hasBioTechSign = false;
        bool hasSeedsSign = false;
        foreach (Transform generated in root.GetComponentsInChildren<Transform>(true))
        {
            if (generated.name == "Irrigation hose")
            {
                irrigationHoseCount++;
            }

            if (generated.name == "Masjid double doors")
            {
                hasMasjidDoor = true;
            }
            else if (generated.name == "Majlis front entry curtain")
            {
                hasMajlisEntrance = true;
            }
            else if (generated.name == "Village well bucket")
            {
                hasWellBucket = true;
            }
            else if (generated.name == "West edge home front door"
                || generated.name == "East road home front door"
                || generated.name == "West market home front door"
                || generated.name == "South market home front door")
            {
                villageHouseDoorCount++;
            }
            else if (generated.name == "Village masjid")
            {
                hasMasjid = true;
            }
            else if (generated.name == "Village majlis")
            {
                hasMajlis = true;
            }
            else if (generated.name == "Village well")
            {
                hasVillageWell = true;
            }
            else if (generated.name.Contains("Omani kummah"))
            {
                hasMaleHeadwear = true;
            }
            else if (generated.name.Contains("hijab drape"))
            {
                hasFemaleHeadCover = true;
            }
            else if (generated.name == "West edge home"
                || generated.name == "East road home"
                || generated.name == "West market home"
                || generated.name == "South market home")
            {
                villageHouseCount++;
            }
            else if (generated.name.EndsWith(" bio-tech tray", StringComparison.Ordinal))
            {
                bioTechTrayCount++;
                actualBioTechTrays.Add(generated.name);
            }
            else if (generated.name == "Souq BIO TECH wall signboard")
            {
                hasBioTechSign = true;
            }
            else if (generated.name == "Souq SEEDS wall signboard")
            {
                hasSeedsSign = true;

            }
            else if (generated.name == "Cream village goat"
                || generated.name == "Chestnut village goat"
                || generated.name == "Little village goat")
            {
                goatCount++;
            }
            else if (generated.name == "Roaming Arabian camel")
            {
                hasCamel = true;
            }
            else if (generated.name == "West fruit stall" || generated.name == "East fruit stall")
            {
                fruitStallCount++;
            }
            else if (generated.name == "West vegetable plot" || generated.name == "East vegetable plot")
            {
                cropPlotCount++;
            }
            else if (generated.name == "Village fuel station")
            {
                hasFuelStation = true;
            }
            else if (generated.name == "Public washrooms")
            {
                hasWashrooms = true;
            }
            else if (generated.name == "Upper rear house wall")
            {
                hasTwoStoreyHome = true;
            }
            else if (generated.name == "Upper balcony floor")
            {
                hasBalcony = true;
            }
            else if (generated.name == "Family pet cat")
            {
                hasPetCat = true;
            }
            else if (generated.name == "Family bed frame")
            {
                hasFamilyBedroom = true;
            }
            else if (generated.name == "Family portrait frame")
            {
                hasFamilyPortrait = true;
            }
            else if (generated.name == "Player Farmer")
            {
                hasControlledFarmer = true;
                villagerCount++;
            }
            else if (generated.name == "Ladies washroom door")
            {
                hasLadiesWashroomDoor = true;
            }
            else if (generated.name == "Gents washroom door")
            {
                hasGentsWashroomDoor = true;
            }
            else if (generated.name == "Wife")
            {
                hasWife = true;
                villagerCount++;
            }
            else if (generated.name == "Market child runner one" || generated.name == "Market girl runner")
            {
                marketChildCount++;
                villagerCount++;
            }
            else if (generated.name == "Souq shopper one"
                || generated.name == "Souq shopper two"
                || generated.name == "Souq shopper three"
                || generated.name == "Souq shopper four"
                || generated.name == "Souq shopper five")
            {
                souqShopperCount++;
                villagerCount++;
            }
            else if (generated.name == "Woman in teal hijab" || generated.name == "Woman in rust hijab")
            {
                hijabiWomenCount++;
                villagerCount++;
            }
            else if (generated.name == "Fruit vendor one" || generated.name == "Fruit vendor two")
            {
                fruitVendorCount++;
                villagerCount++;
            }
            else if (generated.name == "Daughter waiting"
                || generated.name == "Son waiting"
                || generated.name == "Village neighbor"
                || generated.name == "Fuel attendant")
            {
                villagerCount++;
            }
        }

        if (goatCount != 3
            || !hasCamel
            || villagerCount != 17
            || fruitStallCount != 2
            || fruitVendorCount != 2
            || cropPlotCount != 2
            || irrigationHoseCount != 2
            || marketChildCount != 2
            || souqShopperCount != 5
            || hijabiWomenCount != 2
            || !hasFuelStation
            || !hasWashrooms
            || !hasTwoStoreyHome
            || !hasBalcony
            || !hasPetCat
            || !hasFamilyBedroom
            || !hasFamilyPortrait
            || !hasWife
            || !hasControlledFarmer
            || !hasLadiesWashroomDoor
            || !hasGentsWashroomDoor
            || !hasMasjid
            || !hasMajlis
            || !hasVillageWell
            || !hasMasjidDoor
            || !hasMajlisEntrance
            || !hasWellBucket
            || villageHouseDoorCount != 4
            || !hasMaleHeadwear
            || !hasFemaleHeadCover
            || villageHouseCount != 4
            || bioTechTrayCount != expectedBioTechTrays.Count
            || !actualBioTechTrays.SetEquals(expectedBioTechTrays)
            || !hasBioTechSign
            || !hasSeedsSign)

        {
            throw new InvalidOperationException(
                $"Village center is incomplete: {goatCount} goats, camel: {hasCamel}, {villagerCount} villagers, " +
                $"{fruitStallCount} fruit stalls, {fruitVendorCount} fruit vendors, {cropPlotCount} crop plots, " +
                $"{irrigationHoseCount} sprinkler hoses, " +
                $"{villageHouseCount} extra homes, {souqShopperCount} souq shoppers, {marketChildCount} market children, {hijabiWomenCount} hijabi women, {bioTechTrayCount} bio-tech trays ({string.Join(", ", actualBioTechTrays)}), " +
                $"fuel station: {hasFuelStation}, washrooms: {hasWashrooms}, two-storey home: {hasTwoStoreyHome}, " +
                $"balcony: {hasBalcony}, pet cat: {hasPetCat}, family bedroom: {hasFamilyBedroom}, " +
                $"family portrait: {hasFamilyPortrait}, wife: {hasWife}, controlled farmer: {hasControlledFarmer}, " +
                $"ladies washroom door: {hasLadiesWashroomDoor}, gents washroom door: {hasGentsWashroomDoor}, " +
                $"masjid: {hasMasjid}/{hasMasjidDoor}, majlis: {hasMajlis}/{hasMajlisEntrance}, " +
                $"well: {hasVillageWell}/{hasWellBucket}, house doors: {villageHouseDoorCount}, " +
                $"male headwear: {hasMaleHeadwear}, female head covering: {hasFemaleHeadCover}, " +
                $"BIO TECH sign: {hasBioTechSign}, SEEDS sign: {hasSeedsSign}.");
        }

        Debug.Log($"Scene generation validated: {renderers.Length} renderers, {souqShopperCount} souq shoppers, {bioTechTrayCount} bio-tech trays and signs, interactive farmer, wife, masjid, majlis, well and 4 home entrances, varied village architecture, lived-in two-storey home and bedroom, pet cat, village market, fuel station, washrooms, crop plots, 3 goats, 1 camel, and {villagerCount} villagers with distinct headwear and clothing.");

    }

    [MenuItem("Journey of Dust/Build Linux Player")]
    public static void BuildLinuxPlayer()
    {
        EnsureStarterScene();
        const string outputPath = "Build/JourneyOfDust.x86_64";
        Directory.CreateDirectory("Build");

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = outputPath,
            target = BuildTarget.StandaloneLinux64,
            options = BuildOptions.None
        });

        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new InvalidOperationException($"Linux build failed: {report.summary.result}.");
        }

        Debug.Log($"Linux player built at {outputPath}.");
    }

    [MenuItem("Journey of Dust/Build WebGL Player")]
    public static void BuildWebGLPlayer()
    {
        EnsureStarterScene();
        const string outputPath = "Build/WebGL";
        Directory.CreateDirectory(outputPath);

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = outputPath,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        });

        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new InvalidOperationException($"WebGL build failed: {report.summary.result}.");
        }

        Debug.Log($"WebGL player built at {outputPath}/index.html.");
    }

    private static void EnsureMaterialAssets()
    {
        const string materialFolder = "Assets/Resources/Materials";
        if (!AssetDatabase.IsValidFolder(materialFolder))
        {
            AssetDatabase.CreateFolder("Assets/Resources", "Materials");
        }
        if (!AssetDatabase.IsValidFolder($"{materialFolder}/Textures"))
        {
            AssetDatabase.CreateFolder(materialFolder, "Textures");
        }

        EnsureProceduralTexture("SandAlbedo", new Color(0.58f, 0.42f, 0.29f), 17, 0.012f);
        EnsureProceduralTexture("SandNormal", Color.white, 17, 0.012f, true);
        EnsureProceduralTexture("AsphaltAlbedo", new Color(0.17f, 0.17f, 0.16f), 53, 0f);
        EnsureProceduralTexture("AsphaltNormal", Color.white, 53, 0f, true);
        EnsureProceduralTexture("StuccoAlbedo", new Color(0.69f, 0.52f, 0.36f), 89, 0f);
        EnsureProceduralTexture("SkinAlbedo", new Color(0.97f, 0.93f, 0.89f), 211, 0.004f);
        EnsureProceduralTexture("SkinNormal", Color.white, 211, 0.004f, true);
        EnsureProceduralTexture("FabricAlbedo", new Color(0.94f, 0.93f, 0.9f), 241, 0.002f);
        EnsureProceduralTexture("FabricNormal", Color.white, 241, 0.002f, true);
        EnsureProceduralTexture("HairAlbedo", new Color(0.55f, 0.46f, 0.38f), 307, 0.007f);
        EnsureProceduralTexture("HairNormal", Color.white, 307, 0.007f, true);

        EnsureMaterialAsset("Sand", Color.white, 0.12f, 0f, "SandAlbedo", "SandNormal", 0.2f);
        EnsureMaterialAsset("LitSand", new Color(0.92f, 0.82f, 0.67f), 0.12f, 0f, "SandAlbedo", "SandNormal", 0.16f);
        EnsureMaterialAsset("Road", Color.white, 0.2f, 0f, "AsphaltAlbedo", "AsphaltNormal", 0.28f, new Vector2(1f, 20f));
        EnsureMaterialAsset("RoadPaint", new Color(0.93f, 0.82f, 0.62f), 0.16f);
        EnsureMaterialAsset("HouseWall", Color.white, 0.14f, 0f, "StuccoAlbedo");
        EnsureMaterialAsset("Roof", new Color(0.52f, 0.29f, 0.18f), 0.22f);
        EnsureMaterialAsset("Dark", new Color(0.045f, 0.05f, 0.06f), 0.22f, 0.04f);
        EnsureMaterialAsset("Glass", new Color(0.13f, 0.22f, 0.25f), 0.88f, 0.35f);
        EnsureMaterialAsset("VehicleBody", new Color(0.43f, 0.25f, 0.14f), 0.72f, 0.48f);
        EnsureMaterialAsset("WarmMetal", new Color(0.74f, 0.56f, 0.3f), 0.78f, 0.68f);
        EnsureMaterialAsset("Headlight", new Color(1f, 0.72f, 0.38f), 0.46f, 0.12f);
        EnsureMaterialAsset("TailLight", new Color(0.62f, 0.045f, 0.025f), 0.32f);
        EnsureMaterialAsset("Tire", new Color(0.035f, 0.038f, 0.04f), 0.18f);
        EnsureMaterialAsset("Rock", new Color(0.52f, 0.36f, 0.25f), 0.14f);
        EnsureMaterialAsset("Scrub", new Color(0.31f, 0.34f, 0.22f), 0.08f);
        EnsureMaterialAsset("Stem", new Color(0.32f, 0.23f, 0.15f), 0.08f);
        EnsureMaterialAsset("RoadSignFace", new Color(0.045f, 0.23f, 0.16f), 0.42f, 0.08f);
        EnsureMaterialAsset("RoadSignBorder", new Color(0.88f, 0.91f, 0.84f), 0.48f, 0.04f);
        EnsureMaterialAsset("GalvanizedSteel", new Color(0.47f, 0.53f, 0.51f), 0.72f, 0.78f);
        EnsureMaterialAsset("PalmTrunk", new Color(0.43f, 0.29f, 0.17f), 0.22f);
        EnsureMaterialAsset("PalmLeaf", new Color(0.17f, 0.31f, 0.15f), 0.12f);
        EnsureMaterialAsset("GoatCoat", new Color(0.88f, 0.79f, 0.64f), 0.2f);
        EnsureMaterialAsset("GoatPatch", new Color(0.55f, 0.36f, 0.23f), 0.16f);
        EnsureMaterialAsset("CamelCoat", new Color(0.72f, 0.48f, 0.28f), 0.2f);
        EnsureMaterialAsset("CamelHump", new Color(0.56f, 0.35f, 0.2f), 0.16f);
        EnsureMaterialAsset("AnimalEye", new Color(0.025f, 0.018f, 0.014f), 0.86f);
        EnsureMaterialAsset("EyeWhite", new Color(0.95f, 0.93f, 0.88f), 0.78f);
        EnsureMaterialAsset("Hoof", new Color(0.18f, 0.12f, 0.08f), 0.2f);
        EnsureMaterialAsset("Skin", new Color(0.72f, 0.48f, 0.34f), 0.34f, 0f, "SkinAlbedo", "SkinNormal", 0.55f);
        EnsureMaterialAsset("Lip", new Color(0.48f, 0.2f, 0.17f), 0.38f);
        EnsureMaterialAsset("Iris", new Color(0.22f, 0.11f, 0.055f), 0.72f);
        EnsureMaterialAsset("Hair", new Color(0.085f, 0.06f, 0.045f), 0.42f, 0f, "HairAlbedo", "HairNormal", 0.9f, new Vector2(1f, 3f));
        EnsureMaterialAsset("RobeCream", new Color(0.86f, 0.79f, 0.66f), 0.14f, 0f, "FabricAlbedo", "FabricNormal", 0.65f, new Vector2(2f, 2f));
        EnsureMaterialAsset("RobeTeal", new Color(0.16f, 0.36f, 0.33f), 0.16f, 0f, "FabricAlbedo", "FabricNormal", 0.65f, new Vector2(2f, 2f));
        EnsureMaterialAsset("RobeRust", new Color(0.64f, 0.31f, 0.2f), 0.14f, 0f, "FabricAlbedo", "FabricNormal", 0.65f, new Vector2(2f, 2f));
        EnsureMaterialAsset("RobeBlue", new Color(0.27f, 0.36f, 0.52f), 0.14f, 0f, "FabricAlbedo", "FabricNormal", 0.65f, new Vector2(2f, 2f));
        EnsureMaterialAsset("ScarfGold", new Color(0.88f, 0.61f, 0.32f), 0.32f, 0f, "FabricAlbedo", "FabricNormal", 0.65f, new Vector2(2f, 2f));
        EnsureMaterialAsset("Cheek", new Color(0.91f, 0.43f, 0.35f), 0.18f);
        EnsureMaterialAsset("VillageDirt", new Color(0.37f, 0.25f, 0.16f), 0.12f);
        EnsureMaterialAsset("CropSoil", new Color(0.25f, 0.14f, 0.08f), 0.08f);
        EnsureMaterialAsset("CropLeaf", new Color(0.25f, 0.4f, 0.17f), 0.1f);
        EnsureMaterialAsset("IrrigationWater", new Color(0.18f, 0.37f, 0.39f), 0.32f);
        EnsureMaterialAsset("FruitRed", new Color(0.78f, 0.12f, 0.08f), 0.24f);
        EnsureMaterialAsset("FruitOrange", new Color(0.98f, 0.38f, 0.08f), 0.22f);
        EnsureMaterialAsset("FruitYellow", new Color(0.96f, 0.72f, 0.2f), 0.2f);
        EnsureMaterialAsset("FruitGreen", new Color(0.3f, 0.55f, 0.14f), 0.22f);
        EnsureMaterialAsset("FruitDate", new Color(0.31f, 0.13f, 0.07f), 0.18f);
        EnsureMaterialAsset("Backdrop", new Color(0.88f, 0.82f, 0.76f), 0f, 0f, null, null, 0f, default, "Unlit/Texture");
        EnsureSunsetSkyboxAsset();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        AssetDatabase.SaveAssets();
    }

    private static void EnsureSunsetSkyboxAsset()
    {
        const string materialPath = "Assets/Resources/Materials/SunsetSkybox.mat";
        const string texturePath = "Assets/Resources/Sunset.png";
        Shader shader = Shader.Find("Skybox/Panoramic");
        TextureImporter textureImporter = AssetImporter.GetAtPath(texturePath) as TextureImporter;
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        if (shader == null || textureImporter == null || texture == null)
        {
            throw new InvalidOperationException("The panoramic skybox shader or sunset texture is unavailable.");
        }

        if (textureImporter.wrapModeU != TextureWrapMode.Repeat || textureImporter.wrapModeV != TextureWrapMode.Clamp)
        {
            textureImporter.wrapModeU = TextureWrapMode.Repeat;
            textureImporter.wrapModeV = TextureWrapMode.Clamp;
            AssetDatabase.ImportAsset(texturePath, ImportAssetOptions.ForceUpdate);
            texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        }

        Material material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, materialPath);
        }

        material.shader = shader;
        material.SetTexture("_MainTex", texture);
        material.SetFloat("_ImageType", 0f);
        material.SetFloat("_Exposure", 0.85f);
        material.SetColor("_Tint", Color.white);
        EditorUtility.SetDirty(material);
    }

    private static void EnsureMaterialAsset(
        string name,
        Color color,
        float smoothness,
        float metallic = 0f,
        string albedoName = null,
        string normalName = null,
        float normalScale = 1f,
        Vector2 textureScale = default,
        string shaderName = "Standard")
    {
        string path = $"Assets/Resources/Materials/{name}.mat";
        Shader shader = Shader.Find(shaderName);
        if (shader == null)
        {
            throw new InvalidOperationException($"Unity shader '{shaderName}' is not available.");
        }

        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        else
        {
            material.shader = shader;
        }

        material.color = color;
        if (material.HasProperty("_Metallic"))
        {
            material.SetFloat("_Metallic", metallic);
        }
        if (material.HasProperty("_Glossiness"))
        {
            material.SetFloat("_Glossiness", smoothness);
        }
        if (albedoName != null)
        {
            Texture2D albedo = AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Resources/Materials/Textures/{albedoName}.png");
            if (albedo == null)
            {
                throw new InvalidOperationException($"Generated albedo texture '{albedoName}' is missing.");
            }

            material.mainTexture = albedo;
            material.mainTextureScale = textureScale == default ? Vector2.one : textureScale;
        }
        if (normalName != null)
        {
            Texture2D normal = AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Resources/Materials/Textures/{normalName}.png");
            if (normal == null)
            {
                throw new InvalidOperationException($"Generated normal texture '{normalName}' is missing.");
            }

            material.SetTexture("_BumpMap", normal);
            material.SetFloat("_BumpScale", normalScale);
            material.EnableKeyword("_NORMALMAP");
        }
        if (name == "Headlight")
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", new Color(1f, 0.48f, 0.15f) * 0.32f);
        }
        EditorUtility.SetDirty(material);
    }

    private static void EnsureProceduralTexture(string name, Color baseColor, int seed, float rippleAmount, bool normalMap = false)
    {
        const int resolution = 256;
        string path = $"Assets/Resources/Materials/Textures/{name}.png";
        Texture2D texture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false, normalMap)
        {
            name = name,
            wrapMode = TextureWrapMode.Repeat,
            filterMode = FilterMode.Trilinear,
            anisoLevel = 8
        };
        Color[] pixels = new Color[resolution * resolution];
        float step = 1f / resolution;

        for (int y = 0; y < resolution; y++)
        {
            float v = y * step;
            for (int x = 0; x < resolution; x++)
            {
                float u = x * step;
                if (normalMap)
                {
                    float left = SampleTextureHeight(u - step, v, seed, rippleAmount);
                    float right = SampleTextureHeight(u + step, v, seed, rippleAmount);
                    float down = SampleTextureHeight(u, v - step, seed, rippleAmount);
                    float up = SampleTextureHeight(u, v + step, seed, rippleAmount);
                    Vector3 normal = new Vector3((left - right) * 4f, (down - up) * 4f, 1f).normalized;
                    pixels[y * resolution + x] = new Color(normal.x * 0.5f + 0.5f, normal.y * 0.5f + 0.5f, normal.z * 0.5f + 0.5f, 1f);
                }
                else
                {
                    float broad = TileNoise(u, v, 4f, seed);
                    float medium = TileNoise(u, v, 17f, seed + 13);
                    float grain = TileNoise(u, v, 61f, seed + 37);
                    float ripple = Mathf.Sin((v * 26f + Mathf.Sin(u * Mathf.PI * 8f) * 0.2f) * Mathf.PI * 2f) * rippleAmount;
                    float variation = (broad - 0.5f) * 0.28f + (medium - 0.5f) * 0.23f + (grain - 0.5f) * 0.28f + ripple;
                    pixels[y * resolution + x] = new Color(
                        Mathf.Clamp01(baseColor.r * (1f + variation)),
                        Mathf.Clamp01(baseColor.g * (1f + variation)),
                        Mathf.Clamp01(baseColor.b * (1f + variation)),
                        1f);
                }
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllBytes(path, texture.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);

        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
        {
            throw new InvalidOperationException($"Texture importer for '{path}' is unavailable.");
        }

        importer.textureType = normalMap ? TextureImporterType.NormalMap : TextureImporterType.Default;
        importer.wrapMode = TextureWrapMode.Repeat;
        importer.filterMode = FilterMode.Trilinear;
        importer.mipmapEnabled = true;
        importer.anisoLevel = 8;
        importer.SaveAndReimport();
    }

    private static float SampleTextureHeight(float u, float v, int seed, float rippleAmount)
    {
        float broad = TileNoise(u, v, 4f, seed);
        float medium = TileNoise(u, v, 17f, seed + 13);
        float grain = TileNoise(u, v, 61f, seed + 37);
        float ripple = Mathf.Sin((v * 26f + Mathf.Sin(u * Mathf.PI * 8f) * 0.2f) * Mathf.PI * 2f) * rippleAmount;
        return broad * 0.52f + medium * 0.31f + grain * 0.17f + ripple;
    }

    private static float TileNoise(float u, float v, float frequency, int seed)
    {
        float x = u * frequency + seed;
        float y = v * frequency + seed;
        float top = Mathf.Lerp(
            Mathf.PerlinNoise(x, y),
            Mathf.PerlinNoise(x - frequency, y),
            u);
        float bottom = Mathf.Lerp(
            Mathf.PerlinNoise(x, y - frequency),
            Mathf.PerlinNoise(x - frequency, y - frequency),
            u);
        return Mathf.Lerp(top, bottom, v);
    }

    private static void EnsureStarterScene()
    {
        string absoluteScenePath = Path.Combine(Application.dataPath, "Scenes", "JourneyOfDust.unity");
        if (File.Exists(absoluteScenePath))
        {
            EnsureMaterialAssets();
        }
        else
        {
            CreateStarterScene();
        }

        EnsureStarterSceneIncluded();
    }

    private static void EnsureStarterSceneIncluded()
    {
        string projectPath = Directory.GetParent(Application.dataPath).FullName;
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>();
        bool starterSceneIncluded = false;
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            string absoluteScenePath = Path.Combine(projectPath, scene.path);
            if (!File.Exists(absoluteScenePath))
            {
                Debug.LogWarning($"Removed missing scene from Build Settings: {scene.path}");
                continue;
            }

            if (scene.path == ScenePath)
            {
                if (!starterSceneIncluded)
                {
                    scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
                    starterSceneIncluded = true;
                }
                continue;
            }

            scenes.Add(scene);
        }

        if (!starterSceneIncluded)
        {
            scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
        }

        EditorBuildSettings.scenes = scenes.ToArray();
    }
}

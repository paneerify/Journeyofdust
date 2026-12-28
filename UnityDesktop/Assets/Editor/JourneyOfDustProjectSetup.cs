using System;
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
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };
        Debug.Log("Journey of Dust starter scene created. Press Play to drive the SUV.");
    }

    [MenuItem("Journey of Dust/Validate Scene Generation")]
    public static void ValidateSceneGeneration()
    {
        EnsureMaterialAssets();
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
        int marketChildCount = 0;
        int souqShopperCount = 0;
        int hijabiWomenCount = 0;
        int bioTechTrayCount = 0;
        bool hasCamel = false;
        bool hasFuelStation = false;
        bool hasWashrooms = false;
        bool hasTwoStoreyHome = false;
        bool hasBalcony = false;
        bool hasPetCat = false;
        bool hasFamilyBedroom = false;
        bool hasFamilyPortrait = false;
        bool hasWife = false;
        bool hasBioTechSign = false;
        bool hasSeedsSign = false;
        foreach (Transform generated in root.GetComponentsInChildren<Transform>(true))
        {
            if (generated.name.EndsWith(" bio-tech tray", StringComparison.Ordinal))
            {
                bioTechTrayCount++;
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
            else if (generated.name == "Wife")
            {
                hasWife = true;
                villagerCount++;
            }
            else if (generated.name == "Market child runner one" || generated.name == "Market child runner two")
            {
                marketChildCount++;
                villagerCount++;
            }
            else if (generated.name.StartsWith("Souq shopper ", StringComparison.Ordinal))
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
            else if (generated.name == "Farmer"
                || generated.name == "Playing child"
                || generated.name == "Village neighbor"
                || generated.name == "Fuel attendant")
            {
                villagerCount++;
            }
        }

        if (goatCount != 3
            || !hasCamel
            || villagerCount != 16
            || fruitStallCount != 2
            || fruitVendorCount != 2
            || cropPlotCount != 2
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
            || bioTechTrayCount != 5
            || !hasBioTechSign
            || !hasSeedsSign)
        {
            throw new InvalidOperationException(
                $"Village center is incomplete: {goatCount} goats, camel: {hasCamel}, {villagerCount} villagers, " +
                $"{fruitStallCount} fruit stalls, {fruitVendorCount} fruit vendors, {cropPlotCount} crop plots, " +
                $"{souqShopperCount} souq shoppers, " +
                $"fuel station: {hasFuelStation}, washrooms: {hasWashrooms}, two-storey home: {hasTwoStoreyHome}, " +
                $"balcony: {hasBalcony}, pet cat: {hasPetCat}, family bedroom: {hasFamilyBedroom}, " +
                $"family portrait: {hasFamilyPortrait}, wife: {hasWife}, bio-tech trays: {bioTechTrayCount}, " +
                $"BIO TECH sign: {hasBioTechSign}, SEEDS sign: {hasSeedsSign}.");
        }

        Debug.Log($"Scene generation validated: {renderers.Length} renderers, 5 souq shoppers, 5 bio-tech trays and signs, lived-in two-storey home and bedroom, interactive wife, pet cat, village market, fuel station, washrooms, crop plots, 3 goats, 1 camel, and 16 villagers.");
    }

    [MenuItem("Journey of Dust/Build Linux Player")]
    public static void BuildLinuxPlayer()
    {
        EnsureMaterialAssets();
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
        EnsureMaterialAssets();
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
        EnsureMaterialAsset("AnimalEye", new Color(0.035f, 0.025f, 0.02f), 0.32f);
        EnsureMaterialAsset("EyeWhite", new Color(0.96f, 0.89f, 0.75f), 0.24f);
        EnsureMaterialAsset("Hoof", new Color(0.18f, 0.12f, 0.08f), 0.2f);
        EnsureMaterialAsset("Skin", new Color(0.72f, 0.48f, 0.34f), 0.24f);
        EnsureMaterialAsset("RobeCream", new Color(0.86f, 0.79f, 0.66f), 0.16f);
        EnsureMaterialAsset("RobeTeal", new Color(0.16f, 0.36f, 0.33f), 0.18f);
        EnsureMaterialAsset("RobeRust", new Color(0.64f, 0.31f, 0.2f), 0.16f);
        EnsureMaterialAsset("RobeBlue", new Color(0.27f, 0.36f, 0.52f), 0.16f);
        EnsureMaterialAsset("ScarfGold", new Color(0.88f, 0.61f, 0.32f), 0.2f);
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
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        AssetDatabase.SaveAssets();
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
            return;
        }

        CreateStarterScene();
    }
}

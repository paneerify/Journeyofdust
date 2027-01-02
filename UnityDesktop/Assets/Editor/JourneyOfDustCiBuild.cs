using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class JourneyOfDustCiBuild
{
    private const string ScenePath = "Assets/Scenes/JourneyOfDust.unity";

    public static void ValidateAndBuildWebGL()
    {
        try
        {
            JourneyOfDustScene.ValidateExhibitionPlanForCI();
            JourneyOfDustProjectSetup.ValidateSceneGeneration();
            GameObject validationRoot = GameObject.Find("Journey of Dust validation");
            if (validationRoot == null) throw new InvalidOperationException("Missing temporary validation scene.");
            validationRoot.GetComponent<JourneyOfDustScene>().ValidateExhibitionGameplayForCI();
            // The validator creates a temporary scene. Reopen the saved starter scene
            // before building; do not save the generated validation objects into it.
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            string output = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Build", "WebGL"));
            Directory.CreateDirectory(output);
            var originalCompression = PlayerSettings.WebGL.compressionFormat;
            try
            {
                // An uncompressed preview is portable across ordinary static HTTP servers.
                PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
                BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { ScenePath },
                    locationPathName = output,
                    target = BuildTarget.WebGL,
                    options = BuildOptions.None
                });
                if (report.summary.result != BuildResult.Succeeded)
                    throw new InvalidOperationException("WebGL build failed: " + report.summary.result);
                Debug.Log("JOURNEY_OF_DUST_CI_SUCCESS: " + output);
            }
            finally
            {
                PlayerSettings.WebGL.compressionFormat = originalCompression;
            }
            EditorApplication.Exit(0);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            EditorApplication.Exit(1);
        }
    }
}

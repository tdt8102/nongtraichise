using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Menu: Farm > Build WebGL  (hoặc batchmode: -executeMethod WebGLBuilder.Build)
public static class WebGLBuilder
{
    const string ScenePath = "Assets/Scenes/Main.unity";

    [MenuItem("Farm/Build WebGL")]
    public static void Build()
    {
        if (!File.Exists(ScenePath))
        {
            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, ScenePath);
        }
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

        PlayerSettings.productName = "Nong Trai Chise";
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled; // host tĩnh nào cũng chạy được

        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = "Build/WebGL",
            target = BuildTarget.WebGL,
        });

        bool ok = report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded;
        Debug.Log(ok ? "WebGL build OK -> Build/WebGL" : "WebGL build FAILED: " + report.summary.result);
        if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
    }
}

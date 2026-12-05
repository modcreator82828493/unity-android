using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildScript
{
    const string ScenePath = "Assets/Scenes/Main.unity";
    const string SkinPath = "Assets/Textures/skin.png";

    static Texture2D LoadSkin()
    {
        if (!File.Exists(SkinPath)) return null;
        AssetDatabase.ImportAsset(SkinPath);
        var imp = AssetImporter.GetAtPath(SkinPath) as TextureImporter;
        if (imp != null)
        {
            imp.filterMode = FilterMode.Point;      // пиксельная текстура без размытия
            imp.mipmapEnabled = false;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(SkinPath);
    }

    // Меню в редакторе: Melon -> Create Demo Scene (собирает готовую сцену одним кликом)
    [MenuItem("Melon/Create Demo Scene")]
    public static void CreateDemoScene()
    {
        CreateScene(true);
        EditorSceneManager.OpenScene(ScenePath);
    }

    static void CreateScene(bool overwrite)
    {
        if (!overwrite && File.Exists(ScenePath)) return;
        Directory.CreateDirectory("Assets/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        new GameObject("Map").AddComponent<MapCube>();

        new GameObject("Items").AddComponent<ItemSpawner>();

        var spawner = new GameObject("Spawner").AddComponent<RagdollSpawner>();
        spawner.skinTexture = LoadSkin();

        var cam = Camera.main;
        cam.transform.position = new Vector3(0, 2.2f, -4.5f);
        cam.transform.LookAt(new Vector3(0, 1f, 0));
        cam.gameObject.AddComponent<DragObject>();

        EditorSceneManager.SaveScene(scene, ScenePath);
    }

    static void ApplySettings()
    {
        PlayerSettings.companyName = "UnityAndroid";
        PlayerSettings.productName = "unity android";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.unityandroid.app");
        PlayerSettings.bundleVersion = "1.0";
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        EditorUserBuildSettings.buildAppBundle = false;
    }

    public static void BuildAndroid()
    {
        CreateScene(false);
        ApplySettings();

        Directory.CreateDirectory("build/Android");
        var options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = "build/Android/unity-android.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError("Build failed: " + report.summary.result);
            EditorApplication.Exit(1);
        }
    }
}

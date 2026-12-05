using System.IO;
using UnityEditor;

// При первом открытии проекта сам создаёт и открывает демо-сцену Assets/Scenes/Main.unity
[InitializeOnLoad]
public static class AutoSetup
{
    static AutoSetup()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!File.Exists("Assets/Scenes/Main.unity"))
                BuildScript.CreateDemoScene();
        };
    }
}

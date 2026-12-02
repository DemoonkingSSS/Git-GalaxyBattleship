using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// 让编辑器里按 Play 一律从 Intro 场景开始，和打包后的行为一致。
/// 否则打开 MainScene 按 Play 会直接进游戏、看不到开始菜单。
/// 想临时测别的场景：Tools 菜单里关掉即可。
/// </summary>
[InitializeOnLoad]
public static class PlayFromIntro
{
    const string IntroPath = "Assets/Scenes/Intro.unity";

    static PlayFromIntro()
    {
        EditorApplication.delayCall += ApplyIfNeeded;
    }

    static void ApplyIfNeeded()
    {
        if (EditorSceneManager.playModeStartScene != null) return;

        var intro = AssetDatabase.LoadAssetAtPath<SceneAsset>(IntroPath);
        if (intro != null)
        {
            EditorSceneManager.playModeStartScene = intro;
            Debug.Log("[PlayFromIntro] 运行起始场景已设为 Intro。");
        }
    }

    [MenuItem("Tools/运行起始场景 设为 Intro")]
    public static void SetIntro()
    {
        var intro = AssetDatabase.LoadAssetAtPath<SceneAsset>(IntroPath);
        if (intro == null)
        {
            Debug.LogError("[PlayFromIntro] 找不到 " + IntroPath);
            return;
        }
        EditorSceneManager.playModeStartScene = intro;
        Debug.Log("[PlayFromIntro] 已设为 Intro。");
    }

    [MenuItem("Tools/运行起始场景 清除（玩当前打开的场景）")]
    public static void Clear()
    {
        EditorSceneManager.playModeStartScene = null;
        Debug.Log("[PlayFromIntro] 已清除，按 Play 运行当前打开的场景。");
    }
}

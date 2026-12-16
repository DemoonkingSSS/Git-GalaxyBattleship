using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace G91
{
    /// 工程第一次打开时若停在空场景，自动加载 Main。
    /// 只运行一次；以后手动切到别的场景不会被拉回来。
    [InitializeOnLoad]
    public static class AutoOpenMainScene
    {
        const string ScenePath = "Assets/Scenes/Main.unity";
        static int ticks;
        static bool done;

        static AutoOpenMainScene()
        {
            EditorApplication.update += Tick;
        }

        static void Tick()
        {
            if (done) return;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (++ticks < 5) return;

            done = true;
            EditorApplication.update -= Tick;

            Scene s = SceneManager.GetActiveScene();
            if (!string.IsNullOrEmpty(s.path)) return;
            if (s.isDirty) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null) return;

            EditorApplication.delayCall += () =>
            {
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                Debug.Log("[G91] AutoOpenMainScene: " + ScenePath);
            };
        }
    }
}

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace G91
{
    public static class LevelEditorVerify
    {
        [MenuItem("G91/自检关卡编辑器")]
        public static void Verify()
        {
            int fails = 0;

            var windowType = typeof(LevelEditorWindow);
            Check("编辑器窗口类存在", windowType != null, ref fails);
            Check("有菜单入口", typeof(LevelEditorWindow).GetMethod("Open",
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic) != null, ref fails);

            EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");

            var prepare = typeof(LevelEditorWindow).GetMethod("PrepareTilemaps",
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
            Check("初始化方法存在", prepare != null, ref fails);
            if (prepare != null) prepare.Invoke(null, null);

            var floor = AssetDatabase.LoadAssetAtPath<Tile>("Assets/KenneyTiles/floor.asset");
            var wall = AssetDatabase.LoadAssetAtPath<Tile>("Assets/KenneyTiles/wall.asset");
            Check("地板 Tile 生成", floor != null && floor.sprite != null, ref fails);
            Check("墙 Tile 生成", wall != null && wall.sprite != null, ref fails);

            Tilemap ground = null, walls = null;
            var maps = Object.FindObjectsOfType<Tilemap>();
            for (int i = 0; i < maps.Length; i++)
            {
                if (maps[i].gameObject.name == "Ground") ground = maps[i];
                if (maps[i].gameObject.name == "Walls") walls = maps[i];
            }
            Check("Ground Tilemap 存在", ground != null, ref fails);
            Check("Walls Tilemap 存在", walls != null, ref fails);
            Check("Walls 碰撞体存在", walls != null && walls.GetComponent<TilemapCollider2D>() != null, ref fails);
            Check("Walls 层为 Wall", walls != null && walls.gameObject.layer == LayerMask.NameToLayer("Wall"), ref fails);

            if (fails == 0) Debug.Log("LEVEL_EDITOR_VERIFY_OK all passed");
            else Debug.LogError("LEVEL_EDITOR_VERIFY_FAIL " + fails + " item(s)");
        }

        static void Check(string name, bool ok, ref int fails)
        {
            if (ok) Debug.Log("[OK] " + name);
            else { Debug.LogError("[FAIL] " + name); fails++; }
        }
    }
}

using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace G91
{
    /// 关卡编辑器：地板/墙用 Tilemap 笔刷，物件用面板点选放置。
    public class LevelEditorWindow : EditorWindow
    {
        enum Mode { Floor, Wall, Place, Erase }

        static readonly string[] PlaceNames =
        {
            "玩家", "小怪", "精英", "Boss", "红钥匙", "黄钥匙", "蓝钥匙",
            "红门", "黄门", "蓝门", "技能点"
        };
        static readonly string[] PlaceKeys =
        {
            "player", "melee", "elite", "boss", "key0", "key1", "key2",
            "door0", "door1", "door2", "orb"
        };

        const string TileDir = "Assets/KenneyTiles";

        Mode mode = Mode.Floor;
        int placeIndex = 1;
        bool helpOpen = true;

        [MenuItem("G91/关卡编辑器")]
        static void Open()
        {
            var w = GetWindow<LevelEditorWindow>("G91 关卡编辑器");
            w.minSize = new Vector2(330, 320);
        }

        void OnEnable() { SceneView.duringSceneGui += OnScene; }
        void OnDisable() { SceneView.duringSceneGui -= OnScene; }

        void OnGUI()
        {
            EditorGUILayout.LabelField("G91 关卡编辑器", EditorStyles.boldLabel);

            helpOpen = EditorGUILayout.Foldout(helpOpen, "怎么用");
            if (helpOpen)
            {
                EditorGUILayout.HelpBox(
                    "1. 先点「初始化地图层」\n" +
                    "2. 选「地板」或「墙」，在 Scene 视图按住左键拖动来刷\n" +
                    "3. 选「物件」，选好名字，在 Scene 视图点一下放置\n" +
                    "4. 选「删除」，点场景里的物体删掉\n" +
                    "5. 改完按 Ctrl+S 保存场景", MessageType.Info);
            }

            EditorGUILayout.Space();
            if (GUILayout.Button("初始化地图层（Grid + 地板 + 墙）", GUILayout.Height(28)))
                PrepareTilemaps();
            if (GUILayout.Button("移除旧的独立墙对象（保留门和物件）"))
                RemoveOldWalls();

            EditorGUILayout.Space();
            mode = (Mode)GUILayout.Toolbar((int)mode, new[] { "地板", "墙", "物件", "删除" });

            if (mode == Mode.Place)
                placeIndex = EditorGUILayout.Popup("放什么", placeIndex, PlaceNames);

            EditorGUILayout.Space();
            EditorGUILayout.HelpBox("在 Scene 视图里左键操作，位置自动吸附到半格。", MessageType.None);
        }

        void OnScene(SceneView sv)
        {
            Event e = Event.current;
            if (e.button != 0) return;

            bool isDown = e.type == EventType.MouseDown;
            bool isDrag = e.type == EventType.MouseDrag;
            if (!isDown && !isDrag) return;

            if (mode == Mode.Erase)
            {
                if (!isDown) return;
                GameObject target = HandleUtility.PickGameObject(e.mousePosition, false);
                if (target != null && target != sv.camera && target.name != "Grid")
                {
                    Undo.DestroyObjectImmediate(target);
                    EditorSceneManager.MarkSceneDirty(target.scene);
                    Debug.Log("[G91] 删除 " + target.name);
                }
                e.Use();
                return;
            }

            Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
            var plane = new Plane(Vector3.forward, Vector3.zero);
            float dist;
            if (!plane.Raycast(ray, out dist)) return;
            Vector3 hit = ray.GetPoint(dist);

            if (mode == Mode.Floor || mode == Mode.Wall)
            {
                string tileName = mode == Mode.Floor ? "floor" : "wall";
                string mapName = mode == Mode.Floor ? "Ground" : "Walls";
                Paint(hit, tileName, mapName);
            }
            else if (mode == Mode.Place && isDown)
            {
                Spawn(PlaceKeys[placeIndex], hit);
            }

            e.Use();
            SceneView.RepaintAll();
        }

        static Tilemap FindTilemap(string name)
        {
            var all = Object.FindObjectsOfType<Tilemap>();
            for (int i = 0; i < all.Length; i++)
                if (all[i].gameObject.name == name) return all[i];
            return null;
        }

        static void Paint(Vector3 world, string tileName, string mapName)
        {
            Tilemap tm = FindTilemap(mapName);
            if (tm == null)
            {
                Debug.LogWarning("[G91] 请先点「初始化地图层」");
                return;
            }

            TileBase tile = AssetDatabase.LoadAssetAtPath<TileBase>(TileDir + "/" + tileName + ".asset");
            if (tile == null)
            {
                Debug.LogWarning("[G91] 缺少瓦片资源，请点「初始化地图层」");
                return;
            }

            Vector3Int cell = tm.WorldToCell(world);
            if (tm.GetTile(cell) == tile) return;

            Undo.RecordObject(tm, "G91 Paint " + mapName);
            tm.SetTile(cell, tile);
            EditorSceneManager.MarkSceneDirty(tm.gameObject.scene);
        }

        static void EnsureTiles()
        {
            if (!Directory.Exists(TileDir)) Directory.CreateDirectory(TileDir);

            string[] names = { "floor", "wall" };
            for (int i = 0; i < names.Length; i++)
            {
                string path = TileDir + "/" + names[i] + ".asset";
                if (AssetDatabase.LoadAssetAtPath<Tile>(path) != null) continue;

                var t = ScriptableObject.CreateInstance<Tile>();
                t.sprite = Factory.Load(names[i]);
                t.color = Color.white;
                AssetDatabase.CreateAsset(t, path);
            }
            AssetDatabase.SaveAssets();
        }

        static Tilemap CreateOrGetTilemap(Grid grid, string name, int order)
        {
            var tm = FindTilemap(name);
            if (tm != null) return tm;

            var go = new GameObject(name);
            go.transform.SetParent(grid.transform, false);
            tm = go.AddComponent<Tilemap>();
            var renderer = go.AddComponent<TilemapRenderer>();
            renderer.sortingOrder = order;
            return tm;
        }

        static void PrepareTilemaps()
        {
            EnsureTiles();

            Grid grid = Object.FindObjectOfType<Grid>();
            if (grid == null)
            {
                var go = new GameObject("Grid");
                grid = go.AddComponent<Grid>();
                grid.cellSize = Vector3.one;
            }

            var ground = CreateOrGetTilemap(grid, "Ground", -10);
            var walls = CreateOrGetTilemap(grid, "Walls", 1);
            walls.gameObject.layer = LayerMask.NameToLayer("Wall");
            if (walls.GetComponent<TilemapCollider2D>() == null)
                walls.gameObject.AddComponent<TilemapCollider2D>();

            EditorSceneManager.MarkSceneDirty(grid.gameObject.scene);
            Debug.Log("[G91] Tilemap 已就绪：Ground / Walls");
        }

        static void RemoveOldWalls()
        {
            var parent = GameObject.Find("Walls");
            if (parent == null)
            {
                Debug.LogWarning("[G91] 没找到旧的独立墙对象");
                return;
            }

            int n = parent.transform.childCount;
            for (int i = n - 1; i >= 0; i--)
                Undo.DestroyObjectImmediate(parent.transform.GetChild(i).gameObject);
            Undo.DestroyObjectImmediate(parent);
            Debug.Log("[G91] 已移除 " + n + " 个旧墙对象");
        }

        static void Spawn(string key, Vector3 world)
        {
            Vector3 pos = new Vector3(
                Mathf.Round(world.x * 2f) * 0.5f,
                Mathf.Round(world.y * 2f) * 0.5f, 0f);

            GameObject go = null;

            if (key == "player")
            {
                if (GameObject.FindWithTag("Player") != null)
                {
                    Debug.LogWarning("[G91] 场景里已经有玩家了");
                    return;
                }
                go = Factory.Box("Player", pos, new Vector2(1.2f, 1.2f), Color.white, "Player", 3);
                go.GetComponent<SpriteRenderer>().sprite = Factory.Load("player");
                go.tag = "Player";
                go.AddComponent<BoxCollider2D>();
                var rb = go.AddComponent<Rigidbody2D>();
                rb.gravityScale = 0f;
                rb.freezeRotation = true;
                rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                go.AddComponent<PlayerController>();
            }
            else if (key == "melee") go = GameManager.SpawnEnemy(EnemyKind.Melee, pos);
            else if (key == "elite") go = GameManager.SpawnEnemy(EnemyKind.Elite, pos);
            else if (key == "boss") go = GameManager.SpawnEnemy(EnemyKind.Boss, pos);
            else if (key.StartsWith("key"))
            {
                int idx = key[3] - '0';
                Color c = idx == 0 ? new Color(0.95f, 0.3f, 0.3f)
                        : idx == 1 ? new Color(0.95f, 0.85f, 0.3f)
                                   : new Color(0.4f, 0.55f, 0.95f);
                go = Factory.Box("Key_" + idx, pos, new Vector2(0.5f, 0.5f), c, "Default", 2);
                go.transform.rotation = Quaternion.Euler(0, 0, 45);
                var col = go.AddComponent<CircleCollider2D>();
                col.isTrigger = true;
                var p = go.AddComponent<Pickup>();
                p.kind = PickupKind.Key;
                p.keyIndex = idx;
            }
            else if (key.StartsWith("door"))
            {
                int idx = key[4] - '0';
                Color c = idx == 0 ? new Color(0.9f, 0.25f, 0.25f)
                        : idx == 1 ? new Color(0.9f, 0.8f, 0.25f)
                                   : new Color(0.3f, 0.45f, 0.9f);
                go = Factory.Box("Door_" + idx, pos, new Vector2(0.5f, 3f), c, "Default", 2);
                go.AddComponent<BoxCollider2D>();
                var d = go.AddComponent<Door>();
                d.keyIndex = idx;
            }
            else if (key == "orb")
            {
                go = Factory.Box("SkillPoint", pos, new Vector2(0.55f, 0.55f),
                    new Color(0.4f, 0.9f, 0.9f), "Default", 2);
                var col = go.AddComponent<CircleCollider2D>();
                col.isTrigger = true;
                var p = go.AddComponent<Pickup>();
                p.kind = PickupKind.SkillPoint;
                p.amount = 1;
            }

            if (go == null) return;

            Undo.RegisterCreatedObjectUndo(go, "G91 Place " + key);
            EditorSceneManager.MarkSceneDirty(go.scene);
            Debug.Log("[G91] 放置 " + key + " 于 " + pos);
        }
    }
}

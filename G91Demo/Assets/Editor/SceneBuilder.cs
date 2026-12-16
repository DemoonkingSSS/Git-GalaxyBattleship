using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace G91
{
    public static class SceneBuilder
    {
        const string ScenePath = "Assets/Scenes/Main.unity";
        const string SquarePath = "Assets/Resources/square.png";

        [MenuItem("G91/Build Demo Scene")]
        public static void Build()
        {
            SetupLayers();
            EnsureSquareSprite();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            BuildFloor();
            BuildWalls();

            var player = BuildPlayer();
            BuildCamera(player);

            BuildPickups();
            BuildDoors();
            BuildEnemiesForEditor();
            BuildManagers(player);

            SetPlayerSettings();

            Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();

            Debug.Log("BUILD_OK " + ScenePath);
        }

        static void SetupLayers()
        {
            var asset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0];
            var so = new SerializedObject(asset);
            var layers = so.FindProperty("layers");

            string[] names = { "Wall", "Enemy", "Bullet", "Player" };
            for (int i = 0; i < names.Length; i++)
            {
                int idx = 8 + i;
                var el = layers.GetArrayElementAtIndex(idx);
                if (string.IsNullOrEmpty(el.stringValue)) el.stringValue = names[i];
            }
            so.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
        }

        static void EnsureSquareSprite()
        {
            Directory.CreateDirectory("Assets/Resources");
            if (!File.Exists(SquarePath))
            {
                var tex = new Texture2D(8, 8, TextureFormat.RGBA32, false);
                var px = new Color[64];
                for (int i = 0; i < px.Length; i++) px[i] = Color.white;
                tex.SetPixels(px);
                tex.Apply();
                File.WriteAllBytes(SquarePath, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
            }

            AssetDatabase.ImportAsset(SquarePath, ImportAssetOptions.ForceUpdate);
            var imp = AssetImporter.GetAtPath(SquarePath) as TextureImporter;
            if (imp != null)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spritePixelsPerUnit = 8;
                imp.filterMode = FilterMode.Point;
                imp.mipmapEnabled = false;
                imp.SaveAndReimport();
            }

            string[] art = { "wall", "floor", "player", "melee", "elite", "boss" };
            for (int i = 0; i < art.Length; i++)
            {
                string p = "Assets/Resources/Kenney/" + art[i] + ".png";
                AssetDatabase.ImportAsset(p, ImportAssetOptions.ForceUpdate);
                var ti = AssetImporter.GetAtPath(p) as TextureImporter;
                if (ti != null)
                {
                    ti.textureType = TextureImporterType.Sprite;
                    ti.spritePixelsPerUnit = 16;
                    ti.filterMode = FilterMode.Point;
                    ti.mipmapEnabled = false;
                    ti.alphaIsTransparency = true;
                    ti.SaveAndReimport();
                }
            }
        }

        static void BuildFloor()
        {
            var root = new GameObject("Floor");
            Factory.Floor("Floor_Main", new Vector3(44f, 0f, 0f), new Vector2(112f, 18f), new Color(0.10f, 0.12f, 0.14f)).transform.SetParent(root.transform);
            Factory.Floor("Floor_Boss", new Vector3(85f, 0f, 0f), new Vector2(30f, 18f), new Color(0.16f, 0.09f, 0.09f)).transform.SetParent(root.transform);
        }

        static void BuildWalls()
        {
            var root = new GameObject("Walls");

            AddWall(root, "Top", new Vector3(44f, 9.5f, 0f), new Vector2(112f, 1f));
            AddWall(root, "Bottom", new Vector3(44f, -9.5f, 0f), new Vector2(112f, 1f));
            AddWall(root, "Left", new Vector3(-12.5f, 0f, 0f), new Vector2(1f, 20f));
            AddWall(root, "Right", new Vector3(100.5f, 0f, 0f), new Vector2(1f, 20f));

            Separator(root, 8f, "Sep_A_B");
            Separator(root, 40f, "Sep_B_C");
            Separator(root, 70f, "Sep_C_D");

            Separator(root, 60f, "DoorWall_1");
            Separator(root, 62.5f, "DoorWall_2");
            Separator(root, 65f, "DoorWall_3");
        }

        static void Separator(GameObject root, float x, string name)
        {
            AddWall(root, name + "_a", new Vector3(x, -5.25f, 0f), new Vector2(0.4f, 7.5f));
            AddWall(root, name + "_b", new Vector3(x, 5.25f, 0f), new Vector2(0.4f, 7.5f));
        }

        static void AddWall(GameObject root, string name, Vector3 pos, Vector2 size)
        {
            var w = Factory.Wall(name, pos, size);
            w.transform.SetParent(root.transform);
        }

        static GameObject BuildPlayer()
        {
            var p = Factory.Box("Player", new Vector3(-8f, 0f, 0f), new Vector2(1.2f, 1.2f),
                Color.white, "Player", 3);
            p.GetComponent<SpriteRenderer>().sprite = Factory.Load("player");
            p.tag = "Player";

            p.AddComponent<BoxCollider2D>();

            var rb = p.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            p.AddComponent<PlayerController>();
            return p;
        }

        static void BuildCamera(GameObject player)
        {
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(-8f, 0f, -10f);

            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.02f, 0.03f, 0.05f);

            camGo.AddComponent<AudioListener>();

            var follow = camGo.AddComponent<CameraFollow>();
            follow.target = player.transform;
        }

        static void BuildPickups()
        {
            var root = new GameObject("Pickups");

            Vector3[] roomB = { new Vector3(18f, -4f, 0f), new Vector3(26f, 4f, 0f), new Vector3(32f, -5f, 0f) };
            for (int i = 0; i < roomB.Length; i++) Orb(root, roomB[i]);

            Vector3[] roomC = { new Vector3(46f, 1f, 0f), new Vector3(52f, 3f, 0f), new Vector3(58f, -2f, 0f) };
            for (int i = 0; i < roomC.Length; i++) Orb(root, roomC[i]);

            Key(root, new Vector3(44f, 6f, 0f), 0);
            Key(root, new Vector3(50f, -6f, 0f), 1);
            Key(root, new Vector3(56f, 5f, 0f), 2);
        }

        static void Orb(GameObject root, Vector3 pos)
        {
            var go = Factory.Box("SkillPoint", pos, new Vector2(0.55f, 0.55f), new Color(0.4f, 0.9f, 0.9f), "Default", 2);
            go.transform.SetParent(root.transform);
            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            var p = go.AddComponent<Pickup>();
            p.kind = PickupKind.SkillPoint;
            p.amount = 1;
        }

        static void Key(GameObject root, Vector3 pos, int index)
        {
            Color c = index == 0 ? new Color(0.95f, 0.3f, 0.3f)
                    : index == 1 ? new Color(0.95f, 0.85f, 0.3f)
                                 : new Color(0.4f, 0.55f, 0.95f);

            var go = Factory.Box("Key_" + index, pos, new Vector2(0.5f, 0.5f), c, "Default", 2);
            go.transform.SetParent(root.transform);
            go.transform.rotation = Quaternion.Euler(0, 0, 45f);

            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            var p = go.AddComponent<Pickup>();
            p.kind = PickupKind.Key;
            p.keyIndex = index;
        }

        static void BuildDoors()
        {
            var root = new GameObject("Doors");
            Door(root, new Vector3(60f, 0f, 0f), 0);
            Door(root, new Vector3(62.5f, 0f, 0f), 1);
            Door(root, new Vector3(65f, 0f, 0f), 2);
        }

        static void Door(GameObject root, Vector3 pos, int index)
        {
            Color c = index == 0 ? new Color(0.9f, 0.25f, 0.25f)
                    : index == 1 ? new Color(0.9f, 0.8f, 0.25f)
                                 : new Color(0.3f, 0.45f, 0.9f);

            var go = Factory.Box("Door_" + index, pos, new Vector2(0.5f, 3f), c, "Default", 2);
            go.transform.SetParent(root.transform);
            go.AddComponent<BoxCollider2D>();
            var d = go.AddComponent<Door>();
            d.keyIndex = index;
        }

        static void BuildEnemiesForEditor()
        {
            var root = new GameObject("Enemies");

            Vector3[] melee = { new Vector3(16f, 3f, 0f), new Vector3(22f, -3f, 0f), new Vector3(30f, 2f, 0f) };
            for (int i = 0; i < melee.Length; i++)
                GameManager.SpawnEnemy(EnemyKind.Melee, melee[i]).transform.SetParent(root.transform);

            GameManager.SpawnEnemy(EnemyKind.Elite, new Vector3(34f, 3f, 0f)).transform.SetParent(root.transform);
            GameManager.SpawnEnemy(EnemyKind.Boss, new Vector3(86f, 0f, 0f)).transform.SetParent(root.transform);
        }

        static void BuildManagers(GameObject player)
        {
            var go = new GameObject("GameManager");
            var gm = go.AddComponent<GameManager>();
            gm.player = player.GetComponent<PlayerController>();
            gm.spawnPoint = new Vector3(-8f, 0f, 0f);
            gm.bossGateX = 66.5f;
            gm.enemyKinds = new[] { 0, 0, 0, 1, 2 };
            gm.enemyPositions = new[]
            {
                new Vector3(16f, 3f, 0f), new Vector3(22f, -3f, 0f), new Vector3(30f, 2f, 0f),
                new Vector3(34f, 3f, 0f), new Vector3(86f, 0f, 0f)
            };

            var hud = go.AddComponent<HudUI>();
            hud.gm = gm;
            hud.player = gm.player;
        }

        static void SetPlayerSettings()
        {
            PlayerSettings.productName = "G91 Demo";
            PlayerSettings.companyName = "G91 Team";
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
        }
    }
}

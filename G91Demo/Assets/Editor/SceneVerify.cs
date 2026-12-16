using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace G91
{
    public static class SceneVerify
    {
        [MenuItem("G91/Verify Demo Scene")]
        public static void Verify()
        {
            int fails = 0;
            EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");

            var player = GameObject.FindWithTag("Player");
            Check("Player exists", player != null, ref fails);
            Check("Player has controller", player != null && player.GetComponent<PlayerController>() != null, ref fails);
            Check("Player has rigidbody", player != null && player.GetComponent<Rigidbody2D>() != null, ref fails);

            var cam = Object.FindObjectOfType<Camera>();
            Check("Camera orthographic", cam != null && cam.orthographic, ref fails);
            Check("Camera follow target", cam != null && cam.GetComponent<CameraFollow>() != null
                && cam.GetComponent<CameraFollow>().target != null, ref fails);

            var enemies = Object.FindObjectsOfType<EnemyAI>();
            Check("Enemy count = 5, got " + enemies.Length, enemies.Length == 5, ref fails);

            int melee = 0, elite = 0, boss = 0;
            for (int i = 0; i < enemies.Length; i++)
            {
                if (enemies[i].kind == EnemyKind.Melee) melee++;
                else if (enemies[i].kind == EnemyKind.Elite) elite++;
                else boss++;
            }
            Check("3 melee / 1 elite / 1 boss -> " + melee + "/" + elite + "/" + boss,
                melee == 3 && elite == 1 && boss == 1, ref fails);

            Health bossHp = null;
            for (int i = 0; i < enemies.Length; i++)
                if (enemies[i].kind == EnemyKind.Boss) bossHp = enemies[i].GetComponent<Health>();
            Check("Boss shield = 20", bossHp != null && bossHp.shield == 20 && bossHp.laserOnlyShield, ref fails);

            var pickups = Object.FindObjectsOfType<Pickup>();
            int orbs = 0, keys = 0;
            for (int i = 0; i < pickups.Length; i++)
            {
                if (pickups[i].kind == PickupKind.SkillPoint) orbs++;
                else keys++;
            }
            Check("6 skill orbs, got " + orbs, orbs == 6, ref fails);
            Check("3 keys, got " + keys, keys == 3, ref fails);

            var doors = Object.FindObjectsOfType<Door>();
            Check("3 doors, got " + doors.Length, doors.Length == 3, ref fails);

            var gm = Object.FindObjectOfType<GameManager>();
            Check("GameManager exists", gm != null && gm.player != null, ref fails);
            Check("HUD exists", Object.FindObjectOfType<HudUI>() != null, ref fails);

            if (fails == 0) Debug.Log("VERIFY_OK all passed");
            else Debug.LogError("VERIFY_FAIL " + fails + " item(s)");
        }

        static void Check(string name, bool ok, ref int fails)
        {
            if (ok) Debug.Log("[OK] " + name);
            else { Debug.LogError("[FAIL] " + name); fails++; }
        }
    }
}

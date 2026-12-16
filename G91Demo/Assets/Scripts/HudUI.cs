using UnityEngine;
using UnityEngine.SceneManagement;

namespace G91
{
    public class HudUI : MonoBehaviour
    {
        public GameManager gm;
        public PlayerController player;

        GUIStyle label;
        GUIStyle big;
        GUIStyle btn;
        bool stylesReady;

        void EnsureStyles()
        {
            if (stylesReady) return;
            label = new GUIStyle(GUI.skin.label);
            label.fontSize = 16;
            label.normal.textColor = Color.white;

            big = new GUIStyle(GUI.skin.label);
            big.fontSize = 34;
            big.fontStyle = FontStyle.Bold;
            big.normal.textColor = Color.white;
            big.alignment = TextAnchor.MiddleCenter;

            btn = new GUIStyle(GUI.skin.button);
            btn.fontSize = 16;
            stylesReady = true;
        }

        void Update()
        {
            if (gm == null) return;
            if (Input.GetKeyDown(KeyCode.Tab) && !gm.victory && !gm.dead)
            {
                if (gm.skillPanelOpen) gm.CloseSkillPanel();
                else gm.OpenSkillPanel();
            }
        }

        void OnGUI()
        {
            if (gm == null || player == null) return;
            EnsureStyles();

            float s = Screen.height / 720f;
            Matrix4x4 old = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(s, s, 1f));

            DrawHud();
            if (gm.skillPanelOpen) DrawSkillPanel();
            if (gm.dead) DrawDeath();
            if (gm.victory) DrawVictory();

            GUI.matrix = old;
        }

        void Panel(float x, float y, float w, float h)
        {
            var old = GUI.color;
            GUI.color = new Color(0.05f, 0.07f, 0.09f, 0.75f);
            GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture);
            GUI.color = old;
        }

        void DrawHud()
        {
            Panel(12, 12, 330, 150);
            GUI.Label(new Rect(24, 18, 300, 24), "HP  " + player.hp + " / " + player.maxHP, label);
            GUI.Label(new Rect(24, 44, 300, 24), "BLOCK  " + player.blockCharges, label);
            GUI.Label(new Rect(24, 70, 300, 24), "KEYS  R:" + K(0) + "  Y:" + K(1) + "  B:" + K(2), label);
            GUI.Label(new Rect(24, 96, 300, 24), "SKILL POINTS  " + gm.skillPoints, label);
            GUI.Label(new Rect(24, 122, 300, 24), "WEAPON  " + WeaponName(), label);

            GUI.Label(new Rect(12, 660, 820, 24),
                "WASD move   LMB attack   RMB block   SCROLL weapon   TAB skills", label);

            DrawBossStatus();
        }

        void DrawBossStatus()
        {
            var all = Object.FindObjectsOfType<EnemyAI>();
            EnemyAI boss = null;
            for (int i = 0; i < all.Length; i++)
                if (all[i].kind == EnemyKind.Boss) { boss = all[i]; break; }
            if (boss == null) return;

            Health h = boss.GetComponent<Health>();
            if (h == null) return;
            if (h.shield >= GameConfig.BossShield && h.hp >= h.maxHP) return;

            GUI.Label(new Rect(470, 18, 340, 24), "BOSS  HP " + h.hp + " / " + h.maxHP, label);
            if (h.shield > 0)
            {
                GUI.Label(new Rect(470, 44, 500, 24),
                    "SHIELD " + h.shield + "  -  LASER ONLY", label);
            }
        }

        string K(int i) { return gm.HasKey(i) ? "*" : "-"; }

        string WeaponName()
        {
            if (player.weapon == 0) return "SWORD";
            if (player.weapon == 1) return "PISTOL";
            return "LASER";
        }

        void DrawSkillPanel()
        {
            Panel(0, 0, 1280, 720);
            Panel(390, 160, 500, 380);

            GUI.Label(new Rect(390, 180, 500, 40), "SKILL POINTS: " + gm.skillPoints, big);

            if (GUI.Button(new Rect(430, 250, 420, 46), ShieldText(), btn)) gm.UnlockShield();
            if (GUI.Button(new Rect(430, 306, 420, 46), LaserText(), btn)) gm.UnlockLaser();
            if (GUI.Button(new Rect(430, 362, 420, 46), SwordText(), btn)) gm.UnlockSword();

            bool forced = gm.forcedPanel && !player.hasLaser;
            if (forced)
            {
                GUI.Label(new Rect(390, 430, 500, 24), "Unlock LASER to leave this room.", label);
            }
            else
            {
                if (GUI.Button(new Rect(430, 452, 420, 44), "RESUME (TAB)", btn)) gm.CloseSkillPanel();
            }
        }

        string ShieldText()
        {
            if (player.hasShield) return "SHIELD  -  unlocked";
            return "SHIELD  (" + GameConfig.CostShield + " pts)  block charges +2";
        }

        string LaserText()
        {
            if (player.hasLaser) return "LASER  -  unlocked";
            return "LASER  (" + GameConfig.CostLaser + " pts)  breaks boss shield";
        }

        string SwordText()
        {
            if (player.swordUpgraded) return "SWORD+1  -  unlocked";
            return "SWORD+1  (" + GameConfig.CostSword + " pt)  damage +1";
        }

        void DrawDeath()
        {
            Panel(0, 0, 1280, 720);
            GUI.Label(new Rect(0, 320, 1280, 60), "YOU DIED", big);
        }

        void DrawVictory()
        {
            Panel(0, 0, 1280, 720);
            Panel(340, 200, 600, 300);
            GUI.Label(new Rect(340, 220, 600, 50), "VICTORY", big);

            int total = Mathf.FloorToInt(gm.ElapsedSeconds);
            GUI.Label(new Rect(340, 290, 600, 30),
                "Time  " + (total / 60) + ":" + (total % 60).ToString("00"), label);
            GUI.Label(new Rect(340, 320, 600, 30), "Skill points left  " + gm.skillPoints, label);

            if (GUI.Button(new Rect(440, 400, 400, 48), "PLAY AGAIN", btn))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }
}

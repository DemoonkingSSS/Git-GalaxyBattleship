using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace G91
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;

        public PlayerController player;
        public Vector3 spawnPoint = new Vector3(-8f, 0f, 0f);
        public float bossGateX = 66f;

        public int skillPoints;
        public bool[] keys = new bool[3];
        public bool skillPanelOpen;
        public bool forcedPanel;
        public bool victory;
        public bool dead;
        public float startTime;

        public int[] enemyKinds = new int[0];
        public Vector3[] enemyPositions = new Vector3[0];
        readonly List<GameObject> liveEnemies = new List<GameObject>();

        public bool Paused { get { return skillPanelOpen || victory || dead; } }

        void Awake()
        {
            Instance = this;
            startTime = Time.time;
        }

        void Start()
        {
            liveEnemies.Clear();
            var all = FindObjectsOfType<EnemyAI>();
            for (int i = 0; i < all.Length; i++) liveEnemies.Add(all[i].gameObject);
        }

        void Update()
        {
            if (Paused) return;

            if (player != null && !player.hasLaser && player.transform.position.x > bossGateX)
            {
                if (!forcedPanel)
                {
                    forcedPanel = true;
                    skillPoints = Mathf.Max(skillPoints, GameConfig.CostLaser);
                }
                if (!skillPanelOpen) OpenSkillPanel();
            }
        }

        // ---------- 资源 ----------
        public void AddSkillPoints(int n)
        {
            skillPoints += n;
        }

        public void AddKey(int index)
        {
            if (index >= 0 && index < keys.Length) keys[index] = true;
        }

        public bool HasKey(int index)
        {
            return index >= 0 && index < keys.Length && keys[index];
        }

        // ---------- 技能面板 ----------
        public void OpenSkillPanel()
        {
            skillPanelOpen = true;
            Time.timeScale = 0f;
        }

        public void CloseSkillPanel()
        {
            if (forcedPanel && player != null && !player.hasLaser) return;
            skillPanelOpen = false;
            Time.timeScale = 1f;
        }

        public bool UnlockShield()
        {
            if (player == null || player.hasShield || skillPoints < GameConfig.CostShield) return false;
            skillPoints -= GameConfig.CostShield;
            player.hasShield = true;
            return true;
        }

        public bool UnlockLaser()
        {
            if (player == null || player.hasLaser || skillPoints < GameConfig.CostLaser) return false;
            skillPoints -= GameConfig.CostLaser;
            player.hasLaser = true;
            return true;
        }

        public bool UnlockSword()
        {
            if (player == null || player.swordUpgraded || skillPoints < GameConfig.CostSword) return false;
            skillPoints -= GameConfig.CostSword;
            player.swordUpgraded = true;
            return true;
        }

        // ---------- 死亡与重生 ----------
        public void PlayerDied()
        {
            if (dead) return;
            dead = true;
            Time.timeScale = 0f;
            StartCoroutine(RespawnRoutine());
        }

        IEnumerator RespawnRoutine()
        {
            yield return new WaitForSecondsRealtime(0.6f);
            Time.timeScale = 1f;
            dead = false;

            if (player != null)
            {
                player.transform.position = spawnPoint;
                player.RestoreFull();
            }

            RespawnEnemies();
        }

        void RespawnEnemies()
        {
            for (int i = liveEnemies.Count - 1; i >= 0; i--)
            {
                if (liveEnemies[i] != null) Destroy(liveEnemies[i]);
            }
            liveEnemies.Clear();

            for (int i = 0; i < enemyPositions.Length; i++)
                SpawnEnemy((EnemyKind)enemyKinds[i], enemyPositions[i]);
        }

        public void RegisterEnemy(GameObject go)
        {
            if (go != null) liveEnemies.Add(go);
        }

        public void OnEnemyDead(EnemyAI ai)
        {
            if (ai != null && ai.kind == EnemyKind.Boss) Victory();
        }

        // ---------- 胜利 ----------
        public void Victory()
        {
            if (victory) return;
            victory = true;
            Time.timeScale = 0f;
        }

        public float ElapsedSeconds
        {
            get { return Time.time - startTime; }
        }

        // ---------- 生成器（编辑器与运行时共用） ----------
        public static GameObject SpawnEnemy(EnemyKind kind, Vector3 pos)
        {
            int hp; int dmg; float spd; float det; float wind; float gap; float size; Color col;

            if (kind == EnemyKind.Melee)
            {
                hp = GameConfig.MeleeHP; dmg = GameConfig.MeleeDamage; spd = GameConfig.MeleeSpeed;
                det = GameConfig.MeleeDetect; wind = GameConfig.MeleeWindup; gap = GameConfig.MeleeInterval;
                size = 0.9f; col = new Color(0.35f, 0.8f, 0.45f);
            }
            else if (kind == EnemyKind.Elite)
            {
                hp = GameConfig.EliteHP; dmg = GameConfig.EliteDamage; spd = GameConfig.EliteSpeed;
                det = GameConfig.EliteDetect; wind = GameConfig.EliteWindup; gap = GameConfig.EliteInterval;
                size = 1.3f; col = new Color(0.65f, 0.45f, 0.95f);
            }
            else
            {
                hp = GameConfig.BossHP; dmg = GameConfig.BossDamage; spd = GameConfig.BossSpeed;
                det = 12f; wind = GameConfig.BossWindup1; gap = GameConfig.BossInterval;
                size = 2.4f; col = new Color(0.85f, 0.25f, 0.25f);
            }

            var go = Factory.Box(kind.ToString(), pos, new Vector2(size, size), Color.white, "Enemy", 2);
            var enemySr = go.GetComponent<SpriteRenderer>();
            string art = kind == EnemyKind.Melee ? "melee" : kind == EnemyKind.Elite ? "elite" : "boss";
            enemySr.sprite = Factory.Load(art);
            // 像素图本身 16x16 / PPU 16 = 1 世界单位，放大到敌人尺寸
            go.transform.localScale = new Vector3(size, size, 1f);
            var col2 = go.AddComponent<BoxCollider2D>();
            col2.isTrigger = false;

            var rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            var h = go.AddComponent<Health>();
            if (kind == EnemyKind.Boss) h.Init(hp, GameConfig.BossShield, true);
            else h.Init(hp);

            var ai = go.AddComponent<EnemyAI>();
            ai.kind = kind;
            ai.damage = dmg;
            ai.speed = spd;
            ai.detect = det;
            ai.windup = wind;
            ai.interval = gap;

            if (Instance != null) Instance.RegisterEnemy(go);
            return go;
        }
    }
}

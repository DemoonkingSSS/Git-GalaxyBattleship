using System.Collections;
using UnityEngine;

namespace G91
{
    public class PlayerController : MonoBehaviour
    {
        public int maxHP = GameConfig.PlayerMaxHP;
        public int hp;

        public bool hasShield;
        public bool hasLaser;
        public bool swordUpgraded;

        public int weapon = 0;              // 0 剑 1 手枪 2 激光炮
        public int blockCharges = GameConfig.BlockCharges;
        public bool blocking;

        Rigidbody2D rb;
        SpriteRenderer sr;
        LineRenderer beam;
        Vector2 aim = Vector2.right;
        float nextAttackTime;
        float laserReadyTime;
        float invincibleUntil;
        float blockCooldownLeft;
        int lastHP;

        public bool Invincible { get { return Time.time < invincibleUntil; } }

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            sr = GetComponent<SpriteRenderer>();
            hp = maxHP;
            lastHP = hp;

            var beamGo = new GameObject("Beam");
            beamGo.transform.SetParent(transform, false);
            beam = beamGo.AddComponent<LineRenderer>();
            beam.material = new Material(Shader.Find("Sprites/Default"));
            beam.startWidth = 0.18f;
            beam.endWidth = 0.08f;
            beam.startColor = new Color(1f, 0.45f, 0.2f);
            beam.endColor = new Color(1f, 0.9f, 0.4f, 0.2f);
            beam.positionCount = 2;
            beam.enabled = false;
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm != null && gm.Paused) { if (rb != null) rb.velocity = Vector2.zero; return; }

            UpdateAim();
            HandleMove();

            // 滚轮循环切换已解锁武器（剑、手枪、激光炮）
            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) > 0.01f)
            {
                int dir = scroll > 0 ? 1 : -1;
                int cur = weapon;
                for (int i = 0; i < 3; i++)
                {
                    cur = (cur + dir + 3) % 3;
                    if (cur == 0 || cur == 1 || (cur == 2 && hasLaser)) { weapon = cur; break; }
                }
            }
            if (weapon == 2 && !hasLaser) weapon = 0;

            HandleBlock();

            if (Input.GetMouseButton(0) && Time.time >= nextAttackTime) Attack();

            if (hp != lastHP) lastHP = hp;
        }

        void UpdateAim()
        {
            var cam = Camera.main;
            if (cam == null) return;
            Vector3 m = cam.ScreenToWorldPoint(Input.mousePosition);
            Vector2 d = (Vector2)m - (Vector2)transform.position;
            if (d.sqrMagnitude > 0.01f) aim = d.normalized;
        }

        void HandleMove()
        {
            float x = 0f, y = 0f;
            if (Input.GetKey(KeyCode.A)) x -= 1f;
            if (Input.GetKey(KeyCode.D)) x += 1f;
            if (Input.GetKey(KeyCode.S)) y -= 1f;
            if (Input.GetKey(KeyCode.W)) y += 1f;
            Vector2 v = new Vector2(x, y);
            if (v.sqrMagnitude > 1f) v = v.normalized;
            rb.velocity = v * GameConfig.MoveSpeed;
        }

        void HandleBlock()
        {
            if (blockCooldownLeft > 0f)
            {
                blockCooldownLeft -= Time.deltaTime;
                if (blockCooldownLeft <= 0f) blockCharges = GameConfig.BlockCharges;
                blocking = false;
                return;
            }
            blocking = hasShield && blockCharges > 0 && Input.GetMouseButton(1);
            if (sr != null)
                sr.color = blocking ? new Color(0.75f, 0.88f, 1f) : Color.white;
        }

        void Attack()
        {
            if (weapon == 0) SwordAttack();
            else if (weapon == 1) GunAttack();
            else LaserAttack();
        }

        void SwordAttack()
        {
            nextAttackTime = Time.time + GameConfig.SwordCooldown;
            int dmg = GameConfig.SwordDamage + (swordUpgraded ? 1 : 0);
            float half = GameConfig.SwordAngle * 0.5f;

            var hits = Physics2D.OverlapCircleAll(transform.position, GameConfig.SwordRadius, LayerMask.GetMask("Enemy"));
            for (int i = 0; i < hits.Length; i++)
            {
                Vector2 to = (Vector2)hits[i].transform.position - (Vector2)transform.position;
                if (Vector2.Angle(aim, to) <= half)
                {
                    var h = hits[i].GetComponent<Health>();
                    if (h != null) h.Damage(dmg);
                }
            }
            StartCoroutine(SlashFlash());
        }

        IEnumerator SlashFlash()
        {
            var go = Factory.Box("Slash", transform.position + (Vector3)(aim * 0.9f), new Vector2(1.3f, 0.18f), new Color(1f, 1f, 1f, 0.8f), "Default", 5);
            Collider2D c = go.GetComponent<Collider2D>();
            if (c != null) c.enabled = false;
            go.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg);
            yield return new WaitForSeconds(0.07f);
            Destroy(go);
        }

        void GunAttack()
        {
            nextAttackTime = Time.time + GameConfig.GunCooldown;
            SpawnBullet(GameConfig.GunDamage, GameConfig.GunRange);
        }

        void SpawnBullet(int dmg, float range)
        {
            var go = Factory.Box("Bullet", transform.position + (Vector3)(aim * 0.5f), new Vector2(0.18f, 0.18f), new Color(1f, 0.9f, 0.35f), "Bullet", 4);
            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            var b = go.AddComponent<Bullet>();
            b.damage = dmg;
            b.range = range;
            b.speed = GameConfig.BulletSpeed;
            b.dir = aim;
        }

        void LaserAttack()
        {
            nextAttackTime = Time.time + GameConfig.LaserCooldown;
            laserReadyTime = Time.time;

            int mask = LayerMask.GetMask("Wall", "Enemy");
            RaycastHit2D hit = Physics2D.Raycast(transform.position, aim, GameConfig.LaserRange, mask);
            Vector2 end = hit.collider != null
                ? hit.point
                : (Vector2)transform.position + aim * GameConfig.LaserRange;

            if (hit.collider != null)
            {
                var h = hit.collider.GetComponent<Health>();
                if (h != null) h.Damage(GameConfig.LaserDamage, true);
            }

            StartCoroutine(BeamFlash(end));
        }

        IEnumerator BeamFlash(Vector2 end)
        {
            beam.SetPosition(0, transform.position);
            beam.SetPosition(1, end);
            beam.enabled = true;
            yield return new WaitForSeconds(0.12f);
            if (beam != null) beam.enabled = false;
        }

        public void TakeDamage(int dmg, Vector3 source)
        {
            if (Invincible || hp <= 0) return;

            if (blocking)
            {
                Vector2 from = ((Vector2)source - (Vector2)transform.position).normalized;
                if (Vector2.Angle(aim, from) <= GameConfig.BlockAngle * 0.5f)
                {
                    blockCharges--;
                    if (blockCharges <= 0) blockCooldownLeft = GameConfig.BlockCooldown;
                    invincibleUntil = Time.time + 0.15f;
                    StartCoroutine(HitFlash(new Color(0.6f, 0.9f, 1f)));
                    return;
                }
            }

            hp -= dmg;
            if (hp < 0) hp = 0;
            invincibleUntil = Time.time + GameConfig.InvincibleTime;
            StartCoroutine(HitFlash(new Color(1f, 0.35f, 0.35f)));

            if (hp <= 0 && GameManager.Instance != null) GameManager.Instance.PlayerDied();
        }

        IEnumerator HitFlash(Color c)
        {
            if (sr == null) yield break;
            Color old = sr.color;
            sr.color = c;
            yield return new WaitForSeconds(0.12f);
            if (sr != null) sr.color = old;
        }

        public void RestoreFull()
        {
            hp = maxHP;
            lastHP = hp;
            blockCharges = GameConfig.BlockCharges;
            blockCooldownLeft = 0f;
            invincibleUntil = Time.time + 1f;
        }
    }
}

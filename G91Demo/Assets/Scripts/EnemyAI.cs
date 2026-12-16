using System.Collections;
using UnityEngine;

namespace G91
{
    public enum EnemyKind { Melee, Elite, Boss }

    public class EnemyAI : MonoBehaviour
    {
        public EnemyKind kind = EnemyKind.Melee;
        public int damage = 1;
        public float speed = 2.2f;
        public float detect = 5f;
        public float windup = 0.5f;
        public float interval = 1.5f;

        Transform player;
        Health health;
        Rigidbody2D rb;
        SpriteRenderer sr;
        Color baseColor;
        float timer;
        float cooldown;
        bool windingUp;
        bool isSecondHit;
        int lastHP;

        void Awake()
        {
            health = GetComponent<Health>();
            rb = GetComponent<Rigidbody2D>();
            sr = GetComponent<SpriteRenderer>();
            if (sr != null) baseColor = sr.color;
            if (health != null)
            {
                health.onDeath = OnDeath;
                lastHP = health.hp;
            }
        }

        float Reach()
        {
            float mine = 0.6f;
            var c = GetComponent<Collider2D>();
            if (c != null) mine = Mathf.Max(c.bounds.size.x, c.bounds.size.y) * 0.5f;

            float theirs = 0.6f;
            var pc = GameObject.FindWithTag("Player");
            if (pc != null)
            {
                var cc = pc.GetComponent<Collider2D>();
                if (cc != null) theirs = Mathf.Max(cc.bounds.size.x, cc.bounds.size.y) * 0.5f;
            }
            return mine + theirs + 0.25f;
        }

        void Update()
        {
            if (health == null) return;
            if (GameManager.Instance != null && GameManager.Instance.Paused) return;

            if (health.hp != lastHP)
            {
                lastHP = health.hp;
                StartCoroutine(HitFlash());
            }

            if (player == null)
            {
                var p = GameObject.FindWithTag("Player");
                if (p != null) player = p.transform;
                if (player == null) return;
            }

            if (cooldown > 0f) cooldown -= Time.deltaTime;

            if (windingUp)
            {
                timer -= Time.deltaTime;
                if (timer <= 0f)
                {
                    windingUp = false;
                    if (sr != null) sr.color = baseColor;
                    ResolveAttack();
                }
                return;
            }

            float dist = Vector2.Distance(transform.position, player.position);
            float reach = Reach();

            if (dist <= reach && cooldown <= 0f)
            {
                windingUp = true;
                timer = windup;
                rb.velocity = Vector2.zero;
                if (sr != null) sr.color = Color.Lerp(baseColor, new Color(1f, 0.3f, 0.25f), 0.65f);
                return;
            }

            if (dist <= detect && dist > reach * 0.85f)
            {
                Vector2 dir = ((Vector2)player.position - (Vector2)transform.position).normalized;
                rb.velocity = dir * speed;
            }
            else
            {
                rb.velocity = Vector2.zero;
            }
        }

        void ResolveAttack()
        {
            if (player != null)
            {
                float dist = Vector2.Distance(transform.position, player.position);
                if (dist <= Reach() * 1.15f)
                {
                    var pc = player.GetComponent<PlayerController>();
                    if (pc != null) pc.TakeDamage(damage, transform.position);
                }
            }

            if (kind == EnemyKind.Boss && !isSecondHit)
            {
                isSecondHit = true;
                StartCoroutine(SecondHit());
            }
            else
            {
                isSecondHit = false;
                cooldown = interval;
            }
        }

        IEnumerator SecondHit()
        {
            yield return new WaitForSeconds(GameConfig.BossComboGap);
            if (health == null || health.hp <= 0) yield break;
            windingUp = true;
            timer = GameConfig.BossWindup2;
            rb.velocity = Vector2.zero;
            if (sr != null) sr.color = Color.Lerp(baseColor, new Color(1f, 0.3f, 0.25f), 0.65f);
        }

        IEnumerator HitFlash()
        {
            if (sr == null) yield break;
            Color c = sr.color;
            sr.color = Color.white;
            yield return new WaitForSeconds(0.06f);
            if (sr != null) sr.color = c;
        }

        void OnDeath()
        {
            if (GameManager.Instance != null) GameManager.Instance.OnEnemyDead(this);
            Destroy(gameObject);
        }
    }
}

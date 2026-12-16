using UnityEngine;

namespace G91
{
    public class Bullet : MonoBehaviour
    {
        public int damage = 1;
        public float speed = 20f;
        public float range = 8f;
        public Vector2 dir = Vector2.right;

        float traveled;
        int hitMask;

        void Start()
        {
            hitMask = LayerMask.GetMask("Wall", "Enemy");
            transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
        }

        void Update()
        {
            float step = speed * Time.deltaTime;
            Vector2 from = transform.position;
            Vector2 to = from + dir * step;

            RaycastHit2D hit = Physics2D.Linecast(from, to, hitMask);
            if (hit.collider != null)
            {
                var hp = hit.collider.GetComponent<Health>();
                if (hp != null) hp.Damage(damage);
                Destroy(gameObject);
                return;
            }

            transform.position = to;
            traveled += step;
            if (traveled >= range) Destroy(gameObject);
        }
    }
}

using UnityEngine;

namespace G91
{
    public enum PickupKind { SkillPoint, Key }

    public class Pickup : MonoBehaviour
    {
        public PickupKind kind = PickupKind.SkillPoint;
        public int keyIndex = 0;   // 0 红 1 黄 2 蓝
        public int amount = 1;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<PlayerController>() == null) return;
            var gm = GameManager.Instance;
            if (gm == null) return;

            if (kind == PickupKind.SkillPoint) gm.AddSkillPoints(amount);
            else gm.AddKey(keyIndex);

            Destroy(gameObject);
        }
    }
}

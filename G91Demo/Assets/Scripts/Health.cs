using UnityEngine;

namespace G91
{
    public class Health : MonoBehaviour
    {
        public int maxHP = 3;
        public int hp = 3;
        public int shield = 0;
        public bool laserOnlyShield = false;
        public System.Action onDeath;
        public System.Action onShieldChange;

        public void Init(int max, int shieldHp = 0, bool laserOnly = false)
        {
            maxHP = max;
            hp = max;
            shield = shieldHp;
            laserOnlyShield = laserOnly;
        }

        /// 返回 true 表示伤害生效；false 表示被护盾完全免疫。
        public bool Damage(int amount, bool isLaser = false)
        {
            if (shield > 0)
            {
                if (laserOnlyShield && !isLaser) return false;
                shield -= amount;
                if (shield < 0) shield = 0;
                if (onShieldChange != null) onShieldChange();
                return true;
            }
            hp -= amount;
            if (hp < 0) hp = 0;
            if (hp == 0 && onDeath != null) onDeath();
            return true;
        }
    }
}

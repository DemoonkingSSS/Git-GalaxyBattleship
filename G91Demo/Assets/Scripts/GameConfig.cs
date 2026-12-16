namespace G91
{
    /// 全部数值集中在这里，改数只动本文件。
    public static class GameConfig
    {
        // 玩家
        public const int PlayerMaxHP = 5;
        public const float MoveSpeed = 5f;
        public const float InvincibleTime = 0.8f;

        // 剑
        public const int SwordDamage = 2;
        public const float SwordAngle = 120f;   // 总角
        public const float SwordRadius = 1.6f;
        public const float SwordCooldown = 0.5f;

        // 手枪
        public const int GunDamage = 2;
        public const float GunRange = 8f;
        public const float GunCooldown = 0.5f;
        public const float BulletSpeed = 20f;

        // 激光炮
        public const int LaserDamage = 10;
        public const float LaserRange = 10f;
        public const float LaserCooldown = 8f;

        // 格挡
        public const int BlockCharges = 2;
        public const float BlockCooldown = 5f;
        public const float BlockAngle = 180f;

        // 近战小怪
        public const int MeleeHP = 3;
        public const int MeleeDamage = 1;
        public const float MeleeSpeed = 2.2f;
        public const float MeleeDetect = 5f;
        public const float MeleeWindup = 0.5f;
        public const float MeleeInterval = 1.5f;

        // 精英
        public const int EliteHP = 8;
        public const int EliteDamage = 2;
        public const float EliteSpeed = 2.8f;
        public const float EliteDetect = 7f;
        public const float EliteWindup = 0.7f;
        public const float EliteInterval = 2.0f;

        // Boss
        public const int BossHP = 20;
        public const int BossShield = 20;
        public const int BossDamage = 1;
        public const float BossSpeed = 3f;
        public const float BossWindup1 = 0.7f;
        public const float BossWindup2 = 0.4f;
        public const float BossComboGap = 1.2f;
        public const float BossInterval = 2.2f;

        // 技能点
        public const int CostShield = 2;
        public const int CostLaser = 3;
        public const int CostSword = 1;
        public const int PointsRoomB = 3;
        public const int PointsRoomC = 3;

        // 敌人攻击距离
        public const float AttackRange = 1.4f;
    }
}

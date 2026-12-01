using EFT.InventoryLogic;

namespace LootPerSlotTag
{
    /// <summary>
    /// 子弹穿透力的读取（4.1.6 新增功能）。
    ///
    /// ==================================================================
    /// 类型关系（已反编译核对）：
    ///   EFT.InventoryLogic.Ammo : StackableItem : Item
    ///   EFT.InventoryLogic.Rocket : Ammo            （RPG 火箭弹，如 patron_725）
    ///   Ammo.PenetrationPower  = public int（Ammo.cs:218）
    ///       => base.GetTemplate&lt;AmmoTemplate&gt;().PenetrationPower
    ///   AmmoTemplate.PenetrationPower = public int，默认 40
    ///
    /// 实测 items.json（parent = Ammo 的 208 种）：
    ///   穿透力范围 0 ~ 115；分布 0-9:56 / 10-19:49 / 20-29:31 / 30-39:32
    ///                        / 40-49:21 / 50-59:9 / 60+:10
    ///
    /// ⚠️ 因为 <c>Rocket : Ammo</c>，用 <c>item is Ammo</c> 判断会把 RPG 火箭弹
    ///    也算成子弹（穿透 100 -> 6 级）。这是刻意保留的（用户已确认）。
    ///
    /// 「穿透等级」怎么来：由 <see cref="AmmoPenetrationConfig.GetLevel"/> 按
    /// 配置里的 6 个阈值（默认 10/20/30/40/50/60）映射到 1~6 级 ——
    /// 语义是「这发子弹能击穿的最高护甲等级」，所以颜色和护甲一一对应：
    /// **红色子弹 = 能打穿红色护甲**。
    /// </summary>
    public static class AmmoPenetration
    {
        /// <summary>子弹的穿透力；不是子弹（或取不到）返回 0。</summary>
        public static int GetPenetrationPower(Item item)
        {
            Ammo ammo = item as Ammo;
            if (ammo == null)
            {
                return 0;
            }

            try
            {
                return ammo.PenetrationPower;
            }
            catch
            {
                // 模板缺字段之类的异常都当作 0，不影响其它功能
                return 0;
            }
        }
    }
}

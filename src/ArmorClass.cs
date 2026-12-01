using EFT.InventoryLogic;

namespace LootPerSlotTag
{
    /// <summary>
    /// 护甲等级（ArmorClass）的读取。
    ///
    /// ==================================================================
    /// ⚠️ 4.1.6（Tarkov 0.16.9）的关键变化：**防弹衣本体是 0 级**
    ///
    /// 0.16 把防弹衣改成了「插板载体」，真实等级挂在插入的软甲 / 插板上。
    /// 实测 items.json：
    ///     item_equipment_armor_paca_twitch   -> armorClass 0   （PACA 本体）
    ///     paca_level2_soft_armor_front       -> armorClass 2   （PACA 软甲）
    ///     item_equipment_armor_6b13_flora    -> armorClass 0   （6B13 本体）
    ///     6b13_level2_soft_armor_front       -> armorClass 2   （6B13 软甲）
    ///     helmet_altyn_face_shield           -> armorClass 5   （Altyn 面罩）
    ///
    /// 所以**只读物品自身的等级会把防弹衣全部跳过**，必须把内部件一起算。
    ///
    /// 等级分布（452 件）：1级 13 / 2级 128 / 3级 198 / 4级 67 / 5级 26 / 6级 18
    /// （另有 2 件开发用物品是 10 级，会被夹到 6 级）
    ///
    /// ==================================================================
    /// 算法：遍历 item.GetMergedItemContent()（= 会和本体一起卖掉的那部分，
    ///       含插槽里的软甲 / 插板 / 面罩），取所有 ArmorComponent.ArmorClass 的最大值。
    ///       · 头盔     = 本体 + 面罩
    ///       · 防弹衣   = 本体(0) + 内部软甲/插板  -> 得到真实等级
    ///       · 单独插板 = 自身
    ///       返回 0 表示不是护甲。
    ///
    /// 类型关系（已反编译核对）：
    ///   EFT.InventoryLogic.ArmorComponent : ItemComponent          （ArmorClass 1~6）
    ///   EFT.InventoryLogic.CompositeArmorComponent : ArmorComponent
    ///   Item.GetItemComponent&lt;T&gt;() 用 `as T` 匹配，所以 CompositeArmorComponent
    ///   也能被 ArmorComponent 拿到。
    /// </summary>
    public static class ArmorClass
    {
        public const int MinLevel = 1;
        public const int MaxLevel = 6;

        /// <summary>物品的护甲等级；0 = 不是护甲。</summary>
        public static int Get(Item item)
        {
            if (item == null)
            {
                return 0;
            }

            int best = 0;
            try
            {
                foreach (Item sub in item.GetMergedItemContent())
                {
                    if (sub == null)
                    {
                        continue;
                    }

                    ArmorComponent armor = sub.GetItemComponent<ArmorComponent>();
                    if (armor == null)
                    {
                        continue;
                    }

                    int cls = armor.ArmorClass;
                    if (cls > best)
                    {
                        best = cls;
                    }
                }
            }
            catch
            {
                // 任何异常都当作「不是护甲」，不影响其它功能
            }

            return best;
        }

        /// <summary>把等级夹到 1~6；&lt;1 返回 0（表示不是护甲），&gt;6 按最高档处理。</summary>
        public static int Clamp(int armorClass)
        {
            if (armorClass < MinLevel)
            {
                return 0;
            }
            return armorClass > MaxLevel ? MaxLevel : armorClass;
        }
    }
}

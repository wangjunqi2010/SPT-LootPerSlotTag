using System;
using System.Collections.Generic;
using System.Text;
using EFT.InventoryLogic;

namespace LootPerSlotTag
{
    /// <summary>
    /// 单格价值计算。
    ///
    /// 口径与游戏客户端一致：
    ///   1. 物品总价 = Σ(本体 + 已装配件 + 弹匣内弹药 …) 的 handbook 基准价 × 堆叠数
    ///      —— 用 GetMergedItemContent()，即"会和父物品一起卖掉"的那部分；
    ///         背包/弹挂里的格子内容物不算（那些是单独卖的）。
    ///   2. 收购价   = 物品总价 × traderPriceCoefficient
    ///   3. 单格价值 = 收购价 ÷ 占用格数
    ///
    /// 4.1.6 适配说明（Tarkov 0.16.9.5）：
    ///   - 格数返回值 GStruct23 → IntVec2（全局命名空间结构体，字段仍是 .X / .Y）
    ///   - Item.GetMergedItemContent() 现在定义在 EFT.InventoryLogic.ItemExtensions（扩展方法），
    ///     需要 using EFT.InventoryLogic;（本文件已有）
    ///   - Item.TemplateId 由 string 变成 MongoID，查价格表前显式 ToString()
    /// </summary>
    public static class ValueCalculator
    {
        /// <summary>物品当前实际占用的格子数（考虑折叠 / 配件扩展）。</summary>
        public static int GetCellCount(Item item)
        {
            if (item == null)
            {
                return 1;
            }

            int cells = 0;
            try
            {
                // 4.1.6：返回类型是 IntVec2（全局命名空间），不再是 GStruct23
                IntVec2 size = item.CalculateCellSize();
                cells = size.X * size.Y;
            }
            catch
            {
                // 忽略，走模板尺寸兜底
            }

            if (cells <= 0)
            {
                try
                {
                    if (item.Template != null)
                    {
                        cells = item.Template.Width * item.Template.Height;
                    }
                }
                catch
                {
                    cells = 0;
                }
            }

            return cells < 1 ? 1 : cells;
        }

        /// <summary>物品总价（本体 + 会一起卖出的部件）。</summary>
        public static bool TryGetTotalValue(Item item, out double total)
        {
            total = 0;
            if (item == null)
            {
                return false;
            }

            bool anyKnown = false;
            try
            {
                foreach (Item sub in item.GetMergedItemContent())
                {
                    if (sub == null)
                    {
                        continue;
                    }

                    double unit;
                    // 4.1.6：TemplateId 是 MongoID，显式转 string 再查表
                    if (!PriceTable.TryGet(sub.TemplateId.ToString(), out unit))
                    {
                        continue;
                    }

                    int count = sub.StackObjectsCount;
                    if (count < 1)
                    {
                        count = 1;
                    }

                    total += unit * count;
                    anyKnown = true;
                }
            }
            catch
            {
                return false;
            }

            return anyKnown && total > 0;
        }

        /// <summary>
        /// 卖给商人的总价 = 物品总价（本体 + 会一起卖出的部件，含堆叠数）× 商人收购系数。
        ///
        /// 麻瓜商人（MG-MOD）的 buy_price_coef = 0，所以系数 1.0 —— 拿到的就是
        /// handbook 基准价全额，和 <see cref="TryGetTotalValue"/> 的结果一样。
        ///
        /// 口径与 <see cref="TryGetPerSlotValue"/> 完全一致：
        ///   · 含堆叠数     —— 60 发子弹 = 60 × 单价
        ///   · 含配件组合   —— 本体 + 一起卖出的配件 / 弹匣内弹药 / 内置插板
        ///   · **不含耐久折扣** —— 带耐久的装备按满耐久估值（和单格价口径保持一致）
        ///
        /// 返回 false 表示该物品没有可用价格。
        /// </summary>
        public static bool TryGetTraderSellPrice(Item item, out double total)
        {
            total = 0;

            double raw;
            if (!TryGetTotalValue(item, out raw))
            {
                return false;
            }

            ModConfig cfg = ModConfig.Current;
            double coefficient = (cfg != null) ? cfg.TraderPriceCoefficient : 1.0;
            if (coefficient <= 0)
            {
                coefficient = 1.0;
            }

            total = raw * coefficient;
            return total > 0;
        }

        /// <summary>单格价值。返回 false 表示该物品没有可用价格（不做标记）。</summary>
        public static bool TryGetPerSlotValue(Item item, out double perSlot)
        {
            perSlot = 0;

            double total;
            if (!TryGetTotalValue(item, out total))
            {
                return false;
            }

            perSlot = total / GetCellCount(item) * ModConfig.Current.TraderPriceCoefficient;
            return true;
        }

        /// <summary>命中的分级下标（Tiers 已按单格价值降序排列）；-1 表示不达标。</summary>
        public static int GetTierIndex(Item item)
        {
            double perSlot;
            if (!TryGetPerSlotValue(item, out perSlot))
            {
                return -1;
            }

            List<ValueTier> tiers = ModConfig.Current.Tiers;
            for (int i = 0; i < tiers.Count; i++)
            {
                if (perSlot >= tiers[i].MinPerSlotValue)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>调试用：把一件物品的计算过程拼成一行文本。</summary>
        public static string Describe(Item item)
        {
            if (item == null)
            {
                return "<null>";
            }

            double total;
            bool ok = TryGetTotalValue(item, out total);
            double perSlot;
            bool okSlot = TryGetPerSlotValue(item, out perSlot);
            int tier = GetTierIndex(item);

            StringBuilder sb = new StringBuilder();
            sb.Append(item.TemplateId);
            sb.Append(" x").Append(item.StackObjectsCount);
            sb.Append(" cells=").Append(GetCellCount(item));
            sb.Append(" total=").Append(ok ? total.ToString("0") : "?");
            sb.Append(" perSlot=").Append(okSlot ? perSlot.ToString("0") : "?");
            sb.Append(" tier=").Append(tier);
            return sb.ToString();
        }
    }
}

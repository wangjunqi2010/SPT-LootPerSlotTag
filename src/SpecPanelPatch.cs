using System;
using System.Globalization;
using System.Text;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;

namespace LootPerSlotTag
{
    /// <summary>
    /// 悬停提示：在物品信息面板的「重量」那一行后面追加
    /// 「卖给麻瓜商人的总价」和「单格价值」。
    ///
    /// 显示效果（重量行）：
    ///     1.23 kg  |  麻瓜 1,234,567 ₽  |  单格 30,864 ₽
    ///
    /// 价格口径（详见 ValueCalculator.TryGetTraderSellPrice）：
    ///   · 含堆叠数     —— 60 发子弹 = 60 × 单价
    ///   · 含配件组合   —— 本体 + 一起卖出的配件 / 弹匣内弹药 / 内置插板
    ///   · 不含耐久折扣 —— 带耐久的装备按满耐久估值（与单格价口径一致）
    ///
    /// 两个数字各自有开关：
    ///   showTraderPriceOnTooltip —— 控制「麻瓜 XXX ₽」
    ///   showPerSlotOnTooltip     —— 控制「单格 XXX ₽」
    ///
    /// 挂点：ItemSpecificationPanel.method_1()（4.1.6 里**名字没变**，仍是私有方法，
    ///       Show() 末尾调用，负责刷新 ItemInfoWindowLabels 的标题 / 类别 / 描述 / 重量四行）。
    ///
    /// ==================================================================
    /// 4.1.6 适配（Tarkov 0.16.9.5）—— 这里比 3.7.1 更简单了：
    ///   - 物品字段 item_0 -> _item（private），注入名 ____item
    ///   - 标签字段 _itemLabels（**已变成 public**），注入名 ____itemLabels
    ///   - 重量文本 _weightText（**已变成 public** CustomTextMeshProUGUI），
    ///     并且 ItemInfoWindowLabels 提供了公开方法 SetWeightText(string)
    ///     → 原来那套"反射找字段再改 .text"的代码可以整个删掉
    /// </summary>
    [HarmonyPatch(typeof(ItemSpecificationPanel), "method_1")]
    internal static class SpecPanelPatch
    {
        private const string TraderMarker = "  |  麻瓜 ";
        private const string PerSlotMarker = "  |  单格 ";
        private const string Currency = " ₽";

        private static bool _errorLogged;

        private static void Postfix(Item ____item, ItemInfoWindowLabels ____itemLabels)
        {
            try
            {
                ModConfig cfg = ModConfig.Current;
                if (cfg == null)
                {
                    return;
                }

                bool wantTrader = cfg.ShowTraderPriceOnTooltip;
                bool wantPerSlot = cfg.ShowPerSlotOnTooltip;
                if (!wantTrader && !wantPerSlot)
                {
                    return;
                }

                if (____item == null || ____itemLabels == null)
                {
                    return;
                }

                if (____itemLabels._weightText == null)
                {
                    return;
                }

                string current = ____itemLabels._weightText.text;
                if (current == null)
                {
                    current = string.Empty;
                }

                // 面板是复用的：Show() -> method_1() 会先把重量文本重置成 "x kg"，
                // 所以正常不会累积；这里的判断只是兜底，防止别处重复调用叠字。
                if (current.Contains(TraderMarker) || current.Contains(PerSlotMarker))
                {
                    return;
                }

                double traderPrice;
                bool hasTrader = ValueCalculator.TryGetTraderSellPrice(____item, out traderPrice);

                double perSlot;
                bool hasPerSlot = ValueCalculator.TryGetPerSlotValue(____item, out perSlot);

                if (!hasTrader && !hasPerSlot)
                {
                    return;
                }

                StringBuilder sb = new StringBuilder(current);
                if (wantTrader && hasTrader)
                {
                    sb.Append(TraderMarker).Append(FormatMoney(traderPrice)).Append(Currency);
                }
                if (wantPerSlot && hasPerSlot)
                {
                    sb.Append(PerSlotMarker).Append(FormatMoney(perSlot)).Append(Currency);
                }

                ____itemLabels.SetWeightText(sb.ToString());
            }
            catch (Exception e)
            {
                if (!_errorLogged)
                {
                    _errorLogged = true;
                    if (LootPerSlotTagPlugin.Log != null)
                    {
                        LootPerSlotTagPlugin.Log.LogError("[LPS] 悬停数值注入失败（后续不再重复记录）：" + e);
                    }
                }
            }
        }

        /// <summary>
        /// 金额格式化：四舍五入到整数 + 千分位（1,234,567）。
        /// 固定用 InvariantCulture，避免被系统区域设置改成别的分隔符。
        /// </summary>
        private static string FormatMoney(double value)
        {
            if (value < 0)
            {
                value = 0;
            }
            return value.ToString("N0", CultureInfo.InvariantCulture);
        }
    }
}

using System;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace LootPerSlotTag
{
    /// <summary>
    /// 核心视觉标记。
    ///
    /// 挂点：ItemView.UpdateColor()（4.1.6 里仍是 public，ItemView.cs:809）
    ///     public void UpdateColor()
    ///     {
    ///         this.ColorPanel.color = ((this.Highlighted || this.HighlightedGlobally)
    ///             ? this.SelectedColor : this.BackgroundColor);
    ///     }
    ///
    /// 为什么选这里：UpdateStaticInfo()（:541）和 GridItemView.UpdateInfo() 末尾都会调用它，
    /// 在这一个点上覆盖，所有刷新路径都能覆盖到。
    ///
    /// 覆盖条件（四条都满足才改色）：
    ///   1. 不是悬停 / 全局高亮态（Highlighted、HighlightedGlobally 都为 false）
    ///      —— 这样鼠标划过时的白色高亮、任务物品高亮都照常工作；
    ///   2. 不是自己的装备（见 PlayerInventory.IsOwnItem；除非配置里开了 markOwnItems）
    ///      —— 装备 / 弹挂 / 背包 / 口袋 / 安全箱不标，但仓库（Stash）照常标；
    ///   3. 面板当前色 == 背景色 —— 说明没有别的状态（搜索动画等）在接管颜色；
    ///   4. 物品单格价值命中了某个分级。
    ///
    /// ==================================================================
    /// 4.1.6 适配（Tarkov 0.16.9.5）：
    ///   - 悬停标志字段 bool_4 -> Highlighted（仍是 private bool，ItemView.cs:1249）
    ///   - ItemController 字段类型 TraderControllerClass -> ItemController
    ///   - 其余可用字段全部不变：ColorPanel(public Image) / BackgroundColor(protected Color)
    ///     / SelectedColor / HighlightedGlobally / ItemOwner(IItemOwner) / Item(public)
    ///     / IsSearched(public)
    /// </summary>
    [HarmonyPatch(typeof(ItemView), "UpdateColor")]
    internal static class ItemViewColorPatch
    {
        private static int _loggedMarks;
        private static bool _errorLogged;
        private static bool _diagnosed;

        private static void Postfix(
            ItemView __instance,
            Image ___ColorPanel,
            Color ___BackgroundColor,
            bool ___Highlighted,
            bool ___HighlightedGlobally,
            IItemOwner ___ItemOwner,
            ItemController ___ItemController)
        {
            try
            {
                ModConfig cfg = ModConfig.Current;
                if (cfg == null || !cfg.Enabled)
                {
                    return;
                }

                if (___ColorPanel == null)
                {
                    return;
                }

                // 第一次给物品着色时打一行诊断，方便排查归属判断
                if (!_diagnosed)
                {
                    _diagnosed = true;
                    if (LootPerSlotTagPlugin.Log != null)
                    {
                        LootPerSlotTagPlugin.Log.LogInfo("[LPS] 诊断：" + PlayerInventory.Diagnose());
                    }
                }

                // 悬停 / 全局高亮：保持游戏原色
                if (___Highlighted || ___HighlightedGlobally)
                {
                    return;
                }

                // 只在战局内生效（藏身处虽然也有 GameWorld，但不算战局）
                if (cfg.ApplyInRaidOnly && !PlayerInventory.IsInRaid)
                {
                    return;
                }

                Item item = __instance.Item;
                if (item == null)
                {
                    return;
                }

                // 自己身上 / 包里的装备不标 —— 已经拿到了，标了只是干扰视线。
                // 仓库不在此列，会照常标色。想看装备的话把配置里 markOwnItems 打开。
                if (!cfg.MarkOwnItems && PlayerInventory.IsOwnItem(item, ___ItemOwner, ___ItemController))
                {
                    return;
                }

                // 未鉴定的物品默认不剧透
                if (!cfg.HighlightUnexaminedItems && !__instance.IsSearched)
                {
                    return;
                }

                // 有别的状态在接管颜色（搜索动画等）就不插手
                if (!SameColor(___ColorPanel.color, ___BackgroundColor))
                {
                    return;
                }

                int tier = ValueCalculator.GetTierIndex(item);
                if (tier < 0 || tier >= cfg.Tiers.Count)
                {
                    return;
                }

                ___ColorPanel.color = cfg.Tiers[tier].ResolvedColor;

                if (_loggedMarks < 20 && LootPerSlotTagPlugin.Log != null)
                {
                    _loggedMarks++;
                    LootPerSlotTagPlugin.Log.LogInfo(string.Format(
                        "[LPS] 标记[{0}] {1}", cfg.Tiers[tier].Name, ValueCalculator.Describe(item)));
                }
            }
            catch (Exception e)
            {
                if (!_errorLogged)
                {
                    _errorLogged = true;
                    if (LootPerSlotTagPlugin.Log != null)
                    {
                        LootPerSlotTagPlugin.Log.LogError("[LPS] 着色异常（后续不再重复记录）：" + e);
                    }
                }
            }
        }

        private static bool SameColor(Color a, Color b)
        {
            const float eps = 0.004f;
            return Mathf.Abs(a.r - b.r) < eps
                && Mathf.Abs(a.g - b.g) < eps
                && Mathf.Abs(a.b - b.b) < eps
                && Mathf.Abs(a.a - b.a) < eps;
        }
    }
}

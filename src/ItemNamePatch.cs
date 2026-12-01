using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace LootPerSlotTag
{
    /// <summary>
    /// 等级 → 物品名称着色 + 追加等级文字（4.1.6 新增功能）。
    ///
    /// 两类等级：
    ///   · 护甲等级 —— 防弹衣 / 头盔 / 弹挂甲 / 面罩 / 单独插板（<see cref="ArmorClass"/>）
    ///   · 子弹穿透等级 —— 含义是「能击穿的最高护甲等级」（<see cref="AmmoPenetration"/>）
    /// 两者共用 1~6 档和同一套六档配色，但各自有独立的配置块与等级文字格式。
    ///
    /// 为什么用「名称」而不是「背景」：背景色已经被「单格价值」占用，
    /// 两个功能共用会互相覆盖。名称色是独立通道 —— 游戏从不改这两个标签的 color，
    /// 所以不会和任何原版逻辑打架。
    ///
    /// 挂点 1：GridItemView.UpdateItemName()（public，内部 Caption.text = GetItemName(...)）
    ///   —— 格子 / 列表里的物品名称
    /// 挂点 2：ItemSpecificationPanel.method_0()（内部 _itemLabels.SetCaptionText(ItemName)）
    ///   —— 悬停信息面板的标题
    ///
    /// 覆盖条件与 ItemViewColorPatch 保持一致：
    ///   · applyInRaidOnly 时只在战局内
    ///   · 未鉴定物品不标（除非 highlightUnexaminedItems）
    ///   · 自己的装备不标（除非 markOwnItems）
    ///   · 等级 >= 1 才上色，否则还原成原色
    ///
    /// ⚠️ GridItemView 是**对象池复用**的：同一个 Caption 会依次显示不同物品。
    ///    所以「不是护甲」时必须把颜色还原成原始色，否则上一件护甲的等级色会留在
    ///    下一件普通物品上。原始色用 ConditionalWeakTable 按标签记住（游戏从不改它）。
    ///
    /// ⚠️ 注册方式：这两个补丁类之所以做成**嵌套类**，是为了绕开
    ///    `HarmonyPatch(Type, string)` 与 `HarmonyPatch(string, params Type[])` 的
    ///    构造函数重载歧义。代价是**不能用 `harmony.PatchAll(typeof(ItemNamePatch))` 注册**
    ///    —— HarmonyX 的 `PatchAll(Type)` 只找该类型「自己声明」的方法，不递归嵌套类型。
    ///    必须用 `harmony.PatchAll(Assembly.GetExecutingAssembly())`（见 Plugin.cs）。
    /// </summary>
    internal static class ItemNamePatch
    {
        private static bool _errorLogged;
        private static int _loggedMarks;

        private sealed class ColorBox
        {
            public Color Value;
        }

        private static readonly ConditionalWeakTable<TMP_Text, ColorBox> Originals =
            new ConditionalWeakTable<TMP_Text, ColorBox>();

        // ===== 挂点 1：格子 / 列表里的物品名称 =====
        [HarmonyPatch(typeof(GridItemView), "UpdateItemName")]
        internal static class GridCaption
        {
            private static void Postfix(
                GridItemView __instance,
                IItemOwner ___ItemOwner,
                ItemController ___ItemController)
            {
                try
                {
                    if (__instance == null || __instance.Caption == null)
                    {
                        return;
                    }

                    Apply(__instance.Caption, __instance.Item, __instance.IsSearched,
                        ___ItemOwner, ___ItemController);
                }
                catch (Exception e)
                {
                    LogOnce(e);
                }
            }
        }

        // ===== 挂点 2：悬停信息面板的标题 =====
        [HarmonyPatch(typeof(ItemSpecificationPanel), "method_0")]
        internal static class TooltipCaption
        {
            private static void Postfix(
                Item ____item,
                ItemInfoWindowLabels ____itemLabels,
                IItemOwner ____itemOwner,
                ItemController ____itemController)
            {
                try
                {
                    if (____itemLabels == null || ____itemLabels._caption == null)
                    {
                        return;
                    }

                    // 与 ItemView.IsSearched 同一套判定
                    bool examined = ____item == null
                                    || ____itemController == null
                                    || ____itemController.Examined(____item);

                    Apply(____itemLabels._caption, ____item, examined,
                        ____itemOwner, ____itemController);
                }
                catch (Exception e)
                {
                    LogOnce(e);
                }
            }
        }

        // =====================================================================

        private static void Apply(TMP_Text label, Item item, bool examined,
            IItemOwner owner, ItemController controller)
        {
            Color original = GetOriginal(label);

            ModConfig cfg = ModConfig.Current;

            // 「本次是否允许标记」的公共条件 —— 跟单格价值 / 护甲那套完全一致
            bool allowed = cfg != null && cfg.Enabled && item != null
                           && (!cfg.ApplyInRaidOnly || PlayerInventory.IsInRaid)
                           && (cfg.HighlightUnexaminedItems || examined)
                           && (cfg.MarkOwnItems || !PlayerInventory.IsOwnItem(item, owner, controller));

            if (allowed && item is Ammo)
            {
                // 子弹 -> 穿透等级（1~6，含义是「能击穿的最高护甲等级」）
                AmmoPenetrationConfig apc = cfg.AmmoPenetrationColoring;
                if (apc != null && apc.Enabled && apc.ShowOnName)
                {
                    int ammoLevel = apc.GetLevel(AmmoPenetration.GetPenetrationPower(item));
                    if (ammoLevel >= ArmorClass.MinLevel)
                    {
                        Mark(label, apc, ammoLevel, "穿透", item);
                        return;
                    }
                }
            }
            else if (allowed)
            {
                // 其它物品 -> 护甲等级（防弹衣 / 头盔 / 弹挂甲 / 面罩 / 插板）
                ArmorClassConfig acc = cfg.ArmorClassColoring;
                if (acc != null && acc.Enabled && acc.ShowOnName)
                {
                    int armorLevel = ArmorClass.Clamp(ArmorClass.Get(item));
                    if (armorLevel >= ArmorClass.MinLevel)
                    {
                        Mark(label, acc, armorLevel, "护甲", item);
                        return;
                    }
                }
            }

            // 不是护甲 / 子弹（或对应功能关掉、条件不满足）-> 还原原始色
            label.color = original;
        }

        /// <summary>给标签上色 + 追加等级文字。</summary>
        private static void Mark(TMP_Text label, LevelColorConfig lc, int level, string kind, Item item)
        {
            label.color = lc.GetColor(level);

            if (lc.ShowLevelText)
            {
                string suffix = lc.FormatLevelText(level);
                string text = label.text;
                if (!string.IsNullOrEmpty(text) && !text.EndsWith(suffix, StringComparison.Ordinal))
                {
                    label.text = text + suffix;
                }
            }

            if (_loggedMarks < 20 && LootPerSlotTagPlugin.Log != null)
            {
                _loggedMarks++;
                LootPerSlotTagPlugin.Log.LogInfo(string.Format(
                    "[LPS] {0}标记 {1}级 {2}", kind, level, item.TemplateId));
            }
        }

        /// <summary>标签的原始颜色（第一次看到时记下来；游戏从不改它，所以是常量）。</summary>
        private static Color GetOriginal(TMP_Text label)
        {
            ColorBox box;
            if (!Originals.TryGetValue(label, out box))
            {
                box = new ColorBox { Value = label.color };
                Originals.Add(label, box);
            }
            return box.Value;
        }

        private static void LogOnce(Exception e)
        {
            if (_errorLogged)
            {
                return;
            }
            _errorLogged = true;
            if (LootPerSlotTagPlugin.Log != null)
            {
                LootPerSlotTagPlugin.Log.LogError("[LPS] 护甲名称着色失败（后续不再重复记录）：" + e);
            }
        }
    }
}

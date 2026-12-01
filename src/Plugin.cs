using System;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace LootPerSlotTag
{
    /// <summary>
    /// LootPerSlotTag —— 战局内按「单格价值」给物品打上颜色标记。
    /// 目标环境：SPT 4.1.6 / Tarkov 0.16.9.5.40743 / BepInEx 5.4.23 + HarmonyX。
    ///
    /// 价值模型（与游戏客户端一致）：
    ///     物品总价 = Σ(本体 + 已装配件 + 弹匣内弹药 …) 的 handbook 基准价
    ///     收购价   = 物品总价 × 商人系数      （MG-MOD 的 buy_price_coef = 0 → 系数 1.0）
    ///     单格价值 = 收购价 ÷ 占用格数
    /// </summary>
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class LootPerSlotTagPlugin : BaseUnityPlugin
    {
        public const string PluginGuid = "com.wangjunqi.lootperslottag";
        public const string PluginName = "LootPerSlotTag";
        public const string PluginVersion = "1.5.0";

        public static ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;
            Log.LogInfo("[LPS] LootPerSlotTag v" + PluginVersion + " 加载中 ...");

            try
            {
                // 配置文件跟 dll 放同一个目录，dll 挪到哪都能找到
                try
                {
                    string dir = Path.GetDirectoryName(Info.Location);
                    if (!string.IsNullOrEmpty(dir))
                    {
                        ModConfig.ConfigDir = dir;
                    }
                }
                catch
                {
                    // 拿不到就沿用默认目录
                }

                ModConfig.Load(Logger);
                PriceTable.Load(Logger);

                Harmony harmony = new Harmony(PluginGuid);

                // ⚠️ 必须用「整程序集」扫描，不能用 PatchAll(typeof(X))：
                //    HarmonyX 的 PatchAll(Type) 内部走 PatchClassProcessor，
                //    只找该类型「自己声明」的补丁方法（AccessTools.GetDeclaredMethods），
                //    **不会递归嵌套类型**。
                //    而 ItemNamePatch 的两个补丁类（GridCaption / TooltipCaption）
                //    是嵌套类 → 用 typeof(ItemNamePatch) 注册会静默失效。
                //    PatchAll(Assembly) 遍历 Assembly.GetTypes()（含嵌套类型），
                //    无 [HarmonyPatch] 的类型会被自动跳过，所以是安全的。
                harmony.PatchAll(Assembly.GetExecutingAssembly());

                Log.LogInfo(string.Format(
                    "[LPS] 就绪：handbook 价格 {0} 条 / 分级 {1} 档 / 商人系数 {2} / 仅战局={3} / 标自己装备={4} / 护甲等级着色={5} / 子弹穿透着色={6} / 悬停商人价={7}",
                    PriceTable.Count,
                    ModConfig.Current.Tiers.Count,
                    ModConfig.Current.TraderPriceCoefficient.ToString("0.###"),
                    ModConfig.Current.ApplyInRaidOnly,
                    ModConfig.Current.MarkOwnItems,
                    ModConfig.Current.ArmorClassColoring.Enabled ? "开" : "关",
                    ModConfig.Current.AmmoPenetrationColoring.Enabled ? "开" : "关",
                    ModConfig.Current.ShowTraderPriceOnTooltip ? "开" : "关"));
                Log.LogInfo("[LPS] 配置文件：" + ModConfig.ConfigPath);
            }
            catch (Exception e)
            {
                Log.LogError("[LPS] 初始化失败：" + e);
            }
        }
    }
}

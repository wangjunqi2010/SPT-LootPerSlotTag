using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using BepInEx.Logging;
using Newtonsoft.Json;
using UnityEngine;

namespace LootPerSlotTag
{
    /// <summary>运行时用的分档模型（由价格门槛 + 颜色两段配置组装出来）。</summary>
    public class ValueTier
    {
        public string Name = "tier";

        /// <summary>单格价值下限，≥ 这个数就命中本档。</summary>
        public double MinPerSlotValue;

        public Color ResolvedColor = UnityEngine.Color.white;
    }

    /// <summary>
    /// 五档价格门槛（单格价值）。数字随便改，程序会自动按从高到低排序判定，
    /// 所以写成 green &lt; blue &lt; purple &lt; yellow &lt; red 也不会出错。
    ///
    /// 判定是「≥ 本档门槛就命中本档」，取命中的最高一档：
    ///     单格价值 &lt; green                 -> 不标记
    ///     green   &lt;= 单格价值 &lt; blue      -> 绿
    ///     blue    &lt;= 单格价值 &lt; purple    -> 蓝
    ///     purple  &lt;= 单格价值 &lt; yellow    -> 紫
    ///     yellow  &lt;= 单格价值 &lt; red       -> 黄
    ///     red     &lt;= 单格价值             -> 红
    /// </summary>
    public class PriceThresholds
    {
        [JsonProperty("green")]
        public double Green = 10000;

        [JsonProperty("blue")]
        public double Blue = 20000;

        [JsonProperty("purple")]
        public double Purple = 30000;

        [JsonProperty("yellow")]
        public double Yellow = 40000;

        [JsonProperty("red")]
        public double Red = 50000;
    }

    /// <summary>
    /// 五档颜色，格式 #RRGGBB 或 #RRGGBBAA（末两位是透明度，00=全透明 FF=不透明）。
    ///
    /// 前四档默认 4D（约 30% 不透明）—— 淡到能一眼分辨，又不至于盖住物品图标。
    /// 「黄」档单独用 CC（80%）+ 高饱和琥珀金：
    ///   未标记物品的背景色几乎都是 taxonomy 的 default 灰 (127,127,127)，
    ///   低不透明度下的普通黄色跟它太像，所以这一档刻意做得更实、更暖，
    ///   保证一眼能区分「值 4 万」和「没标记」。
    ///
    /// 顺序和 <see cref="PriceThresholds"/> 对应：绿 → 蓝 → 紫 → 黄 → 红。
    /// </summary>
    public class TierColors
    {
        [JsonProperty("green")]
        public string Green = "#4CAF504D";

        [JsonProperty("blue")]
        public string Blue = "#1E88E54D";

        [JsonProperty("purple")]
        public string Purple = "#9C27B04D";

        [JsonProperty("yellow")]
        public string Yellow = "#FFC400CC";

        [JsonProperty("red")]
        public string Red = "#E539354D";
    }

    /// <summary>
    /// 护甲 1~6 级的颜色，格式 #RRGGBB 或 #RRGGBBAA。
    /// 默认是「灰 → 绿 → 蓝 → 紫 → 橙 → 红」六档渐变（和 QuickPriceLite 的风格一致）。
    /// 名称文字建议用不透明色，所以默认不带 alpha。
    /// </summary>
    public class ArmorClassColors
    {
        [JsonProperty("1")]
        public string L1 = "#9E9E9E";   // 1 级 灰

        [JsonProperty("2")]
        public string L2 = "#4CAF50";   // 2 级 绿

        [JsonProperty("3")]
        public string L3 = "#2196F3";   // 3 级 蓝

        [JsonProperty("4")]
        public string L4 = "#9C27B0";   // 4 级 紫

        [JsonProperty("5")]
        public string L5 = "#FF9800";   // 5 级 橙

        [JsonProperty("6")]
        public string L6 = "#F44336";   // 6 级 红
    }

    /// <summary>
    /// 「按等级给物品名称上色」的通用配置基类。
    ///
    /// 显示通道是**物品名称文字**（不是背景）—— 背景已经被「单格价值」占用，
    /// 两个功能共用会打架。名称色是独立通道，游戏从不改 Caption.color，不会冲突。
    ///
    /// 目前有两个派生：
    ///   · <see cref="ArmorClassConfig"/>        —— 护甲等级（防弹衣 / 头盔 / 弹挂甲 / 面罩 / 插板）
    ///   · <see cref="AmmoPenetrationConfig"/>   —— 子弹穿透等级
    /// 两者共用 1~6 档、共用 <see cref="ArmorClassColors"/> 调色板，但配置块互相独立。
    /// </summary>
    public abstract class LevelColorConfig
    {
        /// <summary>总开关。</summary>
        [JsonProperty("enabled")]
        public bool Enabled = true;

        /// <summary>true = 物品名称按等级着色（格子里的名称 + 悬停面板的标题）。</summary>
        [JsonProperty("showOnName")]
        public bool ShowOnName = true;

        /// <summary>true = 在物品名称后面追加等级文字，例如「6B13 防弹衣 6级」。</summary>
        [JsonProperty("showLevelText")]
        public bool ShowLevelText = true;

        /// <summary>等级文字的格式，{0} 会被替换成等级数字。想改成「Lv.6」就写 " Lv.{0}"。</summary>
        [JsonProperty("levelTextFormat")]
        public string LevelTextFormat = " {0}级";

        /// <summary>1~6 级各自的颜色（#RRGGBB 或 #RRGGBBAA）。</summary>
        [JsonProperty("colors")]
        public ArmorClassColors Colors = new ArmorClassColors();

        /// <summary>运行时模型：解析好的颜色，下标 1~6（0 不用）。</summary>
        [JsonIgnore]
        public Color[] Resolved = new Color[ArmorClass.MaxLevel + 1];

        /// <summary>取等级对应的颜色；等级非法时返回白色。</summary>
        public Color GetColor(int level)
        {
            if (level < ArmorClass.MinLevel || level > ArmorClass.MaxLevel)
            {
                return Color.white;
            }
            return Resolved[level];
        }

        /// <summary>格式化等级文字；格式串写坏时回退到 " N级"。</summary>
        public string FormatLevelText(int level)
        {
            string fmt = LevelTextFormat;
            if (string.IsNullOrEmpty(fmt))
            {
                fmt = " {0}级";
            }

            try
            {
                return string.Format(fmt, level);
            }
            catch (FormatException)
            {
                return " " + level + "级";
            }
        }

        /// <summary>
        /// 把 <see cref="Colors"/> 里的 #RRGGBB 解析进 <see cref="Resolved"/>[1..6]。
        /// fallbacks 是 7 个兜底色（下标 0 占位不用，1~6 对应六个档）。
        ///
        /// 用 internal 而不是 protected：调用方 <see cref="ModConfig.NormalizeArmorClass"/>
        /// 不是派生类，protected 在跨类调用时会编译不过（CS1540）。
        /// </summary>
        internal void ResolveColors(Color[] fallbacks)
        {
            if (Colors == null)
            {
                Colors = new ArmorClassColors();
            }

            Resolved = new Color[ArmorClass.MaxLevel + 1];
            Resolved[1] = ModConfig.ParseColor(Colors.L1, fallbacks[1]);
            Resolved[2] = ModConfig.ParseColor(Colors.L2, fallbacks[2]);
            Resolved[3] = ModConfig.ParseColor(Colors.L3, fallbacks[3]);
            Resolved[4] = ModConfig.ParseColor(Colors.L4, fallbacks[4]);
            Resolved[5] = ModConfig.ParseColor(Colors.L5, fallbacks[5]);
            Resolved[6] = ModConfig.ParseColor(Colors.L6, fallbacks[6]);
        }
    }

    /// <summary>
    /// 护甲等级着色。
    ///
    /// 覆盖范围（都是靠 <see cref="ArmorClass.Get"/> 遍历本体 + 内部件自动得到的）：
    ///   · 防弹衣  —— 本体 armorClass = 0，等级在内部软甲 / 插板上
    ///   · 头盔    —— 本体就带 armorClass，面罩另算，取最高
    ///   · 弹挂甲  —— 本体 armorClass = 0，等级在 Front_plate / Back_plate /
    ///                Soft_armor_front / Soft_armor_back 四个插槽里
    ///   · 面罩 / 单独插板 —— 自身
    /// </summary>
    public class ArmorClassConfig : LevelColorConfig
    {
    }

    /// <summary>
    /// 子弹穿透等级着色。
    ///
    /// 「穿透等级」= 这发子弹**能击穿的最高护甲等级**（1~6），由 PenetrationPower 映射：
    ///     pen >= 10 -> 1 级, >= 20 -> 2 级, ... >= 60 -> 6 级（阈值可配置）
    /// 这样颜色语义和护甲完全一致：**红色子弹 = 能打穿红色护甲**。
    ///
    /// pen 低于最低阈值的（霰弹 / RIP / VOG 榴弹等，共 56 种）不标记；
    /// 想连它们也标上，把 penetrationThresholds 的第一个数改成 0 即可。
    ///
    /// ⚠️ <c>Rocket : Ammo</c>（RPG 火箭弹，如 patron_725 穿透 100）也会被算成子弹 -> 6 级。
    /// </summary>
    public class AmmoPenetrationConfig : LevelColorConfig
    {
        /// <summary>
        /// 6 个穿透力阈值，依次对应 1~6 级。
        /// 顺序随便写 —— Normalize 时会自动升序排序。
        /// </summary>
        [JsonProperty("penetrationThresholds")]
        public int[] PenetrationThresholds = new int[] { 10, 20, 30, 40, 50, 60 };

        public AmmoPenetrationConfig()
        {
            // 子弹的等级文字默认是「穿6」而不是「6级」，跟护甲区分开
            LevelTextFormat = " 穿{0}";
        }

        /// <summary>穿透力 -> 1~6 级；低于最低阈值返回 0（表示不标记）。</summary>
        public int GetLevel(int penetrationPower)
        {
            int[] th = PenetrationThresholds;
            if (th == null || th.Length == 0)
            {
                return 0;
            }

            int level = 0;
            int n = th.Length < ArmorClass.MaxLevel ? th.Length : ArmorClass.MaxLevel;
            for (int i = 0; i < n; i++)
            {
                if (penetrationPower >= th[i])
                {
                    level = i + 1;
                }
            }
            return level;
        }

        /// <summary>把阈值数组补成 6 个、升序排序（配置写错也不会让判定乱掉）。</summary>
        public void NormalizeThresholds()
        {
            int[] def = new int[] { 10, 20, 30, 40, 50, 60 };
            int[] src = PenetrationThresholds;

            int[] dst = new int[ArmorClass.MaxLevel];
            for (int i = 0; i < dst.Length; i++)
            {
                dst[i] = (src != null && i < src.Length) ? src[i] : def[i];
            }

            Array.Sort(dst);
            PenetrationThresholds = dst;
        }
    }

    public class ModConfig
    {
        public static ModConfig Current = new ModConfig();

        // ===== 开关 =====
        [JsonProperty("enabled")]
        public bool Enabled = true;

        /// <summary>
        /// true  = 只在战局内标记（藏身处 / 仓库 / 商人 都保持原样）。
        /// false = 战局 + 藏身处（仓库、商人）都标记 —— 默认。
        /// 注意：不管取哪个值，自己身上 / 背包里的东西都不会被标记。
        /// </summary>
        [JsonProperty("applyInRaidOnly")]
        public bool ApplyInRaidOnly;

        /// <summary>true = 连"未鉴定"的物品也标记（默认关闭，避免提前剧透战利品）。</summary>
        [JsonProperty("highlightUnexaminedItems")]
        public bool HighlightUnexaminedItems;

        /// <summary>
        /// true = 连自己身上 / 包里的装备也标记（装备 / 弹挂 / 背包 / 口袋 / 安全箱）。
        /// 默认 false —— 那些东西已经是你的了，标了只会让自己一身装备花花绿绿。
        /// 仓库（Stash）不受这个开关影响，始终会标。
        /// </summary>
        [JsonProperty("markOwnItems")]
        public bool MarkOwnItems;

        // ===== 分档配置（用户主要改这两段） =====
        [JsonProperty("priceThresholds")]
        public PriceThresholds Thresholds = new PriceThresholds();

        [JsonProperty("colors")]
        public TierColors Colors = new TierColors();

        // ===== 价格来源 =====
        /// <summary>商人收购系数。MG-MOD 的 buy_price_coef = 0 → 1.0（全额）；
        /// 原版商人（如 Prapor buy_price_coef = 50）→ 0.5。</summary>
        [JsonProperty("traderPriceCoefficient")]
        public double TraderPriceCoefficient = 1.0;

        /// <summary>
        /// handbook 价格表路径，相对路径按游戏根目录解析。
        /// 4.1.6（SPT 4.x）把服务端数据挪进了 SPT_Runtime：
        ///   旧：Aki_Data/Server/database/templates/handbook.json
        ///   新：SPT_Runtime/SPT_Data/database/templates/handbook.json
        /// </summary>
        [JsonProperty("handbookPath")]
        public string HandbookPath = "SPT_Runtime/SPT_Data/database/templates/handbook.json";

        /// <summary>鼠标悬停物品时，在重量那一行追加「单格价值」。</summary>
        [JsonProperty("showPerSlotOnTooltip")]
        public bool ShowPerSlotOnTooltip = true;

        /// <summary>
        /// 鼠标悬停物品时，在重量那一行追加「卖给麻瓜商人的总价」
        /// （含堆叠数、配件组合，口径见 ValueCalculator.TryGetTraderSellPrice）。
        /// </summary>
        [JsonProperty("showTraderPriceOnTooltip")]
        public bool ShowTraderPriceOnTooltip = true;

        // ===== 护甲等级着色（4.1.6 新增） =====
        // 注意：字段名不能叫 ArmorClass，否则会遮蔽静态类 LootPerSlotTag.ArmorClass
        [JsonProperty("armorClassColoring")]
        public ArmorClassConfig ArmorClassColoring = new ArmorClassConfig();

        // ===== 子弹穿透等级着色（4.1.6 新增） =====
        [JsonProperty("ammoPenetrationColoring")]
        public AmmoPenetrationConfig AmmoPenetrationColoring = new AmmoPenetrationConfig();

        /// <summary>运行时模型：由上面两段配置组装、按单格价值降序排好。</summary>
        [JsonIgnore]
        public List<ValueTier> Tiers = new List<ValueTier>();

        // =====================================================================

        /// <summary>
        /// 配置文件所在目录。插件启动时会被改写成「dll 所在目录」，
        /// 所以 dll 放哪 jsonc 就跟到哪；拿不到时才用下面的兜底路径。
        /// </summary>
        public static string ConfigDir;

        /// <summary>
        /// 游戏根目录（EscapeFromTarkov.exe 所在目录）。
        /// Application.dataPath = &lt;游戏根&gt;/EscapeFromTarkov_Data，取它的上一级即可。
        /// </summary>
        public static string GameRoot
        {
            get
            {
                try
                {
                    DirectoryInfo parent = Directory.GetParent(Application.dataPath);
                    if (parent != null)
                    {
                        return parent.FullName;
                    }
                    return Application.dataPath;
                }
                catch
                {
                    return Directory.GetCurrentDirectory();
                }
            }
        }

        public static string ConfigPath
        {
            get
            {
                string dir = ConfigDir;
                if (string.IsNullOrEmpty(dir))
                {
                    dir = Path.Combine(GameRoot, "BepInEx", "plugins", "LootPerSlotTag");
                }
                return Path.Combine(dir, "LootPerSlotTag.jsonc");
            }
        }

        public static void Load(ManualLogSource log)
        {
            string path = ConfigPath;
            try
            {
                if (!File.Exists(path))
                {
                    // 从最终路径反推目录，避免 ConfigDir 为空时 CreateDirectory 抛异常
                    string dir = Path.GetDirectoryName(path);
                    if (!string.IsNullOrEmpty(dir))
                    {
                        Directory.CreateDirectory(dir);
                    }
                    File.WriteAllText(path, DefaultJsonc, new UTF8Encoding(false));
                    log.LogInfo("[LPS] 已生成默认配置：" + path);
                }

                string raw = File.ReadAllText(path);
                string json = StripJsonc(raw);

                ModConfig cfg = JsonConvert.DeserializeObject<ModConfig>(json);
                if (cfg == null)
                {
                    log.LogWarning("[LPS] 配置为空，使用内置默认值。");
                    cfg = new ModConfig();
                }

                cfg.Normalize(log);
                Current = cfg;
            }
            catch (Exception e)
            {
                log.LogError("[LPS] 配置解析失败，回退到内置默认值：" + e.Message);
                ModConfig fallback = new ModConfig();
                fallback.Normalize(log);
                Current = fallback;
            }
        }

        /// <summary>补全缺省项、组装分档表、解析颜色。</summary>
        private void Normalize(ManualLogSource log)
        {
            if (Thresholds == null)
            {
                Thresholds = new PriceThresholds();
            }
            if (Colors == null)
            {
                Colors = new TierColors();
            }

            if (TraderPriceCoefficient <= 0)
            {
                log.LogWarning("[LPS] traderPriceCoefficient <= 0，已强制为 1.0。");
                TraderPriceCoefficient = 1.0;
            }

            if (string.IsNullOrEmpty(HandbookPath))
            {
                HandbookPath = "SPT_Runtime/SPT_Data/database/templates/handbook.json";
            }

            // 组装五档；下面会按门槛从高到低排序，所以配置里怎么写顺序都不影响结果
            List<ValueTier> tiers = new List<ValueTier>();
            tiers.Add(new ValueTier { Name = "绿", MinPerSlotValue = Thresholds.Green,  ResolvedColor = ParseColor(Colors.Green,  new Color(0.298f, 0.686f, 0.314f, 0.6f)) });
            tiers.Add(new ValueTier { Name = "蓝", MinPerSlotValue = Thresholds.Blue,   ResolvedColor = ParseColor(Colors.Blue,   new Color(0.118f, 0.533f, 0.898f, 0.6f)) });
            tiers.Add(new ValueTier { Name = "紫", MinPerSlotValue = Thresholds.Purple, ResolvedColor = ParseColor(Colors.Purple, new Color(0.612f, 0.153f, 0.690f, 0.6f)) });
            tiers.Add(new ValueTier { Name = "黄", MinPerSlotValue = Thresholds.Yellow, ResolvedColor = ParseColor(Colors.Yellow, new Color(1.000f, 0.769f, 0.000f, 0.8f)) });
            tiers.Add(new ValueTier { Name = "红", MinPerSlotValue = Thresholds.Red,    ResolvedColor = ParseColor(Colors.Red,    new Color(0.898f, 0.224f, 0.208f, 0.6f)) });

            tiers.Sort(delegate (ValueTier a, ValueTier b)
            {
                return b.MinPerSlotValue.CompareTo(a.MinPerSlotValue);
            });

            Tiers = tiers;

            // 日志从低到高列，更符合阅读习惯；低于最低档的一句话说明
            StringBuilder tierLog = new StringBuilder();
            for (int i = tiers.Count - 1; i >= 0; i--)
            {
                if (tierLog.Length > 0)
                {
                    tierLog.Append(" / ");
                }
                tierLog.Append(tiers[i].Name).Append(" >= ").Append(tiers[i].MinPerSlotValue.ToString("0"));
            }

            log.LogInfo(string.Format(
                "[LPS] 分档（单格价值）：{0} 档，低于 {1:0} 不标记 / {2}",
                tiers.Count,
                tiers[tiers.Count - 1].MinPerSlotValue,
                tierLog.ToString()));

            NormalizeArmorClass(log);
            NormalizeAmmoPenetration(log);
        }

        /// <summary>
        /// 护甲 / 子弹共用的六档兜底色（下标 0 占位不用）。
        /// 「灰 → 绿 → 蓝 → 紫 → 橙 → 红」，配置里颜色写坏时回退到这里。
        /// </summary>
        private static readonly Color[] LevelFallbacks = new Color[]
        {
            Color.white,                                    // 0 占位
            new Color(0.620f, 0.620f, 0.620f, 1f),          // 1 灰
            new Color(0.298f, 0.686f, 0.314f, 1f),          // 2 绿
            new Color(0.129f, 0.588f, 0.953f, 1f),          // 3 蓝
            new Color(0.612f, 0.153f, 0.690f, 1f),          // 4 紫
            new Color(1.000f, 0.596f, 0.000f, 1f),          // 5 橙
            new Color(0.957f, 0.263f, 0.212f, 1f),          // 6 红
        };

        /// <summary>补全护甲等级配置、解析 1~6 级颜色。</summary>
        private void NormalizeArmorClass(ManualLogSource log)
        {
            if (ArmorClassColoring == null)
            {
                ArmorClassColoring = new ArmorClassConfig();
            }

            ArmorClassConfig acc = ArmorClassColoring;
            acc.ResolveColors(LevelFallbacks);
            ArmorClassColors c = acc.Colors;

            log.LogInfo(string.Format(
                "[LPS] 护甲等级着色：{0} / 名称={1} / 等级文字={2} / 六档 {3} {4} {5} {6} {7} {8}",
                acc.Enabled ? "开" : "关",
                acc.ShowOnName ? "开" : "关",
                acc.ShowLevelText ? "开" : "关",
                c.L1, c.L2, c.L3, c.L4, c.L5, c.L6));
        }

        /// <summary>补全子弹穿透配置：阈值补成 6 个并升序，解析 1~6 级颜色。</summary>
        private void NormalizeAmmoPenetration(ManualLogSource log)
        {
            if (AmmoPenetrationColoring == null)
            {
                AmmoPenetrationColoring = new AmmoPenetrationConfig();
            }

            AmmoPenetrationConfig apc = AmmoPenetrationColoring;
            apc.NormalizeThresholds();
            apc.ResolveColors(LevelFallbacks);

            int[] th = apc.PenetrationThresholds;
            log.LogInfo(string.Format(
                "[LPS] 子弹穿透着色：{0} / 名称={1} / 等级文字={2} / 阈值 {3}/{4}/{5}/{6}/{7}/{8}",
                apc.Enabled ? "开" : "关",
                apc.ShowOnName ? "开" : "关",
                apc.ShowLevelText ? "开" : "关",
                th[0], th[1], th[2], th[3], th[4], th[5]));
        }

        /// <summary>解析 #RRGGBB / #RRGGBBAA。</summary>
        public static Color ParseColor(string hex, Color fallback)
        {
            if (string.IsNullOrEmpty(hex))
            {
                return fallback;
            }

            string h = hex.Trim();
            if (h.StartsWith("#", StringComparison.Ordinal))
            {
                h = h.Substring(1);
            }

            if (h.Length != 6 && h.Length != 8)
            {
                return fallback;
            }

            int r, g, b, a = 255;
            if (!TryHex(h, 0, out r))
            {
                return fallback;
            }
            if (!TryHex(h, 2, out g))
            {
                return fallback;
            }
            if (!TryHex(h, 4, out b))
            {
                return fallback;
            }
            if (h.Length == 8 && !TryHex(h, 6, out a))
            {
                return fallback;
            }

            return new Color(r / 255f, g / 255f, b / 255f, a / 255f);
        }

        private static bool TryHex(string s, int offset, out int value)
        {
            return int.TryParse(s.Substring(offset, 2), NumberStyles.HexNumber,
                CultureInfo.InvariantCulture, out value);
        }

        /// <summary>去掉 // 与 /* */ 注释以及尾随逗号，让 Newtonsoft 能直接吃。</summary>
        public static string StripJsonc(string s)
        {
            if (string.IsNullOrEmpty(s))
            {
                return s;
            }

            StringBuilder sb = new StringBuilder(s.Length);
            bool inString = false;
            bool inLine = false;
            bool inBlock = false;

            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                char n = (i + 1 < s.Length) ? s[i + 1] : '\0';

                if (inLine)
                {
                    if (c == '\n')
                    {
                        inLine = false;
                        sb.Append(c);
                    }
                    continue;
                }

                if (inBlock)
                {
                    if (c == '*' && n == '/')
                    {
                        inBlock = false;
                        i++;
                    }
                    continue;
                }

                if (inString)
                {
                    sb.Append(c);
                    if (c == '\\' && i + 1 < s.Length)
                    {
                        sb.Append(s[i + 1]);
                        i++;
                    }
                    else if (c == '"')
                    {
                        inString = false;
                    }
                    continue;
                }

                if (c == '"')
                {
                    inString = true;
                    sb.Append(c);
                    continue;
                }
                if (c == '/' && n == '/')
                {
                    inLine = true;
                    i++;
                    continue;
                }
                if (c == '/' && n == '*')
                {
                    inBlock = true;
                    i++;
                    continue;
                }

                sb.Append(c);
            }

            // 去掉尾随逗号：  ,  }   /   ,  ]
            return Regex.Replace(sb.ToString(), @",(\s*[}\]])", "$1");
        }

        // ===== 首次运行生成的模板（带注释） =====
        private const string DefaultJsonc = @"{
  // ===================================================================
  //  LootPerSlotTag —— 单格价值拾取助手（SPT 4.1.6 / Tarkov 0.16.9）
  //
  //  想改颜色对应的金额，只需要动下面 priceThresholds 里的五个数字。
  //  单位是「单格价值」= 卖给商人的收购价 ÷ 物品占用格数。
  //
  //  例：头盔占 2x2 = 4 格，收购价 240000
  //      单格价值 = 240000 / 4 = 60000  ->  达到红色门槛，标记为红色
  // ===================================================================

  // 总开关：false = 整个 mod 不干活
  ""enabled"": true,

  // true  = 只在战局内标记（藏身处 / 仓库 / 商人 都保持原样）
  // false = 战局 + 藏身处（仓库、商人）都标记    <- 默认，这样仓库里也能看单格价值
  // 注意：不管取哪个值，自己身上 / 弹挂 / 背包 / 口袋 / 安全箱里的东西都不会被标记。
  ""applyInRaidOnly"": false,

  // true = 连没鉴定过的物品也标记（会提前剧透战利品，默认关闭）
  ""highlightUnexaminedItems"": false,

  // true = 连自己身上 / 包里的装备也标记（装备 / 弹挂 / 背包 / 口袋 / 安全箱）
  // 默认 false —— 那些已经是你的了，标了只会让自己一身装备花花绿绿，
  //            反而看不清真正值得捡的战利品。
  // 仓库不受这个开关影响，始终会标。
  ""markOwnItems"": false,

  // ===================================================================
  //  价格门槛（单格价值）—— 想改颜色对应的金额，就改这五个数
  //
  //  判定方式：从高到低比，命中最高的一档。
  //    单格价值 < 10000            -> 不标记
  //    10000 <= 单格价值 < 20000   -> 绿
  //    20000 <= 单格价值 < 30000   -> 蓝
  //    30000 <= 单格价值 < 40000   -> 紫
  //    40000 <= 单格价值 < 50000   -> 黄
  //    单格价值 >= 50000           -> 红
  //
  //  五个数写多大、什么顺序都不影响结果，程序会自动按从高到低排。
  // ===================================================================
  ""priceThresholds"": {
    ""green"": 10000,   // 绿：单格价值 >= 10000
    ""blue"": 20000,    // 蓝：单格价值 >= 20000
    ""purple"": 30000,  // 紫：单格价值 >= 30000
    ""yellow"": 40000,  // 黄：单格价值 >= 40000
    ""red"": 50000      // 红：单格价值 >= 50000
  },

  // ===================================================================
  //  五个颜色（和上面的门槛一一对应）
  //  格式 #RRGGBB 或 #RRGGBBAA（最后两位是透明度）
  //
  //  透明度参考（嫌颜色太扎眼就把这三位改小，反之改大）：
  //      FF = 不透明     B3 = 70%    80 = 50%    4D = 30%    33 = 20%    1A = 10%
  //  前四档默认 4D（30%），淡到能一眼分辨，又不会盖住物品图标。
  //
  //  「黄」档刻意做成 CC（80%）+ 高饱和琥珀金：
  //      未标记物品的背景色几乎都是游戏自带的 default 灰 (127,127,127)，
  //      普通黄色在低不透明度下跟它太像，所以这一档单独加实、加暖，
  //      保证「值 4 万」和「没标记」一眼可分。
  // ===================================================================
  ""colors"": {
    ""green"": ""#4CAF504D"",   // 绿
    ""blue"": ""#1E88E54D"",    // 蓝
    ""purple"": ""#9C27B04D"",  // 紫
    ""yellow"": ""#FFC400CC"",  // 黄（更实、更暖，和未标记的灰色区分开）
    ""red"": ""#E539354D""      // 红
  },

  // ===================================================================
  //  价格来源
  // ===================================================================

  // 商人收购系数。游戏内公式：收购价 = handbook 基准价 x 系数
  //   MG-MOD（buy_price_coef = 0）          -> 1.0  全额
  //   原版商人 Prapor（buy_price_coef = 50） -> 0.5
  ""traderPriceCoefficient"": 1.0,

  // handbook 价格表（相对路径按游戏根目录解析）
  //   SPT 4.x 把服务端数据挪进了 SPT_Runtime，所以路径是：
  ""handbookPath"": ""SPT_Runtime/SPT_Data/database/templates/handbook.json"",

  // 悬停物品时，在""重量""那一行追加「卖给麻瓜商人的总价」
  //   例：1.23 kg  |  麻瓜 1,234,567 ₽
  //   价格含堆叠数（60 发子弹 = 60 x 单价）和配件组合（本体 + 配件 / 弹匣内弹药），
  //   不含耐久折扣（带耐久的装备按满耐久估值）。
  ""showTraderPriceOnTooltip"": true,

  // 悬停物品时，在""重量""那一行追加「单格价值」
  //   例：1.23 kg  |  麻瓜 1,234,567 ₽  |  单格 30,864 ₽
  ""showPerSlotOnTooltip"": true,

  // ===================================================================
  //  护甲等级着色（4.1.6 新增）
  //
  //  把护甲等级标在「物品名称」上（格子里的名称 + 悬停面板的标题）：
  //    · 名称文字按等级变色
  //    · 名称后面追加等级文字，例如「6B13 防弹衣 6级」
  //  背景色仍然表示「单格价值」，两个功能互不干扰。
  //
  //  覆盖范围（凡是带护甲等级的都会标）：
  //    · 防弹衣   —— 本体是 0 级，真实等级在插入的软甲 / 插板上
  //    · 头盔     —— 本体就带等级，面罩另算，取最高
  //    · 弹挂甲   —— 本体是 0 级，等级在前/后插板 + 前/后软甲四个插槽里
  //    · 面罩 / 单独插板 —— 自身
  //
  //  生效范围跟上面一致：自己身上的装备不标、未鉴定物品不标、仓库照常标。
  // ===================================================================
  ""armorClassColoring"": {
    // 总开关
    ""enabled"": true,

    // true = 物品名称按护甲等级着色
    ""showOnName"": true,

    // true = 在物品名称后面追加等级文字
    ""showLevelText"": true,

    // 等级文字格式，{0} 会替换成等级数字
    //   想显示成 ""Lv.6"" 就写 "" Lv.{0}""
    ""levelTextFormat"": "" {0}级"",

    // 1~6 级各自的颜色（#RRGGBB 或 #RRGGBBAA）
    // 默认是「灰 → 绿 → 蓝 → 紫 → 橙 → 红」六档渐变
    ""colors"": {
      ""1"": ""#9E9E9E"",   // 1 级 灰
      ""2"": ""#4CAF50"",   // 2 级 绿
      ""3"": ""#2196F3"",   // 3 级 蓝
      ""4"": ""#9C27B0"",   // 4 级 紫
      ""5"": ""#FF9800"",   // 5 级 橙
      ""6"": ""#F44336""    // 6 级 红
    }
  },

  // ===================================================================
  //  子弹穿透等级着色（4.1.6 新增）
  //
  //  「穿透等级」= 这发子弹能击穿的最高护甲等级（1~6），由穿透力映射而来：
  //      穿透 >= 10 -> 1 级    >= 20 -> 2 级    >= 30 -> 3 级
  //      穿透 >= 40 -> 4 级    >= 50 -> 5 级    >= 60 -> 6 级
  //  所以颜色语义和护甲完全一致：红色子弹 = 能打穿红色护甲。
  //
  //  默认六档配色与护甲相同（但这里是独立一份，可以单独改）。
  //
  //  穿透 < 10 的子弹（霰弹 / RIP / VOG 榴弹等，共 56 种）默认不标记；
  //  想让它们也标上，把 penetrationThresholds 的第一个数改成 0 即可。
  //
  //  生效范围跟上面一致：自己身上的不标、未鉴定不标、仓库照常标。
  //  注：RPG 火箭弹（穿透 100）也会被当作子弹标成 6 级。
  // ===================================================================
  ""ammoPenetrationColoring"": {
    // 总开关
    ""enabled"": true,

    // true = 子弹名称按穿透等级着色
    ""showOnName"": true,

    // true = 在子弹名称后面追加等级文字
    ""showLevelText"": true,

    // 等级文字格式，{0} 会替换成等级数字
    //   想显示成 ""6级"" 就写 "" {0}级""；想显示原始穿透值见下面说明
    ""levelTextFormat"": "" 穿{0}"",

    // 6 个穿透力阈值，依次对应 1~6 级。顺序随便写，程序会自动升序排。
    ""penetrationThresholds"": [10, 20, 30, 40, 50, 60],

    // 1~6 级各自的颜色（#RRGGBB 或 #RRGGBBAA）
    ""colors"": {
      ""1"": ""#9E9E9E"",   // 1 级 灰
      ""2"": ""#4CAF50"",   // 2 级 绿
      ""3"": ""#2196F3"",   // 3 级 蓝
      ""4"": ""#9C27B0"",   // 4 级 紫
      ""5"": ""#FF9800"",   // 5 级 橙
      ""6"": ""#F44336""    // 6 级 红
    }
  }
}
";
    }
}

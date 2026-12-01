# LootPerSlotTag 项目约定

> 当前目标环境：**SPT 4.1.6 / Tarkov 0.16.9.5.40743**（2026-10 升级；旧 3.7.1 记录见下方「历史」）

## 环境
- 游戏：`E:\GAME\EFT`（WSL `/mnt/e/GAME/EFT`）
- **工程：`E:\CODE\MOD\LootPerSlotTag`**（WSL `/mnt/e/CODE/MOD/LootPerSlotTag`；
  旧路径 `E:\CODE\LootPerSlotTag` 已失效，同级还有 `E:\CODE\MOD\AutoSellContainer`）
- 插件部署目录：`/mnt/e/GAME/EFT/BepInEx/plugins/LootPerSlotTag/`
- BepInEx **5.4.23.5**（HarmonyX）+ doorstop 4.5.0；普通 BepInEx/Harmony 插件照常加载
- SPT 4.x 新增 `BepInEx/patchers/spt-prepatch.dll`：启动时用 Cecil 改写
  `Assembly-CSharp.dll`，原版备份为 `Assembly-CSharp.dll.spt-bak`
  → **dnSpy 分析 live 的 Assembly-CSharp.dll 即与分析目标一致**
- **宿主机不装 .NET**。编译只在 WSL Ubuntu 里做，SDK 在 `~/.dotnet`（8.0.425）。
  一键脚本：`cd /mnt/e/CODE/MOD/LootPerSlotTag && bash build.sh`
- 沙箱把 `wsl.exe` 列进黑名单，AI 无法直接驱动 WSL 编译，只能写码 + 用户手动跑脚本。
- 反编译器：`D:\ProgramEnvironment\dnSpy-net-win64\dnSpy.Console.exe`
  用法：`dnSpy.Console.exe --no-color -t <类型名> <dll>`（找不到类型时会打印 help）
  整程序集导出：`dnSpy.Console.exe --no-color -o <输出目录> <dll>`（用于全局搜索，如查 0Harmony.dll）
- 侦察产物：`.workbuddy-ai/recon-416/`（4.1.6 反编译结果，不参与编译）
- 静态校验脚本：`.workbuddy-ai/check.py`（括号配平 + jsonc 解析 + 内嵌模板**深度**比对）

## 数据/价格来源（4.1.6）
- handbook 基准价：**`SPT_Runtime/SPT_Data/database/templates/handbook.json`**
  （旧路径 `Aki_Data/Server/database/templates/handbook.json` 已废）
  格式不变：`Items[].Id` / `Items[].Price`，4288 条
- MG-MOD 商人：`SPT_Runtime/user/mods/MGMod/`，`buy_price_coef` 仍为 **0** → 系数 1.0

## 价格分档（单格价值，5 档）
| 单格价值 | 颜色 | 配置键 |
|---|---|---|
| < 10000 | **不标记** | — |
| 10000 ~ 19999 | 绿 `#4CAF504D` | `green` |
| 20000 ~ 29999 | 蓝 `#1E88E54D` | `blue` |
| 30000 ~ 39999 | 紫 `#9C27B04D` | `purple` |
| 40000 ~ 49999 | 黄 **`#FFC400CC`** | `yellow` |
| ≥ 50000 | 红 `#E539354D` | `red` |

- 配置结构：`priceThresholds{green,blue,purple,yellow,red}` + `colors{同名 5 键}`
- **消费端通用**：`Normalize()` 组装 `List<ValueTier>` 并降序排序，`ValueCalculator.GetTierIndex()`
  取第一个 `perSlot >= MinPerSlotValue`（返回 -1 = 不上色），`ItemViewColorPatch` 用 `cfg.Tiers[tier]`
  → 加/减档只改 `Normalize()` 里 `tiers.Add(...)` 的条数
- ⚠️ 键名变过（旧版只有 red/yellow/blue），旧 jsonc 必须删掉重新生成
- **「黄」档为什么和别人不一样**：未标记物品的背景色几乎都是 taxonomy `default` 灰 `(127,127,127)`，
  再统一叠 `alpha = 0.302`（`ItemView.BackgroundColor = Item.BackgroundColor.ToColor()` 后 `a = 0.3019608f`）。
  原来的 `#FBC02D4D` 在 30% 不透明度下和它太像 → 用户要求拉开差距 → 黄单独改成
  **`#FFC400` + `CC`（80%）**。其余四档保持 `4D`（30%）。
- **游戏原背景色表**（`JsonType.TaxonomyColorExtension.ColorMapping`，均为暗色，再叠 alpha 0.302）：
  `default(127,127,127) / grey(29,29,29) / yellow(104,102,40) / blue(28,65,86) / green(21,45,0) /
  red(109,36,24) / violet(76,42,85) / orange(60,25,0) / black(0,0,0)`

## 麻瓜商人 & 收购价口径
- **麻瓜商人 = MGMod 的自定义商人 `MarecGents`**
  `SPT_Runtime/user/mods/MGMod/traders/MarecGents/`，`_id = 8ef5b2eff000000000000000`
  （`traderInfo.json` 的 `locales.FullName/FirstName/Nickname` 都是「麻瓜商人」，Location = MG实验室）
- `buy_price_coef = 0` → **全额收购，系数 1.0**，与 mod 的 `traderPriceCoefficient = 1.0` 一致
- 服务端 `TraderHelper.GetHighestSellToTraderPrice`：`价 = 模板价 × (100 - buy_price_coef) / 100`
- 客户端 `Trader.GetUserItemPrice`：
  `floor(PriceCalculator.CalculateBasePriceForAllItems(item, 0, supply, BuyerUp) / 汇率 × (1 - SellToTraderPriceCoef/100))`
- **`GetMergedItemContent()` 与游戏 `GetAllItemsNonAlloc(list, onlyMerged:false, includeParent:true)` 口径一致**：
  - 武器 `_props.MergesWithChildren = true` → 配件 / 弹匣 / 弹匣内弹药**都计入**
    （弹匣 `cartridges` 槽 `_mergeSlotWithChildren` 缺省 → `EParentMergeType.InheritFromItem` → 继承弹匣的 true）
  - 插板槽 `_mergeSlotWithChildren = true` → `EParentMergeType.Merge` → 计入
  - `AmmoBox` 重写 `MergesWithChildren => true` → 弹匣盒内弹药计入
  - 背包 `MergesWithChildren = false` → 内容物**不计入**（游戏同理）
  - `patron_in_weapon`（枪膛那发）被 `SlotSerializer` 强制 `DontMerge` → 不计入
  - `SlotSerializer.Deserialize()` 映射：`patron_in_weapon → DontMerge`；否则 `_mergeSlotWithChildren ? Merge : InheritFromItem`
  - `Grid.MergeContainerWithChildren` 恒为 `InheritFromItem`；`ContainerExtensions.MergesWithChildren()` =
    `Merge || (InheritFromItem && ParentItem.MergesWithChildren)`，`Item.MergesWithChildren => Template.MergesWithChildren`
- **已知偏差（用户选定的「简化口径」）**：游戏对装了东西的容器（`IsContainer && 有非插槽子物品`）
  返回 0（商人不收）；本 mod 仍显示本体价。耐久折扣（`RepairableComponent`）、
  药品/食物余量折扣同样未复刻 —— 如需精确可在 `TryGetTotalValue()` 里补。

## 悬停价格显示（v1.5.0）
- 挂点 `ItemSpecificationPanel.method_1()`（`Show()` 末尾，**唯一**设置 `_weightText` 的外层方法；
  顺序是 `method_1()` 先、`method_0()`（标题）后）
- `ItemInfoWindowLabels` 四行：`_caption`（名称，护甲/子弹标记在这）/ `_itemType`（分类）/
  `_description`（描述）/ `_weightText`（重量）—— 全部 **public**，且 `SetWeightText(string)` 是公开方法
- 显示：`1.23 kg  |  麻瓜 1,234,567 ₽  |  单格 30,864 ₽`
  两个开关 `showTraderPriceOnTooltip` / `showPerSlotOnTooltip`
- `ValueCalculator.TryGetTraderSellPrice()` = `TryGetTotalValue()` × 商人系数
- **`₽`（U+20BD）字体安全**：游戏自己就写 `" ₽"`（`EFT.UI.Ragfair.AddOfferWindow._taxPrice.text = ... + " ₽"`）
- 金额格式：`ToString("N0", CultureInfo.InvariantCulture)` → 千分位逗号

## 技术约定
- 目标框架 `net472` + `Microsoft.NETFramework.ReferenceAssemblies` 1.0.3（NuGet 已缓存，可离线还原）
- Patch 用 HarmonyX（`0Harmony.dll`），不用 `Aki.Reflection.Patching.ModulePatch`
- **注册补丁必须用 `harmony.PatchAll(Assembly.GetExecutingAssembly())`**（整程序集扫描）。
  ⚠️ `PatchAll(typeof(X))` 走 `PatchClassProcessor` → `AccessTools.GetDeclaredMethods(X)`，
  **只找 X 自己声明的方法、不递归嵌套类型** → 用嵌套类分组的补丁会**静默失效**。
  嵌套类分组（解决 `HarmonyPatch(Type,string)` vs `HarmonyPatch(string,params Type[])` 重载歧义）
  + 整程序集注册，是唯一可靠组合。已用 dnSpy 反编译 0Harmony.dll 核实。
- **禁止使用 `BepInEx.Paths`**：`Assembly-CSharp.dll` 里仍有全局命名空间的 `Paths` 类会遮蔽它（CS0117）。
  游戏根目录用 `ModConfig.GameRoot`（`Application.dataPath` 的父目录），
  插件目录用 `Path.GetDirectoryName(Info.Location)`。
- `EFT.UI.*` 系列 UI 类型要引 `Sirenix.Serialization` / `Sirenix.Utilities` /
  `Sirenix.OdinInspector.Attributes`（`EFT.UI.UIElement : SerializedMonoBehaviour`）
- 参考 Mod（4.1.6 上已验证可用）：`QuickSellFlea`、`Tyrian-Radar`、`DynamicMaps`、
  `AmandsSense`、`MGModClient`、`SPTOpenSesame`、`ChouUn.Pause`
  —— 注意 **QuickPriceLite** 功能与本 mod 高度重叠（用户已删掉它的 dll）

## 4.1.6 关键符号映射（0.16.9 大面积去混淆，名字变了但架构没变）
| 3.7.1 | 4.1.6 |
|---|---|
| `ItemView.bool_4` | `ItemView.Highlighted`（private） |
| `GStruct23` | `IntVec2`（全局 ns，`.X/.Y`） |
| `TraderControllerClass` | `ItemController`（`EFT.InventoryLogic`，旧名已消失） |
| `InventoryControllerClass` | `InventoryController` |
| `ItemSpecificationPanel.item_0` | `._item`（private） |
| `Item.TemplateId` string | `MongoID`（`implicit operator string`，可直接当 string） |
| `Item.CurrentAddress` 字段 | `CurrentAddress { get; set; }` 属性 |

**不变的挂点**：
- `ItemView.UpdateColor()`（public，`UpdateStaticInfo`/`GridItemView.UpdateInfo` 末尾都调）
  —— 可用成员 `Item` / `IsSearched` / `ColorPanel` / `BackgroundColor` / `SelectedColor` /
  `Highlighted` / `HighlightedGlobally` / `ItemController`(类型 `ItemController`) / `ItemOwner`(`IItemOwner`)
- `ItemSpecificationPanel.method_1()`（名字没变，末尾 `_itemLabels.SetWeightText(...)`）
- `Item.GetMergedItemContent()` → 现在是 `EFT.InventoryLogic.ItemExtensions` 的**扩展方法**
- `ItemController.RootItem`、`IItemOwner`（接口本身也有 `RootItem`）、`HideoutGameWorld`、`GameWorld.MainPlayer`
- `ItemTemplate.Width/.Height`

## 护甲等级着色（4.1.6 新增功能）
- **覆盖范围不需要按类型判断**：凡是带 `ArmorComponent` 的物品都自动覆盖
  - 防弹衣本体 `armorClass = 0`、弹挂甲本体 `armorClass = 0`（改成插板载体），真实等级在内部软甲/插板
  - **头盔本体直接带 `armorClass`**（如 SLAAP = 5），面罩另算，取最高
  - 弹挂甲靠插槽 `_mergeSlotWithChildren = true`（`Front_plate`/`Back_plate`/`Soft_armor_front`/`Soft_armor_back`）
    → `GetMergedItemContent()` 能带出内置软甲
  → 必须遍历 `item.GetMergedItemContent()` 取 `ArmorComponent.ArmorClass` 的**最大值**，只读本体会全跳过
- `ArmorComponent.ArmorClass` = `public int => Template.ArmorClass`；
  `CompositeArmorComponent : ArmorComponent`（`GetItemComponent<T>()` 用 `as T` 匹配，拿基类也能命中）
- 等级分布：有等级 452 件（1级13/2级128/3级198/4级67/5级26/6级18）；
  `MaterialType`：BodyArmor 512（含 214 件 0 级本体）/ Helmet 198 / GlassVisor 17
- 挂点（`src/ItemNamePatch.cs`，嵌套类分组避免 HarmonyPatch 构造函数重载歧义）：
  - `GridItemView.UpdateItemName()`（public，格子/列表名称）→ 注入 `___ItemOwner` / `___ItemController`
    （基类 `ItemView` 的 protected 字段，HarmonyX `AccessTools.Field` 会遍历基类）
  - `ItemSpecificationPanel.method_0()`（public 无参，悬停面板标题）→ 注入 `____item` /
    `____itemLabels` / `____itemOwner` / `____itemController`（4 个下划线）
- 名称标签：`GridItemView.Caption`（`public TextMeshProUGUI`，游戏从不改其 color）；
  `ItemInfoWindowLabels._caption`（`public CustomTextMeshProUGUI : TextMeshProUGUI : TMP_Text`）
- **⚠️ 对象池陷阱**：`GridItemView` 复用，非护甲/子弹时必须还原原色（`ConditionalWeakTable<TMP_Text,ColorBox>` 按标签记原色）
- **⚠️ `ModConfig` 字段名必须叫 `ArmorClassColoring`**，叫 `ArmorClass` 会遮蔽静态类 `LootPerSlotTag.ArmorClass`

## 子弹穿透等级着色（4.1.6 新增功能）
- `EFT.InventoryLogic.Ammo : StackableItem`；`Ammo.PenetrationPower = public int`（Ammo.cs:218）
- **⚠️ `Rocket : Ammo`** → RPG 火箭弹（`patron_725` 穿透 100）也会被 `item is Ammo` 命中（用户确认保留）
- 「穿透等级」= **能击穿的最高护甲等级**（1~6），默认阈值 10/20/30/40/50/60
  → 颜色语义与护甲一致：红色子弹 = 能打穿红色护甲
- 真子弹 208 种，穿透力 0~115；分档：不标记 56 / 1级49 / 2级31 / 3级32 / 4级21 / 5级9 / 6级10
- 等级文字默认 `" 穿{0}"`（显示「 穿6」），与护甲的「 6级」区分
- 阈值容错：`NormalizeThresholds()` 补成 6 个 + **升序排序**；第一个阈值改 0 → 连打不穿 1 级的也标

## 两个「按等级上色」功能的公共实现
- `ModConfig.cs` 里 `LevelColorConfig` 抽象基类（Enabled/ShowOnName/ShowLevelText/LevelTextFormat/
  Colors/Resolved/GetColor/FormatLevelText/ResolveColors），`ArmorClassConfig` 与
  `AmmoPenetrationConfig` 都派生自它
- **⚠️ `ResolveColors()` 必须是 `internal` 不能是 `protected`**：调用方 `ModConfig.NormalizeArmorClass()`
  不是派生类，`protected` 跨类调用会 **CS1540** 编译失败
- `ItemNamePatch.Apply()` 判定顺序：公共条件 `allowed` → `item is Ammo` ? 穿透配置 : 护甲配置 → 命中上色否则还原原色

## 判断「物品是不是自己的」判据（沿用，逻辑不变）
- 主判据：`ItemView.ItemController == ItemView.ItemOwner`（游戏自己就这么判）
- 区分装备树 / 仓库：物品根 == `ItemController.RootItem` → 装备树；否则仓库
- 父链上溯：`CurrentAddress → Container → ParentItem`，**一旦 `container is IItemOwner` 就停**
- 场景判定：`world.GetType().Name == "HideoutGameWorld"` 排掉藏身处

## 可选替代挂点
- `Item.BackgroundColor`（`public TaxonomyColor => Template.BackgroundColor`，有 `.ToColor()`）
  —— QuickPriceLite 就是 patch 这个 getter 做背景着色的，4.1.6 上验证可用

## 历史（3.7.1 时代，仅作参考）
- `TraderControllerClass` 构造给 RootItem/QuestStash/QuestRaid/Stash 塞自指地址 `GClass2577(this)`；
  `ParentItem` 直接返回 RootItem → 必须靠 `container is IItemOwner` 终止上溯。
- `Player.Inventory`/`Player.Equipment` 是 protected；`Profile.Inventory` 是 public 字段。
- 旧价格表：`Aki_Data/Server/database/templates/handbook.json`（2948 条）。

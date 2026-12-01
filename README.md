# LootPerSlotTag

[中文](README.md) | [English](README_EN.md)

一个适用于《逃离塔科夫》单机版 **SPT 4.1.6**（EFT `0.16.9.5.40743` / BepInEx `5.4.23` + HarmonyX）的 BepInEx 客户端拾取助手 Mod。按**单格价值**自动给物品格子背景分档上色，并在物品名称上同步标注**护甲等级**与**子弹穿透等级**，悬停面板直接展示收购总价与单格价值。

## 功能特性

### 1. 单格价值背景着色（五档分色）
- **价值计算公式**：
  - `物品总价 = Σ(本体 + 已装配件 + 弹匣内弹药 / 内置插板) 的 handbook 基准价 × 堆叠数`（背包/弹挂等容器只算本体，不计入格子内物品）
  - `收购价 = 物品总价 × traderPriceCoefficient`
  - `单格价值 = 收购价 ÷ 物品实际占用格数`（含折叠态与配件外扩）
- **默认五档颜色**（均可在配置文件自定义门槛与 `#RRGGBBAA` 颜色）：
  | 单格价值（₽） | 颜色 | 默认色值 |
  | :--- | :--- | :--- |
  | `< 10,000` | 不标记 | 保持游戏原色 |
  | `10,000 ~ 19,999` | 绿 | `#4CAF504D` |
  | `20,000 ~ 29,999` | 蓝 | `#1E88E54D` |
  | `30,000 ~ 39,999` | 紫 | `#9C27B04D` |
  | `40,000 ~ 49,999` | 黄（高饱和琥珀金） | `#FFC400CC` |
  | `≥ 50,000` | 红 | `#E539354D` |
- **智能过滤（均可配置）**：
  - 默认战局与藏身处/仓库均生效（`applyInRaidOnly: false`）。
  - 默认不标记自己身上/弹挂/背包/口袋/安全箱里的物品（`markOwnItems: false`，仓库不受影响）。
  - 默认不标记未鉴定物品，避免提前剧透（`highlightUnexaminedItems: false`）。

### 2. 护甲等级名称着色 + 文字后缀
- 在**物品名称文字**通道上着色（与单格价值背景色互不冲突），覆盖格子内名称与悬停面板标题，并在名称后追加等级文字（如 `6B13 防弹衣 6级`）。
- 覆盖防弹衣、头盔、弹挂甲、面罩、独立插板，自动遍历本体与内部软甲/插板取**最高护甲等级**。
- 默认 1~6 级渐变配色：`灰 → 绿 → 蓝 → 紫 → 橙 → 红`。

### 3. 子弹穿透等级名称着色 + 文字后缀
- 将子弹穿透力映射为能击穿的最高护甲等级（默认阈值 `10 / 20 / 30 / 40 / 50 / 60` 对应 1~6 级），名称按同款六档配色着色并追加文字（如 ` 穿6`）。
- **颜色语义与护甲一致**：红色子弹即可击穿红色护甲。

### 4. 悬停信息面板数值显示
- 在物品信息面板的“重量”行末尾追加**收购总价**与**单格价值**，例如：
  ```text
  1.23 kg  |  麻瓜 1,234,567 ₽  |  单格 30,864 ₽
  ```
- 两个数值可分别开关（`showTraderPriceOnTooltip` / `showPerSlotOnTooltip`）。

---

## 前置依赖与兼容性

- **前置依赖（必装）**：必须预先安装**对应版本的 MG-MOD（麻瓜商人 Mod）**，否则无法读取麻瓜商人的收购价格数据（本 Mod 的悬停总价与默认 `1.0` 全额收购系数均基于 MG-MOD 麻瓜商人）。
- **已验证版本**：SPT `4.1.6`（EFT `0.16.9.5.40743`，BepInEx `5.4.23`）+ 对应版本 MG-MOD。
- **其他版本**：其他 SPT 4.x 版本请自行测试；不兼容 SPT 3.x（4.x 的符号命名与 `handbook.json` 路径均已变更）。

---

## 玩家安装指南

本 Mod 为纯客户端插件（BepInEx Plugin），无需额外服务端组件（**前提是服务端已正确安装对应版本的 MG-MOD**）。

1. 从本仓库的 **Releases** 页面下载 `LootPerSlotTag.dll`（可选同时下载默认配置 `LootPerSlotTag.jsonc`；或按下方“从源码构建”自行编译）。
2. 在你的 SPT 游戏目录下创建插件子目录，并将文件放入其中：
   ```text
   <SPT安装目录>\BepInEx\plugins\LootPerSlotTag\LootPerSlotTag.dll
   <SPT安装目录>\BepInEx\plugins\LootPerSlotTag\LootPerSlotTag.jsonc   (可选，不放则首次启动自动生成)
   ```
3. 启动游戏。若加载成功，可在 `<SPT安装目录>\BepInEx\LogOutput.log` 中看到类似日志：
   ```text
   [Info   :LootPerSlotTag] [LPS] 就绪：handbook 价格 4288 条 / 分级 5 档 / 商人系数 1 / ...
   ```

---

## 配置说明

配置文件 `LootPerSlotTag.jsonc` 位于 `LootPerSlotTag.dll` **同级目录**，支持 `//` 与 `/* */` 注释。首次启动游戏时如果文件不存在，插件会自动生成带完整中文注释的默认配置。

### 常用配置项

| 配置项 | 默认值 | 说明 |
| :--- | :--- | :--- |
| `enabled` | `true` | Mod 总开关 |
| `applyInRaidOnly` | `false` | `true` 仅在战局内生效；`false` 战局与藏身处/仓库均生效 |
| `highlightUnexaminedItems` | `false` | 是否标记未鉴定物品 |
| `markOwnItems` | `false` | 是否标记自己身上/背包/安全箱内的物品（仓库始终标记） |
| `priceThresholds` | `10000` ~ `50000` | 五档单格价值门槛，顺序随意，程序自动按从高到低判定 |
| `colors` | 见上表 | 五档背景颜色（`#RRGGBB` 或 `#RRGGBBAA`） |
| `traderPriceCoefficient` | `1.0` | **商人收购系数**。默认值 `1.0` 对应全额收购商人（如 MG-MOD 麻瓜商人，`buy_price_coef = 0`）；若使用原版商人（如 Prapor `buy_price_coef = 50`），建议改为 `0.5` |
| `handbookPath` | `SPT_Runtime/SPT_Data/database/templates/handbook.json` | 服务端价格表路径（相对路径按 SPT 根目录解析） |
| `showTraderPriceOnTooltip` | `true` | 悬停信息面板是否显示收购总价 |
| `showPerSlotOnTooltip` | `true` | 悬停信息面板是否显示单格价值 |
| `armorClassColoring` | 开启 | 护甲名称着色、后缀格式（默认 `" {0}级"`）及 1~6 级配色 |
| `ammoPenetrationColoring` | 开启 | 子弹名称着色、后缀格式（默认 `" 穿{0}"`）、6 档穿透阈值及配色 |

---

## 从源码构建

### 前置要求
- [.NET SDK](https://dotnet.microsoft.com/download)（如 .NET 8.0 SDK，项目已引用 `Microsoft.NETFramework.ReferenceAssemblies` 以支持跨平台编译 `net472`）。
- 本地已安装 SPT 4.1.6（编译时引用游戏 `Managed/` 与 `BepInEx/core/` 下的程序集）。

### 构建步骤

**方式 A：通用命令（Windows PowerShell / CMD）**
```powershell
dotnet build LootPerSlotTag.csproj -c Release -p:GameDir="C:\Games\SPT"
```

**方式 B：Linux / WSL（或直接使用内置脚本 `build.sh`）**
```bash
# 仅编译
dotnet build LootPerSlotTag.csproj -c Release -p:GameDir="/mnt/e/GAME/EFT"

# 编译并自动部署到游戏 BepInEx/plugins/LootPerSlotTag/（不会覆盖已有配置）
GAME_DIR=/mnt/e/GAME/EFT bash build.sh
```

### 构建产物位置
编译完成后，生成的 Mod 文件位于：
```text
bin/LootPerSlotTag.dll
```
将 `bin/LootPerSlotTag.dll` 复制到 `<SPT安装目录>\BepInEx\plugins\LootPerSlotTag\` 即可使用。

---

## 项目结构

```text
LootPerSlotTag/
├── LootPerSlotTag.csproj        # .NET Framework 4.7.2 插件项目文件
├── LootPerSlotTag.jsonc         # 默认配置文件模板（带详细注释）
├── build.sh                     # WSL/Linux 一键编译与部署脚本
├── src/
│   ├── Plugin.cs                # BepInEx 插件入口与 Harmony 补丁注册
│   ├── ModConfig.cs             # JSONC 配置解析与默认模板
│   ├── PriceTable.cs            # handbook.json 价格表加载
│   ├── ValueCalculator.cs       # 总价、收购价与单格价值计算
│   ├── PlayerInventory.cs       # 判断战局状态与物品是否属于玩家自身
│   ├── ItemViewColorPatch.cs    # 物品格子背景着色补丁
│   ├── SpecPanelPatch.cs        # 悬停面板价格与单格价值注入
│   ├── ItemNamePatch.cs         # 护甲/子弹名称着色与等级文字后缀补丁
│   ├── ArmorClass.cs            # 护甲（含内部插板/软甲）最高等级解析
│   └── AmmoPenetration.cs       # 子弹穿透力读取与等级映射
├── .gitignore
├── LICENSE                      # MIT 开源协议
├── README.md                    # 中文说明文档
└── README_EN.md                 # English README
```

---

## 开源协议

本项目基于 [MIT License](LICENSE) 开源。

# LootPerSlotTag

[中文](README.md) | [English](README_EN.md)

A BepInEx client-side loot assistant mod for Single Player Tarkov (**SPT 4.1.6** / EFT `0.16.9.5.40743` / BepInEx `5.4.23` + HarmonyX). It color-codes item grid backgrounds by **value per slot**, highlights **armor class** and **ammo penetration tier** on item names, and appends total trader sell price & per-slot value to the inspection tooltip.

## Features

### 1. Per-Slot Value Background Highlighting (5 Tiers)
- **Valuation formula**:
  - `Total Base Value = Σ(item + attached mods + magazine ammo / armor plates) handbook price × stack count` (containers like backpacks/rigs only count the container itself)
  - `Trader Sell Price = Total Base Value × traderPriceCoefficient`
  - `Per-Slot Value = Trader Sell Price ÷ actual occupied cells` (accounts for folded stocks & mod size expansion)
- **Default 5 tiers** (thresholds and `#RRGGBBAA` colors are fully configurable):
  | Per-Slot Value (₽) | Tier Color | Default Hex |
  | :--- | :--- | :--- |
  | `< 10,000` | Unmarked | Game default |
  | `10,000 – 19,999` | Green | `#4CAF504D` |
  | `20,000 – 29,999` | Blue | `#1E88E54D` |
  | `30,000 – 39,999` | Purple | `#9C27B04D` |
  | `40,000 – 49,999` | Yellow (Amber Gold) | `#FFC400CC` |
  | `≥ 50,000` | Red | `#E539354D` |
- **Smart filtering (all configurable)**:
  - Enabled in both raid and hideout/stash by default (`applyInRaidOnly: false`).
  - Skips items currently equipped or carried on your PMC (`markOwnItems: false`; stash is still highlighted).
  - Skips unexamined items by default to avoid spoiling loot (`highlightUnexaminedItems: false`).

### 2. Armor Class Name Coloring & Level Suffix
- Colors the **item name text** (grid caption & inspect window title) so it never conflicts with the per-slot background color, and appends a level suffix (default: `" {0}级"`, configurable e.g. `" Lv.{0}"`).
- Covers body armor, helmets, armored rigs, face shields, and loose plates — automatically resolves the **highest armor class** across the item and any inserted soft armor/plates.
- Default 6-tier gradient (Class 1–6): `Gray → Green → Blue → Purple → Orange → Red`.

### 3. Ammo Penetration Name Coloring & Tier Suffix
- Maps `PenetrationPower` to the highest armor class it can defeat (default thresholds: `10 / 20 / 30 / 40 / 50 / 60` for Tiers 1–6), coloring ammo names with the same 6-tier palette and appending a suffix (default: `" 穿{0}"`, configurable e.g. `" P{0}"`).
- **Shared color semantics with armor**: Red ammo penetrates red armor.

### 4. Inspection Panel Value Readout
- Appends estimated trader sell price and per-slot value to the weight line of the item inspection panel:
  ```text
  1.23 kg  |  麻瓜 1,234,567 ₽  |  单格 30,864 ₽
  ```
- Each readout can be toggled independently (`showTraderPriceOnTooltip` / `showPerSlotOnTooltip`).

---

## Prerequisites & Compatibility

- **Required Prerequisite**: You **must** install the **matching version of MG-MOD (Muggle Trader / 麻瓜商人)** first; otherwise this mod cannot read MG-MOD trader data (both the tooltip sell price and the default `1.0` buyback coefficient rely on MG-MOD).
- **Verified on**: SPT `4.1.6` (EFT `0.16.9.5.40743`, BepInEx `5.4.23`) + matching MG-MOD.
- **Other versions**: Other SPT 4.x releases are untested. Not compatible with SPT 3.x (symbol names and `handbook.json` paths changed in SPT 4.x).

---

## Installation (For Players)

This is a client-only BepInEx plugin (**requires the matching version of MG-MOD to be installed first**).

1. Download `LootPerSlotTag.dll` from the **Releases** page (optionally grab `LootPerSlotTag.jsonc` too, or build from source).
2. Place the files into a subfolder under your SPT BepInEx plugins directory:
   ```text
   <SPT_ROOT>\BepInEx\plugins\LootPerSlotTag\LootPerSlotTag.dll
   <SPT_ROOT>\BepInEx\plugins\LootPerSlotTag\LootPerSlotTag.jsonc   (optional; auto-generated on first launch)
   ```
3. Launch the game. You can verify it loaded in `<SPT_ROOT>\BepInEx\LogOutput.log`:
   ```text
   [Info   :LootPerSlotTag] [LPS] 就绪：handbook 价格 4288 条 / 分级 5 档 / 商人系数 1 / ...
   ```

---

## Configuration

`LootPerSlotTag.jsonc` lives in the **same folder** as `LootPerSlotTag.dll` and supports `//` and `/* */` comments. If missing, a fully commented default config is generated automatically on first launch.

### Key Options

| Option | Default | Description |
| :--- | :--- | :--- |
| `enabled` | `true` | Master toggle for the mod |
| `applyInRaidOnly` | `false` | `true` = highlight in raid only; `false` = raid + hideout/stash |
| `highlightUnexaminedItems` | `false` | Whether to highlight unexamined items |
| `markOwnItems` | `false` | Whether to highlight equipped/carried PMC items (stash is always highlighted) |
| `priceThresholds` | `10000` – `50000` | Per-slot thresholds for the 5 color tiers (auto-sorted descending) |
| `colors` | See table above | Background hex colors (`#RRGGBB` or `#RRGGBBAA`) |
| `traderPriceCoefficient` | `1.0` | **Trader buyback multiplier**. Default `1.0` matches 100% buyback traders (e.g., MG-MOD with `buy_price_coef = 0`); for vanilla traders (e.g., Prapor `buy_price_coef = 50`), set this to `0.5` |
| `handbookPath` | `SPT_Runtime/SPT_Data/database/templates/handbook.json` | Path to SPT's handbook price table (relative to SPT root) |
| `showTraderPriceOnTooltip` | `true` | Show total trader sell price on the inspection panel |
| `showPerSlotOnTooltip` | `true` | Show per-slot value on the inspection panel |
| `armorClassColoring` | Enabled | Armor name coloring, suffix format (e.g. `" Lv.{0}"`), and Class 1–6 colors |
| `ammoPenetrationColoring` | Enabled | Ammo name coloring, suffix format (e.g. `" P{0}"`), 6 penetration thresholds, and colors |

---

## Building from Source

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download) (e.g. .NET 8.0 SDK; the project references `Microsoft.NETFramework.ReferenceAssemblies` so `net472` builds on Windows, Linux, and WSL).
- A local SPT 4.1.6 installation (references assemblies from `EscapeFromTarkov_Data/Managed/` and `BepInEx/core/`).

### Build Commands

**Windows (PowerShell / CMD):**
```powershell
dotnet build LootPerSlotTag.csproj -c Release -p:GameDir="C:\Games\SPT"
```

**Linux / WSL (or use the included `build.sh`):**
```bash
# Build only
dotnet build LootPerSlotTag.csproj -c Release -p:GameDir="/mnt/e/GAME/EFT"

# Build & deploy to BepInEx/plugins/LootPerSlotTag/ (preserves existing jsonc)
GAME_DIR=/mnt/e/GAME/EFT bash build.sh
```

### Build Output
The compiled plugin is written to:
```text
bin/LootPerSlotTag.dll
```
Copy `bin/LootPerSlotTag.dll` into `<SPT_ROOT>\BepInEx\plugins\LootPerSlotTag\`.

---

## Project Structure

```text
LootPerSlotTag/
├── LootPerSlotTag.csproj        # .NET Framework 4.7.2 plugin project
├── LootPerSlotTag.jsonc         # Default commented JSONC configuration template
├── build.sh                     # WSL/Linux build & deploy script
├── src/
│   ├── Plugin.cs                # BepInEx entry point & Harmony assembly patching
│   ├── ModConfig.cs             # JSONC parser & default config generator
│   ├── PriceTable.cs            # handbook.json price table loader
│   ├── ValueCalculator.cs       # Total value, trader sell price & per-slot value calculation
│   ├── PlayerInventory.cs       # Raid state & own-item ownership detection
│   ├── ItemViewColorPatch.cs    # Grid item background color Harmony patch
│   ├── SpecPanelPatch.cs        # Inspection panel price & per-slot value readout
│   ├── ItemNamePatch.cs         # Armor/ammo name coloring & level suffix patch
│   ├── ArmorClass.cs            # Max armor class resolver (including plates/soft armor)
│   └── AmmoPenetration.cs       # Ammo penetration power & tier mapping
├── .gitignore
├── LICENSE                      # MIT License
├── README.md                    # Chinese README
└── README_EN.md                 # English README
```

---

## License

This project is licensed under the [MIT License](LICENSE).

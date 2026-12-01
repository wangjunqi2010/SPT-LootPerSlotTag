#!/usr/bin/env bash
# ============================================================
#  LootPerSlotTag 构建 + 部署脚本（在 WSL Ubuntu 里执行）
#  目标环境：SPT 4.1.6 / Tarkov 0.16.9.5
#
#  用法：
#      cd /mnt/e/CODE/MOD/LootPerSlotTag
#      bash build.sh
#
#  游戏装在别处时：
#      GAME_DIR=/mnt/d/EFT bash build.sh
# ============================================================
set -euo pipefail

GAME_DIR="${GAME_DIR:-/mnt/e/GAME/EFT}"
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PLUGIN_DIR="$GAME_DIR/BepInEx/plugins/LootPerSlotTag"

# ---------- 找 dotnet ----------
if [ -x "$HOME/.dotnet/dotnet" ]; then
    DOTNET="$HOME/.dotnet/dotnet"
elif command -v dotnet >/dev/null 2>&1; then
    DOTNET="$(command -v dotnet)"
else
    echo "[X] 找不到 dotnet，请先安装 .NET SDK（8.0 即可）" >&2
    exit 1
fi
echo "[*] dotnet : $DOTNET"
echo "[*] SDK    : $("$DOTNET" --version)"

# ---------- 校验游戏目录 ----------
if [ ! -f "$GAME_DIR/EscapeFromTarkov_Data/Managed/Assembly-CSharp.dll" ]; then
    echo "[X] 游戏目录不正确：$GAME_DIR" >&2
    echo "    可用 GAME_DIR=/mnt/x/EFT bash build.sh 指定" >&2
    exit 1
fi

# ---------- 编译 ----------
cd "$SCRIPT_DIR"
echo "[*] 编译中 ..."
"$DOTNET" build LootPerSlotTag.csproj -c Release -p:GameDir="$GAME_DIR"

# ---------- 部署 ----------
mkdir -p "$PLUGIN_DIR"
cp -f "$SCRIPT_DIR/bin/LootPerSlotTag.dll" "$PLUGIN_DIR/LootPerSlotTag.dll"

# 配置文件只在目标不存在时才复制，避免覆盖你自己改过的门槛
if [ -f "$PLUGIN_DIR/LootPerSlotTag.jsonc" ]; then
    echo "[i]  已存在配置，保持不动：$PLUGIN_DIR/LootPerSlotTag.jsonc"
else
    cp -f "$SCRIPT_DIR/LootPerSlotTag.jsonc" "$PLUGIN_DIR/LootPerSlotTag.jsonc"
    echo "[i]  已部署默认配置：$PLUGIN_DIR/LootPerSlotTag.jsonc"
fi

echo ""
echo "[OK] 已部署： $PLUGIN_DIR/LootPerSlotTag.dll"
echo "[i]  改价格门槛：编辑 $PLUGIN_DIR/LootPerSlotTag.jsonc 里的 priceThresholds"

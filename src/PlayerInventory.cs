using Comfort.Common;
using EFT.InventoryLogic;

namespace LootPerSlotTag
{
    /// <summary>
    /// 判断一件物品要不要跳过着色（也就是「已经是我自己的东西了」）。
    ///
    /// 目标口径：
    ///   - 装备 / 弹挂 / 背包 / 口袋 / 安全箱 —— **不标**（已经是你的了，标了只是干扰）
    ///   - 仓库（Stash）里的物品            —— **要标**（整理仓库时正好看哪些值钱）
    ///   - 战利品（尸体 / 搜刮容器 / 地面）  —— 要标
    ///
    /// ------------------------------------------------------------------
    /// 判据 1（主）：ItemView.ItemController == ItemView.ItemOwner
    ///
    /// 这是游戏自己用的写法 —— 见 GridItemView / SlotView：
    ///     if (this.ItemController != this.ItemOwner) { ...RegisterView... }
    /// 「操作者 != 所有者」就是「在看别人的东西」。
    ///
    /// 好处：完全不依赖 GameWorld / MainPlayer。这点很关键 —— 藏身处
    /// （HideoutPlayer 用的是 profile.Clone() 建的 InventoryController）
    /// 和装备预设界面下，拿 MainPlayer.Profile.Inventory.Equipment 去比对会整个失效。
    ///
    /// ------------------------------------------------------------------
    /// 判据 1 命中后还要再分一层：仓库也算「自己的」，但仓库要标。
    ///
    /// 靠控制器自己的 RootItem 区分：
    ///   InventoryController 构造函数用 profile.InventoryInfo.Equipment 当 RootItem
    ///   → 玩家 inventory controller 的 RootItem 就是**装备根**（InventoryEquipment）。
    ///   于是：
    ///     物品根 == controller.RootItem  -> 装备树 -> 跳过
    ///     物品根 != controller.RootItem  -> 仓库等 -> 照常标色
    ///
    /// ------------------------------------------------------------------
    /// 判据 2（兜底）：物品根 == 玩家装备根。只在判据 1 用不了时（ItemController 为 null）生效。
    ///
    /// ==================================================================
    /// 4.1.6 适配（Tarkov 0.16.9.5）—— 只是类名变了，判定逻辑一行没动：
    ///   TraderControllerClass     -> ItemController（EFT.InventoryLogic）
    ///   InventoryControllerClass  -> InventoryController
    ///   EquipmentClass            -> InventoryEquipment（: CompoundItem : Item）
    ///   StashClass                -> Stash（: CompoundItem : Item）
    ///   Item.CurrentAddress 由字段变成属性 { get; set; }，用法不变
    /// </summary>
    public static class PlayerInventory
    {
        /// <summary>
        /// true = 确实在战局里。
        ///
        /// 注意：藏身处**也有** GameWorld（HideoutGameWorld : ClientLocalGameWorld），
        /// 所以光判 Singleton&lt;GameWorld&gt;.Instantiated 会把藏身处也放进来，
        /// 「applyInRaidOnly」就形同虚设。这里按类型名把藏身处排掉 ——
        /// 按名字判可以避免跟着版本改类名（4.1.6 里它已经是 public 了，但名字判更省事）。
        /// </summary>
        public static bool IsInRaid
        {
            get
            {
                try
                {
                    if (!Singleton<EFT.GameWorld>.Instantiated)
                    {
                        return false;
                    }

                    EFT.GameWorld world = Singleton<EFT.GameWorld>.Instance;
                    if (world == null)
                    {
                        return false;
                    }

                    if (world.GetType().Name == "HideoutGameWorld")
                    {
                        return false;
                    }

                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }

        /// <summary>
        /// true = 这件物品该跳过着色（是自己的装备 / 弹挂 / 背包 / 口袋 / 安全箱）。
        /// itemOwner / itemController 直接从 ItemView 的两个 protected 字段注入。
        /// </summary>
        public static bool IsOwnItem(Item item, IItemOwner itemOwner, ItemController itemController)
        {
            try
            {
                // 判据 1：操作者就是所有者 —— 这件东西属于操作者自己
                if (itemOwner != null && itemController != null &&
                    ReferenceEquals(itemOwner, itemController))
                {
                    Item root = GetRootItem(item);
                    Item controllerRoot = itemController.RootItem;

                    if (root == null || controllerRoot == null)
                    {
                        return true;
                    }

                    // 是装备树 -> 跳过；是仓库等其它根 -> 交给下面的逻辑标色
                    return ReferenceEquals(root, controllerRoot);
                }

                if (item == null)
                {
                    return false;
                }

                // 判据 2（兜底）：物品根就是玩家装备根
                Item equipment;
                if (TryGetPlayerEquipment(out equipment))
                {
                    Item root = GetRootItem(item);
                    if (root != null && ReferenceEquals(root, equipment))
                    {
                        return true;
                    }
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        // =====================================================================

        /// <summary>玩家装备根（InventoryEquipment）。拿不到时返回 false。</summary>
        private static bool TryGetPlayerEquipment(out Item equipment)
        {
            equipment = null;

            try
            {
                if (!Singleton<EFT.GameWorld>.Instantiated)
                {
                    return false;
                }

                EFT.GameWorld world = Singleton<EFT.GameWorld>.Instance;
                if (world == null)
                {
                    return false;
                }

                EFT.Player player = world.MainPlayer;
                if (player == null)
                {
                    return false;
                }

                EFT.Profile profile = player.Profile;
                if (profile == null || profile.Inventory == null)
                {
                    return false;
                }

                equipment = profile.Inventory.Equipment;
                return equipment != null;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 沿 CurrentAddress -> Container -> ParentItem 爬到这条物品树的根。
        ///
        /// 两个坑（3.7.1 时代就存在，4.1.6 依然如此）：
        /// 1. 根物品的 CurrentAddress **不是 null** —— ItemController 的构造函数会给
        ///    自己的 RootItem 塞一个自指地址（RootItem.CurrentAddress = CreateItemAddress()），
        ///    其 Container 就是 owner 本身。
        /// 2. ItemController.ParentItem 直接返回 RootItem，所以如果不拦住，
        ///    从仓库物品上溯会「爬」进装备根（Stash -> 控制器 -> Equipment），
        ///    仓库就会被误判成装备树。
        ///
        /// 处理办法：一旦发现 address.Container 是个 IItemOwner（也就是控制器），
        /// 说明 current 已经是这条树的根，立刻停下。
        /// </summary>
        private static Item GetRootItem(Item item)
        {
            Item current = item;
            for (int guard = 0; guard < 64; guard++)
            {
                ItemAddress address = current.CurrentAddress;
                if (address == null)
                {
                    break;
                }

                IContainer container = address.Container;
                if (container == null)
                {
                    break;
                }

                // 容器是所有者（控制器）-> current 就是这条树的根
                if (container is IItemOwner)
                {
                    break;
                }

                Item parent = container.ParentItem;
                if (parent == null || ReferenceEquals(parent, current))
                {
                    break;
                }

                current = parent;
            }

            return current;
        }

        /// <summary>
        /// 一次性诊断信息。插件第一次给物品着色时打一行到日志，
        /// 万一归属判断还是不对，看这行就能定位是「场景类型不对」还是「拿不到玩家」。
        /// </summary>
        public static string Diagnose()
        {
            try
            {
                if (!Singleton<EFT.GameWorld>.Instantiated)
                {
                    return "GameWorld 未实例化（不在任何场景里）";
                }

                EFT.GameWorld world = Singleton<EFT.GameWorld>.Instance;
                if (world == null)
                {
                    return "GameWorld 为 null";
                }

                string worldType = world.GetType().Name;
                EFT.Player player = world.MainPlayer;
                if (player == null)
                {
                    return string.Format("世界={0} / MainPlayer=null（判据 2 会失效，只剩判据 1）", worldType);
                }

                EFT.Profile profile = player.Profile;
                string equipment = "null";
                string stash = "null";
                if (profile != null && profile.Inventory != null)
                {
                    if (profile.Inventory.Equipment != null)
                    {
                        equipment = profile.Inventory.Equipment.GetType().Name;
                    }
                    if (profile.Inventory.Stash != null)
                    {
                        stash = profile.Inventory.Stash.GetType().Name;
                    }
                }

                return string.Format(
                    "世界={0} / 战局内={1} / 玩家={2} / 装备根={3} / 仓库根={4}",
                    worldType,
                    worldType != "HideoutGameWorld",
                    player.GetType().Name,
                    equipment,
                    stash);
            }
            catch (System.Exception e)
            {
                return "诊断异常：" + e.Message;
            }
        }
    }
}

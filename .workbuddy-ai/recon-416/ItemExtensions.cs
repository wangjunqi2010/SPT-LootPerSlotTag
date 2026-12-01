using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using Diz.DependencyManager;
using Diz.Resources;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x02001A56 RID: 6742
	public static class ItemExtensions
	{
		// Token: 0x0600CE19 RID: 52761 RVA: 0x001FFC78 File Offset: 0x001FDE78
		public static int GetIndexOfItemType(this Item i)
		{
			return ItemSorter.IndexOf(i.GetType());
		}

		// Token: 0x0600CE1A RID: 52762 RVA: 0x001FFC85 File Offset: 0x001FDE85
		public static IEnumerable<T> GetComponents<T>(this IEnumerable<Item> items) where T : class, IItemComponent
		{
			ItemExtensions.CG_GetComponents<T> cg_GetComponents = new ItemExtensions.CG_GetComponents<T>(-2);
			cg_GetComponents.ienumerable_1 = items;
			return cg_GetComponents;
		}

		// Token: 0x0600CE1B RID: 52763 RVA: 0x001FFC95 File Offset: 0x001FDE95
		public static IEnumerable<Item> GetAllItems(this Item topLevelItem)
		{
			ItemExtensions.CG_GetAllItems1 cg_GetAllItems = new ItemExtensions.CG_GetAllItems1(-2);
			cg_GetAllItems.item_2 = topLevelItem;
			return cg_GetAllItems;
		}

		// Token: 0x0600CE1C RID: 52764 RVA: 0x001FFCA5 File Offset: 0x001FDEA5
		public static IEnumerable<Item> GetAllItemsFromCollection(this ContainerCollection topLevelCollection)
		{
			ItemExtensions.CG_GetAllItemsFromCollection cg_GetAllItemsFromCollection = new ItemExtensions.CG_GetAllItemsFromCollection(-2);
			cg_GetAllItemsFromCollection.ContainerCollection_1 = topLevelCollection;
			return cg_GetAllItemsFromCollection;
		}

		// Token: 0x0600CE1D RID: 52765 RVA: 0x001FFCB5 File Offset: 0x001FDEB5
		public static IEnumerable<Item> GetAllItemsFromGridItemCollectionNonAlloc(this GridItemCollection gridItemCollection, List<Item> preAllocatedList)
		{
			ItemExtensions.CG_GetAllItemsFromGridItemCollectionNonAlloc cg_GetAllItemsFromGridItemCollectionNonAlloc = new ItemExtensions.CG_GetAllItemsFromGridItemCollectionNonAlloc(-2);
			cg_GetAllItemsFromGridItemCollectionNonAlloc.GridItemCollection_1 = gridItemCollection;
			cg_GetAllItemsFromGridItemCollectionNonAlloc.list_1 = preAllocatedList;
			return cg_GetAllItemsFromGridItemCollectionNonAlloc;
		}

		// Token: 0x0600CE1E RID: 52766 RVA: 0x001FFCCC File Offset: 0x001FDECC
		public static IEnumerable<Item> GetAllItems(this Item topLevelItem, [CanBeNull] Predicate<ContainerCollection> goInsideItemPredicate, [CanBeNull] Predicate<IContainer> goInsideContainerPredicate)
		{
			ItemExtensions.CG_GetAllItems cg_GetAllItems = new ItemExtensions.CG_GetAllItems(-2);
			cg_GetAllItems.item_2 = topLevelItem;
			cg_GetAllItems.predicate_1 = goInsideItemPredicate;
			cg_GetAllItems.predicate_3 = goInsideContainerPredicate;
			return cg_GetAllItems;
		}

		// Token: 0x0600CE1F RID: 52767 RVA: 0x001FFCEA File Offset: 0x001FDEEA
		public static IEnumerable<Item> GetAllItems(this Item topLevelItem, Predicate<IContainer> goDeeperPredicate)
		{
			return topLevelItem.GetAllItems(null, goDeeperPredicate);
		}

		// Token: 0x0600CE20 RID: 52768 RVA: 0x001FFCF4 File Offset: 0x001FDEF4
		public static IEnumerable<Item> GetAllItems(this Item topLevelItem, Predicate<ContainerCollection> goDeeperPredicate)
		{
			return topLevelItem.GetAllItems(goDeeperPredicate, null);
		}

		// Token: 0x0600CE21 RID: 52769 RVA: 0x001FFCFE File Offset: 0x001FDEFE
		public static IEnumerable<Item> GetAllItemsFromCollections(this IEnumerable<ContainerCollection> topLevelCollections)
		{
			ItemExtensions.CG_GetAllItemsFromCollections cg_GetAllItemsFromCollections = new ItemExtensions.CG_GetAllItemsFromCollections(-2);
			cg_GetAllItemsFromCollections.ienumerable_1 = topLevelCollections;
			return cg_GetAllItemsFromCollections;
		}

		// Token: 0x0600CE22 RID: 52770 RVA: 0x0055FDF8 File Offset: 0x0055DFF8
		public static void GetAllItemsFromCollectionsNonAlloc(this IEnumerable<ContainerCollection> topLevelCollections, List<Item> preAllocatedList)
		{
			foreach (ContainerCollection containerCollection in topLevelCollections)
			{
				containerCollection.GetAllItemsFromCollectionNonAlloc(preAllocatedList);
			}
		}

		// Token: 0x0600CE23 RID: 52771 RVA: 0x001FFD0E File Offset: 0x001FDF0E
		public static IEnumerable<Item> GetMergedItemContent(this Item thisItem)
		{
			return thisItem.GetAllItems(new Predicate<IContainer>(ContainerExtensions.MergesWithChildren));
		}

		// Token: 0x0600CE24 RID: 52772 RVA: 0x001FFD22 File Offset: 0x001FDF22
		public static IEnumerable<Item> GetNotMergedItems(this Item thisItem)
		{
			return thisItem.GetAllItems(new Predicate<IContainer>(ContainerExtensions.NotMergedWithChildren));
		}

		// Token: 0x0600CE25 RID: 52773 RVA: 0x0055FE40 File Offset: 0x0055E040
		public static void GetAllItemsNonAlloc<T>(this Item thisItem, [NotNull] List<T> preAllocatedList, bool onlyMerged = false, bool includeParent = true) where T : Item
		{
			if (includeParent)
			{
				T t = thisItem as T;
				if (t != null)
				{
					preAllocatedList.Add(t);
				}
			}
			CompoundItem compoundItem = thisItem as CompoundItem;
			if (compoundItem == null)
			{
				return;
			}
			foreach (IContainer container in compoundItem.Containers)
			{
				if (!onlyMerged || container.MergesWithChildren())
				{
					foreach (Item item in container.Items)
					{
						item.GetAllItemsNonAlloc<T>(preAllocatedList, onlyMerged, true);
					}
				}
			}
		}

		// Token: 0x0600CE26 RID: 52774 RVA: 0x0055FF00 File Offset: 0x0055E100
		public static void GetAllItemsFromCollectionNonAlloc(this ContainerCollection topLevelCollection, List<Item> preAllocatedList)
		{
			if (topLevelCollection == null)
			{
				return;
			}
			preAllocatedList.Add(topLevelCollection);
			foreach (IContainer container in topLevelCollection.Containers)
			{
				foreach (Item item in container.Items)
				{
					item.GetAllItemsNonAlloc<Item>(preAllocatedList, false, true);
				}
			}
		}

		// Token: 0x0600CE27 RID: 52775 RVA: 0x001FFD36 File Offset: 0x001FDF36
		public static IEnumerable<Item> GetTopLevelItemsFromCollection(this ContainerCollection topLevelCollection)
		{
			ItemExtensions.CG_GetTopLevelItemsFromCollection cg_GetTopLevelItemsFromCollection = new ItemExtensions.CG_GetTopLevelItemsFromCollection(-2);
			cg_GetTopLevelItemsFromCollection.ContainerCollection_1 = topLevelCollection;
			return cg_GetTopLevelItemsFromCollection;
		}

		// Token: 0x0600CE28 RID: 52776 RVA: 0x0055FF90 File Offset: 0x0055E190
		public static void GetAllAssembledItems<T>(this Item thisItem, [NotNull] List<T> preAllocatedList) where T : Item
		{
			T t = thisItem as T;
			if (t != null)
			{
				preAllocatedList.Add(t);
			}
			CompoundItem compoundItem = thisItem as CompoundItem;
			if (compoundItem == null)
			{
				return;
			}
			foreach (IContainer container in compoundItem.Containers)
			{
				if (!container.MergesWithChildren())
				{
					foreach (Item item in container.Items)
					{
						item.GetAllAssembledItems<T>(preAllocatedList);
					}
				}
			}
		}

		// Token: 0x0600CE29 RID: 52777 RVA: 0x001FFD46 File Offset: 0x001FDF46
		public static IEnumerable<Item> GetFirstLevelItems(this ContainerCollection rootItem)
		{
			ItemExtensions.CG_GetFirstLevelItems cg_GetFirstLevelItems = new ItemExtensions.CG_GetFirstLevelItems(-2);
			cg_GetFirstLevelItems.ContainerCollection_1 = rootItem;
			return cg_GetFirstLevelItems;
		}

		// Token: 0x0600CE2A RID: 52778 RVA: 0x001FFD56 File Offset: 0x001FDF56
		public static IEnumerable<Item> GetFirstLevelItemsOrSelf(Item rootItem)
		{
			ItemExtensions.CG_GetFirstLevelItemsOrSelf cg_GetFirstLevelItemsOrSelf = new ItemExtensions.CG_GetFirstLevelItemsOrSelf(-2);
			cg_GetFirstLevelItemsOrSelf.item_2 = rootItem;
			return cg_GetFirstLevelItemsOrSelf;
		}

		// Token: 0x0600CE2B RID: 52779 RVA: 0x001FFD66 File Offset: 0x001FDF66
		public static IEnumerable<IContainer> GetFirstLevelContainersOrSelf(IContainer rootContainer)
		{
			ItemExtensions.CG_GetFirstLevelContainersOrSelf cg_GetFirstLevelContainersOrSelf = new ItemExtensions.CG_GetFirstLevelContainersOrSelf(-2);
			cg_GetFirstLevelContainersOrSelf.icontainer_2 = rootContainer;
			return cg_GetFirstLevelContainersOrSelf;
		}

		// Token: 0x0600CE2C RID: 52780 RVA: 0x001FFD76 File Offset: 0x001FDF76
		public static IEnumerable<IContainer> GetFirstLevelContainers(this ContainerCollection rootItem)
		{
			ItemExtensions.CG_GetFirstLevelContainers cg_GetFirstLevelContainers = new ItemExtensions.CG_GetFirstLevelContainers(-2);
			cg_GetFirstLevelContainers.ContainerCollection_1 = rootItem;
			return cg_GetFirstLevelContainers;
		}

		// Token: 0x0600CE2D RID: 52781 RVA: 0x00560048 File Offset: 0x0055E248
		public static bool IsEmpty(this Item item)
		{
			CompoundItem compoundItem = item as CompoundItem;
			return compoundItem == null || compoundItem.IsEmpty;
		}

		// Token: 0x0600CE2E RID: 52782 RVA: 0x001FFD86 File Offset: 0x001FDF86
		public static bool IsNotEmpty(this Item item)
		{
			return !item.IsEmpty();
		}

		// Token: 0x0600CE2F RID: 52783 RVA: 0x00560068 File Offset: 0x0055E268
		public static void GetAllAssembledItemsNonAlloc(this Item thisItem, [NotNull] List<Item> preAllocatedList)
		{
			preAllocatedList.Add(thisItem);
			CompoundItem compoundItem = thisItem as CompoundItem;
			if (compoundItem == null)
			{
				return;
			}
			foreach (IContainer container in compoundItem.Containers)
			{
				if (!container.MergesWithChildren())
				{
					foreach (Item item in container.Items)
					{
						item.GetAllAssembledItemsNonAlloc(preAllocatedList);
					}
				}
			}
		}

		// Token: 0x0600CE30 RID: 52784 RVA: 0x00560104 File Offset: 0x0055E304
		public static void GetItemComponentsInChildrenNonAlloc<T>(this Item thisItem, [NotNull] List<T> preAllocatedList, bool onlyMerged = true) where T : ItemComponent
		{
			if (thisItem == null)
			{
				return;
			}
			T itemComponent = thisItem.GetItemComponent<T>();
			if (itemComponent != null)
			{
				preAllocatedList.Add(itemComponent);
			}
			CompoundItem compoundItem = thisItem as CompoundItem;
			if (compoundItem == null)
			{
				return;
			}
			foreach (IContainer container in compoundItem.Containers)
			{
				if (!onlyMerged || container.MergesWithChildren())
				{
					foreach (Item item in container.Items)
					{
						item.GetItemComponentsInChildrenNonAlloc<T>(preAllocatedList, onlyMerged);
					}
				}
			}
		}

		// Token: 0x0600CE31 RID: 52785 RVA: 0x001FFD91 File Offset: 0x001FDF91
		public static IEnumerable<T> GetItemComponentsInChildren<T>(this Item thisItem, bool onlyMerged = true) where T : class, IItemComponent
		{
			return (onlyMerged ? thisItem.GetAllItems(new Predicate<IContainer>(ContainerExtensions.MergesWithChildren)) : thisItem.GetAllItems()).GetComponents<T>();
		}

		// Token: 0x0600CE32 RID: 52786 RVA: 0x005601BC File Offset: 0x0055E3BC
		public static bool CheckForLockable(this Item item, out LockableComponent lockable)
		{
			lockable = null;
			foreach (Item item2 in item.GetAllParentItems(true))
			{
				LockableComponent itemComponent = item2.GetItemComponent<LockableComponent>();
				if (itemComponent != null)
				{
					lockable = itemComponent;
					return !itemComponent.Locked;
				}
			}
			return true;
		}

		// Token: 0x0600CE33 RID: 52787 RVA: 0x001FFDB5 File Offset: 0x001FDFB5
		[CanBeNull]
		public static Item GetRootItem(this ItemAddress itemAddress)
		{
			if (!(itemAddress is OwnerItself))
			{
				return itemAddress.Container.ParentItem.GetRootItem();
			}
			return null;
		}

		// Token: 0x0600CE34 RID: 52788 RVA: 0x00560224 File Offset: 0x0055E424
		public static bool IsChildOf(this ItemAddress itemAddress, Item rootItem, bool notMergedWithThisItem = false)
		{
			if (rootItem == null)
			{
				return false;
			}
			while (itemAddress != null && !(itemAddress is OwnerItself))
			{
				IContainer container = itemAddress.Container;
				Item parentItem = container.ParentItem;
				if (parentItem == rootItem)
				{
					return true;
				}
				if (notMergedWithThisItem && container.MergesWithChildren())
				{
					return false;
				}
				itemAddress = parentItem.CurrentAddress;
			}
			return false;
		}

		// Token: 0x0600CE35 RID: 52789 RVA: 0x001FFDD1 File Offset: 0x001FDFD1
		public static Item GetRootItem(this Item item)
		{
			return item.GetAllParentItemsAndSelf(true).LastOrDefault<Item>() ?? item;
		}

		// Token: 0x0600CE36 RID: 52790 RVA: 0x00560274 File Offset: 0x0055E474
		[CanBeNull]
		public static Item GetNotMergedParent(this Item item)
		{
			if (item.Parent is OwnerItself)
			{
				return null;
			}
			Item rootMergedItem = item.GetRootMergedItem();
			if (rootMergedItem.Parent is OwnerItself)
			{
				return null;
			}
			return rootMergedItem.Parent.Container.ParentItem;
		}

		// Token: 0x0600CE37 RID: 52791 RVA: 0x005602B8 File Offset: 0x0055E4B8
		public static Item GetRootMergedItem(this Item item)
		{
			IContainer container = item.Parent.Container;
			Item item2 = item;
			while (container.MergesWithChildren())
			{
				item2 = container.ParentItem;
				ItemAddress parent = item2.Parent;
				if (parent is OwnerItself)
				{
					return item2;
				}
				container = parent.Container;
			}
			return item2;
		}

		// Token: 0x0600CE38 RID: 52792 RVA: 0x00560300 File Offset: 0x0055E500
		public static bool TryGetRootMergedItem(this ItemAddress address, out Item item)
		{
			IContainer container = address.Container;
			bool flag = container.MergesWithChildren();
			item = (container.MergesWithChildren() ? container.ParentItem.GetRootMergedItem() : null);
			return flag;
		}

		// Token: 0x0600CE39 RID: 52793 RVA: 0x001FFDE4 File Offset: 0x001FDFE4
		public static IEnumerable<ItemAddress> GetAllParentLocations(this Item item, bool onlyMerged = false)
		{
			while (!(item.Parent is OwnerItself) && item.Parent.Container.ParentItem.CurrentAddress != null && (!onlyMerged || item.Parent.Container.MergesWithChildren()))
			{
				yield return item.Parent;
				item = item.Parent.Container.ParentItem;
			}
			yield break;
		}

		// Token: 0x0600CE3A RID: 52794 RVA: 0x001FFDFB File Offset: 0x001FDFFB
		public static IEnumerable<ItemAddress> GetAllParentLocations(this ItemAddress location, bool onlyMerged = false)
		{
			yield return location;
			while (location != null && !(location is OwnerItself) && (!onlyMerged || location.Container.MergesWithChildren()))
			{
				location = location.Container.ParentItem.CurrentAddress;
				if (location != null)
				{
					yield return location;
				}
			}
			yield break;
		}

		// Token: 0x0600CE3B RID: 52795 RVA: 0x001FFE12 File Offset: 0x001FE012
		public static IEnumerable<Item> GetAllParentItems(this ItemAddress location, bool onlyMerged = false)
		{
			while (location != null && !(location is OwnerItself))
			{
				Item parentItem = location.Container.ParentItem;
				if (onlyMerged && (!location.Container.MergesWithChildren() || parentItem is InventoryEquipment))
				{
					yield break;
				}
				yield return parentItem;
				location = location.Container.ParentItem.CurrentAddress;
			}
			yield break;
		}

		// Token: 0x0600CE3C RID: 52796 RVA: 0x001FFE29 File Offset: 0x001FE029
		public static IEnumerable<Item> GetAllParentItemsAndSelf(this Item item, bool onlyMerged = false)
		{
			ItemExtensions.CG_GetAllParentItemsAndSelf cg_GetAllParentItemsAndSelf = new ItemExtensions.CG_GetAllParentItemsAndSelf(-2);
			cg_GetAllParentItemsAndSelf.item_2 = item;
			cg_GetAllParentItemsAndSelf.bool_1 = onlyMerged;
			return cg_GetAllParentItemsAndSelf;
		}

		// Token: 0x0600CE3D RID: 52797 RVA: 0x001FFE40 File Offset: 0x001FE040
		public static IEnumerable<Item> GetAllParentItems(this Item item, bool onlyMerged = false)
		{
			if (item.CurrentAddress == null)
			{
				return Enumerable.Empty<Item>();
			}
			return item.Parent.GetAllParentItems(onlyMerged);
		}

		// Token: 0x0600CE3E RID: 52798 RVA: 0x00560334 File Offset: 0x0055E534
		public static bool IsEquipmentAddress(this Inventory inventory, ItemAddress to, out InventoryEquipment parentEquipment)
		{
			if (to == null || to is OwnerItself)
			{
				parentEquipment = null;
				return false;
			}
			parentEquipment = to.GetAllParentItems(false).OfType<InventoryEquipment>().FirstOrDefault<InventoryEquipment>();
			if (parentEquipment == null)
			{
				return false;
			}
			if (parentEquipment == inventory.Equipment)
			{
				return true;
			}
			foreach (KeyValuePair<EAreaType, CompoundItem> keyValuePair in inventory.HideoutAreaStashes.EmptyIfNull<KeyValuePair<EAreaType, CompoundItem>>())
			{
				EAreaType eareaType;
				CompoundItem compoundItem;
				keyValuePair.Deconstruct(out eareaType, out compoundItem);
				CompoundItem compoundItem2 = compoundItem;
				if (parentEquipment.IsChildOf(compoundItem2))
				{
					return true;
				}
			}
			parentEquipment = null;
			return false;
		}

		// Token: 0x0600CE3F RID: 52799 RVA: 0x001FFE5C File Offset: 0x001FE05C
		public static T CloneVisibleItem<T>(this T originalItem) where T : Item
		{
			return ItemExtensions.CloneItemInternal<T>(originalItem, null, true, false);
		}

		// Token: 0x0600CE40 RID: 52800 RVA: 0x001FFE67 File Offset: 0x001FE067
		public static T CloneItem<T>(this T originalItem, IDatabaseIdGenerator idGenerator = null) where T : Item
		{
			return ItemExtensions.CloneItemInternal<T>(originalItem, idGenerator, false, false);
		}

		// Token: 0x0600CE41 RID: 52801 RVA: 0x001FFE72 File Offset: 0x001FE072
		public static T CloneItemWithSameId<T>(this T originalItem) where T : Item
		{
			return ItemExtensions.CloneItemInternal<T>(originalItem, ItemExtensions.SameIdGenerator.Instance, false, false);
		}

		// Token: 0x0600CE42 RID: 52802 RVA: 0x001FFE81 File Offset: 0x001FE081
		public static T CloneBodyItem<T>(this T originalItem) where T : Item
		{
			return ItemExtensions.CloneItemInternal<T>(originalItem, null, false, true);
		}

		// Token: 0x0600CE43 RID: 52803 RVA: 0x005603DC File Offset: 0x0055E5DC
		public static IEnumerable<string> GetPrefabPathsWithChildren(this Item item)
		{
			CompoundItem compoundItem = item as CompoundItem;
			if (compoundItem == null)
			{
				return new string[] { item.Prefab.path };
			}
			return compoundItem.GetAllItemsFromCollection().Where<Item>(new Func<Item, bool>(ItemExtensions.CG_GetPrefabPathsWithChildren.CG_GetPrefabPathsWithChildren.method_0)).Select<Item, string>(new Func<Item, string>(ItemExtensions.CG_GetPrefabPathsWithChildren.CG_GetPrefabPathsWithChildren.method_1))
				.Concat<string>(new string[] { compoundItem.Prefab.path })
				.ToArray<string>();
		}

		// Token: 0x0600CE44 RID: 52804 RVA: 0x00560474 File Offset: 0x0055E674
		public static DependencyGraph<IEasyBundle>.Token GetAllBundleTokens(this Item item)
		{
			return Singleton<IEasyAssets>.Instance.Retain(item.GetPrefabPathsWithChildren(), null, default(CancellationToken));
		}

		// Token: 0x0600CE45 RID: 52805 RVA: 0x001FFE8C File Offset: 0x001FE08C
		public static string GetTruncatedWeightString(this Item item)
		{
			return string.Format("{0:0.000}", item.TotalWeight);
		}

		// Token: 0x0600CE46 RID: 52806 RVA: 0x001FFEA3 File Offset: 0x001FE0A3
		public static string GetSingleItemWeightString(this Item item)
		{
			return string.Format("{0:0.000}", item.TotalWeight / (float)Math.Max(item.StackObjectsCount, 1));
		}

		// Token: 0x0600CE47 RID: 52807 RVA: 0x0056049C File Offset: 0x0055E69C
		public static int GetRandomAnimationVariant(this Item item)
		{
			AnimationVariantsComponent itemComponent = item.GetItemComponent<AnimationVariantsComponent>();
			if (itemComponent == null)
			{
				return 0;
			}
			return global::UnityEngine.Random.Range(0, 2147483646) % itemComponent.VariantsNumber;
		}

		// Token: 0x0600CE48 RID: 52808 RVA: 0x005604C8 File Offset: 0x0055E6C8
		public static bool IsChildOf(this Item item, Item possibleParent)
		{
			if (possibleParent == null)
			{
				return false;
			}
			int num = 1000;
			while (--num > 0)
			{
				if (item.CurrentAddress == null)
				{
					return false;
				}
				Item parentItem = item.Parent.Container.ParentItem;
				if (parentItem == null || item.Parent is OwnerItself)
				{
					return false;
				}
				if (parentItem == possibleParent)
				{
					return true;
				}
				item = parentItem;
			}
			if (num <= 0)
			{
				Debug.LogError("IsChildOf sanity check failed");
			}
			return false;
		}

		// Token: 0x0600CE49 RID: 52809 RVA: 0x00560534 File Offset: 0x0055E734
		public static bool ParentRecursiveCheck(this Item item, [NotNull] Item containerItem)
		{
			ItemAddress itemAddress = containerItem.CurrentAddress;
			while (itemAddress != null && !(itemAddress is OwnerItself))
			{
				if (!itemAddress.Container.Filters.CheckItemExcludedFilter(item))
				{
					return false;
				}
				IContainer container = itemAddress.Container;
				ItemAddress itemAddress2;
				if (container == null)
				{
					itemAddress2 = null;
				}
				else
				{
					Item parentItem = container.ParentItem;
					itemAddress2 = ((parentItem != null) ? parentItem.CurrentAddress : null);
				}
				itemAddress = itemAddress2;
			}
			return true;
		}

		// Token: 0x0600CE4A RID: 52810 RVA: 0x0056058C File Offset: 0x0055E78C
		public static bool Contains(this CompoundItem container, Item item)
		{
			using (IEnumerator<Item> enumerator = item.GetAllParentItems(false).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == container)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600CE4B RID: 52811 RVA: 0x005605E0 File Offset: 0x0055E7E0
		public static bool IncompatibleByMalfunction(this Weapon weapon, Item mod)
		{
			if (!(mod is Magazine) || weapon.MalfState.State == Weapon.EMalfunctionState.None || weapon.ReloadMode != Weapon.EReloadMode.ExternalMagazineWithInternalReloadSupport)
			{
				if (mod is Magazine)
				{
					if (weapon.MalfState.State == Weapon.EMalfunctionState.Feed)
					{
						return true;
					}
				}
				return mod is Ammo && weapon.MalfState.State > Weapon.EMalfunctionState.None;
			}
			return true;
		}

		// Token: 0x0600CE4C RID: 52812 RVA: 0x00560640 File Offset: 0x0055E840
		public static T CloneItemInternal<T>(T originalItem, IDatabaseIdGenerator idGenerator = null, bool skipInvisibleContent = false, bool resetSpawnedInSession = false) where T : Item
		{
			ItemFactory instance = Singleton<ItemFactory>.Instance;
			MongoID mongoID;
			if (idGenerator == null)
			{
				mongoID = MongoID.Generate(false);
			}
			else if (idGenerator is ItemExtensions.SameIdGenerator)
			{
				mongoID = originalItem.Id;
			}
			else
			{
				mongoID = idGenerator.NextId;
			}
			Ammo ammo = originalItem as Ammo;
			T t;
			if (ammo != null)
			{
				t = ammo.Clone(mongoID) as T;
			}
			else
			{
				UnknownItem unknownItem = originalItem as UnknownItem;
				if (unknownItem != null)
				{
					ItemInfoDescriptor itemInfoDescriptor = unknownItem.GetInfo().ToDescriptor();
					itemInfoDescriptor.Id = mongoID;
					t = new UnknownItem(new ItemInfo(itemInfoDescriptor)) as T;
				}
				else
				{
					t = (T)((object)instance.CreateItem(mongoID, originalItem.TemplateId, instance.GetDiff(originalItem)));
				}
				ContainerCollection containerCollection = originalItem as ContainerCollection;
				if (containerCollection != null && (!skipInvisibleContent || !originalItem.HideEntrails))
				{
					foreach (IContainer container in containerCollection.Containers)
					{
						IContainer container2 = (t as ContainerCollection).GetContainer(container.ID);
						Slot slot = container as Slot;
						if (slot == null)
						{
							Grid grid = container as Grid;
							if (grid == null)
							{
								StackSlot stackSlot = container as StackSlot;
								if (stackSlot == null)
								{
									continue;
								}
								using (IEnumerator<Item> enumerator2 = stackSlot.Items.GetEnumerator())
								{
									while (enumerator2.MoveNext())
									{
										Item item = enumerator2.Current;
										((StackSlot)container2).Add(ItemExtensions.CloneItemInternal<Item>(item, idGenerator, skipInvisibleContent, resetSpawnedInSession), false);
									}
									continue;
								}
							}
							using (IEnumerator<KeyValuePair<Item, LocationInGrid>> enumerator3 = grid.ContainedItems.GetEnumerator())
							{
								while (enumerator3.MoveNext())
								{
									KeyValuePair<Item, LocationInGrid> keyValuePair = enumerator3.Current;
									((Grid)container2).AddItemWithoutRestrictions(ItemExtensions.CloneItemInternal<Item>(keyValuePair.Key, idGenerator, skipInvisibleContent, resetSpawnedInSession), keyValuePair.Value);
								}
								continue;
							}
						}
						Item containedItem = slot.ContainedItem;
						if (containedItem != null)
						{
							((Slot)container2).AddWithoutRestrictions(ItemExtensions.CloneItemInternal<Item>(containedItem, idGenerator, skipInvisibleContent, resetSpawnedInSession));
						}
					}
				}
			}
			if (t == null)
			{
				return default(T);
			}
			t.StackObjectsCount = originalItem.StackObjectsCount;
			if (!resetSpawnedInSession)
			{
				t.SpawnedInSession = originalItem.SpawnedInSession;
			}
			return t;
		}

		// Token: 0x0200315E RID: 12638
		public class SameIdGenerator : IDatabaseIdGenerator
		{
			// Token: 0x17003265 RID: 12901
			// (get) Token: 0x0601412C RID: 82220 RVA: 0x006E0508 File Offset: 0x006DE708
			public MongoID NextId
			{
				get
				{
					throw new Exception("Id generation error.");
				}
			}

			// Token: 0x0601412E RID: 82222 RVA: 0x002522D7 File Offset: 0x002504D7
			public void RollBack()
			{
			}

			// Token: 0x04010BA5 RID: 68517
			public static ItemExtensions.SameIdGenerator Instance = new ItemExtensions.SameIdGenerator();
		}

		// Token: 0x0200315F RID: 12639
		[CompilerGenerated]
		[Serializable]
		public class CG_GetPrefabPathsWithChildren
		{
			// Token: 0x06014132 RID: 82226 RVA: 0x002522F9 File Offset: 0x002504F9
			public bool method_0(Item x)
			{
				return x.Prefab != ResourceKey.EmptyResourceKey;
			}

			// Token: 0x06014133 RID: 82227 RVA: 0x0025230B File Offset: 0x0025050B
			public string method_1(Item x)
			{
				return x.Prefab.path;
			}

			// Token: 0x04010BA6 RID: 68518
			public static readonly ItemExtensions.CG_GetPrefabPathsWithChildren CG_GetPrefabPathsWithChildren = new ItemExtensions.CG_GetPrefabPathsWithChildren();

			// Token: 0x04010BA7 RID: 68519
			public static Func<Item, bool> func_0;

			// Token: 0x04010BA8 RID: 68520
			public static Func<Item, string> func_1;
		}
	}
}

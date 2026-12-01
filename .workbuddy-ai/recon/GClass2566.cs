using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200223A RID: 8762
public static class GClass2566
{
	// Token: 0x0600C8ED RID: 51437 RVA: 0x0035129E File Offset: 0x0034F49E
	public static int GetIndexOfItemType(this Item i)
	{
		return GClass2567.IndexOf(i.GetType());
	}

	// Token: 0x0600C8EE RID: 51438 RVA: 0x003512AB File Offset: 0x0034F4AB
	public static IEnumerable<T> GetComponents<T>(this IEnumerable<Item> items) where T : class, IItemComponent
	{
		GClass2566.Class2037<T> @class = new GClass2566.Class2037<T>(-2);
		@class.ienumerable_1 = items;
		return @class;
	}

	// Token: 0x0600C8EF RID: 51439 RVA: 0x003512BB File Offset: 0x0034F4BB
	public static IEnumerable<Item> GetAllItems(this Item topLevelItem)
	{
		GClass2566.Class2038 @class = new GClass2566.Class2038(-2);
		@class.item_2 = topLevelItem;
		return @class;
	}

	// Token: 0x0600C8F0 RID: 51440 RVA: 0x003512CB File Offset: 0x0034F4CB
	public static IEnumerable<Item> GetAllItemsFromCollection(this ContainerCollection topLevelCollection)
	{
		GClass2566.Class2039 @class = new GClass2566.Class2039(-2);
		@class.containerCollection_1 = topLevelCollection;
		return @class;
	}

	// Token: 0x0600C8F1 RID: 51441 RVA: 0x003512DB File Offset: 0x0034F4DB
	private static IEnumerable<Item> smethod_0(this Item topLevelItem, [CanBeNull] Predicate<ContainerCollection> goInsideItemPredicate, [CanBeNull] Predicate<IContainer> goInsideContainerPredicate)
	{
		GClass2566.Class2040 @class = new GClass2566.Class2040(-2);
		@class.item_2 = topLevelItem;
		@class.predicate_1 = goInsideItemPredicate;
		@class.predicate_3 = goInsideContainerPredicate;
		return @class;
	}

	// Token: 0x0600C8F2 RID: 51442 RVA: 0x003512F9 File Offset: 0x0034F4F9
	public static IEnumerable<Item> GetAllItems(this Item topLevelItem, Predicate<IContainer> goDeeperPredicate)
	{
		return topLevelItem.smethod_0(null, goDeeperPredicate);
	}

	// Token: 0x0600C8F3 RID: 51443 RVA: 0x00351303 File Offset: 0x0034F503
	public static IEnumerable<Item> GetAllItems(this Item topLevelItem, Predicate<ContainerCollection> goDeeperPredicate)
	{
		return topLevelItem.smethod_0(goDeeperPredicate, null);
	}

	// Token: 0x0600C8F4 RID: 51444 RVA: 0x0035130D File Offset: 0x0034F50D
	public static IEnumerable<Item> GetAllItemsFromCollections(this IEnumerable<ContainerCollection> topLevelCollections)
	{
		GClass2566.Class2041 @class = new GClass2566.Class2041(-2);
		@class.ienumerable_1 = topLevelCollections;
		return @class;
	}

	// Token: 0x0600C8F5 RID: 51445 RVA: 0x0035131D File Offset: 0x0034F51D
	public static IEnumerable<ContainerCollection> FilterNullContainers(this IEnumerable<ContainerCollection> collections)
	{
		GClass2566.Class2042 @class = new GClass2566.Class2042(-2);
		@class.ienumerable_1 = collections;
		return @class;
	}

	// Token: 0x0600C8F6 RID: 51446 RVA: 0x0035132D File Offset: 0x0034F52D
	public static IEnumerable<Item> GetMergedItemContent(this Item thisItem)
	{
		return thisItem.GetAllItems(new Predicate<IContainer>(GClass2317.MergesWithChildren));
	}

	// Token: 0x0600C8F7 RID: 51447 RVA: 0x00351341 File Offset: 0x0034F541
	public static IEnumerable<Item> GetNotMergedItems(this Item thisItem)
	{
		return thisItem.GetAllItems(new Predicate<IContainer>(GClass2317.NotMergedWithChildren));
	}

	// Token: 0x0600C8F8 RID: 51448 RVA: 0x00351358 File Offset: 0x0034F558
	public static void GetAllItemsNonAlloc<T>(this Item thisItem, [NotNull] List<T> preAllocatedList, bool onlyMerged = false, bool includeParent = true) where T : Item
	{
		T t;
		if (includeParent && (t = thisItem as T) != null)
		{
			preAllocatedList.Add(t);
		}
		LootItemClass lootItemClass;
		if ((lootItemClass = thisItem as LootItemClass) == null)
		{
			return;
		}
		foreach (IContainer container in lootItemClass.Containers)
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

	// Token: 0x0600C8F9 RID: 51449 RVA: 0x00351418 File Offset: 0x0034F618
	public static IEnumerable<Item> GetTopLevelItemsFromCollection(this ContainerCollection topLevelCollection)
	{
		GClass2566.Class2043 @class = new GClass2566.Class2043(-2);
		@class.containerCollection_1 = topLevelCollection;
		return @class;
	}

	// Token: 0x0600C8FA RID: 51450 RVA: 0x00351428 File Offset: 0x0034F628
	public static void GetAllAssembledItems<T>(this Item thisItem, [NotNull] List<T> preAllocatedList) where T : Item
	{
		T t;
		if ((t = thisItem as T) != null)
		{
			preAllocatedList.Add(t);
		}
		LootItemClass lootItemClass;
		if ((lootItemClass = thisItem as LootItemClass) == null)
		{
			return;
		}
		foreach (IContainer container in lootItemClass.Containers)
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

	// Token: 0x0600C8FB RID: 51451 RVA: 0x003514E0 File Offset: 0x0034F6E0
	public static IReadOnlyList<Item> GetFirstLevelItems(this Item rootItem)
	{
		GClass2566.Class2044 @class = new GClass2566.Class2044();
		@class.rootItem = rootItem;
		return @class.rootItem.GetAllItems(new Predicate<ContainerCollection>(@class.method_0)).ToList<Item>();
	}

	// Token: 0x0600C8FC RID: 51452 RVA: 0x00351518 File Offset: 0x0034F718
	public static bool IsEmpty(this Item item)
	{
		LootItemClass lootItemClass;
		return (lootItemClass = item as LootItemClass) == null || lootItemClass.IsEmpty;
	}

	// Token: 0x0600C8FD RID: 51453 RVA: 0x00351537 File Offset: 0x0034F737
	public static bool IsNotEmpty(this Item item)
	{
		return !item.IsEmpty();
	}

	// Token: 0x0600C8FE RID: 51454 RVA: 0x00351544 File Offset: 0x0034F744
	public static void GetAllAssembledItemsNonAlloc(this Item thisItem, [NotNull] List<Item> preAllocatedList)
	{
		preAllocatedList.Add(thisItem);
		LootItemClass lootItemClass;
		if ((lootItemClass = thisItem as LootItemClass) == null)
		{
			return;
		}
		foreach (IContainer container in lootItemClass.Containers)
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

	// Token: 0x0600C8FF RID: 51455 RVA: 0x003515E0 File Offset: 0x0034F7E0
	public static void GetItemComponentsInChildrenNonAlloc<T>(this Item thisItem, [NotNull] List<T> preAllocatedList, bool onlyMerged = true) where T : GClass2565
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
		LootItemClass lootItemClass;
		if ((lootItemClass = thisItem as LootItemClass) == null)
		{
			return;
		}
		foreach (IContainer container in lootItemClass.Containers)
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

	// Token: 0x0600C900 RID: 51456 RVA: 0x00351698 File Offset: 0x0034F898
	public static IEnumerable<T> GetItemComponentsInChildren<T>(this Item thisItem, bool onlyMerged = true) where T : class, IItemComponent
	{
		return (onlyMerged ? thisItem.GetAllItems(new Predicate<IContainer>(GClass2317.MergesWithChildren)) : thisItem.GetAllItems()).GetComponents<T>();
	}

	// Token: 0x0600C901 RID: 51457 RVA: 0x003516BC File Offset: 0x0034F8BC
	public static bool CheckForLockable(this Item item)
	{
		foreach (Item item2 in item.GetAllParentItems(true))
		{
			LockableComponent itemComponent = item2.GetItemComponent<LockableComponent>();
			if (itemComponent != null)
			{
				return !itemComponent.Locked;
			}
		}
		return true;
	}

	// Token: 0x0600C902 RID: 51458 RVA: 0x0035171C File Offset: 0x0034F91C
	[CanBeNull]
	public static Item GetRootItem(this ItemAddress itemAddress)
	{
		if (!(itemAddress is GClass2577))
		{
			return itemAddress.Container.ParentItem.GetRootItem();
		}
		return null;
	}

	// Token: 0x0600C903 RID: 51459 RVA: 0x00351738 File Offset: 0x0034F938
	public static bool IsChildOf(this ItemAddress itemAddress, Item rootItem, bool notMergedWithThisItem)
	{
		while (itemAddress != null && !(itemAddress is GClass2577))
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

	// Token: 0x0600C904 RID: 51460 RVA: 0x00351783 File Offset: 0x0034F983
	public static Item GetRootItem(this Item item)
	{
		return item.GetAllParentItemsAndSelf(true).LastOrDefault<Item>() ?? item;
	}

	// Token: 0x0600C905 RID: 51461 RVA: 0x00351798 File Offset: 0x0034F998
	[CanBeNull]
	public static Item GetNotMergedParent(this Item item)
	{
		if (item.Parent is GClass2577)
		{
			return null;
		}
		Item rootMergedItem = item.GetRootMergedItem();
		if (rootMergedItem.Parent is GClass2577)
		{
			return null;
		}
		return rootMergedItem.Parent.Container.ParentItem;
	}

	// Token: 0x0600C906 RID: 51462 RVA: 0x003517DC File Offset: 0x0034F9DC
	public static Item GetRootMergedItem(this Item item)
	{
		IContainer container = item.Parent.Container;
		Item item2 = item;
		while (container.MergesWithChildren())
		{
			item2 = container.ParentItem;
			ItemAddress parent = item2.Parent;
			if (parent is GClass2577)
			{
				return item2;
			}
			container = parent.Container;
		}
		return item2;
	}

	// Token: 0x0600C907 RID: 51463 RVA: 0x00351821 File Offset: 0x0034FA21
	public static IEnumerable<ItemAddress> GetAllParentLocations(this Item item, bool onlyMerged = false)
	{
		while (!(item.Parent is GClass2577) && item.Parent.Container.ParentItem.CurrentAddress != null && (!onlyMerged || item.Parent.Container.MergesWithChildren()))
		{
			yield return item.Parent;
			item = item.Parent.Container.ParentItem;
		}
		yield break;
	}

	// Token: 0x0600C908 RID: 51464 RVA: 0x00351838 File Offset: 0x0034FA38
	public static IEnumerable<ItemAddress> GetAllParentLocations(this ItemAddress location, bool onlyMerged = false)
	{
		yield return location;
		while (!(location is GClass2577) && location.Container.ParentItem.CurrentAddress != null && (!onlyMerged || location.Container.MergesWithChildren()))
		{
			location = location.Container.ParentItem.Parent;
			yield return location;
		}
		yield break;
	}

	// Token: 0x0600C909 RID: 51465 RVA: 0x0035184F File Offset: 0x0034FA4F
	public static IEnumerable<Item> GetAllParentItems(this ItemAddress location, bool onlyMerged = false)
	{
		while (!(location is GClass2577) && (!onlyMerged || location.Container.MergesWithChildren()))
		{
			yield return location.Container.ParentItem;
			location = location.Container.ParentItem.CurrentAddress;
			if (location == null)
			{
				yield break;
			}
		}
		yield break;
	}

	// Token: 0x0600C90A RID: 51466 RVA: 0x00351866 File Offset: 0x0034FA66
	public static IEnumerable<Item> GetAllParentItemsAndSelf(this Item item, bool onlyMerged = false)
	{
		GClass2566.Class2048 @class = new GClass2566.Class2048(-2);
		@class.item_2 = item;
		@class.bool_1 = onlyMerged;
		return @class;
	}

	// Token: 0x0600C90B RID: 51467 RVA: 0x0035187D File Offset: 0x0034FA7D
	public static IEnumerable<Item> GetAllParentItems(this Item item, bool onlyMerged = false)
	{
		if (item.CurrentAddress == null)
		{
			return Enumerable.Empty<Item>();
		}
		return item.Parent.GetAllParentItems(onlyMerged);
	}

	// Token: 0x0600C90C RID: 51468 RVA: 0x0035189C File Offset: 0x0034FA9C
	public static bool IsEquipmentAddress(this Inventory inventory, ItemAddress to)
	{
		if (to != null && !(to is GClass2577))
		{
			ItemAddress itemAddress = to.Container.ParentItem.CurrentAddress;
			while (itemAddress != null && !(itemAddress is GClass2577))
			{
				to = itemAddress;
				itemAddress = to.Container.ParentItem.CurrentAddress;
			}
			return inventory.Equipment.Slots.Contains(to.Container);
		}
		return false;
	}

	// Token: 0x0600C90D RID: 51469 RVA: 0x00351900 File Offset: 0x0034FB00
	public static T CloneVisibleItem<T>(this T originalItem) where T : Item
	{
		return GClass2566.smethod_1<T>(originalItem, null, true, false);
	}

	// Token: 0x0600C90E RID: 51470 RVA: 0x0035190B File Offset: 0x0034FB0B
	public static T CloneItem<T>(this T originalItem, GInterface272 idGenerator = null) where T : Item
	{
		return GClass2566.smethod_1<T>(originalItem, idGenerator, false, false);
	}

	// Token: 0x0600C90F RID: 51471 RVA: 0x00351916 File Offset: 0x0034FB16
	public static T CloneItemWithSameId<T>(this T originalItem) where T : Item
	{
		return GClass2566.smethod_1<T>(originalItem, GClass2566.Class2036.Instance, false, false);
	}

	// Token: 0x0600C910 RID: 51472 RVA: 0x00351925 File Offset: 0x0034FB25
	public static T CloneBodyItem<T>(this T originalItem) where T : Item
	{
		return GClass2566.smethod_1<T>(originalItem, null, false, true);
	}

	// Token: 0x0600C911 RID: 51473 RVA: 0x00351930 File Offset: 0x0034FB30
	public static IEnumerable<string> GetPrefabPathsWithChildren(this Item item)
	{
		LootItemClass lootItemClass;
		if ((lootItemClass = item as LootItemClass) == null)
		{
			return new string[] { item.Prefab.path };
		}
		return lootItemClass.GetAllItemsFromCollection().Select<Item, string>(new Func<Item, string>(GClass2566.Class2049.class2049_0.method_0)).Concat<string>(new string[] { lootItemClass.Prefab.path })
			.ToArray<string>();
	}

	// Token: 0x0600C912 RID: 51474 RVA: 0x003519A4 File Offset: 0x0034FBA4
	public static DependencyGraph<IEasyBundle>.GClass3114 GetAllBundleTokens(this Item item)
	{
		return Singleton<IEasyAssets>.Instance.Retain(item.GetPrefabPathsWithChildren(), null, default(CancellationToken));
	}

	// Token: 0x0600C913 RID: 51475 RVA: 0x003519CB File Offset: 0x0034FBCB
	public static string GetTruncatedWeightString(this Item item)
	{
		return string.Format("{0:0.000}", item.GetSingleItemTotalWeight());
	}

	// Token: 0x0600C914 RID: 51476 RVA: 0x003519E4 File Offset: 0x0034FBE4
	public static int GetRandomAnimationVariant(this Item item)
	{
		AnimationVariantsComponent itemComponent = item.GetItemComponent<AnimationVariantsComponent>();
		if (itemComponent == null)
		{
			return 0;
		}
		return global::UnityEngine.Random.Range(0, 2147483646) % itemComponent.VariantsNumber;
	}

	// Token: 0x0600C915 RID: 51477 RVA: 0x00351A10 File Offset: 0x0034FC10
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
			if (parentItem == null || item.Parent is GClass2577)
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

	// Token: 0x0600C916 RID: 51478 RVA: 0x00351A7C File Offset: 0x0034FC7C
	public static bool ParentRecursiveCheck(this Item item, [NotNull] Item containerItem)
	{
		ItemAddress itemAddress = containerItem.CurrentAddress;
		while (itemAddress != null && !(itemAddress is GClass2577))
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

	// Token: 0x0600C917 RID: 51479 RVA: 0x00351AD4 File Offset: 0x0034FCD4
	public static bool Contains(this LootItemClass container, Item item)
	{
		GClass2566.Class2050 @class = new GClass2566.Class2050();
		@class.container = container;
		return item.GetAllParentItems(false).Any<Item>(new Func<Item, bool>(@class.method_0));
	}

	// Token: 0x0600C918 RID: 51480 RVA: 0x00351B06 File Offset: 0x0034FD06
	public static bool IncompatibleByMalfunction(this Weapon weapon, Item mod)
	{
		if (mod is MagazineClass)
		{
			if (weapon.MalfState.State == Weapon.EMalfunctionState.Feed)
			{
				return true;
			}
		}
		return mod is BulletClass && weapon.MalfState.State > Weapon.EMalfunctionState.None;
	}

	// Token: 0x0600C919 RID: 51481 RVA: 0x00351B3C File Offset: 0x0034FD3C
	private static T smethod_1<T>(T originalItem, GInterface272 idGenerator = null, bool skipInvisibleContent = false, bool resetSpawnedInSession = false) where T : Item
	{
		ItemFactory instance = Singleton<ItemFactory>.Instance;
		MongoID mongoID;
		if (idGenerator == null)
		{
			mongoID = new MongoID(false);
		}
		else if (idGenerator is GClass2566.Class2036)
		{
			mongoID = originalItem.Id;
		}
		else
		{
			mongoID = idGenerator.NextId;
		}
		BulletClass bulletClass;
		T t;
		if ((bulletClass = originalItem as BulletClass) != null)
		{
			t = bulletClass.Clone(mongoID) as T;
		}
		else
		{
			t = (T)((object)instance.CreateItem(mongoID, originalItem.TemplateId, instance.GetDiff(originalItem)));
			ContainerCollection containerCollection;
			if ((containerCollection = originalItem as ContainerCollection) != null && (!skipInvisibleContent || !originalItem.HideEntrails))
			{
				foreach (IContainer container in containerCollection.Containers)
				{
					IContainer container2 = (t as ContainerCollection).GetContainer(container.ID);
					IContainer container3 = container;
					if (container3 != null)
					{
						Slot slot;
						if ((slot = container3 as Slot) == null)
						{
							GClass2318 gclass;
							if ((gclass = container3 as GClass2318) == null)
							{
								StackSlot stackSlot;
								if ((stackSlot = container3 as StackSlot) == null)
								{
									continue;
								}
								using (IEnumerator<Item> enumerator2 = stackSlot.Items.GetEnumerator())
								{
									while (enumerator2.MoveNext())
									{
										Item item = enumerator2.Current;
										((StackSlot)container2).Add(GClass2566.smethod_1<Item>(item, idGenerator, skipInvisibleContent, resetSpawnedInSession), false);
									}
									continue;
								}
							}
							using (IEnumerator<KeyValuePair<Item, LocationInGrid>> enumerator3 = gclass.ContainedItems.GetEnumerator())
							{
								while (enumerator3.MoveNext())
								{
									KeyValuePair<Item, LocationInGrid> keyValuePair = enumerator3.Current;
									((GClass2318)container2).AddItemWithoutRestrictions(GClass2566.smethod_1<Item>(keyValuePair.Key, idGenerator, skipInvisibleContent, resetSpawnedInSession), keyValuePair.Value);
								}
								continue;
							}
						}
						Item containedItem = slot.ContainedItem;
						if (containedItem != null)
						{
							((Slot)container2).AddWithoutRestrictions(GClass2566.smethod_1<Item>(containedItem, idGenerator, skipInvisibleContent, resetSpawnedInSession));
						}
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

	// Token: 0x0200223B RID: 8763
	private class Class2036 : GInterface272
	{
		// Token: 0x17001D31 RID: 7473
		// (get) Token: 0x0600C91A RID: 51482 RVA: 0x00351DD0 File Offset: 0x0034FFD0
		public MongoID NextId
		{
			get
			{
				throw new Exception("Id generation error.");
			}
		}

		// Token: 0x0600C91B RID: 51483 RVA: 0x00009D47 File Offset: 0x00007F47
		private Class2036()
		{
		}

		// Token: 0x0600C91C RID: 51484 RVA: 0x00014C31 File Offset: 0x00012E31
		public void RollBack()
		{
		}

		// Token: 0x0400B0A7 RID: 45223
		public static GClass2566.Class2036 Instance = new GClass2566.Class2036();
	}

	// Token: 0x02002243 RID: 8771
	[CompilerGenerated]
	private sealed class Class2044
	{
		// Token: 0x0600C964 RID: 51556 RVA: 0x00352C80 File Offset: 0x00350E80
		internal bool method_0(ContainerCollection containerCollection)
		{
			if (containerCollection == this.rootItem)
			{
				return true;
			}
			Item parentItem = containerCollection.Parent.Container.ParentItem;
			return (parentItem != this.rootItem || !containerCollection.ShownInSlot) && parentItem.ShownInSlot;
		}

		// Token: 0x0400B0DC RID: 45276
		public Item rootItem;
	}

	// Token: 0x02002248 RID: 8776
	[CompilerGenerated]
	[Serializable]
	private sealed class Class2049
	{
		// Token: 0x0600C988 RID: 51592 RVA: 0x00101F7E File Offset: 0x0010017E
		internal string method_0(Item x)
		{
			return x.Prefab.path;
		}

		// Token: 0x0400B0FA RID: 45306
		public static readonly GClass2566.Class2049 class2049_0 = new GClass2566.Class2049();

		// Token: 0x0400B0FB RID: 45307
		public static Func<Item, string> func_0;
	}

	// Token: 0x02002249 RID: 8777
	[CompilerGenerated]
	private sealed class Class2050
	{
		// Token: 0x0600C98A RID: 51594 RVA: 0x003531EF File Offset: 0x003513EF
		internal bool method_0(Item parentItem)
		{
			return parentItem == this.container;
		}

		// Token: 0x0400B0FC RID: 45308
		public LootItemClass container;
	}
}

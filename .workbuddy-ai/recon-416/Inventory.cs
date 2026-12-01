using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Diz.LanguageExtensions;
using EFT.BinarySerialization;
using EFT.Quests;
using JetBrains.Annotations;
using Mirror;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x02001A21 RID: 6689
	public class Inventory
	{
		// Token: 0x170022ED RID: 8941
		// (get) Token: 0x0600CD0E RID: 52494 RVA: 0x001FF1B7 File Offset: 0x001FD3B7
		[JsonIgnore]
		public bool CheckHash { get; }

		// Token: 0x170022EE RID: 8942
		// (get) Token: 0x0600CD0F RID: 52495 RVA: 0x001FF1BF File Offset: 0x001FD3BF
		public IBindableEvent OnWeightUpdated
		{
			get
			{
				return this._onWeightUpdated;
			}
		}

		// Token: 0x0600CD10 RID: 52496 RVA: 0x0055C47C File Offset: 0x0055A67C
		public Inventory(InventoryEquipment equipment, [CanBeNull] Stash stash, [CanBeNull] Stash questRaidItems, [CanBeNull] Stash questStashItems, [CanBeNull] SortingTable sortingTable, [CanBeNull] CompoundItem hideoutCustomizationStash, Dictionary<EAreaType, CompoundItem> hideoutAreaStashes, Dictionary<EBoundItem, MongoID> fastAccess, Dictionary<MongoID, int> discardLimits, List<MongoID> favoriteItems, List<Error> deserializationErrors, bool checkHash)
		{
			this.CheckHash = checkHash;
			this.Equipment = equipment;
			this.Stash = stash;
			this.QuestRaidItems = questRaidItems;
			this.QuestStashItems = questStashItems;
			this.SortingTable = sortingTable;
			this.HideoutCustomizationStash = hideoutCustomizationStash;
			this.HideoutAreaStashes = hideoutAreaStashes;
			this.FastAccess = new FastAccess(this.Equipment, fastAccess);
			this.DiscardLimits = discardLimits;
			this.FavoriteItemsStorage = new FavoriteItemsStorage(favoriteItems);
			this.DeserializationErrors = deserializationErrors;
			this.TotalWeight = new Deferred<float>(new Func<float>(this.CG_Ctor));
			this.TotalWeightEliteSkill = new Deferred<float>(new Func<float>(this.CG_Ctor1));
			this.UpdateTotalWeight(null);
		}

		// Token: 0x0600CD11 RID: 52497 RVA: 0x0055C54C File Offset: 0x0055A74C
		public void UpdateTotalWeight(EventArgs args = null)
		{
			ItemEventArgs e = args as ItemEventArgs;
			if (e != null && e.Status == CommandStatus.Succeed && e.Location != null && e.Location.IsChildOf(this.Equipment, false))
			{
				this.TotalWeight.SetDirty();
				this.TotalWeightEliteSkill.SetDirty();
				this._onWeightUpdated.Invoke();
				return;
			}
		}

		// Token: 0x0600CD12 RID: 52498 RVA: 0x0055C5AC File Offset: 0x0055A7AC
		public IEnumerable<Item> GetAllItemByTemplate(string templateId)
		{
			Inventory.CG_GetAllItemByTemplate cg_GetAllItemByTemplate = new Inventory.CG_GetAllItemByTemplate();
			cg_GetAllItemByTemplate.templateId = templateId;
			return this.GetPlayerItems(EPlayerItems.All).Where<Item>(new Func<Item, bool>(cg_GetAllItemByTemplate.method_0));
		}

		// Token: 0x170022EF RID: 8943
		// (get) Token: 0x0600CD13 RID: 52499 RVA: 0x001FF1C7 File Offset: 0x001FD3C7
		public IEnumerable<Item> AllRealPlayerItems
		{
			get
			{
				return this.GetPlayerItems(EPlayerItems.All).Where<Item>(new Func<Item, bool>(Inventory.CG_Class2394.CG_Class2394.method_0));
			}
		}

		// Token: 0x170022F0 RID: 8944
		// (get) Token: 0x0600CD14 RID: 52500 RVA: 0x0055C5E0 File Offset: 0x0055A7E0
		public List<string> EquippedInSlotsTemplateIds
		{
			get
			{
				List<string> list = new List<string>();
				foreach (Slot slot in this.Equipment.GetAllSlots())
				{
					Item containedItem = slot.ContainedItem;
					if (containedItem != null)
					{
						list.Add(containedItem.TemplateId);
						CompoundItem compoundItem = containedItem as CompoundItem;
						if (compoundItem != null)
						{
							list.AddRange(compoundItem.AllSlots.Where<Slot>(new Func<Slot, bool>(Inventory.CG_Class2394.CG_Class2394.method_1)).Select<Slot, string>(new Func<Slot, string>(Inventory.CG_Class2394.CG_Class2394.method_2)));
						}
					}
				}
				return list;
			}
		}

		// Token: 0x0600CD15 RID: 52501 RVA: 0x0055C6B0 File Offset: 0x0055A8B0
		public int CreateInventoryHashSum(EquipmentSlot[] excludedSLots = null)
		{
			int num = 17;
			foreach (EquipmentSlot equipmentSlot in InventoryEquipment.AllSlotNames)
			{
				if (excludedSLots == null || Array.IndexOf<EquipmentSlot>(excludedSLots, equipmentSlot) < 0)
				{
					Slot slot = this.Equipment.GetSlot(equipmentSlot);
					if (slot != null)
					{
						num = num * 23 + slot.GetHashSum();
					}
				}
			}
			return num;
		}

		// Token: 0x0600CD16 RID: 52502 RVA: 0x0055C708 File Offset: 0x0055A908
		public IEnumerable<Item> GetPlayerItems(EPlayerItems itemsMask = EPlayerItems.All)
		{
			IEnumerable<ContainerCollection> enumerable = Enumerable.Empty<ContainerCollection>();
			if (itemsMask.HasFlag(EPlayerItems.Stash) && this.Stash != null)
			{
				enumerable = enumerable.Append(this.Stash);
			}
			if (itemsMask.HasFlag(EPlayerItems.Equipment) && this.Equipment != null)
			{
				enumerable = enumerable.Append(this.Equipment);
			}
			if (itemsMask.HasFlag(EPlayerItems.QuestItems))
			{
				if (this.QuestRaidItems != null)
				{
					enumerable = enumerable.Append(this.QuestRaidItems);
				}
				if (this.QuestStashItems != null)
				{
					enumerable = enumerable.Append(this.QuestStashItems);
				}
			}
			if (itemsMask.HasFlag(EPlayerItems.SortingTable) && this.SortingTable != null)
			{
				enumerable = enumerable.Append(this.SortingTable);
			}
			if (itemsMask.HasFlag(EPlayerItems.HideoutCustomizationStash) && this.HideoutCustomizationStash != null)
			{
				enumerable = enumerable.Append(this.HideoutCustomizationStash);
			}
			if (itemsMask.HasFlag(EPlayerItems.HideoutStashes) && !this.HideoutAreaStashes.IsNullOrEmpty<KeyValuePair<EAreaType, CompoundItem>>())
			{
				foreach (CompoundItem compoundItem in this.HideoutAreaStashes.Values)
				{
					enumerable = enumerable.Append(compoundItem);
				}
			}
			return enumerable.GetAllItemsFromCollections();
		}

		// Token: 0x0600CD17 RID: 52503 RVA: 0x0055C870 File Offset: 0x0055AA70
		public IEnumerable<Item> GetItemsInSlots(IEnumerable<EquipmentSlot> slots)
		{
			Item[] array = slots.Select<EquipmentSlot, Item>(new Func<EquipmentSlot, Item>(this.CG_GetItemsInSlots)).ToArray<Item>();
			return array.Concat<Item>(array.OfType<ContainerCollection>().GetAllItemsFromCollections());
		}

		// Token: 0x0600CD18 RID: 52504 RVA: 0x0055C8A8 File Offset: 0x0055AAA8
		public void GetPutOnArmorsNonAlloc([NotNull] List<ArmorComponent> armorComponents)
		{
			this._preallocatedSlotsList.Clear();
			this.Equipment.GetSlotsByNameNonAlloc(Inventory.ArmorSlots, this._preallocatedSlotsList);
			foreach (Slot slot in this._preallocatedSlotsList)
			{
				Item containedItem = slot.ContainedItem;
				if (containedItem != null)
				{
					containedItem.GetItemComponentsInChildrenNonAlloc<ArmorComponent>(armorComponents, true);
				}
			}
			armorComponents.Sort(new Comparison<ArmorComponent>(Inventory.OrderLockedLast));
			this._preallocatedSlotsList.Clear();
		}

		// Token: 0x0600CD19 RID: 52505 RVA: 0x0055C944 File Offset: 0x0055AB44
		public static int OrderLockedLast(ArmorComponent first, ArmorComponent second)
		{
			int num = Inventory.OrderArmorComponent(first);
			int num2 = Inventory.OrderArmorComponent(second);
			return num - num2;
		}

		// Token: 0x0600CD1A RID: 52506 RVA: 0x0055C960 File Offset: 0x0055AB60
		public static int OrderArmorComponent(ArmorComponent armorComponent)
		{
			SlotItemAddress slotItemAddress = armorComponent.Item.CurrentAddress as SlotItemAddress;
			if (slotItemAddress == null)
			{
				return 1;
			}
			ArmorSlot armorSlot = slotItemAddress.Slot as ArmorSlot;
			if (armorSlot == null)
			{
				return 1;
			}
			if (!armorSlot.Locked)
			{
				return -1;
			}
			return 1;
		}

		// Token: 0x0600CD1B RID: 52507 RVA: 0x001FF1F5 File Offset: 0x001FD3F5
		public EquipmentPenaltyComponent GetPutOnBackpack()
		{
			Item containedItem = this.Equipment.GetSlot(EquipmentSlot.Backpack).ContainedItem;
			if (containedItem == null)
			{
				return null;
			}
			return containedItem.GetItemComponent<EquipmentPenaltyComponent>();
		}

		// Token: 0x0600CD1C RID: 52508 RVA: 0x0055C9A0 File Offset: 0x0055ABA0
		public IEnumerable<ArmorComponent> GetPutOnArmors()
		{
			List<ArmorComponent> list = new List<ArmorComponent>();
			this.GetPutOnArmorsNonAlloc(list);
			return list;
		}

		// Token: 0x0600CD1D RID: 52509 RVA: 0x0055C9BC File Offset: 0x0055ABBC
		public static List<Item> GetWeaponAssembly(IEnumerable<Item> collection, ConditionWeaponAssembly condition, bool displayLog = false)
		{
			Inventory.CG_GetWeaponAssembly cg_GetWeaponAssembly = new Inventory.CG_GetWeaponAssembly();
			cg_GetWeaponAssembly.condition = condition;
			cg_GetWeaponAssembly.displayLog = displayLog;
			return collection.OfType<Weapon>().Where<Weapon>(new Func<Weapon, bool>(Inventory.CG_Class2394.CG_Class2394.method_3)).Where<Weapon>(new Func<Weapon, bool>(cg_GetWeaponAssembly.method_0))
				.Where<Weapon>(new Func<Weapon, bool>(cg_GetWeaponAssembly.method_1))
				.Cast<Item>()
				.ToList<Item>();
		}

		// Token: 0x0600CD1E RID: 52510 RVA: 0x0055CA34 File Offset: 0x0055AC34
		public static bool IsWeaponFitsCondition(Weapon weapon, ConditionWeaponAssembly condition, bool displayLog = false)
		{
			if (Inventory.Test(weapon.Repairable.Durability, condition.durability, weapon, "Durability", displayLog) && Inventory.Test(weapon.ErgonomicsTotal, condition.ergonomics, weapon, "ErgonomicsTotal", displayLog) && Inventory.Test(weapon.TotalAccuracy, condition.baseAccuracy, weapon, "TotalAccuracy", displayLog) && Inventory.Test(weapon.RecoilTotal, condition.recoil, weapon, "RecoilTotal", displayLog) && Inventory.Test(weapon.TotalVelocity, condition.muzzleVelocity, weapon, "TotalVelocity", displayLog) && Inventory.Test(weapon.TotalWeight, condition.weight, weapon, "TotalWeight", displayLog) && Inventory.Test((float)weapon.GetMaxMagazineCount(), condition.magazineCapacity, weapon, "GetMaxMagazineCount", displayLog) && Inventory.Test(weapon.GetSightingRange(), condition.effectiveDistance, weapon, "SightingRange", displayLog) && Inventory.Test((float)weapon.EmptyTacticalSlotCount, condition.emptyTacticalSlot, weapon, "EmptyTacticalSlotCount", displayLog))
			{
				IntVec2 intVec = weapon.CalculateCellSize();
				if (Inventory.Test((float)intVec.X, condition.width, weapon, "X", displayLog) && Inventory.Test((float)intVec.Y, condition.height, weapon, "Y", displayLog) && Inventory.AllSlotsOfCategory(weapon, condition.hasItemFromCategory) && Inventory.AllSlotsContainItem(weapon, condition.containsItems))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600CD1F RID: 52511 RVA: 0x0055CBA4 File Offset: 0x0055ADA4
		public static bool AllSlotsOfCategory(CompoundItem weapon, [CanBeNull] string[] types)
		{
			if (types != null && types.Length != 0)
			{
				using (IEnumerator<Type> enumerator = types.Select<string, Type>(new Func<string, Type>(Inventory.CG_Class2394.CG_Class2394.method_4)).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Inventory.CG_AllSlotsOfCategory cg_AllSlotsOfCategory = new Inventory.CG_AllSlotsOfCategory();
						cg_AllSlotsOfCategory.type = enumerator.Current;
						if (!weapon.AllSlots.Where<Slot>(new Func<Slot, bool>(Inventory.CG_Class2394.CG_Class2394.method_5)).Any<Slot>(new Func<Slot, bool>(cg_AllSlotsOfCategory.method_0)))
						{
							return false;
						}
					}
				}
				return true;
			}
			return true;
		}

		// Token: 0x0600CD20 RID: 52512 RVA: 0x0055CC68 File Offset: 0x0055AE68
		public static bool AllSlotsContainItem(CompoundItem weapon, [CanBeNull] string[] itemIds)
		{
			Inventory.CG_AllSlotsContainItem cg_AllSlotsContainItem = new Inventory.CG_AllSlotsContainItem();
			if (itemIds != null && itemIds.Length != 0)
			{
				cg_AllSlotsContainItem.slots = weapon.AllSlots.Where<Slot>(new Func<Slot, bool>(Inventory.CG_Class2394.CG_Class2394.method_6)).Select<Slot, MongoID>(new Func<Slot, MongoID>(Inventory.CG_Class2394.CG_Class2394.method_7)).ToArray<MongoID>();
				return itemIds.All<string>(new Func<string, bool>(cg_AllSlotsContainItem.method_0));
			}
			return true;
		}

		// Token: 0x0600CD21 RID: 52513 RVA: 0x0055CCF0 File Offset: 0x0055AEF0
		public static bool Test(float current, WeaponAssemblyParameter parameter, Weapon weapon, string name, bool displayLog)
		{
			bool flag;
			switch (parameter.compareMethod)
			{
			case ECompareMethod.MoreOrEqual:
				flag = current >= parameter.value;
				break;
			case ECompareMethod.Equal:
				flag = Mathf.Approximately(current, parameter.value);
				break;
			case ECompareMethod.NotEqual:
				flag = !Mathf.Approximately(current, parameter.value);
				break;
			case ECompareMethod.More:
				flag = current > parameter.value;
				break;
			case ECompareMethod.Less:
				flag = current < parameter.value;
				break;
			case ECompareMethod.LessOrEqual:
				flag = current <= parameter.value;
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			return flag;
		}

		// Token: 0x0600CD22 RID: 52514 RVA: 0x001FF213 File Offset: 0x001FD413
		public static Inventory Deserialize(NetworkReader reader)
		{
			return reader.ReadEFTInventoryDescriptor().ToInventory();
		}

		// Token: 0x0600CD24 RID: 52516 RVA: 0x001FF220 File Offset: 0x001FD420
		[CompilerGenerated]
		public float CG_Ctor()
		{
			return this.Equipment.GetEquipmentWeight();
		}

		// Token: 0x0600CD25 RID: 52517 RVA: 0x001FF22D File Offset: 0x001FD42D
		[CompilerGenerated]
		public float CG_Ctor1()
		{
			return this.Equipment.GetEquipmentWeightEliteSkill();
		}

		// Token: 0x0600CD26 RID: 52518 RVA: 0x001FF23A File Offset: 0x001FD43A
		[CompilerGenerated]
		public Item CG_GetItemsInSlots(EquipmentSlot x)
		{
			return this.Equipment.GetSlot(x).ContainedItem;
		}

		// Token: 0x04009FF4 RID: 40948
		public readonly InventoryEquipment Equipment;

		// Token: 0x04009FF5 RID: 40949
		public Stash Stash;

		// Token: 0x04009FF6 RID: 40950
		public readonly Stash QuestRaidItems;

		// Token: 0x04009FF7 RID: 40951
		public Stash QuestStashItems;

		// Token: 0x04009FF8 RID: 40952
		public Dictionary<EAreaType, CompoundItem> HideoutAreaStashes;

		// Token: 0x04009FF9 RID: 40953
		public CompoundItem HideoutCustomizationStash;

		// Token: 0x04009FFA RID: 40954
		public readonly SortingTable SortingTable;

		// Token: 0x04009FFB RID: 40955
		public readonly FastAccess FastAccess;

		// Token: 0x04009FFC RID: 40956
		public readonly Deferred<float> TotalWeight;

		// Token: 0x04009FFD RID: 40957
		public readonly Deferred<float> TotalWeightEliteSkill;

		// Token: 0x04009FFE RID: 40958
		public readonly List<Error> DeserializationErrors;

		// Token: 0x04009FFF RID: 40959
		public Dictionary<MongoID, int> DiscardLimits;

		// Token: 0x0400A000 RID: 40960
		public readonly FavoriteItemsStorage FavoriteItemsStorage;

		// Token: 0x0400A001 RID: 40961
		[NonSerialized]
		public List<Slot> _preallocatedSlotsList = new List<Slot>(10);

		// Token: 0x0400A002 RID: 40962
		public Action<EAreaType, CompoundItem> OnAreaStashUpdate;

		// Token: 0x0400A003 RID: 40963
		[NonSerialized]
		public BindableEvent _onWeightUpdated = new BindableEvent();

		// Token: 0x0400A004 RID: 40964
		public static readonly EquipmentSlot[] BindAvailableSlotsExtended = new EquipmentSlot[]
		{
			EquipmentSlot.FirstPrimaryWeapon,
			EquipmentSlot.SecondPrimaryWeapon,
			EquipmentSlot.Holster,
			EquipmentSlot.Scabbard,
			EquipmentSlot.Pockets,
			EquipmentSlot.TacticalVest
		};

		// Token: 0x0400A005 RID: 40965
		public static readonly EquipmentSlot[] ArmorSlots = new EquipmentSlot[]
		{
			EquipmentSlot.Headwear,
			EquipmentSlot.FaceCover,
			EquipmentSlot.Eyewear,
			EquipmentSlot.TacticalVest,
			EquipmentSlot.ArmorVest
		};

		// Token: 0x0400A006 RID: 40966
		public static readonly EquipmentSlot[] FastAccessSlots = new EquipmentSlot[]
		{
			EquipmentSlot.Pockets,
			EquipmentSlot.TacticalVest
		};

		// Token: 0x02003140 RID: 12608
		[CompilerGenerated]
		[Serializable]
		public class CG_Class2394
		{
			// Token: 0x060140BB RID: 82107 RVA: 0x00251E10 File Offset: 0x00250010
			public bool method_0(Item item)
			{
				return !(item is Stash) && !(item is InventoryEquipment) && !item.Template.NotShownInSlot;
			}

			// Token: 0x060140BC RID: 82108 RVA: 0x00251E32 File Offset: 0x00250032
			public bool method_1(Slot x)
			{
				return x.ContainedItem != null;
			}

			// Token: 0x060140BD RID: 82109 RVA: 0x00251E3D File Offset: 0x0025003D
			public string method_2(Slot x)
			{
				return x.ContainedItem.StringTemplateId;
			}

			// Token: 0x060140BE RID: 82110 RVA: 0x00251E4A File Offset: 0x0025004A
			public bool method_3(Weapon x)
			{
				return !x.MissingVitalParts.Any<Slot>();
			}

			// Token: 0x060140BF RID: 82111 RVA: 0x00251E5A File Offset: 0x0025005A
			public Type method_4(string cat)
			{
				return JsonTypes.TypeTable[cat];
			}

			// Token: 0x060140C0 RID: 82112 RVA: 0x00251E67 File Offset: 0x00250067
			public bool method_5(Slot slot)
			{
				return slot.ContainedItem != null;
			}

			// Token: 0x060140C1 RID: 82113 RVA: 0x00251E72 File Offset: 0x00250072
			public bool method_6(Slot x)
			{
				return x.ContainedItem != null;
			}

			// Token: 0x060140C2 RID: 82114 RVA: 0x00251E7D File Offset: 0x0025007D
			public MongoID method_7(Slot x)
			{
				return x.ContainedItem.TemplateId;
			}

			// Token: 0x04010B3B RID: 68411
			public static readonly Inventory.CG_Class2394 CG_Class2394 = new Inventory.CG_Class2394();

			// Token: 0x04010B3C RID: 68412
			public static Func<Item, bool> func_0;

			// Token: 0x04010B3D RID: 68413
			public static Func<Slot, bool> func_1;

			// Token: 0x04010B3E RID: 68414
			public static Func<Slot, string> func_2;

			// Token: 0x04010B3F RID: 68415
			public static Func<Weapon, bool> func_3;

			// Token: 0x04010B40 RID: 68416
			public static Func<string, Type> func_4;

			// Token: 0x04010B41 RID: 68417
			public static Func<Slot, bool> func_5;

			// Token: 0x04010B42 RID: 68418
			public static Func<Slot, bool> func_6;

			// Token: 0x04010B43 RID: 68419
			public static Func<Slot, MongoID> func_7;
		}

		// Token: 0x02003141 RID: 12609
		[CompilerGenerated]
		public class CG_GetAllItemByTemplate
		{
			// Token: 0x060140C4 RID: 82116 RVA: 0x00251E92 File Offset: 0x00250092
			public bool method_0(Item x)
			{
				return x != null && x.StringTemplateId == this.templateId;
			}

			// Token: 0x04010B44 RID: 68420
			public string templateId;
		}

		// Token: 0x02003142 RID: 12610
		[CompilerGenerated]
		public class CG_GetWeaponAssembly
		{
			// Token: 0x060140C6 RID: 82118 RVA: 0x00251EB2 File Offset: 0x002500B2
			public bool method_0(Weapon x)
			{
				return x.TemplateId == this.condition.target.First<string>();
			}

			// Token: 0x060140C7 RID: 82119 RVA: 0x00251ED4 File Offset: 0x002500D4
			public bool method_1(Weapon weapon)
			{
				return Inventory.IsWeaponFitsCondition(weapon, this.condition, this.displayLog);
			}

			// Token: 0x04010B45 RID: 68421
			public ConditionWeaponAssembly condition;

			// Token: 0x04010B46 RID: 68422
			public bool displayLog;
		}

		// Token: 0x02003143 RID: 12611
		[CompilerGenerated]
		public class CG_AllSlotsOfCategory
		{
			// Token: 0x060140C9 RID: 82121 RVA: 0x00251EF0 File Offset: 0x002500F0
			public bool method_0(Slot slot)
			{
				return slot.ContainedItem.GetType().IsAssignableFrom(this.type);
			}

			// Token: 0x04010B47 RID: 68423
			public Type type;
		}

		// Token: 0x02003144 RID: 12612
		[CompilerGenerated]
		public class CG_AllSlotsContainItem
		{
			// Token: 0x060140CB RID: 82123 RVA: 0x00251F10 File Offset: 0x00250110
			public bool method_0(string itemId)
			{
				return this.slots.Contains(itemId);
			}

			// Token: 0x04010B48 RID: 68424
			public MongoID[] slots;
		}
	}
}

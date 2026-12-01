using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using JetBrains.Annotations;
using JsonType;

namespace EFT.InventoryLogic
{
	// Token: 0x0200211B RID: 8475
	public class Item
	{
		// Token: 0x17001B73 RID: 7027
		// (get) Token: 0x0600C2F1 RID: 49905 RVA: 0x00341DE3 File Offset: 0x0033FFE3
		public string Name
		{
			get
			{
				return this.Template.NameLocalizationKey;
			}
		}

		// Token: 0x17001B74 RID: 7028
		// (get) Token: 0x0600C2F2 RID: 49906 RVA: 0x00341DF0 File Offset: 0x0033FFF0
		public string ShortName
		{
			get
			{
				return this.Template.ShortNameLocalizationKey;
			}
		}

		// Token: 0x17001B75 RID: 7029
		// (get) Token: 0x0600C2F3 RID: 49907 RVA: 0x00341DFD File Offset: 0x0033FFFD
		public string Description
		{
			get
			{
				return this.Template.DescriptionLocalizationKey;
			}
		}

		// Token: 0x17001B76 RID: 7030
		// (get) Token: 0x0600C2F4 RID: 49908 RVA: 0x00341E0A File Offset: 0x0034000A
		public float Weight
		{
			get
			{
				return this.Template.Weight;
			}
		}

		// Token: 0x17001B77 RID: 7031
		// (get) Token: 0x0600C2F5 RID: 49909 RVA: 0x00341E17 File Offset: 0x00340017
		public bool ExaminedByDefault
		{
			get
			{
				return this.Template.ExaminedByDefault || this.Template.QuestItem;
			}
		}

		// Token: 0x17001B78 RID: 7032
		// (get) Token: 0x0600C2F6 RID: 49910 RVA: 0x00341E33 File Offset: 0x00340033
		public float ExamineTime
		{
			get
			{
				return this.Template.ExamineTime;
			}
		}

		// Token: 0x17001B79 RID: 7033
		// (get) Token: 0x0600C2F7 RID: 49911 RVA: 0x00341E40 File Offset: 0x00340040
		public bool QuestItem
		{
			get
			{
				return this.Template.QuestItem;
			}
		}

		// Token: 0x17001B7A RID: 7034
		// (get) Token: 0x0600C2F8 RID: 49912 RVA: 0x00341E4D File Offset: 0x0034004D
		public TaxonomyColor BackgroundColor
		{
			get
			{
				return this.Template.BackgroundColor;
			}
		}

		// Token: 0x17001B7B RID: 7035
		// (get) Token: 0x0600C2F9 RID: 49913 RVA: 0x00341E5A File Offset: 0x0034005A
		public int StackMaxSize
		{
			get
			{
				return this.Template.StackMaxSize;
			}
		}

		// Token: 0x17001B7C RID: 7036
		// (get) Token: 0x0600C2FA RID: 49914 RVA: 0x00341E67 File Offset: 0x00340067
		public string ItemSound
		{
			get
			{
				return this.Template.ItemSound;
			}
		}

		// Token: 0x17001B7D RID: 7037
		// (get) Token: 0x0600C2FB RID: 49915 RVA: 0x00341E74 File Offset: 0x00340074
		public EItemDropSoundType DropSoundType
		{
			get
			{
				return this.Template.DropSoundType;
			}
		}

		// Token: 0x17001B7E RID: 7038
		// (get) Token: 0x0600C2FC RID: 49916 RVA: 0x00341E81 File Offset: 0x00340081
		public ResourceKey Prefab
		{
			get
			{
				return this.Template.Prefab;
			}
		}

		// Token: 0x17001B7F RID: 7039
		// (get) Token: 0x0600C2FD RID: 49917 RVA: 0x00341E8E File Offset: 0x0034008E
		public ResourceKey UsePrefab
		{
			get
			{
				return this.Template.UsePrefab;
			}
		}

		// Token: 0x17001B80 RID: 7040
		// (get) Token: 0x0600C2FE RID: 49918 RVA: 0x00341E9B File Offset: 0x0034009B
		public bool NotShownInSlot
		{
			get
			{
				return this.Template.NotShownInSlot;
			}
		}

		// Token: 0x17001B81 RID: 7041
		// (get) Token: 0x0600C2FF RID: 49919 RVA: 0x00341EA8 File Offset: 0x003400A8
		public bool ShownInSlot
		{
			get
			{
				return !this.NotShownInSlot;
			}
		}

		// Token: 0x17001B82 RID: 7042
		// (get) Token: 0x0600C300 RID: 49920 RVA: 0x00341EB3 File Offset: 0x003400B3
		public int LootExperience
		{
			get
			{
				return this.Template.LootExperience;
			}
		}

		// Token: 0x17001B83 RID: 7043
		// (get) Token: 0x0600C301 RID: 49921 RVA: 0x00341EC0 File Offset: 0x003400C0
		public bool HideEntrails
		{
			get
			{
				return this.Template.HideEntrails;
			}
		}

		// Token: 0x17001B84 RID: 7044
		// (get) Token: 0x0600C302 RID: 49922 RVA: 0x00341ECD File Offset: 0x003400CD
		public int ExamineExperience
		{
			get
			{
				return this.Template.ExamineExperience;
			}
		}

		// Token: 0x17001B85 RID: 7045
		// (get) Token: 0x0600C303 RID: 49923 RVA: 0x00341EDA File Offset: 0x003400DA
		public int RepairCost
		{
			get
			{
				return this.Template.RepairCost;
			}
		}

		// Token: 0x17001B86 RID: 7046
		// (get) Token: 0x0600C304 RID: 49924 RVA: 0x00341EE7 File Offset: 0x003400E7
		public int RepairSpeed
		{
			get
			{
				return this.Template.RepairSpeed;
			}
		}

		// Token: 0x17001B87 RID: 7047
		// (get) Token: 0x0600C305 RID: 49925 RVA: 0x00341EF4 File Offset: 0x003400F4
		public virtual bool MergesWithChildren
		{
			get
			{
				return this.Template.MergesWithChildren;
			}
		}

		// Token: 0x17001B88 RID: 7048
		// (get) Token: 0x0600C306 RID: 49926 RVA: 0x00341F01 File Offset: 0x00340101
		public virtual bool CanSellOnRagfair
		{
			get
			{
				return this.Template.CanSellOnRagfair;
			}
		}

		// Token: 0x17001B89 RID: 7049
		// (get) Token: 0x0600C307 RID: 49927 RVA: 0x00341F0E File Offset: 0x0034010E
		public bool CanRequireOnRagfair
		{
			get
			{
				return this.Template.CanRequireOnRagfair;
			}
		}

		// Token: 0x17001B8A RID: 7050
		// (get) Token: 0x0600C308 RID: 49928 RVA: 0x00341F1B File Offset: 0x0034011B
		public string[] ConflictingItems
		{
			get
			{
				return this.Template.ConflictingItems;
			}
		}

		// Token: 0x17001B8B RID: 7051
		// (get) Token: 0x0600C309 RID: 49929 RVA: 0x00341F28 File Offset: 0x00340128
		public bool IsUnremovable
		{
			get
			{
				return this.Template.IsUnremovable;
			}
		}

		// Token: 0x17001B8C RID: 7052
		// (get) Token: 0x0600C30A RID: 49930 RVA: 0x00341F35 File Offset: 0x00340135
		public bool IsSpecialSlotOnly
		{
			get
			{
				return this.Template.IsSpecialSlotOnly;
			}
		}

		// Token: 0x17001B8D RID: 7053
		// (get) Token: 0x0600C30B RID: 49931 RVA: 0x00341F42 File Offset: 0x00340142
		public int? DiscardLimit { get; }

		// Token: 0x17001B8E RID: 7054
		// (get) Token: 0x0600C30C RID: 49932 RVA: 0x00341F4A File Offset: 0x0034014A
		public bool CanSellOnRagfairRaidRelated
		{
			get
			{
				return this.MarkedAsSpawnedInSession;
			}
		}

		// Token: 0x17001B8F RID: 7055
		// (get) Token: 0x0600C30D RID: 49933 RVA: 0x00341F52 File Offset: 0x00340152
		public bool BuyRestrictionCheck
		{
			get
			{
				return this.BuyRestrictionMax > this.BuyRestrictionCurrent || this.BuyRestrictionMax == 0;
			}
		}

		// Token: 0x17001B90 RID: 7056
		// (get) Token: 0x0600C30E RID: 49934 RVA: 0x00341F6D File Offset: 0x0034016D
		public bool IsEmptyStack
		{
			get
			{
				return this.StackObjectsCount <= 0;
			}
		}

		// Token: 0x0600C30F RID: 49935 RVA: 0x00341F7C File Offset: 0x0034017C
		public Item(string id, ItemTemplate template)
		{
			this.Template = template;
			this.Id = id;
			if (this.Template.DiscardLimit >= 0)
			{
				BackendConfigSettingsClass instance = Singleton<BackendConfigSettingsClass>.Instance;
				if (instance != null && instance.DiscardLimitsEnabled)
				{
					this.DiscardLimit = new int?(this.Template.DiscardLimit);
				}
			}
			this.StackObjectsCount = template.StackObjectsCount;
			if (template.Unlootable)
			{
				this.Components.Add(new UnlootableComponent(this, template));
			}
			if (template.AnimationVariantsNumber > 0)
			{
				this.Components.Add(new AnimationVariantsComponent(this, template));
			}
			if (!string.IsNullOrEmpty(this.method_2()))
			{
				List<ItemAttributeClass> attributes = this.Attributes;
				ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.Size);
				itemAttributeClass.Name = EItemAttributeId.Size.GetName();
				itemAttributeClass.Base = new Func<float>(Item.Class1979.class1979_0.method_0);
				itemAttributeClass.StringValue = new Func<string>(this.method_2);
				itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(Item.Class1979.class1979_0.method_1);
				attributes.Add(itemAttributeClass);
			}
			if (this.DiscardLimit != null)
			{
				List<ItemAttributeClass> attributes2 = this.Attributes;
				ItemAttributeClass itemAttributeClass2 = new ItemAttributeClass(EItemAttributeId.LimitedDiscard);
				itemAttributeClass2.Name = EItemAttributeId.LimitedDiscard.GetName();
				itemAttributeClass2.Base = new Func<float>(this.method_3);
				itemAttributeClass2.StringValue = new Func<string>(this.method_4);
				itemAttributeClass2.FullStringValue = new Func<string>(Item.Class1979.class1979_0.method_2);
				itemAttributeClass2.DisplayType = new Func<EItemAttributeDisplayType>(Item.Class1979.class1979_0.method_3);
				attributes2.Add(itemAttributeClass2);
			}
		}

		// Token: 0x0600C310 RID: 49936 RVA: 0x0034216C File Offset: 0x0034036C
		public bool CheckAction([CanBeNull] ItemAddress location)
		{
			if (this.CurrentAddress == null)
			{
				return true;
			}
			if (!this.CheckForLockable())
			{
				return false;
			}
			if (location != null && !location.Container.ParentItem.CheckForLockable())
			{
				return false;
			}
			if (this.Parent != location && location != null)
			{
				IItemOwner owner = location.GetOwner();
				if (owner != null && !owner.CheckItemAction(this, location))
				{
					return false;
				}
			}
			return this.Parent.GetOwner().CheckItemAction(this, location);
		}

		// Token: 0x0600C311 RID: 49937 RVA: 0x003421D8 File Offset: 0x003403D8
		private string method_0(int down, int up, int left, int right)
		{
			string text = string.Empty;
			if (left > 0)
			{
				text = string.Concat(new object[]
				{
					text,
					"LEFT: ".Localized(null),
					"+",
					left,
					" "
				});
			}
			if (right > 0)
			{
				text = string.Concat(new object[]
				{
					text,
					"RIGHT: ".Localized(null),
					"+",
					right,
					" "
				});
			}
			if (down > 0)
			{
				text = string.Concat(new object[]
				{
					text,
					"DOWN: ".Localized(null),
					"+",
					down,
					" "
				});
			}
			if (up > 0)
			{
				text = string.Concat(new object[]
				{
					text,
					"UP: ".Localized(null),
					"+",
					up,
					" "
				});
			}
			return text;
		}

		// Token: 0x0600C312 RID: 49938 RVA: 0x003422DC File Offset: 0x003404DC
		public GStruct23 CalculateCellSize()
		{
			return this.CalculateExtraSize(true, null, false, null, null).Apply(this.Template.Width, this.Template.Height);
		}

		// Token: 0x0600C313 RID: 49939 RVA: 0x00342314 File Offset: 0x00340514
		public GStruct23 CalculateRotatedSize(ItemRotation rotation)
		{
			GStruct23 gstruct = this.CalculateCellSize();
			return new GStruct23((rotation == ItemRotation.Horizontal) ? gstruct.X : gstruct.Y, (rotation == ItemRotation.Horizontal) ? gstruct.Y : gstruct.X);
		}

		// Token: 0x0600C314 RID: 49940 RVA: 0x00342350 File Offset: 0x00340550
		public ExtraSize CalculateExtraSize(bool ignoreSelf, FoldableComponent overrideFoldable = null, bool overrideValue = false, Slot overrideSlot = null, Item overrideSlotContent = null)
		{
			if (this is LootItemClass)
			{
				LootItemClass lootItemClass = (LootItemClass)this;
				ExtraSize extraSize = default(ExtraSize);
				Stack<Item> stack = new Stack<Item>();
				stack.Push(lootItemClass);
				while (stack.Count > 0)
				{
					Item item = stack.Pop();
					FoldableComponent itemComponent = item.GetItemComponent<FoldableComponent>();
					int num;
					if (itemComponent != overrideFoldable)
					{
						if (itemComponent == null)
						{
							num = 0;
							goto IL_006F;
						}
						if ((num = (itemComponent.Folded ? 1 : 0)) == 0)
						{
							goto IL_006F;
						}
						goto IL_0072;
					}
					else
					{
						num = (overrideValue ? 1 : 0);
						if (!overrideValue)
						{
							goto IL_006F;
						}
						goto IL_0072;
					}
					IL_0079:
					Slot slot2;
					Slot slot = slot2;
					if (!ignoreSelf)
					{
						goto IL_0090;
					}
					if (item != this)
					{
						goto IL_0090;
					}
					ExtraSize extraSize2 = default(ExtraSize);
					IL_009C:
					ExtraSize extraSize3 = extraSize2;
					if (num != 0)
					{
						if (item == lootItemClass)
						{
							extraSize3.ForcedRight -= itemComponent.SizeReduceRight;
						}
						else
						{
							extraSize3.Right -= itemComponent.SizeReduceRight;
						}
					}
					extraSize = ExtraSize.Merge(extraSize, extraSize3);
					ContainerCollection containerCollection = item as ContainerCollection;
					if (containerCollection != null && item.MergesWithChildren)
					{
						foreach (IContainer container in containerCollection.Containers)
						{
							if (container.MergesWithChildren() && container != slot)
							{
								if (container == overrideSlot)
								{
									if (overrideSlotContent != null)
									{
										stack.Push(overrideSlotContent);
									}
								}
								else
								{
									foreach (Item item2 in container.Items)
									{
										if (item2 != null)
										{
											stack.Push(item2);
										}
									}
								}
							}
						}
						continue;
					}
					continue;
					IL_0090:
					extraSize2 = item.Template.ExtraSize;
					goto IL_009C;
					IL_006F:
					slot2 = null;
					goto IL_0079;
					IL_0072:
					slot2 = itemComponent.FoldedSlot;
					goto IL_0079;
				}
				return extraSize;
			}
			if (!ignoreSelf)
			{
				return this.Template.ExtraSize;
			}
			return default(ExtraSize);
		}

		// Token: 0x0600C315 RID: 49941 RVA: 0x00342508 File Offset: 0x00340708
		public GStruct23 GetSizeAfterAttachment(ItemAddress location, Item attachedItem)
		{
			return this.CalculateExtraSize(true, null, false, location.Container as Slot, attachedItem).Apply(this.Template.Width, this.Template.Height);
		}

		// Token: 0x0600C316 RID: 49942 RVA: 0x00342548 File Offset: 0x00340748
		public GStruct23 GetSizeAfterDetachment(ItemAddress location, Item detachedItem)
		{
			return this.CalculateExtraSize(true, null, false, location.Container as Slot, null).Apply(this.Template.Width, this.Template.Height);
		}

		// Token: 0x0600C317 RID: 49943 RVA: 0x00342588 File Offset: 0x00340788
		public GStruct23 GetSizeAfterFolding(ItemAddress location, FoldableComponent foldedItem, bool folded)
		{
			return this.CalculateExtraSize(true, foldedItem, folded, null, null).Apply(this.Template.Width, this.Template.Height);
		}

		// Token: 0x0600C318 RID: 49944 RVA: 0x003425C0 File Offset: 0x003407C0
		public bool IsArmorMod()
		{
			ArmorComponent itemComponent = this.GetItemComponent<ArmorComponent>();
			if (itemComponent != null)
			{
				if (itemComponent.ArmorZone.Any<EBodyPart>(new Func<EBodyPart, bool>(Item.Class1979.class1979_0.method_4)))
				{
					return this.GetItemComponent<HelmetComponent>() == null;
				}
			}
			return false;
		}

		// Token: 0x17001B91 RID: 7057
		// (get) Token: 0x0600C319 RID: 49945 RVA: 0x0034260E File Offset: 0x0034080E
		private static IEqualityComparer<Item> IEqualityComparer_0 { get; } = new Item.Class1978();

		// Token: 0x17001B92 RID: 7058
		// (get) Token: 0x0600C31A RID: 49946 RVA: 0x00342615 File Offset: 0x00340815
		public ItemAddress Parent
		{
			get
			{
				ItemAddress currentAddress = this.CurrentAddress;
				if (currentAddress == null)
				{
					throw new Exception("Trying to get parent of an item that doesn't have a parent: " + this.ShortName.Localized(null));
				}
				return currentAddress;
			}
		}

		// Token: 0x17001B93 RID: 7059
		// (get) Token: 0x0600C31B RID: 49947 RVA: 0x0034263D File Offset: 0x0034083D
		public IItemOwner Owner
		{
			get
			{
				ItemAddress currentAddress = this.CurrentAddress;
				if (currentAddress == null)
				{
					return null;
				}
				return currentAddress.GetOwnerOrNull();
			}
		}

		// Token: 0x17001B94 RID: 7060
		// (get) Token: 0x0600C31C RID: 49948 RVA: 0x00342650 File Offset: 0x00340850
		public virtual ItemTemplate Template { get; }

		// Token: 0x17001B95 RID: 7061
		// (get) Token: 0x0600C31D RID: 49949 RVA: 0x00342658 File Offset: 0x00340858
		public bool IsContainer
		{
			get
			{
				return this is GClass2500 || this is SearchableItemClass || this is EquipmentClass || this is GClass2453 || this is GClass2498 || this is StashClass;
			}
		}

		// Token: 0x17001B96 RID: 7062
		// (get) Token: 0x0600C31E RID: 49950 RVA: 0x0034268D File Offset: 0x0034088D
		public string TemplateId
		{
			get
			{
				return this.Template._id;
			}
		}

		// Token: 0x17001B97 RID: 7063
		// (get) Token: 0x0600C31F RID: 49951 RVA: 0x0034269A File Offset: 0x0034089A
		public virtual bool MarkedAsSpawnedInSession
		{
			get
			{
				return this.SpawnedInSession;
			}
		}

		// Token: 0x17001B98 RID: 7064
		// (get) Token: 0x0600C320 RID: 49952 RVA: 0x00029500 File Offset: 0x00027700
		public virtual bool ImportantForCheckSpawnedInSession
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001B99 RID: 7065
		// (get) Token: 0x0600C321 RID: 49953 RVA: 0x003426A4 File Offset: 0x003408A4
		public bool LimitedDiscard
		{
			get
			{
				return !this.SpawnedInSession && this.DiscardLimit != null;
			}
		}

		// Token: 0x0600C322 RID: 49954 RVA: 0x003426CC File Offset: 0x003408CC
		public void RaiseRefreshEvent(bool refreshIcon = false, bool checkMagazine = true)
		{
			IItemOwner owner = this.Owner;
			if (owner == null)
			{
				return;
			}
			owner.RaiseEvent(new GEventArgs22(this, this.Parent.Container, refreshIcon, checkMagazine));
			foreach (Item item in this.GetAllParentItems(true))
			{
				owner.RaiseEvent(new GEventArgs22(item, item.Parent.Container, refreshIcon, checkMagazine));
			}
		}

		// Token: 0x0600C323 RID: 49955 RVA: 0x00342754 File Offset: 0x00340954
		protected T GetTemplate<T>() where T : ItemTemplate
		{
			return (T)((object)this.Template);
		}

		// Token: 0x0600C324 RID: 49956 RVA: 0x00342761 File Offset: 0x00340961
		public bool TryGetItemComponent<T>(out T component) where T : class, IItemComponent
		{
			component = this.GetItemComponent<T>();
			return component != null;
		}

		// Token: 0x0600C325 RID: 49957 RVA: 0x00342780 File Offset: 0x00340980
		private bool method_1<T>(Item item, Func<T, T, bool> comparator) where T : class, IItemComponent
		{
			T t;
			T t2;
			return this.TryGetItemComponent<T>(out t) == item.TryGetItemComponent<T>(out t2) && (t == null || comparator(t, t2));
		}

		// Token: 0x0600C326 RID: 49958 RVA: 0x003427B4 File Offset: 0x003409B4
		[CanBeNull]
		public T GetItemComponent<T>() where T : class, IItemComponent
		{
			using (List<IItemComponent>.Enumerator enumerator = this.Components.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					T t;
					if ((t = enumerator.Current as T) != null)
					{
						return t;
					}
				}
			}
			using (List<IItemComponent>.Enumerator enumerator = this.Template.GetReadonlyComponents().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					T t2;
					if ((t2 = enumerator.Current as T) != null)
					{
						return t2;
					}
				}
			}
			return default(T);
		}

		// Token: 0x0600C327 RID: 49959 RVA: 0x0034287C File Offset: 0x00340A7C
		public override string ToString()
		{
			if (this._toStringCache == null)
			{
				this._toStringCache = string.Concat(new string[]
				{
					"item ",
					this.Template._name,
					" (id: ",
					this.Id,
					")"
				});
			}
			return this._toStringCache;
		}

		// Token: 0x0600C328 RID: 49960 RVA: 0x003428D8 File Offset: 0x00340AD8
		public string ToFullString()
		{
			string text = string.Format("{0} {1}, Address: {2}, ID: {3}", new object[]
			{
				this.Template._name,
				this.Template._id,
				this.CurrentAddress,
				this.Id
			});
			if (this.StackObjectsCount > 1)
			{
				text += string.Format(", Stack: {0}", this.StackObjectsCount);
			}
			return text;
		}

		// Token: 0x0600C329 RID: 49961 RVA: 0x0034294A File Offset: 0x00340B4A
		public virtual int GetHashSum()
		{
			return (16 + this.StackObjectsCount) * 23 + this.Id.GetHashCode();
		}

		// Token: 0x0600C32A RID: 49962 RVA: 0x00037D3B File Offset: 0x00035F3B
		[CanBeNull]
		public virtual MagazineClass GetCurrentMagazine()
		{
			return null;
		}

		// Token: 0x0600C32B RID: 49963 RVA: 0x00342964 File Offset: 0x00340B64
		public virtual bool Compare(Item item)
		{
			if (this == item)
			{
				return true;
			}
			if (this.TemplateId != item.TemplateId)
			{
				return false;
			}
			if (!this.method_1<DogtagComponent>(item, new Func<DogtagComponent, DogtagComponent, bool>(Item.Class1979.class1979_0.method_5)))
			{
				return false;
			}
			if (!this.method_1<RepairableComponent>(item, new Func<RepairableComponent, RepairableComponent, bool>(Item.Class1979.class1979_0.method_6)))
			{
				return false;
			}
			if (!this.method_1<MedKitComponent>(item, new Func<MedKitComponent, MedKitComponent, bool>(Item.Class1979.class1979_0.method_7)))
			{
				return false;
			}
			if (!this.method_1<FoodDrinkComponent>(item, new Func<FoodDrinkComponent, FoodDrinkComponent, bool>(Item.Class1979.class1979_0.method_8)))
			{
				return false;
			}
			if (!this.method_1<KeyComponent>(item, new Func<KeyComponent, KeyComponent, bool>(Item.Class1979.class1979_0.method_9)))
			{
				return false;
			}
			if (!this.method_1<ResourceComponent>(item, new Func<ResourceComponent, ResourceComponent, bool>(Item.Class1979.class1979_0.method_10)))
			{
				return false;
			}
			if (!this.method_1<SideEffectComponent>(item, new Func<SideEffectComponent, SideEffectComponent, bool>(Item.Class1979.class1979_0.method_11)))
			{
				return false;
			}
			if (!this.method_1<RepairKitComponent>(item, new Func<RepairKitComponent, RepairKitComponent, bool>(Item.Class1979.class1979_0.method_12)))
			{
				return false;
			}
			if (!this.method_1<BuffComponent>(item, new Func<BuffComponent, BuffComponent, bool>(Item.Class1979.class1979_0.method_13)))
			{
				return false;
			}
			ContainerCollection containerCollection;
			if ((containerCollection = this as ContainerCollection) == null)
			{
				return true;
			}
			ContainerCollection containerCollection2;
			if ((containerCollection2 = item as ContainerCollection) == null)
			{
				return false;
			}
			Item[] array = containerCollection.Containers.SelectMany<IContainer, Item>(new Func<IContainer, IEnumerable<Item>>(Item.Class1979.class1979_0.method_14)).ToArray<Item>();
			Item[] array2 = containerCollection2.Containers.SelectMany<IContainer, Item>(new Func<IContainer, IEnumerable<Item>>(Item.Class1979.class1979_0.method_15)).ToArray<Item>();
			if (array.Length != array2.Length)
			{
				return false;
			}
			int num = array.Intersect<Item>(array2, Item.IEqualityComparer_0).Count<Item>();
			return array.Length == num;
		}

		// Token: 0x17001B9A RID: 7066
		// (get) Token: 0x0600C32C RID: 49964 RVA: 0x00342BA2 File Offset: 0x00340DA2
		public bool CanBeRagfairForbidden
		{
			get
			{
				return this.GetItemComponent<RepairableComponent>() == null && this.GetItemComponent<MedKitComponent>() == null && this.GetItemComponent<FoodDrinkComponent>() == null;
			}
		}

		// Token: 0x0600C32D RID: 49965 RVA: 0x00342BC3 File Offset: 0x00340DC3
		public float GetSingleItemTotalWeight()
		{
			if (!(this is ContainerCollection))
			{
				return this.Weight;
			}
			return ((ContainerCollection)this).GetAllItemsFromCollection().Sum<Item>(new Func<Item, float>(this.method_5));
		}

		// Token: 0x0600C32E RID: 49966 RVA: 0x00342BF0 File Offset: 0x00340DF0
		public void UpdateAttributes()
		{
			foreach (ItemAttributeClass itemAttributeClass in this.Attributes)
			{
				itemAttributeClass.Update();
			}
		}

		// Token: 0x17001B9B RID: 7067
		// (get) Token: 0x0600C32F RID: 49967 RVA: 0x00342C44 File Offset: 0x00340E44
		public virtual List<EItemInfoButton> ItemInteractionButtons
		{
			get
			{
				List<EItemInfoButton> list = new List<EItemInfoButton>
				{
					EItemInfoButton.Inspect,
					EItemInfoButton.Examine,
					EItemInfoButton.TopUp,
					EItemInfoButton.Insure,
					EItemInfoButton.Uncover,
					EItemInfoButton.Overlook,
					EItemInfoButton.FilterSearch,
					EItemInfoButton.LinkedSearch,
					EItemInfoButton.NeededSearch,
					EItemInfoButton.AddToWishlist,
					EItemInfoButton.RemoveFromWishlist,
					EItemInfoButton.Discard
				};
				if (this.GetItemComponent<RepairableComponent>() != null)
				{
					list.Add(EItemInfoButton.Repair);
				}
				if (this.GetItemComponent<MapComponent>() != null)
				{
					list.Add(EItemInfoButton.ViewMap);
				}
				if (this.GetItemComponentsInChildren<TogglableComponent>(true).Any<TogglableComponent>() && (this.GetItemComponent<FaceShieldComponent>() == null || this.GetItemComponent<HelmetComponent>() != null))
				{
					list.Add(EItemInfoButton.TurnOn);
					list.Add(EItemInfoButton.TurnOff);
				}
				if (this.GetItemComponentsInChildren<FoldableComponent>(true).Any<FoldableComponent>())
				{
					list.Add(EItemInfoButton.Fold);
					list.Add(EItemInfoButton.Unfold);
				}
				this.GetItemComponentsInChildren<RecodableComponent>(true).Any<RecodableComponent>();
				return list;
			}
		}

		// Token: 0x0600C330 RID: 49968 RVA: 0x00342D30 File Offset: 0x00340F30
		public void CreateAttributesFromDictionary<TEnum, TSpecification>(Dictionary<TEnum, TSpecification> specifications, EItemAttributeDisplayType displayType, EItemAttributeLabelVariations variation, string postfix = "") where TEnum : Enum where TSpecification : GInterface66
		{
			Item.Class1980<TEnum, TSpecification> @class = new Item.Class1980<TEnum, TSpecification>();
			@class.postfix = postfix;
			@class.displayType = displayType;
			@class.variation = variation;
			this.Attributes.AddRange(specifications.Select<KeyValuePair<TEnum, TSpecification>, ItemAttributeClass>(new Func<KeyValuePair<TEnum, TSpecification>, ItemAttributeClass>(@class.method_0)));
		}

		// Token: 0x0600C331 RID: 49969 RVA: 0x00342D76 File Offset: 0x00340F76
		public void SafelyAddAttributeToList(ItemAttributeClass itemAttribute)
		{
			if (itemAttribute.Base() != 0f)
			{
				this.Attributes.Add(itemAttribute);
			}
		}

		// Token: 0x0600C332 RID: 49970 RVA: 0x00342D98 File Offset: 0x00340F98
		public IEnumerable<Item> GetAllVisibleItems()
		{
			List<Item> list = new List<Item>();
			Item.smethod_0(this, list, new Func<Item, IContainer, bool>(Item.Class1979.class1979_0.method_16));
			return list;
		}

		// Token: 0x0600C333 RID: 49971 RVA: 0x00342DD4 File Offset: 0x00340FD4
		private static void smethod_0(Item item, List<Item> list, Func<Item, IContainer, bool> weHaveToGoDeeper)
		{
			Item.Class1982 @class = new Item.Class1982();
			@class.weHaveToGoDeeper = weHaveToGoDeeper;
			@class.item = item;
			list.Add(@class.item);
			if (!(@class.item is ContainerCollection))
			{
				return;
			}
			IEnumerable<IContainer> containers = ((ContainerCollection)@class.item).Containers;
			Func<IContainer, bool> func;
			if ((func = @class.func_0) == null)
			{
				func = (@class.func_0 = new Func<IContainer, bool>(@class.method_0));
			}
			foreach (Item item2 in containers.Where<IContainer>(func).SelectMany<IContainer, Item>(new Func<IContainer, IEnumerable<Item>>(Item.Class1979.class1979_0.method_17)))
			{
				Item.smethod_0(item2, list, @class.weHaveToGoDeeper);
			}
		}

		// Token: 0x0600C334 RID: 49972 RVA: 0x00342EA8 File Offset: 0x003410A8
		public void CreateAttributesFromDictionary<TEnum>(Dictionary<TEnum, GClass1145> specifications, EItemAttributeDisplayType displayType) where TEnum : Enum
		{
			Item.Class1983<TEnum> @class = new Item.Class1983<TEnum>();
			@class.displayType = displayType;
			using (Dictionary<TEnum, GClass1145>.Enumerator enumerator = specifications.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Item.Class1984<TEnum> class2 = new Item.Class1984<TEnum>();
					TEnum tenum;
					GClass1145 gclass;
					enumerator.Current.Deconstruct<TEnum, GClass1145>(out tenum, out gclass);
					TEnum tenum2 = tenum;
					class2.spec = gclass;
					Item.Class1985<TEnum> class3 = new Item.Class1985<TEnum>();
					class3.class1984_0 = class2;
					if (Item.Replacements.TryGetValue(tenum2, out class3.replacement))
					{
						List<ItemAttributeClass> attributes = this.Attributes;
						ItemAttributeClass itemAttributeClass = new ItemAttributeClass(tenum2);
						itemAttributeClass.Name = class3.replacement;
						Func<EItemAttributeDisplayType> func;
						if ((func = @class.func_0) == null)
						{
							func = (@class.func_0 = new Func<EItemAttributeDisplayType>(@class.method_0));
						}
						itemAttributeClass.DisplayType = func;
						itemAttributeClass.StringValue = new Func<string>(class3.class1984_0.method_0);
						itemAttributeClass.FullStringValue = new Func<string>(class3.method_0);
						attributes.Add(itemAttributeClass);
					}
				}
			}
		}

		// Token: 0x0600C335 RID: 49973 RVA: 0x00342FBC File Offset: 0x003411BC
		public IEnumerable<IContainer> GetPathOfContainers()
		{
			Stack<IContainer> stack = new Stack<IContainer>();
			stack.Push(this.Parent.Container);
			for (Item item = this.Parent.Container.ParentItem; item != null; item = item.Parent.Container.ParentItem)
			{
				stack.Push(item.Parent.Container);
			}
			return stack;
		}

		// Token: 0x0600C336 RID: 49974 RVA: 0x00343019 File Offset: 0x00341219
		public bool IsSameItem(Item other)
		{
			return other.TemplateId == this.TemplateId && other.Id != this.Id && other.SpawnedInSession == this.SpawnedInSession;
		}

		// Token: 0x0600C338 RID: 49976 RVA: 0x003430EC File Offset: 0x003412EC
		[CompilerGenerated]
		private string method_2()
		{
			return this.method_0(this.Template.ExtraSizeDown, this.Template.ExtraSizeUp, this.Template.ExtraSizeLeft, this.Template.ExtraSizeRight);
		}

		// Token: 0x0600C339 RID: 49977 RVA: 0x00343120 File Offset: 0x00341320
		[CompilerGenerated]
		private float method_3()
		{
			return (float)this.DiscardLimit.Value;
		}

		// Token: 0x0600C33A RID: 49978 RVA: 0x0034313C File Offset: 0x0034133C
		[CompilerGenerated]
		private string method_4()
		{
			int? discardLimit = this.DiscardLimit;
			if (!((discardLimit.GetValueOrDefault() == 0) & (discardLimit != null)))
			{
				return "> " + this.DiscardLimit.ToString();
			}
			return string.Empty;
		}

		// Token: 0x0600C33B RID: 49979 RVA: 0x00343188 File Offset: 0x00341388
		[CompilerGenerated]
		private float method_5(Item x)
		{
			return x.Weight * (float)((x == this) ? 1 : x.StackObjectsCount);
		}

		// Token: 0x0400ACD1 RID: 44241
		public bool UnlimitedCount;

		// Token: 0x0400ACD2 RID: 44242
		public int BuyRestrictionMax;

		// Token: 0x0400ACD3 RID: 44243
		[DefaultValue(0)]
		[GAttribute20]
		public int BuyRestrictionCurrent;

		// Token: 0x0400ACD4 RID: 44244
		[DefaultValue(1)]
		[GAttribute20]
		public int StackObjectsCount;

		// Token: 0x0400ACD5 RID: 44245
		public int Version;

		// Token: 0x0400ACD7 RID: 44247
		public string Id;

		// Token: 0x0400ACD8 RID: 44248
		[CanBeNull]
		public ItemAddress OriginalAddress;

		// Token: 0x0400ACD9 RID: 44249
		protected internal readonly List<IItemComponent> Components = new List<IItemComponent>();

		// Token: 0x0400ACDA RID: 44250
		private string _toStringCache;

		// Token: 0x0400ACDB RID: 44251
		[CanBeNull]
		public ItemAddress CurrentAddress;

		// Token: 0x0400ACDC RID: 44252
		[NonSerialized]
		public readonly GClass3083<Item> ChildrenChanged = new GClass3083<Item>();

		// Token: 0x0400ACDE RID: 44254
		[GAttribute20]
		[DefaultValue(false)]
		public bool SpawnedInSession;

		// Token: 0x0400ACDF RID: 44255
		public List<ItemAttributeClass> Attributes = new List<ItemAttributeClass>();

		// Token: 0x0400ACE0 RID: 44256
		private static readonly Dictionary<Enum, string> Replacements = new Dictionary<Enum, string>
		{
			{
				EDamageEffectType.LightBleeding,
				"REMOVES LIGHT BLEEDS"
			},
			{
				EDamageEffectType.HeavyBleeding,
				"REMOVES HEAVY BLEEDS"
			},
			{
				EDamageEffectType.Fracture,
				"REMOVES FRACTURE"
			},
			{
				EDamageEffectType.Pain,
				"REMOVES PAIN"
			},
			{
				EDamageEffectType.Contusion,
				"REMOVES CONTUSION"
			},
			{
				EDamageEffectType.Intoxication,
				"REMOVES TOXICATION"
			},
			{
				EDamageEffectType.RadExposure,
				"REMOVES RADIATION EXPOSURE"
			}
		};

		// Token: 0x0200211C RID: 8476
		private sealed class Class1978 : IEqualityComparer<Item>
		{
			// Token: 0x0600C33C RID: 49980 RVA: 0x0034319F File Offset: 0x0034139F
			public bool Equals(Item x, Item y)
			{
				return x == y || (x != null && y != null && x.Compare(y));
			}

			// Token: 0x0600C33D RID: 49981 RVA: 0x00009D5A File Offset: 0x00007F5A
			public int GetHashCode(Item obj)
			{
				return 0;
			}
		}

		// Token: 0x0200211D RID: 8477
		[CompilerGenerated]
		[Serializable]
		private sealed class Class1979
		{
			// Token: 0x0600C341 RID: 49985 RVA: 0x000CA66D File Offset: 0x000C886D
			internal float method_0()
			{
				return 0f;
			}

			// Token: 0x0600C342 RID: 49986 RVA: 0x00029500 File Offset: 0x00027700
			internal EItemAttributeDisplayType method_1()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x0600C343 RID: 49987 RVA: 0x003431C4 File Offset: 0x003413C4
			internal string method_2()
			{
				return (EItemAttributeId.LimitedDiscard.GetName() + "/ToolTip").Localized(null);
			}

			// Token: 0x0600C344 RID: 49988 RVA: 0x00029500 File Offset: 0x00027700
			internal EItemAttributeDisplayType method_3()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x0600C345 RID: 49989 RVA: 0x00246EFC File Offset: 0x002450FC
			internal bool method_4(EBodyPart x)
			{
				return x == EBodyPart.Head;
			}

			// Token: 0x0600C346 RID: 49990 RVA: 0x00009D5A File Offset: 0x00007F5A
			internal bool method_5(DogtagComponent comp1, DogtagComponent comp2)
			{
				return false;
			}

			// Token: 0x0600C347 RID: 49991 RVA: 0x003431DD File Offset: 0x003413DD
			internal bool method_6(RepairableComponent comp1, RepairableComponent comp2)
			{
				return comp1.MaxDurability.ApproxEquals(comp2.MaxDurability) && comp1.Durability.ApproxEquals(comp2.Durability);
			}

			// Token: 0x0600C348 RID: 49992 RVA: 0x00343205 File Offset: 0x00341405
			internal bool method_7(MedKitComponent comp1, MedKitComponent comp2)
			{
				return comp1.MaxHpResource == comp2.MaxHpResource && comp1.HpResource.ApproxEquals(comp2.HpResource);
			}

			// Token: 0x0600C349 RID: 49993 RVA: 0x00343228 File Offset: 0x00341428
			internal bool method_8(FoodDrinkComponent comp1, FoodDrinkComponent comp2)
			{
				return comp1.MaxResource.ApproxEquals(comp2.MaxResource) && comp1.HpPercent.ApproxEquals(comp2.HpPercent);
			}

			// Token: 0x0600C34A RID: 49994 RVA: 0x00343250 File Offset: 0x00341450
			internal bool method_9(KeyComponent comp1, KeyComponent comp2)
			{
				return comp1.NumberOfUsages == comp2.NumberOfUsages;
			}

			// Token: 0x0600C34B RID: 49995 RVA: 0x00343260 File Offset: 0x00341460
			internal bool method_10(ResourceComponent comp1, ResourceComponent comp2)
			{
				return comp1.Value.ApproxEquals(comp2.Value);
			}

			// Token: 0x0600C34C RID: 49996 RVA: 0x00343273 File Offset: 0x00341473
			internal bool method_11(SideEffectComponent comp1, SideEffectComponent comp2)
			{
				return comp1.Value.ApproxEquals(comp2.Value);
			}

			// Token: 0x0600C34D RID: 49997 RVA: 0x00343286 File Offset: 0x00341486
			internal bool method_12(RepairKitComponent comp1, RepairKitComponent comp2)
			{
				return comp1.Resource.ApproxEquals(comp2.Resource);
			}

			// Token: 0x0600C34E RID: 49998 RVA: 0x0034329C File Offset: 0x0034149C
			internal bool method_13(BuffComponent comp1, BuffComponent comp2)
			{
				return comp1.Value.ApproxEquals(comp2.Value) && comp1.BuffType == comp2.BuffType && comp1.Rarity == comp2.Rarity && comp1.ThresholdDurability.ApproxEquals(comp2.ThresholdDurability);
			}

			// Token: 0x0600C34F RID: 49999 RVA: 0x001F186B File Offset: 0x001EFA6B
			internal IEnumerable<Item> method_14(IContainer x)
			{
				return x.Items;
			}

			// Token: 0x0600C350 RID: 50000 RVA: 0x001F186B File Offset: 0x001EFA6B
			internal IEnumerable<Item> method_15(IContainer x)
			{
				return x.Items;
			}

			// Token: 0x0600C351 RID: 50001 RVA: 0x003432EB File Offset: 0x003414EB
			internal bool method_16(Item item, IContainer container)
			{
				return !item.HideEntrails;
			}

			// Token: 0x0600C352 RID: 50002 RVA: 0x001F186B File Offset: 0x001EFA6B
			internal IEnumerable<Item> method_17(IContainer container)
			{
				return container.Items;
			}

			// Token: 0x0400ACE1 RID: 44257
			public static readonly Item.Class1979 class1979_0 = new Item.Class1979();

			// Token: 0x0400ACE2 RID: 44258
			public static Func<float> func_0;

			// Token: 0x0400ACE3 RID: 44259
			public static Func<EItemAttributeDisplayType> func_1;

			// Token: 0x0400ACE4 RID: 44260
			public static Func<string> func_2;

			// Token: 0x0400ACE5 RID: 44261
			public static Func<EItemAttributeDisplayType> func_3;

			// Token: 0x0400ACE6 RID: 44262
			public static Func<EBodyPart, bool> func_4;

			// Token: 0x0400ACE7 RID: 44263
			public static Func<DogtagComponent, DogtagComponent, bool> func_5;

			// Token: 0x0400ACE8 RID: 44264
			public static Func<RepairableComponent, RepairableComponent, bool> func_6;

			// Token: 0x0400ACE9 RID: 44265
			public static Func<MedKitComponent, MedKitComponent, bool> func_7;

			// Token: 0x0400ACEA RID: 44266
			public static Func<FoodDrinkComponent, FoodDrinkComponent, bool> func_8;

			// Token: 0x0400ACEB RID: 44267
			public static Func<KeyComponent, KeyComponent, bool> func_9;

			// Token: 0x0400ACEC RID: 44268
			public static Func<ResourceComponent, ResourceComponent, bool> func_10;

			// Token: 0x0400ACED RID: 44269
			public static Func<SideEffectComponent, SideEffectComponent, bool> func_11;

			// Token: 0x0400ACEE RID: 44270
			public static Func<RepairKitComponent, RepairKitComponent, bool> func_12;

			// Token: 0x0400ACEF RID: 44271
			public static Func<BuffComponent, BuffComponent, bool> func_13;

			// Token: 0x0400ACF0 RID: 44272
			public static Func<IContainer, IEnumerable<Item>> func_14;

			// Token: 0x0400ACF1 RID: 44273
			public static Func<IContainer, IEnumerable<Item>> func_15;

			// Token: 0x0400ACF2 RID: 44274
			public static Func<Item, IContainer, bool> func_16;

			// Token: 0x0400ACF3 RID: 44275
			public static Func<IContainer, IEnumerable<Item>> func_17;
		}

		// Token: 0x0200211E RID: 8478
		[CompilerGenerated]
		private sealed class Class1980<T, U> where T : Enum where U : GInterface66
		{
			// Token: 0x0600C354 RID: 50004 RVA: 0x003432F8 File Offset: 0x003414F8
			internal ItemAttributeClass method_0(KeyValuePair<T, U> spec)
			{
				Item.Class1981<T, U> @class = new Item.Class1981<T, U>();
				@class.class1980_0 = this;
				@class.spec = spec;
				ItemAttributeClass itemAttributeClass = new ItemAttributeClass(@class.spec.Key);
				T key = @class.spec.Key;
				itemAttributeClass.Name = key.ToString();
				itemAttributeClass.Base = new Func<float>(@class.method_0);
				itemAttributeClass.StringValue = new Func<string>(@class.method_1);
				Func<EItemAttributeDisplayType> func;
				if ((func = this.func_0) == null)
				{
					func = (this.func_0 = new Func<EItemAttributeDisplayType>(this.method_1));
				}
				itemAttributeClass.DisplayType = func;
				itemAttributeClass.FullStringValue = new Func<string>(@class.method_2);
				itemAttributeClass.LabelVariations = this.variation;
				return itemAttributeClass;
			}

			// Token: 0x0600C355 RID: 50005 RVA: 0x003433B4 File Offset: 0x003415B4
			internal EItemAttributeDisplayType method_1()
			{
				return this.displayType;
			}

			// Token: 0x0400ACF4 RID: 44276
			public string postfix;

			// Token: 0x0400ACF5 RID: 44277
			public EItemAttributeDisplayType displayType;

			// Token: 0x0400ACF6 RID: 44278
			public EItemAttributeLabelVariations variation;

			// Token: 0x0400ACF7 RID: 44279
			public Func<EItemAttributeDisplayType> func_0;
		}

		// Token: 0x0200211F RID: 8479
		[CompilerGenerated]
		private sealed class Class1981<T, U> where T : Enum where U : GInterface66
		{
			// Token: 0x0600C357 RID: 50007 RVA: 0x003433BC File Offset: 0x003415BC
			internal float method_0()
			{
				U value = this.spec.Value;
				return value.Value;
			}

			// Token: 0x0600C358 RID: 50008 RVA: 0x003433E4 File Offset: 0x003415E4
			internal string method_1()
			{
				U value = this.spec.Value;
				return value.GetStringValue(this.class1980_0.postfix);
			}

			// Token: 0x0600C359 RID: 50009 RVA: 0x00343418 File Offset: 0x00341618
			internal string method_2()
			{
				U value = this.spec.Value;
				T key = this.spec.Key;
				return value.GetFullStringValue(key.ToString());
			}

			// Token: 0x0400ACF8 RID: 44280
			public KeyValuePair<T, U> spec;

			// Token: 0x0400ACF9 RID: 44281
			public Item.Class1980<T, U> class1980_0;
		}

		// Token: 0x02002120 RID: 8480
		[CompilerGenerated]
		private sealed class Class1982
		{
			// Token: 0x0600C35B RID: 50011 RVA: 0x00343457 File Offset: 0x00341657
			internal bool method_0(IContainer container)
			{
				return this.weHaveToGoDeeper(this.item, container);
			}

			// Token: 0x0400ACFA RID: 44282
			public Func<Item, IContainer, bool> weHaveToGoDeeper;

			// Token: 0x0400ACFB RID: 44283
			public Item item;

			// Token: 0x0400ACFC RID: 44284
			public Func<IContainer, bool> func_0;
		}

		// Token: 0x02002121 RID: 8481
		[CompilerGenerated]
		private sealed class Class1983<T> where T : Enum
		{
			// Token: 0x0600C35D RID: 50013 RVA: 0x0034346B File Offset: 0x0034166B
			internal EItemAttributeDisplayType method_0()
			{
				return this.displayType;
			}

			// Token: 0x0400ACFD RID: 44285
			public EItemAttributeDisplayType displayType;

			// Token: 0x0400ACFE RID: 44286
			public Func<EItemAttributeDisplayType> func_0;
		}

		// Token: 0x02002122 RID: 8482
		[CompilerGenerated]
		private sealed class Class1984<T> where T : Enum
		{
			// Token: 0x0600C35F RID: 50015 RVA: 0x00343473 File Offset: 0x00341673
			internal string method_0()
			{
				return this.spec.GetStringValue("");
			}

			// Token: 0x0400ACFF RID: 44287
			public GClass1145 spec;
		}

		// Token: 0x02002123 RID: 8483
		[CompilerGenerated]
		private sealed class Class1985<T> where T : Enum
		{
			// Token: 0x0600C361 RID: 50017 RVA: 0x00343485 File Offset: 0x00341685
			internal string method_0()
			{
				return this.class1984_0.spec.GetFullStringValue(this.replacement);
			}

			// Token: 0x0400AD00 RID: 44288
			public string replacement;

			// Token: 0x0400AD01 RID: 44289
			public Item.Class1984<T> class1984_0;
		}
	}
}

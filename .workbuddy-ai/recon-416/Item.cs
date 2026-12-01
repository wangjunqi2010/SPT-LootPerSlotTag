using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Diz.Binding;
using Diz.LanguageExtensions;
using JetBrains.Annotations;
using JsonType;

namespace EFT.InventoryLogic
{
	// Token: 0x0200198E RID: 6542
	public class Item
	{
		// Token: 0x1700212F RID: 8495
		// (get) Token: 0x0600C9AB RID: 51627 RVA: 0x001FD2D4 File Offset: 0x001FB4D4
		public string Name
		{
			get
			{
				return this.Template.NameLocalizationKey;
			}
		}

		// Token: 0x17002130 RID: 8496
		// (get) Token: 0x0600C9AC RID: 51628 RVA: 0x001FD2E1 File Offset: 0x001FB4E1
		public string ShortName
		{
			get
			{
				return this.Template.ShortNameLocalizationKey;
			}
		}

		// Token: 0x17002131 RID: 8497
		// (get) Token: 0x0600C9AD RID: 51629 RVA: 0x001FD2EE File Offset: 0x001FB4EE
		public string Description
		{
			get
			{
				return this.Template.DescriptionLocalizationKey;
			}
		}

		// Token: 0x17002132 RID: 8498
		// (get) Token: 0x0600C9AE RID: 51630 RVA: 0x001FD2FB File Offset: 0x001FB4FB
		public virtual float TotalWeight
		{
			get
			{
				return this.Weight * (float)((this.StackObjectsCount > 0) ? this.StackObjectsCount : 1);
			}
		}

		// Token: 0x17002133 RID: 8499
		// (get) Token: 0x0600C9AF RID: 51631 RVA: 0x001FD317 File Offset: 0x001FB517
		public virtual float Weight
		{
			get
			{
				return this.Template.Weight;
			}
		}

		// Token: 0x17002134 RID: 8500
		// (get) Token: 0x0600C9B0 RID: 51632 RVA: 0x001FD324 File Offset: 0x001FB524
		public bool ExaminedByDefault
		{
			get
			{
				return this.Template.ExaminedByDefault || this.Template.QuestItem;
			}
		}

		// Token: 0x17002135 RID: 8501
		// (get) Token: 0x0600C9B1 RID: 51633 RVA: 0x001FD340 File Offset: 0x001FB540
		public float ExamineTime
		{
			get
			{
				return this.Template.ExamineTime;
			}
		}

		// Token: 0x17002136 RID: 8502
		// (get) Token: 0x0600C9B2 RID: 51634 RVA: 0x001FD34D File Offset: 0x001FB54D
		public bool QuestItem
		{
			get
			{
				return this.Template.QuestItem;
			}
		}

		// Token: 0x17002137 RID: 8503
		// (get) Token: 0x0600C9B3 RID: 51635 RVA: 0x001FD35A File Offset: 0x001FB55A
		public TaxonomyColor BackgroundColor
		{
			get
			{
				return this.Template.BackgroundColor;
			}
		}

		// Token: 0x17002138 RID: 8504
		// (get) Token: 0x0600C9B4 RID: 51636 RVA: 0x001FD367 File Offset: 0x001FB567
		public int StackMaxSize
		{
			get
			{
				return this.Template.StackMaxSize;
			}
		}

		// Token: 0x17002139 RID: 8505
		// (get) Token: 0x0600C9B5 RID: 51637 RVA: 0x001FD374 File Offset: 0x001FB574
		public string ItemSound
		{
			get
			{
				return this.Template.ItemSound;
			}
		}

		// Token: 0x1700213A RID: 8506
		// (get) Token: 0x0600C9B6 RID: 51638 RVA: 0x001FD381 File Offset: 0x001FB581
		public EItemDropSoundType DropSoundType
		{
			get
			{
				return this.Template.DropSoundType;
			}
		}

		// Token: 0x1700213B RID: 8507
		// (get) Token: 0x0600C9B7 RID: 51639 RVA: 0x001FD38E File Offset: 0x001FB58E
		public virtual ResourceKey Prefab
		{
			get
			{
				return this.Template.Prefab;
			}
		}

		// Token: 0x1700213C RID: 8508
		// (get) Token: 0x0600C9B8 RID: 51640 RVA: 0x001FD39B File Offset: 0x001FB59B
		public ResourceKey UsePrefab
		{
			get
			{
				return this.Template.UsePrefab;
			}
		}

		// Token: 0x1700213D RID: 8509
		// (get) Token: 0x0600C9B9 RID: 51641 RVA: 0x001FD3A8 File Offset: 0x001FB5A8
		public bool NotShownInSlot
		{
			get
			{
				return this.Template.NotShownInSlot;
			}
		}

		// Token: 0x1700213E RID: 8510
		// (get) Token: 0x0600C9BA RID: 51642 RVA: 0x001FD3B5 File Offset: 0x001FB5B5
		public bool ShownInSlot
		{
			get
			{
				return !this.NotShownInSlot;
			}
		}

		// Token: 0x1700213F RID: 8511
		// (get) Token: 0x0600C9BB RID: 51643 RVA: 0x001FD3C0 File Offset: 0x001FB5C0
		public int LootExperience
		{
			get
			{
				return this.Template.LootExperience;
			}
		}

		// Token: 0x17002140 RID: 8512
		// (get) Token: 0x0600C9BC RID: 51644 RVA: 0x001FD3CD File Offset: 0x001FB5CD
		public bool HideEntrails
		{
			get
			{
				return this.Template.HideEntrails;
			}
		}

		// Token: 0x17002141 RID: 8513
		// (get) Token: 0x0600C9BD RID: 51645 RVA: 0x001FD3DA File Offset: 0x001FB5DA
		public int ExamineExperience
		{
			get
			{
				return this.Template.ExamineExperience;
			}
		}

		// Token: 0x17002142 RID: 8514
		// (get) Token: 0x0600C9BE RID: 51646 RVA: 0x001FD3E7 File Offset: 0x001FB5E7
		public int RepairCost
		{
			get
			{
				return this.Template.RepairCost;
			}
		}

		// Token: 0x17002143 RID: 8515
		// (get) Token: 0x0600C9BF RID: 51647 RVA: 0x001FD3F4 File Offset: 0x001FB5F4
		public int RepairSpeed
		{
			get
			{
				return this.Template.RepairSpeed;
			}
		}

		// Token: 0x17002144 RID: 8516
		// (get) Token: 0x0600C9C0 RID: 51648 RVA: 0x001FD401 File Offset: 0x001FB601
		public virtual bool MergesWithChildren
		{
			get
			{
				return this.Template.MergesWithChildren;
			}
		}

		// Token: 0x17002145 RID: 8517
		// (get) Token: 0x0600C9C1 RID: 51649 RVA: 0x001FD40E File Offset: 0x001FB60E
		public virtual bool CanSellOnRagfair
		{
			get
			{
				return this.Template.CanSellOnRagfair;
			}
		}

		// Token: 0x17002146 RID: 8518
		// (get) Token: 0x0600C9C2 RID: 51650 RVA: 0x001FD41B File Offset: 0x001FB61B
		public bool CanRequireOnRagfair
		{
			get
			{
				return this.Template.CanRequireOnRagfair;
			}
		}

		// Token: 0x17002147 RID: 8519
		// (get) Token: 0x0600C9C3 RID: 51651 RVA: 0x001FD428 File Offset: 0x001FB628
		public string[] ConflictingItems
		{
			get
			{
				return this.Template.ConflictingItems;
			}
		}

		// Token: 0x17002148 RID: 8520
		// (get) Token: 0x0600C9C4 RID: 51652 RVA: 0x001FD435 File Offset: 0x001FB635
		public bool IsUnremovable
		{
			get
			{
				return this.Template.IsUnremovable;
			}
		}

		// Token: 0x17002149 RID: 8521
		// (get) Token: 0x0600C9C5 RID: 51653 RVA: 0x001FD442 File Offset: 0x001FB642
		public bool IsSpecialSlotOnly
		{
			get
			{
				return this.Template.IsSpecialSlotOnly;
			}
		}

		// Token: 0x1700214A RID: 8522
		// (get) Token: 0x0600C9C6 RID: 51654 RVA: 0x001FD44F File Offset: 0x001FB64F
		public bool CanSellOnRagfairRaidRelated
		{
			get
			{
				return this.MarkedAsSpawnedInSession;
			}
		}

		// Token: 0x1700214B RID: 8523
		// (get) Token: 0x0600C9C7 RID: 51655 RVA: 0x001FD457 File Offset: 0x001FB657
		public bool IsSecretExitRequirement
		{
			get
			{
				return this.Template.IsSecretExitRequirement;
			}
		}

		// Token: 0x1700214C RID: 8524
		// (get) Token: 0x0600C9C8 RID: 51656 RVA: 0x001FD464 File Offset: 0x001FB664
		public bool LeftHandItem
		{
			get
			{
				return this.Template.LeftHandItem;
			}
		}

		// Token: 0x1700214D RID: 8525
		// (get) Token: 0x0600C9C9 RID: 51657 RVA: 0x001FD471 File Offset: 0x001FB671
		public int? DiscardLimit { get; }

		// Token: 0x1700214E RID: 8526
		// (get) Token: 0x0600C9CA RID: 51658 RVA: 0x001FD479 File Offset: 0x001FB679
		public bool IsEmptyStack
		{
			get
			{
				return this.StackObjectsCount <= 0;
			}
		}

		// Token: 0x0600C9CB RID: 51659 RVA: 0x00554C14 File Offset: 0x00552E14
		public Item(string id, ItemTemplate template)
		{
			this.Template = template;
			this.Id = id;
			if (this.Template.DiscardLimit >= 0)
			{
				GlobalConfiguration instance = Singleton<GlobalConfiguration>.Instance;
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
			if (template.IsSecretExitRequirement)
			{
				this.Components.Add(new SecretExitRequirementComponent(this));
			}
			if (!string.IsNullOrEmpty(this.CG_Ctor()))
			{
				List<ItemAttribute> attributes = this.Attributes;
				ItemAttribute itemAttribute = new ItemAttribute(EItemAttributeId.Size);
				itemAttribute.Name = EItemAttributeId.Size.GetName();
				itemAttribute.Base = new Func<float>(Item.CG_Class2352.CG_Class2352.method_0);
				itemAttribute.StringValue = new Func<string>(this.CG_Ctor);
				itemAttribute.DisplayType = new Func<EItemAttributeDisplayType>(Item.CG_Class2352.CG_Class2352.method_1);
				attributes.Add(itemAttribute);
			}
			if (this.DiscardLimit != null)
			{
				List<ItemAttribute> attributes2 = this.Attributes;
				ItemAttribute itemAttribute2 = new ItemAttribute(EItemAttributeId.LimitedDiscard);
				itemAttribute2.Name = EItemAttributeId.LimitedDiscard.GetName();
				itemAttribute2.Base = new Func<float>(this.CG_Ctor1);
				itemAttribute2.StringValue = new Func<string>(this.CG_Ctor2);
				itemAttribute2.FullStringValue = new Func<string>(Item.CG_Class2352.CG_Class2352.method_2);
				itemAttribute2.DisplayType = new Func<EItemAttributeDisplayType>(Item.CG_Class2352.CG_Class2352.method_3);
				attributes2.Add(itemAttribute2);
			}
		}

		// Token: 0x0600C9CC RID: 51660 RVA: 0x00554E24 File Offset: 0x00553024
		public Option CheckAction([CanBeNull] ItemAddress location)
		{
			if (this.CurrentAddress == null)
			{
				return default(Option);
			}
			LockableComponent lockableComponent;
			if (!this.CheckForLockable(out lockableComponent))
			{
				return new ItemManipulator.ContainerLockedError(lockableComponent);
			}
			if (location != null && !location.Container.ParentItem.CheckForLockable(out lockableComponent))
			{
				return new ItemManipulator.ContainerLockedError(lockableComponent);
			}
			if (this.Parent != location && location != null)
			{
				IItemOwner owner = location.GetOwner();
				if (owner != null)
				{
					Option option = owner.CheckItemAction(this, location);
					if (option.Failed)
					{
						return option;
					}
				}
			}
			return this.Parent.GetOwner().CheckItemAction(this, location);
		}

		// Token: 0x0600C9CD RID: 51661 RVA: 0x00554EB8 File Offset: 0x005530B8
		public string GetSizeAttribute(int down, int up, int left, int right)
		{
			string text = string.Empty;
			if (left > 0)
			{
				text = string.Concat(new string[]
				{
					text,
					"LEFT: ".Localized(null),
					"+",
					left.ToString(),
					" "
				});
			}
			if (right > 0)
			{
				text = string.Concat(new string[]
				{
					text,
					"RIGHT: ".Localized(null),
					"+",
					right.ToString(),
					" "
				});
			}
			if (down > 0)
			{
				text = string.Concat(new string[]
				{
					text,
					"DOWN: ".Localized(null),
					"+",
					down.ToString(),
					" "
				});
			}
			if (up > 0)
			{
				text = string.Concat(new string[]
				{
					text,
					"UP: ".Localized(null),
					"+",
					up.ToString(),
					" "
				});
			}
			return text;
		}

		// Token: 0x0600C9CE RID: 51662 RVA: 0x001FD487 File Offset: 0x001FB687
		public virtual IntVec2 CalculateCellSize()
		{
			return new IntVec2(this.Width, this.Height);
		}

		// Token: 0x0600C9CF RID: 51663 RVA: 0x00554FC0 File Offset: 0x005531C0
		public IntVec2 CalculateRotatedSize(ItemRotation rotation)
		{
			IntVec2 intVec = this.CalculateCellSize();
			return new IntVec2((rotation == ItemRotation.Horizontal) ? intVec.X : intVec.Y, (rotation == ItemRotation.Horizontal) ? intVec.Y : intVec.X);
		}

		// Token: 0x0600C9D0 RID: 51664 RVA: 0x00554FFC File Offset: 0x005531FC
		public bool IsArmorMod()
		{
			ArmorComponent itemComponent = this.GetItemComponent<ArmorComponent>();
			if (itemComponent != null)
			{
				if (itemComponent.ArmorColliders.Any<EBodyPartColliderType>(new Func<EBodyPartColliderType, bool>(Item.CG_Class2352.CG_Class2352.method_4)))
				{
					return this.GetItemComponent<HelmetComponent>() == null;
				}
			}
			return false;
		}

		// Token: 0x1700214F RID: 8527
		// (get) Token: 0x0600C9D1 RID: 51665 RVA: 0x001FD49A File Offset: 0x001FB69A
		public static IEqualityComparer<Item> ItemNoHashComparer { get; } = new Item.ItemComparer();

		// Token: 0x17002150 RID: 8528
		// (get) Token: 0x0600C9D2 RID: 51666 RVA: 0x001FD4A1 File Offset: 0x001FB6A1
		public string Id { get; }

		// Token: 0x17002151 RID: 8529
		// (get) Token: 0x0600C9D3 RID: 51667 RVA: 0x001FD4A9 File Offset: 0x001FB6A9
		public virtual int Width
		{
			get
			{
				return this.Template.Width;
			}
		}

		// Token: 0x17002152 RID: 8530
		// (get) Token: 0x0600C9D4 RID: 51668 RVA: 0x001FD4B6 File Offset: 0x001FB6B6
		public virtual int Height
		{
			get
			{
				return this.Template.Height;
			}
		}

		// Token: 0x17002153 RID: 8531
		// (get) Token: 0x0600C9D5 RID: 51669 RVA: 0x001FD4C3 File Offset: 0x001FB6C3
		// (set) Token: 0x0600C9D6 RID: 51670 RVA: 0x001FD4CB File Offset: 0x001FB6CB
		[CanBeNull]
		public ItemAddress CurrentAddress { get; set; }

		// Token: 0x17002154 RID: 8532
		// (get) Token: 0x0600C9D7 RID: 51671 RVA: 0x001FD4D4 File Offset: 0x001FB6D4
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

		// Token: 0x17002155 RID: 8533
		// (get) Token: 0x0600C9D8 RID: 51672 RVA: 0x001FD4FC File Offset: 0x001FB6FC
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

		// Token: 0x17002156 RID: 8534
		// (get) Token: 0x0600C9D9 RID: 51673 RVA: 0x001FD50F File Offset: 0x001FB70F
		public virtual ItemTemplate Template { get; }

		// Token: 0x17002157 RID: 8535
		// (get) Token: 0x0600C9DA RID: 51674 RVA: 0x001FD517 File Offset: 0x001FB717
		public virtual bool IsContainer
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002158 RID: 8536
		// (get) Token: 0x0600C9DB RID: 51675 RVA: 0x001FD51A File Offset: 0x001FB71A
		public virtual bool CanBePickedUp
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17002159 RID: 8537
		// (get) Token: 0x0600C9DC RID: 51676 RVA: 0x001FD51D File Offset: 0x001FB71D
		public MongoID TemplateId
		{
			get
			{
				return this.Template._id;
			}
		}

		// Token: 0x1700215A RID: 8538
		// (get) Token: 0x0600C9DD RID: 51677 RVA: 0x001FD52A File Offset: 0x001FB72A
		public string StringTemplateId
		{
			get
			{
				return this.TemplateId;
			}
		}

		// Token: 0x1700215B RID: 8539
		// (get) Token: 0x0600C9DE RID: 51678 RVA: 0x001FD537 File Offset: 0x001FB737
		// (set) Token: 0x0600C9DF RID: 51679 RVA: 0x001FD53F File Offset: 0x001FB73F
		[DefaultValue(false)]
		[Diffable]
		public virtual bool SpawnedInSession { get; set; }

		// Token: 0x1700215C RID: 8540
		// (get) Token: 0x0600C9E0 RID: 51680 RVA: 0x001FD548 File Offset: 0x001FB748
		public virtual bool MarkedAsSpawnedInSession
		{
			get
			{
				return this.SpawnedInSession;
			}
		}

		// Token: 0x1700215D RID: 8541
		// (get) Token: 0x0600C9E1 RID: 51681 RVA: 0x001FD550 File Offset: 0x001FB750
		public virtual bool ImportantForCheckSpawnedInSession
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700215E RID: 8542
		// (get) Token: 0x0600C9E2 RID: 51682 RVA: 0x0055504C File Offset: 0x0055324C
		public bool LimitedDiscard
		{
			get
			{
				return !this.SpawnedInSession && this.DiscardLimit != null;
			}
		}

		// Token: 0x0600C9E3 RID: 51683 RVA: 0x00555074 File Offset: 0x00553274
		public void RaiseRefreshEvent(bool refreshIcon = false, bool checkMagazine = true)
		{
			IItemOwner owner = this.Owner;
			if (owner == null)
			{
				return;
			}
			owner.RaiseEvent(new RefreshItemEventArgs(this, this.Parent.Container, refreshIcon, checkMagazine));
			foreach (Item item in this.GetAllParentItems(true))
			{
				owner.RaiseEvent(new RefreshItemEventArgs(item, item.Parent.Container, refreshIcon, checkMagazine));
			}
		}

		// Token: 0x0600C9E4 RID: 51684 RVA: 0x001FD553 File Offset: 0x001FB753
		public T GetTemplate<T>() where T : ItemTemplate
		{
			return (T)((object)this.Template);
		}

		// Token: 0x0600C9E5 RID: 51685 RVA: 0x001FD560 File Offset: 0x001FB760
		public bool TryGetItemComponent<T>(out T component) where T : class, IItemComponent
		{
			component = this.GetItemComponent<T>();
			return component != null;
		}

		// Token: 0x0600C9E6 RID: 51686 RVA: 0x005550FC File Offset: 0x005532FC
		public bool ComponentsEqual<T>(Item item, Func<T, T, bool> comparator) where T : class, IItemComponent
		{
			T t;
			T t2;
			return this.TryGetItemComponent<T>(out t) == item.TryGetItemComponent<T>(out t2) && (t == null || comparator(t, t2));
		}

		// Token: 0x0600C9E7 RID: 51687 RVA: 0x00555130 File Offset: 0x00553330
		[CanBeNull]
		public T GetItemComponent<T>() where T : class, IItemComponent
		{
			foreach (IItemComponent itemComponent in this.Components)
			{
				T t = itemComponent as T;
				if (t != null)
				{
					return t;
				}
			}
			foreach (IItemComponent itemComponent2 in this.Template.GetReadonlyComponents())
			{
				T t2 = itemComponent2 as T;
				if (t2 != null)
				{
					return t2;
				}
			}
			return default(T);
		}

		// Token: 0x0600C9E8 RID: 51688 RVA: 0x005551F8 File Offset: 0x005533F8
		public virtual ItemInfo GetInfo()
		{
			IntVec2 intVec = this.CalculateCellSize();
			return new ItemInfo(this.Id, intVec.X, intVec.Y, this.TotalWeight, this.GetHashSum());
		}

		// Token: 0x0600C9E9 RID: 51689 RVA: 0x00555234 File Offset: 0x00553434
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

		// Token: 0x0600C9EA RID: 51690 RVA: 0x00555290 File Offset: 0x00553490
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

		// Token: 0x0600C9EB RID: 51691 RVA: 0x001FD57C File Offset: 0x001FB77C
		public virtual int GetHashSum()
		{
			return (16 + this.StackObjectsCount) * 23 + this.Id.GetHashCode();
		}

		// Token: 0x0600C9EC RID: 51692 RVA: 0x001FD596 File Offset: 0x001FB796
		[CanBeNull]
		public virtual Magazine GetCurrentMagazine()
		{
			return null;
		}

		// Token: 0x0600C9ED RID: 51693 RVA: 0x00555308 File Offset: 0x00553508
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
			if (!this.ComponentsEqual<DogtagComponent>(item, new Func<DogtagComponent, DogtagComponent, bool>(Item.CG_Class2352.CG_Class2352.method_5)))
			{
				return false;
			}
			if (!this.ComponentsEqual<RepairableComponent>(item, new Func<RepairableComponent, RepairableComponent, bool>(Item.CG_Class2352.CG_Class2352.method_6)))
			{
				return false;
			}
			if (!this.ComponentsEqual<MedKitComponent>(item, new Func<MedKitComponent, MedKitComponent, bool>(Item.CG_Class2352.CG_Class2352.method_7)))
			{
				return false;
			}
			if (!this.ComponentsEqual<FoodDrinkComponent>(item, new Func<FoodDrinkComponent, FoodDrinkComponent, bool>(Item.CG_Class2352.CG_Class2352.method_8)))
			{
				return false;
			}
			if (!this.ComponentsEqual<KeyComponent>(item, new Func<KeyComponent, KeyComponent, bool>(Item.CG_Class2352.CG_Class2352.method_9)))
			{
				return false;
			}
			if (!this.ComponentsEqual<ResourceComponent>(item, new Func<ResourceComponent, ResourceComponent, bool>(Item.CG_Class2352.CG_Class2352.method_10)))
			{
				return false;
			}
			if (!this.ComponentsEqual<SideEffectComponent>(item, new Func<SideEffectComponent, SideEffectComponent, bool>(Item.CG_Class2352.CG_Class2352.method_11)))
			{
				return false;
			}
			if (!this.ComponentsEqual<RepairKitComponent>(item, new Func<RepairKitComponent, RepairKitComponent, bool>(Item.CG_Class2352.CG_Class2352.method_12)))
			{
				return false;
			}
			if (!this.ComponentsEqual<BuffComponent>(item, new Func<BuffComponent, BuffComponent, bool>(Item.CG_Class2352.CG_Class2352.method_13)))
			{
				return false;
			}
			ContainerCollection containerCollection = this as ContainerCollection;
			if (containerCollection == null)
			{
				return true;
			}
			ContainerCollection containerCollection2 = item as ContainerCollection;
			if (containerCollection2 == null)
			{
				return false;
			}
			Item[] array = containerCollection.Containers.SelectMany<IContainer, Item>(new Func<IContainer, IEnumerable<Item>>(Item.CG_Class2352.CG_Class2352.method_14)).ToArray<Item>();
			Item[] array2 = containerCollection2.Containers.SelectMany<IContainer, Item>(new Func<IContainer, IEnumerable<Item>>(Item.CG_Class2352.CG_Class2352.method_15)).ToArray<Item>();
			if (array.Length != array2.Length)
			{
				return false;
			}
			int num = array.Intersect<Item>(array2, Item.ItemNoHashComparer).Count<Item>();
			return array.Length == num;
		}

		// Token: 0x1700215F RID: 8543
		// (get) Token: 0x0600C9EE RID: 51694 RVA: 0x001FD599 File Offset: 0x001FB799
		public bool CanBeRagfairForbidden
		{
			get
			{
				return this.GetItemComponent<RepairableComponent>() == null && this.GetItemComponent<MedKitComponent>() == null && this.GetItemComponent<FoodDrinkComponent>() == null;
			}
		}

		// Token: 0x0600C9EF RID: 51695 RVA: 0x00555548 File Offset: 0x00553748
		public void UpdateAttributes()
		{
			foreach (ItemAttribute itemAttribute in this.Attributes)
			{
				itemAttribute.Update();
			}
		}

		// Token: 0x17002160 RID: 8544
		// (get) Token: 0x0600C9F0 RID: 51696 RVA: 0x001FD5BA File Offset: 0x001FB7BA
		public virtual IEnumerable<EItemInfoButton> ItemInteractionButtons
		{
			get
			{
				IEnumerator<EItemInfoButton> enumerator = Item._itemInteractions.GetEnumerator();
				for (;;)
				{
					try
					{
						IL_006C:
						if (!enumerator.MoveNext())
						{
							break;
						}
						goto IL_00D0;
						IL_0064:
						goto IL_006C;
					}
					finally
					{
						if (enumerator != null)
						{
							enumerator.Dispose();
						}
					}
					break;
					IL_00D0:
					EItemInfoButton eitemInfoButton = enumerator.Current;
					yield return eitemInfoButton;
					goto IL_0064;
				}
				enumerator = null;
				ArmorHolderComponent armorHolderComponent;
				if (this.GetItemComponent<RepairableComponent>() != null)
				{
					yield return EItemInfoButton.Repair;
				}
				else if (this.TryGetItemComponent<ArmorHolderComponent>(out armorHolderComponent) && armorHolderComponent.ArmorPlates.Any<ArmorPlate>())
				{
					yield return EItemInfoButton.Repair;
				}
				if (this.GetItemComponent<MapComponent>() != null)
				{
					yield return EItemInfoButton.ViewMap;
				}
				if (this.GetItemComponentsInChildren<TogglableComponent>(true).Any<TogglableComponent>() && (this.GetItemComponent<FaceShieldComponent>() == null || this.GetItemComponent<HelmetComponent>() != null))
				{
					yield return EItemInfoButton.TurnOn;
					yield return EItemInfoButton.TurnOff;
				}
				if (this.GetItemComponentsInChildren<FoldableComponent>(true).Any<FoldableComponent>())
				{
					yield return EItemInfoButton.Fold;
					yield return EItemInfoButton.Unfold;
				}
				if (this.GetItemComponent<DogtagComponent>() != null && this.Owner is OfflineInventoryController)
				{
					yield return EItemInfoButton.WatchProfile;
				}
				yield break;
				yield break;
			}
		}

		// Token: 0x0600C9F1 RID: 51697 RVA: 0x0055559C File Offset: 0x0055379C
		public void CreateAttributesFromDictionary<TEnum, TSpecification>(Dictionary<TEnum, TSpecification> specifications, EItemAttributeDisplayType displayType, EItemAttributeLabelVariations variation, string postfix = "") where TEnum : Enum where TSpecification : ISpecification
		{
			Item.CG_CreateAttributesFromDictionary<TEnum, TSpecification> cg_CreateAttributesFromDictionary = new Item.CG_CreateAttributesFromDictionary<TEnum, TSpecification>();
			cg_CreateAttributesFromDictionary.postfix = postfix;
			cg_CreateAttributesFromDictionary.displayType = displayType;
			cg_CreateAttributesFromDictionary.variation = variation;
			this.Attributes.AddRange(specifications.Select<KeyValuePair<TEnum, TSpecification>, ItemAttribute>(new Func<KeyValuePair<TEnum, TSpecification>, ItemAttribute>(cg_CreateAttributesFromDictionary.method_0)));
		}

		// Token: 0x0600C9F2 RID: 51698 RVA: 0x001FD5CA File Offset: 0x001FB7CA
		public void SafelyAddAttributeToList(ItemAttribute itemAttribute)
		{
			if (itemAttribute.Base() != 0f)
			{
				this.Attributes.Add(itemAttribute);
			}
		}

		// Token: 0x0600C9F3 RID: 51699 RVA: 0x005555E4 File Offset: 0x005537E4
		public void AddOrReplaceAttribute(ItemAttribute itemAttribute, bool ignoreZero = false)
		{
			Item.CG_AddOrReplaceAttribute cg_AddOrReplaceAttribute = new Item.CG_AddOrReplaceAttribute();
			cg_AddOrReplaceAttribute.itemAttribute = itemAttribute;
			if (ignoreZero && cg_AddOrReplaceAttribute.itemAttribute.Base() == 0f)
			{
				return;
			}
			ItemAttribute itemAttribute2 = this.Attributes.FirstOrDefault<ItemAttribute>(new Func<ItemAttribute, bool>(cg_AddOrReplaceAttribute.method_0));
			if (itemAttribute2 != null)
			{
				this.Attributes.Remove(itemAttribute2);
			}
			this.Attributes.Add(cg_AddOrReplaceAttribute.itemAttribute);
		}

		// Token: 0x0600C9F4 RID: 51700 RVA: 0x00555654 File Offset: 0x00553854
		public IEnumerable<Item> GetAllVisibleItems()
		{
			List<Item> list = new List<Item>();
			Item.TraverseTree(this, list, new Func<Item, IContainer, bool>(Item.CG_Class2352.CG_Class2352.method_16));
			return list;
		}

		// Token: 0x0600C9F5 RID: 51701 RVA: 0x00555690 File Offset: 0x00553890
		public static void TraverseTree(Item item, ICollection<Item> list, Func<Item, IContainer, bool> weHaveToGoDeeper)
		{
			Item.CG_TraverseTree cg_TraverseTree = new Item.CG_TraverseTree();
			cg_TraverseTree.weHaveToGoDeeper = weHaveToGoDeeper;
			cg_TraverseTree.item = item;
			list.Add(cg_TraverseTree.item);
			ContainerCollection containerCollection = cg_TraverseTree.item as ContainerCollection;
			if (containerCollection == null)
			{
				return;
			}
			IEnumerable<IContainer> containers = containerCollection.Containers;
			Func<IContainer, bool> func;
			if ((func = cg_TraverseTree.func_0) == null)
			{
				func = (cg_TraverseTree.func_0 = new Func<IContainer, bool>(cg_TraverseTree.method_0));
			}
			foreach (Item item2 in containers.Where<IContainer>(func).SelectMany<IContainer, Item>(new Func<IContainer, IEnumerable<Item>>(Item.CG_Class2352.CG_Class2352.method_17)))
			{
				Item.TraverseTree(item2, list, cg_TraverseTree.weHaveToGoDeeper);
			}
		}

		// Token: 0x0600C9F6 RID: 51702 RVA: 0x0055575C File Offset: 0x0055395C
		public void CreateAttributesFromDictionary<TEnum>(Dictionary<TEnum, DamageEffectSpecification> specifications, EItemAttributeDisplayType displayType) where TEnum : Enum
		{
			Item.CG_CreateAttributesFromDictionary2<TEnum> cg_CreateAttributesFromDictionary = new Item.CG_CreateAttributesFromDictionary2<TEnum>();
			cg_CreateAttributesFromDictionary.displayType = displayType;
			using (Dictionary<TEnum, DamageEffectSpecification>.Enumerator enumerator = specifications.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Item.CG_CreateAttributesFromDictionary1<TEnum> cg_CreateAttributesFromDictionary2 = new Item.CG_CreateAttributesFromDictionary1<TEnum>();
					KeyValuePair<TEnum, DamageEffectSpecification> keyValuePair = enumerator.Current;
					TEnum tenum;
					DamageEffectSpecification damageEffectSpecification;
					keyValuePair.Deconstruct(out tenum, out damageEffectSpecification);
					TEnum tenum2 = tenum;
					cg_CreateAttributesFromDictionary2.spec = damageEffectSpecification;
					Item.CG_CreateAttributesFromDictionary<TEnum> cg_CreateAttributesFromDictionary3 = new Item.CG_CreateAttributesFromDictionary<TEnum>();
					cg_CreateAttributesFromDictionary3.CG_CreateAttributesFromDictionary1 = cg_CreateAttributesFromDictionary2;
					if (Item._replacements.TryGetValue(tenum2, out cg_CreateAttributesFromDictionary3.replacement))
					{
						List<ItemAttribute> attributes = this.Attributes;
						ItemAttribute itemAttribute = new ItemAttribute(tenum2);
						itemAttribute.Name = cg_CreateAttributesFromDictionary3.replacement;
						Func<EItemAttributeDisplayType> func;
						if ((func = cg_CreateAttributesFromDictionary.func_0) == null)
						{
							func = (cg_CreateAttributesFromDictionary.func_0 = new Func<EItemAttributeDisplayType>(cg_CreateAttributesFromDictionary.method_0));
						}
						itemAttribute.DisplayType = func;
						itemAttribute.StringValue = new Func<string>(cg_CreateAttributesFromDictionary3.CG_CreateAttributesFromDictionary1.method_0);
						itemAttribute.FullStringValue = new Func<string>(cg_CreateAttributesFromDictionary3.method_0);
						attributes.Add(itemAttribute);
					}
				}
			}
		}

		// Token: 0x0600C9F7 RID: 51703 RVA: 0x00555874 File Offset: 0x00553A74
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

		// Token: 0x0600C9F8 RID: 51704 RVA: 0x001FD5EA File Offset: 0x001FB7EA
		public bool IsSameItem(Item other)
		{
			return other.TemplateId == this.TemplateId && other.Id != this.Id && other.SpawnedInSession == this.SpawnedInSession;
		}

		// Token: 0x0600C9FA RID: 51706 RVA: 0x001FD622 File Offset: 0x001FB822
		[CompilerGenerated]
		public string CG_Ctor()
		{
			return this.GetSizeAttribute(this.Template.ExtraSizeDown, this.Template.ExtraSizeUp, this.Template.ExtraSizeLeft, this.Template.ExtraSizeRight);
		}

		// Token: 0x0600C9FB RID: 51707 RVA: 0x00555A08 File Offset: 0x00553C08
		[CompilerGenerated]
		public float CG_Ctor1()
		{
			return (float)this.DiscardLimit.Value;
		}

		// Token: 0x0600C9FC RID: 51708 RVA: 0x00555A24 File Offset: 0x00553C24
		[CompilerGenerated]
		public string CG_Ctor2()
		{
			int? discardLimit = this.DiscardLimit;
			if (!((discardLimit.GetValueOrDefault() == 0) & (discardLimit != null)))
			{
				return "> " + this.DiscardLimit.ToString();
			}
			return string.Empty;
		}

		// Token: 0x04009E0A RID: 40458
		public bool UnlimitedCount;

		// Token: 0x04009E0B RID: 40459
		public int BuyRestrictionMax;

		// Token: 0x04009E0C RID: 40460
		[DefaultValue(0)]
		[Diffable]
		public int BuyRestrictionCurrent;

		// Token: 0x04009E0D RID: 40461
		[DefaultValue(1)]
		[Diffable]
		public int StackObjectsCount = 1;

		// Token: 0x04009E0E RID: 40462
		public int Version;

		// Token: 0x04009E11 RID: 40465
		[CanBeNull]
		public ItemAddress OriginalAddress;

		// Token: 0x04009E12 RID: 40466
		[NonSerialized]
		public List<IItemComponent> Components = new List<IItemComponent>();

		// Token: 0x04009E13 RID: 40467
		[NonSerialized]
		public string _toStringCache;

		// Token: 0x04009E15 RID: 40469
		[NonSerialized]
		public readonly BindableEvent<Item> ChildrenChanged = new BindableEvent<Item>();

		// Token: 0x04009E18 RID: 40472
		[Diffable]
		[DefaultValue(EItemPinLockState.Free)]
		public EItemPinLockState PinLockState;

		// Token: 0x04009E19 RID: 40473
		public List<ItemAttribute> Attributes = new List<ItemAttribute>();

		// Token: 0x04009E1A RID: 40474
		[NonSerialized]
		public static IEnumerable<EItemInfoButton> _itemInteractions = new List<EItemInfoButton>
		{
			EItemInfoButton.Inspect,
			EItemInfoButton.Examine,
			EItemInfoButton.TopUp,
			EItemInfoButton.Insure,
			EItemInfoButton.Uncover,
			EItemInfoButton.Overlook,
			EItemInfoButton.AddOffer,
			EItemInfoButton.FilterSearch,
			EItemInfoButton.LinkedSearch,
			EItemInfoButton.NeededSearch,
			EItemInfoButton.AddToFavorites,
			EItemInfoButton.RemoveFromFavorites,
			EItemInfoButton.AddToWishlist,
			EItemInfoButton.SetPin,
			EItemInfoButton.SetLock,
			EItemInfoButton.SetUnPin,
			EItemInfoButton.SetUnLock,
			EItemInfoButton.Discard
		};

		// Token: 0x04009E1B RID: 40475
		[NonSerialized]
		public static Dictionary<Enum, string> _replacements = new Dictionary<Enum, string>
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

		// Token: 0x0200310D RID: 12557
		public class ItemComparer : IEqualityComparer<Item>
		{
			// Token: 0x06013F0D RID: 81677 RVA: 0x00250B83 File Offset: 0x0024ED83
			public bool Equals(Item x, Item y)
			{
				return x == y || (x != null && y != null && x.Compare(y));
			}

			// Token: 0x06013F0E RID: 81678 RVA: 0x00250B9C File Offset: 0x0024ED9C
			public int GetHashCode(Item obj)
			{
				return 0;
			}
		}

		// Token: 0x0200310E RID: 12558
		[CompilerGenerated]
		[Serializable]
		public class CG_Class2352
		{
			// Token: 0x06013F12 RID: 81682 RVA: 0x00250BBB File Offset: 0x0024EDBB
			public float method_0()
			{
				return 0f;
			}

			// Token: 0x06013F13 RID: 81683 RVA: 0x00250BC2 File Offset: 0x0024EDC2
			public EItemAttributeDisplayType method_1()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013F14 RID: 81684 RVA: 0x00250BC5 File Offset: 0x0024EDC5
			public string method_2()
			{
				return (EItemAttributeId.LimitedDiscard.GetName() + "/ToolTip").Localized(null);
			}

			// Token: 0x06013F15 RID: 81685 RVA: 0x00250BDE File Offset: 0x0024EDDE
			public EItemAttributeDisplayType method_3()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013F16 RID: 81686 RVA: 0x00250BE1 File Offset: 0x0024EDE1
			public bool method_4(EBodyPartColliderType collider)
			{
				return collider.IsHeadCollider();
			}

			// Token: 0x06013F17 RID: 81687 RVA: 0x00250BE9 File Offset: 0x0024EDE9
			public bool method_5(DogtagComponent comp1, DogtagComponent comp2)
			{
				return false;
			}

			// Token: 0x06013F18 RID: 81688 RVA: 0x00250BEC File Offset: 0x0024EDEC
			public bool method_6(RepairableComponent comp1, RepairableComponent comp2)
			{
				return comp1.MaxDurability.ApproxEquals(comp2.MaxDurability) && comp1.Durability.ApproxEquals(comp2.Durability);
			}

			// Token: 0x06013F19 RID: 81689 RVA: 0x00250C14 File Offset: 0x0024EE14
			public bool method_7(MedKitComponent comp1, MedKitComponent comp2)
			{
				return comp1.MaxHpResource == comp2.MaxHpResource && comp1.HpResource.ApproxEquals(comp2.HpResource);
			}

			// Token: 0x06013F1A RID: 81690 RVA: 0x00250C37 File Offset: 0x0024EE37
			public bool method_8(FoodDrinkComponent comp1, FoodDrinkComponent comp2)
			{
				return comp1.MaxResource.ApproxEquals(comp2.MaxResource) && comp1.HpPercent.ApproxEquals(comp2.HpPercent);
			}

			// Token: 0x06013F1B RID: 81691 RVA: 0x00250C5F File Offset: 0x0024EE5F
			public bool method_9(KeyComponent comp1, KeyComponent comp2)
			{
				return comp1.NumberOfUsages == comp2.NumberOfUsages;
			}

			// Token: 0x06013F1C RID: 81692 RVA: 0x00250C6F File Offset: 0x0024EE6F
			public bool method_10(ResourceComponent comp1, ResourceComponent comp2)
			{
				return comp1.Value.ApproxEquals(comp2.Value);
			}

			// Token: 0x06013F1D RID: 81693 RVA: 0x00250C82 File Offset: 0x0024EE82
			public bool method_11(SideEffectComponent comp1, SideEffectComponent comp2)
			{
				return comp1.Value.ApproxEquals(comp2.Value);
			}

			// Token: 0x06013F1E RID: 81694 RVA: 0x00250C95 File Offset: 0x0024EE95
			public bool method_12(RepairKitComponent comp1, RepairKitComponent comp2)
			{
				return comp1.Resource.ApproxEquals(comp2.Resource);
			}

			// Token: 0x06013F1F RID: 81695 RVA: 0x006DDC30 File Offset: 0x006DBE30
			public bool method_13(BuffComponent comp1, BuffComponent comp2)
			{
				return comp1.Value.ApproxEquals(comp2.Value) && comp1.BuffType == comp2.BuffType && comp1.Rarity == comp2.Rarity && comp1.ThresholdDurability.ApproxEquals(comp2.ThresholdDurability);
			}

			// Token: 0x06013F20 RID: 81696 RVA: 0x00250CA8 File Offset: 0x0024EEA8
			public IEnumerable<Item> method_14(IContainer x)
			{
				return x.Items;
			}

			// Token: 0x06013F21 RID: 81697 RVA: 0x00250CB0 File Offset: 0x0024EEB0
			public IEnumerable<Item> method_15(IContainer x)
			{
				return x.Items;
			}

			// Token: 0x06013F22 RID: 81698 RVA: 0x00250CB8 File Offset: 0x0024EEB8
			public bool method_16(Item item, IContainer container)
			{
				return !item.HideEntrails;
			}

			// Token: 0x06013F23 RID: 81699 RVA: 0x00250CC3 File Offset: 0x0024EEC3
			public IEnumerable<Item> method_17(IContainer container)
			{
				return container.Items;
			}

			// Token: 0x04010A3D RID: 68157
			public static readonly Item.CG_Class2352 CG_Class2352 = new Item.CG_Class2352();

			// Token: 0x04010A3E RID: 68158
			public static Func<float> func_0;

			// Token: 0x04010A3F RID: 68159
			public static Func<EItemAttributeDisplayType> func_1;

			// Token: 0x04010A40 RID: 68160
			public static Func<string> func_2;

			// Token: 0x04010A41 RID: 68161
			public static Func<EItemAttributeDisplayType> func_3;

			// Token: 0x04010A42 RID: 68162
			public static Func<EBodyPartColliderType, bool> func_4;

			// Token: 0x04010A43 RID: 68163
			public static Func<DogtagComponent, DogtagComponent, bool> func_5;

			// Token: 0x04010A44 RID: 68164
			public static Func<RepairableComponent, RepairableComponent, bool> func_6;

			// Token: 0x04010A45 RID: 68165
			public static Func<MedKitComponent, MedKitComponent, bool> func_7;

			// Token: 0x04010A46 RID: 68166
			public static Func<FoodDrinkComponent, FoodDrinkComponent, bool> func_8;

			// Token: 0x04010A47 RID: 68167
			public static Func<KeyComponent, KeyComponent, bool> func_9;

			// Token: 0x04010A48 RID: 68168
			public static Func<ResourceComponent, ResourceComponent, bool> func_10;

			// Token: 0x04010A49 RID: 68169
			public static Func<SideEffectComponent, SideEffectComponent, bool> func_11;

			// Token: 0x04010A4A RID: 68170
			public static Func<RepairKitComponent, RepairKitComponent, bool> func_12;

			// Token: 0x04010A4B RID: 68171
			public static Func<BuffComponent, BuffComponent, bool> func_13;

			// Token: 0x04010A4C RID: 68172
			public static Func<IContainer, IEnumerable<Item>> func_14;

			// Token: 0x04010A4D RID: 68173
			public static Func<IContainer, IEnumerable<Item>> func_15;

			// Token: 0x04010A4E RID: 68174
			public static Func<Item, IContainer, bool> func_16;

			// Token: 0x04010A4F RID: 68175
			public static Func<IContainer, IEnumerable<Item>> func_17;
		}

		// Token: 0x0200310F RID: 12559
		[CompilerGenerated]
		public class CG_CreateAttributesFromDictionary<T, U> where T : Enum where U : ISpecification
		{
			// Token: 0x06013F25 RID: 81701 RVA: 0x006DDC80 File Offset: 0x006DBE80
			public ItemAttribute method_0(KeyValuePair<T, U> spec)
			{
				Item.CG_Class2354<T, U> cg_Class = new Item.CG_Class2354<T, U>();
				cg_Class.CG_CreateAttributesFromDictionary = this;
				cg_Class.spec = spec;
				ItemAttribute itemAttribute = new ItemAttribute(cg_Class.spec.Key);
				T key = cg_Class.spec.Key;
				itemAttribute.Name = key.ToString();
				itemAttribute.Base = new Func<float>(cg_Class.method_0);
				itemAttribute.StringValue = new Func<string>(cg_Class.method_1);
				Func<EItemAttributeDisplayType> func;
				if ((func = this.func_0) == null)
				{
					func = (this.func_0 = new Func<EItemAttributeDisplayType>(this.method_1));
				}
				itemAttribute.DisplayType = func;
				itemAttribute.FullStringValue = new Func<string>(cg_Class.method_2);
				itemAttribute.LabelVariations = this.variation;
				return itemAttribute;
			}

			// Token: 0x06013F26 RID: 81702 RVA: 0x00250CD3 File Offset: 0x0024EED3
			public EItemAttributeDisplayType method_1()
			{
				return this.displayType;
			}

			// Token: 0x04010A50 RID: 68176
			public string postfix;

			// Token: 0x04010A51 RID: 68177
			public EItemAttributeDisplayType displayType;

			// Token: 0x04010A52 RID: 68178
			public EItemAttributeLabelVariations variation;

			// Token: 0x04010A53 RID: 68179
			public Func<EItemAttributeDisplayType> func_0;
		}

		// Token: 0x02003110 RID: 12560
		[CompilerGenerated]
		public class CG_Class2354<T, U> where T : Enum where U : ISpecification
		{
			// Token: 0x06013F28 RID: 81704 RVA: 0x006DDD3C File Offset: 0x006DBF3C
			public float method_0()
			{
				U value = this.spec.Value;
				return value.Value;
			}

			// Token: 0x06013F29 RID: 81705 RVA: 0x006DDD64 File Offset: 0x006DBF64
			public string method_1()
			{
				U value = this.spec.Value;
				return value.GetStringValue(this.CG_CreateAttributesFromDictionary.postfix);
			}

			// Token: 0x06013F2A RID: 81706 RVA: 0x006DDD98 File Offset: 0x006DBF98
			public string method_2()
			{
				U value = this.spec.Value;
				T key = this.spec.Key;
				return value.GetFullStringValue(key.ToString());
			}

			// Token: 0x04010A54 RID: 68180
			public KeyValuePair<T, U> spec;

			// Token: 0x04010A55 RID: 68181
			public Item.CG_CreateAttributesFromDictionary<T, U> CG_CreateAttributesFromDictionary;
		}

		// Token: 0x02003111 RID: 12561
		[CompilerGenerated]
		public class CG_AddOrReplaceAttribute
		{
			// Token: 0x06013F2C RID: 81708 RVA: 0x00250CEB File Offset: 0x0024EEEB
			public bool method_0(ItemAttribute attr)
			{
				return attr.Id.Equals(this.itemAttribute.Id);
			}

			// Token: 0x04010A56 RID: 68182
			public ItemAttribute itemAttribute;
		}

		// Token: 0x02003112 RID: 12562
		[CompilerGenerated]
		public class CG_TraverseTree
		{
			// Token: 0x06013F2E RID: 81710 RVA: 0x00250D0B File Offset: 0x0024EF0B
			public bool method_0(IContainer container)
			{
				return this.weHaveToGoDeeper(this.item, container);
			}

			// Token: 0x04010A57 RID: 68183
			public Func<Item, IContainer, bool> weHaveToGoDeeper;

			// Token: 0x04010A58 RID: 68184
			public Item item;

			// Token: 0x04010A59 RID: 68185
			public Func<IContainer, bool> func_0;
		}

		// Token: 0x02003113 RID: 12563
		[CompilerGenerated]
		public class CG_CreateAttributesFromDictionary2<T> where T : Enum
		{
			// Token: 0x06013F30 RID: 81712 RVA: 0x00250D27 File Offset: 0x0024EF27
			public EItemAttributeDisplayType method_0()
			{
				return this.displayType;
			}

			// Token: 0x04010A5A RID: 68186
			public EItemAttributeDisplayType displayType;

			// Token: 0x04010A5B RID: 68187
			public Func<EItemAttributeDisplayType> func_0;
		}

		// Token: 0x02003114 RID: 12564
		[CompilerGenerated]
		public class CG_CreateAttributesFromDictionary1<T> where T : Enum
		{
			// Token: 0x06013F32 RID: 81714 RVA: 0x00250D37 File Offset: 0x0024EF37
			public string method_0()
			{
				return this.spec.GetStringValue("");
			}

			// Token: 0x04010A5C RID: 68188
			public DamageEffectSpecification spec;
		}

		// Token: 0x02003115 RID: 12565
		[CompilerGenerated]
		public class CG_CreateAttributesFromDictionary<T> where T : Enum
		{
			// Token: 0x06013F34 RID: 81716 RVA: 0x00250D51 File Offset: 0x0024EF51
			public string method_0()
			{
				return this.CG_CreateAttributesFromDictionary1.spec.GetFullStringValue(this.replacement);
			}

			// Token: 0x04010A5D RID: 68189
			public string replacement;

			// Token: 0x04010A5E RID: 68190
			public Item.CG_CreateAttributesFromDictionary1<T> CG_CreateAttributesFromDictionary1;
		}
	}
}

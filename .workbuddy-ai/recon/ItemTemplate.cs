using System;
using System.Collections.Generic;
using System.Linq;
using Comfort.Common;
using JetBrains.Annotations;
using JsonType;
using Newtonsoft.Json;

namespace EFT.InventoryLogic
{
	// Token: 0x02002119 RID: 8473
	public class ItemTemplate : IItemTemplate, IAnimationVariantsComponentTemplate, IUnlootableComponentTemplate
	{
		// Token: 0x17001B66 RID: 7014
		// (get) Token: 0x0600C2D7 RID: 49879 RVA: 0x00341A8F File Offset: 0x0033FC8F
		public string ShortNameLocalizationKey
		{
			get
			{
				return this._id + " ShortName";
			}
		}

		// Token: 0x17001B67 RID: 7015
		// (get) Token: 0x0600C2D8 RID: 49880 RVA: 0x00341AA1 File Offset: 0x0033FCA1
		public string NameLocalizationKey
		{
			get
			{
				return this._id + " Name";
			}
		}

		// Token: 0x17001B68 RID: 7016
		// (get) Token: 0x0600C2D9 RID: 49881 RVA: 0x00341AB3 File Offset: 0x0033FCB3
		public string DescriptionLocalizationKey
		{
			get
			{
				return this._id + " Description";
			}
		}

		// Token: 0x17001B69 RID: 7017
		// (get) Token: 0x0600C2DA RID: 49882 RVA: 0x00341AC5 File Offset: 0x0033FCC5
		public virtual IEnumerable<ResourceKey> AllResources
		{
			get
			{
				if (string.IsNullOrEmpty(this.Prefab.path))
				{
					yield break;
				}
				yield return this.Prefab;
				if (string.IsNullOrEmpty(this.UsePrefab.path))
				{
					yield break;
				}
				yield return this.UsePrefab;
				yield break;
			}
		}

		// Token: 0x17001B6A RID: 7018
		// (get) Token: 0x0600C2DB RID: 49883 RVA: 0x00341AD8 File Offset: 0x0033FCD8
		public ExtraSize ExtraSize
		{
			get
			{
				return new ExtraSize
				{
					Left = (this.ExtraSizeForceAdd ? 0 : this.ExtraSizeLeft),
					Right = (this.ExtraSizeForceAdd ? 0 : this.ExtraSizeRight),
					Up = (this.ExtraSizeForceAdd ? 0 : this.ExtraSizeUp),
					Down = (this.ExtraSizeForceAdd ? 0 : this.ExtraSizeDown),
					ForcedLeft = (this.ExtraSizeForceAdd ? this.ExtraSizeLeft : 0),
					ForcedRight = (this.ExtraSizeForceAdd ? this.ExtraSizeRight : 0),
					ForcedUp = (this.ExtraSizeForceAdd ? this.ExtraSizeUp : 0),
					ForcedDown = (this.ExtraSizeForceAdd ? this.ExtraSizeDown : 0)
				};
			}
		}

		// Token: 0x17001B6B RID: 7019
		// (get) Token: 0x0600C2DC RID: 49884 RVA: 0x00341BAE File Offset: 0x0033FDAE
		string IUnlootableComponentTemplate.SlotName
		{
			get
			{
				return this.UnlootableFromSlot;
			}
		}

		// Token: 0x17001B6C RID: 7020
		// (get) Token: 0x0600C2DD RID: 49885 RVA: 0x00341BB6 File Offset: 0x0033FDB6
		EPlayerSideMask IUnlootableComponentTemplate.Side
		{
			get
			{
				return this.UnlootableFromSide;
			}
		}

		// Token: 0x17001B6D RID: 7021
		// (get) Token: 0x0600C2DE RID: 49886 RVA: 0x00341BBE File Offset: 0x0033FDBE
		int IAnimationVariantsComponentTemplate.AnimationVariantsNumber
		{
			get
			{
				return this.AnimationVariantsNumber;
			}
		}

		// Token: 0x17001B6E RID: 7022
		// (get) Token: 0x0600C2DF RID: 49887 RVA: 0x00341BC8 File Offset: 0x0033FDC8
		[JsonIgnore]
		public ItemTemplate[] CompatibleItems
		{
			get
			{
				if (this._compatibleItems != null)
				{
					return this._compatibleItems;
				}
				Dictionary<ItemTemplate, ItemTemplate[]> dictionary = new Dictionary<ItemTemplate, ItemTemplate[]>();
				IEnumerable<ItemTemplate> allCompatibleTemplates = GClass1118.GetAllCompatibleTemplates(new ItemTemplate[] { Singleton<ItemFactory>.Instance.ItemTemplates[this._id] }, dictionary);
				this._compatibleItems = allCompatibleTemplates.ToArray<ItemTemplate>();
				return this._compatibleItems;
			}
		}

		// Token: 0x17001B6F RID: 7023
		// (get) Token: 0x0600C2E0 RID: 49888 RVA: 0x00341C21 File Offset: 0x0033FE21
		[JsonIgnore]
		public IReadOnlyList<ItemTemplate> Children
		{
			get
			{
				return this._children;
			}
		}

		// Token: 0x17001B70 RID: 7024
		// (get) Token: 0x0600C2E1 RID: 49889 RVA: 0x00341C29 File Offset: 0x0033FE29
		// (set) Token: 0x0600C2E2 RID: 49890 RVA: 0x00341C31 File Offset: 0x0033FE31
		[JsonIgnore]
		public ItemTemplate Parent { get; private set; }

		// Token: 0x0600C2E3 RID: 49891 RVA: 0x00014C31 File Offset: 0x00012E31
		public virtual void OnInit()
		{
		}

		// Token: 0x0600C2E4 RID: 49892 RVA: 0x00341C3A File Offset: 0x0033FE3A
		public void AddChild(ItemTemplate template)
		{
			if (this._children == null)
			{
				this._children = new List<ItemTemplate>(3);
			}
			this._children.Add(template);
			template.Parent = this;
		}

		// Token: 0x0600C2E5 RID: 49893 RVA: 0x00341C64 File Offset: 0x0033FE64
		public bool IsChildOf(string parentTemplateId)
		{
			for (ItemTemplate itemTemplate = this.Parent; itemTemplate != null; itemTemplate = itemTemplate.Parent)
			{
				if (itemTemplate._id == parentTemplateId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600C2E6 RID: 49894 RVA: 0x00341C95 File Offset: 0x0033FE95
		protected virtual List<IItemComponent> CreateReadonlyComponentsCollection()
		{
			return new List<IItemComponent>();
		}

		// Token: 0x0600C2E7 RID: 49895 RVA: 0x00341C9C File Offset: 0x0033FE9C
		[NotNull]
		public List<IItemComponent> GetReadonlyComponents()
		{
			List<IItemComponent> list;
			if ((list = this.ReadonlyComponents) == null)
			{
				list = (this.ReadonlyComponents = this.CreateReadonlyComponentsCollection());
			}
			return list;
		}

		// Token: 0x0400AC97 RID: 44183
		public string Name;

		// Token: 0x0400AC98 RID: 44184
		public string ShortName;

		// Token: 0x0400AC99 RID: 44185
		public string Description;

		// Token: 0x0400AC9A RID: 44186
		public float Weight;

		// Token: 0x0400AC9B RID: 44187
		public bool ExaminedByDefault;

		// Token: 0x0400AC9C RID: 44188
		public float ExamineTime;

		// Token: 0x0400AC9D RID: 44189
		public bool QuestItem;

		// Token: 0x0400AC9E RID: 44190
		public TaxonomyColor BackgroundColor;

		// Token: 0x0400AC9F RID: 44191
		public int Width;

		// Token: 0x0400ACA0 RID: 44192
		public int Height;

		// Token: 0x0400ACA1 RID: 44193
		public int ExtraSizeLeft;

		// Token: 0x0400ACA2 RID: 44194
		public int ExtraSizeRight;

		// Token: 0x0400ACA3 RID: 44195
		public int ExtraSizeUp;

		// Token: 0x0400ACA4 RID: 44196
		public int ExtraSizeDown;

		// Token: 0x0400ACA5 RID: 44197
		public bool ExtraSizeForceAdd;

		// Token: 0x0400ACA6 RID: 44198
		public int StackMaxSize;

		// Token: 0x0400ACA7 RID: 44199
		public int StackObjectsCount;

		// Token: 0x0400ACA8 RID: 44200
		public int CreditsPrice;

		// Token: 0x0400ACA9 RID: 44201
		public string ItemSound;

		// Token: 0x0400ACAA RID: 44202
		public ResourceKey Prefab;

		// Token: 0x0400ACAB RID: 44203
		public ResourceKey UsePrefab;

		// Token: 0x0400ACAC RID: 44204
		public ELootRarity Rarity;

		// Token: 0x0400ACAD RID: 44205
		public EItemDropSoundType DropSoundType;

		// Token: 0x0400ACAE RID: 44206
		public float SpawnChance;

		// Token: 0x0400ACAF RID: 44207
		public bool NotShownInSlot;

		// Token: 0x0400ACB0 RID: 44208
		public int LootExperience;

		// Token: 0x0400ACB1 RID: 44209
		public bool HideEntrails;

		// Token: 0x0400ACB2 RID: 44210
		public int ExamineExperience;

		// Token: 0x0400ACB3 RID: 44211
		public int RepairCost;

		// Token: 0x0400ACB4 RID: 44212
		public int RepairSpeed;

		// Token: 0x0400ACB5 RID: 44213
		public bool MergesWithChildren;

		// Token: 0x0400ACB6 RID: 44214
		public bool CanSellOnRagfair;

		// Token: 0x0400ACB7 RID: 44215
		public bool CanRequireOnRagfair;

		// Token: 0x0400ACB8 RID: 44216
		public string[] ConflictingItems;

		// Token: 0x0400ACB9 RID: 44217
		public int AnimationVariantsNumber;

		// Token: 0x0400ACBA RID: 44218
		public float RagFairCommissionModifier = 1f;

		// Token: 0x0400ACBB RID: 44219
		public bool IsAlwaysAvailableForInsurance;

		// Token: 0x0400ACBC RID: 44220
		public bool InsuranceDisabled;

		// Token: 0x0400ACBD RID: 44221
		public int DiscardLimit = -1;

		// Token: 0x0400ACBE RID: 44222
		public bool Unlootable;

		// Token: 0x0400ACBF RID: 44223
		public bool IsUnremovable;

		// Token: 0x0400ACC0 RID: 44224
		public bool IsSpecialSlotOnly;

		// Token: 0x0400ACC1 RID: 44225
		public string UnlootableFromSlot;

		// Token: 0x0400ACC2 RID: 44226
		public EPlayerSideMask UnlootableFromSide;

		// Token: 0x0400ACC3 RID: 44227
		public string _id;

		// Token: 0x0400ACC4 RID: 44228
		public string _name;

		// Token: 0x0400ACC5 RID: 44229
		public string _parent;

		// Token: 0x0400ACC6 RID: 44230
		public NodeType _type;

		// Token: 0x0400ACC7 RID: 44231
		public GClass1101[] _items;

		// Token: 0x0400ACC8 RID: 44232
		protected List<IItemComponent> ReadonlyComponents;

		// Token: 0x0400ACC9 RID: 44233
		private List<ItemTemplate> _children;

		// Token: 0x0400ACCA RID: 44234
		[JsonIgnore]
		private ItemTemplate[] _compatibleItems;
	}
}

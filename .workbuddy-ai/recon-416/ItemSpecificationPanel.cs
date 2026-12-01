using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.WeaponModding;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E17 RID: 7703
	[UsedImplicitly]
	public class ItemSpecificationPanel : UIElement
	{
		// Token: 0x1700288B RID: 10379
		// (get) Token: 0x0600ED14 RID: 60692 RVA: 0x00216DF9 File Offset: 0x00214FF9
		public bool Examined
		{
			get
			{
				return !this._requiresExamination || this._itemController.Examined(this._item);
			}
		}

		// Token: 0x1700288C RID: 10380
		// (get) Token: 0x0600ED15 RID: 60693 RVA: 0x005C39C0 File Offset: 0x005C1BC0
		public bool ShowSingleItemWeight
		{
			get
			{
				TradingItemContext tradingItemContext = this._itemContext as TradingItemContext;
				if (tradingItemContext != null)
				{
					if (tradingItemContext.TradeSide == ETradingSide.Trader)
					{
						return true;
					}
				}
				return this._itemContext.ViewType == EItemViewType.Ragfair;
			}
		}

		// Token: 0x1700288D RID: 10381
		// (get) Token: 0x0600ED16 RID: 60694 RVA: 0x00216E16 File Offset: 0x00215016
		public string ItemName
		{
			get
			{
				if (!this.Examined)
				{
					return "Unknown item".Localized(null);
				}
				return Singleton<ItemFactory>.Instance.BriefItemName(this._item, this._item.Name.Localized(null));
			}
		}

		// Token: 0x0600ED17 RID: 60695 RVA: 0x00216E4D File Offset: 0x0021504D
		[UsedImplicitly]
		public void Awake()
		{
			this._compactLayoutGroup = this._compactPanel.GetComponent<GridLayoutGroup>();
			this._layoutElement = base.GetComponent<LayoutElement>();
		}

		// Token: 0x0600ED18 RID: 60696 RVA: 0x005C39F8 File Offset: 0x005C1BF8
		[UsedImplicitly]
		public void Update()
		{
			float width = ((RectTransform)this._compactPanel).rect.width;
			float num = width - this._previousWidth;
			if (Mathf.Abs(num) > 1f)
			{
				this._previousWidth = width;
				this.ProcessCompactCells(num);
			}
		}

		// Token: 0x0600ED19 RID: 60697 RVA: 0x005C3A44 File Offset: 0x005C1C44
		public void Show(ItemContext itemContext, List<MongoID> checkedChambers, ItemController itemController, CompoundItem[] playerCollections, SkillManager skills, WeaponPreviewPool weaponPreviewPool, ItemUiContext itemUiContext, ContextInteractions<EItemInfoButton> contextInteractions, SimpleTooltip secondaryTooltip, InventoryEquipment equipment)
		{
			ItemSpecificationPanel.CG_Show cg_Show = new ItemSpecificationPanel.CG_Show();
			cg_Show.itemSpecificationPanel_0 = this;
			base.ShowGameObject();
			this._loader.SetActive(false);
			this._weaponPreviewPool = weaponPreviewPool;
			this._weaponPreview = this._weaponPreviewPool.GetWeaponPreview();
			this._itemContext = itemContext;
			this._item = itemContext.Item;
			this._equipment = equipment;
			Handbook instance = Singleton<Handbook>.Instance;
			if (((instance != null) ? instance.StructuredItems : null) != null)
			{
				this._handbookNode = instance.StructuredItems[this._item.TemplateId];
			}
			this._checkedChambers = checkedChambers;
			this._itemController = itemController;
			this._requiresExamination = contextInteractions.ExaminationRequired;
			if (Singleton<Handbook>.Instantiated)
			{
				this._handbookNode = Singleton<Handbook>.Instance.StructuredItems[this._item.TemplateId];
			}
			this._itemOwner = this._item.Owner;
			this._itemUiContext = itemUiContext;
			this._playerCollections = playerCollections;
			this._skills = skills;
			this._secondaryTooltip = secondaryTooltip;
			this._cameraImage.InitCamera(this._weaponPreview.WeaponPreviewCamera);
			this._itemLabels.Close();
			this._itemLabels.Show(this._weaponPreview, true);
			if (this._itemOwner != null)
			{
				this._itemOwner.RefreshItemEvent += this.OnRefreshItemEvent;
				this._itemOwner.AddItemEvent += this.OnItemAddedEvent;
				this._itemOwner.RemoveItemEvent += this.OnRemoveFromSlotEvent;
				this.UI.AddDisposable(new Action(cg_Show.method_0));
			}
			this._itemController.ExamineEvent += this.OnItemExaminedEvent;
			this.UI.AddDisposable(new Action(cg_Show.method_1));
			ItemController itemController2 = this._itemController;
			cg_Show.inventoryController = itemController2 as InventoryController;
			if (cg_Show.inventoryController != null)
			{
				cg_Show.inventoryController.OnChamberCheck += this.OnRefreshItemEvent;
				this.UI.AddDisposable(new Action(cg_Show.method_2));
			}
			if (this._wishlistIcon != null)
			{
				this._wishlist = itemUiContext.WishlistManager;
				EWishlistGroup ewishlistGroup;
				bool flag = this._wishlist.IsInWishlist(this._item.TemplateId, true, out ewishlistGroup);
				this._wishlistIcon.gameObject.SetActive(flag);
				this._wishlistIcon.sprite = (flag ? EFTHardSettings.Instance.StaticIcons.WishlistSprites[ewishlistGroup] : null);
				this._wishlist.OnAddInWishlist += this.OnAddInWishlist;
				this._wishlist.OnRemoveFromWishlist += this.OnRemoveFromWishlist;
				this._wishlist.OnChangeGroup += this.OnChangeWishlistGroup;
			}
			this.method_7();
			this._weaponPreview.ResetRotator(-1.5f);
			this.method_1();
			this.method_0();
			this.InitInteractionButtonsPanel(contextInteractions);
		}

		// Token: 0x0600ED1A RID: 60698 RVA: 0x00216E6C File Offset: 0x0021506C
		public void method_0()
		{
			this._itemLabels.SetCaptionText(this.ItemName);
		}

		// Token: 0x0600ED1B RID: 60699 RVA: 0x005C3D40 File Offset: 0x005C1F40
		public void method_1()
		{
			ItemSpecificationPanel.CG_Class2884 cg_Class = new ItemSpecificationPanel.CG_Class2884();
			cg_Class.itemSpecificationPanel_0 = this;
			this._modsScrollBar.value = 0f;
			string text = " > ";
			HandbookNode handbookNode = this._handbookNode;
			string[] array;
			if (handbookNode != null)
			{
				if ((array = handbookNode.Category.Select<string, string>(new Func<string, string>(ItemSpecificationPanel.CG_Class2882.CG_Class2882.method_0)).ToArray<string>()) != null)
				{
					goto IL_0067;
				}
			}
			array = new string[0];
			IL_0067:
			string text2 = string.Join(text, array);
			Weapon weapon = this._item as Weapon;
			CompoundItem compoundItem = this._item as CompoundItem;
			bool flag = ((compoundItem != null && (compoundItem.Slots.Length != 0 || (weapon != null && weapon.Chambers.Length != 0))) || this._item is Launcher) & !(this._item is RocketLauncher);
			this._itemLabels.SetItemTypeText(this.Examined ? text2 : "?", false);
			this._itemLabels.SetDescriptionText(this.Examined ? this._item.Description.Localized(null) : string.Empty);
			this._itemLabels.SetWeightText((this.ShowSingleItemWeight ? this._item.GetSingleItemWeightString() : this._item.GetTruncatedWeightString()) + " kg".Localized(null));
			this._examineCharacteristicPanel.Show(this._item, this._itemController);
			this.RecreateAttributeBars();
			this._modsPanel.gameObject.SetActive(flag);
			this._masteringBg.gameObject.SetActive(weapon != null);
			this._masteringPanel.gameObject.SetActive(weapon != null);
			this.method_2();
			this._charMastering.Dispose();
			this._charDurability.Dispose();
			if (weapon != null && this._skills != null)
			{
				cg_Class.mastered = this._skills.GetMastering(weapon.TemplateId);
				RangedItemAttribute rangedItemAttribute = new RangedItemAttribute(EItemAttributeId.Mastering);
				string text3 = "WEAPON MASTERING (0{0})";
				Mastering mastered = cg_Class.mastered;
				rangedItemAttribute.Name = string.Format(text3, (mastered != null) ? (mastered.Level + 1) : 1);
				RangedItemAttribute rangedItemAttribute2 = rangedItemAttribute;
				MasteringCharacteristicPanel masteringCharacteristicPanel = this._charMastering as MasteringCharacteristicPanel;
				if (cg_Class.mastered != null)
				{
					rangedItemAttribute2.Base = new Func<float>(cg_Class.method_0);
					if (masteringCharacteristicPanel != null)
					{
						masteringCharacteristicPanel.MaxVal = cg_Class.mastered.LevelingThreshold;
						rangedItemAttribute2.Range = new Vector2(0f, (float)cg_Class.mastered.LevelingThreshold);
					}
				}
				else
				{
					rangedItemAttribute2.Base = new Func<float>(ItemSpecificationPanel.CG_Class2882.CG_Class2882.method_1);
					if (masteringCharacteristicPanel != null)
					{
						rangedItemAttribute2.Range = new Vector2(0f, (float)masteringCharacteristicPanel.MaxVal);
					}
				}
				this.UI.AddDisposable<CharacteristicPanel>(this._charMastering);
				this._charMastering.Show(rangedItemAttribute2, this._secondaryTooltip, this.Examined, 100);
				this._charMastering.SetValues();
				TMP_Text masteringText = this._masteringText;
				string text4 = "0{0}";
				Mastering mastered2 = cg_Class.mastered;
				masteringText.text = string.Format(text4, (mastered2 != null) ? (mastered2.Level + 1) : 1);
				this.UI.AddDisposable<CharacteristicPanel>(this._charDurability);
				this._charDurability.Show(weapon.Attributes.Find(new Predicate<ItemAttribute>(ItemSpecificationPanel.CG_Class2882.CG_Class2882.method_2)), this._secondaryTooltip, this.Examined, weapon.Repairable.TemplateDurability);
				weapon.UpdateAttributes();
				this._charDurability.gameObject.SetActive(this.Examined);
				this._charMastering.gameObject.SetActive(this.Examined);
			}
			if (flag)
			{
				this.method_8();
				this.CreateModSlots(compoundItem);
				Vector3 localPosition = this._modsContainer.localPosition;
				localPosition = new Vector3(0f, localPosition.y, localPosition.z);
				this._modsContainer.localPosition = localPosition;
			}
			this._examineCharacteristicPanel.gameObject.SetActive(!this.Examined);
			this._cameraImage.SetRawImageColor(this.Examined ? Color.white : new Color32(0, 0, 0, byte.MaxValue));
		}

		// Token: 0x0600ED1C RID: 60700 RVA: 0x005C4194 File Offset: 0x005C2394
		public void method_2()
		{
			if (this._questItemViewPanel != null)
			{
				InventoryController inventoryController = this._itemController as InventoryController;
				if (inventoryController != null)
				{
					Profile profile = inventoryController.Profile as Profile;
					if (profile != null)
					{
						this._questItemViewPanel.Show(profile, this._item, (this._itemUiContext != null) ? this._itemUiContext.Tooltip : null);
					}
				}
			}
		}

		// Token: 0x0600ED1D RID: 60701 RVA: 0x005C41FC File Offset: 0x005C23FC
		public void CompactItemTextCalculated(object sender, EventArgs e)
		{
			CompactCharacteristicPanel compactCharacteristicPanel = sender as CompactCharacteristicPanel;
			if (compactCharacteristicPanel == null)
			{
				return;
			}
			compactCharacteristicPanel.OnTextWidthCalculated -= this.CompactItemTextCalculated;
			this.ProcessCompactCells(0f);
		}

		// Token: 0x0600ED1E RID: 60702 RVA: 0x00216E7F File Offset: 0x0021507F
		public void InitInteractionButtonsPanel([CanBeNull] ContextInteractions<EItemInfoButton> contextInteractions)
		{
			this._interactionButtonsContainer.SubMenuContainer = base.transform;
			this._interactionButtonsContainer.Show<EItemInfoButton>(contextInteractions, null, new List<EItemInfoButton> { EItemInfoButton.Inspect }, this._item, null, false);
		}

		// Token: 0x0600ED1F RID: 60703 RVA: 0x005C4238 File Offset: 0x005C2438
		public void RecreateAttributeBars()
		{
			ItemSpecificationPanel.CG_RecreateAttributeBars2 cg_RecreateAttributeBars = new ItemSpecificationPanel.CG_RecreateAttributeBars2();
			cg_RecreateAttributeBars.itemSpecificationPanel_0 = this;
			ViewList<ItemAttribute, CharacteristicPanel> fullBarAttributeViewers = this._fullBarAttributeViewers;
			if (fullBarAttributeViewers != null)
			{
				fullBarAttributeViewers.Dispose();
			}
			ViewList<ItemAttribute, CompactCharacteristicPanel> compactBarAttributeViewers = this._compactBarAttributeViewers;
			if (compactBarAttributeViewers != null)
			{
				compactBarAttributeViewers.Dispose();
			}
			ViewList<ItemAttribute, CompactCharacteristicDropdownPanel> createdCompatibleAttrivieViewers = this._createdCompatibleAttrivieViewers;
			if (createdCompatibleAttrivieViewers != null)
			{
				createdCompatibleAttrivieViewers.Dispose();
			}
			List<ItemAttribute> list = this._item.Attributes.Where<ItemAttribute>(new Func<ItemAttribute, bool>(ItemSpecificationPanel.CG_Class2882.CG_Class2882.method_3)).ToList<ItemAttribute>();
			List<ItemAttribute> list2 = this._item.Attributes.Where<ItemAttribute>(new Func<ItemAttribute, bool>(ItemSpecificationPanel.CG_Class2882.CG_Class2882.method_4)).ToList<ItemAttribute>();
			List<ItemAttribute> list3 = this._item.Attributes.Where<ItemAttribute>(new Func<ItemAttribute, bool>(ItemSpecificationPanel.CG_Class2882.CG_Class2882.method_5)).ToList<ItemAttribute>();
			ArmorComponent[] array = this._item.GetItemComponentsInChildren<ArmorComponent>(true).Where<ArmorComponent>(new Func<ArmorComponent, bool>(ItemSpecificationPanel.CG_Class2882.CG_Class2882.method_6)).ToArray<ArmorComponent>();
			if (array.Any<ArmorComponent>())
			{
				ItemSpecificationPanel.CG_RecreateAttributeBars1 cg_RecreateAttributeBars2 = new ItemSpecificationPanel.CG_RecreateAttributeBars1();
				cg_RecreateAttributeBars2.maxDurability = array.Sum<ArmorComponent>(new Func<ArmorComponent, float>(ItemSpecificationPanel.CG_Class2882.CG_Class2882.method_7));
				List<ItemAttribute> list4 = list2;
				int num = 0;
				ItemAttribute itemAttribute = new ItemAttribute(EItemAttributeId.ArmorPoints);
				itemAttribute.Name = EItemAttributeId.ArmorPoints.GetName();
				itemAttribute.Base = new Func<float>(cg_RecreateAttributeBars2.method_0);
				itemAttribute.StringValue = new Func<string>(cg_RecreateAttributeBars2.method_1);
				itemAttribute.DisplayType = new Func<EItemAttributeDisplayType>(ItemSpecificationPanel.CG_Class2882.CG_Class2882.method_8);
				list4.Insert(num, itemAttribute);
			}
			Mod mod = this._item as Mod;
			if (mod != null)
			{
				ItemSpecificationPanel.CG_RecreateAttributeBars cg_RecreateAttributeBars3 = new ItemSpecificationPanel.CG_RecreateAttributeBars();
				Weapon[] array2 = mod.GetSuitableWeapons(this._playerCollections).ToArray<Weapon>();
				cg_RecreateAttributeBars3.weaponNames = array2.Select<Weapon, string>(new Func<Weapon, string>(ItemSpecificationPanel.CG_Class2882.CG_Class2882.method_9)).ToArray<string>();
				List<ItemAttribute> list5 = list3;
				ItemAttribute itemAttribute2 = new ItemAttribute(EItemAttributeId.CompatibleWith);
				itemAttribute2.IsTextValueDisplayable = false;
				itemAttribute2.Name = EItemAttributeId.CompatibleWith.GetName();
				itemAttribute2.StringValue = new Func<string>(cg_RecreateAttributeBars3.method_0);
				itemAttribute2.DisplayType = new Func<EItemAttributeDisplayType>(ItemSpecificationPanel.CG_Class2882.CG_Class2882.method_10);
				list5.Add(itemAttribute2);
			}
			Item item = this._item;
			cg_RecreateAttributeBars.armorPlate = item as ArmorPlate;
			if (cg_RecreateAttributeBars.armorPlate != null)
			{
				List<ItemAttribute> list6 = list3;
				ItemAttribute itemAttribute3 = new ItemAttribute(EItemAttributeId.CompatibleWithArmor);
				itemAttribute3.IsTextValueDisplayable = false;
				itemAttribute3.Name = EItemAttributeId.CompatibleWithArmor.GetName();
				itemAttribute3.StringValue = new Func<string>(cg_RecreateAttributeBars.method_0);
				itemAttribute3.DisplayType = new Func<EItemAttributeDisplayType>(ItemSpecificationPanel.CG_Class2882.CG_Class2882.method_11);
				list6.Add(itemAttribute3);
			}
			this._fullBarAttributeViewers = new ViewList<ItemAttribute, CharacteristicPanel>(list, this._charPanelTemplate, this._charPanelContainer, new Action<ItemAttribute, CharacteristicPanel>(cg_RecreateAttributeBars.method_1));
			this._compactBarAttributeViewers = new ViewList<ItemAttribute, CompactCharacteristicPanel>(list2, this._compactCharTemplate, this._compactPanel, new Action<ItemAttribute, CompactCharacteristicPanel>(cg_RecreateAttributeBars.method_2));
			this._createdCompatibleAttrivieViewers = new ViewList<ItemAttribute, CompactCharacteristicDropdownPanel>(list3, this._compactCharDropdownTemplate, this._compactPanel, new Action<ItemAttribute, CompactCharacteristicDropdownPanel>(cg_RecreateAttributeBars.method_3));
			if (this._compactBarAttributeViewers.Any())
			{
				this._compactBarAttributeViewers.Last().Value.OnTextWidthCalculated += this.CompactItemTextCalculated;
			}
			this.ProcessCompactCells(0f);
			this.Compare(null);
		}

		// Token: 0x0600ED20 RID: 60704 RVA: 0x005C45F0 File Offset: 0x005C27F0
		public void Compare(Item compareItem)
		{
			List<ItemAttribute> list;
			if (compareItem == null)
			{
				list = null;
			}
			else
			{
				list = compareItem.Attributes.Where<ItemAttribute>(new Func<ItemAttribute, bool>(ItemSpecificationPanel.CG_Class2882.CG_Class2882.method_12)).ToList<ItemAttribute>();
			}
			List<ItemAttribute> list2 = list;
			List<ItemAttribute> list3;
			if (compareItem == null)
			{
				list3 = null;
			}
			else
			{
				list3 = compareItem.Attributes.Where<ItemAttribute>(new Func<ItemAttribute, bool>(ItemSpecificationPanel.CG_Class2882.CG_Class2882.method_13)).ToList<ItemAttribute>();
			}
			List<ItemAttribute> list4 = list3;
			List<ItemAttribute> list5;
			if (compareItem == null)
			{
				list5 = null;
			}
			else
			{
				list5 = compareItem.Attributes.Where<ItemAttribute>(new Func<ItemAttribute, bool>(ItemSpecificationPanel.CG_Class2882.CG_Class2882.method_14)).ToList<ItemAttribute>();
			}
			List<ItemAttribute> list6 = list5;
			ItemSpecificationPanel.CG_Compare<CharacteristicPanel>(this._fullBarAttributeViewers, list2);
			ItemSpecificationPanel.CG_Compare<CompactCharacteristicPanel>(this._compactBarAttributeViewers, list4);
			ItemSpecificationPanel.CG_Compare<CompactCharacteristicDropdownPanel>(this._createdCompatibleAttrivieViewers, list6);
			Weapon weapon = compareItem as Weapon;
			if (weapon != null)
			{
				this._charDurability.CompareWith(weapon.Attributes.Find(new Predicate<ItemAttribute>(ItemSpecificationPanel.CG_Class2882.CG_Class2882.method_15)));
				return;
			}
			if (compareItem == null)
			{
				this._charDurability.CompareWith(null);
			}
		}

		// Token: 0x0600ED21 RID: 60705 RVA: 0x005C4714 File Offset: 0x005C2914
		public void method_7()
		{
			this._weaponPreview.SetupItemPreview(this._item, new Action(this.CG_method_27), new Action(this.CG_method_28), null, true, null, false);
		}

		// Token: 0x0600ED22 RID: 60706 RVA: 0x005C4758 File Offset: 0x005C2958
		public void method_8()
		{
			this._modViewsCompositeDisposable.Dispose();
			for (int i = this._modsContainer.childCount - 1; i >= 0; i--)
			{
				Transform child = this._modsContainer.GetChild(i);
				child.GetComponent<SlotView>().Close();
				global::UnityEngine.Object.DestroyImmediate(child.gameObject);
			}
			this.OnResetCompare();
		}

		// Token: 0x0600ED23 RID: 60707 RVA: 0x005C47B0 File Offset: 0x005C29B0
		public static string GetParentName(Item item)
		{
			Item parentItem = item.Parent.Container.ParentItem;
			string text;
			if (parentItem is Stash)
			{
				text = "Stash".Localized(null);
			}
			else if (parentItem is InventoryEquipment)
			{
				text = "Equipped".Localized(null);
			}
			else if (parentItem.IsContainer)
			{
				text = "In equipment".Localized(null);
			}
			else
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x0600ED24 RID: 60708 RVA: 0x00216EB3 File Offset: 0x002150B3
		public void OnRemoveFromSlotEvent(RemoveItemEventArgs eventArgs)
		{
			if (eventArgs.Status != CommandStatus.Succeed)
			{
				return;
			}
			if (this.IsSlotOfItem(eventArgs.From))
			{
				this.Refresh();
				this.CheckSlot(eventArgs.From);
				this.method_0();
				return;
			}
		}

		// Token: 0x0600ED25 RID: 60709 RVA: 0x00216EE6 File Offset: 0x002150E6
		public void OnRefreshItemEvent(RefreshItemEventArgs eventArgs)
		{
			if ((this._item is Magazine && eventArgs.Item == this._item) || this._item.GetAllParentItems(true).Contains(eventArgs.Item))
			{
				this.Refresh();
			}
		}

		// Token: 0x0600ED26 RID: 60710 RVA: 0x005C4818 File Offset: 0x005C2A18
		public void OnItemExaminedEvent(ExamineItemEventArgs eventArgs)
		{
			if (eventArgs.Item.TemplateId == this._item.TemplateId && eventArgs.Status == CommandStatus.Succeed)
			{
				this.method_1();
				this._cameraImage.SetRawImageColor(Color.white);
			}
			this._examineCharacteristicPanel.Show(this._item, this._itemController);
			this.method_0();
		}

		// Token: 0x0600ED27 RID: 60711 RVA: 0x00216F22 File Offset: 0x00215122
		public void OnItemAddedEvent(AddItemEventArgs eventArgs)
		{
			if (eventArgs.Status != CommandStatus.Succeed)
			{
				return;
			}
			if (this.IsSlotOfItem(eventArgs.To))
			{
				this.Refresh();
				this.CheckSlot(eventArgs.To);
				this.method_0();
				return;
			}
		}

		// Token: 0x0600ED28 RID: 60712 RVA: 0x00216F55 File Offset: 0x00215155
		public void OnRefreshItemEvent(Weapon weapon)
		{
			if (this._item != weapon)
			{
				return;
			}
			this.method_8();
			this.CreateModSlots(weapon);
		}

		// Token: 0x0600ED29 RID: 60713 RVA: 0x005C4884 File Offset: 0x005C2A84
		public void ProcessCompactCells(float deltaX)
		{
			ItemSpecificationPanel.CG_ProcessCompactCells cg_ProcessCompactCells = new ItemSpecificationPanel.CG_ProcessCompactCells();
			if (this._compactLayoutGroup == null)
			{
				return;
			}
			cg_ProcessCompactCells.cellSize = this._compactLayoutGroup.cellSize.x + deltaX / 2f;
			if (this._compactLayoutGroup.constraintCount < 2)
			{
				cg_ProcessCompactCells.cellSize = cg_ProcessCompactCells.cellSize / 2f - this._compactLayoutGroup.spacing.x / 2f;
			}
			if (this._compactBarAttributeViewers.Any<KeyValuePair<ItemAttribute, CompactCharacteristicPanel>>(new Func<KeyValuePair<ItemAttribute, CompactCharacteristicPanel>, bool>(cg_ProcessCompactCells.method_0)))
			{
				if (this._compactLayoutGroup.constraintCount != 1)
				{
					this._compactLayoutGroup.constraintCount = 1;
					return;
				}
			}
			else if (this._compactLayoutGroup.constraintCount < 2)
			{
				this._compactLayoutGroup.constraintCount = 2;
			}
		}

		// Token: 0x0600ED2A RID: 60714 RVA: 0x005C494C File Offset: 0x005C2B4C
		public void Refresh()
		{
			this.method_7();
			Weapon weapon = this._item as Weapon;
			if (weapon != null)
			{
				weapon.UpdateAttributes();
			}
			CompoundItem compoundItem = this._item as CompoundItem;
			if (compoundItem != null)
			{
				this.method_8();
				this.CreateModSlots(compoundItem);
			}
			this.method_2();
			this._itemLabels.SetWeightText((this.ShowSingleItemWeight ? this._item.GetSingleItemWeightString() : this._item.GetTruncatedWeightString()) + " kg".Localized(null));
		}

		// Token: 0x0600ED2B RID: 60715 RVA: 0x00216F6E File Offset: 0x0021516E
		public void CheckSlot([CanBeNull] ItemAddress ownerLocation)
		{
			if (ownerLocation != null && ownerLocation.GetAllParentItems(false).Contains(this._item))
			{
				this.RecreateAttributeBars();
			}
		}

		// Token: 0x0600ED2C RID: 60716 RVA: 0x005C49D4 File Offset: 0x005C2BD4
		public void CreateModSlots(CompoundItem compoundItem)
		{
			if (!this.Examined)
			{
				this._modsPanel.gameObject.SetActive(false);
				return;
			}
			int num = 0;
			Magazine magazine = compoundItem as Magazine;
			IEnumerable<Slot> enumerable;
			if (magazine == null)
			{
				enumerable = compoundItem.AllSlots;
			}
			else
			{
				IEnumerable<Slot> enumerable2 = magazine.Cartridges.Items.Select<Item, ItemSpecificationPanel.FakeSlot>(new Func<Item, ItemSpecificationPanel.FakeSlot>(ItemSpecificationPanel.CG_Class2882.CG_Class2882.method_16));
				enumerable = enumerable2;
			}
			ItemContext itemContext = ((compoundItem is Magazine) ? new DefaultItemContext(compoundItem, EItemViewType.Handbook) : this._itemContext);
			using (IEnumerator<Slot> enumerator = enumerable.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ItemSpecificationPanel.CG_CreateModSlots1 cg_CreateModSlots = new ItemSpecificationPanel.CG_CreateModSlots1();
					cg_CreateModSlots.itemSpecificationPanel_0 = this;
					cg_CreateModSlots.slot = enumerator.Current;
					ItemSpecificationPanel.CG_CreateModSlots cg_CreateModSlots2 = new ItemSpecificationPanel.CG_CreateModSlots();
					cg_CreateModSlots2.CG_CreateModSlots1 = cg_CreateModSlots;
					num++;
					cg_CreateModSlots2.modSlotView = global::UnityEngine.Object.Instantiate<ModSlotView>(this._modSlotViewPrefab, this._modsContainer, true);
					Transform transform = cg_CreateModSlots2.modSlotView.transform;
					transform.localPosition = Vector3.zero;
					transform.localScale = Vector3.one;
					cg_CreateModSlots2.modSlotView.Show(cg_CreateModSlots2.CG_CreateModSlots1.slot, itemContext, this._itemController, this._itemUiContext);
					cg_CreateModSlots2.modSlotView.SetLocked(this.GetModLockedState(cg_CreateModSlots2.CG_CreateModSlots1.slot), cg_CreateModSlots2.CG_CreateModSlots1.slot, this._item);
					cg_CreateModSlots2.modSlotView.OnItemHover += cg_CreateModSlots2.CG_CreateModSlots1.method_0;
					cg_CreateModSlots2.modSlotView.OnDragStarted += cg_CreateModSlots2.CG_CreateModSlots1.method_1;
					cg_CreateModSlots2.modSlotView.OnDragCancelled += this.OnResetCompare;
					this._modViewsCompositeDisposable.AddDisposable(new Action(cg_CreateModSlots2.method_0));
				}
			}
			int num2 = 0;
			RectTransform rectTransform = this._modsContainer;
			RectTransform rectTransform2 = base.gameObject.RectTransform();
			while (rectTransform != rectTransform2 && !(rectTransform == null))
			{
				LayoutGroup component = rectTransform.GetComponent<LayoutGroup>();
				if (component != null)
				{
					RectOffset padding = component.padding;
					num2 += padding.left + padding.right;
				}
				rectTransform = rectTransform.parent.gameObject.RectTransform();
			}
			int num3 = Mathf.CeilToInt((float)num / 3f);
			int num4 = Mathf.Max(6, num3);
			GridLayoutGroup component2 = this._modsContainer.GetComponent<GridLayoutGroup>();
			float num5 = (float)num2 + component2.cellSize.x * (float)num4 + component2.spacing.x * (float)(num4 - 1);
			this._layoutElement.minWidth = num5;
		}

		// Token: 0x0600ED2D RID: 60717 RVA: 0x005C4C94 File Offset: 0x005C2E94
		public void OnResetCompare()
		{
			if (this._item == null)
			{
				return;
			}
			this._draggedSlot = null;
			this.SyncCompareAttributes(this._item);
			this.Compare(null);
			this._itemLabels.SetWeightText((this.ShowSingleItemWeight ? this._item.GetSingleItemWeightString() : this._item.GetTruncatedWeightString()) + " kg".Localized(null));
		}

		// Token: 0x0600ED2E RID: 60718 RVA: 0x005C4D00 File Offset: 0x005C2F00
		public void OnCompareRequired(Slot slot, DragItemContext itemContext)
		{
			Item item = null;
			float num = 0f;
			OperationResult operationResult2;
			if (itemContext == null)
			{
				Item containedItem = slot.ContainedItem;
				if (slot.RemoveItem(false).Succeeded)
				{
					item = this._item.CloneItem(null);
					num = item.TotalWeight;
					OperationResult<ContainerAddResult> operationResult = slot.AddWithoutRestrictions(containedItem);
					if (operationResult.Failed)
					{
						Debug.LogError(operationResult.Error);
					}
				}
			}
			else if (itemContext.CanAccept(slot, this._itemController, out operationResult2, false))
			{
				item = this._item.CloneItem(null);
				num = item.TotalWeight;
				operationResult2.Value.RollBack();
			}
			if (item == null)
			{
				return;
			}
			this.SyncCompareAttributes(item);
			this.Compare(item);
			float totalWeight = this._item.TotalWeight;
			float num2 = num - totalWeight;
			this._itemLabels.SetWeightText(string.Format("{0}({1}{2:F2}){3}", new object[]
			{
				this.ShowSingleItemWeight ? this._item.GetSingleItemWeightString() : this._item.GetTruncatedWeightString(),
				(num2 > 0f) ? "+" : string.Empty,
				num2,
				" kg".Localized(null)
			}));
		}

		// Token: 0x0600ED2F RID: 60719 RVA: 0x005C4E28 File Offset: 0x005C3028
		public void SyncCompareAttributes(Item compareItem)
		{
			ItemSpecificationPanel.CG_SyncCompareAttributes cg_SyncCompareAttributes = new ItemSpecificationPanel.CG_SyncCompareAttributes();
			cg_SyncCompareAttributes.itemSpecificationPanel_0 = this;
			cg_SyncCompareAttributes.newAttributes = compareItem.Attributes.FindAll(new Predicate<ItemAttribute>(cg_SyncCompareAttributes.method_0));
			foreach (ItemAttribute itemAttribute in cg_SyncCompareAttributes.newAttributes)
			{
				if (itemAttribute.DisplayType() == EItemAttributeDisplayType.FullBar)
				{
					this._fullBarAttributeViewers.Add(itemAttribute.Clone());
				}
			}
			foreach (ItemAttribute itemAttribute2 in this._fullBarAttributeViewers.Keys.FindAll(new Predicate<ItemAttribute>(cg_SyncCompareAttributes.method_1)))
			{
				this._fullBarAttributeViewers.Remove(itemAttribute2);
			}
		}

		// Token: 0x0600ED30 RID: 60720 RVA: 0x005C4F20 File Offset: 0x005C3120
		public KeyValuePair<EModLockedState, ModSlotView.TooltipData> GetModLockedState(Slot slot)
		{
			string text = ((slot.ContainedItem != null) ? slot.ContainedItem.Name.Localized(null) : string.Empty);
			InventoryController inventoryController = this._itemController as InventoryController;
			if (InGameStatus.InRaid && slot.ContainedItem is ArmorPlate && inventoryController != null && inventoryController.IsItemEquipped(this._item) && !slot.Locked)
			{
				return new KeyValuePair<EModLockedState, ModSlotView.TooltipData>(EModLockedState.RaidLock, new ModSlotView.TooltipData
				{
					Error = "Equipped locked slot".Localized(null),
					ItemName = string.Empty
				});
			}
			if (slot.Locked)
			{
				return new KeyValuePair<EModLockedState, ModSlotView.TooltipData>(EModLockedState.RaidLock, new ModSlotView.TooltipData
				{
					Error = "Locked slot".Localized(null)
				});
			}
			if (InGameStatus.InRaid)
			{
				Mod mod = slot.ContainedItem as Mod;
				if ((mod != null && !mod.RaidModdable) || ((CompoundItem)this._item).VitalParts.Contains(slot))
				{
					return new KeyValuePair<EModLockedState, ModSlotView.TooltipData>(EModLockedState.RaidLock, new ModSlotView.TooltipData
					{
						Error = "<color=red>" + "Raid lock".Localized(null) + "</color>",
						ItemName = text
					});
				}
			}
			if (!InGameStatus.InRaid && ((CompoundItem)this._item).VitalParts.Contains(slot) && inventoryController != null && this._equipment != null && this._equipment.IsItemEquipped(this._item))
			{
				return new KeyValuePair<EModLockedState, ModSlotView.TooltipData>(EModLockedState.RaidLock, new ModSlotView.TooltipData
				{
					Error = "<color=red>" + "Vital mod weapon in hands".Localized(null) + "</color>",
					ItemName = text
				});
			}
			if (!this.IsChamberLocked(slot))
			{
				return new KeyValuePair<EModLockedState, ModSlotView.TooltipData>(EModLockedState.Unlocked, new ModSlotView.TooltipData
				{
					ItemName = text,
					Error = string.Empty
				});
			}
			if (slot.ID.StartsWith("camora"))
			{
				return new KeyValuePair<EModLockedState, ModSlotView.TooltipData>(EModLockedState.ChamberUnchecked, new ModSlotView.TooltipData
				{
					Error = "<color=#d77400>" + "You need to check the revolver drum".Localized(null) + "</color>"
				});
			}
			return new KeyValuePair<EModLockedState, ModSlotView.TooltipData>(EModLockedState.ChamberUnchecked, new ModSlotView.TooltipData
			{
				Error = "<color=#d77400>" + "You need to check chamber in weapon".Localized(null) + "</color>",
				ItemName = string.Empty
			});
		}

		// Token: 0x0600ED31 RID: 60721 RVA: 0x005C5170 File Offset: 0x005C3370
		public bool IsChamberLocked(Slot slot)
		{
			if (!InGameStatus.InRaid)
			{
				return false;
			}
			if ((slot.ID.StartsWith("chamber") || slot.ID.StartsWith("patron_in_weapon")) && this._item is Weapon)
			{
				return !this._checkedChambers.Contains(this._item.Id);
			}
			if (slot.ID.StartsWith("camora"))
			{
				Weapon weapon = this._item as Weapon;
				if (weapon != null && weapon.GetCurrentMagazine() is CylinderMagazine)
				{
					return !this._checkedChambers.Contains(this._item.Id);
				}
			}
			return false;
		}

		// Token: 0x0600ED32 RID: 60722 RVA: 0x005C5224 File Offset: 0x005C3424
		public void OnAddInWishlist(MongoID templateId, EWishlistGroup group)
		{
			if (templateId != this._item.TemplateId)
			{
				return;
			}
			this._wishlistIcon.gameObject.SetActive(true);
			this._wishlistIcon.sprite = EFTHardSettings.Instance.StaticIcons.WishlistSprites[group];
		}

		// Token: 0x0600ED33 RID: 60723 RVA: 0x005C5278 File Offset: 0x005C3478
		public void OnRemoveFromWishlist(MongoID templateId, EWishlistGroup group)
		{
			if (templateId != this._item.TemplateId)
			{
				return;
			}
			EWishlistGroup ewishlistGroup;
			if (this._wishlist.IsInWishlist(templateId, true, out ewishlistGroup))
			{
				this._wishlistIcon.sprite = EFTHardSettings.Instance.StaticIcons.WishlistSprites[ewishlistGroup];
				return;
			}
			this._wishlistIcon.gameObject.SetActive(false);
		}

		// Token: 0x0600ED34 RID: 60724 RVA: 0x00216F8D File Offset: 0x0021518D
		public void OnChangeWishlistGroup(MongoID templateId, EWishlistGroup group)
		{
			if (templateId != this._item.TemplateId)
			{
				return;
			}
			this._wishlistIcon.sprite = EFTHardSettings.Instance.StaticIcons.WishlistSprites[group];
		}

		// Token: 0x0600ED35 RID: 60725 RVA: 0x005C52DC File Offset: 0x005C34DC
		public override void Close()
		{
			if (this._wishlistIcon != null)
			{
				WishlistManager wishlistManager = this._itemUiContext.WishlistManager;
				wishlistManager.OnAddInWishlist -= this.OnAddInWishlist;
				wishlistManager.OnRemoveFromWishlist -= this.OnRemoveFromWishlist;
				wishlistManager.OnChangeGroup -= this.OnChangeWishlistGroup;
			}
			if (this._itemOwner != null)
			{
				this._itemOwner.RefreshItemEvent -= this.OnRefreshItemEvent;
			}
			this._interactionButtonsContainer.Close();
			this._cameraImage.InitCamera(null);
			this.method_8();
			if (this._weaponPreview != null)
			{
				this._weaponPreview.Hide();
				this._weaponPreviewPool.ReturnToPool(this._weaponPreview);
				this._weaponPreview = null;
			}
			base.Close();
			this._itemController = null;
			this._playerCollections = null;
			this._secondaryTooltip = null;
			this._itemUiContext = null;
			this._itemContext = null;
			this._draggedSlot = null;
			this._itemOwner = null;
			this._skills = null;
			this._item = null;
		}

		// Token: 0x0600ED36 RID: 60726 RVA: 0x00216FC3 File Offset: 0x002151C3
		public bool IsSlotOfItem(ItemAddress address)
		{
			return address.IsChildOf(this._item, false);
		}

		// Token: 0x0600ED38 RID: 60728 RVA: 0x005C53EC File Offset: 0x005C35EC
		[CompilerGenerated]
		public static void CG_Compare<T>(ViewList<ItemAttribute, T> viewList, IReadOnlyCollection<ItemAttribute> changedList) where T : CompactCharacteristicPanel
		{
			using (IEnumerator<KeyValuePair<ItemAttribute, T>> enumerator = viewList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ItemSpecificationPanel.CG_Class2888<T> cg_Class = new ItemSpecificationPanel.CG_Class2888<T>();
					KeyValuePair<ItemAttribute, T> keyValuePair = enumerator.Current;
					ItemAttribute itemAttribute;
					T t;
					keyValuePair.Deconstruct(out itemAttribute, out t);
					cg_Class.attribute = itemAttribute;
					T t2 = t;
					ItemAttribute itemAttribute2 = ((changedList != null) ? changedList.FirstOrDefault<ItemAttribute>(new Func<ItemAttribute, bool>(cg_Class.method_0)) : null);
					t2.CompareWith(itemAttribute2);
				}
			}
		}

		// Token: 0x0600ED39 RID: 60729 RVA: 0x00216FE5 File Offset: 0x002151E5
		[CompilerGenerated]
		public void CG_method_27()
		{
			this._cameraImage.gameObject.SetActive(false);
			this._loader.SetActive(true);
		}

		// Token: 0x0600ED3A RID: 60730 RVA: 0x00217004 File Offset: 0x00215204
		[CompilerGenerated]
		public void CG_method_28()
		{
			this._loader.SetActive(false);
			this._cameraImage.gameObject.SetActive(true);
		}

		// Token: 0x0400B429 RID: 46121
		private const int PREFERRED_MODS_COLUMNS_COUNT = 6;

		// Token: 0x0400B42A RID: 46122
		private const int MAX_INITIAL_MODS_ROWS_COUNT = 3;

		// Token: 0x0400B42B RID: 46123
		[SerializeField]
		public ItemInfoWindowLabels _itemLabels;

		// Token: 0x0400B42C RID: 46124
		[SerializeField]
		public GameObject _loader;

		// Token: 0x0400B42D RID: 46125
		[SerializeField]
		public CameraImage _cameraImage;

		// Token: 0x0400B42E RID: 46126
		[SerializeField]
		public QuestItemViewPanel _questItemViewPanel;

		// Token: 0x0400B42F RID: 46127
		[SerializeField]
		public Image _wishlistIcon;

		// Token: 0x0400B430 RID: 46128
		[SerializeField]
		public Scrollbar _modsScrollBar;

		// Token: 0x0400B431 RID: 46129
		[SerializeField]
		public Transform _modsPanel;

		// Token: 0x0400B432 RID: 46130
		[SerializeField]
		public RectTransform _modsContainer;

		// Token: 0x0400B433 RID: 46131
		[SerializeField]
		public GameObject _masteringPanel;

		// Token: 0x0400B434 RID: 46132
		[SerializeField]
		public TextMeshProUGUI _masteringText;

		// Token: 0x0400B435 RID: 46133
		[SerializeField]
		public Image _masteringBg;

		// Token: 0x0400B436 RID: 46134
		[SerializeField]
		public CharacteristicPanel _charPanelTemplate;

		// Token: 0x0400B437 RID: 46135
		[SerializeField]
		public CharacteristicPanel _charDurability;

		// Token: 0x0400B438 RID: 46136
		[SerializeField]
		public CharacteristicPanel _charMastering;

		// Token: 0x0400B439 RID: 46137
		[SerializeField]
		public InteractionButtonsContainer _interactionButtonsContainer;

		// Token: 0x0400B43A RID: 46138
		[SerializeField]
		public CompactCharacteristicPanel _compactCharTemplate;

		// Token: 0x0400B43B RID: 46139
		[SerializeField]
		public CompactCharacteristicDropdownPanel _compactCharDropdownTemplate;

		// Token: 0x0400B43C RID: 46140
		[SerializeField]
		public ExamineCharacteristicPanel _examineCharacteristicPanel;

		// Token: 0x0400B43D RID: 46141
		[SerializeField]
		public Transform _charPanelContainer;

		// Token: 0x0400B43E RID: 46142
		[SerializeField]
		public ModSlotView _modSlotViewPrefab;

		// Token: 0x0400B43F RID: 46143
		[SerializeField]
		public Transform _compactPanel;

		// Token: 0x0400B440 RID: 46144
		private ItemContext _itemContext;

		// Token: 0x0400B441 RID: 46145
		private Item _item;

		// Token: 0x0400B442 RID: 46146
		private InventoryEquipment _equipment;

		// Token: 0x0400B443 RID: 46147
		private HandbookNode _handbookNode;

		// Token: 0x0400B444 RID: 46148
		private ItemController _itemController;

		// Token: 0x0400B445 RID: 46149
		private ItemUiContext _itemUiContext;

		// Token: 0x0400B446 RID: 46150
		private SkillManager _skills;

		// Token: 0x0400B447 RID: 46151
		private IItemOwner _itemOwner;

		// Token: 0x0400B448 RID: 46152
		private SimpleTooltip _secondaryTooltip;

		// Token: 0x0400B449 RID: 46153
		private GridLayoutGroup _compactLayoutGroup;

		// Token: 0x0400B44A RID: 46154
		private List<MongoID> _checkedChambers;

		// Token: 0x0400B44B RID: 46155
		private CompoundItem[] _playerCollections;

		// Token: 0x0400B44C RID: 46156
		private ViewList<ItemAttribute, CompactCharacteristicPanel> _compactBarAttributeViewers;

		// Token: 0x0400B44D RID: 46157
		private ViewList<ItemAttribute, CharacteristicPanel> _fullBarAttributeViewers;

		// Token: 0x0400B44E RID: 46158
		private ViewList<ItemAttribute, CompactCharacteristicDropdownPanel> _createdCompatibleAttrivieViewers;

		// Token: 0x0400B44F RID: 46159
		private WeaponPreviewPool _weaponPreviewPool;

		// Token: 0x0400B450 RID: 46160
		private WeaponPreview _weaponPreview;

		// Token: 0x0400B451 RID: 46161
		private float _previousWidth;

		// Token: 0x0400B452 RID: 46162
		private bool _requiresExamination;

		// Token: 0x0400B453 RID: 46163
		private Slot _draggedSlot;

		// Token: 0x0400B454 RID: 46164
		private readonly CompositeDisposable _modViewsCompositeDisposable = new CompositeDisposable();

		// Token: 0x0400B455 RID: 46165
		private LayoutElement _layoutElement;

		// Token: 0x0400B456 RID: 46166
		private WishlistManager _wishlist;

		// Token: 0x0200348B RID: 13451
		public class FakeSlot : Slot
		{
			// Token: 0x17003402 RID: 13314
			// (get) Token: 0x06014C14 RID: 85012 RVA: 0x0025957D File Offset: 0x0025777D
			public override Item ParentItem
			{
				get
				{
					return this._containedItem.Parent.Container.ParentItem;
				}
			}

			// Token: 0x17003403 RID: 13315
			// (get) Token: 0x06014C15 RID: 85013 RVA: 0x00259594 File Offset: 0x00257794
			public override Item ContainedItem
			{
				get
				{
					return this._containedItem;
				}
			}

			// Token: 0x06014C16 RID: 85014 RVA: 0x0025959C File Offset: 0x0025779C
			public FakeSlot(Item containedItem)
				: base("patron_in_weapon", Array.Empty<ItemFilter>(), false, EParentMergeType.Merge)
			{
				this._containedItem = containedItem;
			}

			// Token: 0x04011757 RID: 71511
			[NonSerialized]
			public Item _containedItem;
		}

		// Token: 0x0200348C RID: 13452
		[CompilerGenerated]
		[Serializable]
		public class CG_Class2882
		{
			// Token: 0x06014C19 RID: 85017 RVA: 0x002595CB File Offset: 0x002577CB
			public string method_0(string x)
			{
				return x.Localized(null);
			}

			// Token: 0x06014C1A RID: 85018 RVA: 0x002595D4 File Offset: 0x002577D4
			public float method_1()
			{
				return 0f;
			}

			// Token: 0x06014C1B RID: 85019 RVA: 0x002595DB File Offset: 0x002577DB
			public bool method_2(ItemAttribute x)
			{
				return x.Id.Equals(EItemAttributeId.Durability);
			}

			// Token: 0x06014C1C RID: 85020 RVA: 0x002595EF File Offset: 0x002577EF
			public bool method_3(ItemAttribute x)
			{
				return x.DisplayType() == EItemAttributeDisplayType.FullBar;
			}

			// Token: 0x06014C1D RID: 85021 RVA: 0x002595FF File Offset: 0x002577FF
			public bool method_4(ItemAttribute x)
			{
				return x.DisplayType() == EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06014C1E RID: 85022 RVA: 0x0025960F File Offset: 0x0025780F
			public bool method_5(ItemAttribute x)
			{
				return x.DisplayType() == EItemAttributeDisplayType.CompactWithTooltip;
			}

			// Token: 0x06014C1F RID: 85023 RVA: 0x0025961F File Offset: 0x0025781F
			public bool method_6(ArmorComponent x)
			{
				return x.ArmorClass > 0;
			}

			// Token: 0x06014C20 RID: 85024 RVA: 0x0025962A File Offset: 0x0025782A
			public float method_7(ArmorComponent x)
			{
				return x.Repairable.Durability;
			}

			// Token: 0x06014C21 RID: 85025 RVA: 0x00259637 File Offset: 0x00257837
			public EItemAttributeDisplayType method_8()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06014C22 RID: 85026 RVA: 0x0025963A File Offset: 0x0025783A
			public string method_9(Weapon item)
			{
				return item.ShortName.Localized(null) + " (" + ItemSpecificationPanel.GetParentName(item) + ")";
			}

			// Token: 0x06014C23 RID: 85027 RVA: 0x0025965D File Offset: 0x0025785D
			public EItemAttributeDisplayType method_10()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06014C24 RID: 85028 RVA: 0x00259660 File Offset: 0x00257860
			public EItemAttributeDisplayType method_11()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06014C25 RID: 85029 RVA: 0x00259663 File Offset: 0x00257863
			public bool method_12(ItemAttribute x)
			{
				return x.DisplayType() == EItemAttributeDisplayType.FullBar;
			}

			// Token: 0x06014C26 RID: 85030 RVA: 0x00259673 File Offset: 0x00257873
			public bool method_13(ItemAttribute x)
			{
				return x.DisplayType() == EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06014C27 RID: 85031 RVA: 0x00259683 File Offset: 0x00257883
			public bool method_14(ItemAttribute x)
			{
				return x.DisplayType() == EItemAttributeDisplayType.CompactWithTooltip;
			}

			// Token: 0x06014C28 RID: 85032 RVA: 0x00259693 File Offset: 0x00257893
			public bool method_15(ItemAttribute x)
			{
				return x.Id.Equals(EItemAttributeId.Durability);
			}

			// Token: 0x06014C29 RID: 85033 RVA: 0x002596A7 File Offset: 0x002578A7
			public ItemSpecificationPanel.FakeSlot method_16(Item ammo)
			{
				return new ItemSpecificationPanel.FakeSlot(ammo);
			}

			// Token: 0x04011758 RID: 71512
			public static readonly ItemSpecificationPanel.CG_Class2882 CG_Class2882 = new ItemSpecificationPanel.CG_Class2882();

			// Token: 0x04011759 RID: 71513
			public static Func<string, string> func_0;

			// Token: 0x0401175A RID: 71514
			public static Func<float> func_1;

			// Token: 0x0401175B RID: 71515
			public static Predicate<ItemAttribute> predicate_0;

			// Token: 0x0401175C RID: 71516
			public static Func<ItemAttribute, bool> func_2;

			// Token: 0x0401175D RID: 71517
			public static Func<ItemAttribute, bool> func_3;

			// Token: 0x0401175E RID: 71518
			public static Func<ItemAttribute, bool> func_4;

			// Token: 0x0401175F RID: 71519
			public static Func<ArmorComponent, bool> func_5;

			// Token: 0x04011760 RID: 71520
			public static Func<ArmorComponent, float> func_6;

			// Token: 0x04011761 RID: 71521
			public static Func<EItemAttributeDisplayType> func_7;

			// Token: 0x04011762 RID: 71522
			public static Func<Weapon, string> func_8;

			// Token: 0x04011763 RID: 71523
			public static Func<EItemAttributeDisplayType> func_9;

			// Token: 0x04011764 RID: 71524
			public static Func<EItemAttributeDisplayType> func_10;

			// Token: 0x04011765 RID: 71525
			public static Func<ItemAttribute, bool> func_11;

			// Token: 0x04011766 RID: 71526
			public static Func<ItemAttribute, bool> func_12;

			// Token: 0x04011767 RID: 71527
			public static Func<ItemAttribute, bool> func_13;

			// Token: 0x04011768 RID: 71528
			public static Predicate<ItemAttribute> predicate_1;

			// Token: 0x04011769 RID: 71529
			public static Func<Item, ItemSpecificationPanel.FakeSlot> func_14;
		}

		// Token: 0x0200348D RID: 13453
		[CompilerGenerated]
		public class CG_Show
		{
			// Token: 0x06014C2B RID: 85035 RVA: 0x006FA550 File Offset: 0x006F8750
			public void method_0()
			{
				this.itemSpecificationPanel_0._itemOwner.RefreshItemEvent -= this.itemSpecificationPanel_0.OnRefreshItemEvent;
				this.itemSpecificationPanel_0._itemOwner.AddItemEvent -= this.itemSpecificationPanel_0.OnItemAddedEvent;
				this.itemSpecificationPanel_0._itemOwner.RemoveItemEvent -= this.itemSpecificationPanel_0.OnRemoveFromSlotEvent;
			}

			// Token: 0x06014C2C RID: 85036 RVA: 0x002596B7 File Offset: 0x002578B7
			public void method_1()
			{
				this.itemSpecificationPanel_0._itemController.ExamineEvent -= this.itemSpecificationPanel_0.OnItemExaminedEvent;
			}

			// Token: 0x06014C2D RID: 85037 RVA: 0x002596DA File Offset: 0x002578DA
			public void method_2()
			{
				this.inventoryController.OnChamberCheck -= this.itemSpecificationPanel_0.OnRefreshItemEvent;
			}

			// Token: 0x0401176A RID: 71530
			public ItemSpecificationPanel itemSpecificationPanel_0;

			// Token: 0x0401176B RID: 71531
			public InventoryController inventoryController;
		}

		// Token: 0x0200348E RID: 13454
		[CompilerGenerated]
		public class CG_Class2884
		{
			// Token: 0x06014C2F RID: 85039 RVA: 0x00259700 File Offset: 0x00257900
			public float method_0()
			{
				if (!this.itemSpecificationPanel_0.Examined)
				{
					return 0f;
				}
				return this.mastered.LevelProgress * (float)this.mastered.LevelingThreshold;
			}

			// Token: 0x0401176C RID: 71532
			public ItemSpecificationPanel itemSpecificationPanel_0;

			// Token: 0x0401176D RID: 71533
			public Mastering mastered;
		}

		// Token: 0x0200348F RID: 13455
		[CompilerGenerated]
		public class CG_RecreateAttributeBars2
		{
			// Token: 0x06014C31 RID: 85041 RVA: 0x006FA5C0 File Offset: 0x006F87C0
			public string method_0()
			{
				IEnumerable<ArmorHolderComponent> suitableArmorHolders = this.armorPlate.GetSuitableArmorHolders(this.itemSpecificationPanel_0._playerCollections);
				StringBuilder stringBuilder = new StringBuilder();
				foreach (ArmorHolderComponent armorHolderComponent in suitableArmorHolders)
				{
					stringBuilder.AppendLine(armorHolderComponent.Item.LocalizedShortName() + " (" + ItemSpecificationPanel.GetParentName(armorHolderComponent.Item) + ")");
				}
				string text = stringBuilder.ToString();
				if (text.Length > 0)
				{
					return text;
				}
				return "NOTHING".Localized(null);
			}

			// Token: 0x06014C32 RID: 85042 RVA: 0x00259735 File Offset: 0x00257935
			public void method_1(ItemAttribute attribute, CharacteristicPanel viewer)
			{
				viewer.Show(attribute, this.itemSpecificationPanel_0._secondaryTooltip, this.itemSpecificationPanel_0.Examined, 100);
			}

			// Token: 0x06014C33 RID: 85043 RVA: 0x00259756 File Offset: 0x00257956
			public void method_2(ItemAttribute attribute, CompactCharacteristicPanel viewer)
			{
				viewer.Show(attribute, this.itemSpecificationPanel_0._secondaryTooltip, this.itemSpecificationPanel_0.Examined, 100);
			}

			// Token: 0x06014C34 RID: 85044 RVA: 0x00259777 File Offset: 0x00257977
			public void method_3(ItemAttribute attribute, CompactCharacteristicDropdownPanel viewer)
			{
				viewer.Show(attribute, this.itemSpecificationPanel_0._secondaryTooltip, this.itemSpecificationPanel_0.Examined, 100);
			}

			// Token: 0x0401176E RID: 71534
			public ArmorPlate armorPlate;

			// Token: 0x0401176F RID: 71535
			public ItemSpecificationPanel itemSpecificationPanel_0;
		}

		// Token: 0x02003490 RID: 13456
		[CompilerGenerated]
		public class CG_RecreateAttributeBars1
		{
			// Token: 0x06014C36 RID: 85046 RVA: 0x002597A0 File Offset: 0x002579A0
			public float method_0()
			{
				return this.maxDurability;
			}

			// Token: 0x06014C37 RID: 85047 RVA: 0x006FA668 File Offset: 0x006F8868
			public string method_1()
			{
				return Math.Round((double)this.maxDurability, 1).ToString(CultureInfo.InvariantCulture);
			}

			// Token: 0x04011770 RID: 71536
			public float maxDurability;
		}

		// Token: 0x02003491 RID: 13457
		[CompilerGenerated]
		public class CG_RecreateAttributeBars
		{
			// Token: 0x06014C39 RID: 85049 RVA: 0x002597B0 File Offset: 0x002579B0
			public string method_0()
			{
				if (this.weaponNames.Length == 0)
				{
					return "NOTHING".Localized(null);
				}
				return this.weaponNames.CastToStringValue<string>("\n", false);
			}

			// Token: 0x04011771 RID: 71537
			public string[] weaponNames;
		}

		// Token: 0x02003492 RID: 13458
		[CompilerGenerated]
		public class CG_Class2888<T> where T : CompactCharacteristicPanel
		{
			// Token: 0x06014C3B RID: 85051 RVA: 0x002597E0 File Offset: 0x002579E0
			public bool method_0(ItemAttribute attr)
			{
				return this.attribute.Id.Equals(attr.Id);
			}

			// Token: 0x04011772 RID: 71538
			public ItemAttribute attribute;
		}

		// Token: 0x02003493 RID: 13459
		[CompilerGenerated]
		public class CG_ProcessCompactCells
		{
			// Token: 0x06014C3D RID: 85053 RVA: 0x00259800 File Offset: 0x00257A00
			public bool method_0(KeyValuePair<ItemAttribute, CompactCharacteristicPanel> view)
			{
				return 30f + view.Value.TextWidth > this.cellSize;
			}

			// Token: 0x04011773 RID: 71539
			public float cellSize;
		}

		// Token: 0x02003494 RID: 13460
		[CompilerGenerated]
		public class CG_CreateModSlots1
		{
			// Token: 0x06014C3F RID: 85055 RVA: 0x006FA690 File Offset: 0x006F8890
			public void method_0(DragItemContext dragItemContext)
			{
				if (dragItemContext != null)
				{
					this.itemSpecificationPanel_0.OnCompareRequired(this.slot, dragItemContext);
					return;
				}
				if (this.itemSpecificationPanel_0._draggedSlot != null)
				{
					this.itemSpecificationPanel_0.OnCompareRequired(this.itemSpecificationPanel_0._draggedSlot, null);
					return;
				}
				this.itemSpecificationPanel_0.OnResetCompare();
			}

			// Token: 0x06014C40 RID: 85056 RVA: 0x00259824 File Offset: 0x00257A24
			public void method_1()
			{
				this.itemSpecificationPanel_0._draggedSlot = this.slot;
				this.itemSpecificationPanel_0.OnCompareRequired(this.slot, null);
			}

			// Token: 0x04011774 RID: 71540
			public Slot slot;

			// Token: 0x04011775 RID: 71541
			public ItemSpecificationPanel itemSpecificationPanel_0;
		}

		// Token: 0x02003495 RID: 13461
		[CompilerGenerated]
		public class CG_CreateModSlots
		{
			// Token: 0x06014C42 RID: 85058 RVA: 0x006FA6E4 File Offset: 0x006F88E4
			public void method_0()
			{
				this.modSlotView.OnItemHover -= this.CG_CreateModSlots1.method_0;
				this.modSlotView.OnDragStarted -= this.CG_CreateModSlots1.method_1;
				this.modSlotView.OnDragCancelled -= this.CG_CreateModSlots1.itemSpecificationPanel_0.OnResetCompare;
			}

			// Token: 0x04011776 RID: 71542
			public ModSlotView modSlotView;

			// Token: 0x04011777 RID: 71543
			public ItemSpecificationPanel.CG_CreateModSlots1 CG_CreateModSlots1;
		}

		// Token: 0x02003496 RID: 13462
		[CompilerGenerated]
		public class CG_SyncCompareAttributes
		{
			// Token: 0x06014C44 RID: 85060 RVA: 0x006FA74C File Offset: 0x006F894C
			public bool method_0(ItemAttribute attribute)
			{
				ItemSpecificationPanel.CG_Class2893 cg_Class = new ItemSpecificationPanel.CG_Class2893();
				cg_Class.attribute = attribute;
				return this.itemSpecificationPanel_0._item.Attributes.Find(new Predicate<ItemAttribute>(cg_Class.method_0)) == null;
			}

			// Token: 0x06014C45 RID: 85061 RVA: 0x006FA78C File Offset: 0x006F898C
			public bool method_1(ItemAttribute attribute)
			{
				ItemSpecificationPanel.CG_Class2894 cg_Class = new ItemSpecificationPanel.CG_Class2894();
				cg_Class.attribute = attribute;
				return this.itemSpecificationPanel_0._item.Attributes.Find(new Predicate<ItemAttribute>(cg_Class.method_0)) == null && this.newAttributes.Find(new Predicate<ItemAttribute>(cg_Class.method_1)) == null;
			}

			// Token: 0x04011778 RID: 71544
			public ItemSpecificationPanel itemSpecificationPanel_0;

			// Token: 0x04011779 RID: 71545
			public List<ItemAttribute> newAttributes;
		}

		// Token: 0x02003497 RID: 13463
		[CompilerGenerated]
		public class CG_Class2893
		{
			// Token: 0x06014C47 RID: 85063 RVA: 0x00259861 File Offset: 0x00257A61
			public bool method_0(ItemAttribute a)
			{
				return a.Id.Equals(this.attribute.Id);
			}

			// Token: 0x0401177A RID: 71546
			public ItemAttribute attribute;
		}

		// Token: 0x02003498 RID: 13464
		[CompilerGenerated]
		public class CG_Class2894
		{
			// Token: 0x06014C49 RID: 85065 RVA: 0x00259881 File Offset: 0x00257A81
			public bool method_0(ItemAttribute a)
			{
				return a.Id.Equals(this.attribute.Id);
			}

			// Token: 0x06014C4A RID: 85066 RVA: 0x00259899 File Offset: 0x00257A99
			public bool method_1(ItemAttribute a)
			{
				return a.Id.Equals(this.attribute.Id);
			}

			// Token: 0x0401177B RID: 71547
			public ItemAttribute attribute;
		}
	}
}

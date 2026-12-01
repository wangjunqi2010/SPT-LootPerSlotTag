using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.WeaponModding;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x0200270D RID: 9997
	[UsedImplicitly]
	public sealed class ItemSpecificationPanel : UIElement
	{
		// Token: 0x1700211D RID: 8477
		// (get) Token: 0x0600E447 RID: 58439 RVA: 0x003BA8F4 File Offset: 0x003B8AF4
		private bool Boolean_0
		{
			get
			{
				return !this.bool_0 || this.gclass2572_0.Examined(this.item_0);
			}
		}

		// Token: 0x1700211E RID: 8478
		// (get) Token: 0x0600E448 RID: 58440 RVA: 0x003BA911 File Offset: 0x003B8B11
		private string String_0
		{
			get
			{
				if (!this.Boolean_0)
				{
					return "Unknown item".Localized(null);
				}
				return Singleton<ItemFactory>.Instance.BriefItemName(this.item_0, this.item_0.Name.Localized(null));
			}
		}

		// Token: 0x0600E449 RID: 58441 RVA: 0x003BA948 File Offset: 0x003B8B48
		[UsedImplicitly]
		private void Awake()
		{
			this.gridLayoutGroup_0 = this._compactPanel.GetComponent<GridLayoutGroup>();
			this.layoutElement_0 = base.GetComponent<LayoutElement>();
		}

		// Token: 0x0600E44A RID: 58442 RVA: 0x003BA968 File Offset: 0x003B8B68
		[UsedImplicitly]
		private void Update()
		{
			float width = ((RectTransform)this._compactPanel).rect.width;
			float num = width - this.float_0;
			if (Mathf.Abs(num) > 1f)
			{
				this.float_0 = width;
				this.method_10(num);
			}
		}

		// Token: 0x0600E44B RID: 58443 RVA: 0x003BA9B4 File Offset: 0x003B8BB4
		public void Show(GClass2623 itemContext, Profile profile, InventoryControllerClass inventoryController, LootItemClass[] playerCollections, SkillManager skills, WeaponPreviewPool weaponPreviewPool, ItemUiContext itemUiContext, GClass2817<EItemInfoButton> contextInteractions, SimpleTooltip secondaryTooltip)
		{
			base.ShowGameObject();
			this._loader.SetActive(false);
			this.weaponPreviewPool_0 = weaponPreviewPool;
			this.weaponPreview_0 = this.weaponPreviewPool_0.GetWeaponPreview();
			this.gclass2623_0 = itemContext;
			this.item_0 = itemContext.Item;
			GClass2691 instance = Singleton<GClass2691>.Instance;
			if (((instance != null) ? instance.StructuredItems : null) != null)
			{
				this.gclass2694_0 = instance.StructuredItems[this.item_0.TemplateId];
			}
			this.list_0 = profile.CheckedChambers;
			this.gclass2572_0 = inventoryController;
			this.bool_0 = contextInteractions.ExaminationRequired;
			if (Singleton<GClass2691>.Instantiated)
			{
				this.gclass2694_0 = Singleton<GClass2691>.Instance.StructuredItems[this.item_0.TemplateId];
			}
			this.iitemOwner_0 = this.item_0.Owner;
			this.itemUiContext_0 = itemUiContext;
			this.gclass2443_0 = playerCollections;
			this.skillManager_0 = skills;
			this.simpleTooltip_0 = secondaryTooltip;
			this._cameraImage.InitCamera(this.weaponPreview_0.WeaponPreviewCamera);
			this._itemLabels.Close();
			this._itemLabels.Show(this.weaponPreview_0, true);
			if (this.iitemOwner_0 != null)
			{
				this.iitemOwner_0.RefreshItemEvent += this.method_9;
			}
			this.gclass2572_0.OnChamberCheck += this.OnRefreshItemEvent;
			this.gclass2572_0.ExamineEvent += this.OnItemExaminedEvent;
			this.method_7();
			this.weaponPreview_0.ResetRotator(-1.5f);
			this.method_1();
			this.method_0();
			this.method_4(contextInteractions);
		}

		// Token: 0x0600E44C RID: 58444 RVA: 0x003BAB51 File Offset: 0x003B8D51
		private void method_0()
		{
			this._itemLabels.method_0(this.String_0);
		}

		// Token: 0x0600E44D RID: 58445 RVA: 0x003BAB64 File Offset: 0x003B8D64
		private void method_1()
		{
			this._modsScrollBar.value = 0f;
			string text = " > ";
			GClass2694 gclass = this.gclass2694_0;
			string[] array;
			if (gclass != null)
			{
				if ((array = gclass.Category.Select<string, string>(new Func<string, string>(ItemSpecificationPanel.Class2407.class2407_0.method_0)).ToArray<string>()) != null)
				{
					goto IL_005A;
				}
			}
			array = new string[0];
			IL_005A:
			string text2 = string.Join(text, array);
			Weapon weapon = this.item_0 as Weapon;
			LootItemClass lootItemClass = this.item_0 as LootItemClass;
			bool flag = (lootItemClass != null && (lootItemClass.Slots.Length != 0 || (weapon != null && weapon.Chambers.Length != 0))) || this.item_0 is GClass2480;
			this._itemLabels.method_1(this.Boolean_0 ? text2 : "?", false);
			this._itemLabels.method_2(this.Boolean_0 ? this.item_0.Description.Localized(null) : string.Empty);
			this._itemLabels.method_3(this.item_0.GetTruncatedWeightString() + " kg".Localized(null));
			this._examineCharacteristicPanel.Show(this.item_0, this.gclass2572_0);
			this.method_5();
			this._modsPanel.gameObject.SetActive(flag);
			this._masteringBg.gameObject.SetActive(weapon != null);
			this._masteringPanel.gameObject.SetActive(weapon != null);
			this.method_2();
			this._charMastering.Dispose();
			this._charDurability.Dispose();
			if (weapon != null && this.skillManager_0 != null)
			{
				ItemSpecificationPanel.Class2406 @class = new ItemSpecificationPanel.Class2406();
				@class.itemSpecificationPanel_0 = this;
				@class.mastered = this.skillManager_0.GetMastering(weapon.TemplateId);
				GClass2563 gclass2 = new GClass2563(EItemAttributeId.Mastering);
				string text3 = "WEAPON MASTERING (0{0})";
				GClass1634 mastered = @class.mastered;
				gclass2.Name = string.Format(text3, (mastered != null) ? (mastered.Level + 1) : 1);
				GClass2563 gclass3 = gclass2;
				MasteringCharacteristicPanel masteringCharacteristicPanel = this._charMastering as MasteringCharacteristicPanel;
				if (@class.mastered != null)
				{
					gclass3.Base = new Func<float>(@class.method_0);
					if (masteringCharacteristicPanel != null)
					{
						masteringCharacteristicPanel.MaxVal = @class.mastered.LevelingThreshold;
						gclass3.Range = new Vector2(0f, (float)@class.mastered.LevelingThreshold);
					}
				}
				else
				{
					gclass3.Base = new Func<float>(ItemSpecificationPanel.Class2407.class2407_0.method_1);
					if (masteringCharacteristicPanel != null)
					{
						gclass3.Range = new Vector2(0f, (float)masteringCharacteristicPanel.MaxVal);
					}
				}
				this.UI.AddDisposable<CharacteristicPanel>(this._charMastering);
				this._charMastering.Show(gclass3, this.simpleTooltip_0, this.Boolean_0, 100);
				this._charMastering.SetValues();
				TMP_Text masteringText = this._masteringText;
				string text4 = "0{0}";
				GClass1634 mastered2 = @class.mastered;
				masteringText.text = string.Format(text4, (mastered2 != null) ? (mastered2.Level + 1) : 1);
				this.UI.AddDisposable<CharacteristicPanel>(this._charDurability);
				this._charDurability.Show(weapon.Attributes.Find(new Predicate<ItemAttributeClass>(ItemSpecificationPanel.Class2407.class2407_0.method_2)), this.simpleTooltip_0, this.Boolean_0, weapon.Repairable.TemplateDurability);
				weapon.UpdateAttributes();
				this._charDurability.gameObject.SetActive(this.Boolean_0);
				this._charMastering.gameObject.SetActive(this.Boolean_0);
			}
			if (flag)
			{
				this.method_8();
				this.method_13(lootItemClass);
				Vector3 localPosition = this._modsContainer.localPosition;
				localPosition = new Vector3(0f, localPosition.y, localPosition.z);
				this._modsContainer.localPosition = localPosition;
			}
			this._examineCharacteristicPanel.gameObject.SetActive(!this.Boolean_0);
			this._cameraImage.SetRawImageColor(this.Boolean_0 ? Color.white : new Color32(0, 0, 0, byte.MaxValue));
		}

		// Token: 0x0600E44E RID: 58446 RVA: 0x003BAF8C File Offset: 0x003B918C
		private void method_2()
		{
			Profile profile;
			if (this._questItemViewPanel != null && (profile = this.gclass2572_0.Profile as Profile) != null)
			{
				this._questItemViewPanel.Show(profile, this.item_0, (this.itemUiContext_0 != null) ? this.itemUiContext_0.Tooltip : null);
			}
		}

		// Token: 0x0600E44F RID: 58447 RVA: 0x003BAFEC File Offset: 0x003B91EC
		private void method_3(object sender, EventArgs e)
		{
			CompactCharacteristicPanel compactCharacteristicPanel = sender as CompactCharacteristicPanel;
			if (compactCharacteristicPanel == null)
			{
				return;
			}
			compactCharacteristicPanel.OnTextWidthCalculated -= this.method_3;
			this.method_10(0f);
		}

		// Token: 0x0600E450 RID: 58448 RVA: 0x003BB027 File Offset: 0x003B9227
		private void method_4([CanBeNull] GClass2817<EItemInfoButton> contextInteractions)
		{
			this._interactionButtonsContainer.SubMenuContainer = base.transform;
			this._interactionButtonsContainer.Show<EItemInfoButton>(contextInteractions, null, new List<EItemInfoButton> { EItemInfoButton.Inspect }, this.item_0, null, false);
		}

		// Token: 0x0600E451 RID: 58449 RVA: 0x003BB05C File Offset: 0x003B925C
		private void method_5()
		{
			GClass2869<ItemAttributeClass, CharacteristicPanel> gclass = this.gclass2869_1;
			if (gclass != null)
			{
				gclass.Dispose();
			}
			GClass2869<ItemAttributeClass, CompactCharacteristicPanel> gclass2 = this.gclass2869_0;
			if (gclass2 != null)
			{
				gclass2.Dispose();
			}
			GClass2869<ItemAttributeClass, CompactCharacteristicDropdownPanel> gclass3 = this.gclass2869_2;
			if (gclass3 != null)
			{
				gclass3.Dispose();
			}
			List<ItemAttributeClass> list = this.item_0.Attributes.Where<ItemAttributeClass>(new Func<ItemAttributeClass, bool>(ItemSpecificationPanel.Class2407.class2407_0.method_3)).ToList<ItemAttributeClass>();
			List<ItemAttributeClass> list2 = this.item_0.Attributes.Where<ItemAttributeClass>(new Func<ItemAttributeClass, bool>(ItemSpecificationPanel.Class2407.class2407_0.method_4)).ToList<ItemAttributeClass>();
			List<ItemAttributeClass> list3 = this.item_0.Attributes.Where<ItemAttributeClass>(new Func<ItemAttributeClass, bool>(ItemSpecificationPanel.Class2407.class2407_0.method_5)).ToList<ItemAttributeClass>();
			ArmorComponent[] array = this.item_0.GetItemComponentsInChildren<ArmorComponent>(true).Where<ArmorComponent>(new Func<ArmorComponent, bool>(ItemSpecificationPanel.Class2407.class2407_0.method_6)).ToArray<ArmorComponent>();
			if (array.Any<ArmorComponent>())
			{
				ItemSpecificationPanel.Class2408 @class = new ItemSpecificationPanel.Class2408();
				@class.maxDurability = array.Sum<ArmorComponent>(new Func<ArmorComponent, float>(ItemSpecificationPanel.Class2407.class2407_0.method_7));
				List<ItemAttributeClass> list4 = list2;
				int num = 0;
				ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.ArmorPoints);
				itemAttributeClass.Name = EItemAttributeId.ArmorPoints.GetName();
				itemAttributeClass.Base = new Func<float>(@class.method_0);
				itemAttributeClass.StringValue = new Func<string>(@class.method_1);
				itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(ItemSpecificationPanel.Class2407.class2407_0.method_8);
				list4.Insert(num, itemAttributeClass);
			}
			Mod mod;
			if ((mod = this.item_0 as Mod) != null)
			{
				ItemSpecificationPanel.Class2409 class2 = new ItemSpecificationPanel.Class2409();
				Weapon[] array2 = mod.GetSuitableWeapons(this.gclass2443_0).ToArray<Weapon>();
				class2.weaponNames = array2.Select<Weapon, string>(new Func<Weapon, string>(ItemSpecificationPanel.Class2407.class2407_0.method_9)).ToArray<string>();
				List<ItemAttributeClass> list5 = list3;
				ItemAttributeClass itemAttributeClass2 = new ItemAttributeClass(EItemAttributeId.CompatibleWith);
				itemAttributeClass2.Name = EItemAttributeId.CompatibleWith.GetName();
				itemAttributeClass2.StringValue = new Func<string>(class2.method_0);
				itemAttributeClass2.DisplayType = new Func<EItemAttributeDisplayType>(ItemSpecificationPanel.Class2407.class2407_0.method_10);
				list5.Add(itemAttributeClass2);
			}
			this.gclass2869_1 = new GClass2869<ItemAttributeClass, CharacteristicPanel>(list, this._charPanelTemplate, this._charPanelContainer, new Action<ItemAttributeClass, CharacteristicPanel>(this.method_20));
			this.gclass2869_0 = new GClass2869<ItemAttributeClass, CompactCharacteristicPanel>(list2, this._compactCharTemplate, this._compactPanel, new Action<ItemAttributeClass, CompactCharacteristicPanel>(this.method_21));
			this.gclass2869_2 = new GClass2869<ItemAttributeClass, CompactCharacteristicDropdownPanel>(list3, this._compactCharDropdownTemplate, this._compactPanel, new Action<ItemAttributeClass, CompactCharacteristicDropdownPanel>(this.method_22));
			if (this.gclass2869_0.Any())
			{
				this.gclass2869_0.Last().Value.OnTextWidthCalculated += this.method_3;
			}
			this.method_10(0f);
			this.method_6(null);
		}

		// Token: 0x0600E452 RID: 58450 RVA: 0x003BB384 File Offset: 0x003B9584
		private void method_6(Item compareItem)
		{
			List<ItemAttributeClass> list;
			if (compareItem == null)
			{
				list = null;
			}
			else
			{
				list = compareItem.Attributes.Where<ItemAttributeClass>(new Func<ItemAttributeClass, bool>(ItemSpecificationPanel.Class2407.class2407_0.method_11)).ToList<ItemAttributeClass>();
			}
			List<ItemAttributeClass> list2 = list;
			List<ItemAttributeClass> list3;
			if (compareItem == null)
			{
				list3 = null;
			}
			else
			{
				list3 = compareItem.Attributes.Where<ItemAttributeClass>(new Func<ItemAttributeClass, bool>(ItemSpecificationPanel.Class2407.class2407_0.method_12)).ToList<ItemAttributeClass>();
			}
			List<ItemAttributeClass> list4 = list3;
			List<ItemAttributeClass> list5;
			if (compareItem == null)
			{
				list5 = null;
			}
			else
			{
				list5 = compareItem.Attributes.Where<ItemAttributeClass>(new Func<ItemAttributeClass, bool>(ItemSpecificationPanel.Class2407.class2407_0.method_13)).ToList<ItemAttributeClass>();
			}
			List<ItemAttributeClass> list6 = list5;
			ItemSpecificationPanel.smethod_1<CharacteristicPanel>(this.gclass2869_1, list2);
			ItemSpecificationPanel.smethod_1<CompactCharacteristicPanel>(this.gclass2869_0, list4);
			ItemSpecificationPanel.smethod_1<CompactCharacteristicDropdownPanel>(this.gclass2869_2, list6);
			Weapon weapon;
			if ((weapon = compareItem as Weapon) != null)
			{
				this._charDurability.CompareWith(weapon.Attributes.Find(new Predicate<ItemAttributeClass>(ItemSpecificationPanel.Class2407.class2407_0.method_14)));
				return;
			}
			if (compareItem == null)
			{
				this._charDurability.CompareWith(null);
			}
		}

		// Token: 0x0600E453 RID: 58451 RVA: 0x003BB4A8 File Offset: 0x003B96A8
		private void method_7()
		{
			this.weaponPreview_0.SetupItemPreview(this.item_0, new Action(this.method_23), new Action(this.method_24), null, true, null, false);
		}

		// Token: 0x0600E454 RID: 58452 RVA: 0x003BB4EC File Offset: 0x003B96EC
		private void method_8()
		{
			this.gclass687_0.Dispose();
			for (int i = this._modsContainer.childCount - 1; i >= 0; i--)
			{
				Transform child = this._modsContainer.GetChild(i);
				child.GetComponent<SlotView>().Close();
				global::UnityEngine.Object.DestroyImmediate(child.gameObject);
			}
			this.method_14();
		}

		// Token: 0x0600E455 RID: 58453 RVA: 0x003BB544 File Offset: 0x003B9744
		private static string smethod_0(Item item)
		{
			Item parentItem = item.Parent.Container.ParentItem;
			string text;
			if (parentItem is StashClass)
			{
				text = "Stash".Localized(null);
			}
			else if (parentItem is EquipmentClass)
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

		// Token: 0x0600E456 RID: 58454 RVA: 0x003BB5AB File Offset: 0x003B97AB
		public void OnRemoveFromSlotEvent(GEventArgs3 eventArgs)
		{
			if (eventArgs.Status != CommandStatus.Succeed)
			{
				return;
			}
			if (this.method_19(eventArgs.From))
			{
				this.method_11();
				this.method_12(eventArgs.From);
				this.method_0();
				return;
			}
		}

		// Token: 0x0600E457 RID: 58455 RVA: 0x003BB5DE File Offset: 0x003B97DE
		private void method_9(GEventArgs22 eventArgs)
		{
			if (this.item_0 is MagazineClass && eventArgs.Item == this.item_0)
			{
				this.method_11();
			}
		}

		// Token: 0x0600E458 RID: 58456 RVA: 0x003BB604 File Offset: 0x003B9804
		public void OnItemExaminedEvent(GEventArgs6 eventArgs)
		{
			if (eventArgs.Item.TemplateId == this.item_0.TemplateId && eventArgs.Status == CommandStatus.Succeed)
			{
				this.method_1();
				this._cameraImage.SetRawImageColor(Color.white);
			}
			this._examineCharacteristicPanel.Show(this.item_0, this.gclass2572_0);
			this.method_0();
		}

		// Token: 0x0600E459 RID: 58457 RVA: 0x003BB66F File Offset: 0x003B986F
		public void OnItemAddedEvent(GEventArgs2 eventArgs)
		{
			if (eventArgs.Status != CommandStatus.Succeed)
			{
				return;
			}
			if (this.method_19(eventArgs.To))
			{
				this.method_11();
				this.method_12(eventArgs.To);
				this.method_0();
				return;
			}
		}

		// Token: 0x0600E45A RID: 58458 RVA: 0x003BB6A2 File Offset: 0x003B98A2
		public void OnRefreshItemEvent(Weapon weapon)
		{
			if (this.item_0 != weapon)
			{
				return;
			}
			this.method_8();
			this.method_13((LootItemClass)this.item_0);
		}

		// Token: 0x0600E45B RID: 58459 RVA: 0x003BB6C8 File Offset: 0x003B98C8
		private void method_10(float deltaX)
		{
			ItemSpecificationPanel.Class2411 @class = new ItemSpecificationPanel.Class2411();
			if (this.gridLayoutGroup_0 == null)
			{
				return;
			}
			@class.cellSize = this.gridLayoutGroup_0.cellSize.x + deltaX / 2f;
			if (this.gridLayoutGroup_0.constraintCount < 2)
			{
				@class.cellSize = @class.cellSize / 2f - this.gridLayoutGroup_0.spacing.x / 2f;
			}
			if (this.gclass2869_0.Any<KeyValuePair<ItemAttributeClass, CompactCharacteristicPanel>>(new Func<KeyValuePair<ItemAttributeClass, CompactCharacteristicPanel>, bool>(@class.method_0)))
			{
				if (this.gridLayoutGroup_0.constraintCount != 1)
				{
					this.gridLayoutGroup_0.constraintCount = 1;
					return;
				}
			}
			else if (this.gridLayoutGroup_0.constraintCount < 2)
			{
				this.gridLayoutGroup_0.constraintCount = 2;
			}
		}

		// Token: 0x0600E45C RID: 58460 RVA: 0x003BB790 File Offset: 0x003B9990
		private void method_11()
		{
			this.method_7();
			Weapon weapon;
			if ((weapon = this.item_0 as Weapon) != null)
			{
				weapon.UpdateAttributes();
			}
			LootItemClass lootItemClass;
			if ((lootItemClass = this.item_0 as LootItemClass) != null)
			{
				this.method_8();
				this.method_13(lootItemClass);
			}
			this.method_2();
			this._itemLabels.method_3(this.item_0.GetTruncatedWeightString() + " kg".Localized(null));
		}

		// Token: 0x0600E45D RID: 58461 RVA: 0x003BB800 File Offset: 0x003B9A00
		private void method_12([CanBeNull] ItemAddress ownerLocation)
		{
			if (ownerLocation != null && ownerLocation.GetAllParentItems(false).Contains(this.item_0))
			{
				this.method_5();
			}
		}

		// Token: 0x0600E45E RID: 58462 RVA: 0x003BB820 File Offset: 0x003B9A20
		private void method_13(LootItemClass compoundItem)
		{
			if (!this.Boolean_0)
			{
				this._modsPanel.gameObject.SetActive(false);
				return;
			}
			int num = 0;
			using (IEnumerator<Slot> enumerator = compoundItem.AllSlots.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ItemSpecificationPanel.Class2412 @class = new ItemSpecificationPanel.Class2412();
					@class.itemSpecificationPanel_0 = this;
					@class.slot = enumerator.Current;
					ItemSpecificationPanel.Class2413 class2 = new ItemSpecificationPanel.Class2413();
					class2.class2412_0 = @class;
					num++;
					class2.modSlotView = global::UnityEngine.Object.Instantiate<ModSlotView>(this._modSlotViewPrefab, this._modsContainer, true);
					Transform transform = class2.modSlotView.transform;
					transform.localPosition = Vector3.zero;
					transform.localScale = Vector3.one;
					class2.modSlotView.Show(class2.class2412_0.slot, this.gclass2623_0, this.gclass2572_0, this.itemUiContext_0);
					class2.modSlotView.SetLocked(this.method_17(class2.class2412_0.slot), this.item_0);
					class2.modSlotView.OnItemHover += class2.class2412_0.method_0;
					class2.modSlotView.OnDragStarted += class2.class2412_0.method_1;
					class2.modSlotView.OnDragCancelled += this.method_14;
					this.gclass687_0.AddDisposable(new Action(class2.method_0));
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
			this.layoutElement_0.minWidth = num5;
		}

		// Token: 0x0600E45F RID: 58463 RVA: 0x003BBA7C File Offset: 0x003B9C7C
		private void method_14()
		{
			if (this.item_0 == null)
			{
				return;
			}
			this.slot_0 = null;
			this.method_16(this.item_0);
			this.method_6(null);
			this._itemLabels.method_3(this.item_0.GetTruncatedWeightString() + " kg".Localized(null));
		}

		// Token: 0x0600E460 RID: 58464 RVA: 0x003BBAD4 File Offset: 0x003B9CD4
		private void method_15(Slot slot, GClass2633 itemContext)
		{
			Item item = null;
			float num = 0f;
			GStruct374 gstruct2;
			if (itemContext == null)
			{
				Item containedItem = slot.ContainedItem;
				if (slot.RemoveItem(false).Succeeded)
				{
					item = this.item_0.CloneItem(null);
					num = item.GetSingleItemTotalWeight();
					GStruct376<int> gstruct = slot.AddWithoutRestrictions(containedItem);
					if (gstruct.Failed)
					{
						Debug.LogError(gstruct.Error);
					}
				}
			}
			else if (itemContext.CanAccept(slot, this.gclass2623_0, this.gclass2572_0, out gstruct2, false))
			{
				item = this.item_0.CloneItem(null);
				num = item.GetSingleItemTotalWeight();
				gstruct2.Value.RollBack();
			}
			if (item == null)
			{
				return;
			}
			this.method_16(item);
			this.method_6(item);
			float singleItemTotalWeight = this.item_0.GetSingleItemTotalWeight();
			float num2 = num - singleItemTotalWeight;
			this._itemLabels.method_3(string.Format("{0}({1}{2:F2}){3}", new object[]
			{
				this.item_0.GetTruncatedWeightString(),
				(num2 > 0f) ? "+" : string.Empty,
				num2,
				" kg".Localized(null)
			}));
		}

		// Token: 0x0600E461 RID: 58465 RVA: 0x003BBBEC File Offset: 0x003B9DEC
		private void method_16(Item compareItem)
		{
			ItemSpecificationPanel.Class2414 @class = new ItemSpecificationPanel.Class2414();
			@class.itemSpecificationPanel_0 = this;
			@class.newAttributes = compareItem.Attributes.FindAll(new Predicate<ItemAttributeClass>(@class.method_0));
			foreach (ItemAttributeClass itemAttributeClass in @class.newAttributes)
			{
				if (itemAttributeClass.DisplayType() == EItemAttributeDisplayType.FullBar)
				{
					this.gclass2869_1.Add(itemAttributeClass.Clone());
				}
			}
			foreach (ItemAttributeClass itemAttributeClass2 in this.gclass2869_1.Keys.FindAll(new Predicate<ItemAttributeClass>(@class.method_1)))
			{
				this.gclass2869_1.Remove(itemAttributeClass2);
			}
		}

		// Token: 0x0600E462 RID: 58466 RVA: 0x003BBCE4 File Offset: 0x003B9EE4
		private KeyValuePair<EModLockedState, string> method_17(Slot slot)
		{
			string text = ((slot.ContainedItem != null) ? slot.ContainedItem.Name.Localized(null) : string.Empty);
			Mod mod;
			if (GClass1716.InRaid && (((mod = slot.ContainedItem as Mod) != null && !mod.RaidModdable) || ((LootItemClass)this.item_0).VitalParts.Contains(slot)))
			{
				return new KeyValuePair<EModLockedState, string>(EModLockedState.RaidLock, "<color=red>" + "Raid lock".Localized(null) + "</color>\n\n" + text);
			}
			if (!GClass1716.InRaid && ((LootItemClass)this.item_0).VitalParts.Contains(slot) && this.gclass2572_0.IsItemEquipped(this.item_0))
			{
				return new KeyValuePair<EModLockedState, string>(EModLockedState.RaidLock, "<color=red>" + "Vital mod weapon in hands".Localized(null) + "</color>\n\n" + text);
			}
			if (!this.method_18(slot))
			{
				return new KeyValuePair<EModLockedState, string>(EModLockedState.Unlocked, text);
			}
			if (slot.ID.StartsWith("camora"))
			{
				return new KeyValuePair<EModLockedState, string>(EModLockedState.ChamberUnchecked, "<color=#d77400>" + "You need to check the revolver drum".Localized(null) + "</color>");
			}
			return new KeyValuePair<EModLockedState, string>(EModLockedState.ChamberUnchecked, "<color=#d77400>" + "You need to check chamber in weapon".Localized(null) + "</color>");
		}

		// Token: 0x0600E463 RID: 58467 RVA: 0x003BBE24 File Offset: 0x003BA024
		private bool method_18(Slot slot)
		{
			if (!GClass1716.InRaid)
			{
				return false;
			}
			if ((slot.ID.StartsWith("chamber") || slot.ID.StartsWith("patron_in_weapon")) && this.item_0 is Weapon)
			{
				return !this.list_0.Contains(this.item_0.Id);
			}
			Weapon weapon;
			return slot.ID.StartsWith("camora") && (weapon = this.item_0 as Weapon) != null && weapon.GetCurrentMagazine() is CylinderMagazineClass && !this.list_0.Contains(this.item_0.Id);
		}

		// Token: 0x0600E464 RID: 58468 RVA: 0x003BBED0 File Offset: 0x003BA0D0
		public override void Close()
		{
			if (this.iitemOwner_0 != null)
			{
				this.iitemOwner_0.RefreshItemEvent -= this.method_9;
			}
			if (this.gclass2572_0 != null)
			{
				this.gclass2572_0.OnChamberCheck -= this.OnRefreshItemEvent;
				this.gclass2572_0.ExamineEvent -= this.OnItemExaminedEvent;
			}
			this._interactionButtonsContainer.Close();
			this._cameraImage.InitCamera(null);
			this.method_8();
			if (this.weaponPreview_0 != null)
			{
				this.weaponPreview_0.Hide();
				this.weaponPreviewPool_0.ReturnToPool(this.weaponPreview_0);
				this.weaponPreview_0 = null;
			}
			base.Close();
			this.gclass2572_0 = null;
			this.gclass2443_0 = null;
			this.simpleTooltip_0 = null;
			this.itemUiContext_0 = null;
			this.gclass2623_0 = null;
			this.slot_0 = null;
			this.iitemOwner_0 = null;
			this.skillManager_0 = null;
			this.item_0 = null;
		}

		// Token: 0x0600E465 RID: 58469 RVA: 0x003BBFC5 File Offset: 0x003BA1C5
		private bool method_19(ItemAddress address)
		{
			return address.IsChildOf(this.item_0, false);
		}

		// Token: 0x0600E467 RID: 58471 RVA: 0x003BBFE7 File Offset: 0x003BA1E7
		[CompilerGenerated]
		private void method_20(ItemAttributeClass attribute, CharacteristicPanel viewer)
		{
			viewer.Show(attribute, this.simpleTooltip_0, this.Boolean_0, 100);
		}

		// Token: 0x0600E468 RID: 58472 RVA: 0x003BBFE7 File Offset: 0x003BA1E7
		[CompilerGenerated]
		private void method_21(ItemAttributeClass attribute, CompactCharacteristicPanel viewer)
		{
			viewer.Show(attribute, this.simpleTooltip_0, this.Boolean_0, 100);
		}

		// Token: 0x0600E469 RID: 58473 RVA: 0x003BBFE7 File Offset: 0x003BA1E7
		[CompilerGenerated]
		private void method_22(ItemAttributeClass attribute, CompactCharacteristicDropdownPanel viewer)
		{
			viewer.Show(attribute, this.simpleTooltip_0, this.Boolean_0, 100);
		}

		// Token: 0x0600E46A RID: 58474 RVA: 0x003BC000 File Offset: 0x003BA200
		[CompilerGenerated]
		internal static void smethod_1<T>(GClass2869<ItemAttributeClass, T> viewList, IReadOnlyCollection<ItemAttributeClass> changedList) where T : CompactCharacteristicPanel
		{
			using (IEnumerator<KeyValuePair<ItemAttributeClass, T>> enumerator = viewList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ItemSpecificationPanel.Class2410<T> @class = new ItemSpecificationPanel.Class2410<T>();
					ItemAttributeClass itemAttributeClass;
					T t;
					enumerator.Current.Deconstruct<ItemAttributeClass, T>(out itemAttributeClass, out t);
					@class.attribute = itemAttributeClass;
					T t2 = t;
					ItemAttributeClass itemAttributeClass2 = ((changedList != null) ? changedList.FirstOrDefault<ItemAttributeClass>(new Func<ItemAttributeClass, bool>(@class.method_0)) : null);
					t2.CompareWith(itemAttributeClass2);
				}
			}
		}

		// Token: 0x0600E46B RID: 58475 RVA: 0x003BC080 File Offset: 0x003BA280
		[CompilerGenerated]
		private void method_23()
		{
			this._cameraImage.gameObject.SetActive(false);
			this._loader.SetActive(true);
		}

		// Token: 0x0600E46C RID: 58476 RVA: 0x003BC09F File Offset: 0x003BA29F
		[CompilerGenerated]
		private void method_24()
		{
			this._loader.SetActive(false);
			this._cameraImage.gameObject.SetActive(true);
		}

		// Token: 0x0400C6B0 RID: 50864
		private const int int_0 = 6;

		// Token: 0x0400C6B1 RID: 50865
		private const int int_1 = 3;

		// Token: 0x0400C6B2 RID: 50866
		[SerializeField]
		private ItemInfoWindowLabels _itemLabels;

		// Token: 0x0400C6B3 RID: 50867
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400C6B4 RID: 50868
		[SerializeField]
		private CameraImage _cameraImage;

		// Token: 0x0400C6B5 RID: 50869
		[SerializeField]
		private QuestItemViewPanel _questItemViewPanel;

		// Token: 0x0400C6B6 RID: 50870
		[SerializeField]
		private Scrollbar _modsScrollBar;

		// Token: 0x0400C6B7 RID: 50871
		[SerializeField]
		private Transform _modsPanel;

		// Token: 0x0400C6B8 RID: 50872
		[SerializeField]
		private RectTransform _modsContainer;

		// Token: 0x0400C6B9 RID: 50873
		[SerializeField]
		private GameObject _masteringPanel;

		// Token: 0x0400C6BA RID: 50874
		[SerializeField]
		private TextMeshProUGUI _masteringText;

		// Token: 0x0400C6BB RID: 50875
		[SerializeField]
		private Image _masteringBg;

		// Token: 0x0400C6BC RID: 50876
		[SerializeField]
		private CharacteristicPanel _charPanelTemplate;

		// Token: 0x0400C6BD RID: 50877
		[SerializeField]
		private CharacteristicPanel _charDurability;

		// Token: 0x0400C6BE RID: 50878
		[SerializeField]
		private CharacteristicPanel _charMastering;

		// Token: 0x0400C6BF RID: 50879
		[SerializeField]
		private InteractionButtonsContainer _interactionButtonsContainer;

		// Token: 0x0400C6C0 RID: 50880
		[SerializeField]
		private CompactCharacteristicPanel _compactCharTemplate;

		// Token: 0x0400C6C1 RID: 50881
		[SerializeField]
		private CompactCharacteristicDropdownPanel _compactCharDropdownTemplate;

		// Token: 0x0400C6C2 RID: 50882
		[SerializeField]
		private ExamineCharacteristicPanel _examineCharacteristicPanel;

		// Token: 0x0400C6C3 RID: 50883
		[SerializeField]
		private Transform _charPanelContainer;

		// Token: 0x0400C6C4 RID: 50884
		[SerializeField]
		private ModSlotView _modSlotViewPrefab;

		// Token: 0x0400C6C5 RID: 50885
		[SerializeField]
		private Transform _compactPanel;

		// Token: 0x0400C6C6 RID: 50886
		private GClass2623 gclass2623_0;

		// Token: 0x0400C6C7 RID: 50887
		private Item item_0;

		// Token: 0x0400C6C8 RID: 50888
		private GClass2694 gclass2694_0;

		// Token: 0x0400C6C9 RID: 50889
		private InventoryControllerClass gclass2572_0;

		// Token: 0x0400C6CA RID: 50890
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400C6CB RID: 50891
		private SkillManager skillManager_0;

		// Token: 0x0400C6CC RID: 50892
		private IItemOwner iitemOwner_0;

		// Token: 0x0400C6CD RID: 50893
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x0400C6CE RID: 50894
		private GridLayoutGroup gridLayoutGroup_0;

		// Token: 0x0400C6CF RID: 50895
		private List<string> list_0;

		// Token: 0x0400C6D0 RID: 50896
		private LootItemClass[] gclass2443_0;

		// Token: 0x0400C6D1 RID: 50897
		private GClass2869<ItemAttributeClass, CompactCharacteristicPanel> gclass2869_0;

		// Token: 0x0400C6D2 RID: 50898
		private GClass2869<ItemAttributeClass, CharacteristicPanel> gclass2869_1;

		// Token: 0x0400C6D3 RID: 50899
		private GClass2869<ItemAttributeClass, CompactCharacteristicDropdownPanel> gclass2869_2;

		// Token: 0x0400C6D4 RID: 50900
		private WeaponPreviewPool weaponPreviewPool_0;

		// Token: 0x0400C6D5 RID: 50901
		private WeaponPreview weaponPreview_0;

		// Token: 0x0400C6D6 RID: 50902
		private float float_0;

		// Token: 0x0400C6D7 RID: 50903
		private bool bool_0;

		// Token: 0x0400C6D8 RID: 50904
		private Slot slot_0;

		// Token: 0x0400C6D9 RID: 50905
		private readonly GClass687 gclass687_0 = new GClass687();

		// Token: 0x0400C6DA RID: 50906
		private LayoutElement layoutElement_0;

		// Token: 0x0200270E RID: 9998
		[CompilerGenerated]
		private sealed class Class2406
		{
			// Token: 0x0600E46E RID: 58478 RVA: 0x003BC0BE File Offset: 0x003BA2BE
			internal float method_0()
			{
				return (float)(this.itemSpecificationPanel_0.Boolean_0 ? ((int)(this.mastered.LevelProgress * (float)this.mastered.LevelingThreshold)) : 0);
			}

			// Token: 0x0400C6DB RID: 50907
			public GClass1634 mastered;

			// Token: 0x0400C6DC RID: 50908
			public ItemSpecificationPanel itemSpecificationPanel_0;
		}

		// Token: 0x0200270F RID: 9999
		[CompilerGenerated]
		[Serializable]
		private sealed class Class2407
		{
			// Token: 0x0600E471 RID: 58481 RVA: 0x002EFE1A File Offset: 0x002EE01A
			internal string method_0(string x)
			{
				return x.Localized(null);
			}

			// Token: 0x0600E472 RID: 58482 RVA: 0x000CA66D File Offset: 0x000C886D
			internal float method_1()
			{
				return 0f;
			}

			// Token: 0x0600E473 RID: 58483 RVA: 0x003BC0F6 File Offset: 0x003BA2F6
			internal bool method_2(ItemAttributeClass x)
			{
				return x.Id.Equals(EItemAttributeId.Durability);
			}

			// Token: 0x0600E474 RID: 58484 RVA: 0x003BC10A File Offset: 0x003BA30A
			internal bool method_3(ItemAttributeClass x)
			{
				return x.DisplayType() == EItemAttributeDisplayType.FullBar;
			}

			// Token: 0x0600E475 RID: 58485 RVA: 0x003BC11A File Offset: 0x003BA31A
			internal bool method_4(ItemAttributeClass x)
			{
				return x.DisplayType() == EItemAttributeDisplayType.Compact;
			}

			// Token: 0x0600E476 RID: 58486 RVA: 0x003BC12A File Offset: 0x003BA32A
			internal bool method_5(ItemAttributeClass x)
			{
				return x.DisplayType() == EItemAttributeDisplayType.CompactWithTooltip;
			}

			// Token: 0x0600E477 RID: 58487 RVA: 0x003BC13A File Offset: 0x003BA33A
			internal bool method_6(ArmorComponent x)
			{
				return x.ArmorClass > 0;
			}

			// Token: 0x0600E478 RID: 58488 RVA: 0x003BC145 File Offset: 0x003BA345
			internal float method_7(ArmorComponent x)
			{
				return x.Repairable.Durability;
			}

			// Token: 0x0600E479 RID: 58489 RVA: 0x00029500 File Offset: 0x00027700
			internal EItemAttributeDisplayType method_8()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x0600E47A RID: 58490 RVA: 0x003BC152 File Offset: 0x003BA352
			internal string method_9(Weapon item)
			{
				return item.ShortName.Localized(null) + " (" + ItemSpecificationPanel.smethod_0(item) + ")";
			}

			// Token: 0x0600E47B RID: 58491 RVA: 0x00029500 File Offset: 0x00027700
			internal EItemAttributeDisplayType method_10()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x0600E47C RID: 58492 RVA: 0x003BC10A File Offset: 0x003BA30A
			internal bool method_11(ItemAttributeClass x)
			{
				return x.DisplayType() == EItemAttributeDisplayType.FullBar;
			}

			// Token: 0x0600E47D RID: 58493 RVA: 0x003BC11A File Offset: 0x003BA31A
			internal bool method_12(ItemAttributeClass x)
			{
				return x.DisplayType() == EItemAttributeDisplayType.Compact;
			}

			// Token: 0x0600E47E RID: 58494 RVA: 0x003BC12A File Offset: 0x003BA32A
			internal bool method_13(ItemAttributeClass x)
			{
				return x.DisplayType() == EItemAttributeDisplayType.CompactWithTooltip;
			}

			// Token: 0x0600E47F RID: 58495 RVA: 0x003BC0F6 File Offset: 0x003BA2F6
			internal bool method_14(ItemAttributeClass x)
			{
				return x.Id.Equals(EItemAttributeId.Durability);
			}

			// Token: 0x0400C6DD RID: 50909
			public static readonly ItemSpecificationPanel.Class2407 class2407_0 = new ItemSpecificationPanel.Class2407();

			// Token: 0x0400C6DE RID: 50910
			public static Func<string, string> func_0;

			// Token: 0x0400C6DF RID: 50911
			public static Func<float> func_1;

			// Token: 0x0400C6E0 RID: 50912
			public static Predicate<ItemAttributeClass> predicate_0;

			// Token: 0x0400C6E1 RID: 50913
			public static Func<ItemAttributeClass, bool> func_2;

			// Token: 0x0400C6E2 RID: 50914
			public static Func<ItemAttributeClass, bool> func_3;

			// Token: 0x0400C6E3 RID: 50915
			public static Func<ItemAttributeClass, bool> func_4;

			// Token: 0x0400C6E4 RID: 50916
			public static Func<ArmorComponent, bool> func_5;

			// Token: 0x0400C6E5 RID: 50917
			public static Func<ArmorComponent, float> func_6;

			// Token: 0x0400C6E6 RID: 50918
			public static Func<EItemAttributeDisplayType> func_7;

			// Token: 0x0400C6E7 RID: 50919
			public static Func<Weapon, string> func_8;

			// Token: 0x0400C6E8 RID: 50920
			public static Func<EItemAttributeDisplayType> func_9;

			// Token: 0x0400C6E9 RID: 50921
			public static Func<ItemAttributeClass, bool> func_10;

			// Token: 0x0400C6EA RID: 50922
			public static Func<ItemAttributeClass, bool> func_11;

			// Token: 0x0400C6EB RID: 50923
			public static Func<ItemAttributeClass, bool> func_12;

			// Token: 0x0400C6EC RID: 50924
			public static Predicate<ItemAttributeClass> predicate_1;
		}

		// Token: 0x02002710 RID: 10000
		[CompilerGenerated]
		private sealed class Class2408
		{
			// Token: 0x0600E481 RID: 58497 RVA: 0x003BC175 File Offset: 0x003BA375
			internal float method_0()
			{
				return this.maxDurability;
			}

			// Token: 0x0600E482 RID: 58498 RVA: 0x003BC180 File Offset: 0x003BA380
			internal string method_1()
			{
				return Math.Round((double)this.maxDurability, 1).ToString(CultureInfo.InvariantCulture);
			}

			// Token: 0x0400C6ED RID: 50925
			public float maxDurability;
		}

		// Token: 0x02002711 RID: 10001
		[CompilerGenerated]
		private sealed class Class2409
		{
			// Token: 0x0600E484 RID: 58500 RVA: 0x003BC1A7 File Offset: 0x003BA3A7
			internal string method_0()
			{
				if (this.weaponNames.Length == 0)
				{
					return "NOTHING".Localized(null);
				}
				return this.weaponNames.CastToStringValue<string>("\n", false);
			}

			// Token: 0x0400C6EE RID: 50926
			public string[] weaponNames;
		}

		// Token: 0x02002712 RID: 10002
		[CompilerGenerated]
		private sealed class Class2410<T> where T : CompactCharacteristicPanel
		{
			// Token: 0x0600E486 RID: 58502 RVA: 0x003BC1CF File Offset: 0x003BA3CF
			internal bool method_0(ItemAttributeClass attr)
			{
				return this.attribute.Id.Equals(attr.Id);
			}

			// Token: 0x0400C6EF RID: 50927
			public ItemAttributeClass attribute;
		}

		// Token: 0x02002713 RID: 10003
		[CompilerGenerated]
		private sealed class Class2411
		{
			// Token: 0x0600E488 RID: 58504 RVA: 0x003BC1E7 File Offset: 0x003BA3E7
			internal bool method_0(KeyValuePair<ItemAttributeClass, CompactCharacteristicPanel> view)
			{
				return 30f + view.Value.TextWidth > this.cellSize;
			}

			// Token: 0x0400C6F0 RID: 50928
			public float cellSize;
		}

		// Token: 0x02002714 RID: 10004
		[CompilerGenerated]
		private sealed class Class2412
		{
			// Token: 0x0600E48A RID: 58506 RVA: 0x003BC204 File Offset: 0x003BA404
			internal void method_0(GClass2633 dragItemContext)
			{
				if (dragItemContext != null)
				{
					this.itemSpecificationPanel_0.method_15(this.slot, dragItemContext);
					return;
				}
				if (this.itemSpecificationPanel_0.slot_0 != null)
				{
					this.itemSpecificationPanel_0.method_15(this.itemSpecificationPanel_0.slot_0, null);
					return;
				}
				this.itemSpecificationPanel_0.method_14();
			}

			// Token: 0x0600E48B RID: 58507 RVA: 0x003BC257 File Offset: 0x003BA457
			internal void method_1()
			{
				this.itemSpecificationPanel_0.slot_0 = this.slot;
				this.itemSpecificationPanel_0.method_15(this.slot, null);
			}

			// Token: 0x0400C6F1 RID: 50929
			public Slot slot;

			// Token: 0x0400C6F2 RID: 50930
			public ItemSpecificationPanel itemSpecificationPanel_0;
		}

		// Token: 0x02002715 RID: 10005
		[CompilerGenerated]
		private sealed class Class2413
		{
			// Token: 0x0600E48D RID: 58509 RVA: 0x003BC27C File Offset: 0x003BA47C
			internal void method_0()
			{
				this.modSlotView.OnItemHover -= this.class2412_0.method_0;
				this.modSlotView.OnDragStarted -= this.class2412_0.method_1;
				this.modSlotView.OnDragCancelled -= this.class2412_0.itemSpecificationPanel_0.method_14;
			}

			// Token: 0x0400C6F3 RID: 50931
			public ModSlotView modSlotView;

			// Token: 0x0400C6F4 RID: 50932
			public ItemSpecificationPanel.Class2412 class2412_0;
		}

		// Token: 0x02002716 RID: 10006
		[CompilerGenerated]
		private sealed class Class2414
		{
			// Token: 0x0600E48F RID: 58511 RVA: 0x003BC2E4 File Offset: 0x003BA4E4
			internal bool method_0(ItemAttributeClass attribute)
			{
				ItemSpecificationPanel.Class2415 @class = new ItemSpecificationPanel.Class2415();
				@class.attribute = attribute;
				return this.itemSpecificationPanel_0.item_0.Attributes.Find(new Predicate<ItemAttributeClass>(@class.method_0)) == null;
			}

			// Token: 0x0600E490 RID: 58512 RVA: 0x003BC324 File Offset: 0x003BA524
			internal bool method_1(ItemAttributeClass attribute)
			{
				ItemSpecificationPanel.Class2416 @class = new ItemSpecificationPanel.Class2416();
				@class.attribute = attribute;
				return this.itemSpecificationPanel_0.item_0.Attributes.Find(new Predicate<ItemAttributeClass>(@class.method_0)) == null && this.newAttributes.Find(new Predicate<ItemAttributeClass>(@class.method_1)) == null;
			}

			// Token: 0x0400C6F5 RID: 50933
			public ItemSpecificationPanel itemSpecificationPanel_0;

			// Token: 0x0400C6F6 RID: 50934
			public List<ItemAttributeClass> newAttributes;
		}

		// Token: 0x02002717 RID: 10007
		[CompilerGenerated]
		private sealed class Class2415
		{
			// Token: 0x0600E492 RID: 58514 RVA: 0x003BC37D File Offset: 0x003BA57D
			internal bool method_0(ItemAttributeClass a)
			{
				return a.Id.Equals(this.attribute.Id);
			}

			// Token: 0x0400C6F7 RID: 50935
			public ItemAttributeClass attribute;
		}

		// Token: 0x02002718 RID: 10008
		[CompilerGenerated]
		private sealed class Class2416
		{
			// Token: 0x0600E494 RID: 58516 RVA: 0x003BC395 File Offset: 0x003BA595
			internal bool method_0(ItemAttributeClass a)
			{
				return a.Id.Equals(this.attribute.Id);
			}

			// Token: 0x0600E495 RID: 58517 RVA: 0x003BC395 File Offset: 0x003BA595
			internal bool method_1(ItemAttributeClass a)
			{
				return a.Id.Equals(this.attribute.Id);
			}

			// Token: 0x0400C6F8 RID: 50936
			public ItemAttributeClass attribute;
		}
	}
}

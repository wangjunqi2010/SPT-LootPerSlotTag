using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002B0B RID: 11019
	public class GridItemView : ItemView, GInterface90, GInterface91, GInterface92, GInterface93, GInterface94, GInterface95, GInterface96, GInterface97, GInterface98, GInterface100, GInterface101, GInterface102
	{
		// Token: 0x17002356 RID: 9046
		// (get) Token: 0x0600FAE5 RID: 64229 RVA: 0x00418147 File Offset: 0x00416347
		protected virtual string ValueFormat
		{
			get
			{
				return "<color={2}>{0}</color>/{1}";
			}
		}

		// Token: 0x17002357 RID: 9047
		// (get) Token: 0x0600FAE6 RID: 64230 RVA: 0x0041814E File Offset: 0x0041634E
		private ItemClass GClass2967_0
		{
			get
			{
				return ItemClass.FindOrCreate(base.Item);
			}
		}

		// Token: 0x17002358 RID: 9048
		// (get) Token: 0x0600FAE7 RID: 64231 RVA: 0x0041815B File Offset: 0x0041635B
		protected Image SecureIcon
		{
			get
			{
				return this._secureIcon;
			}
		}

		// Token: 0x17002359 RID: 9049
		// (get) Token: 0x0600FAE8 RID: 64232 RVA: 0x00418163 File Offset: 0x00416363
		protected Image LockedIcon
		{
			get
			{
				return this._lockedIcon;
			}
		}

		// Token: 0x1700235A RID: 9050
		// (get) Token: 0x0600FAE9 RID: 64233 RVA: 0x0041816B File Offset: 0x0041636B
		protected Image TogglableIcon
		{
			get
			{
				return this._togglableIcon;
			}
		}

		// Token: 0x1700235B RID: 9051
		// (get) Token: 0x0600FAEA RID: 64234 RVA: 0x00029500 File Offset: 0x00027700
		protected override bool IsInteractable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600FAEB RID: 64235 RVA: 0x00418174 File Offset: 0x00416374
		protected override void OnBeingExaminedChanged(bool isBeingExamined)
		{
			base.OnBeingExaminedChanged(isBeingExamined);
			this.ItemInscription.gameObject.SetActive(!isBeingExamined);
			this.ItemValue.gameObject.SetActive(!isBeingExamined);
			this.Caption.gameObject.SetActive(!isBeingExamined);
		}

		// Token: 0x0600FAEC RID: 64236 RVA: 0x004181C4 File Offset: 0x004163C4
		public static GridItemView Create(Item item, GClass2623 sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, [CanBeNull] FilterPanel filterPanel, [CanBeNull] GInterface322 container, [CanBeNull] ItemUiContext itemUiContext, InsuranceCompanyClass insurance, bool isSearched)
		{
			GridItemView gridItemView = ItemViewFactory.CreateFromPool<GridItemView>("grid_layout");
			gridItemView.NewGridItemView(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance, isSearched);
			gridItemView.Init();
			return gridItemView;
		}

		// Token: 0x0600FAED RID: 64237 RVA: 0x004181F8 File Offset: 0x004163F8
		protected GridItemView NewGridItemView(Item item, GClass2623 sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, [CanBeNull] FilterPanel filterPanel, [CanBeNull] GInterface322 container, [CanBeNull] ItemUiContext itemUiContext, InsuranceCompanyClass insurance, bool isSearched = true)
		{
			GridItemView.Class2807 @class = new GridItemView.Class2807();
			@class.gridItemView_0 = this;
			@class.filterPanel = filterPanel;
			this.bool_6 = GClass1716.InRaid;
			base.NewItemView(item, sourceContext, rotation, itemController, container, itemOwner, itemUiContext);
			base.IsSearched = isSearched;
			this.IsConflicting = false;
			base.RectTransform.anchorMin = new Vector2(0f, 0f);
			base.RectTransform.anchorMax = new Vector2(0f, 0f);
			this.gclass2966_0 = insurance;
			this.filterPanel_0 = @class.filterPanel;
			if (this.gclass2966_0 != null)
			{
				this.CompositeDisposable.SubscribeEvent<ItemClass>(insurance.OnItemInsured, new Action<ItemClass>(this.ChangeInsuredStatus));
				this.ChangeInsuredStatus(this.GClass2967_0);
				if (this.HoverTrigger != null && insurance.Insured(base.Item.Id))
				{
					if (this.GClass2967_0.InsurerId != null)
					{
						this.HoverTrigger.OnHoverStart += this.method_18;
						this.HoverTrigger.OnHoverEnd += this.method_17;
						this.CompositeDisposable.AddDisposable(new Action(@class.method_0));
					}
					else
					{
						insurance.Logger.LogError("<b>Insurance.</b> [Insurer] on {0} is null.", new object[] { base.Item.ShortName.Localized(null) });
					}
				}
			}
			this.ChangeRepairBuffStatus();
			base.ItemContext.OnInventoryError += this.method_13;
			this.CompositeDisposable.AddDisposable(new Action(@class.method_1));
			if (this.bool_6 && this.method_23(item, out @class.weapon))
			{
				@class.weapon.MalfState.OnStateChanged += this.UpdateInfo;
				this.CompositeDisposable.AddDisposable(new Action(@class.method_2));
			}
			if (this.ItemOwner != null)
			{
				this.ItemOwner.RegisterView(this);
				this.CompositeDisposable.AddDisposable(new Action(@class.method_3));
			}
			if (this.ItemController != this.ItemOwner && this.ItemController != null)
			{
				this.ItemController.RegisterView(this);
				this.CompositeDisposable.AddDisposable(new Action(@class.method_4));
			}
			if (this.ItemController != null)
			{
				this.ItemController.ExamineEvent += this.method_22;
				this.CompositeDisposable.AddDisposable(new Action(@class.method_5));
			}
			this.SetItemBinding(ItemView.GetBindingForItem(this.ItemController, base.Item));
			this.CompositeDisposable.BindState<bool>(base.IsBeingDragged, new Action<bool>(this.method_16));
			this.method_19();
			if (this._missingLayout != null)
			{
				this._missingLayout.gameObject.SetActive(false);
			}
			GInterface285 ginterface;
			if ((ginterface = base.ItemContext as GInterface285) != null && this._missingLayout != null)
			{
				this._missingLayout.gameObject.SetActive(ginterface.HasMissingChildren);
			}
			if (@class.filterPanel == null)
			{
				return this;
			}
			this.method_12();
			@class.filterPanel.CurrentFilterChanged += this.method_12;
			this.CompositeDisposable.AddDisposable(new Action(@class.method_6));
			return this;
		}

		// Token: 0x0600FAEE RID: 64238 RVA: 0x00418550 File Offset: 0x00416750
		private void method_12()
		{
			base.IsFilteredOut.Value = !this.filterPanel_0.IsFilteredSingleItem(base.Item);
		}

		// Token: 0x0600FAEF RID: 64239 RVA: 0x00418574 File Offset: 0x00416774
		private void method_13(InventoryError error)
		{
			GClass2585.GClass3064 gclass = error as GClass2585.GClass3064;
			bool flag = gclass != null && gclass.ConflictingItem == base.Item;
			if (this.bool_5 == flag)
			{
				return;
			}
			this.bool_5 = flag;
			if (this.bool_5)
			{
				if (this.rectTransform_1 == null)
				{
					this.rectTransform_1 = (RectTransform)global::UnityEngine.Object.Instantiate<GameObject>(this._resizeRectPanelTemplate, base.transform, false).transform;
					this.rectTransform_1.gameObject.SetActive(this.bool_5);
				}
				this.rectTransform_1.sizeDelta = ItemViewFactory.GetCellPixelSize(((GClass2580)gclass.ConflictingItem.Parent).LocationInGrid.r.Rotate(gclass.NewSize));
				base.transform.SetAsLastSibling();
			}
			else if (this.rectTransform_1 != null)
			{
				global::UnityEngine.Object.Destroy(this.rectTransform_1.gameObject);
			}
			this.UpdateInfo();
		}

		// Token: 0x0600FAF0 RID: 64240 RVA: 0x0041866C File Offset: 0x0041686C
		private void method_14(GClass2633 dragItemContext)
		{
			GStruct374 gstruct;
			if (this.Container.CanAccept(dragItemContext, base.ItemContext, out gstruct))
			{
				LootItemClass lootItemClass;
				if ((lootItemClass = base.Item as LootItemClass) != null && lootItemClass.Grids.Any<GClass2318>())
				{
					this.SelectedColor = GridItemView.color_1;
				}
				else if (base.Item.StackMaxSize > 1)
				{
					this.SelectedColor = GridItemView.color_1;
				}
				else
				{
					this.SelectedColor = GridItemView.color_0;
				}
			}
			else
			{
				if (!base.CanInteract(dragItemContext))
				{
					this.method_15();
					return;
				}
				this.SelectedColor = GridItemView.color_0;
			}
			this.SelectedColor.a = 0.19607843f;
			this.HighlightedGlobally = true;
			base.UpdateColor();
		}

		// Token: 0x0600FAF1 RID: 64241 RVA: 0x00418718 File Offset: 0x00416918
		private void method_15()
		{
			this.SelectedColor = ItemView.DefaultSelectedColor;
			this.HighlightedGlobally = false;
			base.UpdateColor();
		}

		// Token: 0x0600FAF2 RID: 64242 RVA: 0x00418732 File Offset: 0x00416932
		protected override void CheckAcceptHandler(GClass2633 dragItemContext)
		{
			base.CheckAcceptHandler(dragItemContext);
			if (this.Container == null)
			{
				return;
			}
			if (!base.ItemContext.IsPreviewHighlightAvailable)
			{
				return;
			}
			if (dragItemContext != null)
			{
				this.method_14(dragItemContext);
				return;
			}
			this.method_15();
		}

		// Token: 0x0600FAF3 RID: 64243 RVA: 0x00418763 File Offset: 0x00416963
		private void method_16(bool dragged)
		{
			this.Animator.SetDragState(dragged);
		}

		// Token: 0x0600FAF4 RID: 64244 RVA: 0x00418771 File Offset: 0x00416971
		private void method_17(PointerEventData eventData)
		{
			this.ItemUiContext.Tooltip.Close();
			this.ShowTooltip();
		}

		// Token: 0x0600FAF5 RID: 64245 RVA: 0x0041878C File Offset: 0x0041698C
		private void method_18(PointerEventData eventData)
		{
			this.HideTooltip();
			this.ItemUiContext.Tooltip.Show(string.Concat(new string[]
			{
				"<color=#dd831a><b>",
				"Insured by".Localized(null),
				"</b></color> <color=white>",
				Singleton<BackendConfigSettingsClass>.Instance.TradersSettings[this.GClass2967_0.InsurerId].Nickname.Localized(null),
				"</color>"
			}), null, 0f, null, true);
		}

		// Token: 0x0600FAF6 RID: 64246 RVA: 0x00418820 File Offset: 0x00416A20
		protected void ChangeInsuredStatus(ItemClass item)
		{
			if (item.Id != this.GClass2967_0.Id)
			{
				return;
			}
			if (this.InsuredItemBorder != null)
			{
				this.InsuredItemBorder.SetActive(this.gclass2966_0.Insured(base.Item.Id));
			}
			if (this.InsuredIcon != null)
			{
				this.InsuredIcon.SetActive(this.gclass2966_0.Insured(base.Item.Id));
			}
		}

		// Token: 0x0600FAF7 RID: 64247 RVA: 0x004188A4 File Offset: 0x00416AA4
		protected void ChangeRepairBuffStatus()
		{
			if (this.RepairBuffIcon == null)
			{
				return;
			}
			BuffComponent itemComponent = base.Item.GetItemComponent<BuffComponent>();
			if (itemComponent != null && itemComponent.IsActive && this.Examined)
			{
				this.RepairBuffIcon.sprite = EFTHardSettings.Instance.StaticIcons.GetAttributeIcon(itemComponent.BuffAttributeId);
				this.RepairBuffIcon.SetNativeSize();
				this.RepairBuffIcon.gameObject.SetActive(true);
				return;
			}
			this.RepairBuffIcon.gameObject.SetActive(false);
		}

		// Token: 0x0600FAF8 RID: 64248 RVA: 0x00418938 File Offset: 0x00416B38
		public void OnRefreshItem(GEventArgs22 eventArgs)
		{
			if (eventArgs.Item != base.Item)
			{
				return;
			}
			if (this.MainImage == null)
			{
				return;
			}
			this.ItemRotation = this.ItemRotation;
			base.IsBeingDragged.Value = false;
			this.UpdateInfo();
			if (eventArgs.RefreshIcon)
			{
				this.RefreshIcon();
			}
			this.method_19();
		}

		// Token: 0x0600FAF9 RID: 64249 RVA: 0x00418998 File Offset: 0x00416B98
		private void method_19()
		{
			if (this._tagColor == null || this.TagName == null)
			{
				return;
			}
			TagComponent itemComponent = base.Item.GetItemComponent<TagComponent>();
			if (itemComponent == null)
			{
				this._tagColor.gameObject.SetActive(false);
				return;
			}
			string name = itemComponent.Name;
			if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(name.Trim()))
			{
				this._tagColor.gameObject.SetActive(true);
				this._tagColor.color = EditTagWindow.GetColor(itemComponent.Color);
				this.TagName.text = name;
				this.method_20().HandleExceptions();
				return;
			}
			this._tagColor.gameObject.SetActive(false);
		}

		// Token: 0x0600FAFA RID: 64250 RVA: 0x00418A58 File Offset: 0x00416C58
		private async Task method_20()
		{
			this.TagName.gameObject.SetActive(false);
			await Task.Yield();
			RectTransform rectTransform = this._tagColor.rectTransform;
			float num = base.RectTransform.sizeDelta.x - this.Caption.renderedWidth - 2f;
			if (num < 40f)
			{
				rectTransform.sizeDelta = new Vector2(base.RectTransform.sizeDelta.x, rectTransform.sizeDelta.y);
			}
			else
			{
				this.TagName.gameObject.SetActive(true);
				float num2 = Mathf.Clamp(this.TagName.preferredWidth + 12f, 40f, num);
				rectTransform.sizeDelta = new Vector2(num2, this._tagColor.rectTransform.sizeDelta.y);
			}
		}

		// Token: 0x0600FAFB RID: 64251 RVA: 0x00418A9D File Offset: 0x00416C9D
		public virtual void OnItemAdded(GEventArgs2 eventArgs)
		{
			if (eventArgs.Status == CommandStatus.Succeed)
			{
				this.method_21(eventArgs.To);
			}
		}

		// Token: 0x0600FAFC RID: 64252 RVA: 0x00418AB4 File Offset: 0x00416CB4
		public virtual void OnItemRemoved(GEventArgs3 eventArgs)
		{
			if (eventArgs.Status == CommandStatus.Succeed)
			{
				this.method_21(eventArgs.From);
			}
		}

		// Token: 0x0600FAFD RID: 64253 RVA: 0x00418ACB File Offset: 0x00416CCB
		public void OnMagazineChange(MagazineClass magazine)
		{
			if (magazine == base.Item)
			{
				this.UpdateInfo();
			}
		}

		// Token: 0x0600FAFE RID: 64254 RVA: 0x00418ADC File Offset: 0x00416CDC
		public void OnInventoryMagazineCheck(MagazineClass magazine, float speed, bool status)
		{
			if (magazine == base.Item)
			{
				base.SetInventoryCheckMagazineStatus(speed, status);
			}
		}

		// Token: 0x0600FAFF RID: 64255 RVA: 0x00418AEF File Offset: 0x00416CEF
		private void method_21([CanBeNull] ItemAddress location)
		{
			if (this == null)
			{
				return;
			}
			if (location.IsChildOf(base.Item, false))
			{
				this.RefreshIcon();
				this.UpdateInfo();
				this.method_19();
			}
		}

		// Token: 0x0600FB00 RID: 64256 RVA: 0x00418B1C File Offset: 0x00416D1C
		public void OnUnbindItem(GEventArgs13 eventArgs)
		{
			if (eventArgs.Item == base.Item)
			{
				this.SetItemBinding(null);
			}
		}

		// Token: 0x0600FB01 RID: 64257 RVA: 0x00418B46 File Offset: 0x00416D46
		public void OnBindItem(GEventArgs12 eventArgs)
		{
			if (eventArgs.Item == base.Item)
			{
				this.SetItemBinding(new EBoundItem?(eventArgs.Index));
			}
		}

		// Token: 0x0600FB02 RID: 64258 RVA: 0x00418B67 File Offset: 0x00416D67
		public void OnDrain(GEventArgs14 eventArgs)
		{
			if (eventArgs.Item == base.Item)
			{
				base.IsBeingDrained.Value = eventArgs.Status == CommandStatus.Begin;
			}
		}

		// Token: 0x0600FB03 RID: 64259 RVA: 0x00418B8C File Offset: 0x00416D8C
		private void method_22(GEventArgs6 eventArgs)
		{
			if (eventArgs.Item == base.Item)
			{
				base.SetBeingExaminedState(eventArgs);
				this.UpdateStaticInfo();
				this.UpdateInfo();
				return;
			}
			if (eventArgs.Item.TemplateId != base.Item.TemplateId)
			{
				return;
			}
			this.UpdateStaticInfo();
			this.UpdateInfo();
		}

		// Token: 0x0600FB04 RID: 64260 RVA: 0x00418BE5 File Offset: 0x00416DE5
		public void OnLoadMagazine(GEventArgs7 eventArgs)
		{
			if (eventArgs.TargetItem.GetRootMergedItem() == base.Item)
			{
				base.SetLoadMagazineStatus(eventArgs);
			}
			if (eventArgs.Item == base.Item)
			{
				base.SetLoadAmmoStatus(eventArgs);
			}
		}

		// Token: 0x0600FB05 RID: 64261 RVA: 0x00418C16 File Offset: 0x00416E16
		public void OnUnloadMagazine(GEventArgs8 eventArgs)
		{
			if (eventArgs.FromItem == base.Item)
			{
				base.SetUnloadMagazineStatus(eventArgs);
			}
			if (eventArgs.TargetItem == base.Item)
			{
				base.SetLoadAmmoStatus(eventArgs);
			}
		}

		// Token: 0x0600FB06 RID: 64262 RVA: 0x00418C42 File Offset: 0x00416E42
		public void OnMerge(GEventArgs20 eventArgs)
		{
			if (eventArgs.Item == base.Item)
			{
				base.SetLoadAmmoStatus(eventArgs);
			}
		}

		// Token: 0x0600FB07 RID: 64263 RVA: 0x00418C5C File Offset: 0x00416E5C
		[CanBeNull]
		protected virtual string GetErrorText()
		{
			GInterface285 ginterface;
			if ((ginterface = base.ItemContext as GInterface285) != null && ginterface.HasMissingChildren)
			{
				return ginterface.Error.GetLocalizedDescription();
			}
			if (base.RemoveError.Value != null)
			{
				GClass3012 gclass;
				string text = (((gclass = base.RemoveError.Value as GClass3012) != null) ? gclass.GetLocalizedDescription() : base.RemoveError.Value.ToString());
				return "<color=red>" + text + "</color>";
			}
			return null;
		}

		// Token: 0x0600FB08 RID: 64264 RVA: 0x00418CD8 File Offset: 0x00416ED8
		protected virtual void ShowTooltip()
		{
			string errorText = this.GetErrorText();
			if (errorText != null)
			{
				this.ItemUiContext.Tooltip.Show("<color=red>" + errorText + "</color>", null, 0f, null, true);
				return;
			}
			Weapon weapon;
			if ((weapon = base.Item as Weapon) != null)
			{
				if (this.ItemController.HasKnownMalfunction(weapon))
				{
					if (!this.ItemController.HasKnownMalfType(weapon))
					{
						this.ItemUiContext.Tooltip.Show("<color=red>" + GClass1886.GetLocalizedDescription(false) + "</color>", null, 0f, null, true);
						return;
					}
					this.ItemUiContext.Tooltip.Show("<color=red>" + GClass1885.GetLocalizedDescription(weapon.MalfState.State, false) + "</color>", null, 0f, null, true);
					return;
				}
				else if (!weapon.CompatibleAmmo)
				{
					MagazineClass currentMagazine = weapon.GetCurrentMagazine();
					this.ItemUiContext.Tooltip.Show("<color=red>" + string.Format("Ammo ({0}) is not compatible. Need: {1}".Localized(null) + "</color>", "<color=white>" + ((currentMagazine != null) ? currentMagazine.Cartridges.Last.Name.Localized(null) : string.Empty) + "</color>", "<color=white>" + weapon.AmmoCaliber + "</color>"), null, 0f, null, true);
					return;
				}
			}
			if (this.IsTeammateDogtag)
			{
				this.ItemUiContext.Tooltip.Show("You cannot take off a dogtag from a friend or group member".Localized(null), null, 0f, null, true);
				return;
			}
			string text = (this.Examined ? Singleton<ItemFactory>.Instance.BriefItemName(base.Item, base.Item.Name.Localized(null)) : "Unknown item".Localized(null));
			if (base.Item is GClass2499 && this.bool_6)
			{
				text = text + "\n\n<color=red>" + "UI/Inventory/CantUnpackInRaid".Localized(null) + "</color>";
			}
			this.ItemUiContext.Tooltip.Show(text, null, 1.5f, null, true);
		}

		// Token: 0x0600FB09 RID: 64265 RVA: 0x00418F5C File Offset: 0x0041715C
		protected virtual void HideTooltip()
		{
			if (!this.ItemUiContext.Tooltip.Displayed)
			{
				return;
			}
			if (this.ItemUiContext.Tooltip != null)
			{
				this.ItemUiContext.Tooltip.Close();
				return;
			}
			Debug.LogWarning("Tooltip on " + base.name + " is null!");
		}

		// Token: 0x0600FB0A RID: 64266 RVA: 0x00418FBA File Offset: 0x004171BA
		public override void OnPointerEnter(PointerEventData eventData)
		{
			base.OnPointerEnter(eventData);
			if (!base.IsSearched)
			{
				return;
			}
			this.ShowTooltip();
		}

		// Token: 0x0600FB0B RID: 64267 RVA: 0x00418FD2 File Offset: 0x004171D2
		public override void OnPointerExit(PointerEventData eventData)
		{
			base.ItemContext.InventoryError = null;
			base.OnPointerExit(eventData);
			this.HideTooltip();
		}

		// Token: 0x0600FB0C RID: 64268 RVA: 0x00418FED File Offset: 0x004171ED
		protected override void UpdateStaticInfo()
		{
			base.UpdateStaticInfo();
			this.ItemInscription.text = "";
			this._itemViewStats.SetStaticInfo(base.Item, this.Examined);
		}

		// Token: 0x0600FB0D RID: 64269 RVA: 0x0041901C File Offset: 0x0041721C
		protected static string GetStackColor(Item item)
		{
			string text = "#b6c1c7";
			if (item != null)
			{
				if (!(item is GClass2548))
				{
					if (item is BulletClass)
					{
						text = "#dadabc";
					}
				}
				else
				{
					text = "#8db500";
				}
			}
			return text;
		}

		// Token: 0x0600FB0E RID: 64270 RVA: 0x00419054 File Offset: 0x00417254
		public override void UpdateInfo()
		{
			if (!base.IsSearched)
			{
				for (int i = 0; i < base.transform.childCount; i++)
				{
					base.transform.GetChild(i).gameObject.SetActive(false);
				}
				this._unsearchedBackground.gameObject.SetActive(true);
				return;
			}
			if (this._unsearchedBackground != null)
			{
				this._unsearchedBackground.gameObject.SetActive(false);
			}
			Weapon weapon = base.Item as Weapon;
			MagazineClass magazineClass = base.Item as MagazineClass;
			AmmoBox ammoBox = base.Item as AmmoBox;
			bool flag = base.ItemContext.HasViewComponent(EItemViewComponent.ResourceInfo);
			MedKitComponent medKitComponent = (flag ? base.Item.GetItemComponent<MedKitComponent>() : null);
			FoodDrinkComponent foodDrinkComponent = (flag ? base.Item.GetItemComponent<FoodDrinkComponent>() : null);
			ArmorComponent armorComponent = (flag ? base.Item.GetItemComponent<ArmorComponent>() : null);
			DogtagComponent dogtagComponent = (flag ? base.Item.GetItemComponent<DogtagComponent>() : null);
			ResourceComponent resourceComponent = (flag ? base.Item.GetItemComponent<ResourceComponent>() : null);
			KeyComponent keyComponent = (flag ? base.Item.GetItemComponent<KeyComponent>() : null);
			SideEffectComponent sideEffectComponent = (flag ? base.Item.GetItemComponent<SideEffectComponent>() : null);
			GClass2541 gclass = (flag ? (base.Item as GClass2541) : null);
			bool examined = this.Examined;
			string text;
			if (dogtagComponent != null && !string.IsNullOrEmpty(dogtagComponent.Nickname))
			{
				text = (examined ? dogtagComponent.Nickname.SubstringIfNecessary(20) : "???");
			}
			else
			{
				text = (examined ? Singleton<ItemFactory>.Instance.BriefItemName(base.Item, base.Item.ShortName.Localized(null)) : "???");
			}
			this.Caption.text = "<color=#b6c1c7>" + text + "</color>";
			this.ItemValue.text = string.Empty;
			this.SetCountValue();
			base.SetQuestItemViewPanel();
			LockableComponent itemComponent = base.Item.GetItemComponent<LockableComponent>();
			this._lockedIcon.gameObject.SetActive(itemComponent != null && itemComponent.Locked);
			TogglableComponent togglableComponent = (base.ItemContext.HasViewComponent(EItemViewComponent.TogglableComponent) ? base.Item.GetItemComponent<TogglableComponent>() : null);
			this._togglableIcon.gameObject.SetActive(togglableComponent != null);
			if (togglableComponent != null)
			{
				this._togglableIcon.sprite = (togglableComponent.On ? EFTHardSettings.Instance.StaticIcons.TogglableOn : EFTHardSettings.Instance.StaticIcons.TogglableOff);
			}
			if (ItemViewFactory.IsSecureContainer(base.Item) && !base.IsBeingExamined.Value)
			{
				this._secureIcon.gameObject.SetActive(true);
				this._lockedIcon.gameObject.SetActive(false);
			}
			else
			{
				this._secureIcon.gameObject.SetActive(false);
			}
			if (weapon != null)
			{
				MagazineClass currentMagazine = weapon.GetCurrentMagazine();
				bool flag2 = currentMagazine != null && currentMagazine.IsAmmoCompatible(weapon.Chambers);
				weapon.CompatibleAmmo = flag2 || currentMagazine == null;
				string text2 = (examined ? weapon.AmmoCaliber : "?");
				this.ItemInscription.text = text2;
				this.ItemInscription.gameObject.SetActive(text2 != null);
				int num = 0;
				int num2 = 0;
				GridItemView.EItemValueFormat eitemValueFormat = GridItemView.EItemValueFormat.TwoValues;
				string text3 = "red";
				if (currentMagazine != null)
				{
					num = currentMagazine.Count;
					num2 = currentMagazine.MaxCount;
				}
				else if (weapon.ReloadMode == Weapon.EReloadMode.OnlyBarrel)
				{
					num = weapon.Chambers.Select<Slot, Item>(new Func<Slot, Item>(GridItemView.Class2808.class2808_0.method_0)).OfType<BulletClass>().Count<BulletClass>();
					num2 = weapon.Chambers.Length;
				}
				if (num2 > 0)
				{
					text3 = (((float)num / (float)num2 < 0.15f) ? "red" : "#dadabc");
					eitemValueFormat = GridItemView.EItemValueFormat.Other;
				}
				this.SetItemValue(eitemValueFormat, examined, text3, num, num2, null);
			}
			else if (sideEffectComponent != null && sideEffectComponent.Value.Positive())
			{
				this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, (sideEffectComponent.Value / sideEffectComponent.MaxResource < 0.15f) ? "red" : "#009225", (int)sideEffectComponent.Value, sideEffectComponent.MaxResource, "#009225");
			}
			else if (magazineClass != null)
			{
				this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, "#dadabc", magazineClass.Count, magazineClass.MaxCount, null);
			}
			else if (ammoBox != null)
			{
				this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, "#dadabc", ammoBox.Count, ammoBox.MaxCount, null);
			}
			else if (medKitComponent != null)
			{
				this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, "#ff5335", Mathf.RoundToInt(medKitComponent.HpResource), Mathf.RoundToInt((float)medKitComponent.MaxHpResource), null);
			}
			else if (foodDrinkComponent != null && foodDrinkComponent.MaxResource > 1f)
			{
				this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, "#ff5335", Mathf.RoundToInt(foodDrinkComponent.HpPercent), Mathf.RoundToInt(foodDrinkComponent.MaxResource), null);
			}
			else if (armorComponent != null)
			{
				List<RepairableComponent> list = armorComponent.Item.GetItemComponentsInChildren<ArmorComponent>(true).Where<ArmorComponent>(new Func<ArmorComponent, bool>(GridItemView.Class2808.class2808_0.method_1)).Select<ArmorComponent, RepairableComponent>(new Func<ArmorComponent, RepairableComponent>(GridItemView.Class2808.class2808_0.method_2))
					.ToList<RepairableComponent>();
				if (list.Count > 0)
				{
					float num3 = 0f;
					float num4 = 0f;
					foreach (RepairableComponent repairableComponent in list)
					{
						num3 += repairableComponent.Durability;
						num4 += repairableComponent.MaxDurability;
					}
					this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, (num3 <= 0f) ? "#ff0000" : "#ffffff", Math.Round((double)num3, 1), Math.Round((double)num4, 1), null);
				}
			}
			else if (dogtagComponent != null)
			{
				this.ItemInscription.text = dogtagComponent.Level.ToString();
			}
			else if (resourceComponent != null && resourceComponent.MaxResource > 0f)
			{
				this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, "#dadabc", (int)resourceComponent.Value, resourceComponent.MaxResource, null);
			}
			else if (keyComponent != null)
			{
				int maximumNumberOfUsage = keyComponent.Template.MaximumNumberOfUsage;
				if (maximumNumberOfUsage > 0)
				{
					int num5 = maximumNumberOfUsage - keyComponent.NumberOfUsages;
					this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, "#ff5335", Mathf.RoundToInt((float)num5), Mathf.RoundToInt((float)maximumNumberOfUsage), null);
				}
			}
			else if (gclass != null)
			{
				float resource = gclass.Resource;
				float num6 = (float)gclass.MaxRepairResource / 2f;
				this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, (Math.Ceiling((double)resource) <= 0.0) ? "#ff0000" : "#ffffff", (resource > num6) ? Math.Floor((double)resource) : Math.Ceiling((double)resource), gclass.MaxRepairResource, null);
			}
			LootItemClass lootItemClass;
			Weapon weapon2;
			bool flag3 = ((lootItemClass = base.Item as LootItemClass) != null && lootItemClass.MissingVitalParts.Any<Slot>()) || (this.bool_6 && (((weapon2 = base.Item as Weapon) != null && (!weapon2.CompatibleAmmo || this.ItemController.HasKnownMalfunction(weapon2))) || this.method_24(base.Item) || this.method_25(base.Item)));
			if (!base.IsBeingLoadedAmmo.Value && !base.IsBeingLoadedMagazine.Value && !base.IsBeingUnloadedMagazine.Value)
			{
				if (!examined)
				{
					this.MainImage.color = new Color(0f, 0f, 0f, 0.75f);
					this.BackgroundColor = new Color32(0, 0, 0, 100);
				}
				else if (!flag3 && !this.bool_5 && !this.IsConflicting)
				{
					BuffComponent itemComponent2 = base.Item.GetItemComponent<BuffComponent>();
					if (itemComponent2 != null && itemComponent2.IsActive)
					{
						this.MainImage.color = Color.white;
						this.BackgroundColor = new Color32(209, 153, 45, 32);
					}
					else
					{
						this.MainImage.color = Color.white;
						this.BackgroundColor = this.OriginalBackgroundColor;
					}
					this.ChangeRepairBuffStatus();
				}
				else
				{
					this.MainImage.color = Color.red;
					this.BackgroundColor = new Color32(83, 0, 0, 63);
				}
			}
			this.Animator.SetExaminedState(examined);
			this.ItemValue.gameObject.SetActive(this.ItemValue.text.Length > 0);
			if (!base.IsBeingLoadedMagazine.Value && !base.IsBeingUnloadedMagazine.Value)
			{
				base.UpdateColor();
				return;
			}
		}

		// Token: 0x0600FB0F RID: 64271 RVA: 0x0041997C File Offset: 0x00417B7C
		protected virtual void SetCountValue()
		{
			if (base.Item.UnlimitedCount)
			{
				this.SetItemValue(GridItemView.EItemValueFormat.OneValue, true, GridItemView.GetStackColor(base.Item), "A LOT".Localized(null), null, null);
				return;
			}
			if (base.Item.StackObjectsCount != 1)
			{
				this.SetItemValue(GridItemView.EItemValueFormat.OneValue, true, GridItemView.GetStackColor(base.Item), base.Item.StackObjectsCount, null, null);
			}
		}

		// Token: 0x0600FB10 RID: 64272 RVA: 0x004199EC File Offset: 0x00417BEC
		private bool method_23(Item item, out Weapon weapon)
		{
			if (item != null)
			{
				Weapon weapon2;
				if ((weapon2 = item as Weapon) != null)
				{
					Weapon weapon3 = weapon2;
					weapon = weapon3;
					return true;
				}
				MagazineClass magazineClass;
				if ((magazineClass = item as MagazineClass) != null)
				{
					MagazineClass magazineClass2 = magazineClass;
					weapon = magazineClass2.GetRootItem() as Weapon;
					return weapon != null;
				}
				BulletClass bulletClass;
				if ((bulletClass = item as BulletClass) != null)
				{
					BulletClass bulletClass2 = bulletClass;
					ItemAddress currentAddress = bulletClass2.CurrentAddress;
					weapon = ((currentAddress != null) ? currentAddress.GetRootItem() : null) as Weapon;
					return weapon != null;
				}
			}
			weapon = null;
			return false;
		}

		// Token: 0x0600FB11 RID: 64273 RVA: 0x00419A64 File Offset: 0x00417C64
		private bool method_24(Item item)
		{
			Weapon weapon;
			return item is MagazineClass && (weapon = base.Item.GetRootItem() as Weapon) != null && weapon.MalfState.State == Weapon.EMalfunctionState.Feed && this.ItemController.HasKnownMalfunction(weapon);
		}

		// Token: 0x0600FB12 RID: 64274 RVA: 0x00419AAC File Offset: 0x00417CAC
		private bool method_25(Item item)
		{
			if (item is BulletClass)
			{
				ItemAddress currentAddress = base.Item.CurrentAddress;
				Weapon weapon;
				if ((weapon = ((currentAddress != null) ? currentAddress.GetRootItem() : null) as Weapon) != null)
				{
					return weapon.MalfState.State != Weapon.EMalfunctionState.None && this.ItemController.HasKnownMalfunction(weapon);
				}
			}
			return false;
		}

		// Token: 0x0600FB13 RID: 64275 RVA: 0x00419B00 File Offset: 0x00417D00
		protected virtual void SetItemValue(GridItemView.EItemValueFormat format, bool display, string color, object arg1, [CanBeNull] object arg2 = null, [CanBeNull] string color2 = null)
		{
			if (base.Item is Weapon && arg2 != null && (int)arg2 == 0)
			{
				this.ItemValue.text = string.Empty;
				return;
			}
			Player.PlayerInventoryController playerInventoryController;
			if (!display)
			{
				arg1 = "?";
				arg2 = "?";
			}
			else if ((playerInventoryController = this.ItemController as Player.PlayerInventoryController) != null)
			{
				MagazineClass currentMagazine = base.Item.GetCurrentMagazine();
				if (currentMagazine != null)
				{
					Profile profile = playerInventoryController.Profile;
					int num = Mathf.Max(new int[]
					{
						profile.MagDrillsMastering,
						profile.CheckedMagazineSkillLevel(currentMagazine.Id),
						currentMagazine.CheckOverride
					});
					this.ItemValue.text = currentMagazine.GetAmmoCountByLevel((int)arg1, (int)arg2, num, color, playerInventoryController.CheckedMagazine(currentMagazine), playerInventoryController.IsItemEquipped(base.Item), this.ValueFormat);
					return;
				}
			}
			switch (format)
			{
			case GridItemView.EItemValueFormat.OneValue:
				this.ItemValue.text = string.Format("<color={0}>{1}</color>", color, arg1);
				return;
			case GridItemView.EItemValueFormat.TwoValues:
				this.ItemValue.text = string.Format("<color={0}>{1}</color><color={2}>/{3}</color>", new object[]
				{
					color,
					arg1,
					color2 ?? color,
					arg2
				});
				return;
			case GridItemView.EItemValueFormat.Other:
				this.ItemValue.text = string.Format(this.ValueFormat, arg1, arg2, color);
				return;
			default:
				throw new ArgumentOutOfRangeException("format", format, null);
			}
		}

		// Token: 0x0600FB14 RID: 64276 RVA: 0x00419C6B File Offset: 0x00417E6B
		protected override void UpdateInfoVisibility(bool isVisible)
		{
			base.UpdateInfoVisibility(isVisible);
			this._infoPanel.gameObject.SetActive(isVisible);
		}

		// Token: 0x0600FB15 RID: 64277 RVA: 0x00419C85 File Offset: 0x00417E85
		protected void SetItemBinding(EBoundItem? slotName)
		{
			if (this._bindPanel == null)
			{
				return;
			}
			if (slotName != null)
			{
				this._bindPanel.Show(slotName.Value);
				return;
			}
			this._bindPanel.Hide();
		}

		// Token: 0x0600FB16 RID: 64278 RVA: 0x00419CC0 File Offset: 0x00417EC0
		public void AddCustomObjectToInfoPanel(RectTransform customObject, Vector2 anchoredPosition)
		{
			GridItemView.Class2809 @class = new GridItemView.Class2809();
			@class.customObject = customObject;
			@class.customObject.SetParent(this._infoPanel, false);
			@class.customObject.anchoredPosition = anchoredPosition;
			this.CompositeDisposable.AddDisposable(new Action(@class.method_0));
		}

		// Token: 0x0600FB17 RID: 64279 RVA: 0x00419D0F File Offset: 0x00417F0F
		public override void Kill()
		{
			this.method_15();
			if (this.ItemUiContext != null && this.ItemUiContext.Tooltip != null)
			{
				this.ItemUiContext.Tooltip.Close();
			}
			base.Kill();
		}

		// Token: 0x0400DBE9 RID: 56297
		private const float float_2 = 40f;

		// Token: 0x0400DBEA RID: 56298
		private const float float_3 = 12f;

		// Token: 0x0400DBEB RID: 56299
		private static Color color_0 = Color.green;

		// Token: 0x0400DBEC RID: 56300
		private static Color color_1 = Color.yellow;

		// Token: 0x0400DBED RID: 56301
		[SerializeField]
		private Image _unsearchedBackground;

		// Token: 0x0400DBEE RID: 56302
		[SerializeField]
		private Image _secureIcon;

		// Token: 0x0400DBEF RID: 56303
		[SerializeField]
		private Image _lockedIcon;

		// Token: 0x0400DBF0 RID: 56304
		[SerializeField]
		private Image _togglableIcon;

		// Token: 0x0400DBF1 RID: 56305
		[SerializeField]
		private Image _tagColor;

		// Token: 0x0400DBF2 RID: 56306
		[SerializeField]
		private Image _missingLayout;

		// Token: 0x0400DBF3 RID: 56307
		[SerializeField]
		protected ItemViewStats _itemViewStats;

		// Token: 0x0400DBF4 RID: 56308
		[SerializeField]
		protected TextMeshProUGUI ItemInscription;

		// Token: 0x0400DBF5 RID: 56309
		[SerializeField]
		protected TextMeshProUGUI ItemValue;

		// Token: 0x0400DBF6 RID: 56310
		[SerializeField]
		protected TextMeshProUGUI Caption;

		// Token: 0x0400DBF7 RID: 56311
		[SerializeField]
		private TextMeshProUGUI TagName;

		// Token: 0x0400DBF8 RID: 56312
		[SerializeField]
		private BindPanel _bindPanel;

		// Token: 0x0400DBF9 RID: 56313
		[SerializeField]
		private RectTransform _infoPanel;

		// Token: 0x0400DBFA RID: 56314
		[SerializeField]
		private GameObject _resizeRectPanelTemplate;

		// Token: 0x0400DBFB RID: 56315
		private RectTransform rectTransform_1;

		// Token: 0x0400DBFC RID: 56316
		private FilterPanel filterPanel_0;

		// Token: 0x0400DBFD RID: 56317
		private InsuranceCompanyClass gclass2966_0;

		// Token: 0x0400DBFE RID: 56318
		private bool bool_5;

		// Token: 0x0400DBFF RID: 56319
		private bool bool_6;

		// Token: 0x02002B0C RID: 11020
		protected enum EItemValueFormat
		{
			// Token: 0x0400DC01 RID: 56321
			OneValue,
			// Token: 0x0400DC02 RID: 56322
			TwoValues,
			// Token: 0x0400DC03 RID: 56323
			Other
		}

		// Token: 0x02002B0D RID: 11021
		[CompilerGenerated]
		private sealed class Class2807
		{
			// Token: 0x0600FB1B RID: 64283 RVA: 0x00419D6C File Offset: 0x00417F6C
			internal void method_0()
			{
				this.gridItemView_0.HoverTrigger.OnHoverStart -= this.gridItemView_0.method_18;
				this.gridItemView_0.HoverTrigger.OnHoverEnd -= this.gridItemView_0.method_17;
			}

			// Token: 0x0600FB1C RID: 64284 RVA: 0x00419DBB File Offset: 0x00417FBB
			internal void method_1()
			{
				this.gridItemView_0.ItemContext.OnInventoryError -= this.gridItemView_0.method_13;
			}

			// Token: 0x0600FB1D RID: 64285 RVA: 0x00419DDE File Offset: 0x00417FDE
			internal void method_2()
			{
				this.weapon.MalfState.OnStateChanged -= this.gridItemView_0.UpdateInfo;
			}

			// Token: 0x0600FB1E RID: 64286 RVA: 0x00419E02 File Offset: 0x00418002
			internal void method_3()
			{
				this.gridItemView_0.ItemOwner.UnregisterView(this.gridItemView_0);
			}

			// Token: 0x0600FB1F RID: 64287 RVA: 0x00419E1A File Offset: 0x0041801A
			internal void method_4()
			{
				this.gridItemView_0.ItemController.UnregisterView(this.gridItemView_0);
			}

			// Token: 0x0600FB20 RID: 64288 RVA: 0x00419E32 File Offset: 0x00418032
			internal void method_5()
			{
				this.gridItemView_0.ItemController.ExamineEvent -= this.gridItemView_0.method_22;
			}

			// Token: 0x0600FB21 RID: 64289 RVA: 0x00419E55 File Offset: 0x00418055
			internal void method_6()
			{
				this.filterPanel.CurrentFilterChanged -= this.gridItemView_0.method_12;
			}

			// Token: 0x0400DC04 RID: 56324
			public GridItemView gridItemView_0;

			// Token: 0x0400DC05 RID: 56325
			public Weapon weapon;

			// Token: 0x0400DC06 RID: 56326
			public FilterPanel filterPanel;
		}

		// Token: 0x02002B0F RID: 11023
		[CompilerGenerated]
		[Serializable]
		private sealed class Class2808
		{
			// Token: 0x0600FB26 RID: 64294 RVA: 0x00170C3A File Offset: 0x0016EE3A
			internal Item method_0(Slot x)
			{
				return x.ContainedItem;
			}

			// Token: 0x0600FB27 RID: 64295 RVA: 0x003BC13A File Offset: 0x003BA33A
			internal bool method_1(ArmorComponent x)
			{
				return x.ArmorClass > 0;
			}

			// Token: 0x0600FB28 RID: 64296 RVA: 0x003C9BF7 File Offset: 0x003C7DF7
			internal RepairableComponent method_2(ArmorComponent x)
			{
				return x.Repairable;
			}

			// Token: 0x0400DC0B RID: 56331
			public static readonly GridItemView.Class2808 class2808_0 = new GridItemView.Class2808();

			// Token: 0x0400DC0C RID: 56332
			public static Func<Slot, Item> func_0;

			// Token: 0x0400DC0D RID: 56333
			public static Func<ArmorComponent, bool> func_1;

			// Token: 0x0400DC0E RID: 56334
			public static Func<ArmorComponent, RepairableComponent> func_2;
		}

		// Token: 0x02002B10 RID: 11024
		[CompilerGenerated]
		private sealed class Class2809
		{
			// Token: 0x0600FB2A RID: 64298 RVA: 0x0041A01A File Offset: 0x0041821A
			internal void method_0()
			{
				global::UnityEngine.Object.Destroy(this.customObject.gameObject);
			}

			// Token: 0x0400DC0F RID: 56335
			public RectTransform customObject;
		}
	}
}

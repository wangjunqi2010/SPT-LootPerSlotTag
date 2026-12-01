using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.UI.Insurance;
using JetBrains.Annotations;
using JsonType;
using TMPro;
using UI.DragAndDrop.ItemViews;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002005 RID: 8197
	public class GridItemView : ItemView, IAddHandler, IItemRelatedView, IRemoveHandler, IMagazineChangedHandler, ILoadMagazineHandler, IUnloadMagazineHandler, IInventoryMagazineCheckHandler, IRefreshHandler, IDrainHandler, IBindHandler, IUnbindHandler
	{
		// Token: 0x17002A4E RID: 10830
		// (get) Token: 0x0600FF1E RID: 65310 RVA: 0x00224CA3 File Offset: 0x00222EA3
		public ItemViewStats ItemViewStats
		{
			get
			{
				return this.BottomPanel.ItemViewStats;
			}
		}

		// Token: 0x17002A4F RID: 10831
		// (get) Token: 0x0600FF1F RID: 65311 RVA: 0x00224CB0 File Offset: 0x00222EB0
		public TextMeshProUGUI ItemInscription
		{
			get
			{
				return this.BottomPanel.ItemInscription;
			}
		}

		// Token: 0x17002A50 RID: 10832
		// (get) Token: 0x0600FF20 RID: 65312 RVA: 0x00224CBD File Offset: 0x00222EBD
		public TextMeshProUGUI ItemValue
		{
			get
			{
				return this.BottomPanel.ItemValue;
			}
		}

		// Token: 0x17002A51 RID: 10833
		// (get) Token: 0x0600FF21 RID: 65313 RVA: 0x00224CCA File Offset: 0x00222ECA
		public PointerEventsProxy ValuePointerEventsProxy
		{
			get
			{
				return this.BottomPanel.ValuePointerEventsProxy;
			}
		}

		// Token: 0x17002A52 RID: 10834
		// (get) Token: 0x0600FF22 RID: 65314 RVA: 0x00224CD7 File Offset: 0x00222ED7
		public virtual string ValueFormat
		{
			get
			{
				return "<color={2}>{0}</color>/{1}";
			}
		}

		// Token: 0x17002A53 RID: 10835
		// (get) Token: 0x0600FF23 RID: 65315 RVA: 0x00224CDE File Offset: 0x00222EDE
		public InsuredItem InsuredItem
		{
			get
			{
				return InsuredItem.FindOrCreate(base.Item);
			}
		}

		// Token: 0x17002A54 RID: 10836
		// (get) Token: 0x0600FF24 RID: 65316 RVA: 0x00224CEB File Offset: 0x00222EEB
		public Image SecureIcon
		{
			get
			{
				return this._secureIcon;
			}
		}

		// Token: 0x17002A55 RID: 10837
		// (get) Token: 0x0600FF25 RID: 65317 RVA: 0x00224CF3 File Offset: 0x00222EF3
		public Image LockedIcon
		{
			get
			{
				return this._lockedIcon;
			}
		}

		// Token: 0x17002A56 RID: 10838
		// (get) Token: 0x0600FF26 RID: 65318 RVA: 0x00224CFB File Offset: 0x00222EFB
		public Image TogglableIcon
		{
			get
			{
				return this._togglableIcon;
			}
		}

		// Token: 0x17002A57 RID: 10839
		// (get) Token: 0x0600FF27 RID: 65319 RVA: 0x00224D03 File Offset: 0x00222F03
		public override bool IsInteractable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17002A58 RID: 10840
		// (get) Token: 0x0600FF28 RID: 65320 RVA: 0x00224D06 File Offset: 0x00222F06
		// (set) Token: 0x0600FF29 RID: 65321 RVA: 0x00224D0E File Offset: 0x00222F0E
		public string CurrentItemValue
		{
			get
			{
				return this._currentItemValue;
			}
			set
			{
				this._currentItemValue = value;
				this.ItemValue.SetText(value, true);
			}
		}

		// Token: 0x0600FF2A RID: 65322 RVA: 0x00224D24 File Offset: 0x00222F24
		public override void OnBeingExaminedChanged(bool isBeingExamined)
		{
			base.OnBeingExaminedChanged(isBeingExamined);
			this.SetInscriptionVisibility(!isBeingExamined);
			this.SetValueVisibility(!isBeingExamined);
			this.Caption.gameObject.SetActive(!isBeingExamined);
		}

		// Token: 0x0600FF2B RID: 65323 RVA: 0x00609E6C File Offset: 0x0060806C
		public static GridItemView Create(Item item, ItemContext sourceContext, ItemRotation rotation, ItemController itemController, IItemOwner itemOwner, [CanBeNull] FilterPanel filterPanel, [CanBeNull] IContainerView container, [CanBeNull] ItemUiContext itemUiContext, InsuranceCompany insurance, WishlistManager wishlistManager)
		{
			GridItemView gridItemView = ItemViewFactory.CreateFromPool<GridItemView>("grid_layout");
			gridItemView.NewGridItemView(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance, wishlistManager);
			gridItemView.Init();
			return gridItemView;
		}

		// Token: 0x0600FF2C RID: 65324 RVA: 0x00609EA0 File Offset: 0x006080A0
		public GridItemView NewGridItemView(Item item, ItemContext sourceContext, ItemRotation rotation, ItemController itemController, IItemOwner itemOwner, [CanBeNull] FilterPanel filterPanel, [CanBeNull] IContainerView container, [CanBeNull] ItemUiContext itemUiContext, InsuranceCompany insurance, [CanBeNull] WishlistManager wishlistManger = null)
		{
			GridItemView.CG_NewGridItemView cg_NewGridItemView = new GridItemView.CG_NewGridItemView();
			cg_NewGridItemView.gridItemView_0 = this;
			cg_NewGridItemView.filterPanel = filterPanel;
			this._inRaid = InGameStatus.InRaid;
			this._isValueProxyActive = false;
			this._wishlistManager = wishlistManger;
			base.NewItemView(item, sourceContext, rotation, itemController, container, itemOwner, itemUiContext);
			this.IsConflicting = false;
			ItemAddress currentAddress = item.CurrentAddress;
			base.IsSearched = !(((currentAddress != null) ? currentAddress.Container : null) is ISearchableContainer) || itemController.SearchController.IsItemKnown(item, null);
			base.RectTransform.anchorMin = new Vector2(0f, 0f);
			base.RectTransform.anchorMax = new Vector2(0f, 0f);
			this._insurance = insurance;
			this._filterPanel = cg_NewGridItemView.filterPanel;
			this.EnableInsuranceIcons(false);
			if (this._insurance != null)
			{
				this.CompositeDisposable.SubscribeEvent<InsuredItem>(insurance.OnItemInsured, new Action<InsuredItem>(this.ChangeInsuredStatus));
				this.ChangeInsuredStatus(this.InsuredItem);
				if (base.HoverTrigger != null && insurance.Insured(base.Item.Id))
				{
					if (this.InsuredItem.InsurerId != null)
					{
						base.HoverTrigger.OnHoverStart += this.OnHoverStart;
						base.HoverTrigger.OnHoverEnd += this.OnHoverEnd;
						this.CompositeDisposable.AddDisposable(new Action(cg_NewGridItemView.method_0));
					}
					else
					{
						insurance.Logger.LogError("<b>Insurance.</b> [Insurer] on {0} is null.", new object[] { base.Item.ShortName.Localized(null) });
					}
				}
			}
			if (this._wishlistView != null)
			{
				this._wishlistView.Show(wishlistManger, item.TemplateId, this.Examined);
			}
			this.ChangeRepairBuffStatus();
			base.ItemContext.OnInventoryError += this.InventoryErrorHandler;
			this.CompositeDisposable.AddDisposable(new Action(cg_NewGridItemView.method_1));
			if (this._inRaid && this.CanHaveMalfunctions(item, out cg_NewGridItemView.weapon))
			{
				cg_NewGridItemView.weapon.MalfState.OnStateChanged += this.UpdateInfo;
				this.CompositeDisposable.AddDisposable(new Action(cg_NewGridItemView.method_2));
			}
			if (this.ItemOwner != null)
			{
				this.ItemOwner.RegisterView(this);
				this.CompositeDisposable.AddDisposable(new Action(cg_NewGridItemView.method_3));
			}
			if (this.ItemController != this.ItemOwner && this.ItemController != null)
			{
				this.ItemController.RegisterView(this);
				this.CompositeDisposable.AddDisposable(new Action(cg_NewGridItemView.method_4));
			}
			if (this.ItemController != null)
			{
				this.ItemController.ExamineEvent += this.OnExamine;
				this.CompositeDisposable.AddDisposable(new Action(cg_NewGridItemView.method_5));
			}
			bool flag = true;
			using (IEnumerator<AddItemEventArgs> enumerator = this.ItemController.SelectEvents<AddItemEventArgs>(base.Item).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Status != CommandStatus.Succeed)
					{
						flag = false;
						break;
					}
				}
			}
			this.SetItemBinding(flag ? ItemView.GetBindingForItem(this.ItemController, base.Item) : null);
			this.CompositeDisposable.BindState<bool>(base.IsBeingDragged, new Action<bool>(this.DraggedHandler));
			this.UpdateTag();
			if (this._missingLayout != null)
			{
				this._missingLayout.gameObject.SetActive(false);
			}
			IMissingChildrenContextComponent missingChildrenContextComponent = base.ItemContext as IMissingChildrenContextComponent;
			if (missingChildrenContextComponent != null && this._missingLayout != null)
			{
				this._missingLayout.gameObject.SetActive(missingChildrenContextComponent.HasMissingChildren);
			}
			ItemContext itemContext = base.ItemContext;
			cg_NewGridItemView.selectableContext = itemContext as SelectableItemContext;
			if (cg_NewGridItemView.selectableContext != null)
			{
				EItemViewType viewType = cg_NewGridItemView.selectableContext.ViewType;
				switch (viewType)
				{
				case EItemViewType.Empty:
				case EItemViewType.Inventory:
				case EItemViewType.ScavInventory:
				case EItemViewType.TradingPlayer:
				case EItemViewType.TransferPlayer:
				case EItemViewType.TransferTrader:
					break;
				case EItemViewType.Handbook:
				case EItemViewType.TradingTrader:
				case EItemViewType.TradingSell:
					goto IL_0472;
				default:
					if (viewType != EItemViewType.HideoutAreaStash && viewType - EItemViewType.InventoryWithoutDiscard > 1)
					{
						goto IL_0472;
					}
					break;
				}
				this._selectableContext = cg_NewGridItemView.selectableContext;
				this.ChangeSelectedStatus(cg_NewGridItemView.selectableContext.IsSelected);
				cg_NewGridItemView.selectableContext.OnSelected += this.ChangeSelectedStatus;
				this.CompositeDisposable.AddDisposable(new Action(cg_NewGridItemView.method_6));
			}
			IL_0472:
			if (this.ValuePointerEventsProxy != null)
			{
				this.CompositeDisposable.SubscribeEvent(this.ValuePointerEventsProxy.OnPointerEnter, new Action(this.ValueProxyPointerEnterHandler));
				this.CompositeDisposable.SubscribeEvent(this.ValuePointerEventsProxy.OnPointerExit, new Action(this.ValueProxyPointerExitHandler));
			}
			if (cg_NewGridItemView.filterPanel == null)
			{
				return this;
			}
			this.FilterChangedHandler();
			cg_NewGridItemView.filterPanel.CurrentFilterChanged += this.FilterChangedHandler;
			this.CompositeDisposable.AddDisposable(new Action(cg_NewGridItemView.method_7));
			return this;
		}

		// Token: 0x0600FF2D RID: 65325 RVA: 0x00224D55 File Offset: 0x00222F55
		public override void Init(ResourceTypeInfo resourceType, bool isStub = false)
		{
			base.Init(resourceType, isStub);
			this.UpdateValueText();
		}

		// Token: 0x0600FF2E RID: 65326 RVA: 0x00224D65 File Offset: 0x00222F65
		public void UpdateValueText()
		{
			if (this.ItemValue.text != this.CurrentItemValue)
			{
				this.ItemValue.text = this.CurrentItemValue;
			}
		}

		// Token: 0x0600FF2F RID: 65327 RVA: 0x00224D90 File Offset: 0x00222F90
		public void SetValueVisibility(bool visible)
		{
			this.ItemValue.gameObject.SetActive(visible);
		}

		// Token: 0x0600FF30 RID: 65328 RVA: 0x00224DA3 File Offset: 0x00222FA3
		public virtual void SetInscription(string inscription)
		{
			this.ItemInscription.text = inscription;
		}

		// Token: 0x0600FF31 RID: 65329 RVA: 0x00224DB1 File Offset: 0x00222FB1
		public virtual void SetInscriptionVisibility(bool visible)
		{
			this.ItemInscription.gameObject.SetActive(visible);
		}

		// Token: 0x0600FF32 RID: 65330 RVA: 0x0060A3C8 File Offset: 0x006085C8
		public override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
		{
			if (button == PointerEventData.InputButton.Left && !doubleClick)
			{
				SelectableItemContext selectableContext = this._selectableContext;
				string text;
				if (selectableContext != null && selectableContext.IsActive(out text))
				{
					this._selectableContext.ToggleSelection();
					return;
				}
			}
			base.OnClick(button, position, doubleClick);
		}

		// Token: 0x0600FF33 RID: 65331 RVA: 0x00224DC4 File Offset: 0x00222FC4
		public virtual void ChangeSelectedStatus(bool selected)
		{
			if (this._missingLayout != null)
			{
				this._missingLayout.gameObject.SetActive(selected);
			}
		}

		// Token: 0x0600FF34 RID: 65332 RVA: 0x00224DE5 File Offset: 0x00222FE5
		public void FilterChangedHandler()
		{
			base.IsFilteredOut.Value = !this._filterPanel.IsFilteredSingleItem(base.Item);
		}

		// Token: 0x0600FF35 RID: 65333 RVA: 0x0060A408 File Offset: 0x00608608
		public void InventoryErrorHandler(InventoryError error)
		{
			ItemManipulator.ResizeError resizeError = error as ItemManipulator.ResizeError;
			bool flag = resizeError != null && resizeError.ConflictingItem == base.Item;
			if (this._hasResizeConflict == flag)
			{
				return;
			}
			this._hasResizeConflict = flag;
			if (this._hasResizeConflict)
			{
				if (this._resizeRectPanel == null)
				{
					this._resizeRectPanel = (RectTransform)global::UnityEngine.Object.Instantiate<GameObject>(this._resizeRectPanelTemplate, base.transform, false).transform;
					this._resizeRectPanel.gameObject.SetActive(this._hasResizeConflict);
				}
				this._resizeRectPanel.sizeDelta = ItemViewFactory.GetCellPixelSize(((GridItemAddress)resizeError.ConflictingItem.Parent).LocationInGrid.r.Rotate(resizeError.NewSize));
				base.transform.SetAsLastSibling();
			}
			else if (this._resizeRectPanel != null)
			{
				global::UnityEngine.Object.Destroy(this._resizeRectPanel.gameObject);
			}
			this.UpdateInfo();
		}

		// Token: 0x0600FF36 RID: 65334 RVA: 0x0060A500 File Offset: 0x00608700
		public void ShowAcceptHighlight(DragItemContext dragItemContext)
		{
			OperationResult operationResult;
			if (this.Container.CanAccept(dragItemContext, base.ItemContext, out operationResult))
			{
				CompoundItem compoundItem = base.Item as CompoundItem;
				if (compoundItem != null && compoundItem.Grids.Any<Grid>())
				{
					this.SelectedColor = GridItemView.MERGE_COLOR;
				}
				else if (base.Item.StackMaxSize > 1)
				{
					this.SelectedColor = GridItemView.MERGE_COLOR;
				}
				else
				{
					this.SelectedColor = GridItemView.ACCEPT_COLOR;
				}
			}
			else
			{
				if (!base.CanInteract(dragItemContext))
				{
					this.HideAcceptHighlight();
					return;
				}
				this.SelectedColor = GridItemView.ACCEPT_COLOR;
			}
			this.SelectedColor.a = 0.19607843f;
			this.HighlightedGlobally = true;
			base.UpdateColor();
		}

		// Token: 0x0600FF37 RID: 65335 RVA: 0x00224E06 File Offset: 0x00223006
		public void HideAcceptHighlight()
		{
			this.SelectedColor = ItemView.DefaultSelectedColor;
			this.HighlightedGlobally = false;
			base.UpdateColor();
		}

		// Token: 0x0600FF38 RID: 65336 RVA: 0x0060A5AC File Offset: 0x006087AC
		public override void CheckAcceptHandler(DragItemContext dragItemContext)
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
			if (dragItemContext == null)
			{
				this.HideAcceptHighlight();
				return;
			}
			if (!base.Item.Equals(dragItemContext.Item) && !base.Item.IsChildOf(dragItemContext.Item))
			{
				this.ShowAcceptHighlight(dragItemContext);
				return;
			}
		}

		// Token: 0x0600FF39 RID: 65337 RVA: 0x00224E20 File Offset: 0x00223020
		public void DraggedHandler(bool dragged)
		{
			this.Animator.SetDragState(dragged);
		}

		// Token: 0x0600FF3A RID: 65338 RVA: 0x00224E2E File Offset: 0x0022302E
		public void OnHoverEnd(PointerEventData eventData)
		{
			this.ItemUiContext.Tooltip.Close();
			this.ShowTooltip();
		}

		// Token: 0x0600FF3B RID: 65339 RVA: 0x0060A610 File Offset: 0x00608810
		public void OnHoverStart(PointerEventData eventData)
		{
			this.HideTooltip();
			this.ItemUiContext.Tooltip.Show(string.Concat(new string[]
			{
				"<color=#dd831a><b>",
				"Insured by".Localized(null),
				"</b></color> <color=white>",
				Singleton<GlobalConfiguration>.Instance.TradersSettings[this.InsuredItem.InsurerId].Nickname.Localized(null),
				"</color>"
			}), null, 0f, null);
		}

		// Token: 0x0600FF3C RID: 65340 RVA: 0x00224E46 File Offset: 0x00223046
		public void ChangeInsuredStatus(InsuredItem item)
		{
			if (item.Id != this.InsuredItem.Id)
			{
				return;
			}
			this.EnableInsuranceIcons(this._insurance.Insured(base.Item.Id));
		}

		// Token: 0x0600FF3D RID: 65341 RVA: 0x00224E7D File Offset: 0x0022307D
		public void EnableInsuranceIcons(bool enable)
		{
			if (this.InsuredItemBorder != null)
			{
				this.InsuredItemBorder.SetActive(enable);
			}
			if (base.InsuredIcon != null)
			{
				base.InsuredIcon.SetActive(enable);
			}
		}

		// Token: 0x0600FF3E RID: 65342 RVA: 0x0060A6AC File Offset: 0x006088AC
		public void ChangeRepairBuffStatus()
		{
			if (base.RepairBuffIcon == null)
			{
				return;
			}
			BuffComponent buffComponent;
			if (this.TryGetBuff(out buffComponent) && this.Examined)
			{
				base.RepairBuffIcon.sprite = EFTHardSettings.Instance.StaticIcons.GetAttributeIcon(buffComponent.BuffAttributeId);
				base.RepairBuffIcon.SetNativeSize();
				base.RepairBuffIcon.gameObject.SetActive(true);
				return;
			}
			base.RepairBuffIcon.gameObject.SetActive(false);
		}

		// Token: 0x0600FF3F RID: 65343 RVA: 0x00224EB3 File Offset: 0x002230B3
		public bool TryGetBuff(out BuffComponent buff)
		{
			buff = null;
			buff = this.GetActiveBuffs().OrderBy<BuffComponent, int>(new Func<BuffComponent, int>(GridItemView.CG_Class3348.CG_Class3348.method_0)).FirstOrDefault<BuffComponent>();
			return buff != null;
		}

		// Token: 0x0600FF40 RID: 65344 RVA: 0x00224EEE File Offset: 0x002230EE
		public IEnumerable<BuffComponent> GetActiveBuffs()
		{
			GridItemView.CG_GetActiveBuffs cg_GetActiveBuffs = new GridItemView.CG_GetActiveBuffs(-2);
			cg_GetActiveBuffs.gridItemView_0 = this;
			return cg_GetActiveBuffs;
		}

		// Token: 0x0600FF41 RID: 65345 RVA: 0x00224EFE File Offset: 0x002230FE
		void IRefreshHandler.OnRefreshItem(RefreshItemEventArgs eventArgs)
		{
			this.OnRefreshItem(eventArgs);
		}

		// Token: 0x0600FF42 RID: 65346 RVA: 0x0060A730 File Offset: 0x00608930
		public virtual void OnRefreshItem(RefreshItemEventArgs eventArgs)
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
			this.UpdateTag();
			this.UpdateRemoveError(true);
		}

		// Token: 0x0600FF43 RID: 65347 RVA: 0x0060A794 File Offset: 0x00608994
		public void UpdateTag()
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
				this.ResizeTag().HandleExceptions();
				return;
			}
			this._tagColor.gameObject.SetActive(false);
		}

		// Token: 0x0600FF44 RID: 65348 RVA: 0x0060A854 File Offset: 0x00608A54
		public async Task ResizeTag()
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

		// Token: 0x0600FF45 RID: 65349 RVA: 0x00224F07 File Offset: 0x00223107
		void IAddHandler.OnItemAdded(AddItemEventArgs eventArgs)
		{
			this.OnItemAdded(eventArgs);
		}

		// Token: 0x0600FF46 RID: 65350 RVA: 0x00224F10 File Offset: 0x00223110
		public virtual void OnItemAdded(AddItemEventArgs eventArgs)
		{
			if (eventArgs.Status != CommandStatus.Succeed)
			{
				return;
			}
			this.CheckSlot(eventArgs.To);
			this.SetItemBinding(ItemView.GetBindingForItem(this.ItemController, base.Item));
		}

		// Token: 0x0600FF47 RID: 65351 RVA: 0x00224F3F File Offset: 0x0022313F
		void IRemoveHandler.OnItemRemoved(RemoveItemEventArgs eventArgs)
		{
			this.OnItemRemoved(eventArgs);
		}

		// Token: 0x0600FF48 RID: 65352 RVA: 0x00224F48 File Offset: 0x00223148
		public virtual void OnItemRemoved(RemoveItemEventArgs eventArgs)
		{
			if (eventArgs.Status == CommandStatus.Succeed)
			{
				this.CheckSlot(eventArgs.From);
			}
			if (eventArgs.Item == base.Item && eventArgs.Status == CommandStatus.Succeed)
			{
				this.UpdateInfo();
			}
		}

		// Token: 0x0600FF49 RID: 65353 RVA: 0x00224F7C File Offset: 0x0022317C
		void IMagazineChangedHandler.OnMagazineChange(Magazine magazine)
		{
			if (magazine == base.Item)
			{
				this.UpdateInfo();
			}
		}

		// Token: 0x0600FF4A RID: 65354 RVA: 0x00224F8D File Offset: 0x0022318D
		void IInventoryMagazineCheckHandler.OnInventoryMagazineCheck(Magazine magazine, float speed, bool status)
		{
			if (magazine == base.Item)
			{
				base.SetInventoryCheckMagazineStatus(speed, status);
			}
		}

		// Token: 0x0600FF4B RID: 65355 RVA: 0x00224FA0 File Offset: 0x002231A0
		public void CheckSlot([CanBeNull] ItemAddress location)
		{
			if (this == null)
			{
				return;
			}
			if (location.IsChildOf(base.Item, false))
			{
				this.RefreshIcon();
				this.UpdateInfo();
				this.UpdateTag();
				this.UpdateItemName();
			}
		}

		// Token: 0x0600FF4C RID: 65356 RVA: 0x0060A898 File Offset: 0x00608A98
		void IUnbindHandler.OnUnbindItem(UnbindItemEventArgs eventArgs)
		{
			if (eventArgs.Status == CommandStatus.Succeed && eventArgs.Item == base.Item)
			{
				this.SetItemBinding(null);
			}
		}

		// Token: 0x0600FF4D RID: 65357 RVA: 0x00224FD3 File Offset: 0x002231D3
		void IBindHandler.OnBindItem(BindItemEventArgs eventArgs)
		{
			if (eventArgs.Status == CommandStatus.Succeed && eventArgs.Item == base.Item)
			{
				this.SetItemBinding(new EBoundItem?(eventArgs.Index));
			}
		}

		// Token: 0x0600FF4E RID: 65358 RVA: 0x00224FFD File Offset: 0x002231FD
		void IDrainHandler.OnDrain(DrainItemEventArgs eventArgs)
		{
			if (eventArgs.Item == base.Item)
			{
				base.IsBeingDrained.Value = eventArgs.Status == CommandStatus.Begin;
			}
		}

		// Token: 0x0600FF4F RID: 65359 RVA: 0x0060A8CC File Offset: 0x00608ACC
		public void OnExamine(ExamineItemEventArgs eventArgs)
		{
			if (eventArgs.Item == base.Item)
			{
				base.SetBeingExaminedState(eventArgs);
			}
			if (eventArgs.Item.TemplateId != base.Item.TemplateId)
			{
				return;
			}
			if (this._wishlistView != null)
			{
				this._wishlistView.SetExamined(true);
			}
			this.UpdateStaticInfo();
			this.UpdateInfo();
		}

		// Token: 0x0600FF50 RID: 65360 RVA: 0x00225021 File Offset: 0x00223221
		void ILoadMagazineHandler.OnLoadMagazine(LoadMagazineEventArgs eventArgs)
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

		// Token: 0x0600FF51 RID: 65361 RVA: 0x00225052 File Offset: 0x00223252
		void IUnloadMagazineHandler.OnUnloadMagazine(UnloadMagazineEventArgs eventArgs)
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

		// Token: 0x0600FF52 RID: 65362 RVA: 0x0060A934 File Offset: 0x00608B34
		[CanBeNull]
		public virtual string GetErrorText()
		{
			Error error = base.RemoveError.Value;
			IMissingChildrenContextComponent missingChildrenContextComponent = base.ItemContext as IMissingChildrenContextComponent;
			if (missingChildrenContextComponent != null && missingChildrenContextComponent.HasMissingChildren)
			{
				error = missingChildrenContextComponent.Error;
			}
			if (error == null)
			{
				return null;
			}
			if (error is ItemManipulator.ItemManuallyLockedError)
			{
				return "<sprite name=\"LockedIcon\"> " + this.GetItemName();
			}
			LocalizedError localizedError = error as LocalizedError;
			string text = ((localizedError != null) ? localizedError.GetLocalizedDescription() : base.RemoveError.Value.ToString());
			return "<color=red>" + text + "</color>";
		}

		// Token: 0x0600FF53 RID: 65363 RVA: 0x0060A9BC File Offset: 0x00608BBC
		public void ShowTooltipArmorPlate(ArmorPlate armorPlate, ArmorSlot armorSlot)
		{
			string errorText = this.GetErrorText();
			string text = ArmorPlatesFormatter.FormatArmorPlateTooltip(armorPlate, armorSlot, errorText);
			this.ItemUiContext.Tooltip.Show(text, null, 0.6f, null);
		}

		// Token: 0x0600FF54 RID: 65364 RVA: 0x0060AA04 File Offset: 0x00608C04
		public virtual void ShowTooltip()
		{
			ArmorPlate armorPlate = base.Item as ArmorPlate;
			if (armorPlate != null)
			{
				SlotItemAddress slotItemAddress = base.Item.CurrentAddress as SlotItemAddress;
				if (slotItemAddress != null)
				{
					ArmorSlot armorSlot = slotItemAddress.Slot as ArmorSlot;
					if (armorSlot != null)
					{
						this.ShowTooltipArmorPlate(armorPlate, armorSlot);
						return;
					}
				}
			}
			string errorText = this.GetErrorText();
			if (errorText != null)
			{
				this.ItemUiContext.Tooltip.Show(errorText, null, 0f, null);
				return;
			}
			Weapon weapon = base.Item as Weapon;
			if (weapon != null)
			{
				IMalfunctionController malfunctionController = this.ItemController as IMalfunctionController;
				if (malfunctionController != null && malfunctionController.HasKnownMalfunction(weapon))
				{
					if (!malfunctionController.HasKnownMalfType(weapon))
					{
						this.ItemUiContext.Tooltip.Show("<color=red>" + MalfunctionExamineTypeNotification.GetLocalizedDescription(false) + "</color>", null, 0f, null);
						return;
					}
					this.ItemUiContext.Tooltip.Show("<color=red>" + MalfunctionRepairRequiredNotification.GetLocalizedDescription(weapon.MalfState.State, false) + "</color>", null, 0f, null);
					return;
				}
				else if (!weapon.CompatibleAmmo)
				{
					Magazine currentMagazine = weapon.GetCurrentMagazine();
					this.ItemUiContext.Tooltip.Show("<color=red>" + string.Format("Ammo ({0}) is not compatible. Need: {1}".Localized(null) + "</color>", "<color=white>" + ((currentMagazine != null) ? currentMagazine.Cartridges.Last.Name.Localized(null) : string.Empty) + "</color>", "<color=white>" + weapon.AmmoCaliber + "</color>"), null, 0f, null);
					return;
				}
			}
			if (this.IsTeammateDogtag)
			{
				this.ItemUiContext.Tooltip.Show("You cannot take off a dogtag from a friend or group member".Localized(null), null, 0f, null);
				return;
			}
			string text = this.GetItemName();
			if (base.Item is SingleUseContainer && this._inRaid)
			{
				text = text + "\n\n<color=red>" + "UI/Inventory/CantUnpackInRaid".Localized(null) + "</color>";
			}
			this.ItemUiContext.Tooltip.Show(text, null, 0.6f, null);
		}

		// Token: 0x0600FF55 RID: 65365 RVA: 0x0022507E File Offset: 0x0022327E
		public string GetItemName()
		{
			if (!this.Examined)
			{
				return "Unknown item".Localized(null);
			}
			return Singleton<ItemFactory>.Instance.BriefItemName(base.Item, base.Item.Name.Localized(null));
		}

		// Token: 0x0600FF56 RID: 65366 RVA: 0x0060ACA0 File Offset: 0x00608EA0
		public virtual void HideTooltip()
		{
			if (this.ItemUiContext.Tooltip.Displayed)
			{
				this.ItemUiContext.Tooltip.Close();
			}
			if (this.ItemUiContext.MultiLineTooltip.Displayed)
			{
				this.ItemUiContext.MultiLineTooltip.Close();
			}
		}

		// Token: 0x0600FF57 RID: 65367 RVA: 0x002250B5 File Offset: 0x002232B5
		public override void OnPointerEnter(PointerEventData eventData)
		{
			base.OnPointerEnter(eventData);
			if (!base.IsSearched)
			{
				return;
			}
			this.ShowTooltip();
		}

		// Token: 0x0600FF58 RID: 65368 RVA: 0x002250CD File Offset: 0x002232CD
		public override void OnPointerExit(PointerEventData eventData)
		{
			base.ItemContext.InventoryError = null;
			base.OnPointerExit(eventData);
			this.HideTooltip();
		}

		// Token: 0x0600FF59 RID: 65369 RVA: 0x002250E8 File Offset: 0x002232E8
		public override void UpdateStaticInfo()
		{
			base.UpdateStaticInfo();
			this.SetInscription(string.Empty);
			this.SetInscriptionVisibility(false);
			this.ItemViewStats.SetStaticInfo(base.Item, this.Examined);
		}

		// Token: 0x0600FF5A RID: 65370 RVA: 0x0060ACF4 File Offset: 0x00608EF4
		public static string GetStackColor(Item item)
		{
			string text = "#b6c1c7";
			if (!(item is Money))
			{
				if (item is Ammo)
				{
					text = "#dadabc";
				}
			}
			else
			{
				text = "#8db500";
			}
			return text;
		}

		// Token: 0x0600FF5B RID: 65371 RVA: 0x0060AD28 File Offset: 0x00608F28
		public string ItemShortName(ItemAddress itemAddress)
		{
			SlotItemAddress slotItemAddress = itemAddress as SlotItemAddress;
			if (slotItemAddress != null)
			{
				ArmorSlot armorSlot = slotItemAddress.Slot as ArmorSlot;
				if (armorSlot != null && base.Item is ArmorPlate)
				{
					return armorSlot.LocalizedName();
				}
			}
			return base.Item.ShortName.Localized(null);
		}

		// Token: 0x0600FF5C RID: 65372 RVA: 0x0060AD74 File Offset: 0x00608F74
		public override void UpdateInfo()
		{
			if (base.Item == null)
			{
				return;
			}
			ItemAddress currentAddress = base.Item.CurrentAddress;
			base.IsSearched = !(((currentAddress != null) ? currentAddress.Container : null) is ISearchableContainer) || this.ItemController.SearchController.IsItemKnown(base.Item, null);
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
			if (this._pinBackground != null)
			{
				this._pinBackground.gameObject.SetActive(base.Item.PinLockState > EItemPinLockState.Free);
			}
			if (this._lockIcon != null)
			{
				this._lockIcon.gameObject.SetActive(base.Item.PinLockState == EItemPinLockState.Locked);
			}
			bool flag = base.ItemContext.HasViewComponent(EItemViewComponent.ResourceInfo);
			MedKitComponent itemComponent = base.Item.GetItemComponent<MedKitComponent>();
			FoodDrinkComponent itemComponent2 = base.Item.GetItemComponent<FoodDrinkComponent>();
			DogtagComponent itemComponent3 = base.Item.GetItemComponent<DogtagComponent>();
			ResourceComponent itemComponent4 = base.Item.GetItemComponent<ResourceComponent>();
			KeyComponent itemComponent5 = base.Item.GetItemComponent<KeyComponent>();
			SideEffectComponent itemComponent6 = base.Item.GetItemComponent<SideEffectComponent>();
			RepairKit repairKit = base.Item as RepairKit;
			RepairableComponent[] array = base.Item.GetItemComponentsInChildren<RepairableComponent>(true).ToArray<RepairableComponent>();
			bool examined = this.Examined;
			ArmorComponent armorComponent;
			ArmorHolderComponent armorHolderComponent;
			bool flag2 = array.Any<RepairableComponent>() && (base.Item.TryGetItemComponent<ArmorComponent>(out armorComponent) || base.Item.TryGetItemComponent<ArmorHolderComponent>(out armorHolderComponent));
			float num = 0f;
			float num2 = 0f;
			this._isValueProxyActive = this.IsValueProxyActive();
			this.UpdateItemName();
			this.UpdateItemValue(string.Empty);
			this.SetCountValue();
			base.SetQuestItemViewPanel();
			LockableComponent itemComponent7 = base.Item.GetItemComponent<LockableComponent>();
			this._lockedIcon.gameObject.SetActive(itemComponent7 != null && itemComponent7.Locked);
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
			Weapon weapon = base.Item as Weapon;
			if (weapon != null)
			{
				Magazine currentMagazine = weapon.GetCurrentMagazine();
				bool flag3 = currentMagazine != null && currentMagazine.IsAmmoCompatible(weapon.Chambers);
				weapon.CompatibleAmmo = flag3 || currentMagazine == null;
				string text = (examined ? weapon.AmmoCaliber : "?");
				this.SetInscription(text);
				int num3 = 0;
				int num4 = 0;
				GridItemView.EItemValueFormat eitemValueFormat = GridItemView.EItemValueFormat.TwoValues;
				string text2 = "red";
				if (currentMagazine != null)
				{
					num3 = currentMagazine.Count;
					num4 = currentMagazine.MaxCount;
				}
				else if (weapon.ReloadMode == Weapon.EReloadMode.OnlyBarrel)
				{
					num3 = weapon.Chambers.Select<Slot, Item>(new Func<Slot, Item>(GridItemView.CG_Class3348.CG_Class3348.method_1)).OfType<Ammo>().Count<Ammo>();
					num4 = weapon.Chambers.Length;
				}
				if (num4 > 0)
				{
					text2 = (((float)num3 / (float)num4 < 0.15f) ? "red" : "#dadabc");
					eitemValueFormat = GridItemView.EItemValueFormat.Other;
				}
				this.SetItemValue(eitemValueFormat, examined, text2, num3, num4, null);
			}
			else if (flag2)
			{
				foreach (RepairableComponent repairableComponent in array)
				{
					num += repairableComponent.Durability;
					num2 += repairableComponent.MaxDurability;
				}
				if (num2 > Mathf.Epsilon)
				{
					this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, (num <= 0f) ? "#ff0000" : "#ffffff", Mathf.Round(num), Mathf.Round(num2), null);
				}
			}
			else if (itemComponent6 != null && itemComponent6.Value.Positive())
			{
				this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, (itemComponent6.Value / itemComponent6.MaxResource < 0.15f) ? "red" : "#009225", (int)itemComponent6.Value, itemComponent6.MaxResource, "#009225");
			}
			else
			{
				Magazine magazine = base.Item as Magazine;
				if (magazine != null)
				{
					this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, "#dadabc", magazine.Count, magazine.MaxCount, null);
				}
				else
				{
					AmmoBox ammoBox = base.Item as AmmoBox;
					if (ammoBox != null)
					{
						this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, "#dadabc", ammoBox.Count, ammoBox.MaxCount, null);
					}
					else if (itemComponent != null)
					{
						this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, "#ff5335", Mathf.RoundToInt(itemComponent.HpResource), Mathf.RoundToInt((float)itemComponent.MaxHpResource), null);
					}
					else if (itemComponent2 != null && itemComponent2.MaxResource > 1f)
					{
						this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, "#ff5335", Mathf.RoundToInt(itemComponent2.HpPercent), Mathf.RoundToInt(itemComponent2.MaxResource), null);
					}
					else if (itemComponent3 != null)
					{
						int level = itemComponent3.Level;
						string text3 = ((level > 0) ? level.ToString() : string.Empty);
						this.SetInscription(text3);
					}
					else if (itemComponent4 != null && itemComponent4.MaxResource > 0f)
					{
						this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, "#dadabc", (int)itemComponent4.Value, itemComponent4.MaxResource, null);
					}
					else if (itemComponent5 != null)
					{
						int maximumNumberOfUsage = itemComponent5.Template.MaximumNumberOfUsage;
						if (maximumNumberOfUsage > 0)
						{
							int num5 = maximumNumberOfUsage - itemComponent5.NumberOfUsages;
							this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, "#ff5335", Mathf.RoundToInt((float)num5), Mathf.RoundToInt((float)maximumNumberOfUsage), null);
						}
					}
					else if (repairKit != null)
					{
						float resource = repairKit.Resource;
						float num6 = (float)repairKit.MaxRepairResource / 2f;
						this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, (Math.Ceiling((double)resource) <= 0.0) ? "#ff0000" : "#ffffff", (resource > num6) ? Math.Floor((double)resource) : Math.Ceiling((double)resource), repairKit.MaxRepairResource, null);
					}
				}
			}
			CompoundItem compoundItem = base.Item as CompoundItem;
			bool flag4;
			if (compoundItem == null || !compoundItem.MissingVitalParts.Any<Slot>())
			{
				Weapon weapon2 = base.Item as Weapon;
				if (weapon2 == null || weapon2.CompatibleAmmo)
				{
					flag4 = this.UnusableDueToMalfunction(base.Item);
					goto IL_0734;
				}
			}
			flag4 = true;
			IL_0734:
			bool flag5 = flag4;
			if (!base.IsBeingLoadedAmmo.Value && !base.IsBeingLoadedMagazine.Value && !base.IsBeingUnloadedMagazine.Value)
			{
				if (!examined)
				{
					this.MainImage.color = new Color(0f, 0f, 0f, 0.75f);
					this.BackgroundColor = new Color32(0, 0, 0, 100);
				}
				else if (!flag5 && !this._hasResizeConflict && !this.IsConflicting)
				{
					BuffComponent buffComponent;
					if (this.TryGetBuff(out buffComponent) && buffComponent.IsActive)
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
			this.SetValueVisibility(this.CurrentItemValue.Length > 0 && flag);
			this.SetInscriptionVisibility(!this.BottomPanel.ItemInscription.text.IsNullOrEmpty());
			if (!base.IsBeingLoadedMagazine.Value && !base.IsBeingUnloadedMagazine.Value)
			{
				base.UpdateColor();
				return;
			}
		}

		// Token: 0x0600FF5D RID: 65373 RVA: 0x00225119 File Offset: 0x00223319
		public void UpdateItemName()
		{
			if (base.Item == null)
			{
				return;
			}
			this.Caption.text = this.GetItemName(base.Item.CurrentAddress);
		}

		// Token: 0x0600FF5E RID: 65374 RVA: 0x0060B62C File Offset: 0x0060982C
		public string GetItemName(ItemAddress nextAddress)
		{
			string text = string.Empty;
			if (base.Item == null)
			{
				return text;
			}
			DogtagComponent itemComponent = base.Item.GetItemComponent<DogtagComponent>();
			if (itemComponent != null && !string.IsNullOrEmpty(itemComponent.Nickname))
			{
				text = (this.Examined ? itemComponent.Nickname.SubstringIfNecessary(20) : "???");
			}
			else
			{
				text = (this.Examined ? Singleton<ItemFactory>.Instance.BriefItemName(base.Item, this.ItemShortName(nextAddress)) : "???");
			}
			return "<color=#b6c1c7> " + text + " </color>";
		}

		// Token: 0x0600FF5F RID: 65375 RVA: 0x0060B6BC File Offset: 0x006098BC
		public virtual void SetCountValue()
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

		// Token: 0x0600FF60 RID: 65376 RVA: 0x0060B72C File Offset: 0x0060992C
		public bool CanHaveMalfunctions(Item item, out Weapon weapon)
		{
			Weapon weapon2 = item as Weapon;
			if (weapon2 != null)
			{
				weapon = weapon2;
				return true;
			}
			Magazine magazine = item as Magazine;
			if (magazine != null)
			{
				weapon = magazine.GetRootItem() as Weapon;
				return weapon != null;
			}
			Ammo ammo = item as Ammo;
			if (ammo == null)
			{
				weapon = null;
				return false;
			}
			ItemAddress currentAddress = ammo.CurrentAddress;
			weapon = ((currentAddress != null) ? currentAddress.GetRootItem() : null) as Weapon;
			return weapon != null;
		}

		// Token: 0x0600FF61 RID: 65377 RVA: 0x0060B794 File Offset: 0x00609994
		public bool IsFailedToFeedMagazine(Magazine magazine, IMalfunctionController malfunctionController)
		{
			Weapon weapon = magazine.GetRootItem() as Weapon;
			return weapon != null && weapon.MalfState.State == Weapon.EMalfunctionState.Feed && malfunctionController.HasKnownMalfunction(weapon);
		}

		// Token: 0x0600FF62 RID: 65378 RVA: 0x0060B7CC File Offset: 0x006099CC
		public bool IsFailedToFeedAmmo(Ammo ammo, IMalfunctionController malfunctionController)
		{
			ItemAddress currentAddress = ammo.CurrentAddress;
			Weapon weapon = ((currentAddress != null) ? currentAddress.GetRootItem() : null) as Weapon;
			return weapon != null && weapon.MalfState.State != Weapon.EMalfunctionState.None && malfunctionController.HasKnownMalfunction(weapon);
		}

		// Token: 0x0600FF63 RID: 65379 RVA: 0x0060B80C File Offset: 0x00609A0C
		public bool UnusableDueToMalfunction(Item item)
		{
			IMalfunctionController malfunctionController = this.ItemController as IMalfunctionController;
			if (malfunctionController == null)
			{
				return false;
			}
			Weapon weapon = item as Weapon;
			if (weapon != null)
			{
				return malfunctionController.HasKnownMalfunction(weapon);
			}
			Magazine magazine = item as Magazine;
			if (magazine == null)
			{
				Ammo ammo = item as Ammo;
				return ammo != null && this.IsFailedToFeedAmmo(ammo, malfunctionController);
			}
			return this.IsFailedToFeedMagazine(magazine, malfunctionController);
		}

		// Token: 0x0600FF64 RID: 65380 RVA: 0x0060B864 File Offset: 0x00609A64
		public virtual void SetItemValue(GridItemView.EItemValueFormat format, bool display, string color, object arg1, [CanBeNull] object arg2 = null, [CanBeNull] string color2 = null)
		{
			if (base.Item is Weapon && arg2 != null && (int)arg2 == 0)
			{
				this.UpdateItemValue(string.Empty);
				return;
			}
			if (!display)
			{
				arg1 = "?";
				arg2 = "?";
			}
			else
			{
				Player.PlayerInventoryController playerInventoryController = this.ItemController as Player.PlayerInventoryController;
				if (playerInventoryController != null)
				{
					Magazine currentMagazine = base.Item.GetCurrentMagazine();
					if (currentMagazine != null && !base.Item.UnlimitedCount)
					{
						Profile profile = playerInventoryController.Profile;
						int num = Mathf.Max(new int[]
						{
							profile.MagDrillsMastering,
							profile.CheckedMagazineSkillLevel(currentMagazine.Id),
							currentMagazine.CheckOverride
						});
						this.UpdateItemValue(currentMagazine.GetAmmoCountByLevel((int)arg1, (int)arg2, num, color, playerInventoryController.CheckedMagazine(currentMagazine), playerInventoryController.IsItemEquipped(base.Item), this.ValueFormat));
						return;
					}
				}
			}
			switch (format)
			{
			case GridItemView.EItemValueFormat.OneValue:
				this.UpdateItemValue(string.Format("<color={0}>{1}</color>", color, arg1));
				return;
			case GridItemView.EItemValueFormat.TwoValues:
				this.UpdateItemValue(string.Format("<color={0}>{1}</color><color={2}>/{3}</color>", new object[]
				{
					color,
					arg1,
					color2 ?? color,
					arg2
				}));
				return;
			case GridItemView.EItemValueFormat.Other:
				this.UpdateItemValue(string.Format(this.ValueFormat, arg1, arg2, color));
				return;
			default:
				throw new ArgumentOutOfRangeException("format", format, null);
			}
		}

		// Token: 0x0600FF65 RID: 65381 RVA: 0x00225140 File Offset: 0x00223340
		public void UpdateItemValue(string newValue)
		{
			this.CurrentItemValue = newValue;
		}

		// Token: 0x0600FF66 RID: 65382 RVA: 0x0060B9CC File Offset: 0x00609BCC
		public void ValueProxyPointerEnterHandler()
		{
			if (!this._isValueProxyActive)
			{
				return;
			}
			MultiLineInfo multiLineInfo = new MultiLineInfo(base.Item as CompoundItem, false);
			ItemUiContext.Instance.Tooltip.Close();
			ItemUiContext.Instance.MultiLineTooltip.Show(multiLineInfo);
		}

		// Token: 0x0600FF67 RID: 65383 RVA: 0x00225149 File Offset: 0x00223349
		public void ValueProxyPointerExitHandler()
		{
			if (!this._isValueProxyActive)
			{
				return;
			}
			ItemUiContext.Instance.MultiLineTooltip.Close();
		}

		// Token: 0x0600FF68 RID: 65384 RVA: 0x0060BA14 File Offset: 0x00609C14
		public bool IsValueProxyActive()
		{
			ArmorHolderComponent armorHolderComponent;
			return this.Examined && base.Item.TryGetItemComponent<ArmorHolderComponent>(out armorHolderComponent) && armorHolderComponent.ArmorPlates.Any<ArmorPlate>();
		}

		// Token: 0x0600FF69 RID: 65385 RVA: 0x00225163 File Offset: 0x00223363
		public override void UpdateInfoVisibility(bool isVisible)
		{
			base.UpdateInfoVisibility(isVisible);
			this._infoPanel.gameObject.SetActive(isVisible);
		}

		// Token: 0x0600FF6A RID: 65386 RVA: 0x0022517D File Offset: 0x0022337D
		public virtual void SetItemBinding(EBoundItem? slotName)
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

		// Token: 0x0600FF6B RID: 65387 RVA: 0x002251B5 File Offset: 0x002233B5
		public override void ValidateWishlistView()
		{
			if (this._wishlistView != null)
			{
				this._wishlistView.Show(this._wishlistManager, base.Item.TemplateId, this.Examined);
			}
		}

		// Token: 0x0600FF6C RID: 65388 RVA: 0x0060BA48 File Offset: 0x00609C48
		public void AddCustomObjectToInfoPanel(RectTransform customObject, Vector2 anchoredPosition)
		{
			GridItemView.CG_AddCustomObjectToInfoPanel cg_AddCustomObjectToInfoPanel = new GridItemView.CG_AddCustomObjectToInfoPanel();
			cg_AddCustomObjectToInfoPanel.customObject = customObject;
			cg_AddCustomObjectToInfoPanel.customObject.SetParent(this._infoPanel, false);
			cg_AddCustomObjectToInfoPanel.customObject.anchoredPosition = anchoredPosition;
			this.CompositeDisposable.AddDisposable(new Action(cg_AddCustomObjectToInfoPanel.method_0));
		}

		// Token: 0x0600FF6D RID: 65389 RVA: 0x0060BA98 File Offset: 0x00609C98
		public override void Kill()
		{
			this.HideAcceptHighlight();
			if (this.ItemUiContext != null)
			{
				if (this.ItemUiContext.Tooltip != null)
				{
					this.ItemUiContext.Tooltip.Close();
				}
				if (this.ItemUiContext.MultiLineTooltip != null)
				{
					this.ItemUiContext.MultiLineTooltip.Close();
				}
			}
			this._selectableContext = null;
			base.Kill();
		}

		// Token: 0x0400C3D7 RID: 50135
		private const float MIN_ALLOWED_TAG_SIZE = 40f;

		// Token: 0x0400C3D8 RID: 50136
		private const float TAG_TEXT_SIDE_MARGIN = 12f;

		// Token: 0x0400C3D9 RID: 50137
		private static Color ACCEPT_COLOR = Color.green;

		// Token: 0x0400C3DA RID: 50138
		private static Color MERGE_COLOR = Color.yellow;

		// Token: 0x0400C3DB RID: 50139
		protected const int OVERLAP_LENGTH = 6;

		// Token: 0x0400C3DC RID: 50140
		[SerializeField]
		public Image _unsearchedBackground;

		// Token: 0x0400C3DD RID: 50141
		[SerializeField]
		public Image _secureIcon;

		// Token: 0x0400C3DE RID: 50142
		[SerializeField]
		public Image _lockedIcon;

		// Token: 0x0400C3DF RID: 50143
		[SerializeField]
		public Image _togglableIcon;

		// Token: 0x0400C3E0 RID: 50144
		[SerializeField]
		public Image _tagColor;

		// Token: 0x0400C3E1 RID: 50145
		[SerializeField]
		public Image _missingLayout;

		// Token: 0x0400C3E2 RID: 50146
		[SerializeField]
		public TextMeshProUGUI Caption;

		// Token: 0x0400C3E3 RID: 50147
		[SerializeField]
		public TextMeshProUGUI TagName;

		// Token: 0x0400C3E4 RID: 50148
		[SerializeField]
		public BindPanel _bindPanel;

		// Token: 0x0400C3E5 RID: 50149
		[SerializeField]
		public RectTransform _infoPanel;

		// Token: 0x0400C3E6 RID: 50150
		[SerializeField]
		public GameObject _resizeRectPanelTemplate;

		// Token: 0x0400C3E7 RID: 50151
		[SerializeField]
		public WishlistGridView _wishlistView;

		// Token: 0x0400C3E8 RID: 50152
		[SerializeField]
		public GameObject _pinBackground;

		// Token: 0x0400C3E9 RID: 50153
		[SerializeField]
		public GameObject _lockIcon;

		// Token: 0x0400C3EA RID: 50154
		public const float TOOLTIP_DELAY = 0.6f;

		// Token: 0x0400C3EB RID: 50155
		private RectTransform _resizeRectPanel;

		// Token: 0x0400C3EC RID: 50156
		private FilterPanel _filterPanel;

		// Token: 0x0400C3ED RID: 50157
		private InsuranceCompany _insurance;

		// Token: 0x0400C3EE RID: 50158
		private bool _hasResizeConflict;

		// Token: 0x0400C3EF RID: 50159
		private bool _inRaid;

		// Token: 0x0400C3F0 RID: 50160
		private bool _isValueProxyActive;

		// Token: 0x0400C3F1 RID: 50161
		private SelectableItemContext _selectableContext;

		// Token: 0x0400C3F2 RID: 50162
		private WishlistManager _wishlistManager;

		// Token: 0x0400C3F3 RID: 50163
		private string _currentItemValue = string.Empty;

		// Token: 0x0200374C RID: 14156
		public enum EItemValueFormat
		{
			// Token: 0x0401209B RID: 73883
			OneValue,
			// Token: 0x0401209C RID: 73884
			TwoValues,
			// Token: 0x0401209D RID: 73885
			Other
		}

		// Token: 0x0200374D RID: 14157
		[CompilerGenerated]
		[Serializable]
		public class CG_Class3348
		{
			// Token: 0x0601549D RID: 87197 RVA: 0x0025F91A File Offset: 0x0025DB1A
			public int method_0(BuffComponent subBuff)
			{
				if (subBuff.Rarity != EBuffRarity.Rare)
				{
					return 1;
				}
				return -1;
			}

			// Token: 0x0601549E RID: 87198 RVA: 0x0025F928 File Offset: 0x0025DB28
			public Item method_1(Slot x)
			{
				return x.ContainedItem;
			}

			// Token: 0x0401209E RID: 73886
			public static readonly GridItemView.CG_Class3348 CG_Class3348 = new GridItemView.CG_Class3348();

			// Token: 0x0401209F RID: 73887
			public static Func<BuffComponent, int> func_0;

			// Token: 0x040120A0 RID: 73888
			public static Func<Slot, Item> func_1;
		}

		// Token: 0x0200374E RID: 14158
		[CompilerGenerated]
		public class CG_AddCustomObjectToInfoPanel
		{
			// Token: 0x060154A0 RID: 87200 RVA: 0x0025F938 File Offset: 0x0025DB38
			public void method_0()
			{
				global::UnityEngine.Object.Destroy(this.customObject.gameObject);
			}

			// Token: 0x040120A1 RID: 73889
			public RectTransform customObject;
		}

		// Token: 0x0200374F RID: 14159
		[CompilerGenerated]
		public class CG_NewGridItemView
		{
			// Token: 0x060154A2 RID: 87202 RVA: 0x007106EC File Offset: 0x0070E8EC
			public void method_0()
			{
				this.gridItemView_0.HoverTrigger.OnHoverStart -= this.gridItemView_0.OnHoverStart;
				this.gridItemView_0.HoverTrigger.OnHoverEnd -= this.gridItemView_0.OnHoverEnd;
			}

			// Token: 0x060154A3 RID: 87203 RVA: 0x0025F952 File Offset: 0x0025DB52
			public void method_1()
			{
				this.gridItemView_0.ItemContext.OnInventoryError -= this.gridItemView_0.InventoryErrorHandler;
			}

			// Token: 0x060154A4 RID: 87204 RVA: 0x0025F975 File Offset: 0x0025DB75
			public void method_2()
			{
				this.weapon.MalfState.OnStateChanged -= this.gridItemView_0.UpdateInfo;
			}

			// Token: 0x060154A5 RID: 87205 RVA: 0x0025F999 File Offset: 0x0025DB99
			public void method_3()
			{
				this.gridItemView_0.ItemOwner.UnregisterView(this.gridItemView_0);
			}

			// Token: 0x060154A6 RID: 87206 RVA: 0x0025F9B1 File Offset: 0x0025DBB1
			public void method_4()
			{
				this.gridItemView_0.ItemController.UnregisterView(this.gridItemView_0);
			}

			// Token: 0x060154A7 RID: 87207 RVA: 0x0025F9C9 File Offset: 0x0025DBC9
			public void method_5()
			{
				this.gridItemView_0.ItemController.ExamineEvent -= this.gridItemView_0.OnExamine;
			}

			// Token: 0x060154A8 RID: 87208 RVA: 0x0025F9EC File Offset: 0x0025DBEC
			public void method_6()
			{
				this.selectableContext.OnSelected -= this.gridItemView_0.ChangeSelectedStatus;
			}

			// Token: 0x060154A9 RID: 87209 RVA: 0x0025FA0B File Offset: 0x0025DC0B
			public void method_7()
			{
				this.filterPanel.CurrentFilterChanged -= this.gridItemView_0.FilterChangedHandler;
			}

			// Token: 0x040120A2 RID: 73890
			public GridItemView gridItemView_0;

			// Token: 0x040120A3 RID: 73891
			public Weapon weapon;

			// Token: 0x040120A4 RID: 73892
			public SelectableItemContext selectableContext;

			// Token: 0x040120A5 RID: 73893
			public FilterPanel filterPanel;
		}
	}
}

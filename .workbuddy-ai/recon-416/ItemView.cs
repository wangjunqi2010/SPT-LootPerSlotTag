using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Diz.Binding;
using Diz.LanguageExtensions;
using EFT.AssetsManager;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.Settings;
using EFT.Settings.Game;
using JetBrains.Annotations;
using JsonType;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002007 RID: 8199
	public abstract class ItemView : AssetPoolObject, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler, IPointerDownHandler, IUIView, IDisposable
	{
		// Token: 0x17002A5A RID: 10842
		// (get) Token: 0x0600FF7A RID: 65402 RVA: 0x00225276 File Offset: 0x00223476
		public QuestItemViewPanel QuestsItemViewPanel
		{
			get
			{
				return this.BottomPanel.QuestsItemViewPanel;
			}
		}

		// Token: 0x17002A5B RID: 10843
		// (get) Token: 0x0600FF7B RID: 65403 RVA: 0x00225283 File Offset: 0x00223483
		public GameObject InsuredIcon
		{
			get
			{
				return this.BottomPanel.InsuredIcon;
			}
		}

		// Token: 0x17002A5C RID: 10844
		// (get) Token: 0x0600FF7C RID: 65404 RVA: 0x00225290 File Offset: 0x00223490
		public Image RepairBuffIcon
		{
			get
			{
				return this.BottomPanel.RepairBuffIcon;
			}
		}

		// Token: 0x17002A5D RID: 10845
		// (get) Token: 0x0600FF7D RID: 65405 RVA: 0x0022529D File Offset: 0x0022349D
		public HoverTrigger HoverTrigger
		{
			get
			{
				return this.BottomPanel.HoverTrigger;
			}
		}

		// Token: 0x17002A5E RID: 10846
		// (get) Token: 0x0600FF7E RID: 65406 RVA: 0x002252AA File Offset: 0x002234AA
		public BindableState<bool> IsBeingDragged { get; } = new BindableState<bool>();

		// Token: 0x17002A5F RID: 10847
		// (get) Token: 0x0600FF7F RID: 65407 RVA: 0x002252B2 File Offset: 0x002234B2
		public BindableState<bool> IsBeingRemoved { get; } = new BindableState<bool>();

		// Token: 0x17002A60 RID: 10848
		// (get) Token: 0x0600FF80 RID: 65408 RVA: 0x002252BA File Offset: 0x002234BA
		public BindableState<bool> IsBeingAdded { get; } = new BindableState<bool>();

		// Token: 0x17002A61 RID: 10849
		// (get) Token: 0x0600FF81 RID: 65409 RVA: 0x002252C2 File Offset: 0x002234C2
		public BindableState<bool> IsBeingDrained { get; } = new BindableState<bool>();

		// Token: 0x17002A62 RID: 10850
		// (get) Token: 0x0600FF82 RID: 65410 RVA: 0x002252CA File Offset: 0x002234CA
		public BindableState<bool> IsFilteredOut { get; } = new BindableState<bool>();

		// Token: 0x17002A63 RID: 10851
		// (get) Token: 0x0600FF83 RID: 65411 RVA: 0x002252D2 File Offset: 0x002234D2
		public BindableState<bool> IsDisabledDrag { get; } = new BindableState<bool>();

		// Token: 0x17002A64 RID: 10852
		// (get) Token: 0x0600FF84 RID: 65412 RVA: 0x002252DA File Offset: 0x002234DA
		public BindableState<bool> IsBeingSearched { get; } = new BindableState<bool>();

		// Token: 0x17002A65 RID: 10853
		// (get) Token: 0x0600FF85 RID: 65413 RVA: 0x002252E2 File Offset: 0x002234E2
		public BindableState<bool> IsBeingExamined { get; } = new BindableState<bool>();

		// Token: 0x17002A66 RID: 10854
		// (get) Token: 0x0600FF86 RID: 65414 RVA: 0x002252EA File Offset: 0x002234EA
		public BindableState<bool> IsBeingLoadedMagazine { get; } = new BindableState<bool>();

		// Token: 0x17002A67 RID: 10855
		// (get) Token: 0x0600FF87 RID: 65415 RVA: 0x002252F2 File Offset: 0x002234F2
		public BindableState<bool> IsBeingUnloadedMagazine { get; } = new BindableState<bool>();

		// Token: 0x17002A68 RID: 10856
		// (get) Token: 0x0600FF88 RID: 65416 RVA: 0x002252FA File Offset: 0x002234FA
		public BindableState<bool> IsBeingLoadedAmmo { get; } = new BindableState<bool>();

		// Token: 0x17002A69 RID: 10857
		// (get) Token: 0x0600FF89 RID: 65417 RVA: 0x00225302 File Offset: 0x00223502
		public BindableState<Error> RemoveError { get; } = new BindableState<Error>();

		// Token: 0x17002A6A RID: 10858
		// (get) Token: 0x0600FF8A RID: 65418 RVA: 0x0022530A File Offset: 0x0022350A
		public virtual bool PropagateClicks
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002A6B RID: 10859
		// (get) Token: 0x0600FF8B RID: 65419 RVA: 0x0022530D File Offset: 0x0022350D
		GameObject IUIView.GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x17002A6C RID: 10860
		// (get) Token: 0x0600FF8C RID: 65420 RVA: 0x00225315 File Offset: 0x00223515
		Transform IUIView.Transform
		{
			get
			{
				return base.transform;
			}
		}

		// Token: 0x17002A6D RID: 10861
		// (get) Token: 0x0600FF8D RID: 65421 RVA: 0x0022531D File Offset: 0x0022351D
		// (set) Token: 0x0600FF8E RID: 65422 RVA: 0x00225325 File Offset: 0x00223525
		public ItemContext ItemContext { get; set; }

		// Token: 0x17002A6E RID: 10862
		// (get) Token: 0x0600FF8F RID: 65423 RVA: 0x0022532E File Offset: 0x0022352E
		public bool BeingDragged
		{
			get
			{
				return this.IsBeingDragged.Value;
			}
		}

		// Token: 0x17002A6F RID: 10863
		// (set) Token: 0x0600FF90 RID: 65424 RVA: 0x0022533B File Offset: 0x0022353B
		public Color BorderColor
		{
			set
			{
				if (this._border == null)
				{
					return;
				}
				if (this._defaultBorderColor == null)
				{
					this._defaultBorderColor = new Color?(this._border.color);
				}
				this._border.color = value;
			}
		}

		// Token: 0x17002A70 RID: 10864
		// (get) Token: 0x0600FF91 RID: 65425 RVA: 0x0022537B File Offset: 0x0022357B
		// (set) Token: 0x0600FF92 RID: 65426 RVA: 0x00225383 File Offset: 0x00223583
		public Vector2? IconScale
		{
			get
			{
				return this._iconScale;
			}
			set
			{
				this._iconScale = value;
				this.UpdateScale();
			}
		}

		// Token: 0x17002A71 RID: 10865
		// (get) Token: 0x0600FF93 RID: 65427 RVA: 0x00225392 File Offset: 0x00223592
		// (set) Token: 0x0600FF94 RID: 65428 RVA: 0x0022539A File Offset: 0x0022359A
		public Item Item { get; set; }

		// Token: 0x17002A72 RID: 10866
		// (get) Token: 0x0600FF95 RID: 65429 RVA: 0x002253A3 File Offset: 0x002235A3
		// (set) Token: 0x0600FF96 RID: 65430 RVA: 0x002253AB File Offset: 0x002235AB
		public bool IsSearched
		{
			get
			{
				return this._isSearched;
			}
			set
			{
				this._isSearched = value;
				this.ItemContext.Searched = this._isSearched;
			}
		}

		// Token: 0x17002A73 RID: 10867
		// (get) Token: 0x0600FF97 RID: 65431
		public abstract bool IsInteractable { get; }

		// Token: 0x17002A74 RID: 10868
		// (get) Token: 0x0600FF98 RID: 65432 RVA: 0x002253C5 File Offset: 0x002235C5
		// (set) Token: 0x0600FF99 RID: 65433 RVA: 0x0060BCD8 File Offset: 0x00609ED8
		public virtual ItemRotation ItemRotation
		{
			get
			{
				return this._itemRotation;
			}
			set
			{
				this._itemRotation = value;
				this.MainImage.transform.rotation = ((value == ItemRotation.Horizontal) ? ItemViewFactory.HorizontalRotation : ItemViewFactory.VerticalRotation);
				if (this.RectTransform.anchorMin == this.RectTransform.anchorMax)
				{
					this.RectTransform.sizeDelta = ItemViewFactory.GetCellPixelSize(this.Item.CalculateRotatedSize(this._itemRotation));
				}
			}
		}

		// Token: 0x17002A75 RID: 10869
		// (get) Token: 0x0600FF9A RID: 65434 RVA: 0x002253CD File Offset: 0x002235CD
		public RectTransform RectTransform
		{
			get
			{
				if (this._rectTransform == null)
				{
					this._rectTransform = (RectTransform)base.transform;
				}
				return this._rectTransform;
			}
		}

		// Token: 0x17002A76 RID: 10870
		// (get) Token: 0x0600FF9B RID: 65435 RVA: 0x0060BD50 File Offset: 0x00609F50
		public virtual IBindable<float> Transparency
		{
			get
			{
				ItemView.CG_get_Transparency cg_get_Transparency = new ItemView.CG_get_Transparency();
				cg_get_Transparency.minAlpha = 0.6f;
				cg_get_Transparency.maxAlpha = 1f;
				if (this.Item is ArmorPlate)
				{
					cg_get_Transparency.minAlpha = 1f;
				}
				return Binding.Combine<bool, Error, float>(this.IsDisabledDrag, this.RemoveError, new Func<bool, Error, float>(cg_get_Transparency.method_0));
			}
		}

		// Token: 0x17002A77 RID: 10871
		// (get) Token: 0x0600FF9C RID: 65436 RVA: 0x002253F4 File Offset: 0x002235F4
		public virtual bool Examined
		{
			get
			{
				return this.ItemController == null || this.ItemController.Examined(this.Item);
			}
		}

		// Token: 0x17002A78 RID: 10872
		// (get) Token: 0x0600FF9D RID: 65437 RVA: 0x00225411 File Offset: 0x00223611
		// (set) Token: 0x0600FF9E RID: 65438 RVA: 0x00225419 File Offset: 0x00223619
		[CanBeNull]
		public DraggedItemView DraggedItemView { get; set; }

		// Token: 0x17002A79 RID: 10873
		// (get) Token: 0x0600FF9F RID: 65439 RVA: 0x00225422 File Offset: 0x00223622
		public ContextInteractions<EItemInfoButton> NewContextInteractions
		{
			get
			{
				return this.ItemUiContext.GetItemContextInteractions(this.ItemContext, null);
			}
		}

		// Token: 0x0600FFA0 RID: 65440 RVA: 0x0060BDB0 File Offset: 0x00609FB0
		public void NewItemView(Item item, ItemContext sourceItemContext, ItemRotation rotation, ItemController itemController, IContainerView container, IItemOwner itemOwner, [CanBeNull] ItemUiContext itemUiContext)
		{
			ItemView.CG_NewItemView cg_NewItemView = new ItemView.CG_NewItemView();
			cg_NewItemView.itemView_0 = this;
			this.ItemController = itemController;
			this.ItemOwner = itemOwner;
			this.ItemUiContext = itemUiContext;
			this.Item = item;
			this.Container = container;
			this.ItemContext = this.CreateNewItemContext(sourceItemContext);
			this.RectTransform.anchorMin = new Vector2(0.5f, 0.5f);
			this.RectTransform.anchorMax = new Vector2(0.5f, 0.5f);
			this.IsKilled = false;
			this.ItemRotation = rotation;
			this.IsBeingExamined.Value = false;
			this.IsBeingLoadedMagazine.Value = false;
			this.IsBeingUnloadedMagazine.Value = false;
			this.IsBeingLoadedAmmo.Value = false;
			this.IsBeingSearched.Value = false;
			this.IsBeingDragged.Value = false;
			this.IsBeingDrained.Value = false;
			this.IsFilteredOut.Value = false;
			this.IsBeingRemoved.Value = false;
			this.IsBeingAdded.Value = false;
			this.HighlightedGlobally = false;
			this.Highlighted = false;
			this.IconScale = null;
			this.ItemContext.OnUpdate += this.UpdateInfo;
			this.ItemContext.OnDragStateChange += this.DragStateHandler;
			this.ItemContext.OnCheckAccept += this.CheckAcceptHandler;
			this.CompositeDisposable.AddDisposable(new Action(cg_NewItemView.method_0));
			this.InfoVisibility = Binding.Combine<bool, bool, bool>(this.IsBeingDragged, this.IsBeingRemoved, new Func<bool, bool, bool>(ItemView.CG_Class3352.CG_Class3352.method_0));
			this.Blinking = Binding.Combine<bool, bool, bool, bool, bool>(this.IsBeingAdded, this.IsBeingRemoved, this.IsBeingExamined, this.IsBeingLoadedAmmo, new Func<bool, bool, bool, bool, bool>(ItemView.CG_Class3352.CG_Class3352.method_1));
			this.InitInteractiveBinding();
			this.CompositeDisposable.BindState<bool>(this.IsBeingDragged, new Action<bool>(this.Animator.SetDragState));
			this.CompositeDisposable.BindState<bool>(this.IsBeingDrained, new Action<bool>(cg_NewItemView.method_1));
			this.CompositeDisposable.BindState<bool>(this.IsBeingSearched, new Action<bool>(this.Animator.SetSearchedState));
			this.CompositeDisposable.BindState<bool>(this.IsBeingExamined, new Action<bool>(this.OnBeingExaminedChanged));
			this.CompositeDisposable.BindState<bool>(this.InfoVisibility, new Action<bool>(this.UpdateInfoVisibility));
			this.CompositeDisposable.BindState<float>(this.Transparency, new Action<float>(cg_NewItemView.method_2));
			this.CompositeDisposable.BindState<bool>(this.IsInteractive, new Action<bool>(cg_NewItemView.method_3));
			this.CompositeDisposable.BindState<bool>(this.Blinking, new Action<bool>(this.Animator.SetBlinkingState));
			this.CompositeDisposable.BindState<bool>(this.IsFilteredOut, new Action<bool>(this.IsFilteredOutHandler));
			if (this._favoriteImage != null)
			{
				this._favoriteImage.gameObject.SetActive(false);
			}
			if (this._unFavoriteImage != null)
			{
				this._unFavoriteImage.gameObject.SetActive(false);
			}
			ItemContext itemContext = this.ItemContext;
			cg_NewItemView.favoriteContext = itemContext as IFavoriteContextComponent;
			if (cg_NewItemView.favoriteContext != null)
			{
				this.CompositeDisposable.SubscribeEvent<Item>(cg_NewItemView.favoriteContext.FavoriteItems.OnFavoriteItemsChanged, new Action<Item>(cg_NewItemView.method_4));
				this.ChangeFavoriteStatus(this.Item, cg_NewItemView.favoriteContext);
			}
			this.ItemUiContext == null;
		}

		// Token: 0x0600FFA1 RID: 65441 RVA: 0x00225436 File Offset: 0x00223636
		public void IsFilteredOutHandler(bool filterState)
		{
			if (this.BottomPanel.AlphaFakeObject != null)
			{
				this.BottomPanel.AlphaFakeObject.SetActive(filterState);
			}
		}

		// Token: 0x0600FFA2 RID: 65442 RVA: 0x0060C168 File Offset: 0x0060A368
		public void ChangeFavoriteStatus(Item item, IFavoriteContextComponent favoriteComponent)
		{
			if (this._favoriteImage == null || this._unFavoriteImage == null || favoriteComponent == null)
			{
				return;
			}
			if (this.Item != item)
			{
				return;
			}
			bool flag;
			if (!favoriteComponent.ShouldSetFavoriteIcon(item, out flag))
			{
				return;
			}
			this._favoriteImage.gameObject.SetActive(flag);
			this._unFavoriteImage.gameObject.SetActive(!flag);
		}

		// Token: 0x0600FFA3 RID: 65443 RVA: 0x0060C1D0 File Offset: 0x0060A3D0
		public bool CanInteract(DragItemContext dragItemContext)
		{
			ItemView.CG_CanInteract cg_CanInteract = new ItemView.CG_CanInteract();
			Item item = this.Item;
			Item item2 = dragItemContext.Item;
			cg_CanInteract.repairKit = item2 as RepairKit;
			if (cg_CanInteract.repairKit == null)
			{
				return false;
			}
			if (!item.GetItemComponentsInChildren<RepairableComponent>(true).Any<RepairableComponent>(new Func<RepairableComponent, bool>(cg_CanInteract.method_0)))
			{
				return false;
			}
			SlotItemAddress slotItemAddress = item.CurrentAddress as SlotItemAddress;
			if (slotItemAddress != null)
			{
				ArmorSlot armorSlot = slotItemAddress.Slot as ArmorSlot;
				if (armorSlot != null && armorSlot.Locked)
				{
					return false;
				}
			}
			RepairItemContext repairItemContext = new RepairItemContext(this.ItemContext.CreateChild(item), cg_CanInteract.repairKit);
			return this.ItemUiContext.GetItemContextInteractions(repairItemContext, null).IsInteractionAvailable(EItemInfoButton.Repair).Succeed;
		}

		// Token: 0x0600FFA4 RID: 65444 RVA: 0x0022545C File Offset: 0x0022365C
		public void DragStateHandler(bool isBeingDragged)
		{
			this.IsBeingDragged.Value = isBeingDragged;
			if (!isBeingDragged)
			{
				this.Container.DragCancelled();
			}
		}

		// Token: 0x0600FFA5 RID: 65445 RVA: 0x00225478 File Offset: 0x00223678
		public virtual void CheckAcceptHandler(DragItemContext dragItemContext)
		{
			if (this.Container == null || this.Container.Equals(null))
			{
				this.Container = null;
				this.CompositeDisposable.Dispose();
			}
		}

		// Token: 0x0600FFA6 RID: 65446 RVA: 0x002254A2 File Offset: 0x002236A2
		public virtual ItemContext CreateNewItemContext(ItemContext sourceContext)
		{
			return sourceContext.CreateChild(this.Item);
		}

		// Token: 0x0600FFA7 RID: 65447 RVA: 0x0060C284 File Offset: 0x0060A484
		public virtual void InitInteractiveBinding()
		{
			this.IsInteractive = Binding.Combine<bool, bool, bool, bool, bool, bool, bool, bool>(this.IsFilteredOut, this.IsBeingDragged, this.IsBeingAdded, this.IsBeingDrained, this.IsBeingRemoved, this.IsBeingSearched, this.IsBeingLoadedAmmo, new Func<bool, bool, bool, bool, bool, bool, bool, bool>(ItemView.CG_Class3352.CG_Class3352.method_2));
		}

		// Token: 0x0600FFA8 RID: 65448 RVA: 0x002254B0 File Offset: 0x002236B0
		public void Rotate()
		{
			this.ItemRotation = (this._itemRotation + 1) % (ItemRotation)2;
		}

		// Token: 0x0600FFA9 RID: 65449 RVA: 0x002254C2 File Offset: 0x002236C2
		public virtual void OnBeingExaminedChanged(bool isBeingExamined)
		{
		}

		// Token: 0x0600FFAA RID: 65450 RVA: 0x0060C2E8 File Offset: 0x0060A4E8
		public virtual void UpdateRemoveError(bool ignoreMalfunctions = true)
		{
			if (this.Item.CurrentAddress == null)
			{
				this.RemoveError.Value = null;
				return;
			}
			if (this.ItemContext.Error != null)
			{
				this.RemoveError.Value = this.ItemContext.Error;
				return;
			}
			Error error = ItemManipulator.Remove(this.Item, this.ItemController, true).Error;
			ItemManipulator.MalfunctionError malfunctionError = error as ItemManipulator.MalfunctionError;
			if (malfunctionError != null)
			{
				if (!ignoreMalfunctions)
				{
					IMalfunctionController malfunctionController = this.ItemController as IMalfunctionController;
					if (malfunctionController != null && !malfunctionController.HasKnownMalfunction(malfunctionError.Weapon))
					{
						malfunctionController.ExamineMalfunction(malfunctionError.Weapon, false);
						goto IL_0094;
					}
				}
				error = null;
			}
			IL_0094:
			this.RemoveError.Value = error;
		}

		// Token: 0x0600FFAB RID: 65451 RVA: 0x002254C4 File Offset: 0x002236C4
		public virtual void UpdateInfoVisibility(bool isVisible)
		{
			if (this._border != null)
			{
				this._border.gameObject.SetActive(isVisible);
			}
			this.ColorPanel.gameObject.SetActive(isVisible);
		}

		// Token: 0x0600FFAC RID: 65452 RVA: 0x002254F6 File Offset: 0x002236F6
		public void Init()
		{
			this.UpdateStaticInfo();
			this.UpdateInfo();
			this.UpdateDogtagInfo();
			this.UpdateCompoundItemInfo();
			this.SetQuestItemViewPanel();
			this.RegisterItemView();
			base.gameObject.SetActive(true);
		}

		// Token: 0x0600FFAD RID: 65453 RVA: 0x0060C398 File Offset: 0x0060A598
		public virtual void RegisterItemView()
		{
			if (!(this.ItemUiContext == null))
			{
				if (this.ItemContext.ViewType != EItemViewType.Empty)
				{
					this.ItemUiContext.RegisterView(this.ItemContext);
					this.CompositeDisposable.AddDisposable(new Action(this.CG_RegisterItemView));
					return;
				}
			}
		}

		// Token: 0x0600FFAE RID: 65454 RVA: 0x0060C3EC File Offset: 0x0060A5EC
		public virtual void RefreshIcon()
		{
			if (this._iconSubscription != null)
			{
				this._iconSubscription();
				this._iconSubscription = null;
			}
			this._itemIcon = ItemViewFactory.LoadItemIcon(this.Item, 1, false);
			this._iconSubscription = this._itemIcon.Changed.Bind(new Action(this.IconChangedHandler));
		}

		// Token: 0x0600FFAF RID: 65455 RVA: 0x0060C448 File Offset: 0x0060A648
		public virtual void UpdateStaticInfo()
		{
			this.RefreshIcon();
			this.BackgroundColor = this.Item.BackgroundColor.ToColor();
			this.BackgroundColor.a = 0.3019608f;
			this.UpdateColor();
			this.OriginalBackgroundColor = this.BackgroundColor;
			this.Animator.Init(this.OriginalBackgroundColor);
		}

		// Token: 0x0600FFB0 RID: 65456 RVA: 0x0060C4A4 File Offset: 0x0060A6A4
		public void SetQuestItemViewPanel()
		{
			if (this.QuestsItemViewPanel == null)
			{
				return;
			}
			InventoryController inventoryController = this.ItemController as InventoryController;
			if (inventoryController != null)
			{
				Profile profile = inventoryController.Profile as Profile;
				if (profile != null)
				{
					if (this.ItemContext.HasViewComponent(EItemViewComponent.QuestItem))
					{
						this.QuestsItemViewPanel.Show(profile, this.Item, (this.ItemUiContext != null) ? this.ItemUiContext.Tooltip : null);
						return;
					}
					this.QuestsItemViewPanel.HideGameObject();
					return;
				}
			}
			this.QuestsItemViewPanel.HideGameObject();
		}

		// Token: 0x0600FFB1 RID: 65457 RVA: 0x0060C534 File Offset: 0x0060A734
		public void IconChangedHandler()
		{
			if (!(base.gameObject == null) && !(this._iconLoader == null))
			{
				this._iconLoader.SetActive(this._itemIcon.Sprite == null);
				this.MainImage.gameObject.SetActive(this._itemIcon.Sprite != null && this.IsSearched);
				this.MainImage.sprite = this._itemIcon.Sprite;
				this.MainImage.SetNativeSize();
				LayoutRebuilder.ForceRebuildLayoutImmediate(this._rectTransform);
				this.UpdateScale();
				return;
			}
		}

		// Token: 0x0600FFB2 RID: 65458 RVA: 0x00225528 File Offset: 0x00223728
		public virtual void UpdateInfo()
		{
		}

		// Token: 0x0600FFB3 RID: 65459 RVA: 0x0022552A File Offset: 0x0022372A
		public void UpdateDogtagInfo()
		{
			if (this.ItemController == null)
			{
				return;
			}
			this.IsTeammateDogtag = !this.ItemController.CanMoveDogtag(this.Item);
			this.IsDisabledDrag.Value = this.IsTeammateDogtag;
		}

		// Token: 0x0600FFB4 RID: 65460 RVA: 0x00225560 File Offset: 0x00223760
		public void UpdateCompoundItemInfo()
		{
			if (this.ItemController == null)
			{
				return;
			}
			this.IsDisabledDrag.Value = !this.ItemController.CanMoveCompoundItem(this.Item);
		}

		// Token: 0x0600FFB5 RID: 65461 RVA: 0x0022558A File Offset: 0x0022378A
		public virtual void OnPointerDown(PointerEventData eventData)
		{
			if (!this.CanDrag(eventData))
			{
				return;
			}
			this.UpdateRemoveError(false);
		}

		// Token: 0x0600FFB6 RID: 65462 RVA: 0x0060C5DC File Offset: 0x0060A7DC
		public virtual void OnBeginDrag([NotNull] PointerEventData eventData)
		{
			if (!this.CanDrag(eventData))
			{
				return;
			}
			Singleton<GUISounds>.Instance.PlayItemSound(this.Item.ItemSound, EInventorySoundType.pickup, false);
			this.IsBeingDragged.Value = true;
			this.DraggedItemView = DraggedItemView.Create(this.ItemContext, this.ItemRotation, this.Examined ? Color.white : new Color(0f, 0f, 0f, 0.85f), this.ItemUiContext);
			((RectTransform)this.DraggedItemView.transform).position = base.transform.position;
			this.Container.DragStarted();
		}

		// Token: 0x0600FFB7 RID: 65463 RVA: 0x0060C688 File Offset: 0x0060A888
		public bool CanDrag(PointerEventData eventData)
		{
			return eventData.button == PointerEventData.InputButton.Left && this.Container != null && this.Container.CanDrag(this.ItemContext) && this.IsSearched && !this.IsTeammateDogtag && this.RemoveError.Value == null && this.DraggedItemView == null;
		}

		// Token: 0x0600FFB8 RID: 65464 RVA: 0x0060C6E4 File Offset: 0x0060A8E4
		public virtual void OnDrag([NotNull] PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Left || this.DraggedItemView == null)
			{
				return;
			}
			this._lastKnownMouseEvent = eventData;
			this.DraggedItemView.OnDrag(eventData);
			if (!this.IsInteractable)
			{
				return;
			}
			GameObject pointerEnter = eventData.pointerEnter;
			ItemContext itemContext;
			if (pointerEnter == null)
			{
				itemContext = null;
			}
			else
			{
				ItemView componentInParent = pointerEnter.GetComponentInParent<ItemView>();
				itemContext = ((componentInParent != null) ? componentInParent.ItemContext : null);
			}
			ItemContext itemContext2 = itemContext;
			GameObject pointerEnter2 = eventData.pointerEnter;
			IContainerView containerView = ((pointerEnter2 != null) ? pointerEnter2.GetComponentInParent<IContainerView>() : null);
			this.DraggedItemView.UpdateTargetUnderCursor(containerView, itemContext2);
		}

		// Token: 0x0600FFB9 RID: 65465 RVA: 0x0060C764 File Offset: 0x0060A964
		public virtual void OnEndDrag([NotNull] PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Left)
			{
				return;
			}
			GameObject pointerEnter = eventData.pointerEnter;
			ItemContext itemContext;
			if (pointerEnter == null)
			{
				itemContext = null;
			}
			else
			{
				ItemView componentInParent = pointerEnter.GetComponentInParent<ItemView>();
				itemContext = ((componentInParent != null) ? componentInParent.ItemContext : null);
			}
			ItemContext itemContext2 = itemContext;
			if (itemContext2 != null)
			{
				itemContext2.InventoryError = null;
			}
			this._lastKnownMouseEvent = null;
			if (this.DraggedItemView == null)
			{
				return;
			}
			DragItemContext itemContext3 = this.DraggedItemView.ItemContext;
			this.DraggedItemView.Kill();
			global::UnityEngine.Object.DestroyImmediate(this.DraggedItemView.gameObject);
			this.DraggedItemView = null;
			this.ProcessItem(itemContext3, eventData);
		}

		// Token: 0x0600FFBA RID: 65466 RVA: 0x0022559D File Offset: 0x0022379D
		public void OnApplicationFocus(bool hasFocus)
		{
			if (!hasFocus && this._lastKnownMouseEvent != null)
			{
				this.OnEndDrag(this._lastKnownMouseEvent);
			}
		}

		// Token: 0x0600FFBB RID: 65467 RVA: 0x0060C7F0 File Offset: 0x0060A9F0
		public void ProcessItem(DragItemContext dragItemContext, PointerEventData eventData)
		{
			ItemContext itemContext;
			if (!(eventData.pointerEnter == null))
			{
				ItemView componentInParent = eventData.pointerEnter.GetComponentInParent<ItemView>();
				itemContext = ((componentInParent != null) ? componentInParent.ItemContext : null);
			}
			else
			{
				itemContext = null;
			}
			ItemContext itemContext2 = itemContext;
			IContainerView containerView = ((eventData.pointerEnter == null) ? null : eventData.pointerEnter.GetComponentInParent<IContainerView>());
			dragItemContext.DragCancelled();
			bool flag = containerView == this.Container;
			if (containerView != null)
			{
				bool flag2 = true;
				if (this.Container is SlotView)
				{
					flag2 = !flag;
				}
				else if (this.Container is QuickSlotView)
				{
					flag2 = !flag && containerView is QuickSlotView;
				}
				OperationResult operationResult;
				if (flag2 & containerView.CanAccept(dragItemContext, itemContext2, out operationResult))
				{
					containerView.AcceptItem(dragItemContext, itemContext2).HandleExceptions();
					return;
				}
			}
			if (itemContext2 != null)
			{
				RepairKit repairKit = dragItemContext.Item as RepairKit;
				if (repairKit != null)
				{
					RepairItemContext repairItemContext = new RepairItemContext(itemContext2, repairKit);
					this.ItemUiContext.GetItemContextInteractions(repairItemContext, null).ExecuteInteraction(EItemInfoButton.Repair);
				}
			}
		}

		// Token: 0x0600FFBC RID: 65468 RVA: 0x0060C8DC File Offset: 0x0060AADC
		public virtual void Update()
		{
			if (this._lastKnownMouseEvent != null && !Input.GetMouseButton(0))
			{
				this.OnEndDrag(this._lastKnownMouseEvent);
			}
			if (!this.IsSearched)
			{
				return;
			}
			if (this.IsBeingDrained.Value)
			{
				this.UpdateInfo();
			}
			if (Math.Abs(this._previousMainImageAlpha - this._mainImageAlpha) <= 0.01f)
			{
				return;
			}
			this._previousMainImageAlpha = this._mainImageAlpha;
			Color color = this.MainImage.color;
			color.a = this._mainImageAlpha;
			this.MainImage.color = color;
		}

		// Token: 0x0600FFBD RID: 65469 RVA: 0x002255B6 File Offset: 0x002237B6
		public virtual void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			this.ItemUiContext.RegisterCurrentItemContext(this.ItemContext);
			this.Highlight(true);
		}

		// Token: 0x0600FFBE RID: 65470 RVA: 0x002255D0 File Offset: 0x002237D0
		public virtual void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this.ItemUiContext.UnregisterCurrentItemContext(this.ItemContext);
			this.Highlight(false);
		}

		// Token: 0x0600FFBF RID: 65471 RVA: 0x002255EA File Offset: 0x002237EA
		public void Highlight(bool highlight)
		{
			this.Highlighted = highlight;
			this.UpdateColor();
		}

		// Token: 0x0600FFC0 RID: 65472 RVA: 0x002255F9 File Offset: 0x002237F9
		public void UpdateColor()
		{
			this.ColorPanel.color = ((this.Highlighted || this.HighlightedGlobally) ? this.SelectedColor : this.BackgroundColor);
		}

		// Token: 0x0600FFC1 RID: 65473 RVA: 0x0060C96C File Offset: 0x0060AB6C
		public void SetBeingExaminedState(ExamineItemEventArgs activeEvent)
		{
			bool flag = activeEvent.Status == CommandStatus.Begin;
			this.IsBeingExamined.Value = flag;
			this.UpdateRemoveError(true);
			if (flag)
			{
				this.Animator.StartExamination(activeEvent.ExamineTime);
				return;
			}
			this.Animator.StopExamination();
		}

		// Token: 0x0600FFC2 RID: 65474 RVA: 0x0060C9B8 File Offset: 0x0060ABB8
		public void SetLoadMagazineStatus(LoadMagazineEventArgs activeEvent)
		{
			bool flag = activeEvent.Status == CommandStatus.Begin;
			this.IsBeingLoadedMagazine.Value = flag;
			if (flag)
			{
				this.Animator.StartLoading(activeEvent.LoadTime, activeEvent.LoadCount, 0);
				return;
			}
			this.Animator.StopLoading();
		}

		// Token: 0x0600FFC3 RID: 65475 RVA: 0x0060CA04 File Offset: 0x0060AC04
		public void SetUnloadMagazineStatus(UnloadMagazineEventArgs activeEvent)
		{
			bool flag = activeEvent.Status == CommandStatus.Begin;
			this.IsBeingUnloadedMagazine.Value = flag;
			if (flag)
			{
				this.Animator.StartLoading(activeEvent.UnloadTime, activeEvent.UnloadCount, activeEvent.StartCount);
				return;
			}
			this.Animator.StopLoading();
		}

		// Token: 0x0600FFC4 RID: 65476 RVA: 0x00225624 File Offset: 0x00223824
		public void SetInventoryCheckMagazineStatus(float time, bool value)
		{
			this.IsBeingLoadedMagazine.Value = value;
			if (value)
			{
				this.Animator.StartLoading(time, 1, 0);
				return;
			}
			this.Animator.StopLoading();
		}

		// Token: 0x0600FFC5 RID: 65477 RVA: 0x0022564F File Offset: 0x0022384F
		public void SetLoadAmmoStatus(ItemEventArgs activeEvent)
		{
			this.IsBeingLoadedAmmo.Value = activeEvent.Status == CommandStatus.Begin;
		}

		// Token: 0x0600FFC6 RID: 65478 RVA: 0x0060CA54 File Offset: 0x0060AC54
		void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
		{
			bool flag = eventData.button == PointerEventData.InputButton.Left && eventData.clickCount % 2 == 0;
			this.OnClick(eventData.button, eventData.pressPosition, flag);
			if (this.PropagateClicks && !flag)
			{
				ExecuteEvents.ExecuteHierarchy<IPointerClickHandler>(base.transform.parent.gameObject, eventData, ExecuteEvents.pointerClickHandler);
			}
		}

		// Token: 0x0600FFC7 RID: 65479 RVA: 0x0060CAB4 File Offset: 0x0060ACB4
		public virtual void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
		{
			if (this.ItemUiContext == null || !this.IsSearched)
			{
				return;
			}
			bool flag = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
			bool flag2 = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
			bool flag3 = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
			ContextInteractions<EItemInfoButton> newContextInteractions = this.NewContextInteractions;
			switch (button)
			{
			case PointerEventData.InputButton.Left:
			{
				if (!flag && !flag3 && doubleClick)
				{
					bool flag4 = this.ItemController is Player.PlayerInventoryController;
					bool flag5;
					switch (Singleton<SettingsManager>.Instance.Game.Settings.ItemQuickUseMode.Value)
					{
					case GameSettingsGroup.EItemQuickUseMode.Disabled:
						flag5 = false;
						break;
					case GameSettingsGroup.EItemQuickUseMode.InRaidOnly:
						flag5 = flag4;
						break;
					case GameSettingsGroup.EItemQuickUseMode.InRaidAndInLobby:
						flag5 = true;
						break;
					default:
						throw new ArgumentOutOfRangeException();
					}
					if ((this.Item is FoodDrink || this.Item is Meds) && flag5)
					{
						if (!newContextInteractions.ExecuteInteraction(EItemInfoButton.Use))
						{
							newContextInteractions.ExecuteInteraction(EItemInfoButton.UseAll);
						}
						return;
					}
					if (newContextInteractions.ExecuteInteraction(this.Item.IsContainer ? EItemInfoButton.Open : EItemInfoButton.Inspect))
					{
						return;
					}
				}
				SimpleTooltip tooltip = this.ItemUiContext.Tooltip;
				if (!flag && !flag3)
				{
					if (flag2)
					{
						newContextInteractions.ExecuteInteraction(EItemInfoButton.Equip);
						if (tooltip != null)
						{
							tooltip.Close();
							return;
						}
					}
					else if (this.IsBeingLoadedMagazine.Value || this.IsBeingUnloadedMagazine.Value)
					{
						this.ItemController.StopProcesses();
					}
					return;
				}
				OperationResult operationResult = (flag ? this.ItemUiContext.QuickFindAppropriatePlace(this.ItemContext, this.ItemController, false, true, true) : this.ItemUiContext.QuickMoveToSortingTable(this.ItemContext, this.ItemController, true));
				if (operationResult.Failed || !this.ItemController.CanExecute(operationResult.Value))
				{
					return;
				}
				IPossibleDestroyResult possibleDestroyResult = operationResult.Value as IPossibleDestroyResult;
				if (possibleDestroyResult != null && possibleDestroyResult.ItemsDestroyRequired)
				{
					NotificationManager.DisplayWarningNotification(new DiscardLimitsReachedError(this.Item, possibleDestroyResult.ItemsToDestroy).GetLocalizedDescription(), ENotificationDurationType.Default);
					return;
				}
				string itemSound = this.Item.ItemSound;
				this.ItemController.RunNetworkTransaction(operationResult.Value, null);
				if (tooltip != null)
				{
					tooltip.Close();
				}
				Singleton<GUISounds>.Instance.PlayItemSound(itemSound, EInventorySoundType.pickup, false);
				return;
			}
			case PointerEventData.InputButton.Right:
				this.ShowContextMenu(position);
				return;
			case PointerEventData.InputButton.Middle:
				if (!this.ExecuteMiddleClick())
				{
					newContextInteractions.ExecuteInteraction(EItemInfoButton.CheckMagazine);
				}
				return;
			default:
				return;
			}
		}

		// Token: 0x0600FFC8 RID: 65480 RVA: 0x0060CD3C File Offset: 0x0060AF3C
		public bool ExecuteMiddleClick()
		{
			if (this.Item.CurrentAddress == null)
			{
				return false;
			}
			ContextInteractions<EItemInfoButton> newContextInteractions = this.NewContextInteractions;
			return newContextInteractions.ExecuteInteraction(EItemInfoButton.Examine) || newContextInteractions.ExecuteInteraction(EItemInfoButton.Fold) || newContextInteractions.ExecuteInteraction(EItemInfoButton.Unfold) || newContextInteractions.ExecuteInteraction(EItemInfoButton.TurnOn) || newContextInteractions.ExecuteInteraction(EItemInfoButton.TurnOff);
		}

		// Token: 0x0600FFC9 RID: 65481 RVA: 0x00225665 File Offset: 0x00223865
		public void ShowContextMenu(Vector2 position)
		{
			this.ItemUiContext.ShowContextMenu(this.ItemContext, position);
		}

		// Token: 0x0600FFCA RID: 65482 RVA: 0x0060CD94 File Offset: 0x0060AF94
		public virtual void UpdateScale()
		{
			if (!this.MainImage.gameObject.activeSelf)
			{
				return;
			}
			if (this._iconScale != null)
			{
				Vector2 sizeDelta = this.MainImage.rectTransform.sizeDelta;
				float num = this._iconScale.Value.x / sizeDelta.x;
				float num2 = this._iconScale.Value.y / sizeDelta.y;
				float num3 = ((num <= 1f || num2 <= 1f) ? Mathf.Min(num, num2) : 1f);
				this.MainImage.rectTransform.localScale = new Vector3(num3, num3, 1f);
				return;
			}
			this.MainImage.rectTransform.localScale = Vector3.one;
		}

		// Token: 0x0600FFCB RID: 65483 RVA: 0x00225679 File Offset: 0x00223879
		public virtual void ValidateWishlistView()
		{
		}

		// Token: 0x0600FFCC RID: 65484 RVA: 0x0060CE54 File Offset: 0x0060B054
		public static EBoundItem? GetBindingForItem([CanBeNull] ItemController itemController, Item item)
		{
			ItemView.CG_GetBindingForItem cg_GetBindingForItem = new ItemView.CG_GetBindingForItem();
			cg_GetBindingForItem.item = item;
			InventoryController inventoryController = itemController as InventoryController;
			if (inventoryController == null)
			{
				return null;
			}
			EBoundItem eboundItem;
			Item item2;
			inventoryController.FastAccess.BoundItems.FirstOrDefault<KeyValuePair<EBoundItem, Item>>(new Func<KeyValuePair<EBoundItem, Item>, bool>(cg_GetBindingForItem.method_0)).Deconstruct(out eboundItem, out item2);
			EBoundItem eboundItem2 = eboundItem;
			if (item2 != null)
			{
				return new EBoundItem?(eboundItem2);
			}
			cg_GetBindingForItem.address = cg_GetBindingForItem.item.CurrentAddress as SlotItemAddress;
			if (cg_GetBindingForItem.address == null)
			{
				return null;
			}
			Slot slot;
			inventoryController.FastAccess.BoundCells.FirstOrDefault<KeyValuePair<EBoundItem, Slot>>(new Func<KeyValuePair<EBoundItem, Slot>, bool>(cg_GetBindingForItem.method_1)).Deconstruct(out eboundItem, out slot);
			EBoundItem eboundItem3 = eboundItem;
			if (slot != null)
			{
				return new EBoundItem?(eboundItem3);
			}
			return null;
		}

		// Token: 0x0600FFCD RID: 65485 RVA: 0x0060CF24 File Offset: 0x0060B124
		public virtual void Kill()
		{
			base.gameObject.SetActive(false);
			if (this._defaultBorderColor != null)
			{
				this.BorderColor = this._defaultBorderColor.Value;
			}
			this.CompositeDisposable.Dispose();
			this.Animator.Stop();
			Action iconSubscription = this._iconSubscription;
			if (iconSubscription != null)
			{
				iconSubscription();
			}
			this._iconSubscription = null;
			this.RemoveError.Value = null;
			if (this.DraggedItemView != null)
			{
				this.DraggedItemView.Kill();
				global::UnityEngine.Object.DestroyImmediate(this.DraggedItemView.gameObject);
				this.DraggedItemView = null;
			}
			if (this.ItemUiContext != null)
			{
				this.ItemUiContext.UnregisterCurrentItemContext(this.ItemContext);
				this.ItemUiContext = null;
			}
			ItemContext itemContext = this.ItemContext;
			if (itemContext != null)
			{
				itemContext.Dispose();
			}
			this.ItemContext = null;
			this.ItemController = null;
			this.ItemOwner = null;
			this.Container = null;
			this.Item = null;
			this.ReturnToPool();
			this.IsKilled = true;
		}

		// Token: 0x0600FFCE RID: 65486 RVA: 0x0022567B File Offset: 0x0022387B
		void IDisposable.Dispose()
		{
			this.Kill();
		}

		// Token: 0x0600FFCF RID: 65487 RVA: 0x0060D02C File Offset: 0x0060B22C
		public ItemView()
		{
		}

		// Token: 0x0600FFD1 RID: 65489 RVA: 0x002256A5 File Offset: 0x002238A5
		[CompilerGenerated]
		public void CG_RegisterItemView()
		{
			this.ItemUiContext.UnregisterView(this.ItemContext);
		}

		// Token: 0x0400C3F5 RID: 50165
		protected const int HIGHLIGHT_ALPHA = 50;

		// Token: 0x0400C3F6 RID: 50166
		protected const int BACKGROUND_ALPHA = 77;

		// Token: 0x0400C3F7 RID: 50167
		private const float DOUBLE_CLICK_DELAY = 0.3f;

		// Token: 0x0400C3F8 RID: 50168
		[SerializeField]
		public ItemViewAnimation Animator;

		// Token: 0x0400C3F9 RID: 50169
		[SerializeField]
		public Image MainImage;

		// Token: 0x0400C3FA RID: 50170
		[SerializeField]
		public Image ColorPanel;

		// Token: 0x0400C3FB RID: 50171
		[SerializeField]
		public Image _border;

		// Token: 0x0400C3FC RID: 50172
		[SerializeField]
		public GameObject _drainLoader;

		// Token: 0x0400C3FD RID: 50173
		[SerializeField]
		public GameObject _iconLoader;

		// Token: 0x0400C3FE RID: 50174
		[SerializeField]
		public CanvasGroup CanvasGroup;

		// Token: 0x0400C3FF RID: 50175
		[SerializeField]
		public GameObject InsuredItemBorder;

		// Token: 0x0400C400 RID: 50176
		[SerializeField]
		public float _mainImageAlpha;

		// Token: 0x0400C401 RID: 50177
		[SerializeField]
		public Image _favoriteImage;

		// Token: 0x0400C402 RID: 50178
		[SerializeField]
		public Image _unFavoriteImage;

		// Token: 0x0400C403 RID: 50179
		[SerializeField]
		public ItemViewBottomPanel BottomPanel;

		// Token: 0x0400C404 RID: 50180
		public static readonly Color DefaultSelectedColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 77);

		// Token: 0x0400C405 RID: 50181
		protected Color SelectedColor = ItemView.DefaultSelectedColor;

		// Token: 0x0400C406 RID: 50182
		[CompilerGenerated]
		private readonly BindableState<bool> _isBeingDragged;

		// Token: 0x0400C407 RID: 50183
		[CompilerGenerated]
		private readonly BindableState<bool> _isBeingRemoved;

		// Token: 0x0400C408 RID: 50184
		[CompilerGenerated]
		private readonly BindableState<bool> _isBeingAdded;

		// Token: 0x0400C409 RID: 50185
		[CompilerGenerated]
		private readonly BindableState<bool> _isBeingDrained;

		// Token: 0x0400C40A RID: 50186
		[CompilerGenerated]
		private readonly BindableState<bool> _isFilteredOut;

		// Token: 0x0400C40B RID: 50187
		[CompilerGenerated]
		private readonly BindableState<bool> _isDisabledDrag;

		// Token: 0x0400C40C RID: 50188
		[CompilerGenerated]
		private readonly BindableState<bool> _isBeingSearched;

		// Token: 0x0400C40D RID: 50189
		[CompilerGenerated]
		private readonly BindableState<bool> _isBeingExamined;

		// Token: 0x0400C40E RID: 50190
		[CompilerGenerated]
		private readonly BindableState<bool> _isBeingLoadedMagazine;

		// Token: 0x0400C40F RID: 50191
		[CompilerGenerated]
		private readonly BindableState<bool> _isBeingUnloadedMagazine;

		// Token: 0x0400C410 RID: 50192
		[CompilerGenerated]
		private readonly BindableState<bool> _isBeingLoadedAmmo;

		// Token: 0x0400C411 RID: 50193
		[CompilerGenerated]
		private readonly BindableState<Error> _removeError;

		// Token: 0x0400C412 RID: 50194
		public IContainerView Container;

		// Token: 0x0400C413 RID: 50195
		private bool _isSearched = true;

		// Token: 0x0400C414 RID: 50196
		[NonSerialized]
		public bool IsConflicting;

		// Token: 0x0400C415 RID: 50197
		protected ItemUiContext ItemUiContext;

		// Token: 0x0400C416 RID: 50198
		private IBindable<bool> Blinking;

		// Token: 0x0400C417 RID: 50199
		private IBindable<bool> InfoVisibility;

		// Token: 0x0400C418 RID: 50200
		protected IBindable<bool> IsInteractive;

		// Token: 0x0400C419 RID: 50201
		private bool Highlighted;

		// Token: 0x0400C41A RID: 50202
		protected bool HighlightedGlobally;

		// Token: 0x0400C41B RID: 50203
		protected bool IsKilled;

		// Token: 0x0400C41C RID: 50204
		protected ItemRotation _itemRotation;

		// Token: 0x0400C41D RID: 50205
		protected Color OriginalBackgroundColor;

		// Token: 0x0400C41E RID: 50206
		protected Color BackgroundColor;

		// Token: 0x0400C41F RID: 50207
		protected ItemController ItemController;

		// Token: 0x0400C420 RID: 50208
		protected IItemOwner ItemOwner;

		// Token: 0x0400C421 RID: 50209
		protected bool IsTeammateDogtag;

		// Token: 0x0400C422 RID: 50210
		private float _previousMainImageAlpha;

		// Token: 0x0400C423 RID: 50211
		private RectTransform _rectTransform;

		// Token: 0x0400C424 RID: 50212
		protected readonly CompositeDisposable CompositeDisposable = new CompositeDisposable();

		// Token: 0x0400C425 RID: 50213
		private ItemIcon _itemIcon;

		// Token: 0x0400C426 RID: 50214
		private Vector2? _iconScale;

		// Token: 0x0400C427 RID: 50215
		private Action _iconSubscription;

		// Token: 0x0400C428 RID: 50216
		private PointerEventData _lastKnownMouseEvent;

		// Token: 0x0400C429 RID: 50217
		private Color? _defaultBorderColor;

		// Token: 0x0400C42A RID: 50218
		[CompilerGenerated]
		private ItemContext _itemContext;

		// Token: 0x0400C42B RID: 50219
		[CompilerGenerated]
		private Item _item;

		// Token: 0x0400C42C RID: 50220
		[CompilerGenerated]
		private DraggedItemView _draggedItemView;

		// Token: 0x02003752 RID: 14162
		[CompilerGenerated]
		[Serializable]
		public class CG_Class3352
		{
			// Token: 0x060154B7 RID: 87223 RVA: 0x0025FAA0 File Offset: 0x0025DCA0
			public bool method_0(bool dragged, bool removed)
			{
				return !dragged && !removed;
			}

			// Token: 0x060154B8 RID: 87224 RVA: 0x0025FAAB File Offset: 0x0025DCAB
			public bool method_1(bool added, bool removed, bool examined, bool loaded)
			{
				return added || removed || examined || loaded;
			}

			// Token: 0x060154B9 RID: 87225 RVA: 0x0025FAB5 File Offset: 0x0025DCB5
			public bool method_2(bool filtered, bool dragged, bool added, bool drained, bool removed, bool searched, bool loadAmmo)
			{
				return !filtered && !dragged && !added && !drained && !removed && !searched && !loadAmmo;
			}

			// Token: 0x040120AF RID: 73903
			public static readonly ItemView.CG_Class3352 CG_Class3352 = new ItemView.CG_Class3352();

			// Token: 0x040120B0 RID: 73904
			public static Func<bool, bool, bool> func_0;

			// Token: 0x040120B1 RID: 73905
			public static Func<bool, bool, bool, bool, bool> func_1;

			// Token: 0x040120B2 RID: 73906
			public static Func<bool, bool, bool, bool, bool, bool, bool, bool> func_2;
		}

		// Token: 0x02003753 RID: 14163
		[CompilerGenerated]
		public class CG_get_Transparency
		{
			// Token: 0x060154BB RID: 87227 RVA: 0x0025FADB File Offset: 0x0025DCDB
			public float method_0(bool dragDisabled, Error removeError)
			{
				if (!dragDisabled && (removeError == null || removeError is Slot.TakeNotExaminedError))
				{
					return this.maxAlpha;
				}
				return this.minAlpha;
			}

			// Token: 0x040120B3 RID: 73907
			public float minAlpha;

			// Token: 0x040120B4 RID: 73908
			public float maxAlpha;
		}

		// Token: 0x02003754 RID: 14164
		[CompilerGenerated]
		public class CG_NewItemView
		{
			// Token: 0x060154BD RID: 87229 RVA: 0x007109F8 File Offset: 0x0070EBF8
			public void method_0()
			{
				this.itemView_0.ItemContext.OnUpdate -= this.itemView_0.UpdateInfo;
				this.itemView_0.ItemContext.OnDragStateChange -= this.itemView_0.DragStateHandler;
				this.itemView_0.ItemContext.OnCheckAccept -= this.itemView_0.CheckAcceptHandler;
			}

			// Token: 0x060154BE RID: 87230 RVA: 0x0025FB00 File Offset: 0x0025DD00
			public void method_1(bool drained)
			{
				this.itemView_0._drainLoader.SetActive(drained);
			}

			// Token: 0x060154BF RID: 87231 RVA: 0x0025FB13 File Offset: 0x0025DD13
			public void method_2(float transparency)
			{
				this.itemView_0.CanvasGroup.alpha = transparency;
			}

			// Token: 0x060154C0 RID: 87232 RVA: 0x0025FB26 File Offset: 0x0025DD26
			public void method_3(bool isInteractive)
			{
				this.itemView_0.CanvasGroup.blocksRaycasts = isInteractive;
			}

			// Token: 0x060154C1 RID: 87233 RVA: 0x0025FB39 File Offset: 0x0025DD39
			public void method_4(Item item1)
			{
				this.itemView_0.ChangeFavoriteStatus(item1, this.favoriteContext);
			}

			// Token: 0x040120B5 RID: 73909
			public ItemView itemView_0;

			// Token: 0x040120B6 RID: 73910
			public IFavoriteContextComponent favoriteContext;
		}

		// Token: 0x02003755 RID: 14165
		[CompilerGenerated]
		public class CG_CanInteract
		{
			// Token: 0x060154C3 RID: 87235 RVA: 0x0025FB55 File Offset: 0x0025DD55
			public bool method_0(RepairableComponent subRepairable)
			{
				return this.repairKit.CanRepair(subRepairable.Item);
			}

			// Token: 0x040120B7 RID: 73911
			public RepairKit repairKit;
		}

		// Token: 0x02003756 RID: 14166
		[CompilerGenerated]
		public class CG_GetBindingForItem
		{
			// Token: 0x060154C5 RID: 87237 RVA: 0x0025FB70 File Offset: 0x0025DD70
			public bool method_0(KeyValuePair<EBoundItem, Item> pair)
			{
				return pair.Value == this.item;
			}

			// Token: 0x060154C6 RID: 87238 RVA: 0x0025FB81 File Offset: 0x0025DD81
			public bool method_1(KeyValuePair<EBoundItem, Slot> pair)
			{
				return pair.Value == this.address.Slot;
			}

			// Token: 0x040120B8 RID: 73912
			public Item item;

			// Token: 0x040120B9 RID: 73913
			public SlotItemAddress address;
		}
	}
}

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
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002B12 RID: 11026
	public abstract class ItemView : AssetPoolObject, IDisposable, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IDragHandler, IBeginDragHandler, IEndDragHandler, IUIView
	{
		// Token: 0x1700235D RID: 9053
		// (get) Token: 0x0600FB35 RID: 64309 RVA: 0x0041A1E3 File Offset: 0x004183E3
		protected BindableState<bool> IsBeingDragged { get; } = new BindableState<bool>();

		// Token: 0x1700235E RID: 9054
		// (get) Token: 0x0600FB36 RID: 64310 RVA: 0x0041A1EB File Offset: 0x004183EB
		public BindableState<bool> IsBeingRemoved { get; } = new BindableState<bool>();

		// Token: 0x1700235F RID: 9055
		// (get) Token: 0x0600FB37 RID: 64311 RVA: 0x0041A1F3 File Offset: 0x004183F3
		public BindableState<bool> IsBeingAdded { get; } = new BindableState<bool>();

		// Token: 0x17002360 RID: 9056
		// (get) Token: 0x0600FB38 RID: 64312 RVA: 0x0041A1FB File Offset: 0x004183FB
		public BindableState<bool> IsBeingDrained { get; } = new BindableState<bool>();

		// Token: 0x17002361 RID: 9057
		// (get) Token: 0x0600FB39 RID: 64313 RVA: 0x0041A203 File Offset: 0x00418403
		public BindableState<bool> IsFilteredOut { get; } = new BindableState<bool>();

		// Token: 0x17002362 RID: 9058
		// (get) Token: 0x0600FB3A RID: 64314 RVA: 0x0041A20B File Offset: 0x0041840B
		public BindableState<bool> IsDisabledDrag { get; } = new BindableState<bool>();

		// Token: 0x17002363 RID: 9059
		// (get) Token: 0x0600FB3B RID: 64315 RVA: 0x0041A213 File Offset: 0x00418413
		public BindableState<bool> IsBeingSearched { get; } = new BindableState<bool>();

		// Token: 0x17002364 RID: 9060
		// (get) Token: 0x0600FB3C RID: 64316 RVA: 0x0041A21B File Offset: 0x0041841B
		public BindableState<bool> IsBeingExamined { get; } = new BindableState<bool>();

		// Token: 0x17002365 RID: 9061
		// (get) Token: 0x0600FB3D RID: 64317 RVA: 0x0041A223 File Offset: 0x00418423
		public BindableState<bool> IsBeingLoadedMagazine { get; } = new BindableState<bool>();

		// Token: 0x17002366 RID: 9062
		// (get) Token: 0x0600FB3E RID: 64318 RVA: 0x0041A22B File Offset: 0x0041842B
		public BindableState<bool> IsBeingUnloadedMagazine { get; } = new BindableState<bool>();

		// Token: 0x17002367 RID: 9063
		// (get) Token: 0x0600FB3F RID: 64319 RVA: 0x0041A233 File Offset: 0x00418433
		public BindableState<bool> IsBeingLoadedAmmo { get; } = new BindableState<bool>();

		// Token: 0x17002368 RID: 9064
		// (get) Token: 0x0600FB40 RID: 64320 RVA: 0x0041A23B File Offset: 0x0041843B
		public BindableState<Error> RemoveError { get; } = new BindableState<Error>();

		// Token: 0x17002369 RID: 9065
		// (get) Token: 0x0600FB41 RID: 64321 RVA: 0x001EA029 File Offset: 0x001E8229
		GameObject IUIView.GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x1700236A RID: 9066
		// (get) Token: 0x0600FB42 RID: 64322 RVA: 0x00201BBF File Offset: 0x001FFDBF
		Transform IUIView.Transform
		{
			get
			{
				return base.transform;
			}
		}

		// Token: 0x1700236B RID: 9067
		// (get) Token: 0x0600FB43 RID: 64323 RVA: 0x0041A243 File Offset: 0x00418443
		// (set) Token: 0x0600FB44 RID: 64324 RVA: 0x0041A24B File Offset: 0x0041844B
		public GClass2623 ItemContext { get; private set; }

		// Token: 0x1700236C RID: 9068
		// (get) Token: 0x0600FB45 RID: 64325 RVA: 0x0041A254 File Offset: 0x00418454
		public bool BeingDragged
		{
			get
			{
				return this.IsBeingDragged.Value;
			}
		}

		// Token: 0x1700236D RID: 9069
		// (set) Token: 0x0600FB46 RID: 64326 RVA: 0x0041A261 File Offset: 0x00418461
		public Color BorderColor
		{
			set
			{
				if (this._border == null)
				{
					return;
				}
				if (this.nullable_1 == null)
				{
					this.nullable_1 = new Color?(this._border.color);
				}
				this._border.color = value;
			}
		}

		// Token: 0x1700236E RID: 9070
		// (get) Token: 0x0600FB47 RID: 64327 RVA: 0x0041A2A1 File Offset: 0x004184A1
		// (set) Token: 0x0600FB48 RID: 64328 RVA: 0x0041A2A9 File Offset: 0x004184A9
		public Vector2? IconScale
		{
			get
			{
				return this.nullable_0;
			}
			set
			{
				this.nullable_0 = value;
				this.UpdateScale();
			}
		}

		// Token: 0x1700236F RID: 9071
		// (get) Token: 0x0600FB49 RID: 64329 RVA: 0x0041A2B8 File Offset: 0x004184B8
		// (set) Token: 0x0600FB4A RID: 64330 RVA: 0x0041A2C0 File Offset: 0x004184C0
		public Item Item { get; private set; }

		// Token: 0x17002370 RID: 9072
		// (get) Token: 0x0600FB4B RID: 64331 RVA: 0x0041A2C9 File Offset: 0x004184C9
		// (set) Token: 0x0600FB4C RID: 64332 RVA: 0x0041A2D1 File Offset: 0x004184D1
		public bool IsSearched
		{
			get
			{
				return this.bool_3;
			}
			protected set
			{
				this.bool_3 = value;
				this.ItemContext.Searched = this.bool_3;
			}
		}

		// Token: 0x17002371 RID: 9073
		// (get) Token: 0x0600FB4D RID: 64333
		protected abstract bool IsInteractable { get; }

		// Token: 0x17002372 RID: 9074
		// (get) Token: 0x0600FB4E RID: 64334 RVA: 0x00417286 File Offset: 0x00415486
		// (set) Token: 0x0600FB4F RID: 64335 RVA: 0x0041A2EC File Offset: 0x004184EC
		public virtual ItemRotation ItemRotation
		{
			get
			{
				return this._itemRotation;
			}
			protected set
			{
				this._itemRotation = value;
				this.MainImage.transform.rotation = ((value == ItemRotation.Horizontal) ? ItemViewFactory.HorizontalRotation : ItemViewFactory.VerticalRotation);
				if (this.RectTransform.anchorMin == this.RectTransform.anchorMax)
				{
					this.RectTransform.sizeDelta = ItemViewFactory.GetCellPixelSize(this.Item.CalculateRotatedSize(this._itemRotation));
				}
			}
		}

		// Token: 0x17002373 RID: 9075
		// (get) Token: 0x0600FB50 RID: 64336 RVA: 0x0041A362 File Offset: 0x00418562
		protected RectTransform RectTransform
		{
			get
			{
				if (this.rectTransform_0 == null)
				{
					this.rectTransform_0 = (RectTransform)base.transform;
				}
				return this.rectTransform_0;
			}
		}

		// Token: 0x17002374 RID: 9076
		// (get) Token: 0x0600FB51 RID: 64337 RVA: 0x0041A389 File Offset: 0x00418589
		protected virtual IBindable<float> Transparency
		{
			get
			{
				return GClass3094.Combine<bool, bool, Error, float>(this.IsFilteredOut, this.IsDisabledDrag, this.RemoveError, new Func<bool, bool, Error, float>(ItemView.Class2810.class2810_0.method_0));
			}
		}

		// Token: 0x17002375 RID: 9077
		// (get) Token: 0x0600FB52 RID: 64338 RVA: 0x0041A3C1 File Offset: 0x004185C1
		protected virtual bool Examined
		{
			get
			{
				return this.ItemController == null || this.ItemController.Examined(this.Item);
			}
		}

		// Token: 0x17002376 RID: 9078
		// (get) Token: 0x0600FB53 RID: 64339 RVA: 0x0041A3DE File Offset: 0x004185DE
		// (set) Token: 0x0600FB54 RID: 64340 RVA: 0x0041A3E6 File Offset: 0x004185E6
		[CanBeNull]
		private protected DraggedItemView DraggedItemView { protected get; private set; }

		// Token: 0x17002377 RID: 9079
		// (get) Token: 0x0600FB55 RID: 64341 RVA: 0x0041A3EF File Offset: 0x004185EF
		protected GClass2817<EItemInfoButton> NewContextInteractions
		{
			get
			{
				return this.ItemUiContext.GetItemContextInteractions(this.ItemContext, null);
			}
		}

		// Token: 0x0600FB56 RID: 64342 RVA: 0x0041A404 File Offset: 0x00418604
		protected void NewItemView(Item item, GClass2623 sourceItemContext, ItemRotation rotation, TraderControllerClass itemController, GInterface322 container, IItemOwner itemOwner, [CanBeNull] ItemUiContext itemUiContext)
		{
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
			this.bool_4 = false;
			this.IconScale = null;
			this.ItemContext.OnUpdate += this.UpdateInfo;
			this.ItemContext.OnDragStateChange += this.method_1;
			this.ItemContext.OnCheckAccept += this.CheckAcceptHandler;
			this.CompositeDisposable.AddDisposable(new Action(this.method_7));
			this.ibindable_1 = GClass3094.Combine<bool, bool, bool>(this.IsBeingDragged, this.IsBeingRemoved, new Func<bool, bool, bool>(ItemView.Class2810.class2810_0.method_1));
			this.ibindable_0 = GClass3094.Combine<bool, bool, bool, bool, bool>(this.IsBeingAdded, this.IsBeingRemoved, this.IsBeingExamined, this.IsBeingLoadedAmmo, new Func<bool, bool, bool, bool, bool>(ItemView.Class2810.class2810_0.method_2));
			this.InitInteractiveBinding();
			this.CompositeDisposable.BindState<bool>(this.IsBeingDragged, new Action<bool>(this.Animator.SetDragState));
			this.CompositeDisposable.BindState<bool>(this.IsBeingDrained, new Action<bool>(this.method_8));
			this.CompositeDisposable.BindState<bool>(this.IsBeingSearched, new Action<bool>(this.Animator.SetSearchedState));
			this.CompositeDisposable.BindState<bool>(this.IsBeingExamined, new Action<bool>(this.OnBeingExaminedChanged));
			this.CompositeDisposable.BindState<bool>(this.ibindable_1, new Action<bool>(this.UpdateInfoVisibility));
			this.CompositeDisposable.BindState<float>(this.Transparency, new Action<float>(this.method_9));
			this.CompositeDisposable.BindState<bool>(this.IsInteractive, new Action<bool>(this.method_10));
			this.CompositeDisposable.BindState<bool>(this.ibindable_0, new Action<bool>(this.Animator.SetBlinkingState));
			this.ItemUiContext == null;
		}

		// Token: 0x0600FB57 RID: 64343 RVA: 0x0041A700 File Offset: 0x00418900
		protected bool CanInteract(GClass2633 dragItemContext)
		{
			GClass2541 gclass;
			if ((gclass = dragItemContext.Item as GClass2541) != null && gclass.CanRepair(this.Item))
			{
				GClass2632 gclass2 = new GClass2632(this.ItemContext, gclass);
				if (this.ItemUiContext.GetItemContextInteractions(gclass2, null).IsInteractionAvailable(EItemInfoButton.Repair))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600FB58 RID: 64344 RVA: 0x0041A74F File Offset: 0x0041894F
		private void method_1(bool isBeingDragged)
		{
			this.IsBeingDragged.Value = isBeingDragged;
			if (!isBeingDragged)
			{
				this.Container.DragCancelled();
			}
		}

		// Token: 0x0600FB59 RID: 64345 RVA: 0x0041A76B File Offset: 0x0041896B
		protected virtual void CheckAcceptHandler(GClass2633 dragItemContext)
		{
			if (this.Container == null || this.Container.Equals(null))
			{
				this.Container = null;
				this.CompositeDisposable.Dispose();
			}
		}

		// Token: 0x0600FB5A RID: 64346 RVA: 0x0041A795 File Offset: 0x00418995
		protected virtual GClass2623 CreateNewItemContext(GClass2623 sourceContext)
		{
			return sourceContext.CreateChild(this.Item);
		}

		// Token: 0x0600FB5B RID: 64347 RVA: 0x0041A7A4 File Offset: 0x004189A4
		protected virtual void InitInteractiveBinding()
		{
			this.IsInteractive = GClass3094.Combine<bool, bool, bool, bool, bool, bool, bool, bool>(this.IsFilteredOut, this.IsBeingDragged, this.IsBeingAdded, this.IsBeingDrained, this.IsBeingRemoved, this.IsBeingSearched, this.IsBeingLoadedAmmo, new Func<bool, bool, bool, bool, bool, bool, bool, bool>(ItemView.Class2810.class2810_0.method_3));
		}

		// Token: 0x0600FB5C RID: 64348 RVA: 0x0041A805 File Offset: 0x00418A05
		public void Rotate()
		{
			this.ItemRotation = (this._itemRotation + 1) % (ItemRotation)2;
		}

		// Token: 0x0600FB5D RID: 64349 RVA: 0x00014C31 File Offset: 0x00012E31
		protected virtual void OnBeingExaminedChanged(bool isBeingExamined)
		{
		}

		// Token: 0x0600FB5E RID: 64350 RVA: 0x0041A818 File Offset: 0x00418A18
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
			Error error = GClass2585.Remove(this.Item, this.ItemController, true, false).Error;
			GClass2585.GClass3053 gclass;
			InventoryControllerClass inventoryControllerClass;
			if ((gclass = error as GClass2585.GClass3053) != null && (inventoryControllerClass = this.ItemController as InventoryControllerClass) != null && !inventoryControllerClass.HasKnownMalfunction(gclass.Weapon))
			{
				if (ignoreMalfunctions)
				{
					error = null;
				}
				else
				{
					inventoryControllerClass.ExamineMalfunction(gclass.Weapon, false);
				}
			}
			this.RemoveError.Value = error;
		}

		// Token: 0x0600FB5F RID: 64351 RVA: 0x0041A8C6 File Offset: 0x00418AC6
		protected virtual void UpdateInfoVisibility(bool isVisible)
		{
			if (this._border != null)
			{
				this._border.gameObject.SetActive(isVisible);
			}
			this.ColorPanel.gameObject.SetActive(isVisible);
		}

		// Token: 0x0600FB60 RID: 64352 RVA: 0x0041A8F8 File Offset: 0x00418AF8
		protected internal void Init()
		{
			this.UpdateStaticInfo();
			this.UpdateInfo();
			this.method_3();
			this.method_4();
			this.SetQuestItemViewPanel();
			this.RegisterItemView();
			base.gameObject.SetActive(true);
		}

		// Token: 0x0600FB61 RID: 64353 RVA: 0x0041A92A File Offset: 0x00418B2A
		protected virtual void RegisterItemView()
		{
			if (this.ItemUiContext == null)
			{
				return;
			}
			this.ItemUiContext.RegisterView(this.ItemContext);
			this.CompositeDisposable.AddDisposable(new Action(this.method_11));
		}

		// Token: 0x0600FB62 RID: 64354 RVA: 0x0041A964 File Offset: 0x00418B64
		protected virtual void RefreshIcon()
		{
			if (this.action_0 != null)
			{
				this.action_0();
				this.action_0 = null;
			}
			this.gclass740_0 = ItemViewFactory.LoadItemIcon(this.Item, 1, false);
			this.action_0 = this.gclass740_0.Changed.Bind(new Action(this.method_2));
		}

		// Token: 0x0600FB63 RID: 64355 RVA: 0x0041A9C0 File Offset: 0x00418BC0
		protected virtual void UpdateStaticInfo()
		{
			this.RefreshIcon();
			this.BackgroundColor = this.Item.BackgroundColor.ToColor();
			this.BackgroundColor.a = 0.3019608f;
			this.UpdateColor();
			this.OriginalBackgroundColor = this.BackgroundColor;
			this.Animator.Init(this.OriginalBackgroundColor);
		}

		// Token: 0x0600FB64 RID: 64356 RVA: 0x0041AA1C File Offset: 0x00418C1C
		protected void SetQuestItemViewPanel()
		{
			InventoryControllerClass inventoryControllerClass;
			Profile profile;
			if (this._questsItemViewPanel == null || (inventoryControllerClass = this.ItemController as InventoryControllerClass) == null || (profile = inventoryControllerClass.Profile as Profile) == null)
			{
				return;
			}
			if (this.ItemContext.HasViewComponent(EItemViewComponent.QuestItem))
			{
				this._questsItemViewPanel.Show(profile, this.Item, (this.ItemUiContext != null) ? this.ItemUiContext.Tooltip : null);
				return;
			}
			this._questsItemViewPanel.HideGameObject();
		}

		// Token: 0x0600FB65 RID: 64357 RVA: 0x0041AAA0 File Offset: 0x00418CA0
		private void method_2()
		{
			if (!(base.gameObject == null) && !(this._iconLoader == null))
			{
				this._iconLoader.SetActive(this.gclass740_0.Sprite == null);
				this.MainImage.gameObject.SetActive(this.gclass740_0.Sprite != null && this.IsSearched);
				this.MainImage.sprite = this.gclass740_0.Sprite;
				this.MainImage.SetNativeSize();
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.rectTransform_0);
				this.UpdateScale();
				return;
			}
		}

		// Token: 0x0600FB66 RID: 64358 RVA: 0x00014C31 File Offset: 0x00012E31
		public virtual void UpdateInfo()
		{
		}

		// Token: 0x0600FB67 RID: 64359 RVA: 0x0041AB47 File Offset: 0x00418D47
		private void method_3()
		{
			if (this.ItemController == null)
			{
				return;
			}
			this.IsTeammateDogtag = !this.ItemController.CanMoveDogtag(this.Item);
			this.IsDisabledDrag.Value = this.IsTeammateDogtag;
		}

		// Token: 0x0600FB68 RID: 64360 RVA: 0x0041AB7D File Offset: 0x00418D7D
		private void method_4()
		{
			if (this.ItemController == null)
			{
				return;
			}
			this.IsDisabledDrag.Value = !this.ItemController.CanMoveCompoundItem(this.Item);
		}

		// Token: 0x0600FB69 RID: 64361 RVA: 0x0041ABA7 File Offset: 0x00418DA7
		public virtual void OnPointerDown(PointerEventData eventData)
		{
			if (!this.method_5(eventData))
			{
				return;
			}
			this.UpdateRemoveError(false);
		}

		// Token: 0x0600FB6A RID: 64362 RVA: 0x0041ABBC File Offset: 0x00418DBC
		public virtual void OnBeginDrag([NotNull] PointerEventData eventData)
		{
			if (!this.method_5(eventData))
			{
				return;
			}
			Singleton<GUISounds>.Instance.PlayItemSound(this.Item.ItemSound, EInventorySoundType.pickup, false);
			this.IsBeingDragged.Value = true;
			this.DraggedItemView = DraggedItemView.Create(this.ItemContext, this.ItemRotation, this.Examined ? Color.white : new Color(0f, 0f, 0f, 0.85f), this.ItemUiContext);
			((RectTransform)this.DraggedItemView.transform).position = base.transform.position;
			this.Container.DragStarted();
		}

		// Token: 0x0600FB6B RID: 64363 RVA: 0x0041AC68 File Offset: 0x00418E68
		private bool method_5(PointerEventData eventData)
		{
			return eventData.button == PointerEventData.InputButton.Left && this.Container.CanDrag(this.ItemContext) && this.IsSearched && !this.IsTeammateDogtag && this.RemoveError.Value == null && this.DraggedItemView == null;
		}

		// Token: 0x0600FB6C RID: 64364 RVA: 0x0041ACBC File Offset: 0x00418EBC
		public virtual void OnDrag([NotNull] PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Left || this.DraggedItemView == null)
			{
				return;
			}
			this.pointerEventData_0 = eventData;
			this.DraggedItemView.OnDrag(eventData);
			if (!this.IsInteractable)
			{
				return;
			}
			GameObject pointerEnter = eventData.pointerEnter;
			GClass2623 gclass;
			if (pointerEnter == null)
			{
				gclass = null;
			}
			else
			{
				ItemView componentInParent = pointerEnter.GetComponentInParent<ItemView>();
				gclass = ((componentInParent != null) ? componentInParent.ItemContext : null);
			}
			GClass2623 gclass2 = gclass;
			GameObject pointerEnter2 = eventData.pointerEnter;
			GInterface322 ginterface = ((pointerEnter2 != null) ? pointerEnter2.GetComponentInParent<GInterface322>() : null);
			this.DraggedItemView.UpdateTargetUnderCursor(ginterface, gclass2);
		}

		// Token: 0x0600FB6D RID: 64365 RVA: 0x0041AD3C File Offset: 0x00418F3C
		public virtual void OnEndDrag([NotNull] PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Left)
			{
				return;
			}
			GameObject pointerEnter = eventData.pointerEnter;
			GClass2623 gclass;
			if (pointerEnter == null)
			{
				gclass = null;
			}
			else
			{
				ItemView componentInParent = pointerEnter.GetComponentInParent<ItemView>();
				gclass = ((componentInParent != null) ? componentInParent.ItemContext : null);
			}
			GClass2623 gclass2 = gclass;
			if (gclass2 != null)
			{
				gclass2.InventoryError = null;
			}
			this.pointerEventData_0 = null;
			if (this.DraggedItemView == null)
			{
				return;
			}
			GClass2633 itemContext = this.DraggedItemView.ItemContext;
			this.DraggedItemView.Kill();
			global::UnityEngine.Object.DestroyImmediate(this.DraggedItemView.gameObject);
			this.DraggedItemView = null;
			this.method_6(itemContext, eventData);
		}

		// Token: 0x0600FB6E RID: 64366 RVA: 0x0041ADC7 File Offset: 0x00418FC7
		protected void OnApplicationFocus(bool hasFocus)
		{
			if (!hasFocus && this.pointerEventData_0 != null)
			{
				this.OnEndDrag(this.pointerEventData_0);
			}
		}

		// Token: 0x0600FB6F RID: 64367 RVA: 0x0041ADE0 File Offset: 0x00418FE0
		private void method_6(GClass2633 dragItemContext, PointerEventData eventData)
		{
			GClass2623 gclass;
			if (!(eventData.pointerEnter == null))
			{
				ItemView componentInParent = eventData.pointerEnter.GetComponentInParent<ItemView>();
				gclass = ((componentInParent != null) ? componentInParent.ItemContext : null);
			}
			else
			{
				gclass = null;
			}
			GClass2623 gclass2 = gclass;
			GInterface322 ginterface = ((eventData.pointerEnter == null) ? null : eventData.pointerEnter.GetComponentInParent<GInterface322>());
			dragItemContext.DragCancelled();
			bool flag = ginterface == this.Container;
			QuickSlotView quickSlotView;
			if ((quickSlotView = this.Container as QuickSlotView) != null && !flag)
			{
				quickSlotView.RemoveItemViewForced();
			}
			if (ginterface != null)
			{
				bool flag2 = true;
				if (this.Container is SlotView)
				{
					flag2 = !flag;
				}
				else if (this.Container is QuickSlotView)
				{
					flag2 = !flag && ginterface is QuickSlotView;
				}
				GStruct374 gstruct;
				if (flag2 & ginterface.CanAccept(dragItemContext, gclass2, out gstruct))
				{
					ginterface.AcceptItem(dragItemContext, gclass2).HandleExceptions();
					return;
				}
			}
			GClass2541 gclass3;
			if (gclass2 != null && (gclass3 = dragItemContext.Item as GClass2541) != null)
			{
				GClass2632 gclass4 = new GClass2632(gclass2, gclass3);
				this.ItemUiContext.GetItemContextInteractions(gclass4, null).ExecuteInteraction(EItemInfoButton.Repair);
			}
		}

		// Token: 0x0600FB70 RID: 64368 RVA: 0x0041AEE8 File Offset: 0x004190E8
		protected void Update()
		{
			if (this.pointerEventData_0 != null && !Input.GetMouseButton(0))
			{
				this.OnEndDrag(this.pointerEventData_0);
			}
			if (!this.IsSearched)
			{
				return;
			}
			if (this.IsBeingDrained.Value)
			{
				this.UpdateInfo();
			}
			if (Math.Abs(this.float_1 - this._mainImageAlpha) <= 0.01f)
			{
				return;
			}
			this.float_1 = this._mainImageAlpha;
			Color color = this.MainImage.color;
			color.a = this._mainImageAlpha;
			this.MainImage.color = color;
		}

		// Token: 0x0600FB71 RID: 64369 RVA: 0x0041AF78 File Offset: 0x00419178
		public virtual void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			this.ItemUiContext.RegisterCurrentItemContext(this.ItemContext);
			this.Highlight(true);
		}

		// Token: 0x0600FB72 RID: 64370 RVA: 0x0041AF92 File Offset: 0x00419192
		public virtual void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this.ItemUiContext.UnregisterCurrentItemContext(this.ItemContext);
			this.Highlight(false);
		}

		// Token: 0x0600FB73 RID: 64371 RVA: 0x0041AFAC File Offset: 0x004191AC
		public void Highlight(bool highlight)
		{
			this.bool_4 = highlight;
			this.UpdateColor();
		}

		// Token: 0x0600FB74 RID: 64372 RVA: 0x0041AFBB File Offset: 0x004191BB
		protected void UpdateColor()
		{
			this.ColorPanel.color = ((this.bool_4 || this.HighlightedGlobally) ? this.SelectedColor : this.BackgroundColor);
		}

		// Token: 0x0600FB75 RID: 64373 RVA: 0x0041AFE8 File Offset: 0x004191E8
		public void SetBeingExaminedState(GEventArgs6 activeEvent)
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

		// Token: 0x0600FB76 RID: 64374 RVA: 0x0041B034 File Offset: 0x00419234
		public void SetLoadMagazineStatus(GEventArgs7 activeEvent)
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

		// Token: 0x0600FB77 RID: 64375 RVA: 0x0041B080 File Offset: 0x00419280
		public void SetUnloadMagazineStatus(GEventArgs8 activeEvent)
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

		// Token: 0x0600FB78 RID: 64376 RVA: 0x0041B0CF File Offset: 0x004192CF
		protected void SetInventoryCheckMagazineStatus(float time, bool value)
		{
			this.IsBeingLoadedMagazine.Value = value;
			if (value)
			{
				this.Animator.StartLoading(time, 1, 0);
				return;
			}
			this.Animator.StopLoading();
		}

		// Token: 0x0600FB79 RID: 64377 RVA: 0x0041B0FA File Offset: 0x004192FA
		public void SetLoadAmmoStatus(GEventArgs1 activeEvent)
		{
			this.IsBeingLoadedAmmo.Value = activeEvent.Status == CommandStatus.Begin;
		}

		// Token: 0x0600FB7A RID: 64378 RVA: 0x0041B110 File Offset: 0x00419310
		void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
		{
			bool flag = false;
			if (eventData.button == PointerEventData.InputButton.Left)
			{
				double utcNowUnix = GClass1190.UtcNowUnix;
				if (utcNowUnix - this.double_0 < 0.30000001192092896)
				{
					flag = true;
					this.double_0 = 0.0;
				}
				else
				{
					this.double_0 = utcNowUnix;
				}
			}
			this.OnClick(eventData.button, eventData.pressPosition, flag);
		}

		// Token: 0x0600FB7B RID: 64379 RVA: 0x0041B170 File Offset: 0x00419370
		protected virtual void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
		{
			if (this.ItemUiContext == null || !this.IsSearched)
			{
				return;
			}
			bool flag = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
			bool flag2 = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
			bool flag3 = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
			GClass2817<EItemInfoButton> newContextInteractions = this.NewContextInteractions;
			switch (button)
			{
			case PointerEventData.InputButton.Left:
			{
				if (!flag && !flag3 && doubleClick)
				{
					bool flag4 = this.ItemController is Player.PlayerInventoryController;
					bool flag5;
					switch (Singleton<SharedGameSettingsClass>.Instance.Game.Settings.ItemQuickUseMode.Value)
					{
					case GClass878.EItemQuickUseMode.Disabled:
						flag5 = false;
						break;
					case GClass878.EItemQuickUseMode.InRaidOnly:
						flag5 = flag4;
						break;
					case GClass878.EItemQuickUseMode.InRaidAndInLobby:
						flag5 = true;
						break;
					default:
						throw new ArgumentOutOfRangeException();
					}
					if ((this.Item is FoodClass || this.Item is MedsClass) && flag5)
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
						if (newContextInteractions.IsInteractionAvailable(EItemInfoButton.Equip))
						{
							this.ItemUiContext.QuickEquip(this.Item).HandleExceptions();
						}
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
				GStruct374 gstruct = (flag ? this.ItemUiContext.QuickFindAppropriatePlace(this.ItemContext, this.ItemController, false, true, true) : this.ItemUiContext.QuickMoveToSortingTable(this.Item, true));
				if (gstruct.Failed || !this.ItemController.CanExecute(gstruct.Value))
				{
					return;
				}
				GInterface277 ginterface;
				if ((ginterface = gstruct.Value as GInterface277) != null && ginterface.ItemsDestroyRequired)
				{
					NotificationManagerClass.DisplayWarningNotification(new GClass3045(this.Item, ginterface.ItemsToDestroy).GetLocalizedDescription(), ENotificationDurationType.Default);
					return;
				}
				string itemSound = this.Item.ItemSound;
				this.ItemController.RunNetworkTransaction(gstruct.Value, null);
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

		// Token: 0x0600FB7C RID: 64380 RVA: 0x0041B408 File Offset: 0x00419608
		protected bool ExecuteMiddleClick()
		{
			if (this.Item.CurrentAddress == null)
			{
				return false;
			}
			GClass2817<EItemInfoButton> newContextInteractions = this.NewContextInteractions;
			return newContextInteractions.ExecuteInteraction(EItemInfoButton.Examine) || newContextInteractions.ExecuteInteraction(EItemInfoButton.Fold) || newContextInteractions.ExecuteInteraction(EItemInfoButton.Unfold) || newContextInteractions.ExecuteInteraction(EItemInfoButton.TurnOn) || newContextInteractions.ExecuteInteraction(EItemInfoButton.TurnOff);
		}

		// Token: 0x0600FB7D RID: 64381 RVA: 0x0041B45D File Offset: 0x0041965D
		protected void ShowContextMenu(Vector2 position)
		{
			this.ItemUiContext.ShowContextMenu(this.ItemContext, position);
		}

		// Token: 0x0600FB7E RID: 64382 RVA: 0x0041B474 File Offset: 0x00419674
		protected virtual void UpdateScale()
		{
			if (!this.MainImage.gameObject.activeSelf)
			{
				return;
			}
			if (this.nullable_0 != null)
			{
				Vector2 sizeDelta = this.MainImage.rectTransform.sizeDelta;
				float num = this.nullable_0.Value.x / sizeDelta.x;
				float num2 = this.nullable_0.Value.y / sizeDelta.y;
				float num3 = ((num <= 1f || num2 <= 1f) ? Mathf.Min(num, num2) : 1f);
				this.MainImage.rectTransform.localScale = new Vector3(num3, num3, 1f);
				return;
			}
			this.MainImage.rectTransform.localScale = Vector3.one;
		}

		// Token: 0x0600FB7F RID: 64383 RVA: 0x0041B534 File Offset: 0x00419734
		protected static EBoundItem? GetBindingForAddress([CanBeNull] GInterface264 inventoryOwner, ItemAddress address)
		{
			ItemView.Class2811 @class = new ItemView.Class2811();
			@class.address = address;
			if (inventoryOwner == null)
			{
				return null;
			}
			if (!(@class.address is GClass2578))
			{
				return null;
			}
			KeyValuePair<EBoundItem, Slot> keyValuePair = inventoryOwner.FastAccess.BoundCells.FirstOrDefault<KeyValuePair<EBoundItem, Slot>>(new Func<KeyValuePair<EBoundItem, Slot>, bool>(@class.method_0));
			if (keyValuePair.Value != null)
			{
				return new EBoundItem?(keyValuePair.Key);
			}
			TraderControllerClass traderControllerClass;
			Slot slot;
			if ((traderControllerClass = inventoryOwner as TraderControllerClass) != null && (slot = @class.address.Container as Slot) != null)
			{
				return ItemView.GetBindingForItem(traderControllerClass, slot.ContainedItem);
			}
			return null;
		}

		// Token: 0x0600FB80 RID: 64384 RVA: 0x0041B5DC File Offset: 0x004197DC
		protected static EBoundItem? GetBindingForItem([CanBeNull] TraderControllerClass itemController, Item item)
		{
			ItemView.Class2812 @class = new ItemView.Class2812();
			@class.item = item;
			InventoryControllerClass inventoryControllerClass;
			if ((inventoryControllerClass = itemController as InventoryControllerClass) == null)
			{
				return null;
			}
			EBoundItem eboundItem;
			Item item2;
			inventoryControllerClass.FastAccess.BoundItems.FirstOrDefault<KeyValuePair<EBoundItem, Item>>(new Func<KeyValuePair<EBoundItem, Item>, bool>(@class.method_0)).Deconstruct<EBoundItem, Item>(out eboundItem, out item2);
			EBoundItem eboundItem2 = eboundItem;
			if (item2 != null)
			{
				return new EBoundItem?(eboundItem2);
			}
			return null;
		}

		// Token: 0x0600FB81 RID: 64385 RVA: 0x0041B648 File Offset: 0x00419848
		public virtual void Kill()
		{
			base.gameObject.SetActive(false);
			if (this.nullable_1 != null)
			{
				this.BorderColor = this.nullable_1.Value;
			}
			this.CompositeDisposable.Dispose();
			this.Animator.Stop();
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.action_0 = null;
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
			GClass2623 itemContext = this.ItemContext;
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

		// Token: 0x0600FB82 RID: 64386 RVA: 0x0041B750 File Offset: 0x00419950
		void IDisposable.Dispose()
		{
			this.Kill();
		}

		// Token: 0x0600FB85 RID: 64389 RVA: 0x0041B830 File Offset: 0x00419A30
		[CompilerGenerated]
		private void method_7()
		{
			this.ItemContext.OnUpdate -= this.UpdateInfo;
			this.ItemContext.OnDragStateChange -= this.method_1;
			this.ItemContext.OnCheckAccept -= this.CheckAcceptHandler;
		}

		// Token: 0x0600FB86 RID: 64390 RVA: 0x0041B884 File Offset: 0x00419A84
		[CompilerGenerated]
		private void method_8(bool drained)
		{
			this._drainLoader.SetActive(drained);
		}

		// Token: 0x0600FB87 RID: 64391 RVA: 0x0041B892 File Offset: 0x00419A92
		[CompilerGenerated]
		private void method_9(float transparency)
		{
			this.CanvasGroup.alpha = transparency;
		}

		// Token: 0x0600FB88 RID: 64392 RVA: 0x0041B8A0 File Offset: 0x00419AA0
		[CompilerGenerated]
		private void method_10(bool isInteractive)
		{
			this.CanvasGroup.blocksRaycasts = isInteractive;
		}

		// Token: 0x0600FB89 RID: 64393 RVA: 0x0041B8AE File Offset: 0x00419AAE
		[CompilerGenerated]
		private void method_11()
		{
			this.ItemUiContext.UnregisterView(this.ItemContext);
		}

		// Token: 0x0400DC11 RID: 56337
		protected const int HIGHLIGHT_ALPHA = 50;

		// Token: 0x0400DC12 RID: 56338
		protected const int BACKGROUND_ALPHA = 77;

		// Token: 0x0400DC13 RID: 56339
		private const float float_0 = 0.3f;

		// Token: 0x0400DC14 RID: 56340
		[SerializeField]
		protected ItemViewAnimation Animator;

		// Token: 0x0400DC15 RID: 56341
		[SerializeField]
		protected Image MainImage;

		// Token: 0x0400DC16 RID: 56342
		[SerializeField]
		protected Image ColorPanel;

		// Token: 0x0400DC17 RID: 56343
		[SerializeField]
		private Image _border;

		// Token: 0x0400DC18 RID: 56344
		[SerializeField]
		private GameObject _drainLoader;

		// Token: 0x0400DC19 RID: 56345
		[SerializeField]
		private GameObject _iconLoader;

		// Token: 0x0400DC1A RID: 56346
		[SerializeField]
		protected CanvasGroup CanvasGroup;

		// Token: 0x0400DC1B RID: 56347
		[SerializeField]
		private QuestItemViewPanel _questsItemViewPanel;

		// Token: 0x0400DC1C RID: 56348
		[SerializeField]
		protected GameObject InsuredItemBorder;

		// Token: 0x0400DC1D RID: 56349
		[SerializeField]
		protected GameObject InsuredIcon;

		// Token: 0x0400DC1E RID: 56350
		[SerializeField]
		protected Image RepairBuffIcon;

		// Token: 0x0400DC1F RID: 56351
		[SerializeField]
		protected HoverTrigger HoverTrigger;

		// Token: 0x0400DC20 RID: 56352
		[SerializeField]
		private float _mainImageAlpha;

		// Token: 0x0400DC21 RID: 56353
		public static readonly Color DefaultSelectedColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 77);

		// Token: 0x0400DC22 RID: 56354
		protected Color SelectedColor = ItemView.DefaultSelectedColor;

		// Token: 0x0400DC23 RID: 56355
		[CompilerGenerated]
		private readonly BindableState<bool> gclass3096_0;

		// Token: 0x0400DC24 RID: 56356
		[CompilerGenerated]
		private readonly BindableState<bool> gclass3096_1;

		// Token: 0x0400DC25 RID: 56357
		[CompilerGenerated]
		private readonly BindableState<bool> gclass3096_2;

		// Token: 0x0400DC26 RID: 56358
		[CompilerGenerated]
		private readonly BindableState<bool> gclass3096_3;

		// Token: 0x0400DC27 RID: 56359
		[CompilerGenerated]
		private readonly BindableState<bool> gclass3096_4;

		// Token: 0x0400DC28 RID: 56360
		[CompilerGenerated]
		private readonly BindableState<bool> gclass3096_5;

		// Token: 0x0400DC29 RID: 56361
		[CompilerGenerated]
		private readonly BindableState<bool> gclass3096_6;

		// Token: 0x0400DC2A RID: 56362
		[CompilerGenerated]
		private readonly BindableState<bool> gclass3096_7;

		// Token: 0x0400DC2B RID: 56363
		[CompilerGenerated]
		private readonly BindableState<bool> gclass3096_8;

		// Token: 0x0400DC2C RID: 56364
		[CompilerGenerated]
		private readonly BindableState<bool> gclass3096_9;

		// Token: 0x0400DC2D RID: 56365
		[CompilerGenerated]
		private readonly BindableState<bool> gclass3096_10;

		// Token: 0x0400DC2E RID: 56366
		[CompilerGenerated]
		private readonly BindableState<Error> gclass3096_11;

		// Token: 0x0400DC2F RID: 56367
		public GInterface322 Container;

		// Token: 0x0400DC30 RID: 56368
		private bool bool_3 = true;

		// Token: 0x0400DC31 RID: 56369
		public bool IsConflicting;

		// Token: 0x0400DC32 RID: 56370
		protected ItemUiContext ItemUiContext;

		// Token: 0x0400DC33 RID: 56371
		private IBindable<bool> ibindable_0;

		// Token: 0x0400DC34 RID: 56372
		private IBindable<bool> ibindable_1;

		// Token: 0x0400DC35 RID: 56373
		protected IBindable<bool> IsInteractive;

		// Token: 0x0400DC36 RID: 56374
		private bool bool_4;

		// Token: 0x0400DC37 RID: 56375
		protected bool HighlightedGlobally;

		// Token: 0x0400DC38 RID: 56376
		protected bool IsKilled;

		// Token: 0x0400DC39 RID: 56377
		protected ItemRotation _itemRotation;

		// Token: 0x0400DC3A RID: 56378
		protected Color OriginalBackgroundColor;

		// Token: 0x0400DC3B RID: 56379
		protected Color BackgroundColor;

		// Token: 0x0400DC3C RID: 56380
		protected TraderControllerClass ItemController;

		// Token: 0x0400DC3D RID: 56381
		protected IItemOwner ItemOwner;

		// Token: 0x0400DC3E RID: 56382
		protected bool IsTeammateDogtag;

		// Token: 0x0400DC3F RID: 56383
		private float float_1;

		// Token: 0x0400DC40 RID: 56384
		private double double_0;

		// Token: 0x0400DC41 RID: 56385
		private RectTransform rectTransform_0;

		// Token: 0x0400DC42 RID: 56386
		protected readonly GClass687 CompositeDisposable = new GClass687();

		// Token: 0x0400DC43 RID: 56387
		private GClass740 gclass740_0;

		// Token: 0x0400DC44 RID: 56388
		private Vector2? nullable_0;

		// Token: 0x0400DC45 RID: 56389
		private Action action_0;

		// Token: 0x0400DC46 RID: 56390
		private PointerEventData pointerEventData_0;

		// Token: 0x0400DC47 RID: 56391
		private Color? nullable_1;

		// Token: 0x0400DC48 RID: 56392
		[CompilerGenerated]
		private GClass2623 gclass2623_0;

		// Token: 0x0400DC49 RID: 56393
		[CompilerGenerated]
		private Item item_0;

		// Token: 0x0400DC4A RID: 56394
		[CompilerGenerated]
		private DraggedItemView draggedItemView_0;

		// Token: 0x02002B13 RID: 11027
		[CompilerGenerated]
		[Serializable]
		private sealed class Class2810
		{
			// Token: 0x0600FB8C RID: 64396 RVA: 0x0041B8CD File Offset: 0x00419ACD
			internal float method_0(bool filtered, bool dragDisabled, Error removeError)
			{
				if (!filtered && !dragDisabled && (removeError == null || removeError is Slot.GClass3038))
				{
					return 1f;
				}
				return 0.25f;
			}

			// Token: 0x0600FB8D RID: 64397 RVA: 0x0041B8EA File Offset: 0x00419AEA
			internal bool method_1(bool dragged, bool removed)
			{
				return !dragged && !removed;
			}

			// Token: 0x0600FB8E RID: 64398 RVA: 0x0041B8F5 File Offset: 0x00419AF5
			internal bool method_2(bool added, bool removed, bool examined, bool loaded)
			{
				return added || removed || examined || loaded;
			}

			// Token: 0x0600FB8F RID: 64399 RVA: 0x0041B8FF File Offset: 0x00419AFF
			internal bool method_3(bool filtered, bool dragged, bool added, bool drained, bool removed, bool searched, bool loadAmmo)
			{
				return !filtered && !dragged && !added && !drained && !removed && !searched && !loadAmmo;
			}

			// Token: 0x0400DC4B RID: 56395
			public static readonly ItemView.Class2810 class2810_0 = new ItemView.Class2810();

			// Token: 0x0400DC4C RID: 56396
			public static Func<bool, bool, Error, float> func_0;

			// Token: 0x0400DC4D RID: 56397
			public static Func<bool, bool, bool> func_1;

			// Token: 0x0400DC4E RID: 56398
			public static Func<bool, bool, bool, bool, bool> func_2;

			// Token: 0x0400DC4F RID: 56399
			public static Func<bool, bool, bool, bool, bool, bool, bool, bool> func_3;
		}

		// Token: 0x02002B14 RID: 11028
		[CompilerGenerated]
		private sealed class Class2811
		{
			// Token: 0x0600FB91 RID: 64401 RVA: 0x0041B91D File Offset: 0x00419B1D
			internal bool method_0(KeyValuePair<EBoundItem, Slot> pair)
			{
				return pair.Value == ((GClass2578)this.address).Slot;
			}

			// Token: 0x0400DC50 RID: 56400
			public ItemAddress address;
		}

		// Token: 0x02002B15 RID: 11029
		[CompilerGenerated]
		private sealed class Class2812
		{
			// Token: 0x0600FB93 RID: 64403 RVA: 0x0041B938 File Offset: 0x00419B38
			internal bool method_0(KeyValuePair<EBoundItem, Item> pair)
			{
				return pair.Value == this.item;
			}

			// Token: 0x0400DC51 RID: 56401
			public Item item;
		}
	}
}

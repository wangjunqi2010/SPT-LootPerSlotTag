using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.UI.Insurance;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02001FF2 RID: 8178
	public class SlotView : UIElement, IContainerView, IAddHandler, IItemRelatedView, IRemoveHandler, ISetInHandsHandler, IRemoveFromHandsHandler
	{
		// Token: 0x1400043B RID: 1083
		// (add) Token: 0x0600FE5B RID: 65115 RVA: 0x00607084 File Offset: 0x00605284
		// (remove) Token: 0x0600FE5C RID: 65116 RVA: 0x006070BC File Offset: 0x006052BC
		public event Action<DragItemContext> OnItemHover
		{
			[CompilerGenerated]
			add
			{
				Action<DragItemContext> action = this._onItemHover;
				Action<DragItemContext> action2;
				do
				{
					action2 = action;
					Action<DragItemContext> action3 = (Action<DragItemContext>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<DragItemContext>>(ref this._onItemHover, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<DragItemContext> action = this._onItemHover;
				Action<DragItemContext> action2;
				do
				{
					action2 = action;
					Action<DragItemContext> action3 = (Action<DragItemContext>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<DragItemContext>>(ref this._onItemHover, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400043C RID: 1084
		// (add) Token: 0x0600FE5D RID: 65117 RVA: 0x006070F4 File Offset: 0x006052F4
		// (remove) Token: 0x0600FE5E RID: 65118 RVA: 0x0060712C File Offset: 0x0060532C
		public event Action OnDragStarted
		{
			[CompilerGenerated]
			add
			{
				Action action = this._onDragStarted;
				Action action2;
				do
				{
					action2 = action;
					Action action3 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this._onDragStarted, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this._onDragStarted;
				Action action2;
				do
				{
					action2 = action;
					Action action3 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this._onDragStarted, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400043D RID: 1085
		// (add) Token: 0x0600FE5F RID: 65119 RVA: 0x00607164 File Offset: 0x00605364
		// (remove) Token: 0x0600FE60 RID: 65120 RVA: 0x0060719C File Offset: 0x0060539C
		public event Action OnDragCancelled
		{
			[CompilerGenerated]
			add
			{
				Action action = this._onDragCancelled;
				Action action2;
				do
				{
					action2 = action;
					Action action3 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this._onDragCancelled, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this._onDragCancelled;
				Action action2;
				do
				{
					action2 = action;
					Action action3 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this._onDragCancelled, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17002A45 RID: 10821
		// (get) Token: 0x0600FE61 RID: 65121 RVA: 0x002242E5 File Offset: 0x002224E5
		// (set) Token: 0x0600FE62 RID: 65122 RVA: 0x002242ED File Offset: 0x002224ED
		public ItemContext ParentItemContext { get; set; }

		// Token: 0x17002A46 RID: 10822
		// (get) Token: 0x0600FE63 RID: 65123 RVA: 0x002242F6 File Offset: 0x002224F6
		// (set) Token: 0x0600FE64 RID: 65124 RVA: 0x002242FE File Offset: 0x002224FE
		public Slot Slot { get; set; }

		// Token: 0x0600FE65 RID: 65125 RVA: 0x006071D4 File Offset: 0x006053D4
		public void Start()
		{
			if (this._emptyBorder != null)
			{
				this._emptyBorderColor = this._emptyBorder.color;
			}
			if (this.FullBorder != null)
			{
				this._fullBorderColor = this.FullBorder.color;
			}
			if (this._selectedBorder != null)
			{
				this._selectedBorderColor = this._selectedBorder.color;
			}
		}

		// Token: 0x0600FE66 RID: 65126 RVA: 0x00607240 File Offset: 0x00605440
		public virtual void Show(Slot slot, ItemContext parentItemContext, ItemController itemController, ItemUiContext itemUiContext, SkillManager skills, InsuranceCompany insurance, bool canClickOnHeader = false)
		{
			this._isOpen = true;
			base.ShowGameObject();
			this.Slot = slot;
			this.ParentItemContext = parentItemContext;
			this.Skills = skills;
			this.InsuranceCompany = insurance;
			this.ItemOwner = slot.ParentItem.Owner;
			this.ItemController = itemController;
			this.ItemUiContext = itemUiContext;
			this.HighlightedGlobally = false;
			if (this._headerText != null)
			{
				this._headerText.text = slot.ID.Localized(null).ToUpper();
			}
			base.name = slot.ID + " Slot";
			this.ParentItemContext.OnInventoryError += this.InventoryErrorHandler;
			this.ParentItemContext.OnCheckAccept += this.CheckAcceptHandler;
			this._itemContextUnbind = new Action(this.CG_Show);
			bool flag = canClickOnHeader && this.Slot.ID != EquipmentSlot.Pockets.ToStringNoBox<EquipmentSlot>();
			if (this._slotHeader != null)
			{
				this._slotHeader.Show(slot, flag);
				this._slotHeader.OnSelected += this.HeaderClickHandler;
				this.UI.AddDisposable(new Action(this.CG_Show1));
			}
			if (this.Slot.ContainedItem != null)
			{
				this._slotPlace.gameObject.SetActive(!this.Slot.ContainedItem.NotShownInSlot);
				if (!this.Slot.ContainedItem.NotShownInSlot)
				{
					this.CreateItemView(this.Slot.ContainedItem, null);
				}
			}
			else
			{
				this.SetSlotGraphics(false, false);
			}
			if (this.ItemOwner == null)
			{
				return;
			}
			this.ItemOwner.RegisterView(this);
			if (this.ItemController != this.ItemOwner)
			{
				ItemController itemController2 = this.ItemController;
				if (itemController2 != null)
				{
					itemController2.RegisterView(this);
				}
			}
			foreach (ItemEventArgs e in this.ItemOwner.SelectEvents(null))
			{
				AddItemEventArgs e2 = e as AddItemEventArgs;
				if (e2 == null)
				{
					RemoveItemEventArgs e3 = e as RemoveItemEventArgs;
					if (e3 == null)
					{
						DrainItemEventArgs e4 = e as DrainItemEventArgs;
						if (e4 == null)
						{
							ExamineItemEventArgs e5 = e as ExamineItemEventArgs;
							if (e5 == null)
							{
								LoadMagazineEventArgs e6 = e as LoadMagazineEventArgs;
								if (e6 == null)
								{
									UnloadMagazineEventArgs e7 = e as UnloadMagazineEventArgs;
									if (e7 != null && this.ItemView != null && e7.FromItem == this.ItemView.Item)
									{
										this.ItemView.SetUnloadMagazineStatus(e7);
									}
								}
								else if (!(this.ItemView == null))
								{
									LoadMagazineEventArgs e8 = e6;
									if (e8.TargetItem == this.ItemView.Item)
									{
										this.ItemView.SetLoadMagazineStatus(e8);
									}
									else
									{
										LoadMagazineEventArgs e9 = e6;
										if (e9.Item == this.ItemView.Item)
										{
											this.ItemView.SetLoadAmmoStatus(e9);
										}
									}
								}
							}
							else if (this.ItemView != null && e5.Item == this.ItemView.Item)
							{
								this.ItemView.SetBeingExaminedState(e5);
							}
						}
						else if (this.ItemView != null && e4.Item == this.ItemView.Item)
						{
							this.ItemView.IsBeingDrained.Value = true;
						}
					}
					else if (e3.From.Container == this.Slot)
					{
						RemoveItemEventArgs e10 = e3;
						if (this.ItemView == null)
						{
							this.CreateItemView(e10.Item, null);
						}
						this.ItemView.IsBeingRemoved.Value = true;
					}
				}
				else if (e2.To.Container == this.Slot)
				{
					AddItemEventArgs e11 = e2;
					if (this.ItemView == null)
					{
						this.CreateItemView(e11.Item, e11.To.GetOwnerOrNull());
					}
					this.ItemView.IsBeingAdded.Value = true;
				}
			}
		}

		// Token: 0x0600FE67 RID: 65127 RVA: 0x00607674 File Offset: 0x00605874
		public void HeaderClickHandler(bool selected)
		{
			WindowContext equipWindowContext = this._equipWindowContext;
			if (equipWindowContext != null)
			{
				equipWindowContext.Close();
			}
			if (!selected)
			{
				return;
			}
			Vector2 vector = this._slotPlace.RectTransform().GetGlobalBounds().max.Ceil();
			this._equipWindowContext = this.ItemUiContext.ShowEquipItemWindow(this.Slot, vector);
			if (this._equipWindowContext != null)
			{
				this._equipWindowContext.OnClose += this.CG_HeaderClickHandler;
				return;
			}
			this.CG_HeaderClickHandler();
		}

		// Token: 0x0600FE68 RID: 65128 RVA: 0x00224307 File Offset: 0x00222507
		public virtual ItemView CreateItemViewKernel(Item item, IItemOwner itemOwner)
		{
			return this.ItemUiContext.CreateSlotItemView(item, this.ParentItemContext, this.ItemController, itemOwner, this.Skills);
		}

		// Token: 0x0600FE69 RID: 65129 RVA: 0x00224328 File Offset: 0x00222528
		public void SetSlotBackImage([CanBeNull] Sprite sprite)
		{
			this.CachedSprite = sprite;
			this.SlotBackImage.sprite = sprite;
			this.SlotBackImage.SetNativeSize();
		}

		// Token: 0x0600FE6A RID: 65130 RVA: 0x006076F8 File Offset: 0x006058F8
		void IAddHandler.OnItemAdded(AddItemEventArgs eventArgs)
		{
			SlotItemAddress slotItemAddress = eventArgs.To as SlotItemAddress;
			if (slotItemAddress != null && slotItemAddress.Slot == this.Slot)
			{
				this.OnAddToSlot(eventArgs.Item, eventArgs);
			}
		}

		// Token: 0x0600FE6B RID: 65131 RVA: 0x00607730 File Offset: 0x00605930
		void IRemoveHandler.OnItemRemoved(RemoveItemEventArgs eventArgs)
		{
			SlotItemAddress slotItemAddress = eventArgs.From as SlotItemAddress;
			if (slotItemAddress != null && slotItemAddress.Slot == this.Slot)
			{
				this.OnRemoveFromSlot(eventArgs.Item, eventArgs);
			}
		}

		// Token: 0x0600FE6C RID: 65132 RVA: 0x00607768 File Offset: 0x00605968
		public virtual void SetupItemView(Item item)
		{
			if (base.gameObject.activeInHierarchy)
			{
				base.StartCoroutine(this.SetItemScale());
			}
			this.ScaleItem(this._slotPlace.rect.size);
			bool flag = true;
			InventoryController inventoryController = this.ItemController as InventoryController;
			this.SetSlotGraphics(flag, inventoryController != null && inventoryController.ItemInHands == item);
		}

		// Token: 0x0600FE6D RID: 65133 RVA: 0x00224348 File Offset: 0x00222548
		public void CheckAcceptHandler(DragItemContext dragItemContext)
		{
			if (this.Slot == null)
			{
				return;
			}
			if (dragItemContext == null)
			{
				if (this.HighlightedGlobally)
				{
					this.HighlightedGlobally = false;
					this.DisableHighlightSilent();
					return;
				}
			}
			else if (this.Slot.ContainedItem == null)
			{
				this.HighlightItemViewPosition(dragItemContext, null, true);
			}
		}

		// Token: 0x0600FE6E RID: 65134 RVA: 0x006077CC File Offset: 0x006059CC
		public void InventoryErrorHandler(InventoryError error)
		{
			Slot.ConflictingSlotBlockedError conflictingSlotBlockedError = error as Slot.ConflictingSlotBlockedError;
			List<Slot> list;
			if (conflictingSlotBlockedError == null)
			{
				Slot.SlotBlockedError slotBlockedError = error as Slot.SlotBlockedError;
				list = ((slotBlockedError != null) ? slotBlockedError.Slot.BlockerSlots : null);
			}
			else
			{
				(list = new List<Slot>()).Add(conflictingSlotBlockedError.ConflictingSlot);
			}
			List<Slot> list2 = list;
			if (this.ItemView == null)
			{
				return;
			}
			bool flag = list2 != null && list2.Contains(this.Slot);
			if (this.ItemView.IsConflicting == flag)
			{
				return;
			}
			this.ItemView.IsConflicting = flag;
			this.ItemView.UpdateInfo();
		}

		// Token: 0x0600FE6F RID: 65135 RVA: 0x00224382 File Offset: 0x00222582
		public IEnumerator SetItemScale()
		{
			SlotView.CG_SetItemScale cg_SetItemScale = new SlotView.CG_SetItemScale(0);
			cg_SetItemScale.slotView_0 = this;
			return cg_SetItemScale;
		}

		// Token: 0x0600FE70 RID: 65136 RVA: 0x00607858 File Offset: 0x00605A58
		public void CreateItemView(Item item, IItemOwner itemOwner = null)
		{
			if (this.ItemView != null)
			{
				Debug.LogWarning("Something might've gone wrong. ItemView already exists in this SlotView and will be recreated.");
				this.ItemView.Kill();
			}
			this.ItemView = this.CreateItemViewKernel(item, itemOwner);
			this.ItemView.Container = this;
			this.ItemView.transform.SetParent(this._slotPlace);
			if (this.SearchIcon != null)
			{
				this.SearchIcon.transform.SetAsLastSibling();
			}
			this.ItemView.UpdateRemoveError(true);
			RectTransform rectTransform = (RectTransform)this.ItemView.transform;
			rectTransform.localPosition = Vector3.zero;
			rectTransform.localScale = Vector3.one;
			rectTransform.anchorMin = new Vector2(0f, 0f);
			rectTransform.anchorMax = new Vector2(1f, 1f);
			rectTransform.anchoredPosition = Vector2.zero;
			rectTransform.pivot = Vector2.zero;
			rectTransform.anchoredPosition = Vector2.zero;
			rectTransform.sizeDelta = Vector2.zero;
			this.SetupItemView(item);
		}

		// Token: 0x0600FE71 RID: 65137 RVA: 0x00607964 File Offset: 0x00605B64
		public virtual void OnAddToSlot(Item item, AddItemEventArgs args)
		{
			switch (args.Status)
			{
			case CommandStatus.Begin:
				this.CreateItemView(item, args.To.GetOwnerOrNull());
				this.ItemView.IsBeingAdded.Value = true;
				return;
			case CommandStatus.Succeed:
				this.ItemView.IsBeingAdded.Value = false;
				return;
			case CommandStatus.Failed:
				this.RemoveItemView();
				return;
			default:
				return;
			}
		}

		// Token: 0x0600FE72 RID: 65138 RVA: 0x00224391 File Offset: 0x00222591
		public void RemoveItemView()
		{
			if (this.ItemView != null)
			{
				this.ItemView.Kill();
				this.ItemView = null;
			}
			this.SetSlotGraphics(false, false);
		}

		// Token: 0x0600FE73 RID: 65139 RVA: 0x006079C8 File Offset: 0x00605BC8
		public virtual void OnRemoveFromSlot(Item item, RemoveItemEventArgs args)
		{
			switch (args.Status)
			{
			case CommandStatus.Begin:
				if (this.ItemView != null)
				{
					this.ItemView.IsBeingRemoved.Value = true;
					return;
				}
				break;
			case CommandStatus.Succeed:
				this.RemoveItemView();
				return;
			case CommandStatus.Failed:
				this.ItemView.IsBeingRemoved.Value = false;
				this.DragCancelled();
				break;
			default:
				return;
			}
		}

		// Token: 0x0600FE74 RID: 65140 RVA: 0x002243BB File Offset: 0x002225BB
		void ISetInHandsHandler.OnSetInHands(SetInHandsEventArgs eventArgs)
		{
			if (eventArgs.Item != this.Slot.ContainedItem)
			{
				return;
			}
			if (eventArgs.Status == CommandStatus.Succeed)
			{
				this.SetSlotGraphics(true, true);
			}
		}

		// Token: 0x0600FE75 RID: 65141 RVA: 0x002243E2 File Offset: 0x002225E2
		void IRemoveFromHandsHandler.OnRemoveFromHands(RemoveFromHandsEventArgs eventArgs)
		{
			if (eventArgs.Item != this.Slot.ContainedItem)
			{
				return;
			}
			if (eventArgs.Status == CommandStatus.Succeed)
			{
				this.SetSlotGraphics(true, false);
			}
		}

		// Token: 0x0600FE76 RID: 65142 RVA: 0x00224409 File Offset: 0x00222609
		public void ScaleItem(Vector2 size)
		{
			if (this.ItemView != null)
			{
				this.ItemView.IconScale = new Vector2?(size);
			}
		}

		// Token: 0x0600FE77 RID: 65143 RVA: 0x00607A30 File Offset: 0x00605C30
		public void SetSlotGraphics(bool fullSlot, bool selected)
		{
			if (this._emptyBorder != null && this.FullBorder != null)
			{
				this._emptyBorder.gameObject.SetActive(!fullSlot);
				this.FullBorder.gameObject.SetActive(fullSlot && !selected);
				if (this._selectedBorder != null)
				{
					this._selectedBorder.gameObject.SetActive(fullSlot && selected);
				}
				if (this._selectedCorner != null)
				{
					this._selectedCorner.gameObject.SetActive(fullSlot && selected);
				}
			}
			if (this._slotBackground != null)
			{
				this._slotBackground.gameObject.SetActive(!fullSlot);
			}
			if (this.SlotBackImage != null)
			{
				this.SlotBackImage.gameObject.SetActive(!fullSlot);
			}
		}

		// Token: 0x0600FE78 RID: 65144 RVA: 0x00607B10 File Offset: 0x00605D10
		public bool CanAccept(DragItemContext itemContext, ItemContext targetItemContext, out OperationResult operation)
		{
			bool flag;
			if (targetItemContext == null)
			{
				ItemContext parentItemContext = this.ParentItemContext;
				flag = parentItemContext == null || parentItemContext.ModificationAvailable;
			}
			else
			{
				flag = targetItemContext.ModificationAvailable;
			}
			if (!flag)
			{
				operation = new Grid.ModificationUnavailable(this.Slot);
				return false;
			}
			return itemContext.CanAccept(this.Slot, this.ItemController, out operation, true);
		}

		// Token: 0x0600FE79 RID: 65145 RVA: 0x00607B68 File Offset: 0x00605D68
		public void HighlightItemViewPosition(DragItemContext itemContext, ItemContext targetItemContext, bool preview)
		{
			if (this.Slot == null)
			{
				return;
			}
			if (preview && this.ItemView != null && !this.ItemView.ItemContext.IsPreviewHighlightAvailable)
			{
				return;
			}
			OperationResult operationResult;
			bool flag = this.CanAccept(itemContext, targetItemContext, out operationResult) || (preview && operationResult.Error is PlayerIsBusyError);
			if (preview && !flag)
			{
				return;
			}
			InventoryError inventoryError = operationResult.Error as InventoryError;
			Color color = (flag ? SlotView._validMoveColor : SlotView.GetHighlightColor(operationResult));
			if (!preview)
			{
				Action<DragItemContext> onItemHover = this._onItemHover;
				if (onItemHover != null)
				{
					onItemHover(itemContext);
				}
				if (inventoryError != null)
				{
					this.ParentItemContext.InventoryError = inventoryError;
				}
				if (!(inventoryError is ItemNotApplicable) && !(inventoryError is CannotApplyItemError) && !(inventoryError is ItemManipulator.ItemAlreadyThereError) && !(inventoryError is NoPossibleActionsError))
				{
					ItemManipulator.MalfunctionError malfunctionError = inventoryError as ItemManipulator.MalfunctionError;
					if (malfunctionError == null)
					{
						if (inventoryError != null)
						{
							InventoryError inventoryError2 = inventoryError;
							this.ItemUiContext.Tooltip.ShowInventoryError(inventoryError2);
						}
					}
					else
					{
						IMalfunctionController malfunctionController = this.ItemController as IMalfunctionController;
						if (malfunctionController != null && !malfunctionController.HasKnownMalfunction(malfunctionError.Weapon))
						{
							malfunctionController.ExamineMalfunction(malfunctionError.Weapon, false);
						}
						this.ItemUiContext.Tooltip.ShowInventoryError(malfunctionError);
					}
				}
				else if (this.ItemUiContext.Tooltip.isActiveAndEnabled)
				{
					this.ItemUiContext.Tooltip.Close();
				}
			}
			if (operationResult.Succeeded)
			{
				IPossibleDestroyResult possibleDestroyResult = operationResult.Value as IPossibleDestroyResult;
				if (possibleDestroyResult != null && possibleDestroyResult.ItemsDestroyRequired)
				{
					this.ItemUiContext.Tooltip.ShowWarning(new DiscardLimitsReachedError(itemContext.Item, possibleDestroyResult.ItemsToDestroy));
				}
			}
			if (this._emptyBorder != null)
			{
				this._emptyBorder.color = color;
			}
			if (this.FullBorder != null)
			{
				this.FullBorder.color = color;
			}
			if (this._selectedBorder != null)
			{
				this._selectedBorder.color = color;
			}
			if (preview)
			{
				this.HighlightedGlobally = true;
				return;
			}
			Ammo ammo = itemContext.Item as Ammo;
			if (ammo == null)
			{
				return;
			}
			if (this.Slot.CanAccept(ammo))
			{
				if (!this.Slot.ID.StartsWith("patron_in_weapon"))
				{
					return;
				}
				Weapon weapon = this.Slot.ParentItem as Weapon;
				if (weapon == null)
				{
					return;
				}
				if (!this.ItemController.CheckedChamber(weapon))
				{
					this.ItemController.CheckChamber(weapon, true);
					return;
				}
			}
			else
			{
				if (!this.Slot.ID.Contains("Weapon"))
				{
					return;
				}
				Weapon weapon2 = this.Slot.ContainedItem as Weapon;
				if (weapon2 == null)
				{
					return;
				}
				if (!weapon2.HasChambers || !weapon2.Chambers[0].CanAccept(ammo))
				{
					return;
				}
				if (!this.ItemController.CheckedChamber(weapon2))
				{
					this.ItemController.CheckChamber(weapon2, true);
				}
			}
		}

		// Token: 0x0600FE7A RID: 65146 RVA: 0x00607E38 File Offset: 0x00606038
		public static Color GetHighlightColor(OperationResult possibleAction)
		{
			if (possibleAction.Failed)
			{
				return SlotView._invalidOperationColor;
			}
			if (possibleAction.Value is MoveResult || possibleAction.Value is ApplyKeyResult)
			{
				return SlotView._validMoveColor;
			}
			if (possibleAction.Value is MergeResult || possibleAction.Value is SplitResult || possibleAction.Value is TransferResult)
			{
				return SlotView._splitMergeColor;
			}
			if (possibleAction.Value is SwapResult)
			{
				return SlotView._swapColor;
			}
			return SlotView._invalidOperationColor;
		}

		// Token: 0x0600FE7B RID: 65147 RVA: 0x00607EBC File Offset: 0x006060BC
		public void DisableHighlightSilent()
		{
			if (this.ItemUiContext != null && this.ItemUiContext.Tooltip.isActiveAndEnabled)
			{
				this.ItemUiContext.Tooltip.Close();
			}
			if (this.HighlightedGlobally)
			{
				return;
			}
			if (this.ParentItemContext != null)
			{
				this.ParentItemContext.InventoryError = null;
			}
			if (this._emptyBorder != null)
			{
				this._emptyBorder.color = this._emptyBorderColor;
			}
			if (this.FullBorder != null)
			{
				this.FullBorder.color = this._fullBorderColor;
			}
			if (this._selectedBorder != null)
			{
				this._selectedBorder.color = this._selectedBorderColor;
			}
		}

		// Token: 0x0600FE7C RID: 65148 RVA: 0x0022442A File Offset: 0x0022262A
		public void DisableHighlight()
		{
			Action<DragItemContext> onItemHover = this._onItemHover;
			if (onItemHover != null)
			{
				onItemHover(null);
			}
			this.DisableHighlightSilent();
		}

		// Token: 0x0600FE7D RID: 65149 RVA: 0x00224444 File Offset: 0x00222644
		public virtual void DragStarted()
		{
			Action onDragStarted = this._onDragStarted;
			if (onDragStarted == null)
			{
				return;
			}
			onDragStarted();
		}

		// Token: 0x0600FE7E RID: 65150 RVA: 0x00224456 File Offset: 0x00222656
		public virtual void DragCancelled()
		{
			Action onDragCancelled = this._onDragCancelled;
			if (onDragCancelled == null)
			{
				return;
			}
			onDragCancelled();
		}

		// Token: 0x0600FE7F RID: 65151 RVA: 0x00607F74 File Offset: 0x00606174
		public virtual Task AcceptItem(DragItemContext itemContext, ItemContext targetItemContext)
		{
			SlotView.CG_AcceptItem cg_AcceptItem;
			cg_AcceptItem.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			cg_AcceptItem.slotView_0 = this;
			cg_AcceptItem.itemContext = itemContext;
			cg_AcceptItem.targetItemContext = targetItemContext;
			cg_AcceptItem.int_0 = -1;
			cg_AcceptItem.asyncTaskMethodBuilder_0.Start<SlotView.CG_AcceptItem>(ref cg_AcceptItem);
			return cg_AcceptItem.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FE80 RID: 65152 RVA: 0x00607FC8 File Offset: 0x006061C8
		public bool CanDrag(ItemContext itemContext)
		{
			return itemContext.DragAvailable && this.ItemOwner != null && !this.ItemOwner.Locked && itemContext.Item.CheckAction(null).Succeeded;
		}

		// Token: 0x0600FE81 RID: 65153 RVA: 0x00608008 File Offset: 0x00606208
		public override void Close()
		{
			if (!this._isOpen)
			{
				return;
			}
			base.Close();
			this.DisableHighlightSilent();
			this.RemoveItemView();
			IItemOwner itemOwner = this.ItemOwner;
			if (itemOwner != null)
			{
				itemOwner.UnregisterView(this);
			}
			if (this.ItemController != this.ItemOwner)
			{
				ItemController itemController = this.ItemController;
				if (itemController != null)
				{
					itemController.UnregisterView(this);
				}
			}
			Action itemContextUnbind = this._itemContextUnbind;
			if (itemContextUnbind != null)
			{
				itemContextUnbind();
			}
			if (this.ItemUiContext.Tooltip.isActiveAndEnabled)
			{
				this.ItemUiContext.Tooltip.Close();
			}
			base.gameObject.SetActive(false);
			this._isOpen = false;
			this.ItemController = null;
			this._itemContextUnbind = null;
			this.ParentItemContext = null;
			this.InsuranceCompany = null;
			this.ItemUiContext = null;
			this.ItemOwner = null;
			this.Skills = null;
			this.Slot = null;
		}

		// Token: 0x0600FE82 RID: 65154 RVA: 0x00224468 File Offset: 0x00222668
		public static void InventoryOperationHandler(IResult result)
		{
			if (result.Failed && result.ErrorCode == 1)
			{
				NotificationManager.DisplayWarningNotification("Inventory/PlayerIsBusy".Localized(null), ENotificationDurationType.Default);
			}
		}

		// Token: 0x0600FE85 RID: 65157 RVA: 0x002244C8 File Offset: 0x002226C8
		[CompilerGenerated]
		public void CG_Show()
		{
			this.ParentItemContext.OnCheckAccept -= this.CheckAcceptHandler;
			this.ParentItemContext.OnInventoryError -= this.InventoryErrorHandler;
		}

		// Token: 0x0600FE86 RID: 65158 RVA: 0x002244F8 File Offset: 0x002226F8
		[CompilerGenerated]
		public void CG_Show1()
		{
			this._slotHeader.OnSelected -= this.HeaderClickHandler;
		}

		// Token: 0x0600FE87 RID: 65159 RVA: 0x00224511 File Offset: 0x00222711
		[CompilerGenerated]
		public void CG_HeaderClickHandler()
		{
			if (this._slotHeader != null)
			{
				this._slotHeader.SetSelected(false, false);
			}
		}

		// Token: 0x0600FE88 RID: 65160 RVA: 0x0022452E File Offset: 0x0022272E
		[CompilerGenerated]
		public void CG_method_10()
		{
			this.ItemUiContext.SplitDialog.Hide();
		}

		// Token: 0x0600FE89 RID: 65161 RVA: 0x00224540 File Offset: 0x00222740
		[CompilerGenerated]
		public void CG_method_11()
		{
			this.ItemUiContext.SplitDialog.Hide();
		}

		// Token: 0x0400C36F RID: 50031
		private static readonly WaitForEndOfFrame _waitForEndOfFrame = new WaitForEndOfFrame();

		// Token: 0x0400C370 RID: 50032
		[SerializeField]
		public Image FullBorder;

		// Token: 0x0400C371 RID: 50033
		[SerializeField]
		public GameObject SearchIcon;

		// Token: 0x0400C372 RID: 50034
		[SerializeField]
		public Image SlotBackImage;

		// Token: 0x0400C373 RID: 50035
		[SerializeField]
		public Image ActiveCamoraImage;

		// Token: 0x0400C374 RID: 50036
		[SerializeField]
		public RectTransform _slotPlace;

		// Token: 0x0400C375 RID: 50037
		[SerializeField]
		public Image _slotBackground;

		// Token: 0x0400C376 RID: 50038
		[SerializeField]
		public Image _emptyBorder;

		// Token: 0x0400C377 RID: 50039
		[SerializeField]
		public Image _selectedBorder;

		// Token: 0x0400C378 RID: 50040
		[SerializeField]
		public Image _selectedCorner;

		// Token: 0x0400C379 RID: 50041
		[SerializeField]
		public TextMeshProUGUI _headerText;

		// Token: 0x0400C37A RID: 50042
		[SerializeField]
		public SlotViewHeader _slotHeader;

		// Token: 0x0400C37B RID: 50043
		[CompilerGenerated]
		private Action<DragItemContext> _onItemHover;

		// Token: 0x0400C37C RID: 50044
		[CompilerGenerated]
		private Action _onDragStarted;

		// Token: 0x0400C37D RID: 50045
		[CompilerGenerated]
		private Action _onDragCancelled;

		// Token: 0x0400C37E RID: 50046
		private static readonly Color _invalidOperationColor = Color.red;

		// Token: 0x0400C37F RID: 50047
		private static readonly Color _validMoveColor = Color.green;

		// Token: 0x0400C380 RID: 50048
		private static readonly Color _swapColor = Color.blue;

		// Token: 0x0400C381 RID: 50049
		private static readonly Color _splitMergeColor = Color.yellow;

		// Token: 0x0400C382 RID: 50050
		internal ItemView ItemView;

		// Token: 0x0400C383 RID: 50051
		[CompilerGenerated]
		private ItemContext _parentItemContext;

		// Token: 0x0400C384 RID: 50052
		protected IItemOwner ItemOwner;

		// Token: 0x0400C385 RID: 50053
		protected ItemController ItemController;

		// Token: 0x0400C386 RID: 50054
		protected SkillManager Skills;

		// Token: 0x0400C387 RID: 50055
		protected InsuranceCompany InsuranceCompany;

		// Token: 0x0400C388 RID: 50056
		protected Sprite CachedSprite;

		// Token: 0x0400C389 RID: 50057
		protected ItemUiContext ItemUiContext;

		// Token: 0x0400C38A RID: 50058
		protected bool HighlightedGlobally;

		// Token: 0x0400C38B RID: 50059
		private Color _emptyBorderColor;

		// Token: 0x0400C38C RID: 50060
		private Color _fullBorderColor;

		// Token: 0x0400C38D RID: 50061
		private Color _selectedBorderColor;

		// Token: 0x0400C38E RID: 50062
		private bool _isOpen;

		// Token: 0x0400C38F RID: 50063
		private Action _itemContextUnbind;

		// Token: 0x0400C390 RID: 50064
		private WindowContext _equipWindowContext;

		// Token: 0x0400C391 RID: 50065
		[CompilerGenerated]
		private Slot _slot;

		// Token: 0x02003743 RID: 14147
		[CompilerGenerated]
		public class CG_Class3344
		{
			// Token: 0x06015482 RID: 87170 RVA: 0x0025F7F5 File Offset: 0x0025D9F5
			public void method_0(int count)
			{
				this.slotView_0.ItemUiContext.SplitDialog.Hide();
				this.<splitResult>5__2.ExecuteWithNewCount(this.slotView_0.ItemController, count);
			}

			// Token: 0x06015483 RID: 87171 RVA: 0x0025F823 File Offset: 0x0025DA23
			public void method_1(int count)
			{
				this.slotView_0.ItemUiContext.SplitDialog.Hide();
				this.slotView_0.ItemController.TryRunNetworkTransaction(this.<transferResult>5__3.ExecuteWithNewCount(count, true), null);
			}

			// Token: 0x04012074 RID: 73844
			public SplitResult <splitResult>5__2;

			// Token: 0x04012075 RID: 73845
			public TransferResult <transferResult>5__3;

			// Token: 0x04012076 RID: 73846
			public SlotView slotView_0;
		}
	}
}

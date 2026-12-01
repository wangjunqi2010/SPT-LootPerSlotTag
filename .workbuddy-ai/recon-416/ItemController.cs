using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.HandBook;
using EFT.Interactive;
using EFT.InventoryLogic.Operations;
using EFT.Quests;
using EFT.UI;
using EFT.UnityProfilerWrapper;
using JetBrains.Annotations;
using NLog;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x02001A5C RID: 6748
	public class ItemController : IItemOwner, IContainer, IItemContainer, IDatabaseIdGenerator
	{
		// Token: 0x14000370 RID: 880
		// (add) Token: 0x0600CE5F RID: 52831 RVA: 0x00560C04 File Offset: 0x0055EE04
		// (remove) Token: 0x0600CE60 RID: 52832 RVA: 0x00560C3C File Offset: 0x0055EE3C
		public event Action<AddItemEventArgs> AddItemEvent
		{
			[CompilerGenerated]
			add
			{
				Action<AddItemEventArgs> action = this._addItemEvent;
				Action<AddItemEventArgs> action2;
				do
				{
					action2 = action;
					Action<AddItemEventArgs> action3 = (Action<AddItemEventArgs>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<AddItemEventArgs>>(ref this._addItemEvent, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<AddItemEventArgs> action = this._addItemEvent;
				Action<AddItemEventArgs> action2;
				do
				{
					action2 = action;
					Action<AddItemEventArgs> action3 = (Action<AddItemEventArgs>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<AddItemEventArgs>>(ref this._addItemEvent, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1700231E RID: 8990
		// (get) Token: 0x0600CE61 RID: 52833 RVA: 0x001FFF06 File Offset: 0x001FE106
		public virtual bool InboundTransfer
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700231F RID: 8991
		// (get) Token: 0x0600CE62 RID: 52834 RVA: 0x001FFF09 File Offset: 0x001FE109
		[CanBeNull]
		public Grid[] MainStorage
		{
			get
			{
				CompoundItem root = this.Root;
				if (root == null)
				{
					return null;
				}
				return root.Grids;
			}
		}

		// Token: 0x17002320 RID: 8992
		// (get) Token: 0x0600CE63 RID: 52835 RVA: 0x001FFF1C File Offset: 0x001FE11C
		[CanBeNull]
		public virtual CompoundItem Root
		{
			get
			{
				return this.RootItem as CompoundItem;
			}
		}

		// Token: 0x17002321 RID: 8993
		// (get) Token: 0x0600CE64 RID: 52836 RVA: 0x001FFF29 File Offset: 0x001FE129
		public virtual ISearchController SearchController { get; }

		// Token: 0x0600CE65 RID: 52837 RVA: 0x00560C74 File Offset: 0x0055EE74
		public void SafeAddItemEventInvoke(AddItemEventArgs obj)
		{
			try
			{
				Action<AddItemEventArgs> addItemEvent = this._addItemEvent;
				if (addItemEvent != null)
				{
					addItemEvent(obj);
				}
			}
			catch (Exception ex)
			{
				global::UnityEngine.Debug.LogException(ex);
			}
		}

		// Token: 0x14000371 RID: 881
		// (add) Token: 0x0600CE66 RID: 52838 RVA: 0x00560CAC File Offset: 0x0055EEAC
		// (remove) Token: 0x0600CE67 RID: 52839 RVA: 0x00560CE4 File Offset: 0x0055EEE4
		public event Action<RemoveItemEventArgs> RemoveItemEvent
		{
			[CompilerGenerated]
			add
			{
				Action<RemoveItemEventArgs> action = this._removeItemEvent;
				Action<RemoveItemEventArgs> action2;
				do
				{
					action2 = action;
					Action<RemoveItemEventArgs> action3 = (Action<RemoveItemEventArgs>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<RemoveItemEventArgs>>(ref this._removeItemEvent, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<RemoveItemEventArgs> action = this._removeItemEvent;
				Action<RemoveItemEventArgs> action2;
				do
				{
					action2 = action;
					Action<RemoveItemEventArgs> action3 = (Action<RemoveItemEventArgs>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<RemoveItemEventArgs>>(ref this._removeItemEvent, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600CE68 RID: 52840 RVA: 0x00560D1C File Offset: 0x0055EF1C
		public void SafeRemoveItemEvent(RemoveItemEventArgs obj)
		{
			try
			{
				Action<RemoveItemEventArgs> removeItemEvent = this._removeItemEvent;
				if (removeItemEvent != null)
				{
					removeItemEvent(obj);
				}
			}
			catch (Exception ex)
			{
				global::UnityEngine.Debug.LogException(ex);
			}
		}

		// Token: 0x14000372 RID: 882
		// (add) Token: 0x0600CE69 RID: 52841 RVA: 0x00560D54 File Offset: 0x0055EF54
		// (remove) Token: 0x0600CE6A RID: 52842 RVA: 0x00560D8C File Offset: 0x0055EF8C
		public event Action<ExamineItemEventArgs> ExamineEvent
		{
			[CompilerGenerated]
			add
			{
				Action<ExamineItemEventArgs> action = this._examineEvent;
				Action<ExamineItemEventArgs> action2;
				do
				{
					action2 = action;
					Action<ExamineItemEventArgs> action3 = (Action<ExamineItemEventArgs>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<ExamineItemEventArgs>>(ref this._examineEvent, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<ExamineItemEventArgs> action = this._examineEvent;
				Action<ExamineItemEventArgs> action2;
				do
				{
					action2 = action;
					Action<ExamineItemEventArgs> action3 = (Action<ExamineItemEventArgs>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<ExamineItemEventArgs>>(ref this._examineEvent, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600CE6B RID: 52843 RVA: 0x00560DC4 File Offset: 0x0055EFC4
		public void SafeExamineEvent(ExamineItemEventArgs obj)
		{
			try
			{
				Action<ExamineItemEventArgs> examineEvent = this._examineEvent;
				if (examineEvent != null)
				{
					examineEvent(obj);
				}
			}
			catch (Exception ex)
			{
				global::UnityEngine.Debug.LogException(ex);
			}
		}

		// Token: 0x14000373 RID: 883
		// (add) Token: 0x0600CE6C RID: 52844 RVA: 0x00560DFC File Offset: 0x0055EFFC
		// (remove) Token: 0x0600CE6D RID: 52845 RVA: 0x00560E34 File Offset: 0x0055F034
		public event Action<ExamineItemEventArgs> PlayerExamineEvent
		{
			[CompilerGenerated]
			add
			{
				Action<ExamineItemEventArgs> action = this._playerExamineEvent;
				Action<ExamineItemEventArgs> action2;
				do
				{
					action2 = action;
					Action<ExamineItemEventArgs> action3 = (Action<ExamineItemEventArgs>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<ExamineItemEventArgs>>(ref this._playerExamineEvent, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<ExamineItemEventArgs> action = this._playerExamineEvent;
				Action<ExamineItemEventArgs> action2;
				do
				{
					action2 = action;
					Action<ExamineItemEventArgs> action3 = (Action<ExamineItemEventArgs>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<ExamineItemEventArgs>>(ref this._playerExamineEvent, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600CE6E RID: 52846 RVA: 0x00560E6C File Offset: 0x0055F06C
		public void SafePlayerExamineEvent(ExamineItemEventArgs obj)
		{
			try
			{
				Action<ExamineItemEventArgs> playerExamineEvent = this._playerExamineEvent;
				if (playerExamineEvent != null)
				{
					playerExamineEvent(obj);
				}
			}
			catch (Exception ex)
			{
				global::UnityEngine.Debug.LogException(ex);
			}
		}

		// Token: 0x14000374 RID: 884
		// (add) Token: 0x0600CE6F RID: 52847 RVA: 0x00560EA4 File Offset: 0x0055F0A4
		// (remove) Token: 0x0600CE70 RID: 52848 RVA: 0x00560EDC File Offset: 0x0055F0DC
		public event Action<Weapon> OnChamberCheck
		{
			[CompilerGenerated]
			add
			{
				Action<Weapon> action = this._onChamberCheck;
				Action<Weapon> action2;
				do
				{
					action2 = action;
					Action<Weapon> action3 = (Action<Weapon>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<Weapon>>(ref this._onChamberCheck, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<Weapon> action = this._onChamberCheck;
				Action<Weapon> action2;
				do
				{
					action2 = action;
					Action<Weapon> action3 = (Action<Weapon>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<Weapon>>(ref this._onChamberCheck, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600CE71 RID: 52849 RVA: 0x00560F14 File Offset: 0x0055F114
		public void SafeOnChamberCheck(Weapon obj)
		{
			try
			{
				Action<Weapon> onChamberCheck = this._onChamberCheck;
				if (onChamberCheck != null)
				{
					onChamberCheck(obj);
				}
			}
			catch (Exception ex)
			{
				global::UnityEngine.Debug.LogException(ex);
			}
		}

		// Token: 0x14000375 RID: 885
		// (add) Token: 0x0600CE72 RID: 52850 RVA: 0x00560F4C File Offset: 0x0055F14C
		// (remove) Token: 0x0600CE73 RID: 52851 RVA: 0x00560F84 File Offset: 0x0055F184
		public event Action<CreateMapMarkerEventArgs> CreateMapMarkerEvent
		{
			[CompilerGenerated]
			add
			{
				Action<CreateMapMarkerEventArgs> action = this._createMapMarkerEvent;
				Action<CreateMapMarkerEventArgs> action2;
				do
				{
					action2 = action;
					Action<CreateMapMarkerEventArgs> action3 = (Action<CreateMapMarkerEventArgs>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<CreateMapMarkerEventArgs>>(ref this._createMapMarkerEvent, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<CreateMapMarkerEventArgs> action = this._createMapMarkerEvent;
				Action<CreateMapMarkerEventArgs> action2;
				do
				{
					action2 = action;
					Action<CreateMapMarkerEventArgs> action3 = (Action<CreateMapMarkerEventArgs>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<CreateMapMarkerEventArgs>>(ref this._createMapMarkerEvent, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600CE74 RID: 52852 RVA: 0x00560FBC File Offset: 0x0055F1BC
		public void SafeCreateMapMarkerEvent(CreateMapMarkerEventArgs obj)
		{
			try
			{
				Action<CreateMapMarkerEventArgs> createMapMarkerEvent = this._createMapMarkerEvent;
				if (createMapMarkerEvent != null)
				{
					createMapMarkerEvent(obj);
				}
			}
			catch (Exception ex)
			{
				global::UnityEngine.Debug.LogException(ex);
			}
		}

		// Token: 0x14000376 RID: 886
		// (add) Token: 0x0600CE75 RID: 52853 RVA: 0x00560FF4 File Offset: 0x0055F1F4
		// (remove) Token: 0x0600CE76 RID: 52854 RVA: 0x0056102C File Offset: 0x0055F22C
		public event Action<EditMapMarkerEventArgs> EditMapMarkerEvent
		{
			[CompilerGenerated]
			add
			{
				Action<EditMapMarkerEventArgs> action = this._editMapMarkerEvent;
				Action<EditMapMarkerEventArgs> action2;
				do
				{
					action2 = action;
					Action<EditMapMarkerEventArgs> action3 = (Action<EditMapMarkerEventArgs>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<EditMapMarkerEventArgs>>(ref this._editMapMarkerEvent, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<EditMapMarkerEventArgs> action = this._editMapMarkerEvent;
				Action<EditMapMarkerEventArgs> action2;
				do
				{
					action2 = action;
					Action<EditMapMarkerEventArgs> action3 = (Action<EditMapMarkerEventArgs>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<EditMapMarkerEventArgs>>(ref this._editMapMarkerEvent, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600CE77 RID: 52855 RVA: 0x00561064 File Offset: 0x0055F264
		public void SafeEditMapMarkerEvent(EditMapMarkerEventArgs obj)
		{
			try
			{
				Action<EditMapMarkerEventArgs> editMapMarkerEvent = this._editMapMarkerEvent;
				if (editMapMarkerEvent != null)
				{
					editMapMarkerEvent(obj);
				}
			}
			catch (Exception ex)
			{
				global::UnityEngine.Debug.LogException(ex);
			}
		}

		// Token: 0x14000377 RID: 887
		// (add) Token: 0x0600CE78 RID: 52856 RVA: 0x0056109C File Offset: 0x0055F29C
		// (remove) Token: 0x0600CE79 RID: 52857 RVA: 0x005610D4 File Offset: 0x0055F2D4
		public event Action<DeleteMapMarkerEventArgs> DeleteMapMarkerEvent
		{
			[CompilerGenerated]
			add
			{
				Action<DeleteMapMarkerEventArgs> action = this._deleteMapMarkerEvent;
				Action<DeleteMapMarkerEventArgs> action2;
				do
				{
					action2 = action;
					Action<DeleteMapMarkerEventArgs> action3 = (Action<DeleteMapMarkerEventArgs>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<DeleteMapMarkerEventArgs>>(ref this._deleteMapMarkerEvent, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<DeleteMapMarkerEventArgs> action = this._deleteMapMarkerEvent;
				Action<DeleteMapMarkerEventArgs> action2;
				do
				{
					action2 = action;
					Action<DeleteMapMarkerEventArgs> action3 = (Action<DeleteMapMarkerEventArgs>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<DeleteMapMarkerEventArgs>>(ref this._deleteMapMarkerEvent, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600CE7A RID: 52858 RVA: 0x0056110C File Offset: 0x0055F30C
		public void SafeDeleteMapMarkerEvent(DeleteMapMarkerEventArgs obj)
		{
			try
			{
				Action<DeleteMapMarkerEventArgs> deleteMapMarkerEvent = this._deleteMapMarkerEvent;
				if (deleteMapMarkerEvent != null)
				{
					deleteMapMarkerEvent(obj);
				}
			}
			catch (Exception ex)
			{
				global::UnityEngine.Debug.LogException(ex);
			}
		}

		// Token: 0x14000378 RID: 888
		// (add) Token: 0x0600CE7B RID: 52859 RVA: 0x00561144 File Offset: 0x0055F344
		// (remove) Token: 0x0600CE7C RID: 52860 RVA: 0x0056117C File Offset: 0x0055F37C
		public event Action<RefreshItemEventArgs> RefreshItemEvent
		{
			[CompilerGenerated]
			add
			{
				Action<RefreshItemEventArgs> action = this._refreshItemEvent;
				Action<RefreshItemEventArgs> action2;
				do
				{
					action2 = action;
					Action<RefreshItemEventArgs> action3 = (Action<RefreshItemEventArgs>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<RefreshItemEventArgs>>(ref this._refreshItemEvent, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<RefreshItemEventArgs> action = this._refreshItemEvent;
				Action<RefreshItemEventArgs> action2;
				do
				{
					action2 = action;
					Action<RefreshItemEventArgs> action3 = (Action<RefreshItemEventArgs>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<RefreshItemEventArgs>>(ref this._refreshItemEvent, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600CE7D RID: 52861 RVA: 0x005611B4 File Offset: 0x0055F3B4
		public void SafeRefreshItemEvent(RefreshItemEventArgs obj)
		{
			try
			{
				Action<RefreshItemEventArgs> refreshItemEvent = this._refreshItemEvent;
				if (refreshItemEvent != null)
				{
					refreshItemEvent(obj);
				}
			}
			catch (Exception ex)
			{
				global::UnityEngine.Debug.LogException(ex);
			}
		}

		// Token: 0x14000379 RID: 889
		// (add) Token: 0x0600CE7E RID: 52862 RVA: 0x005611EC File Offset: 0x0055F3EC
		// (remove) Token: 0x0600CE7F RID: 52863 RVA: 0x00561224 File Offset: 0x0055F424
		public event Action<ItemEventArgs> ActiveEventAdded
		{
			[CompilerGenerated]
			add
			{
				Action<ItemEventArgs> action = this._activeEventAdded;
				Action<ItemEventArgs> action2;
				do
				{
					action2 = action;
					Action<ItemEventArgs> action3 = (Action<ItemEventArgs>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<ItemEventArgs>>(ref this._activeEventAdded, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<ItemEventArgs> action = this._activeEventAdded;
				Action<ItemEventArgs> action2;
				do
				{
					action2 = action;
					Action<ItemEventArgs> action3 = (Action<ItemEventArgs>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<ItemEventArgs>>(ref this._activeEventAdded, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600CE80 RID: 52864 RVA: 0x0056125C File Offset: 0x0055F45C
		public void SafeActiveEventAdded(ItemEventArgs obj)
		{
			try
			{
				Action<ItemEventArgs> activeEventAdded = this._activeEventAdded;
				if (activeEventAdded != null)
				{
					activeEventAdded(obj);
				}
			}
			catch (Exception ex)
			{
				global::UnityEngine.Debug.LogException(ex);
			}
		}

		// Token: 0x1400037A RID: 890
		// (add) Token: 0x0600CE81 RID: 52865 RVA: 0x00561294 File Offset: 0x0055F494
		// (remove) Token: 0x0600CE82 RID: 52866 RVA: 0x005612CC File Offset: 0x0055F4CC
		public event Action<ItemEventArgs> ActiveEventsChanged
		{
			[CompilerGenerated]
			add
			{
				Action<ItemEventArgs> action = this._activeEventsChanged;
				Action<ItemEventArgs> action2;
				do
				{
					action2 = action;
					Action<ItemEventArgs> action3 = (Action<ItemEventArgs>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<ItemEventArgs>>(ref this._activeEventsChanged, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<ItemEventArgs> action = this._activeEventsChanged;
				Action<ItemEventArgs> action2;
				do
				{
					action2 = action;
					Action<ItemEventArgs> action3 = (Action<ItemEventArgs>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<ItemEventArgs>>(ref this._activeEventsChanged, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600CE83 RID: 52867 RVA: 0x00561304 File Offset: 0x0055F504
		public void SafeActiveEventsChanged(ItemEventArgs obj)
		{
			try
			{
				Action<ItemEventArgs> activeEventsChanged = this._activeEventsChanged;
				if (activeEventsChanged != null)
				{
					activeEventsChanged(obj);
				}
			}
			catch (Exception ex)
			{
				global::UnityEngine.Debug.LogException(ex);
			}
		}

		// Token: 0x1400037B RID: 891
		// (add) Token: 0x0600CE84 RID: 52868 RVA: 0x0056133C File Offset: 0x0055F53C
		// (remove) Token: 0x0600CE85 RID: 52869 RVA: 0x00561374 File Offset: 0x0055F574
		public event Action<bool> OnLockedStatusChange
		{
			[CompilerGenerated]
			add
			{
				Action<bool> action = this._onLockedStatusChange;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> action3 = (Action<bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this._onLockedStatusChange, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<bool> action = this._onLockedStatusChange;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> action3 = (Action<bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this._onLockedStatusChange, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600CE86 RID: 52870 RVA: 0x005613AC File Offset: 0x0055F5AC
		public void SafeOnLockedStatusChange(bool obj)
		{
			try
			{
				Action<bool> onLockedStatusChange = this._onLockedStatusChange;
				if (onLockedStatusChange != null)
				{
					onLockedStatusChange(obj);
				}
			}
			catch (Exception ex)
			{
				global::UnityEngine.Debug.LogException(ex);
			}
		}

		// Token: 0x17002322 RID: 8994
		// (get) Token: 0x0600CE87 RID: 52871 RVA: 0x001FFF31 File Offset: 0x001FE131
		public MongoID CurrentId
		{
			get
			{
				return this._currentId;
			}
		}

		// Token: 0x17002323 RID: 8995
		// (get) Token: 0x0600CE88 RID: 52872 RVA: 0x001FFF39 File Offset: 0x001FE139
		public ushort NextOperationId
		{
			get
			{
				return this._nextOperationId;
			}
		}

		// Token: 0x17002324 RID: 8996
		// (get) Token: 0x0600CE89 RID: 52873 RVA: 0x001FFF41 File Offset: 0x001FE141
		MongoID IDatabaseIdGenerator.NextId
		{
			get
			{
				return this.NextId;
			}
		}

		// Token: 0x17002325 RID: 8997
		// (get) Token: 0x0600CE8A RID: 52874 RVA: 0x005613E4 File Offset: 0x0055F5E4
		public virtual MongoID NextId
		{
			get
			{
				MongoID currentId = this._currentId;
				this._currentId = MongoID.op_Increment(currentId);
				return currentId;
			}
		}

		// Token: 0x0600CE8B RID: 52875 RVA: 0x001FFF49 File Offset: 0x001FE149
		public ushort GetAndIncrementNextOperationId()
		{
			ushort nextOperationId = this._nextOperationId;
			this._nextOperationId += 1;
			return nextOperationId;
		}

		// Token: 0x0600CE8C RID: 52876 RVA: 0x00561408 File Offset: 0x0055F608
		public void UpdateOperationId(InventoryOperationDescriptor descriptor)
		{
			ushort operationId = descriptor.OperationId;
			if (operationId <= this._nextOperationId && this._nextOperationId - operationId <= 32767)
			{
				ushort num = this._nextOperationId + 1;
				this._nextOperationId = num;
				this._nextOperationId = num;
				return;
			}
		}

		// Token: 0x0600CE8D RID: 52877 RVA: 0x001FFF60 File Offset: 0x001FE160
		void IDatabaseIdGenerator.RollBack()
		{
			this.RollBack();
		}

		// Token: 0x0600CE8E RID: 52878 RVA: 0x001FFF68 File Offset: 0x001FE168
		public virtual void RollBack()
		{
			this._currentId = MongoID.op_Decrement(this._currentId);
		}

		// Token: 0x17002326 RID: 8998
		// (get) Token: 0x0600CE8F RID: 52879 RVA: 0x001FFF7B File Offset: 0x001FE17B
		public string ID { get; }

		// Token: 0x17002327 RID: 8999
		// (get) Token: 0x0600CE90 RID: 52880 RVA: 0x001FFF83 File Offset: 0x001FE183
		public ItemFilter[] Filters { get; }

		// Token: 0x17002328 RID: 9000
		// (get) Token: 0x0600CE91 RID: 52881 RVA: 0x001FFF8B File Offset: 0x001FE18B
		public Item ParentItem
		{
			get
			{
				return this.RootItem;
			}
		}

		// Token: 0x17002329 RID: 9001
		// (get) Token: 0x0600CE92 RID: 52882 RVA: 0x001FFF93 File Offset: 0x001FE193
		public Item RootItem { get; }

		// Token: 0x1700232A RID: 9002
		// (get) Token: 0x0600CE93 RID: 52883 RVA: 0x001FFF9B File Offset: 0x001FE19B
		public EParentMergeType MergeContainerWithChildren
		{
			get
			{
				return EParentMergeType.InheritFromItem;
			}
		}

		// Token: 0x1700232B RID: 9003
		// (get) Token: 0x0600CE94 RID: 52884 RVA: 0x001FFF9E File Offset: 0x001FE19E
		public string Name { get; }

		// Token: 0x1700232C RID: 9004
		// (get) Token: 0x0600CE95 RID: 52885 RVA: 0x001FFFA6 File Offset: 0x001FE1A6
		public string ContainerName
		{
			get
			{
				return (this.CanBeLocalized ? this.Name.Localized(null) : this.Name).ToUpper();
			}
		}

		// Token: 0x1700232D RID: 9005
		// (get) Token: 0x0600CE96 RID: 52886 RVA: 0x001FFFC9 File Offset: 0x001FE1C9
		public bool CanBeLocalized { get; }

		// Token: 0x1700232E RID: 9006
		// (get) Token: 0x0600CE97 RID: 52887 RVA: 0x001FFFD1 File Offset: 0x001FE1D1
		public EOwnerType OwnerType { get; }

		// Token: 0x1700232F RID: 9007
		// (get) Token: 0x0600CE98 RID: 52888 RVA: 0x001FFFD9 File Offset: 0x001FE1D9
		// (set) Token: 0x0600CE99 RID: 52889 RVA: 0x001FFFE1 File Offset: 0x001FE1E1
		public virtual bool Locked
		{
			get
			{
				return this._locked;
			}
			set
			{
				this._locked = value;
				this.SafeOnLockedStatusChange(this._locked);
			}
		}

		// Token: 0x17002330 RID: 9008
		// (get) Token: 0x0600CE9A RID: 52890 RVA: 0x001FFFF6 File Offset: 0x001FE1F6
		public List<ItemEventArgs> ActiveEvents { get; } = new List<ItemEventArgs>();

		// Token: 0x17002331 RID: 9009
		// (get) Token: 0x0600CE9B RID: 52891 RVA: 0x001FFFFE File Offset: 0x001FE1FE
		public bool HasActiveEvents
		{
			get
			{
				return this.ActiveEvents.Count > 0;
			}
		}

		// Token: 0x17002332 RID: 9010
		// (get) Token: 0x0600CE9C RID: 52892 RVA: 0x0020000E File Offset: 0x001FE20E
		public bool IsChangingWeapon
		{
			get
			{
				return this.ActiveEvents.Any<ItemEventArgs>(new Func<ItemEventArgs, bool>(ItemController.CG_Class2444.CG_Class2444.method_0));
			}
		}

		// Token: 0x17002333 RID: 9011
		// (get) Token: 0x0600CE9D RID: 52893 RVA: 0x0020003A File Offset: 0x001FE23A
		public IEnumerable<Item> Items
		{
			get
			{
				ItemController.CG_get_Items cg_get_Items = new ItemController.CG_get_Items(-2);
				cg_get_Items.ItemController = this;
				return cg_get_Items;
			}
		}

		// Token: 0x0600CE9E RID: 52894 RVA: 0x00561450 File Offset: 0x0055F650
		public ItemController(Item rootItem, string profileId, string name, bool canBeLocalized = true, EOwnerType type = EOwnerType.Profile)
		{
			this.RootItem = rootItem;
			this.ID = profileId;
			this.Name = name;
			this.CanBeLocalized = canBeLocalized;
			this.OwnerType = type;
			if (this.RootItem.CurrentAddress == null)
			{
				this.RootItem.CurrentAddress = this.CreateItemAddress();
			}
			this.SearchController = FullySearchedSearchController.Instance;
			this.Logger = new ItemController.InventoryLogger(this);
		}

		// Token: 0x0600CE9F RID: 52895 RVA: 0x0020004A File Offset: 0x001FE24A
		public string GetDescription()
		{
			return string.Format("{0}|{1}|{2}", this.ID, this.Name, this.OwnerType);
		}

		// Token: 0x0600CEA0 RID: 52896 RVA: 0x0020006D File Offset: 0x001FE26D
		int IContainer.GetHashSum()
		{
			return this.RootItem.GetHashSum() + this.ID.GetHashCode();
		}

		// Token: 0x0600CEA1 RID: 52897 RVA: 0x00200086 File Offset: 0x001FE286
		public void UpdateLockedStatus()
		{
			this.SafeOnLockedStatusChange(this.Locked);
		}

		// Token: 0x0600CEA2 RID: 52898 RVA: 0x00200094 File Offset: 0x001FE294
		public void RegisterView(IItemRelatedView view)
		{
			this.Views.Add(view);
		}

		// Token: 0x0600CEA3 RID: 52899 RVA: 0x002000A3 File Offset: 0x001FE2A3
		public void UnregisterView(IItemRelatedView view)
		{
			this.Views.Remove(view);
		}

		// Token: 0x0600CEA4 RID: 52900 RVA: 0x005614FC File Offset: 0x0055F6FC
		public IEnumerable<T> SelectEvents<T>(Item item = null) where T : ItemEventArgs
		{
			ItemController.CG_SelectEvents<T> cg_SelectEvents = new ItemController.CG_SelectEvents<T>();
			cg_SelectEvents.item = item;
			return this.ActiveEvents.OfType<T>().Where<T>(new Func<T, bool>(cg_SelectEvents.method_0));
		}

		// Token: 0x0600CEA5 RID: 52901 RVA: 0x00561534 File Offset: 0x0055F734
		public IEnumerable<ItemEventArgs> SelectEvents(Item item)
		{
			ItemController.CG_SelectEvents cg_SelectEvents = new ItemController.CG_SelectEvents();
			cg_SelectEvents.item = item;
			if (cg_SelectEvents.item != null)
			{
				return this.ActiveEvents.Where<ItemEventArgs>(new Func<ItemEventArgs, bool>(cg_SelectEvents.method_0));
			}
			return this.ActiveEvents.ToList<ItemEventArgs>();
		}

		// Token: 0x0600CEA6 RID: 52902 RVA: 0x002000B2 File Offset: 0x001FE2B2
		public void RemoveActiveEvent(ItemEventArgs activeEvent)
		{
			this.ActiveEvents.Remove(activeEvent);
			this.RaiseEvent(new RefreshItemEventArgs(activeEvent.Item, this, false, false));
			this.SafeActiveEventsChanged(activeEvent);
		}

		// Token: 0x0600CEA7 RID: 52903 RVA: 0x002000DC File Offset: 0x001FE2DC
		public void AddActiveEvent(ItemEventArgs activeEvent)
		{
			this.ActiveEvents.Add(activeEvent);
			this.SafeActiveEventAdded(activeEvent);
			this.SafeActiveEventsChanged(activeEvent);
		}

		// Token: 0x0600CEA8 RID: 52904 RVA: 0x0056157C File Offset: 0x0055F77C
		public virtual Option CheckItemAction(Item item, ItemAddress location)
		{
			if (item.CurrentAddress == null)
			{
				Option option = default(Option);
				return option;
			}
			LockableComponent lockableComponent;
			if (!item.CheckForLockable(out lockableComponent))
			{
				return new ItemManipulator.ContainerLockedError(lockableComponent);
			}
			if (location != null && !location.Container.ParentItem.CheckForLockable(out lockableComponent))
			{
				return new ItemManipulator.ContainerLockedError(lockableComponent);
			}
			bool flag = false;
			CompoundItem compoundItem = item as CompoundItem;
			if (compoundItem != null)
			{
				foreach (Item item2 in compoundItem.GetAllItems())
				{
					foreach (ItemEventArgs e in this.ActiveEvents)
					{
						if (item2 == e.Item)
						{
							flag = true;
						}
						if (e.Location != null && e.Location.Container.ParentItem == item2)
						{
							flag = true;
						}
						if (location != null && e.Location != null && ItemController.CheckLocation(item2, location, e.Item, e.Location))
						{
							flag = true;
						}
						if (flag)
						{
							return new PlayerIsBusyError(item, this.ParentItem.GetRootItem());
						}
					}
				}
			}
			foreach (ItemEventArgs e2 in this.ActiveEvents)
			{
				ItemController.CG_CheckItemAction cg_CheckItemAction = new ItemController.CG_CheckItemAction();
				LoadMagazineEventArgs e3 = e2 as LoadMagazineEventArgs;
				if (e3 != null && (e3.TargetItem == item || e3.Item == item))
				{
					flag = true;
				}
				UnloadMagazineEventArgs e4 = e2 as UnloadMagazineEventArgs;
				if (e4 != null && (e4.FromItem == item || e4.Item == item || e4.TargetItem == item))
				{
					flag = true;
				}
				AddItemEventArgs e5 = e2 as AddItemEventArgs;
				if (e5 != null && item == e5.To.Container.ParentItem)
				{
					flag = true;
				}
				RemoveItemEventArgs e6 = e2 as RemoveItemEventArgs;
				if (e6 != null)
				{
					if (item.Parent.Container.ParentItem == e6.Item)
					{
						flag = true;
					}
					if (object.Equals(e6.From, location))
					{
						flag = true;
					}
				}
				cg_CheckItemAction.inOutHandsProcess = e2 as InOutHandsProcessEventArgs;
				if (cg_CheckItemAction.inOutHandsProcess != null)
				{
					if (item.GetAllParentItemsAndSelf(false).Any<Item>(new Func<Item, bool>(cg_CheckItemAction.method_0)))
					{
						flag = true;
					}
					if (location != null && location.Container.ParentItem.GetAllParentItemsAndSelf(false).Any<Item>(new Func<Item, bool>(cg_CheckItemAction.method_1)))
					{
						flag = true;
					}
				}
				if (item == e2.Item)
				{
					flag = true;
				}
				if (location != null && e2.Location != null && ItemController.CheckLocation(item, location, e2.Item, e2.Location))
				{
					flag = true;
				}
				if (flag)
				{
					return new PlayerIsBusyError(item, this.ParentItem.GetRootItem());
				}
			}
			if (!this.CheckRestrictions(item, location))
			{
				return default(Option);
			}
			return new ItemRestrictionsError(item, location);
		}

		// Token: 0x0600CEA9 RID: 52905 RVA: 0x005618C4 File Offset: 0x0055FAC4
		public bool HasForeignEvents(Item item, ItemController anotherOwner)
		{
			if (this == anotherOwner)
			{
				return false;
			}
			this._allocatedItemsList.Clear();
			item.GetAllItemsNonAlloc<Item>(this._allocatedItemsList, false, true);
			foreach (Item item2 in this._allocatedItemsList)
			{
				foreach (ItemEventArgs e in this.ActiveEvents)
				{
					ItemAddress location = e.Location;
					if (!e.OwnerId.Equals(anotherOwner.ID))
					{
						if (item2 == e.Item)
						{
							return true;
						}
						if (location != null && location.Container.ParentItem == item2)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x0600CEAA RID: 52906 RVA: 0x005619B8 File Offset: 0x0055FBB8
		public bool CheckRestrictions(Item item, ItemAddress location)
		{
			if (item.IsSpecialSlotOnly)
			{
				return this.CheckSlotRestrictions(item, location);
			}
			CompoundItem compoundItem = item as CompoundItem;
			return compoundItem != null && this.CheckForOnlySpecialSlotsItem(compoundItem, location);
		}

		// Token: 0x0600CEAB RID: 52907 RVA: 0x005619EC File Offset: 0x0055FBEC
		public bool CheckForOnlySpecialSlotsItem(CompoundItem compoundItem, ItemAddress location)
		{
			foreach (IContainer container in compoundItem.Containers)
			{
				foreach (Item item in container.Items)
				{
					if (item.IsSpecialSlotOnly)
					{
						return this.CheckSlotRestrictions(item, location);
					}
					CompoundItem compoundItem2 = item as CompoundItem;
					if (compoundItem2 != null && this.CheckForOnlySpecialSlotsItem(compoundItem2, location))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600CEAC RID: 52908 RVA: 0x002000F8 File Offset: 0x001FE2F8
		public bool CheckSlotRestrictions(Item item, ItemAddress location)
		{
			if (location == null)
			{
				return false;
			}
			if (item.IsSpecialSlotOnly)
			{
				if (this.OwnerType == EOwnerType.Mail || this.IsRootAddressIsStash(location))
				{
					return false;
				}
				if (!location.IsSpecialSlotAddress())
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600CEAD RID: 52909 RVA: 0x00200126 File Offset: 0x001FE326
		public virtual bool IsRootAddressIsStash(ItemAddress location)
		{
			return false;
		}

		// Token: 0x0600CEAE RID: 52910 RVA: 0x00561A98 File Offset: 0x0055FC98
		public int GetStackMaxSizeFor(Item item)
		{
			int num;
			if (!this.IsLimitedAtAddress(item.TemplateId, item.CurrentAddress, out num))
			{
				return item.StackMaxSize;
			}
			return num;
		}

		// Token: 0x0600CEAF RID: 52911 RVA: 0x00200129 File Offset: 0x001FE329
		public Task<IResult> LoadMagazine(Ammo ammo, Magazine magazine, int loadCount)
		{
			return this.LoadMagazine(ammo, magazine, loadCount, false);
		}

		// Token: 0x0600CEB0 RID: 52912 RVA: 0x00561AC8 File Offset: 0x0055FCC8
		public virtual Task<IResult> LoadMagazine(Ammo ammo, Magazine magazine, int loadCount, bool ignoreRestrictions)
		{
			if (Singleton<GUISounds>.Instantiated)
			{
				Singleton<GUISounds>.Instance.PlayUILoadSound();
			}
			OperationResult operationResult = (ignoreRestrictions ? magazine.ApplyWithoutRestrictions(this, ammo, int.MaxValue, true) : magazine.Apply(this, ammo, int.MaxValue, true));
			return this.TryRunNetworkTransaction(operationResult, null);
		}

		// Token: 0x0600CEB1 RID: 52913 RVA: 0x00561B14 File Offset: 0x0055FD14
		public virtual async Task<IResult> LoadMultiBarrelWeapon(Weapon weapon, Ammo ammo, int ammoCount)
		{
			IResult result = null;
			OperationResult operationResult = weapon.Apply(this, ammo, ammoCount, true);
			if (operationResult.Succeeded && !(operationResult.Value is IMagOperationResult))
			{
				result = await this.TryRunNetworkTransaction(operationResult, null);
				if (result.Succeed)
				{
					ammoCount = Math.Min(ammo.StackObjectsCount, ammoCount);
					if (Singleton<GUISounds>.Instantiated)
					{
						Singleton<GUISounds>.Instance.PlayUILoadSound();
					}
				}
			}
			return result;
		}

		// Token: 0x0600CEB2 RID: 52914 RVA: 0x00561B70 File Offset: 0x0055FD70
		public virtual async Task<IResult> LoadWeaponWithAmmo(Weapon weapon, Ammo ammo, int ammoCount)
		{
			IResult result = null;
			OperationResult operationResult = weapon.Apply(this, ammo, 1, true);
			TaskAwaiter<IResult> taskAwaiter;
			TaskAwaiter<IResult> taskAwaiter2;
			if (operationResult.Succeeded && !(operationResult.Value is IMagOperationResult))
			{
				taskAwaiter = this.TryRunNetworkTransaction(operationResult, null).GetAwaiter();
				if (!taskAwaiter.IsCompleted)
				{
					await taskAwaiter;
					taskAwaiter = taskAwaiter2;
					taskAwaiter2 = default(TaskAwaiter<IResult>);
				}
				IResult result2 = taskAwaiter.GetResult();
				result = result2;
				if (result.Succeed)
				{
					ammoCount = Math.Min(ammo.StackObjectsCount, ammoCount);
					if (Singleton<GUISounds>.Instantiated)
					{
						Singleton<GUISounds>.Instance.PlayUILoadSound();
					}
				}
			}
			taskAwaiter = this.LoadMagazine(ammo, weapon.GetCurrentMagazine(), ammoCount, true).GetAwaiter();
			if (!taskAwaiter.IsCompleted)
			{
				await taskAwaiter;
				taskAwaiter = taskAwaiter2;
				taskAwaiter2 = default(TaskAwaiter<IResult>);
			}
			IResult result3 = taskAwaiter.GetResult();
			IResult result4;
			if (result3.Succeed)
			{
				result4 = result3;
			}
			else
			{
				IResult result5 = result;
				result4 = ((result5 != null && result5.Succeed) ? result : result3);
			}
			return result4;
		}

		// Token: 0x0600CEB3 RID: 52915 RVA: 0x00200135 File Offset: 0x001FE335
		public virtual void StopProcesses()
		{
		}

		// Token: 0x0600CEB4 RID: 52916 RVA: 0x00200137 File Offset: 0x001FE337
		public virtual bool CheckedChamber(Weapon weapon)
		{
			return true;
		}

		// Token: 0x0600CEB5 RID: 52917 RVA: 0x0020013A File Offset: 0x001FE33A
		public virtual void CheckChamber(Weapon weapon, bool status)
		{
			this.SafeOnChamberCheck(weapon);
		}

		// Token: 0x0600CEB6 RID: 52918 RVA: 0x00200143 File Offset: 0x001FE343
		public bool HasAnyHandsAction()
		{
			return this.ActiveEvents.Any<ItemEventArgs>(new Func<ItemEventArgs, bool>(ItemController.CG_Class2444.CG_Class2444.method_1));
		}

		// Token: 0x0600CEB7 RID: 52919 RVA: 0x0020016F File Offset: 0x001FE36F
		public bool HasUninterruptibleAction()
		{
			return this.ActiveEvents.Any<ItemEventArgs>(new Func<ItemEventArgs, bool>(ItemController.CG_Class2444.CG_Class2444.method_2));
		}

		// Token: 0x0600CEB8 RID: 52920 RVA: 0x00561BCC File Offset: 0x0055FDCC
		public static bool CheckLocation(Item item, ItemAddress location, Item eventItem, ItemAddress eventLocation)
		{
			GridItemAddress gridItemAddress = location as GridItemAddress;
			if (gridItemAddress != null)
			{
				GridItemAddress gridItemAddress2 = eventLocation as GridItemAddress;
				if (gridItemAddress2 != null)
				{
					if (location.Container == eventLocation.Container)
					{
						int x = gridItemAddress.LocationInGrid.x;
						int y = gridItemAddress.LocationInGrid.y;
						int x2 = gridItemAddress2.LocationInGrid.x;
						int y2 = gridItemAddress2.LocationInGrid.y;
						IntVec2 intVec = item.CalculateCellSize();
						IntVec2 intVec2 = eventItem.CalculateCellSize();
						int num = x + ((gridItemAddress.LocationInGrid.r == ItemRotation.Horizontal) ? intVec.X : intVec.Y);
						int num2 = y + ((gridItemAddress.LocationInGrid.r == ItemRotation.Horizontal) ? intVec.Y : intVec.X);
						int num3 = x2 + ((gridItemAddress2.LocationInGrid.r == ItemRotation.Horizontal) ? intVec2.X : intVec2.Y);
						int num4 = y2 + ((gridItemAddress2.LocationInGrid.r == ItemRotation.Horizontal) ? intVec2.Y : intVec2.X);
						return x < num3 && num > x2 && y < num4 && num2 > y2;
					}
					return false;
				}
			}
			if (location.Equals(eventLocation))
			{
				return true;
			}
			return false;
		}

		// Token: 0x0600CEB9 RID: 52921 RVA: 0x00561CEC File Offset: 0x0055FEEC
		public virtual EFT.InventoryLogic.Operations.AbstractOperation ConvertOperationResultToOperation(IOperationResult operationResult)
		{
			QuestAcceptResult questAcceptResult = operationResult as QuestAcceptResult;
			if (questAcceptResult != null)
			{
				return new QuestAcceptOperation(this.GetAndIncrementNextOperationId(), this, questAcceptResult.QuestController, questAcceptResult.Quest);
			}
			if (operationResult is ConditionalFinishResult<Quest>)
			{
				ConditionalFinishResult<Quest> conditionalFinishResult = (ConditionalFinishResult<Quest>)operationResult;
				return new QuestFinishOperation(this.GetAndIncrementNextOperationId(), this, (QuestController)conditionalFinishResult.ConditionalController, conditionalFinishResult.Conditional);
			}
			QuestHandoverResult questHandoverResult = operationResult as QuestHandoverResult;
			if (questHandoverResult != null)
			{
				return new QuestHandoverOperation(this.GetAndIncrementNextOperationId(), questHandoverResult.Quest, questHandoverResult.Items, questHandoverResult.Condition, this, questHandoverResult.QuestController);
			}
			MoveResult moveResult = operationResult as MoveResult;
			if (moveResult != null)
			{
				return new MoveOperation(this.GetAndIncrementNextOperationId(), this, moveResult, moveResult.ItemsToDestroy);
			}
			MergeResult mergeResult = operationResult as MergeResult;
			if (mergeResult != null)
			{
				return new MergeOperation(this.GetAndIncrementNextOperationId(), this, mergeResult);
			}
			SplitResult splitResult = operationResult as SplitResult;
			if (splitResult != null)
			{
				return new SplitOperation(this.GetAndIncrementNextOperationId(), this, splitResult);
			}
			BindResult bindResult = operationResult as BindResult;
			if (bindResult != null)
			{
				return new BindItemOperation(this.GetAndIncrementNextOperationId(), bindResult.Controller, bindResult);
			}
			TransferResult transferResult = operationResult as TransferResult;
			if (transferResult != null)
			{
				return new TransferOperation(this.GetAndIncrementNextOperationId(), this, transferResult);
			}
			SwapResult swapResult = operationResult as SwapResult;
			if (swapResult != null)
			{
				return new SwapOperation(this.GetAndIncrementNextOperationId(), this, swapResult, swapResult.ItemsToDestroy);
			}
			ApplyKeyResult applyKeyResult = operationResult as ApplyKeyResult;
			if (applyKeyResult != null)
			{
				return new ApplyKeyOperation(this.GetAndIncrementNextOperationId(), this, applyKeyResult);
			}
			RemoveResult removeResult = operationResult as RemoveResult;
			if (removeResult != null)
			{
				return new RemoveOperation(this.GetAndIncrementNextOperationId(), this, new DiscardResult(removeResult, this, null, null));
			}
			DiscardResult discardResult = operationResult as DiscardResult;
			if (discardResult != null)
			{
				return new RemoveOperation(this.GetAndIncrementNextOperationId(), this, discardResult);
			}
			FoldResult foldResult = operationResult as FoldResult;
			if (foldResult != null)
			{
				return new FoldOperation(this.GetAndIncrementNextOperationId(), this, foldResult);
			}
			CreateMapMarkerResult createMapMarkerResult = operationResult as CreateMapMarkerResult;
			if (createMapMarkerResult != null)
			{
				return new CreateMapMarkerOperation(this.GetAndIncrementNextOperationId(), this, createMapMarkerResult);
			}
			EditMapMarkerResult editMapMarkerResult = operationResult as EditMapMarkerResult;
			if (editMapMarkerResult != null)
			{
				return new EditMapMarkerOperation(this.GetAndIncrementNextOperationId(), this, editMapMarkerResult);
			}
			DeleteMapMarkerResult deleteMapMarkerResult = operationResult as DeleteMapMarkerResult;
			if (deleteMapMarkerResult != null)
			{
				return new DeleteMapMarkerOperation(this.GetAndIncrementNextOperationId(), this, deleteMapMarkerResult);
			}
			AddNoteResult addNoteResult = operationResult as AddNoteResult;
			if (addNoteResult != null)
			{
				return new AddNoteOperation(this.GetAndIncrementNextOperationId(), this, addNoteResult);
			}
			EditNoteResult editNoteResult = operationResult as EditNoteResult;
			if (editNoteResult != null)
			{
				return new EditNoteOperation(this.GetAndIncrementNextOperationId(), this, editNoteResult);
			}
			DeleteNoteResult deleteNoteResult = operationResult as DeleteNoteResult;
			if (deleteNoteResult != null)
			{
				return new DeleteNoteOperation(this.GetAndIncrementNextOperationId(), this, deleteNoteResult);
			}
			AddToWishlistOperationResult addToWishlistOperationResult = operationResult as AddToWishlistOperationResult;
			if (addToWishlistOperationResult != null)
			{
				return new AddToWishlistOperation(this.GetAndIncrementNextOperationId(), this, addToWishlistOperationResult);
			}
			RemoveFromWishlistOperationResult removeFromWishlistOperationResult = operationResult as RemoveFromWishlistOperationResult;
			if (removeFromWishlistOperationResult != null)
			{
				return new RemoveFromWishlistOperation(this.GetAndIncrementNextOperationId(), this, removeFromWishlistOperationResult);
			}
			ChangeWishlistItemCategoryOperationResult changeWishlistItemCategoryOperationResult = operationResult as ChangeWishlistItemCategoryOperationResult;
			if (changeWishlistItemCategoryOperationResult != null)
			{
				return new ChangeWishlistItemCategoryOperation(this.GetAndIncrementNextOperationId(), this, changeWishlistItemCategoryOperationResult);
			}
			ToggleResult toggleResult = operationResult as ToggleResult;
			if (toggleResult != null)
			{
				return this.ToggleItem(toggleResult);
			}
			SetTagResult setTagResult = operationResult as SetTagResult;
			if (setTagResult != null)
			{
				return new TagOperation(this.GetAndIncrementNextOperationId(), this, setTagResult);
			}
			SetDialogProgressResult setDialogProgressResult = operationResult as SetDialogProgressResult;
			if (setDialogProgressResult != null)
			{
				return new SetDialogProgressOperation(this.GetAndIncrementNextOperationId(), this, setDialogProgressResult);
			}
			ProfileSetVariableResult profileSetVariableResult = operationResult as ProfileSetVariableResult;
			if (profileSetVariableResult != null)
			{
				return new ProfileSetVariableOperation(this.GetAndIncrementNextOperationId(), this, profileSetVariableResult);
			}
			ILoadMagOperationResult loadMagOperationResult = operationResult as ILoadMagOperationResult;
			if (loadMagOperationResult != null)
			{
				return new LoadMagOperation(this.GetAndIncrementNextOperationId(), this, this.ConvertOperationResultToOperation(loadMagOperationResult.OperationResult));
			}
			IUnloadMagOperationResult unloadMagOperationResult = operationResult as IUnloadMagOperationResult;
			if (unloadMagOperationResult != null)
			{
				return new UnloadMagOperation(this.GetAndIncrementNextOperationId(), this, this.ConvertOperationResultToOperation(unloadMagOperationResult.OperationResult));
			}
			PurchaseTraderServiceOperationResult purchaseTraderServiceOperationResult = operationResult as PurchaseTraderServiceOperationResult;
			if (purchaseTraderServiceOperationResult != null)
			{
				return new PurchaseTraderServiceOperation(this.GetAndIncrementNextOperationId(), this, purchaseTraderServiceOperationResult);
			}
			SetPinLockResult setPinLockResult = operationResult as SetPinLockResult;
			if (setPinLockResult == null)
			{
				string text = "operationResult is of unexpected type ";
				Type type = operationResult.GetType();
				throw new ArgumentException(text + ((type != null) ? type.ToString() : null));
			}
			return new SetPinLockOperation(this.GetAndIncrementNextOperationId(), this, setPinLockResult);
		}

		// Token: 0x0600CEBA RID: 52922 RVA: 0x005620E8 File Offset: 0x005602E8
		public void RunNetworkTransaction(IOperationResult operationResult, Callback callback = null)
		{
			if (!this.CanExecute(operationResult))
			{
				DebugUtils.Log("[PurchaseTraderService] Operation can't execute internal");
				if (callback != null)
				{
					callback.Fail("Execution discarded locally");
				}
			}
			EFT.InventoryLogic.Operations.AbstractOperation abstractOperation = this.ConvertOperationResultToOperation(operationResult);
			this.Execute(abstractOperation, callback);
		}

		// Token: 0x0600CEBB RID: 52923 RVA: 0x00562128 File Offset: 0x00560328
		public virtual Task<IResult> TryRunNetworkTransaction(OperationResult operationResult, Callback callback = null)
		{
			ItemController.CG_TryRunNetworkTransaction cg_TryRunNetworkTransaction = new ItemController.CG_TryRunNetworkTransaction();
			cg_TryRunNetworkTransaction.callback = callback;
			cg_TryRunNetworkTransaction.callbackTask = new TaskCompletionSource<IResult>();
			if (operationResult.Failed)
			{
				cg_TryRunNetworkTransaction.callbackTask.Fail(operationResult.Error.ToString(), 0);
			}
			else if (operationResult.Value.CanExecute(this))
			{
				this.RunNetworkTransaction(operationResult.Value, new Callback(cg_TryRunNetworkTransaction.method_0));
			}
			else
			{
				cg_TryRunNetworkTransaction.callbackTask.Fail("Can not execute", 0);
				Callback callback2 = cg_TryRunNetworkTransaction.callback;
				if (callback2 != null)
				{
					callback2(new FailedResult("Can't execute 'operationResult.Value.CanExecute()'", 0));
				}
				DebugUtils.Log("[PurchaseTraderService] Operation can't execute");
			}
			return cg_TryRunNetworkTransaction.callbackTask.Task;
		}

		// Token: 0x0600CEBC RID: 52924 RVA: 0x0020019B File Offset: 0x001FE39B
		public bool CanExecute(IOperationResult operationResult)
		{
			return operationResult != null && operationResult.CanExecute(this);
		}

		// Token: 0x0600CEBD RID: 52925 RVA: 0x002001A9 File Offset: 0x001FE3A9
		public virtual void Examine(Item item, Callback callback = null)
		{
		}

		// Token: 0x0600CEBE RID: 52926 RVA: 0x002001AB File Offset: 0x001FE3AB
		public virtual bool Examined(Item item)
		{
			return true;
		}

		// Token: 0x0600CEBF RID: 52927 RVA: 0x005621DC File Offset: 0x005603DC
		public bool CanThrow(Item item)
		{
			return !item.CheckAction(null).Failed && this.CanMoveDogtag(item) && ItemManipulator.Throw(item, this, true).Succeeded;
		}

		// Token: 0x0600CEC0 RID: 52928 RVA: 0x002001AE File Offset: 0x001FE3AE
		public virtual bool IsLimitedAtAddress(string templateId, ItemAddress address, out int limit)
		{
			limit = -1;
			return false;
		}

		// Token: 0x0600CEC1 RID: 52929 RVA: 0x002001B4 File Offset: 0x001FE3B4
		public virtual bool IsLimitedAtAddress(Item item, ItemAddress address, out int limit)
		{
			return this.IsLimitedAtAddress(item.TemplateId, address, out limit);
		}

		// Token: 0x0600CEC2 RID: 52930 RVA: 0x002001C9 File Offset: 0x001FE3C9
		public virtual bool CheckOverLimit(IEnumerable<Item> items, ItemAddress to, bool useItemCountInEquipment, out ItemManipulator.CountLimitError error)
		{
			error = null;
			return true;
		}

		// Token: 0x0600CEC3 RID: 52931 RVA: 0x002001D0 File Offset: 0x001FE3D0
		public bool CanMoveDogtag(Item item)
		{
			return true;
		}

		// Token: 0x0600CEC4 RID: 52932 RVA: 0x00562218 File Offset: 0x00560418
		public bool CanMoveCompoundItem(Item item)
		{
			if (!(item is CompoundItem))
			{
				return true;
			}
			CantRemoveFromSlotsDuringRaidComponent itemComponent = item.GetItemComponent<CantRemoveFromSlotsDuringRaidComponent>();
			if (itemComponent == null)
			{
				return true;
			}
			SlotItemAddress slotItemAddress = item.CurrentAddress as SlotItemAddress;
			return slotItemAddress == null || itemComponent.CanRemoveFromSlotDuringRaid(slotItemAddress.Slot.ID);
		}

		// Token: 0x0600CEC5 RID: 52933 RVA: 0x00562260 File Offset: 0x00560460
		public TItem FindItem<TItem>(string itemId) where TItem : Item
		{
			TItem titem2;
			using (Profiler.BeginSampleWithToken("ItemController:591.FindItem", "FindItem"))
			{
				Item item;
				if (!this.TryFindItem(itemId, out item))
				{
					throw new InventoryException("Could not find item " + itemId + " in owner " + this.ID);
				}
				TItem titem = item as TItem;
				if (titem == null)
				{
					throw new InventoryException(string.Concat(new string[]
					{
						"found item is not a ",
						typeof(TItem).Name,
						". ItemID: ",
						itemId,
						", Owner ",
						this.ID
					}));
				}
				titem2 = titem;
			}
			return titem2;
		}

		// Token: 0x0600CEC6 RID: 52934 RVA: 0x00562324 File Offset: 0x00560524
		public virtual bool TryFindItem(string itemId, out Item item)
		{
			ContainerCollection containerCollection = this.RootItem as ContainerCollection;
			if (containerCollection != null)
			{
				return containerCollection.TryFindItem(itemId, out item);
			}
			if (this.RootItem.Id == itemId)
			{
				item = this.RootItem;
				return true;
			}
			item = null;
			return false;
		}

		// Token: 0x0600CEC7 RID: 52935 RVA: 0x002001D3 File Offset: 0x001FE3D3
		public bool TryFindLocationForItem(Item item, out ItemAddress location)
		{
			location = null;
			return false;
		}

		// Token: 0x0600CEC8 RID: 52936 RVA: 0x0056236C File Offset: 0x0056056C
		public virtual bool TryFindItem(Func<Item, bool> predicate, out Item result)
		{
			result = null;
			bool flag;
			using (Profiler.BeginSampleWithToken("ItemController.TryFindItem", "TryFindItem"))
			{
				if (predicate(this.RootItem))
				{
					result = this.RootItem;
					flag = true;
				}
				else
				{
					ContainerCollection containerCollection = this.RootItem as ContainerCollection;
					if (containerCollection == null)
					{
						flag = false;
					}
					else if (!containerCollection.TryFindItem(predicate, out result))
					{
						flag = false;
					}
					else
					{
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x0600CEC9 RID: 52937 RVA: 0x002001D9 File Offset: 0x001FE3D9
		public bool CheckCompatibility(Item item)
		{
			return true;
		}

		// Token: 0x0600CECA RID: 52938 RVA: 0x002001DC File Offset: 0x001FE3DC
		public virtual void OnAmmoLoadedCall(int count)
		{
		}

		// Token: 0x0600CECB RID: 52939 RVA: 0x002001DE File Offset: 0x001FE3DE
		public virtual void OnAmmoUnloadedCall(int count)
		{
		}

		// Token: 0x0600CECC RID: 52940 RVA: 0x002001E0 File Offset: 0x001FE3E0
		public virtual void OnMagazineCheckCall()
		{
		}

		// Token: 0x0600CECD RID: 52941 RVA: 0x002001E2 File Offset: 0x001FE3E2
		public virtual void OutProcess(ItemController executor, Item item, ItemAddress from, ItemAddress to, IInventoryOperation operation, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x0600CECE RID: 52942 RVA: 0x002001EB File Offset: 0x001FE3EB
		public virtual void InProcess(ItemController executor, Item item, ItemAddress to, bool succeed, IInventoryOperation operation, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x0600CECF RID: 52943 RVA: 0x005623EC File Offset: 0x005605EC
		public virtual void OutProcess(Item item, ItemAddress from, ItemAddress to, IInventoryOperation operation, Callback callback)
		{
			IItemOwner owner = from.GetOwner();
			ItemController itemController = owner as ItemController;
			if (itemController != null)
			{
				itemController.OutProcess(this, item, from, to, operation, callback);
				return;
			}
			owner.OutProcess(item, from, to, operation, callback);
		}

		// Token: 0x0600CED0 RID: 52944 RVA: 0x00562428 File Offset: 0x00560628
		public virtual void InProcess(Item item, ItemAddress to, bool succeed, IInventoryOperation operation, Callback callback)
		{
			IItemOwner owner = to.GetOwner();
			ItemController itemController = owner as ItemController;
			if (itemController != null)
			{
				itemController.InProcess(this, item, to, succeed, operation, callback);
				return;
			}
			owner.InProcess(item, to, succeed, operation, callback);
		}

		// Token: 0x0600CED1 RID: 52945 RVA: 0x002001F4 File Offset: 0x001FE3F4
		public virtual bool CheckTransferOwners(Item item, ItemAddress targetAddress, out Error error)
		{
			error = null;
			return true;
		}

		// Token: 0x0600CED2 RID: 52946 RVA: 0x00562464 File Offset: 0x00560664
		public void AddAndRaiseEvents(Item item, ItemAddress to)
		{
			OperationResult<AddResult> operationResult = ItemManipulator.Add(item, to, this, false);
			if (operationResult.Failed)
			{
				this.Logger.LogError(operationResult.Error.ToString(), Array.Empty<object>());
				return;
			}
			operationResult.Value.RaiseEvents(this, CommandStatus.Begin);
			operationResult.Value.RaiseEvents(this, CommandStatus.Succeed);
		}

		// Token: 0x0600CED3 RID: 52947 RVA: 0x002001FA File Offset: 0x001FE3FA
		public virtual Option<bool> TryThrowItem(Item item, Callback callback = null, bool silent = false)
		{
			this.ThrowItem(item, false, callback);
			return true;
		}

		// Token: 0x0600CED4 RID: 52948 RVA: 0x005624BC File Offset: 0x005606BC
		public virtual void ThrowItem(Item item, bool downDirection = false, Callback callback = null)
		{
			OperationResult<DiscardResult> operationResult = ItemManipulator.Discard(item, this, true);
			if (operationResult.Failed)
			{
				if (callback != null)
				{
					callback(operationResult.ToResult());
				}
				return;
			}
			this.Execute(new RemoveOperation(this.GetAndIncrementNextOperationId(), this, operationResult.Value), callback);
		}

		// Token: 0x0600CED5 RID: 52949 RVA: 0x0020020B File Offset: 0x001FE40B
		public virtual ToggleOperation ToggleItem(ToggleResult toggleResult)
		{
			return new ToggleOperation(this.GetAndIncrementNextOperationId(), this, toggleResult);
		}

		// Token: 0x0600CED6 RID: 52950 RVA: 0x0020021A File Offset: 0x001FE41A
		public virtual void ExecuteFaceshieldMarkOperation(FaceShieldComponent armor)
		{
			this.Execute(new FaceshieldMarkOperation(this.GetAndIncrementNextOperationId(), this, armor), null);
		}

		// Token: 0x0600CED7 RID: 52951 RVA: 0x00200230 File Offset: 0x001FE430
		public virtual void ExecuteStationaryOperation(StationaryWeapon stationaryWeapon, Callback callback = null)
		{
			this.Execute(new StationaryWeaponOperation(this.GetAndIncrementNextOperationId(), this, stationaryWeapon), callback);
		}

		// Token: 0x0600CED8 RID: 52952 RVA: 0x00200246 File Offset: 0x001FE446
		public static void RaiseCallback(IResult result, [CanBeNull] Callback callback, string operation = null)
		{
			if (result.Failed)
			{
				global::UnityEngine.Debug.LogErrorFormat("<color=red> operation {0} failed: {1}</color>", new object[]
				{
					operation ?? "NULL",
					result.Error
				});
			}
			if (callback != null)
			{
				callback(result);
			}
		}

		// Token: 0x0600CED9 RID: 52953 RVA: 0x00200280 File Offset: 0x001FE480
		public virtual bool CanExecute(EFT.InventoryLogic.Operations.AbstractOperation operation)
		{
			return true;
		}

		// Token: 0x0600CEDA RID: 52954 RVA: 0x0056250C File Offset: 0x0056070C
		public virtual void Execute(EFT.InventoryLogic.Operations.AbstractOperation operation, [CanBeNull] Callback callback)
		{
			ItemController.CG_Execute cg_Execute = new ItemController.CG_Execute();
			cg_Execute.ItemController = this;
			cg_Execute.operation = operation;
			cg_Execute.callback = callback;
			if (this.CanExecute(cg_Execute.operation))
			{
				cg_Execute.operation.Execute(new Callback(cg_Execute.method_0));
				return;
			}
			cg_Execute.operation.Dispose();
			Callback callback2 = cg_Execute.callback;
			if (callback2 == null)
			{
				return;
			}
			callback2.Fail(string.Format("Can't execute {0}", cg_Execute.operation), 1);
		}

		// Token: 0x0600CEDB RID: 52955 RVA: 0x00562588 File Offset: 0x00560788
		public void ProcessActivity(ItemEventArgs args)
		{
			if (args.Status == CommandStatus.Begin)
			{
				this.AddActiveEvent(args);
				return;
			}
			foreach (ItemEventArgs e in this.ActiveEvents)
			{
				if (!(e.GetType() != args.GetType()) && e.Item == args.Item)
				{
					this.RemoveActiveEvent(e);
					return;
				}
			}
			this.Logger.LogError("[{0}][{4}] {1} - No parent inventory {2} activity from item:{3}", new object[]
			{
				Time.frameCount,
				this.ID,
				args.GetType(),
				args.Item,
				this.Name
			});
		}

		// Token: 0x0600CEDC RID: 52956 RVA: 0x00562658 File Offset: 0x00560858
		public void RaiseAddEvent(AddItemEventArgs args)
		{
			ItemController.CG_RaiseAddEvent cg_RaiseAddEvent = new ItemController.CG_RaiseAddEvent();
			cg_RaiseAddEvent.ItemController = this;
			this.ProcessActivity(args);
			foreach (IAddHandler addHandler in this.CacheHandlers<IAddHandler>())
			{
				addHandler.SafeOnItemAddedInvoke(args);
			}
			this.SafeAddItemEventInvoke(args);
			InventoryController inventoryController = this as InventoryController;
			if (inventoryController != null)
			{
				Magazine magazine = args.Item as Magazine;
				if (magazine != null && inventoryController.ID == args.To.GetOwner().ID && inventoryController.Profile.SkillsInfo.IsMagDrillsInstantCheck)
				{
					this.StrictCheckMagazine(magazine, true, inventoryController.Profile.MagDrillsMastering, false, false);
				}
				if (args.Item.QuestItem)
				{
					inventoryController.Profile.AddToCarriedQuestItems(args.Item.TemplateId);
				}
				return;
			}
			if (args.To is OwnerItself)
			{
				return;
			}
			Item parentItem = args.To.Container.ParentItem;
			cg_RaiseAddEvent.parentMagazine = parentItem as Magazine;
			if (cg_RaiseAddEvent.parentMagazine != null && args.Status == CommandStatus.Succeed)
			{
				this.CheckMagazineAmmoDepend(cg_RaiseAddEvent.parentMagazine, new Action(cg_RaiseAddEvent.method_0), false, false);
			}
		}

		// Token: 0x0600CEDD RID: 52957 RVA: 0x00200283 File Offset: 0x001FE483
		public void RaiseExamineEvent(ExamineItemEventArgs args)
		{
			this.ProcessActivity(args);
			this.SafeExamineEvent(args);
			if (args.Status == CommandStatus.Succeed && Singleton<Handbook>.Instantiated)
			{
				Singleton<Handbook>.Instance.ExamineItem(args.Item.TemplateId);
			}
		}

		// Token: 0x0600CEDE RID: 52958 RVA: 0x002002BD File Offset: 0x001FE4BD
		public void RaiseInOutProcessEvents(InOutHandsProcessEventArgs args)
		{
			this.ProcessActivity(args);
		}

		// Token: 0x0600CEDF RID: 52959 RVA: 0x005627A0 File Offset: 0x005609A0
		public void RaiseLoadMagazineEvent(LoadMagazineEventArgs args)
		{
			this.ProcessActivity(args);
			foreach (ILoadMagazineHandler loadMagazineHandler in this.CacheHandlers<ILoadMagazineHandler>())
			{
				loadMagazineHandler.SafeOnLoadMagazineInvoke(args);
			}
		}

		// Token: 0x0600CEE0 RID: 52960 RVA: 0x005627F4 File Offset: 0x005609F4
		public void RaiseUnloadMagazineEvent(UnloadMagazineEventArgs args)
		{
			this.ProcessActivity(args);
			foreach (IUnloadMagazineHandler unloadMagazineHandler in this.CacheHandlers<IUnloadMagazineHandler>())
			{
				unloadMagazineHandler.SafeOnUnloadMagazineInvoke(args);
			}
		}

		// Token: 0x0600CEE1 RID: 52961 RVA: 0x00562848 File Offset: 0x00560A48
		public void RaiseInventoryCheckMagazine(Magazine item, float time, bool status)
		{
			foreach (IInventoryMagazineCheckHandler inventoryMagazineCheckHandler in this.CacheHandlers<IInventoryMagazineCheckHandler>())
			{
				inventoryMagazineCheckHandler.SafeOnInventoryMagazineCheckInvoke(item, time, status);
			}
		}

		// Token: 0x0600CEE2 RID: 52962 RVA: 0x00562898 File Offset: 0x00560A98
		public void RaiseRemoveEvent(RemoveItemEventArgs args)
		{
			ItemController.CG_RaiseRemoveEvent cg_RaiseRemoveEvent = new ItemController.CG_RaiseRemoveEvent();
			cg_RaiseRemoveEvent.ItemController = this;
			this.ProcessActivity(args);
			this.SafeRemoveItemEvent(args);
			foreach (IRemoveHandler removeHandler in this.CacheHandlers<IRemoveHandler>())
			{
				removeHandler.SafeOnItemRemovedInvoke(args);
			}
			if (args.From is OwnerItself)
			{
				return;
			}
			cg_RaiseRemoveEvent.magazine = (args.From.Container.ParentItem as Magazine) ?? (args.Item as Magazine);
			if (cg_RaiseRemoveEvent.magazine != null && args.Status == CommandStatus.Succeed)
			{
				this.CheckMagazineAmmoDepend(cg_RaiseRemoveEvent.magazine, new Action(cg_RaiseRemoveEvent.method_0), false, false);
			}
		}

		// Token: 0x0600CEE3 RID: 52963 RVA: 0x00562964 File Offset: 0x00560B64
		public void RaiseEvent(RefreshItemEventArgs args)
		{
			ItemController.CG_RaiseEvent cg_RaiseEvent = new ItemController.CG_RaiseEvent();
			cg_RaiseEvent.ItemController = this;
			foreach (IRefreshHandler refreshHandler in this.CacheHandlers<IRefreshHandler>())
			{
				refreshHandler.SafeOnRefreshItemInvoke(args);
			}
			if (args.CheckMagazine)
			{
				Item item = args.Item;
				cg_RaiseEvent.magazine = item as Magazine;
				if (cg_RaiseEvent.magazine != null)
				{
					this.CheckMagazineAmmoDepend(cg_RaiseEvent.magazine, new Action(cg_RaiseEvent.method_0), false, false);
				}
			}
			this.SafeRefreshItemEvent(args);
		}

		// Token: 0x0600CEE4 RID: 52964 RVA: 0x00562A04 File Offset: 0x00560C04
		public void CallMagazineChanged(Magazine magazine)
		{
			foreach (IMagazineChangedHandler magazineChangedHandler in this.CacheHandlers<IMagazineChangedHandler>())
			{
				magazineChangedHandler.SafeOnMagazineChangeInvoke(magazine);
			}
		}

		// Token: 0x0600CEE5 RID: 52965 RVA: 0x00562A50 File Offset: 0x00560C50
		public void RaiseEvent(DrainItemEventArgs args)
		{
			this.ProcessActivity(args);
			foreach (IDrainHandler drainHandler in this.CacheHandlers<IDrainHandler>())
			{
				drainHandler.SafeOnDrainInvoke(args);
			}
		}

		// Token: 0x0600CEE6 RID: 52966 RVA: 0x00562AA4 File Offset: 0x00560CA4
		public virtual void RaiseBindItemEvent(BindItemEventArgs args)
		{
			ItemController.InventoryLogger logger = this.Logger;
			string[] array = new string[6];
			array[0] = "ItemController cannot have bound items: ";
			array[1] = this.ID;
			array[2] = " - ";
			array[3] = args.Index.ToString();
			array[4] = " - ";
			int num = 5;
			Item item = args.Item;
			array[num] = ((item != null) ? item.ToString() : null);
			logger.LogWarn(string.Concat(array), Array.Empty<object>());
		}

		// Token: 0x0600CEE7 RID: 52967 RVA: 0x00562B18 File Offset: 0x00560D18
		public virtual void RaiseUnbindItemEvent(UnbindItemEventArgs args)
		{
			ItemController.InventoryLogger logger = this.Logger;
			string[] array = new string[6];
			array[0] = "ItemController cannot have bound items: ";
			array[1] = this.ID;
			array[2] = " - ";
			array[3] = args.Index.ToString();
			array[4] = " - ";
			int num = 5;
			Item item = args.Item;
			array[num] = ((item != null) ? item.ToString() : null);
			logger.LogWarn(string.Concat(array), Array.Empty<object>());
		}

		// Token: 0x0600CEE8 RID: 52968 RVA: 0x002002C6 File Offset: 0x001FE4C6
		public virtual void CheckMagazineAmmoDepend(Magazine magazine, Action callback, bool useOperation, bool allowUncheck = false)
		{
		}

		// Token: 0x0600CEE9 RID: 52969 RVA: 0x002002C8 File Offset: 0x001FE4C8
		public virtual void StrictCheckMagazine(Magazine magazine, bool status, int skill = 0, bool notify = false, bool useOperation = true)
		{
		}

		// Token: 0x0600CEEA RID: 52970 RVA: 0x002002CA File Offset: 0x001FE4CA
		public void RaiseCreateMapMarkerEvent(CreateMapMarkerEventArgs args)
		{
			this.ProcessActivity(args);
			this.SafeCreateMapMarkerEvent(args);
		}

		// Token: 0x0600CEEB RID: 52971 RVA: 0x002002DA File Offset: 0x001FE4DA
		public void RaiseEditMapMarkerEvent(EditMapMarkerEventArgs args)
		{
			this.ProcessActivity(args);
			this.SafeEditMapMarkerEvent(args);
		}

		// Token: 0x0600CEEC RID: 52972 RVA: 0x002002EA File Offset: 0x001FE4EA
		public void RaiseDeleteMapMarkerEvent(DeleteMapMarkerEventArgs args)
		{
			this.ProcessActivity(args);
			this.SafeDeleteMapMarkerEvent(args);
		}

		// Token: 0x0600CEED RID: 52973 RVA: 0x00562B8C File Offset: 0x00560D8C
		public async Task RunOperation(ExamineOperation examineOperation, Callback callback)
		{
			await TasksExtensions.Delay(examineOperation.ExamineTime);
			callback.Succeed();
		}

		// Token: 0x0600CEEE RID: 52974 RVA: 0x002002FA File Offset: 0x001FE4FA
		public void CallPlayerExamineEvent(ExamineItemEventArgs args)
		{
			this.SafePlayerExamineEvent(args);
		}

		// Token: 0x0600CEEF RID: 52975 RVA: 0x00200303 File Offset: 0x001FE503
		public IEnumerable<T> CacheHandlers<T>() where T : class, IItemRelatedView
		{
			ItemController.CG_CacheHandlers<T> cg_CacheHandlers = new ItemController.CG_CacheHandlers<T>(-2);
			cg_CacheHandlers.ItemController = this;
			return cg_CacheHandlers;
		}

		// Token: 0x0600CEF0 RID: 52976 RVA: 0x00200313 File Offset: 0x001FE513
		public ItemAddress CreateItemAddress()
		{
			return new ItemController.ProtectedOwnerItself(this);
		}

		// Token: 0x0600CEF1 RID: 52977 RVA: 0x0020031B File Offset: 0x001FE51B
		ItemAddress IContainer.CreateItemAddress(ItemAddressDescriptor descriptor)
		{
			return this.CreateItemAddress();
		}

		// Token: 0x0600CEF2 RID: 52978 RVA: 0x00200323 File Offset: 0x001FE523
		public ItemAddress ToItemAddress(ItemAddressDescriptor descriptor)
		{
			return this.FindContainer(descriptor.Container).CreateItemAddress(descriptor);
		}

		// Token: 0x0600CEF3 RID: 52979 RVA: 0x00562BD8 File Offset: 0x00560DD8
		public virtual IContainer FindContainer(ContainerDescriptor container)
		{
			if (container.ParentId == this.RootItem.Id && container.ContainerId == this.ID)
			{
				return this;
			}
			ContainerCollection containerCollection = this.RootItem as ContainerCollection;
			if (containerCollection != null)
			{
				ContainerCollection containerCollection2 = containerCollection;
				string containerId = container.ContainerId;
				MongoID? parentId = container.ParentId;
				IContainer container2;
				if (containerCollection2.TryFindContainer(containerId, (parentId != null) ? parentId.GetValueOrDefault() : null, out container2))
				{
					return container2;
				}
			}
			throw new InventoryException(string.Format("Could not find container ({0}) in owner {1}", container, this.RootItem));
		}

		// Token: 0x0600CEF4 RID: 52980 RVA: 0x00562C9C File Offset: 0x00560E9C
		public OperationResult ExecutePossibleAction(ItemContext itemContext, Item targetItem, bool partialTransferOnly, bool simulate)
		{
			ItemController.CG_ExecutePossibleAction1 cg_ExecutePossibleAction;
			cg_ExecutePossibleAction.targetItem = targetItem;
			cg_ExecutePossibleAction.ItemController = this;
			cg_ExecutePossibleAction.simulate = simulate;
			cg_ExecutePossibleAction.item = itemContext.Item;
			NoPossibleActionsError noPossibleActionsError = new NoPossibleActionsError(cg_ExecutePossibleAction.item);
			bool mergeAvailable = itemContext.MergeAvailable;
			bool splitAvailable = itemContext.SplitAvailable;
			partialTransferOnly &= itemContext.SplitAvailable;
			Error error = noPossibleActionsError;
			if (mergeAvailable)
			{
				if (partialTransferOnly)
				{
					return this.CG_ExecutePossibleAction2(ref error, ref cg_ExecutePossibleAction);
				}
				OperationResult operationResult = this.CG_ExecutePossibleAction(ref error, ref cg_ExecutePossibleAction);
				if (operationResult.Succeeded)
				{
					return operationResult;
				}
			}
			IApplicable applicable = cg_ExecutePossibleAction.targetItem as IApplicable;
			if (applicable != null)
			{
				OperationResult operationResult2 = this.CG_ExecutePossibleAction1(applicable, ref error, ref cg_ExecutePossibleAction);
				if (operationResult2.Succeeded && itemContext.IsOperationAllowed(operationResult2.Value))
				{
					return operationResult2;
				}
			}
			if (mergeAvailable && splitAvailable)
			{
				OperationResult operationResult3 = this.CG_ExecutePossibleAction2(ref error, ref cg_ExecutePossibleAction);
				if (operationResult3.Succeeded)
				{
					return operationResult3;
				}
			}
			return error;
		}

		// Token: 0x0600CEF5 RID: 52981 RVA: 0x00562D80 File Offset: 0x00560F80
		public OperationResult ExecutePossibleAction(ItemContext itemContext, ItemAddress to, bool partialTransferOnly, bool simulate)
		{
			ItemController.CG_ExecutePossibleAction cg_ExecutePossibleAction;
			cg_ExecutePossibleAction.to = to;
			cg_ExecutePossibleAction.ItemController = this;
			cg_ExecutePossibleAction.simulate = simulate;
			cg_ExecutePossibleAction.item = itemContext.Item;
			CannotApplyItemError cannotApplyItemError = new CannotApplyItemError(cg_ExecutePossibleAction.item, cg_ExecutePossibleAction.to.GetRootItem());
			if (cg_ExecutePossibleAction.to is SlotItemAddress && !this.Examined(cg_ExecutePossibleAction.item))
			{
				return new ItemNotExaminedError(cg_ExecutePossibleAction.item);
			}
			partialTransferOnly &= itemContext.SplitAvailable;
			Error error = cannotApplyItemError;
			if (partialTransferOnly)
			{
				return this.CG_ExecutePossibleAction3(ref error, ref cg_ExecutePossibleAction);
			}
			OperationResult operationResult = this.CG_ExecutePossibleAction4(ref error, ref cg_ExecutePossibleAction);
			if (operationResult.Succeeded)
			{
				return operationResult;
			}
			if (itemContext.SplitAvailable)
			{
				operationResult = this.CG_ExecutePossibleAction3(ref error, ref cg_ExecutePossibleAction);
			}
			else
			{
				error = cannotApplyItemError;
			}
			if (!operationResult.Succeeded)
			{
				return error;
			}
			return operationResult;
		}

		// Token: 0x0600CEF6 RID: 52982 RVA: 0x00562E50 File Offset: 0x00561050
		[CompilerGenerated]
		public OperationResult CG_ExecutePossibleAction(ref Error error, ref ItemController.CG_ExecutePossibleAction1 struct897_0)
		{
			OperationResult<MergeResult> operationResult = ItemManipulator.Merge(struct897_0.item, struct897_0.targetItem, this, struct897_0.simulate);
			if (operationResult.Failed)
			{
				InventoryError inventoryError = operationResult.Error as InventoryError;
				if (inventoryError != null)
				{
					error = inventoryError;
				}
			}
			return operationResult;
		}

		// Token: 0x0600CEF7 RID: 52983 RVA: 0x00562E98 File Offset: 0x00561098
		[CompilerGenerated]
		public OperationResult CG_ExecutePossibleAction1(IApplicable applicable, ref Error error, ref ItemController.CG_ExecutePossibleAction1 struct897_0)
		{
			OperationResult operationResult = applicable.Apply(this, struct897_0.item, int.MaxValue, struct897_0.simulate);
			if (operationResult.Failed)
			{
				InventoryError inventoryError = operationResult.Error as InventoryError;
				if (inventoryError != null)
				{
					error = inventoryError;
				}
			}
			return operationResult;
		}

		// Token: 0x0600CEF8 RID: 52984 RVA: 0x00562EDC File Offset: 0x005610DC
		[CompilerGenerated]
		public OperationResult CG_ExecutePossibleAction2(ref Error error, ref ItemController.CG_ExecutePossibleAction1 struct897_0)
		{
			OperationResult<TransferResult> operationResult = ItemManipulator.TransferMax(struct897_0.item, struct897_0.targetItem, int.MaxValue, this, struct897_0.simulate);
			if (operationResult.Failed)
			{
				InventoryError inventoryError = operationResult.Error as InventoryError;
				if (inventoryError != null)
				{
					error = inventoryError;
				}
			}
			return operationResult;
		}

		// Token: 0x0600CEF9 RID: 52985 RVA: 0x00562F2C File Offset: 0x0056112C
		[CompilerGenerated]
		public OperationResult CG_ExecutePossibleAction3(ref Error error, ref ItemController.CG_ExecutePossibleAction struct898_0)
		{
			OperationResult<SplitResult> operationResult = ItemManipulator.SplitMax(struct898_0.item, int.MaxValue, struct898_0.to, this, this, struct898_0.simulate);
			if (operationResult.Failed)
			{
				InventoryError inventoryError = operationResult.Error as InventoryError;
				if (inventoryError != null)
				{
					error = inventoryError;
				}
			}
			return operationResult;
		}

		// Token: 0x0600CEFA RID: 52986 RVA: 0x00562F7C File Offset: 0x0056117C
		[CompilerGenerated]
		public OperationResult CG_ExecutePossibleAction4(ref Error error, ref ItemController.CG_ExecutePossibleAction struct898_0)
		{
			OperationResult<MoveResult> operationResult = ItemManipulator.Move(struct898_0.item, struct898_0.to, this, struct898_0.simulate);
			if (operationResult.Failed)
			{
				InventoryError inventoryError = operationResult.Error as InventoryError;
				if (inventoryError != null)
				{
					error = inventoryError;
				}
			}
			return operationResult;
		}

		// Token: 0x0400A133 RID: 41267
		public const int CANT_EXECUTE_ERROR_CODE = 1;

		// Token: 0x0400A134 RID: 41268
		public readonly ItemController.InventoryLogger Logger;

		// Token: 0x0400A135 RID: 41269
		[CompilerGenerated]
		private Action<AddItemEventArgs> _addItemEvent;

		// Token: 0x0400A136 RID: 41270
		[CompilerGenerated]
		[NonSerialized]
		public ISearchController _searchController;

		// Token: 0x0400A137 RID: 41271
		[CompilerGenerated]
		private Action<RemoveItemEventArgs> _removeItemEvent;

		// Token: 0x0400A138 RID: 41272
		[CompilerGenerated]
		private Action<ExamineItemEventArgs> _examineEvent;

		// Token: 0x0400A139 RID: 41273
		[CompilerGenerated]
		private Action<ExamineItemEventArgs> _playerExamineEvent;

		// Token: 0x0400A13A RID: 41274
		[CompilerGenerated]
		private Action<Weapon> _onChamberCheck;

		// Token: 0x0400A13B RID: 41275
		[CompilerGenerated]
		private Action<CreateMapMarkerEventArgs> _createMapMarkerEvent;

		// Token: 0x0400A13C RID: 41276
		[CompilerGenerated]
		private Action<EditMapMarkerEventArgs> _editMapMarkerEvent;

		// Token: 0x0400A13D RID: 41277
		[CompilerGenerated]
		private Action<DeleteMapMarkerEventArgs> _deleteMapMarkerEvent;

		// Token: 0x0400A13E RID: 41278
		[CompilerGenerated]
		private Action<RefreshItemEventArgs> _refreshItemEvent;

		// Token: 0x0400A13F RID: 41279
		[CompilerGenerated]
		private Action<ItemEventArgs> _activeEventAdded;

		// Token: 0x0400A140 RID: 41280
		[CompilerGenerated]
		private Action<ItemEventArgs> _activeEventsChanged;

		// Token: 0x0400A141 RID: 41281
		[CompilerGenerated]
		private Action<bool> _onLockedStatusChange;

		// Token: 0x0400A142 RID: 41282
		[NonSerialized]
		public HashSet<IItemRelatedView> Views = new HashSet<IItemRelatedView>();

		// Token: 0x0400A143 RID: 41283
		[NonSerialized]
		public List<IItemRelatedView> _cachedViews = new List<IItemRelatedView>(128);

		// Token: 0x0400A144 RID: 41284
		[NonSerialized]
		public ushort _nextOperationId;

		// Token: 0x0400A145 RID: 41285
		[NonSerialized]
		public MongoID _currentId = MongoID.Generate(true);

		// Token: 0x0400A146 RID: 41286
		[NonSerialized]
		public bool _locked;

		// Token: 0x0400A147 RID: 41287
		[CompilerGenerated]
		[NonSerialized]
		public string _iD;

		// Token: 0x0400A148 RID: 41288
		[CompilerGenerated]
		[NonSerialized]
		public ItemFilter[] _filters;

		// Token: 0x0400A149 RID: 41289
		[CompilerGenerated]
		[NonSerialized]
		public Item _rootItem;

		// Token: 0x0400A14A RID: 41290
		[CompilerGenerated]
		[NonSerialized]
		public string _name;

		// Token: 0x0400A14B RID: 41291
		[CompilerGenerated]
		[NonSerialized]
		public bool _canBeLocalized;

		// Token: 0x0400A14C RID: 41292
		[CompilerGenerated]
		[NonSerialized]
		public EOwnerType _ownerType;

		// Token: 0x0400A14D RID: 41293
		[CompilerGenerated]
		[NonSerialized]
		public List<ItemEventArgs> _activeEvents;

		// Token: 0x0400A14E RID: 41294
		[NonSerialized]
		public List<Item> _allocatedItemsList = new List<Item>();

		// Token: 0x02003174 RID: 12660
		public class ProtectedOwnerItself : OwnerItself
		{
			// Token: 0x060141D4 RID: 82388 RVA: 0x002529B5 File Offset: 0x00250BB5
			public ProtectedOwnerItself(IItemOwner owner)
				: base(owner)
			{
			}
		}

		// Token: 0x02003175 RID: 12661
		public class InventoryLogger
		{
			// Token: 0x060141D5 RID: 82389 RVA: 0x002529BE File Offset: 0x00250BBE
			public InventoryLogger(ItemController itemController)
			{
				this._logger = new ItemController.InventoryLogger.InternalInventoryLogger(itemController.GetDescription());
			}

			// Token: 0x060141D6 RID: 82390 RVA: 0x002529D7 File Offset: 0x00250BD7
			public void LogError(string format, params object[] args)
			{
				this._logger.LogError(format, args);
			}

			// Token: 0x060141D7 RID: 82391 RVA: 0x002529E6 File Offset: 0x00250BE6
			public void LogWarn(string format, params object[] args)
			{
				this._logger.LogWarn(format, args);
			}

			// Token: 0x060141D8 RID: 82392 RVA: 0x002529F5 File Offset: 0x00250BF5
			[Conditional("DEBUG")]
			[Conditional("CONSOLE")]
			[Conditional("SERVER")]
			public void LogInfo(string format, params object[] args)
			{
				this._logger.LogInfo(format, args);
			}

			// Token: 0x060141D9 RID: 82393 RVA: 0x00252A04 File Offset: 0x00250C04
			[Conditional("DEBUG")]
			[Conditional("CONSOLE")]
			[Conditional("SERVER")]
			public void LogDebug(string format, params object[] args)
			{
				this._logger.LogDebug(format, args);
			}

			// Token: 0x060141DA RID: 82394 RVA: 0x00252A13 File Offset: 0x00250C13
			[Conditional("DEBUG")]
			[Conditional("CONSOLE")]
			[Conditional("SERVER")]
			public void LogTrace(string format, params object[] args)
			{
				this._logger.LogTrace(format, args);
			}

			// Token: 0x04010C25 RID: 68645
			[NonSerialized]
			public ItemController.InventoryLogger.InternalInventoryLogger _logger;

			// Token: 0x02003A7C RID: 14972
			public class InternalInventoryLogger : AbstractLogger
			{
				// Token: 0x0601611A RID: 90394 RVA: 0x0026973E File Offset: 0x0026793E
				public InternalInventoryLogger(string controllerDescription)
					: base("inventory", LoggerMode.Add, false)
				{
					this._controllerDescription = controllerDescription;
				}

				// Token: 0x0601611B RID: 90395 RVA: 0x007348F4 File Offset: 0x00732AF4
				public override void Log(LogLevel logLevel, string format, params object[] args)
				{
					if (base.IsEnabled(logLevel))
					{
						string text = string.Format(format, args);
						base.Log(logLevel, "[{0}]{1}", new object[] { this._controllerDescription, text });
					}
				}

				// Token: 0x0601611C RID: 90396 RVA: 0x00734934 File Offset: 0x00732B34
				public override void LogFormat(LogType logType, string format, params object[] args)
				{
					if (base.IsEnabled(AbstractLogger.ConvertLogTypeToLogLevel(logType)))
					{
						string text = string.Format(format, args);
						base.LogFormat(logType, "[{0}]{1}", new object[] { this._controllerDescription, text });
					}
				}

				// Token: 0x04012BA3 RID: 76707
				[NonSerialized]
				public string _controllerDescription;
			}
		}

		// Token: 0x02003176 RID: 12662
		[CompilerGenerated]
		[Serializable]
		public class CG_Class2444
		{
			// Token: 0x060141DD RID: 82397 RVA: 0x00252A36 File Offset: 0x00250C36
			public bool method_0(ItemEventArgs x)
			{
				return x is RemoveFromHandsEventArgs || x is SetInHandsEventArgs;
			}

			// Token: 0x060141DE RID: 82398 RVA: 0x00252A4B File Offset: 0x00250C4B
			public bool method_1(ItemEventArgs x)
			{
				return x is IItemInHandsEventArgs;
			}

			// Token: 0x060141DF RID: 82399 RVA: 0x00252A56 File Offset: 0x00250C56
			public bool method_2(ItemEventArgs x)
			{
				return x is IUninterruptibleEventArgs;
			}

			// Token: 0x04010C26 RID: 68646
			public static readonly ItemController.CG_Class2444 CG_Class2444 = new ItemController.CG_Class2444();

			// Token: 0x04010C27 RID: 68647
			public static Func<ItemEventArgs, bool> func_0;

			// Token: 0x04010C28 RID: 68648
			public static Func<ItemEventArgs, bool> func_1;

			// Token: 0x04010C29 RID: 68649
			public static Func<ItemEventArgs, bool> func_2;
		}

		// Token: 0x02003177 RID: 12663
		[CompilerGenerated]
		public class CG_SelectEvents<T> where T : ItemEventArgs
		{
			// Token: 0x060141E1 RID: 82401 RVA: 0x00252A69 File Offset: 0x00250C69
			public bool method_0(T activeEvent)
			{
				return this.item == null || this.item == activeEvent.Item;
			}

			// Token: 0x04010C2A RID: 68650
			public Item item;
		}

		// Token: 0x02003178 RID: 12664
		[CompilerGenerated]
		public class CG_SelectEvents
		{
			// Token: 0x060141E3 RID: 82403 RVA: 0x00252A90 File Offset: 0x00250C90
			public bool method_0(ItemEventArgs activeEvent)
			{
				return this.item == activeEvent.Item;
			}

			// Token: 0x04010C2B RID: 68651
			public Item item;
		}

		// Token: 0x02003179 RID: 12665
		[CompilerGenerated]
		public class CG_CheckItemAction
		{
			// Token: 0x060141E5 RID: 82405 RVA: 0x00252AA8 File Offset: 0x00250CA8
			public bool method_0(Item i)
			{
				return i == this.inOutHandsProcess.Item;
			}

			// Token: 0x060141E6 RID: 82406 RVA: 0x00252AB8 File Offset: 0x00250CB8
			public bool method_1(Item i)
			{
				return i == this.inOutHandsProcess.Item;
			}

			// Token: 0x04010C2C RID: 68652
			public InOutHandsProcessEventArgs inOutHandsProcess;
		}

		// Token: 0x0200317A RID: 12666
		[CompilerGenerated]
		public class CG_TryRunNetworkTransaction
		{
			// Token: 0x060141E8 RID: 82408 RVA: 0x00252AD0 File Offset: 0x00250CD0
			public void method_0(IResult result)
			{
				this.callbackTask.SetResult(result);
				Callback callback = this.callback;
				if (callback == null)
				{
					return;
				}
				callback(result);
			}

			// Token: 0x04010C2D RID: 68653
			public TaskCompletionSource<IResult> callbackTask;

			// Token: 0x04010C2E RID: 68654
			public Callback callback;
		}

		// Token: 0x0200317B RID: 12667
		[CompilerGenerated]
		public class CG_Execute
		{
			// Token: 0x060141EA RID: 82410 RVA: 0x006E1DBC File Offset: 0x006DFFBC
			public void method_0(IResult result)
			{
				if (!result.Succeed)
				{
					this.ItemController.Logger.LogError("[{0}][{5}] {1} - Local operation failed: {2} - {3}\r\nError: {4}", new object[]
					{
						Time.frameCount,
						this.ItemController.ID,
						this.operation.Id,
						this.operation,
						result.Error,
						this.ItemController.Name
					});
				}
				Callback callback = this.callback;
				if (callback == null)
				{
					return;
				}
				callback(result);
			}

			// Token: 0x04010C2F RID: 68655
			public ItemController ItemController;

			// Token: 0x04010C30 RID: 68656
			public EFT.InventoryLogic.Operations.AbstractOperation operation;

			// Token: 0x04010C31 RID: 68657
			public Callback callback;
		}

		// Token: 0x0200317C RID: 12668
		[CompilerGenerated]
		public class CG_RaiseAddEvent
		{
			// Token: 0x060141EC RID: 82412 RVA: 0x00252AFF File Offset: 0x00250CFF
			public void method_0()
			{
				this.ItemController.CallMagazineChanged(this.parentMagazine);
			}

			// Token: 0x04010C32 RID: 68658
			public ItemController ItemController;

			// Token: 0x04010C33 RID: 68659
			public Magazine parentMagazine;
		}

		// Token: 0x0200317D RID: 12669
		[CompilerGenerated]
		public class CG_RaiseRemoveEvent
		{
			// Token: 0x060141EE RID: 82414 RVA: 0x00252B1A File Offset: 0x00250D1A
			public void method_0()
			{
				this.ItemController.CallMagazineChanged(this.magazine);
			}

			// Token: 0x04010C34 RID: 68660
			public ItemController ItemController;

			// Token: 0x04010C35 RID: 68661
			public Magazine magazine;
		}

		// Token: 0x0200317E RID: 12670
		[CompilerGenerated]
		public class CG_RaiseEvent
		{
			// Token: 0x060141F0 RID: 82416 RVA: 0x00252B35 File Offset: 0x00250D35
			public void method_0()
			{
				this.ItemController.CallMagazineChanged(this.magazine);
			}

			// Token: 0x04010C36 RID: 68662
			public ItemController ItemController;

			// Token: 0x04010C37 RID: 68663
			public Magazine magazine;
		}

		// Token: 0x0200317F RID: 12671
		[CompilerGenerated]
		[StructLayout(LayoutKind.Auto)]
		public struct CG_ExecutePossibleAction1
		{
			// Token: 0x04010C38 RID: 68664
			public Item item;

			// Token: 0x04010C39 RID: 68665
			public Item targetItem;

			// Token: 0x04010C3A RID: 68666
			public ItemController ItemController;

			// Token: 0x04010C3B RID: 68667
			public bool simulate;
		}

		// Token: 0x02003180 RID: 12672
		[CompilerGenerated]
		[StructLayout(LayoutKind.Auto)]
		public struct CG_ExecutePossibleAction
		{
			// Token: 0x04010C3C RID: 68668
			public Item item;

			// Token: 0x04010C3D RID: 68669
			public ItemAddress to;

			// Token: 0x04010C3E RID: 68670
			public ItemController ItemController;

			// Token: 0x04010C3F RID: 68671
			public bool simulate;
		}
	}
}

using System;
using System.Collections.Generic;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.InventoryLogic.Operations;
using JetBrains.Annotations;

namespace EFT.InventoryLogic
{
	// Token: 0x02001A18 RID: 6680
	public interface IItemOwner : IContainer, IItemContainer
	{
		// Token: 0x14000360 RID: 864
		// (add) Token: 0x0600CCD9 RID: 52441
		// (remove) Token: 0x0600CCDA RID: 52442
		event Action<AddItemEventArgs> AddItemEvent;

		// Token: 0x14000361 RID: 865
		// (add) Token: 0x0600CCDB RID: 52443
		// (remove) Token: 0x0600CCDC RID: 52444
		event Action<RemoveItemEventArgs> RemoveItemEvent;

		// Token: 0x14000362 RID: 866
		// (add) Token: 0x0600CCDD RID: 52445
		// (remove) Token: 0x0600CCDE RID: 52446
		event Action<ExamineItemEventArgs> PlayerExamineEvent;

		// Token: 0x14000363 RID: 867
		// (add) Token: 0x0600CCDF RID: 52447
		// (remove) Token: 0x0600CCE0 RID: 52448
		event Action<CreateMapMarkerEventArgs> CreateMapMarkerEvent;

		// Token: 0x14000364 RID: 868
		// (add) Token: 0x0600CCE1 RID: 52449
		// (remove) Token: 0x0600CCE2 RID: 52450
		event Action<EditMapMarkerEventArgs> EditMapMarkerEvent;

		// Token: 0x14000365 RID: 869
		// (add) Token: 0x0600CCE3 RID: 52451
		// (remove) Token: 0x0600CCE4 RID: 52452
		event Action<DeleteMapMarkerEventArgs> DeleteMapMarkerEvent;

		// Token: 0x14000366 RID: 870
		// (add) Token: 0x0600CCE5 RID: 52453
		// (remove) Token: 0x0600CCE6 RID: 52454
		event Action<RefreshItemEventArgs> RefreshItemEvent;

		// Token: 0x14000367 RID: 871
		// (add) Token: 0x0600CCE7 RID: 52455
		// (remove) Token: 0x0600CCE8 RID: 52456
		event Action<ItemEventArgs> ActiveEventsChanged;

		// Token: 0x170022E7 RID: 8935
		// (get) Token: 0x0600CCE9 RID: 52457
		Item RootItem { get; }

		// Token: 0x170022E8 RID: 8936
		// (get) Token: 0x0600CCEA RID: 52458
		bool InboundTransfer { get; }

		// Token: 0x170022E9 RID: 8937
		// (get) Token: 0x0600CCEB RID: 52459
		// (set) Token: 0x0600CCEC RID: 52460
		bool Locked { get; set; }

		// Token: 0x170022EA RID: 8938
		// (get) Token: 0x0600CCED RID: 52461
		string ContainerName { get; }

		// Token: 0x170022EB RID: 8939
		// (get) Token: 0x0600CCEE RID: 52462
		EOwnerType OwnerType { get; }

		// Token: 0x170022EC RID: 8940
		// (get) Token: 0x0600CCEF RID: 52463
		ISearchController SearchController { get; }

		// Token: 0x0600CCF0 RID: 52464
		void InProcess(Item item, ItemAddress to, bool succeed, IInventoryOperation operation, Callback callback);

		// Token: 0x0600CCF1 RID: 52465
		void OutProcess(Item item, ItemAddress from, ItemAddress to, IInventoryOperation operation, Callback callback);

		// Token: 0x0600CCF2 RID: 52466
		void RaiseAddEvent(AddItemEventArgs args);

		// Token: 0x0600CCF3 RID: 52467
		void RaiseRemoveEvent(RemoveItemEventArgs args);

		// Token: 0x0600CCF4 RID: 52468
		void RaiseExamineEvent(ExamineItemEventArgs args);

		// Token: 0x0600CCF5 RID: 52469
		void RaiseLoadMagazineEvent(LoadMagazineEventArgs args);

		// Token: 0x0600CCF6 RID: 52470
		void RaiseUnloadMagazineEvent(UnloadMagazineEventArgs args);

		// Token: 0x0600CCF7 RID: 52471
		void RaiseInventoryCheckMagazine(Magazine item, float time, bool status);

		// Token: 0x0600CCF8 RID: 52472
		void RaiseEvent(RefreshItemEventArgs args);

		// Token: 0x0600CCF9 RID: 52473
		void RaiseEvent(DrainItemEventArgs args);

		// Token: 0x0600CCFA RID: 52474
		void RaiseBindItemEvent(BindItemEventArgs args);

		// Token: 0x0600CCFB RID: 52475
		void RaiseUnbindItemEvent(UnbindItemEventArgs args);

		// Token: 0x0600CCFC RID: 52476
		void RaiseCreateMapMarkerEvent(CreateMapMarkerEventArgs args);

		// Token: 0x0600CCFD RID: 52477
		void RaiseEditMapMarkerEvent(EditMapMarkerEventArgs args);

		// Token: 0x0600CCFE RID: 52478
		void RaiseDeleteMapMarkerEvent(DeleteMapMarkerEventArgs args);

		// Token: 0x0600CCFF RID: 52479
		void RegisterView(IItemRelatedView view);

		// Token: 0x0600CD00 RID: 52480
		void UnregisterView(IItemRelatedView view);

		// Token: 0x0600CD01 RID: 52481
		IEnumerable<T> SelectEvents<T>(Item item = null) where T : ItemEventArgs;

		// Token: 0x0600CD02 RID: 52482
		IEnumerable<ItemEventArgs> SelectEvents(Item item);

		// Token: 0x0600CD03 RID: 52483
		Option CheckItemAction(Item item, [CanBeNull] ItemAddress location);

		// Token: 0x0600CD04 RID: 52484
		bool HasForeignEvents(Item item, ItemController controller);

		// Token: 0x0600CD05 RID: 52485
		[CanBeNull]
		ItemAddress ToItemAddress(ItemAddressDescriptor descriptor);
	}
}

using System;
using System.Collections.Generic;

namespace EFT.InventoryLogic
{
	// Token: 0x020018F2 RID: 6386
	public interface IContainer : IItemContainer
	{
		// Token: 0x17002068 RID: 8296
		// (get) Token: 0x0600C777 RID: 51063
		string ID { get; }

		// Token: 0x17002069 RID: 8297
		// (get) Token: 0x0600C778 RID: 51064
		ItemFilter[] Filters { get; }

		// Token: 0x1700206A RID: 8298
		// (get) Token: 0x0600C779 RID: 51065
		Item ParentItem { get; }

		// Token: 0x1700206B RID: 8299
		// (get) Token: 0x0600C77A RID: 51066
		EParentMergeType MergeContainerWithChildren { get; }

		// Token: 0x1700206C RID: 8300
		// (get) Token: 0x0600C77B RID: 51067
		IEnumerable<Item> Items { get; }

		// Token: 0x0600C77C RID: 51068
		ItemAddress CreateItemAddress(ItemAddressDescriptor descriptor);

		// Token: 0x0600C77D RID: 51069
		bool CheckCompatibility(Item item);

		// Token: 0x0600C77E RID: 51070
		int GetHashSum();

		// Token: 0x0600C77F RID: 51071
		bool TryFindLocationForItem(Item item, out ItemAddress location);
	}
}

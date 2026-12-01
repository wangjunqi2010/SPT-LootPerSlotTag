using System;
using Diz.LanguageExtensions;
using EFT.UnityProfilerWrapper;

namespace EFT.InventoryLogic
{
	// Token: 0x02001A5D RID: 6749
	public abstract class ItemAddress
	{
		// Token: 0x17002334 RID: 9012
		// (get) Token: 0x0600CEFB RID: 52987
		public abstract string ContainerName { get; }

		// Token: 0x0600CEFC RID: 52988 RVA: 0x00200337 File Offset: 0x001FE537
		public ItemAddress(IContainer container)
		{
			this.Container = container;
		}

		// Token: 0x0600CEFD RID: 52989
		public abstract Option<int> GetMaxAddCount(Item item);

		// Token: 0x0600CEFE RID: 52990
		public abstract OperationResult<ContainerAddResult> Add(Item item, bool simulate);

		// Token: 0x0600CEFF RID: 52991
		public abstract OperationResult<ContainerAddResult> AddWithoutRestrictions(Item item);

		// Token: 0x0600CF00 RID: 52992
		public abstract OperationResult<ContainerRemoveResult> Remove(Item item, bool simulate);

		// Token: 0x0600CF01 RID: 52993
		public abstract OperationResult<ContainerRemoveResult> RemoveWithoutRestrictions(Item item);

		// Token: 0x0600CF02 RID: 52994
		public abstract ItemAddressDescriptor ToDescriptor();

		// Token: 0x0600CF03 RID: 52995 RVA: 0x00200346 File Offset: 0x001FE546
		public virtual bool IsSpecialSlotAddress()
		{
			return false;
		}

		// Token: 0x0600CF04 RID: 52996 RVA: 0x00562FC4 File Offset: 0x005611C4
		public virtual Option CanAccept(Item item)
		{
			return default(Option);
		}

		// Token: 0x0600CF05 RID: 52997 RVA: 0x00562FDC File Offset: 0x005611DC
		public virtual void RaiseAddEvent(Item item, CommandStatus status, IItemOwner controller)
		{
			using (Profiler.BeginSampleWithToken("ItemLocations:24.RaiseAddEvent", "RaiseAddEvent"))
			{
				this.GetOwner().RaiseAddEvent(new AddItemEventArgs(item, this, status, controller));
				foreach (Item item2 in this.GetAllParentItems(false))
				{
					item2.ChildrenChanged.Invoke(item);
				}
			}
		}

		// Token: 0x0600CF06 RID: 52998 RVA: 0x0056306C File Offset: 0x0056126C
		public virtual void RaiseRemoveEvent(Item item, CommandStatus status, IItemOwner owner)
		{
			this.GetOwner().RaiseRemoveEvent(new RemoveItemEventArgs(item, this, status, owner));
			foreach (Item item2 in this.GetAllParentItems(false))
			{
				item2.ChildrenChanged.Invoke(item);
			}
		}

		// Token: 0x0600CF07 RID: 52999 RVA: 0x005630D4 File Offset: 0x005612D4
		public override bool Equals(object obj)
		{
			if (this != obj)
			{
				ItemAddress itemAddress = obj as ItemAddress;
				return itemAddress != null && this.Container == itemAddress.Container;
			}
			return true;
		}

		// Token: 0x0600CF08 RID: 53000 RVA: 0x00200349 File Offset: 0x001FE549
		public override int GetHashCode()
		{
			return this.Container.GetHashCode();
		}

		// Token: 0x0600CF09 RID: 53001 RVA: 0x00563104 File Offset: 0x00561304
		public virtual int GetHashSum()
		{
			int num = 2777 * this.Container.ID.GetHashCode();
			Item parentItem = this.Container.ParentItem;
			MongoID? mongoID = ((parentItem != null) ? new MongoID?(parentItem.TemplateId) : null);
			if (mongoID != null)
			{
				num += 7901 * mongoID.GetHashCode();
			}
			return num;
		}

		// Token: 0x0400A14F RID: 41295
		public readonly IContainer Container;
	}
}

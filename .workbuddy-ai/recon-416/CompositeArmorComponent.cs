using System;
using JetBrains.Annotations;

namespace EFT.InventoryLogic
{
	// Token: 0x020018A1 RID: 6305
	public class CompositeArmorComponent : ArmorComponent
	{
		// Token: 0x0600C5E7 RID: 50663 RVA: 0x001FAC1E File Offset: 0x001F8E1E
		public CompositeArmorComponent(Item item, IArmorComponentTemplate template, RepairableComponent repairable, TogglableComponent togglable, BuffComponent buff)
			: base(item, template, repairable, buff)
		{
			this.Togglable = togglable;
		}

		// Token: 0x0600C5E8 RID: 50664 RVA: 0x0054DB00 File Offset: 0x0054BD00
		public override bool ShotMatches(EBodyPartColliderType colliderType, EArmorPlateCollider armorPlateCollider)
		{
			return base.ShotMatches(colliderType, armorPlateCollider) & (this.Togglable == null || this.Togglable.On);
		}

		// Token: 0x04009BEA RID: 39914
		[CanBeNull]
		public readonly TogglableComponent Togglable;
	}
}

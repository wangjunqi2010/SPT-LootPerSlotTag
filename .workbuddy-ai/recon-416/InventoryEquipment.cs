using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace EFT.InventoryLogic
{
	// Token: 0x02001A3F RID: 6719
	public class InventoryEquipment : CompoundItem
	{
		// Token: 0x170022FB RID: 8955
		// (get) Token: 0x0600CDA2 RID: 52642 RVA: 0x001FF78E File Offset: 0x001FD98E
		public override bool IsContainer
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170022FC RID: 8956
		// (get) Token: 0x0600CDA3 RID: 52643 RVA: 0x001FF791 File Offset: 0x001FD991
		public override bool CanBePickedUp
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600CDA4 RID: 52644 RVA: 0x001FF794 File Offset: 0x001FD994
		public Slot GetSlot(EquipmentSlot slotName)
		{
			return this._cachedSlots[(int)slotName];
		}

		// Token: 0x170022FD RID: 8957
		// (get) Token: 0x0600CDA5 RID: 52645 RVA: 0x0055E2D8 File Offset: 0x0055C4D8
		public IReadOnlyList<Slot> ContainerSlots
		{
			get
			{
				if (this._containerSlots == null)
				{
					this._containerSlots = new List<Slot>
					{
						this.GetSlot(EquipmentSlot.Backpack),
						this.GetSlot(EquipmentSlot.TacticalVest),
						this.GetSlot(EquipmentSlot.Pockets)
					};
				}
				return this._containerSlots;
			}
		}

		// Token: 0x170022FE RID: 8958
		// (get) Token: 0x0600CDA6 RID: 52646 RVA: 0x0055E328 File Offset: 0x0055C528
		public IReadOnlyList<Slot> PaymentSlots
		{
			get
			{
				IReadOnlyList<Slot> readOnlyList;
				if ((readOnlyList = this._paymentSlots) == null)
				{
					List<Slot> list = new List<Slot>();
					list.Add(this.GetSlot(EquipmentSlot.Backpack));
					list.Add(this.GetSlot(EquipmentSlot.TacticalVest));
					list.Add(this.GetSlot(EquipmentSlot.Pockets));
					list.Add(this.GetSlot(EquipmentSlot.SecuredContainer));
					IReadOnlyList<Slot> readOnlyList2 = list;
					this._paymentSlots = list;
					readOnlyList = readOnlyList2;
				}
				return readOnlyList;
			}
		}

		// Token: 0x170022FF RID: 8959
		// (get) Token: 0x0600CDA7 RID: 52647 RVA: 0x0055E384 File Offset: 0x0055C584
		public IReadOnlyList<Slot> GrenadeThrowingSlots
		{
			get
			{
				IReadOnlyList<Slot> readOnlyList;
				if ((readOnlyList = this._grenadeThrowingSlots) == null)
				{
					List<Slot> list = new List<Slot>();
					list.Add(this.GetSlot(EquipmentSlot.TacticalVest));
					list.Add(this.GetSlot(EquipmentSlot.Pockets));
					IReadOnlyList<Slot> readOnlyList2 = list;
					this._grenadeThrowingSlots = list;
					readOnlyList = readOnlyList2;
				}
				return readOnlyList;
			}
		}

		// Token: 0x0600CDA8 RID: 52648 RVA: 0x0055E3C4 File Offset: 0x0055C5C4
		public InventoryEquipment(string id, InventoryEquipmentTemplate template)
			: base(id, template)
		{
			this._cachedSlots = new Slot[this.Slots.Length];
			foreach (Slot slot in this.Slots)
			{
				this._cachedSlots[(int)Enum.Parse(typeof(EquipmentSlot), slot.ID)] = slot;
			}
			Slot[] array = this.Slots;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].ConflictingSlots = this._cachedSlots.ToDictionary<Slot, string>(new Func<Slot, string>(InventoryEquipment.CG_Class2408.CG_Class2408.method_0));
			}
		}

		// Token: 0x0600CDA9 RID: 52649 RVA: 0x001FF79E File Offset: 0x001FD99E
		public static float GetTotalWeight(IEnumerable<Slot> slots)
		{
			return slots.Sum<Slot>(new Func<Slot, float>(InventoryEquipment.CG_Class2408.CG_Class2408.method_1));
		}

		// Token: 0x0600CDAA RID: 52650 RVA: 0x001FF7C5 File Offset: 0x001FD9C5
		public float GetEquipmentWeight()
		{
			return InventoryEquipment.GetTotalWeight(this.GetAllSlots());
		}

		// Token: 0x0600CDAB RID: 52651 RVA: 0x001FF7D2 File Offset: 0x001FD9D2
		public float GetEquipmentWeightEliteSkill()
		{
			return InventoryEquipment.GetTotalWeight(this._eliteStrengthNoWeaponsWeight.Select<EquipmentSlot, Slot>(new Func<EquipmentSlot, Slot>(this.GetSlot)));
		}

		// Token: 0x0400A042 RID: 41026
		public static readonly EquipmentSlot[] AllSlotNames = (EquipmentSlot[])Enum.GetValues(typeof(EquipmentSlot));

		// Token: 0x0400A043 RID: 41027
		public static readonly EquipmentSlot[] AllVisualSlotNames = new EquipmentSlot[]
		{
			EquipmentSlot.Backpack,
			EquipmentSlot.TacticalVest,
			EquipmentSlot.ArmorVest,
			EquipmentSlot.Eyewear,
			EquipmentSlot.FaceCover,
			EquipmentSlot.Headwear,
			EquipmentSlot.Earpiece,
			EquipmentSlot.ArmBand
		};

		// Token: 0x0400A044 RID: 41028
		public static readonly EquipmentSlot[] TraderServicesEligibleSlots = new EquipmentSlot[]
		{
			EquipmentSlot.Backpack,
			EquipmentSlot.TacticalVest,
			EquipmentSlot.Pockets,
			EquipmentSlot.SecuredContainer
		};

		// Token: 0x0400A045 RID: 41029
		[NonSerialized]
		public Slot[] _cachedSlots;

		// Token: 0x0400A046 RID: 41030
		[NonSerialized]
		public EquipmentSlot[] _eliteStrengthNoWeaponsWeight = new EquipmentSlot[]
		{
			EquipmentSlot.TacticalVest,
			EquipmentSlot.Pockets,
			EquipmentSlot.Backpack,
			EquipmentSlot.SecuredContainer,
			EquipmentSlot.Earpiece,
			EquipmentSlot.Headwear,
			EquipmentSlot.Eyewear,
			EquipmentSlot.FaceCover,
			EquipmentSlot.ArmorVest
		};

		// Token: 0x0400A047 RID: 41031
		[NonSerialized]
		public IReadOnlyList<Slot> _containerSlots;

		// Token: 0x0400A048 RID: 41032
		[NonSerialized]
		public IReadOnlyList<Slot> _paymentSlots;

		// Token: 0x0400A049 RID: 41033
		public ThrowWeap TopPriorityGrenade;

		// Token: 0x0400A04A RID: 41034
		[NonSerialized]
		public IReadOnlyList<Slot> _grenadeThrowingSlots;

		// Token: 0x02003150 RID: 12624
		[CompilerGenerated]
		[Serializable]
		public class CG_Class2408
		{
			// Token: 0x060140F2 RID: 82162 RVA: 0x002520B9 File Offset: 0x002502B9
			public string method_0(Slot x)
			{
				return x.ID;
			}

			// Token: 0x060140F3 RID: 82163 RVA: 0x002520C1 File Offset: 0x002502C1
			public float method_1(Slot slot)
			{
				Item containedItem = slot.ContainedItem;
				if (containedItem == null)
				{
					return 0f;
				}
				return containedItem.TotalWeight;
			}

			// Token: 0x04010B74 RID: 68468
			public static readonly InventoryEquipment.CG_Class2408 CG_Class2408 = new InventoryEquipment.CG_Class2408();

			// Token: 0x04010B75 RID: 68469
			public static Func<Slot, string> func_0;

			// Token: 0x04010B76 RID: 68470
			public static Func<Slot, float> func_1;
		}
	}
}

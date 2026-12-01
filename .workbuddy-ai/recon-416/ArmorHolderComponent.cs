using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.UI;

namespace EFT.InventoryLogic
{
	// Token: 0x0200189A RID: 6298
	public class ArmorHolderComponent : ItemComponent
	{
		// Token: 0x17001F94 RID: 8084
		// (get) Token: 0x0600C5B7 RID: 50615 RVA: 0x001FA9B7 File Offset: 0x001F8BB7
		public EArmorMaterial ArmorMaterial
		{
			get
			{
				return this.Template.ArmorMaterial;
			}
		}

		// Token: 0x17001F95 RID: 8085
		// (get) Token: 0x0600C5B8 RID: 50616 RVA: 0x001FA9C4 File Offset: 0x001F8BC4
		public EArmorType ArmorType
		{
			get
			{
				return this.Template.ArmorType;
			}
		}

		// Token: 0x17001F96 RID: 8086
		// (get) Token: 0x0600C5B9 RID: 50617 RVA: 0x001FA9D1 File Offset: 0x001F8BD1
		public IEnumerable<EBodyPartColliderType> ArmorColliders
		{
			get
			{
				return this.Item.GetItemComponentsInChildren<CompositeArmorComponent>(true).SelectMany<CompositeArmorComponent, EBodyPartColliderType>(new Func<CompositeArmorComponent, IEnumerable<EBodyPartColliderType>>(ArmorHolderComponent.CG_Class2282.CG_Class2282.method_0)).Distinct<EBodyPartColliderType>();
			}
		}

		// Token: 0x17001F97 RID: 8087
		// (get) Token: 0x0600C5BA RID: 50618 RVA: 0x001FAA08 File Offset: 0x001F8C08
		public IEnumerable<EArmorPlateCollider> ArmorPlateColliders
		{
			get
			{
				return this.Item.GetItemComponentsInChildren<CompositeArmorComponent>(true).SelectMany<CompositeArmorComponent, EArmorPlateCollider>(new Func<CompositeArmorComponent, IEnumerable<EArmorPlateCollider>>(ArmorHolderComponent.CG_Class2282.CG_Class2282.method_1)).Distinct<EArmorPlateCollider>();
			}
		}

		// Token: 0x17001F98 RID: 8088
		// (get) Token: 0x0600C5BB RID: 50619 RVA: 0x001FAA3F File Offset: 0x001F8C3F
		public IEnumerable<ArmorPlate> ArmorPlates
		{
			get
			{
				return this.GetArmorPlatesInternal(ArmorHolderComponent.EArmorPlateFiltering.Both);
			}
		}

		// Token: 0x17001F99 RID: 8089
		// (get) Token: 0x0600C5BC RID: 50620 RVA: 0x001FAA48 File Offset: 0x001F8C48
		public IEnumerable<ArmorPlate> LockedArmorPlates
		{
			get
			{
				return this.GetArmorPlatesInternal(ArmorHolderComponent.EArmorPlateFiltering.Locked);
			}
		}

		// Token: 0x17001F9A RID: 8090
		// (get) Token: 0x0600C5BD RID: 50621 RVA: 0x001FAA51 File Offset: 0x001F8C51
		public IEnumerable<ArmorPlate> MoveAbleArmorPlates
		{
			get
			{
				return this.GetArmorPlatesInternal(ArmorHolderComponent.EArmorPlateFiltering.MoveAble);
			}
		}

		// Token: 0x17001F9B RID: 8091
		// (get) Token: 0x0600C5BE RID: 50622 RVA: 0x001FAA5A File Offset: 0x001F8C5A
		public IEnumerable<ArmorSlot> ArmorSlots
		{
			get
			{
				return this.GetArmorSlotsInternal(ArmorHolderComponent.EArmorPlateFiltering.Both);
			}
		}

		// Token: 0x17001F9C RID: 8092
		// (get) Token: 0x0600C5BF RID: 50623 RVA: 0x001FAA63 File Offset: 0x001F8C63
		public IEnumerable<ArmorSlot> LockedArmorSlots
		{
			get
			{
				return this.GetArmorSlotsInternal(ArmorHolderComponent.EArmorPlateFiltering.Locked);
			}
		}

		// Token: 0x17001F9D RID: 8093
		// (get) Token: 0x0600C5C0 RID: 50624 RVA: 0x001FAA6C File Offset: 0x001F8C6C
		public IEnumerable<ArmorSlot> MoveAbleArmorSlots
		{
			get
			{
				return this.GetArmorSlotsInternal(ArmorHolderComponent.EArmorPlateFiltering.MoveAble);
			}
		}

		// Token: 0x0600C5C1 RID: 50625 RVA: 0x001FAA75 File Offset: 0x001F8C75
		public IEnumerable<ArmorSlot> GetArmorSlotsInternal(ArmorHolderComponent.EArmorPlateFiltering filtering)
		{
			ArmorHolderComponent.CG_GetArmorSlotsInternal cg_GetArmorSlotsInternal = new ArmorHolderComponent.CG_GetArmorSlotsInternal(-2);
			cg_GetArmorSlotsInternal.armorHolderComponent_0 = this;
			cg_GetArmorSlotsInternal.earmorPlateFiltering_1 = filtering;
			return cg_GetArmorSlotsInternal;
		}

		// Token: 0x0600C5C2 RID: 50626 RVA: 0x001FAA8C File Offset: 0x001F8C8C
		public IEnumerable<ArmorPlate> GetArmorPlatesInternal(ArmorHolderComponent.EArmorPlateFiltering filtering)
		{
			ArmorHolderComponent.CG_GetArmorPlatesInternal cg_GetArmorPlatesInternal = new ArmorHolderComponent.CG_GetArmorPlatesInternal(-2);
			cg_GetArmorPlatesInternal.armorHolderComponent_0 = this;
			cg_GetArmorPlatesInternal.earmorPlateFiltering_1 = filtering;
			return cg_GetArmorPlatesInternal;
		}

		// Token: 0x0600C5C3 RID: 50627 RVA: 0x0054D414 File Offset: 0x0054B614
		public bool IsModSuitable(Item item)
		{
			foreach (Slot slot in this.Item.AllSlots)
			{
				if (!slot.Locked && slot.CanAccept(item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600C5C4 RID: 50628 RVA: 0x0054D478 File Offset: 0x0054B678
		public ArmorHolderComponent(CompoundItem item, IArmorComponentTemplate template)
		{
			ArmorHolderComponent.CG_Ctor cg_Ctor = new ArmorHolderComponent.CG_Ctor();
			cg_Ctor.item = item;
			base..ctor(cg_Ctor.item);
			cg_Ctor.armorHolderComponent_0 = this;
			this.Item = cg_Ctor.item;
			this.Template = template;
			cg_Ctor.item.AddOrReplaceAttribute(new ItemAttribute(EItemAttributeId.ArmorZone)
			{
				IsTextValueDisplayable = false,
				Name = EItemAttributeId.ArmorZone.GetName(),
				Base = new Func<float>(cg_Ctor.method_0),
				StringValue = new Func<string>(cg_Ctor.method_1),
				DisplayType = new Func<EItemAttributeDisplayType>(cg_Ctor.method_2)
			}, false);
			if (this.Item is Headwear || this.Item is FaceCover)
			{
				Item item2 = cg_Ctor.item;
				ItemAttribute itemAttribute = new ItemAttribute(EItemAttributeId.Ricochet);
				itemAttribute.Name = EItemAttributeId.Ricochet.GetName();
				itemAttribute.StringValue = new Func<string>(cg_Ctor.method_3);
				itemAttribute.DisplayType = new Func<EItemAttributeDisplayType>(ArmorHolderComponent.CG_Class2282.CG_Class2282.method_5);
				item2.AddOrReplaceAttribute(itemAttribute, false);
			}
			cg_Ctor.item.AddOrReplaceAttribute(new ItemAttribute(EItemAttributeId.ArmorClass)
			{
				Name = EItemAttributeId.ArmorClass.GetName(),
				StringValue = new Func<string>(cg_Ctor.method_4),
				MultiLineInfo = new Func<MultiLineInfo>(cg_Ctor.method_5),
				DisplayType = new Func<EItemAttributeDisplayType>(cg_Ctor.method_6)
			}, false);
		}

		// Token: 0x04009BDA RID: 39898
		[NonSerialized]
		public IArmorComponentTemplate Template;

		// Token: 0x04009BDB RID: 39899
		private new CompoundItem Item;

		// Token: 0x020030AD RID: 12461
		public enum EArmorPlateFiltering
		{
			// Token: 0x04010915 RID: 67861
			Both,
			// Token: 0x04010916 RID: 67862
			Locked,
			// Token: 0x04010917 RID: 67863
			MoveAble
		}

		// Token: 0x020030AE RID: 12462
		[CompilerGenerated]
		[Serializable]
		public class CG_Class2282
		{
			// Token: 0x06013D8E RID: 81294 RVA: 0x0024F995 File Offset: 0x0024DB95
			public IEnumerable<EBodyPartColliderType> method_0(CompositeArmorComponent x)
			{
				return x.ArmorColliders;
			}

			// Token: 0x06013D8F RID: 81295 RVA: 0x0024F99D File Offset: 0x0024DB9D
			public IEnumerable<EArmorPlateCollider> method_1(CompositeArmorComponent x)
			{
				return x.GetArmorPlateColliders();
			}

			// Token: 0x06013D90 RID: 81296 RVA: 0x0024F9A5 File Offset: 0x0024DBA5
			public string method_2(EBodyPartColliderType zone)
			{
				return string.Format("Armor Zone {0}", zone).Localized(null);
			}

			// Token: 0x06013D91 RID: 81297 RVA: 0x0024F9BD File Offset: 0x0024DBBD
			public string method_3(EArmorPlateCollider armorCollider)
			{
				return string.Format("Armor Zone {0}", armorCollider).Localized(null);
			}

			// Token: 0x06013D92 RID: 81298 RVA: 0x0024F9D5 File Offset: 0x0024DBD5
			public bool method_4(EBodyPartColliderType armorCollider)
			{
				return armorCollider.IsHeadCollider();
			}

			// Token: 0x06013D93 RID: 81299 RVA: 0x0024F9DD File Offset: 0x0024DBDD
			public EItemAttributeDisplayType method_5()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x04010918 RID: 67864
			public static readonly ArmorHolderComponent.CG_Class2282 CG_Class2282 = new ArmorHolderComponent.CG_Class2282();

			// Token: 0x04010919 RID: 67865
			public static Func<CompositeArmorComponent, IEnumerable<EBodyPartColliderType>> func_0;

			// Token: 0x0401091A RID: 67866
			public static Func<CompositeArmorComponent, IEnumerable<EArmorPlateCollider>> func_1;

			// Token: 0x0401091B RID: 67867
			public static Func<EBodyPartColliderType, string> func_2;

			// Token: 0x0401091C RID: 67868
			public static Func<EArmorPlateCollider, string> func_3;

			// Token: 0x0401091D RID: 67869
			public static Func<EBodyPartColliderType, bool> func_4;

			// Token: 0x0401091E RID: 67870
			public static Func<EItemAttributeDisplayType> func_5;
		}

		// Token: 0x020030AF RID: 12463
		[CompilerGenerated]
		public class CG_Ctor
		{
			// Token: 0x06013D95 RID: 81301 RVA: 0x0024F9E8 File Offset: 0x0024DBE8
			public float method_0()
			{
				return (float)(this.armorHolderComponent_0.ArmorColliders.Count<EBodyPartColliderType>() + this.armorHolderComponent_0.ArmorPlateColliders.Count<EArmorPlateCollider>());
			}

			// Token: 0x06013D96 RID: 81302 RVA: 0x006DBCD8 File Offset: 0x006D9ED8
			public string method_1()
			{
				return string.Join("\n", this.armorHolderComponent_0.ArmorColliders.Select<EBodyPartColliderType, string>(new Func<EBodyPartColliderType, string>(ArmorHolderComponent.CG_Class2282.CG_Class2282.method_2)).Concat<string>(this.armorHolderComponent_0.ArmorPlateColliders.Select<EArmorPlateCollider, string>(new Func<EArmorPlateCollider, string>(ArmorHolderComponent.CG_Class2282.CG_Class2282.method_3))).Distinct<string>());
			}

			// Token: 0x06013D97 RID: 81303 RVA: 0x0024FA0C File Offset: 0x0024DC0C
			public EItemAttributeDisplayType method_2()
			{
				if (this.armorHolderComponent_0.ArmorColliders.Count<EBodyPartColliderType>() + this.armorHolderComponent_0.ArmorPlateColliders.Count<EArmorPlateCollider>() <= 1)
				{
					return EItemAttributeDisplayType.Compact;
				}
				return EItemAttributeDisplayType.CompactWithTooltip;
			}

			// Token: 0x06013D98 RID: 81304 RVA: 0x006DBD58 File Offset: 0x006D9F58
			public string method_3()
			{
				foreach (CompositeArmorComponent compositeArmorComponent in this.armorHolderComponent_0.Item.GetItemComponentsInChildren<CompositeArmorComponent>(true))
				{
					if (compositeArmorComponent.ArmorColliders.Any<EBodyPartColliderType>(new Func<EBodyPartColliderType, bool>(ArmorHolderComponent.CG_Class2282.CG_Class2282.method_4)))
					{
						return ((compositeArmorComponent.Template.RicochetVals.y > 0.3f) ? "RHigh" : ((compositeArmorComponent.Template.RicochetVals.y > 0.15f) ? "RMed" : "RLow")).Localized(null);
					}
				}
				return string.Empty;
			}

			// Token: 0x06013D99 RID: 81305 RVA: 0x006DBE28 File Offset: 0x006DA028
			public string method_4()
			{
				CompositeArmorComponent compositeArmorComponent = this.item.GetItemComponentsInChildren<CompositeArmorComponent>(true).FirstOrDefault<CompositeArmorComponent>();
				if (compositeArmorComponent == null)
				{
					return 0.ToString();
				}
				return compositeArmorComponent.ArmorClass.ToString();
			}

			// Token: 0x06013D9A RID: 81306 RVA: 0x0024FA35 File Offset: 0x0024DC35
			public MultiLineInfo method_5()
			{
				return new MultiLineInfo(this.item, false);
			}

			// Token: 0x06013D9B RID: 81307 RVA: 0x0024FA43 File Offset: 0x0024DC43
			public EItemAttributeDisplayType method_6()
			{
				if (this.item.GetItemComponentsInChildren<CompositeArmorComponent>(true).ToArray<CompositeArmorComponent>().Length <= 1)
				{
					return EItemAttributeDisplayType.Compact;
				}
				return EItemAttributeDisplayType.CompactWithTooltip;
			}

			// Token: 0x0401091F RID: 67871
			public ArmorHolderComponent armorHolderComponent_0;

			// Token: 0x04010920 RID: 67872
			public CompoundItem item;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x020018D2 RID: 6354
	public class RepairableComponent : ItemComponent, IRelativeComponent, IItemComponent
	{
		// Token: 0x1700201C RID: 8220
		// (get) Token: 0x0600C6B0 RID: 50864 RVA: 0x001FB277 File Offset: 0x001F9477
		public int TemplateDurability
		{
			get
			{
				return this._template.MaxDurability;
			}
		}

		// Token: 0x1700201D RID: 8221
		// (get) Token: 0x0600C6B1 RID: 50865 RVA: 0x0054F0A0 File Offset: 0x0054D2A0
		public Vector2 RepairDegradation
		{
			get
			{
				ArmorComponent itemComponent = this.Item.GetItemComponent<ArmorComponent>();
				if (itemComponent != null)
				{
					GlobalConfiguration.ArmorMaterialValues armorMaterialValues = Singleton<GlobalConfiguration>.Instance.ArmorMaterials[itemComponent.Template.ArmorMaterial];
					return new Vector2(armorMaterialValues.MinRepairDegradation, armorMaterialValues.MaxRepairDegradation);
				}
				return new Vector2(this._template.MinRepairDegradation, this._template.MaxRepairDegradation);
			}
		}

		// Token: 0x1700201E RID: 8222
		// (get) Token: 0x0600C6B2 RID: 50866 RVA: 0x0054F104 File Offset: 0x0054D304
		public Vector2 RepairKitDegradation
		{
			get
			{
				ArmorComponent itemComponent = this.Item.GetItemComponent<ArmorComponent>();
				if (itemComponent != null)
				{
					GlobalConfiguration.ArmorMaterialValues armorMaterialValues = Singleton<GlobalConfiguration>.Instance.ArmorMaterials[itemComponent.Template.ArmorMaterial];
					return new Vector2(armorMaterialValues.MinRepairKitDegradation, armorMaterialValues.MaxRepairKitDegradation);
				}
				return new Vector2(this._template.MinRepairKitDegradation, this._template.MaxRepairKitDegradation);
			}
		}

		// Token: 0x1700201F RID: 8223
		// (get) Token: 0x0600C6B3 RID: 50867 RVA: 0x001FB284 File Offset: 0x001F9484
		public float RelativeValue
		{
			get
			{
				return this.Durability / this.MaxDurability;
			}
		}

		// Token: 0x0600C6B4 RID: 50868 RVA: 0x0054F168 File Offset: 0x0054D368
		public RepairableComponent(Item item, IRepairableComponentTemplate template)
			: base(item)
		{
			RepairableComponent.CG_Ctor cg_Ctor = new RepairableComponent.CG_Ctor();
			cg_Ctor.repairableComponent_0 = this;
			this._template = template;
			this.Durability = (float)template.Durability;
			this.MaxDurability = (float)template.MaxDurability;
			RepairableComponent.CG_Ctor cg_Ctor2 = cg_Ctor;
			RangedItemAttribute rangedItemAttribute = new RangedItemAttribute(EItemAttributeId.MaxDurability);
			rangedItemAttribute.Name = EItemAttributeId.MaxDurability.GetName();
			rangedItemAttribute.Base = new Func<float>(this.CG_Ctor);
			rangedItemAttribute.DisplayType = new Func<EItemAttributeDisplayType>(RepairableComponent.CG_Ctor1.CG_Ctor1.method_0);
			rangedItemAttribute.Range = new Vector2(0f, (float)this.TemplateDurability);
			cg_Ctor2.maxDurabilityAttribute = rangedItemAttribute;
			List<ItemAttribute> attributes = item.Attributes;
			RangedItemAttribute rangedItemAttribute2 = new RangedItemAttribute(EItemAttributeId.Durability);
			rangedItemAttribute2.Name = EItemAttributeId.Durability.GetName();
			rangedItemAttribute2.Base = new Func<float>(this.CG_Ctor1);
			rangedItemAttribute2.Delta = new Func<float>(cg_Ctor.method_0);
			rangedItemAttribute2.DisplayType = new Func<EItemAttributeDisplayType>(RepairableComponent.CG_Ctor1.CG_Ctor1.method_1);
			rangedItemAttribute2.Range = new Vector2(0f, (float)this.TemplateDurability);
			attributes.Add(rangedItemAttribute2);
			item.Attributes.Add(cg_Ctor.maxDurabilityAttribute);
		}

		// Token: 0x0600C6B5 RID: 50869 RVA: 0x001FB293 File Offset: 0x001F9493
		[CompilerGenerated]
		public float CG_Ctor()
		{
			return this.MaxDurability;
		}

		// Token: 0x0600C6B6 RID: 50870 RVA: 0x001FB29B File Offset: 0x001F949B
		[CompilerGenerated]
		public float CG_Ctor1()
		{
			return this.Durability;
		}

		// Token: 0x04009C4C RID: 40012
		[Diffable]
		public float MaxDurability;

		// Token: 0x04009C4D RID: 40013
		[Diffable]
		public float Durability;

		// Token: 0x04009C4E RID: 40014
		[NonSerialized]
		public IRepairableComponentTemplate _template;

		// Token: 0x020030C6 RID: 12486
		[CompilerGenerated]
		[Serializable]
		public class CG_Ctor1
		{
			// Token: 0x06013DF7 RID: 81399 RVA: 0x0024FDEC File Offset: 0x0024DFEC
			public EItemAttributeDisplayType method_0()
			{
				return EItemAttributeDisplayType.Special;
			}

			// Token: 0x06013DF8 RID: 81400 RVA: 0x0024FDEF File Offset: 0x0024DFEF
			public EItemAttributeDisplayType method_1()
			{
				return EItemAttributeDisplayType.Special;
			}

			// Token: 0x0401096E RID: 67950
			public static readonly RepairableComponent.CG_Ctor1 CG_Ctor1 = new RepairableComponent.CG_Ctor1();

			// Token: 0x0401096F RID: 67951
			public static Func<EItemAttributeDisplayType> func_0;

			// Token: 0x04010970 RID: 67952
			public static Func<EItemAttributeDisplayType> func_1;
		}

		// Token: 0x020030C7 RID: 12487
		[CompilerGenerated]
		public class CG_Ctor
		{
			// Token: 0x06013DFA RID: 81402 RVA: 0x0024FDFA File Offset: 0x0024DFFA
			public float method_0()
			{
				return this.maxDurabilityAttribute.Base() - this.repairableComponent_0.Durability;
			}

			// Token: 0x04010971 RID: 67953
			public RangedItemAttribute maxDurabilityAttribute;

			// Token: 0x04010972 RID: 67954
			public RepairableComponent repairableComponent_0;
		}
	}
}

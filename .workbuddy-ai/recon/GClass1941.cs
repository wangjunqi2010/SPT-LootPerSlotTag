using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001B4F RID: 6991
public static class GClass1941
{
	// Token: 0x0600A69C RID: 42652 RVA: 0x002DD318 File Offset: 0x002DB518
	public static double CalculateTaxPrice(Item item, int offerItemCount, double requirementsPrice, bool sellInOnePiece)
	{
		if (requirementsPrice.IsZero())
		{
			return 0.0;
		}
		if (offerItemCount == 0)
		{
			return 0.0;
		}
		double num = GClass1941.CalculateBaseTaxesAllItems(item, offerItemCount, Singleton<GClass2691>.Instance);
		requirementsPrice *= (double)(sellInOnePiece ? 1 : offerItemCount);
		double num2 = (double)RagFairClass.Settings.communityItemTax / 100.0;
		double num3 = (double)RagFairClass.Settings.communityRequirementTax / 100.0;
		double num4 = Math.Log10(num / requirementsPrice);
		double num5 = Math.Log10(requirementsPrice / num);
		if (requirementsPrice >= num)
		{
			num5 = Math.Pow(num5, 1.08);
		}
		else
		{
			num4 = Math.Pow(num4, 1.08);
		}
		num5 = Math.Pow(4.0, num5);
		num4 = Math.Pow(4.0, num4);
		double num6 = num * num2 * num4 + requirementsPrice * num3 * num5;
		num6 = Singleton<BonusController>.Instance.Calculate(EBonusType.RagfairCommission, num6);
		num6 *= (double)item.Template.RagFairCommissionModifier;
		BuffComponent buffComponent;
		BackendConfigSettingsClass.GClass1244.GClass1246 gclass;
		if (item.TryGetItemComponent<BuffComponent>(out buffComponent) && Singleton<BackendConfigSettingsClass>.Instance.RepairSettings.ItemEnhancementSettings != null && Singleton<BackendConfigSettingsClass>.Instance.RepairSettings.ItemEnhancementSettings.TryGetValue(buffComponent.BuffType, out gclass))
		{
			num6 *= 1.0 + Math.Abs(buffComponent.Value - 1.0) * (double)gclass.PriceModifier;
		}
		return num6;
	}

	// Token: 0x0600A69D RID: 42653 RVA: 0x002DD484 File Offset: 0x002DB684
	public static double CalculateBaseTaxesAllItems(Item item, int itemsCount, IBasePriceSource basePriceSource)
	{
		GClass1941.Class1679 @class = new GClass1941.Class1679();
		@class.item = item;
		@class.itemsCount = itemsCount;
		@class.basePriceSource = basePriceSource;
		return @class.item.GetAllItems().Sum<Item>(new Func<Item, double>(@class.method_0));
	}

	// Token: 0x0600A69E RID: 42654 RVA: 0x002DD4C8 File Offset: 0x002DB6C8
	public static double CalculateBasePriceForAllItems(Item item, int itemsCount, IBasePriceSource basePriceSource, bool isFence)
	{
		double num = 0.0;
		if (item.IsContainer && item.GetAllItems().Count<Item>() > 1)
		{
			return num;
		}
		foreach (Item item2 in item.GetAllItems())
		{
			double num2 = GClass1941.CalculateBuyoutBasePriceForSingleItem(item2, (item2 == item) ? itemsCount : 0, basePriceSource, isFence);
			if (num2 == 0.0)
			{
				return 0.0;
			}
			num += num2;
		}
		return num;
	}

	// Token: 0x0600A69F RID: 42655 RVA: 0x002DD564 File Offset: 0x002DB764
	public static double CalculateBuyoutBasePriceForSingleItem(Item item, int itemsCount, IBasePriceSource basePriceSource, bool isFence)
	{
		BackendConfigSettingsClass instance = Singleton<BackendConfigSettingsClass>.Instance;
		float minDurability = instance.TradingSettings.BuyoutRestrictions.MinDurability;
		MedKitComponent medKitComponent;
		if (!isFence && item.TryGetItemComponent<MedKitComponent>(out medKitComponent) && medKitComponent.HpResource / (float)medKitComponent.MaxHpResource < instance.TradingSettings.BuyoutRestrictions.MinMedsResource)
		{
			return 0.0;
		}
		FoodDrinkComponent foodDrinkComponent;
		if (!isFence && item.TryGetItemComponent<FoodDrinkComponent>(out foodDrinkComponent) && foodDrinkComponent.HpPercent < instance.TradingSettings.BuyoutRestrictions.MinFoodDrinkResource)
		{
			return 0.0;
		}
		RepairableComponent repairableComponent;
		if (!isFence && item.TryGetItemComponent<RepairableComponent>(out repairableComponent) && (repairableComponent.MaxDurability < (float)repairableComponent.TemplateDurability * minDurability || repairableComponent.Durability < repairableComponent.MaxDurability * minDurability))
		{
			return 0.0;
		}
		return GClass1941.smethod_0(item, itemsCount, basePriceSource);
	}

	// Token: 0x0600A6A0 RID: 42656 RVA: 0x002DD634 File Offset: 0x002DB834
	private static double smethod_0(Item item, int itemsCount, IBasePriceSource basePriceSource)
	{
		if (item is StashClass || item is EquipmentClass)
		{
			return 0.0;
		}
		if (itemsCount == 0)
		{
			itemsCount = item.StackObjectsCount;
		}
		double num = basePriceSource.GetBasePrice(item.TemplateId);
		if (num < (double)Mathf.Epsilon)
		{
			Debug.LogErrorFormat("Item price is Zero: {0} | Check handbook data on backend.", new object[] { item.Name.Localized(null) });
			return 0.0;
		}
		RepairableComponent repairableComponent;
		if (item.TryGetItemComponent<RepairableComponent>(out repairableComponent))
		{
			double num2 = 0.01 * Math.Pow(0.0, (double)repairableComponent.MaxDurability);
			float num3 = Mathf.Ceil(repairableComponent.MaxDurability);
			float num4 = (float)item.RepairCost * (num3 - (float)Mathf.CeilToInt(repairableComponent.Durability));
			num = num * ((double)(num3 / (float)repairableComponent.TemplateDurability) + num2) - (double)num4;
		}
		BuffComponent buffComponent;
		BackendConfigSettingsClass.GClass1244.GClass1246 gclass;
		if (item.TryGetItemComponent<BuffComponent>(out buffComponent) && Singleton<BackendConfigSettingsClass>.Instance.RepairSettings.ItemEnhancementSettings != null && Singleton<BackendConfigSettingsClass>.Instance.RepairSettings.ItemEnhancementSettings.TryGetValue(buffComponent.BuffType, out gclass))
		{
			num *= 1.0 + Math.Abs(buffComponent.Value - 1.0) * (double)gclass.PriceModifier;
		}
		DogtagComponent dogtagComponent;
		if (item.TryGetItemComponent<DogtagComponent>(out dogtagComponent))
		{
			num *= (double)dogtagComponent.Level;
		}
		KeyComponent keyComponent;
		if (item.TryGetItemComponent<KeyComponent>(out keyComponent) && keyComponent.Template.MaximumNumberOfUsage > 0)
		{
			num = num / (double)keyComponent.Template.MaximumNumberOfUsage * (double)(keyComponent.Template.MaximumNumberOfUsage - keyComponent.NumberOfUsages);
		}
		ResourceComponent resourceComponent;
		if (item.TryGetItemComponent<ResourceComponent>(out resourceComponent) && resourceComponent.MaxResource > 0f)
		{
			num = num * 0.1 + num * 0.9 / (double)resourceComponent.MaxResource * (double)resourceComponent.Value;
		}
		SideEffectComponent sideEffectComponent;
		if (item.TryGetItemComponent<SideEffectComponent>(out sideEffectComponent) && sideEffectComponent.MaxResource > 0f)
		{
			num = num * 0.1 + num * 0.9 / (double)sideEffectComponent.MaxResource * (double)sideEffectComponent.Value;
		}
		MedKitComponent medKitComponent;
		if (item.TryGetItemComponent<MedKitComponent>(out medKitComponent))
		{
			num = num / (double)medKitComponent.MaxHpResource * (double)medKitComponent.HpResource;
		}
		FoodDrinkComponent foodDrinkComponent;
		if (item.TryGetItemComponent<FoodDrinkComponent>(out foodDrinkComponent))
		{
			num = num / (double)foodDrinkComponent.MaxResource * (double)foodDrinkComponent.HpPercent;
		}
		GClass2541 gclass2;
		if ((gclass2 = item as GClass2541) != null)
		{
			num = num / (double)gclass2.MaxRepairResource * (double)Math.Max(gclass2.Resource, 1f);
		}
		return num * (double)itemsCount;
	}

	// Token: 0x0600A6A1 RID: 42657 RVA: 0x002DD8B8 File Offset: 0x002DBAB8
	public static double ApplyCustomPriceIfNeeded(Item item, double currentPrice)
	{
		DogtagComponent dogtagComponent;
		if (item.TryGetItemComponent<DogtagComponent>(out dogtagComponent) && dogtagComponent.CarriedByGroupMember)
		{
			currentPrice = 1.0;
		}
		return currentPrice;
	}

	// Token: 0x04009663 RID: 38499
	private const double double_0 = 4.0;

	// Token: 0x04009664 RID: 38500
	private const double double_1 = 1.08;

	// Token: 0x04009665 RID: 38501
	private const double double_2 = 0.1;

	// Token: 0x04009666 RID: 38502
	private const double double_3 = 0.9;

	// Token: 0x04009667 RID: 38503
	private const double double_4 = 0.01;

	// Token: 0x04009668 RID: 38504
	private const double double_5 = 1.0;

	// Token: 0x02001B50 RID: 6992
	[CompilerGenerated]
	private sealed class Class1679
	{
		// Token: 0x0600A6A3 RID: 42659 RVA: 0x002DD8E5 File Offset: 0x002DBAE5
		internal double method_0(Item subItem)
		{
			return GClass1941.smethod_0(subItem, (subItem == this.item) ? this.itemsCount : 0, this.basePriceSource);
		}

		// Token: 0x04009669 RID: 38505
		public Item item;

		// Token: 0x0400966A RID: 38506
		public int itemsCount;

		// Token: 0x0400966B RID: 38507
		public IBasePriceSource basePriceSource;
	}
}

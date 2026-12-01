using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001B12 RID: 6930
public sealed class TraderClass : IDisposable, GInterface166
{
	// Token: 0x1700159C RID: 5532
	// (get) Token: 0x0600A572 RID: 42354 RVA: 0x002D8D54 File Offset: 0x002D6F54
	public string RepairerId
	{
		get
		{
			return this.Id;
		}
	}

	// Token: 0x1700159D RID: 5533
	// (get) Token: 0x0600A573 RID: 42355 RVA: 0x002D8D5C File Offset: 0x002D6F5C
	public string LocalizedName
	{
		get
		{
			return this.Settings.Nickname.Localized(null);
		}
	}

	// Token: 0x1700159E RID: 5534
	// (get) Token: 0x0600A574 RID: 42356 RVA: 0x002D8D6F File Offset: 0x002D6F6F
	public string[] Targets
	{
		get
		{
			return this.Settings.Repair.ExcludedCategories;
		}
	}

	// Token: 0x1700159F RID: 5535
	// (get) Token: 0x0600A575 RID: 42357 RVA: 0x002D8D81 File Offset: 0x002D6F81
	public double Standing
	{
		get
		{
			return this.Info.Standing;
		}
	}

	// Token: 0x170015A0 RID: 5536
	// (get) Token: 0x0600A576 RID: 42358 RVA: 0x002D8D8E File Offset: 0x002D6F8E
	public int LoyaltyLevel
	{
		get
		{
			return this.Info.LoyaltyLevel;
		}
	}

	// Token: 0x170015A1 RID: 5537
	// (get) Token: 0x0600A577 RID: 42359 RVA: 0x002D8D9B File Offset: 0x002D6F9B
	public int MaxLoyaltyLevel
	{
		get
		{
			return this.Info.MaxLoyaltyLevel;
		}
	}

	// Token: 0x170015A2 RID: 5538
	// (get) Token: 0x0600A578 RID: 42360 RVA: 0x002D8DA8 File Offset: 0x002D6FA8
	public float CurrencyCoefficient
	{
		get
		{
			return this.Settings.Repair.CurrencyCoefficient;
		}
	}

	// Token: 0x0600A579 RID: 42361 RVA: 0x002D8DBA File Offset: 0x002D6FBA
	public Task<bool> GetAndAssignAvatar(Image image, CancellationToken cancellationToken)
	{
		return this.Settings.GetAndAssignAvatar(image, cancellationToken);
	}

	// Token: 0x170015A3 RID: 5539
	// (get) Token: 0x0600A57A RID: 42362 RVA: 0x002D8DC9 File Offset: 0x002D6FC9
	private Dictionary<string, double> Dictionary_0
	{
		get
		{
			return this.supplyData_0.CurrencyCourses;
		}
	}

	// Token: 0x170015A4 RID: 5540
	// (get) Token: 0x0600A57B RID: 42363 RVA: 0x002D8DD6 File Offset: 0x002D6FD6
	public bool AssortmentUpdateTimeout
	{
		get
		{
			return this.DelayBeforeAssortmentUpdate > TimeSpan.Zero;
		}
	}

	// Token: 0x170015A5 RID: 5541
	// (get) Token: 0x0600A57C RID: 42364 RVA: 0x002D8DE8 File Offset: 0x002D6FE8
	public TimeSpan DelayBeforeAssortmentUpdate
	{
		get
		{
			return TimeSpan.FromSeconds(20.0) - (GClass1190.UtcNow - this.dateTime_0);
		}
	}

	// Token: 0x170015A6 RID: 5542
	// (get) Token: 0x0600A57D RID: 42365 RVA: 0x002D8E0D File Offset: 0x002D700D
	// (set) Token: 0x0600A57E RID: 42366 RVA: 0x002D8E15 File Offset: 0x002D7015
	public TraderAssortmentControllerClass CurrentAssortment { get; private set; }

	// Token: 0x170015A7 RID: 5543
	// (get) Token: 0x0600A57F RID: 42367 RVA: 0x002D8E1E File Offset: 0x002D701E
	public BackendConfigSettingsClass.TraderSettings Settings { get; }

	// Token: 0x170015A8 RID: 5544
	// (get) Token: 0x0600A580 RID: 42368 RVA: 0x002D8E26 File Offset: 0x002D7026
	public Profile.GClass1625 Info { get; }

	// Token: 0x170015A9 RID: 5545
	// (get) Token: 0x0600A581 RID: 42369 RVA: 0x002D8E2E File Offset: 0x002D702E
	public bool AssortmentLoading
	{
		get
		{
			Task<Result<TraderAssortment>> task = this.task_0;
			if (task == null || task.IsCompleted)
			{
				Task<Result<SupplyData>> task2 = this.task_1;
				return task2 != null && !task2.IsCompleted;
			}
			return true;
		}
	}

	// Token: 0x0600A582 RID: 42370 RVA: 0x002D8E60 File Offset: 0x002D7060
	public TraderClass(GInterface162 trading, Profile.GClass1625 traderInfo)
	{
		this.ginterface162_0 = trading;
		this.Id = traderInfo.Id;
		this.Info = traderInfo;
		this.Settings = this.Info.Settings;
		this.Settings.InitSession(new Func<Task<Texture2D>>(this.method_0));
		StashClass stashClass = Singleton<ItemFactory>.Instance.CreateFakeStash(null);
		stashClass.Grids[0] = new GClass2318("hideout", 10, 25, true, new ItemFilter[0], stashClass);
		this.TraderController = new TraderControllerClass(stashClass, this.Id, this.Settings.Nickname.Localized(null), true, EOwnerType.Trader, null, null);
	}

	// Token: 0x0600A583 RID: 42371 RVA: 0x002D8F1C File Offset: 0x002D711C
	public TraderClass.GStruct229? GetAssortmentPrice(StashClass stash)
	{
		List<TraderClass.GStruct229> list = stash.Containers.First<IContainer>().Items.Select<Item, TraderClass.GStruct229?>(new Func<Item, TraderClass.GStruct229?>(this.GetUserItemPrice)).Where<TraderClass.GStruct229?>(new Func<TraderClass.GStruct229?, bool>(TraderClass.Class1666.class1666_0.method_0)).Select<TraderClass.GStruct229?, TraderClass.GStruct229>(new Func<TraderClass.GStruct229?, TraderClass.GStruct229>(TraderClass.Class1666.class1666_0.method_1))
			.ToList<TraderClass.GStruct229>();
		if (!list.Any<TraderClass.GStruct229>())
		{
			return null;
		}
		return new TraderClass.GStruct229?(new TraderClass.GStruct229(GClass2334.GetCurrencyId(this.Settings.Currency), list.Sum<TraderClass.GStruct229>(new Func<TraderClass.GStruct229, int>(TraderClass.Class1666.class1666_0.method_2))));
	}

	// Token: 0x0600A584 RID: 42372 RVA: 0x002D8FEC File Offset: 0x002D71EC
	public TraderClass.GStruct229? GetUserItemPrice(Item item)
	{
		if (this.supplyData_0 == null)
		{
			Debug.LogError("supplyData is null");
			return null;
		}
		if (!this.Info.CanBuyItem(item))
		{
			return null;
		}
		string currencyId = GClass2334.GetCurrencyId(this.Settings.Currency);
		double num = GClass1941.CalculateBasePriceForAllItems(item, 0, this.supplyData_0, this.Settings.BuyerUp);
		num /= this.Dictionary_0[currencyId];
		num = this.Info.ApplyPriceModifier(num);
		num = GClass1941.ApplyCustomPriceIfNeeded(item, num);
		if (num.ApproxEquals(0.0))
		{
			return null;
		}
		return new TraderClass.GStruct229?(new TraderClass.GStruct229(currencyId, Convert.ToInt32(Math.Floor(num))));
	}

	// Token: 0x0600A585 RID: 42373 RVA: 0x002D90AC File Offset: 0x002D72AC
	public int GetItemPriceOnScavSell(Item item, bool allowProhibited)
	{
		if (this.supplyData_0 == null)
		{
			Debug.LogError("supplyData is null");
			return 0;
		}
		List<Item> list = item.GetAllItems().ToList<Item>();
		double num = 0.0;
		int num2 = 0;
		foreach (Item item2 in list)
		{
			ECurrencyType ecurrencyType;
			if (GClass2334.TryGetCurrencyType(item2.TemplateId, out ecurrencyType) && ecurrencyType == ECurrencyType.RUB)
			{
				num2 += item2.StackObjectsCount;
			}
			else
			{
				bool flag;
				if (!(flag = this.Info.CanBuyItem(item2.Template)) && !allowProhibited)
				{
					return 0;
				}
				string currencyId = GClass2334.GetCurrencyId(this.Settings.Currency);
				double num3 = GClass1941.CalculateBuyoutBasePriceForSingleItem(item2, 0, this.supplyData_0, this.Settings.BuyerUp);
				float num4 = (float)this.Settings.ProhibitedItemsSellModifier / 100f;
				if (!flag)
				{
					num3 *= (double)num4;
				}
				num3 /= this.Dictionary_0[currencyId];
				num += num3;
			}
		}
		num = this.Info.ApplyPriceModifier(num);
		num += (double)num2;
		num = GClass1941.ApplyCustomPriceIfNeeded(item, num);
		if (!num.ApproxEquals(0.0))
		{
			return Convert.ToInt32(Math.Floor(num));
		}
		return 0;
	}

	// Token: 0x0600A586 RID: 42374 RVA: 0x002D9200 File Offset: 0x002D7400
	public Task<IResult> RepairItems(RepairItem repairItem, GClass2541 draggedRepairKit)
	{
		return this.ginterface162_0.RepairItemsByTrader(this.Id, repairItem);
	}

	// Token: 0x0600A587 RID: 42375 RVA: 0x002D9214 File Offset: 0x002D7414
	public Vector2 GetDegradationValues(RepairableComponent repairable, Item item)
	{
		return (item.IsArmorMod() ? 1f : this.GetRepairQuality(item)) * (float)repairable.TemplateDurability * repairable.RepairDegradation;
	}

	// Token: 0x0600A588 RID: 42376 RVA: 0x002D923F File Offset: 0x002D743F
	public void InsureItems(string[] items, Callback callback)
	{
		this.ginterface162_0.InsureItems(items, this.Id, callback);
	}

	// Token: 0x0600A589 RID: 42377 RVA: 0x002D9254 File Offset: 0x002D7454
	public async Task RefreshAssortment(bool createIfNotExists, bool ignoreTimeout)
	{
		if ((double)this.Info.NextResupply < GClass1190.UtcNowUnix || this.supplyData_0 == null)
		{
			GClass1705 gclass = new GClass1705(this.ginterface162_0, this.Id);
			this.task_1 = gclass.Execute();
			this.AssortmentLoadingChanged.Invoke();
			Result<SupplyData> result = await this.task_1;
			if (result.Failed)
			{
				Debug.LogError("Failed download supply data");
				return;
			}
			this.supplyData_0 = result.Value;
		}
		if (this.CurrentAssortment != null)
		{
			TaskAwaiter taskAwaiter = this.CurrentAssortment.UpdateAssortment(ignoreTimeout).GetAwaiter();
			if (!taskAwaiter.IsCompleted)
			{
				await taskAwaiter;
				TaskAwaiter taskAwaiter2;
				taskAwaiter = taskAwaiter2;
				taskAwaiter2 = default(TaskAwaiter);
			}
			taskAwaiter.GetResult();
		}
		else if (createIfNotExists)
		{
			TaskAwaiter<Result<TraderAssortment>> taskAwaiter3 = this.UpdateAssortment(ignoreTimeout).GetAwaiter();
			if (!taskAwaiter3.IsCompleted)
			{
				await taskAwaiter3;
				TaskAwaiter<Result<TraderAssortment>> taskAwaiter4;
				taskAwaiter3 = taskAwaiter4;
				taskAwaiter4 = default(TaskAwaiter<Result<TraderAssortment>>);
			}
			Result<TraderAssortment> result2 = taskAwaiter3.GetResult();
			if (!result2.Failed)
			{
				this.CurrentAssortment = new TraderAssortmentControllerClass(this, this.ginterface162_0, this.TraderController, result2.Value, this.Settings.Id, this.Settings.Nickname.Localized(null));
				this.AssortmentChanged.Invoke();
			}
		}
	}

	// Token: 0x0600A58A RID: 42378 RVA: 0x002D92A9 File Offset: 0x002D74A9
	public float GetRepairQuality(Item item)
	{
		return this.Settings.Repair.Quality;
	}

	// Token: 0x0600A58B RID: 42379 RVA: 0x002D92BB File Offset: 0x002D74BB
	public double GetRepairPriceCoefficient(Item item)
	{
		return this.Info.CurrentLoyalty.RepairPriceCoef;
	}

	// Token: 0x0600A58C RID: 42380 RVA: 0x002D92CD File Offset: 0x002D74CD
	public bool TryGetEnhancementChance(Item item, float receiveDurabilityPercent, out double enhancementChance)
	{
		enhancementChance = 0.0;
		return false;
	}

	// Token: 0x0600A58D RID: 42381 RVA: 0x002D92DC File Offset: 0x002D74DC
	public Task<GClass2742[]> GetOffers()
	{
		TraderClass.Class1667 @class = new TraderClass.Class1667();
		@class.gclass1921_0 = this;
		@class.result = new TaskCompletionSource<GClass2742[]>();
		if (Time.time < this.float_0 + 600f)
		{
			GClass2742[] array = this.gclass2742_0;
			if (((array != null) ? array.Length : 0) > 0)
			{
				@class.result.SetResult(this.gclass2742_0);
				goto IL_006D;
			}
		}
		this.ginterface162_0.GetOffers(this.Id, new Callback<GClass2742[]>(@class.method_0));
		IL_006D:
		return @class.result.Task;
	}

	// Token: 0x0600A58E RID: 42382 RVA: 0x002D9361 File Offset: 0x002D7561
	public void BuyWear(string offerId, IEnumerable<GClass1136> requirements, Callback onFinished)
	{
		this.ginterface162_0.BuyCustomizationWear(offerId, requirements, onFinished);
	}

	// Token: 0x0600A58F RID: 42383 RVA: 0x002D9374 File Offset: 0x002D7574
	public void ApplyWear(GClass2738[] customizationSuites)
	{
		TraderClass.Class1668 @class = new TraderClass.Class1668();
		if (customizationSuites == null || customizationSuites.Length == 0)
		{
			return;
		}
		if ((@class.session = this.ginterface162_0 as ISession) == null)
		{
			Debug.LogError("_trading is not a IClientBackEndSession");
			return;
		}
		@class.oldCustomization = new GClass1621(@class.session.Profile.Customization);
		string[] array = new string[customizationSuites.Length];
		for (int i = 0; i < customizationSuites.Length; i++)
		{
			array[i] = customizationSuites[i].Id;
			customizationSuites[i].SetClothingsToProfile(@class.session.Profile);
		}
		@class.session.ApplyCustomizationWear(array, new Callback(@class.method_0));
	}

	// Token: 0x0600A590 RID: 42384 RVA: 0x002D9420 File Offset: 0x002D7620
	public async Task<Result<TraderAssortment>> UpdateAssortment(bool ignoreTimeout)
	{
		Task<Result<TraderAssortment>> task = this.task_0;
		Result<TraderAssortment> result;
		if (task != null && !task.IsCompleted)
		{
			TaskAwaiter<Result<TraderAssortment>> taskAwaiter = this.task_0.GetAwaiter();
			if (!taskAwaiter.IsCompleted)
			{
				await taskAwaiter;
				TaskAwaiter<Result<TraderAssortment>> taskAwaiter2;
				taskAwaiter = taskAwaiter2;
				taskAwaiter2 = default(TaskAwaiter<Result<TraderAssortment>>);
			}
			result = taskAwaiter.GetResult();
		}
		else if (!ignoreTimeout && this.AssortmentUpdateTimeout)
		{
			result = new Result<TraderAssortment>
			{
				Error = "Assortment update cooldown error"
			};
		}
		else
		{
			this.AssortmentLoadingChanged.Invoke();
			GClass1704 gclass = new GClass1704(this.ginterface162_0, this.Id);
			this.task_0 = gclass.Execute();
			Result<TraderAssortment> result2 = await this.task_0;
			this.AssortmentLoadingChanged.Invoke();
			if (result2.Failed)
			{
				this.dateTime_0 = DateTime.MinValue;
				switch (result2.ErrorCode)
				{
				case 214:
				case 216:
				case 218:
				case 219:
					break;
				default:
					MonoBehaviourSingleton<PreloaderUI>.Instance.ShowErrorScreen("Error", result2.Error, null);
					break;
				}
			}
			else
			{
				this.dateTime_0 = GClass1190.UtcNow;
			}
			result = result2;
		}
		return result;
	}

	// Token: 0x0600A591 RID: 42385 RVA: 0x002D9470 File Offset: 0x002D7670
	private Task<Texture2D> method_0()
	{
		if (this.bool_0)
		{
			return Task.FromResult<Texture2D>(null);
		}
		Task<Texture2D> task;
		try
		{
			task = this.ginterface162_0.LoadAvatar(this.Settings.AvatarURL);
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
			task = Task.FromResult<Texture2D>(null);
		}
		return task;
	}

	// Token: 0x0600A592 RID: 42386 RVA: 0x002D94C8 File Offset: 0x002D76C8
	public void ResetAssortmentTimeout()
	{
		this.dateTime_0 = DateTime.MinValue;
	}

	// Token: 0x0600A593 RID: 42387 RVA: 0x002D94D5 File Offset: 0x002D76D5
	public void Dispose()
	{
		this.bool_0 = true;
	}

	// Token: 0x04009564 RID: 38244
	public readonly GClass3082 AssortmentChanged = new GClass3082();

	// Token: 0x04009565 RID: 38245
	public readonly GClass3082 AssortmentLoadingChanged = new GClass3082();

	// Token: 0x04009566 RID: 38246
	public readonly TraderControllerClass TraderController;

	// Token: 0x04009567 RID: 38247
	public readonly string Id;

	// Token: 0x04009568 RID: 38248
	private readonly GInterface162 ginterface162_0;

	// Token: 0x04009569 RID: 38249
	private DateTime dateTime_0;

	// Token: 0x0400956A RID: 38250
	private float float_0;

	// Token: 0x0400956B RID: 38251
	private GClass2742[] gclass2742_0;

	// Token: 0x0400956C RID: 38252
	private SupplyData supplyData_0;

	// Token: 0x0400956D RID: 38253
	[CompilerGenerated]
	private TraderAssortmentControllerClass gclass1918_0;

	// Token: 0x0400956E RID: 38254
	[CompilerGenerated]
	private readonly BackendConfigSettingsClass.TraderSettings traderSettings_0;

	// Token: 0x0400956F RID: 38255
	[CompilerGenerated]
	private readonly Profile.GClass1625 gclass1625_0;

	// Token: 0x04009570 RID: 38256
	private Task<Result<TraderAssortment>> task_0;

	// Token: 0x04009571 RID: 38257
	private Task<Result<SupplyData>> task_1;

	// Token: 0x04009572 RID: 38258
	private bool bool_0;

	// Token: 0x02001B13 RID: 6931
	public readonly struct GStruct229
	{
		// Token: 0x0600A594 RID: 42388 RVA: 0x002D94DE File Offset: 0x002D76DE
		public GStruct229(string currencyId, int amount)
		{
			this.CurrencyId = currencyId;
			this.Amount = amount;
		}

		// Token: 0x04009573 RID: 38259
		public readonly string CurrencyId;

		// Token: 0x04009574 RID: 38260
		public readonly int Amount;
	}

	// Token: 0x02001B14 RID: 6932
	[CompilerGenerated]
	[Serializable]
	private sealed class Class1666
	{
		// Token: 0x0600A597 RID: 42391 RVA: 0x002D94FA File Offset: 0x002D76FA
		internal bool method_0(TraderClass.GStruct229? price)
		{
			return price != null;
		}

		// Token: 0x0600A598 RID: 42392 RVA: 0x002D9503 File Offset: 0x002D7703
		internal TraderClass.GStruct229 method_1(TraderClass.GStruct229? price)
		{
			return price.Value;
		}

		// Token: 0x0600A599 RID: 42393 RVA: 0x002D950C File Offset: 0x002D770C
		internal int method_2(TraderClass.GStruct229 price)
		{
			return price.Amount;
		}

		// Token: 0x04009575 RID: 38261
		public static readonly TraderClass.Class1666 class1666_0 = new TraderClass.Class1666();

		// Token: 0x04009576 RID: 38262
		public static Func<TraderClass.GStruct229?, bool> func_0;

		// Token: 0x04009577 RID: 38263
		public static Func<TraderClass.GStruct229?, TraderClass.GStruct229> func_1;

		// Token: 0x04009578 RID: 38264
		public static Func<TraderClass.GStruct229, int> func_2;
	}

	// Token: 0x02001B16 RID: 6934
	[CompilerGenerated]
	private sealed class Class1667
	{
		// Token: 0x0600A59D RID: 42397 RVA: 0x002D97A6 File Offset: 0x002D79A6
		internal void method_0(Result<GClass2742[]> offers)
		{
			if (offers.ErrorCode == 0)
			{
				this.gclass1921_0.gclass2742_0 = offers.Value;
				this.gclass1921_0.float_0 = Time.time;
			}
			this.result.SetResult(offers.Value);
		}

		// Token: 0x04009581 RID: 38273
		public TraderClass gclass1921_0;

		// Token: 0x04009582 RID: 38274
		public TaskCompletionSource<GClass2742[]> result;
	}

	// Token: 0x02001B17 RID: 6935
	[CompilerGenerated]
	private sealed class Class1668
	{
		// Token: 0x0600A59F RID: 42399 RVA: 0x002D97E8 File Offset: 0x002D79E8
		internal void method_0(IResult response)
		{
			if (response.ErrorCode != 0)
			{
				foreach (KeyValuePair<EBodyModelPart, string> keyValuePair in this.oldCustomization)
				{
					this.session.Profile.Customization[keyValuePair.Key] = keyValuePair.Value;
				}
			}
		}

		// Token: 0x04009583 RID: 38275
		public GClass1621 oldCustomization;

		// Token: 0x04009584 RID: 38276
		public ISession session;
	}
}

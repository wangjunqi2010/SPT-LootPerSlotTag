using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x020013FE RID: 5118
public class GClass1625 : BackendConfigSettingsClass.GInterface81
{
	// Token: 0x14000133 RID: 307
	// (add) Token: 0x06007FF4 RID: 32756 RVA: 0x002404D4 File Offset: 0x0023E6D4
	// (remove) Token: 0x06007FF5 RID: 32757 RVA: 0x0024050C File Offset: 0x0023E70C
	public event Action OnStandingChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action action3 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, action3, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action action3 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, action3, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000134 RID: 308
	// (add) Token: 0x06007FF6 RID: 32758 RVA: 0x00240544 File Offset: 0x0023E744
	// (remove) Token: 0x06007FF7 RID: 32759 RVA: 0x0024057C File Offset: 0x0023E77C
	public event Action OnSalesSumChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action action3 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, action3, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action action3 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, action3, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000135 RID: 309
	// (add) Token: 0x06007FF8 RID: 32760 RVA: 0x002405B4 File Offset: 0x0023E7B4
	// (remove) Token: 0x06007FF9 RID: 32761 RVA: 0x002405EC File Offset: 0x0023E7EC
	public event Action OnLoyaltyChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action action3 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, action3, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action action3 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, action3, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000136 RID: 310
	// (add) Token: 0x06007FFA RID: 32762 RVA: 0x00240624 File Offset: 0x0023E824
	// (remove) Token: 0x06007FFB RID: 32763 RVA: 0x0024065C File Offset: 0x0023E85C
	public event Action OnAvailabilityChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_3;
			Action action2;
			do
			{
				action2 = action;
				Action action3 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_3, action3, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_3;
			Action action2;
			do
			{
				action2 = action;
				Action action3 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_3, action3, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000137 RID: 311
	// (add) Token: 0x06007FFC RID: 32764 RVA: 0x00240694 File Offset: 0x0023E894
	// (remove) Token: 0x06007FFD RID: 32765 RVA: 0x002406CC File Offset: 0x0023E8CC
	public event Action OnResupplyTimeChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_4;
			Action action2;
			do
			{
				action2 = action;
				Action action3 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_4, action3, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_4;
			Action action2;
			do
			{
				action2 = action;
				Action action3 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_4, action3, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170010E2 RID: 4322
	// (get) Token: 0x06007FFE RID: 32766 RVA: 0x00240701 File Offset: 0x0023E901
	// (set) Token: 0x06007FFF RID: 32767 RVA: 0x00240709 File Offset: 0x0023E909
	[JsonProperty("loyaltyLevel")]
	public int LoyaltyLevel { get; private set; }

	// Token: 0x170010E3 RID: 4323
	// (get) Token: 0x06008000 RID: 32768 RVA: 0x00240712 File Offset: 0x0023E912
	// (set) Token: 0x06008001 RID: 32769 RVA: 0x0024071A File Offset: 0x0023E91A
	[JsonProperty("salesSum")]
	public long SalesSum { get; protected set; }

	// Token: 0x170010E4 RID: 4324
	// (get) Token: 0x06008002 RID: 32770 RVA: 0x00240723 File Offset: 0x0023E923
	// (set) Token: 0x06008003 RID: 32771 RVA: 0x0024072B File Offset: 0x0023E92B
	[JsonProperty("standing")]
	public double Standing { get; protected set; }

	// Token: 0x170010E5 RID: 4325
	// (get) Token: 0x06008004 RID: 32772 RVA: 0x00240734 File Offset: 0x0023E934
	// (set) Token: 0x06008005 RID: 32773 RVA: 0x0024073C File Offset: 0x0023E93C
	[JsonProperty("nextResupply")]
	public int NextResupply { get; protected set; }

	// Token: 0x170010E6 RID: 4326
	// (get) Token: 0x06008006 RID: 32774 RVA: 0x00240745 File Offset: 0x0023E945
	// (set) Token: 0x06008007 RID: 32775 RVA: 0x0024074D File Offset: 0x0023E94D
	[JsonProperty("disabled")]
	public bool Disabled { get; protected set; }

	// Token: 0x170010E7 RID: 4327
	// (get) Token: 0x06008008 RID: 32776 RVA: 0x00240756 File Offset: 0x0023E956
	[JsonIgnore]
	public bool Available
	{
		get
		{
			return !this.Disabled && this.Unlocked && !this.bool_1;
		}
	}

	// Token: 0x170010E8 RID: 4328
	// (get) Token: 0x06008009 RID: 32777 RVA: 0x00240773 File Offset: 0x0023E973
	// (set) Token: 0x0600800A RID: 32778 RVA: 0x0024077B File Offset: 0x0023E97B
	[JsonIgnore]
	public string Id { get; private set; }

	// Token: 0x170010E9 RID: 4329
	// (get) Token: 0x0600800B RID: 32779 RVA: 0x00240784 File Offset: 0x0023E984
	[JsonIgnore]
	public int ProfileLevel
	{
		get
		{
			return this.gclass1627_0.Level;
		}
	}

	// Token: 0x170010EA RID: 4330
	// (get) Token: 0x0600800C RID: 32780 RVA: 0x00240791 File Offset: 0x0023E991
	// (set) Token: 0x0600800D RID: 32781 RVA: 0x00240799 File Offset: 0x0023E999
	[JsonIgnore]
	public BackendConfigSettingsClass.TraderSettings Settings { get; private set; }

	// Token: 0x170010EB RID: 4331
	// (get) Token: 0x0600800E RID: 32782 RVA: 0x002407A2 File Offset: 0x0023E9A2
	// (set) Token: 0x0600800F RID: 32783 RVA: 0x002407AA File Offset: 0x0023E9AA
	[JsonIgnore]
	public BackendConfigSettingsClass.TraderLoyaltyLevel CurrentLoyalty { get; private set; }

	// Token: 0x170010EC RID: 4332
	// (get) Token: 0x06008010 RID: 32784 RVA: 0x002407B4 File Offset: 0x0023E9B4
	[JsonIgnore]
	public int MaxLoyaltyLevel
	{
		get
		{
			BackendConfigSettingsClass.TraderSettings settings = this.Settings;
			int? num;
			if (settings == null)
			{
				num = null;
			}
			else
			{
				BackendConfigSettingsClass.TraderLoyaltyLevel[] loyaltyLevels = settings.LoyaltyLevels;
				num = ((loyaltyLevels != null) ? new int?(loyaltyLevels.Length) : null);
			}
			int? num2 = num;
			if (num2 == null)
			{
				return 4;
			}
			return num2.GetValueOrDefault();
		}
	}

	// Token: 0x170010ED RID: 4333
	// (get) Token: 0x06008011 RID: 32785 RVA: 0x00240804 File Offset: 0x0023EA04
	[JsonIgnore]
	public virtual double SellToTraderPriceModifier
	{
		get
		{
			return 1.0 - this.CurrentLoyalty.SellToTraderPriceCoef / 100.0;
		}
	}

	// Token: 0x06008012 RID: 32786 RVA: 0x00240825 File Offset: 0x0023EA25
	public virtual double ApplyPriceModifier(double basePrice)
	{
		return Math.Floor(basePrice * this.SellToTraderPriceModifier);
	}

	// Token: 0x06008013 RID: 32787 RVA: 0x00240834 File Offset: 0x0023EA34
	public void Init(string traderId, InfoClass profileInfo)
	{
		this.Id = traderId;
		this.gclass1627_0 = profileInfo;
		this.Settings = Singleton<BackendConfigSettingsClass>.Instance.TradersSettings[this.Id];
		this.Unlocked |= this.Settings.UnlockedByDefault;
		this.NextResupply = this.Settings.NextResupply;
		profileInfo.OnLevelChanged += this.method_1;
		profileInfo.OnBanChanged += this.method_0;
		this.method_0(EBanType.Trading);
		this.UpdateLevel();
	}

	// Token: 0x06008014 RID: 32788 RVA: 0x002408C4 File Offset: 0x0023EAC4
	public bool CanBuyItem(Item item)
	{
		return item.GetAllItems().Where<Item>(new Func<Item, bool>(Profile.GClass1625.Class1082.class1082_0.method_0)).All<Item>(new Func<Item, bool>(this.method_2));
	}

	// Token: 0x06008015 RID: 32789 RVA: 0x00240901 File Offset: 0x0023EB01
	public bool CanBuyItem(ItemTemplate itemTemplate)
	{
		return !this.Settings.DoesNotBuyItems.Contains(itemTemplate) && this.Settings.BuysItems.Contains(itemTemplate);
	}

	// Token: 0x06008016 RID: 32790 RVA: 0x0024092C File Offset: 0x0023EB2C
	public bool CanBuyRootItem(Item item, out IReadOnlyList<Item> unsellableParts)
	{
		List<Item> list = new List<Item>();
		unsellableParts = list;
		bool flag = false;
		foreach (Item item2 in item.GetAllItems())
		{
			bool flag2 = this.CanBuyItem(item2.Template);
			if (!flag && !flag2)
			{
				return false;
			}
			if (!flag2)
			{
				list.Add(item2);
			}
			flag = true;
		}
		return true;
	}

	// Token: 0x06008017 RID: 32791 RVA: 0x002409AC File Offset: 0x0023EBAC
	public bool TryGetNextLoyalty(out BackendConfigSettingsClass.TraderLoyaltyLevel nextLoyalty)
	{
		BackendConfigSettingsClass.TraderSettings settings = this.Settings;
		BackendConfigSettingsClass.TraderLoyaltyLevel? traderLoyaltyLevel = ((settings != null) ? settings.GetLoyaltyLevelSettings(this.LoyaltyLevel + 1) : null);
		nextLoyalty = traderLoyaltyLevel ?? default(BackendConfigSettingsClass.TraderLoyaltyLevel);
		return traderLoyaltyLevel != null;
	}

	// Token: 0x06008018 RID: 32792 RVA: 0x00240A08 File Offset: 0x0023EC08
	protected virtual void UpdateLevel()
	{
		if (this.Settings == null)
		{
			return;
		}
		int loyaltyLevel = this.Settings.GetLoyaltyLevel(this);
		if (loyaltyLevel == this.LoyaltyLevel)
		{
			return;
		}
		this.LoyaltyLevel = loyaltyLevel;
		BackendConfigSettingsClass.TraderLoyaltyLevel? loyaltyLevelSettings = this.Settings.GetLoyaltyLevelSettings(this.LoyaltyLevel);
		if (loyaltyLevelSettings == null)
		{
			throw new IndexOutOfRangeException(string.Format("Loyalty level {0} not found.", this.LoyaltyLevel));
		}
		this.CurrentLoyalty = loyaltyLevelSettings.Value;
		Action action = this.action_2;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x06008019 RID: 32793 RVA: 0x00240A90 File Offset: 0x0023EC90
	private void method_0(EBanType banType = EBanType.Trading)
	{
		if (banType != EBanType.Trading)
		{
			return;
		}
		bool flag = this.gclass1627_0.GetBan(EBanType.Trading) != null;
		if (this.bool_1 == flag)
		{
			return;
		}
		this.bool_1 = flag;
		Action action = this.action_3;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600801A RID: 32794 RVA: 0x00240AD3 File Offset: 0x0023ECD3
	public virtual void SetStanding(double value)
	{
		if (this.Standing.ApproxEquals(value))
		{
			return;
		}
		this.Standing = value;
		this.UpdateLevel();
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600801B RID: 32795 RVA: 0x00240B01 File Offset: 0x0023ED01
	public void SetSalesSum(long value)
	{
		if (this.SalesSum == value)
		{
			return;
		}
		this.SalesSum = value;
		this.UpdateLevel();
		Action action = this.action_1;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600801C RID: 32796 RVA: 0x00240B2A File Offset: 0x0023ED2A
	public void SetUnlocked(bool unlocked)
	{
		unlocked |= this.Settings.UnlockedByDefault;
		if (this.Unlocked == unlocked)
		{
			return;
		}
		this.Unlocked = unlocked;
		Action action = this.action_3;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600801D RID: 32797 RVA: 0x00240B5E File Offset: 0x0023ED5E
	public void SetDisabled(bool disabled)
	{
		if (this.Disabled == disabled)
		{
			return;
		}
		this.Disabled = disabled;
		Action action = this.action_3;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600801E RID: 32798 RVA: 0x00240B81 File Offset: 0x0023ED81
	public void SetResupplyTime(int resupplyTime)
	{
		if (this.NextResupply == resupplyTime)
		{
			return;
		}
		this.NextResupply = resupplyTime;
		Action action = this.action_4;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x06008020 RID: 32800 RVA: 0x00240BA4 File Offset: 0x0023EDA4
	[CompilerGenerated]
	private void method_1(int _, int __)
	{
		this.UpdateLevel();
	}

	// Token: 0x06008021 RID: 32801 RVA: 0x00240BAC File Offset: 0x0023EDAC
	[CompilerGenerated]
	private bool method_2(Item subItem)
	{
		return this.CanBuyItem(subItem.Template);
	}

	// Token: 0x040073A2 RID: 29602
	private const int int_0 = 4;

	// Token: 0x040073A3 RID: 29603
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x040073A4 RID: 29604
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x040073A5 RID: 29605
	[CompilerGenerated]
	private Action action_2;

	// Token: 0x040073A6 RID: 29606
	[CompilerGenerated]
	private Action action_3;

	// Token: 0x040073A7 RID: 29607
	[CompilerGenerated]
	private Action action_4;

	// Token: 0x040073A8 RID: 29608
	[CompilerGenerated]
	private int int_1;

	// Token: 0x040073A9 RID: 29609
	[CompilerGenerated]
	private long long_0;

	// Token: 0x040073AA RID: 29610
	[CompilerGenerated]
	private double double_0;

	// Token: 0x040073AB RID: 29611
	[CompilerGenerated]
	private int int_2;

	// Token: 0x040073AC RID: 29612
	[JsonProperty("unlocked")]
	public bool Unlocked;

	// Token: 0x040073AD RID: 29613
	[CompilerGenerated]
	private bool bool_0;

	// Token: 0x040073AE RID: 29614
	private InfoClass gclass1627_0;

	// Token: 0x040073AF RID: 29615
	private bool bool_1;

	// Token: 0x040073B0 RID: 29616
	[CompilerGenerated]
	private string string_0;

	// Token: 0x040073B1 RID: 29617
	[CompilerGenerated]
	private BackendConfigSettingsClass.TraderSettings traderSettings_0;

	// Token: 0x040073B2 RID: 29618
	[CompilerGenerated]
	private BackendConfigSettingsClass.TraderLoyaltyLevel traderLoyaltyLevel_0;

	// Token: 0x020013FF RID: 5119
	[CompilerGenerated]
	[Serializable]
	private sealed class Class1082
	{
		// Token: 0x06008024 RID: 32804 RVA: 0x00240BC6 File Offset: 0x0023EDC6
		internal bool method_0(Item subItem)
		{
			return !(subItem is StashClass);
		}

		// Token: 0x040073B3 RID: 29619
		public static readonly Profile.GClass1625.Class1082 class1082_0 = new Profile.GClass1625.Class1082();

		// Token: 0x040073B4 RID: 29620
		public static Func<Item, bool> func_0;
	}
}

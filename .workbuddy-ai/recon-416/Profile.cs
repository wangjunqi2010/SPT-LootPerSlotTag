using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.BinarySerialization;
using EFT.Counters;
using EFT.Customization;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.Notes;
using EFT.Prestige;
using EFT.Quests;
using JsonType;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001181 RID: 4481
	public class Profile : IProfileDataContainer, IInventoryProfileInfo
	{
		// Token: 0x06008DB1 RID: 36273 RVA: 0x004A2E70 File Offset: 0x004A1070
		public Profile(ProfileDescriptor descriptor)
		{
			this.Id = descriptor.Id;
			this.AccountId = descriptor.AccountId;
			this.PetId = descriptor.PetId;
			this.KarmaValue = descriptor.KarmaValue;
			this.Info = this.ProfileInfoFactory(descriptor.Info);
			this.Customization = new BodyCustomization(descriptor.Customization);
			this.Encyclopedia = descriptor.Encyclopedia;
			this.Health = descriptor.Health;
			this.Inventory = descriptor.Inventory.ToInventory();
			this.Skills = new SkillManager(descriptor.Skills);
			this.Stats = new ProfileStatsSeparator(descriptor.Stats);
			this.QuestsData = descriptor.QuestsData;
			this.AchievementsData = descriptor.AchievementsData;
			this.PrestigeData = descriptor.PrestigeData.Select<KeyValuePair<MongoID, int>, PrestigeStatusData>(new Func<KeyValuePair<MongoID, int>, PrestigeStatusData>(Profile.CG_Ctor1.CG_Ctor1.method_0)).ToList<PrestigeStatusData>();
			this.ProfileVariables = new ProfileVariablesStorage(descriptor.VariableData);
			this.UnlockedRecipeInfo = descriptor.UnlockedRecipeInfo;
			this.TransferLimitData = descriptor.TransferLimitData;
			this.CheckedMagazines = descriptor.CheckedMagazines;
			this.CheckedChambers = descriptor.CheckedChambers;
			this.TaskConditionCounters = descriptor.TaskConditionCounters.ToDictionary<KeyValuePair<MongoID, TaskConditionCounterDescriptor>, MongoID, TaskConditionCounter>(new Func<KeyValuePair<MongoID, TaskConditionCounterDescriptor>, MongoID>(Profile.CG_Ctor1.CG_Ctor1.method_1), new Func<KeyValuePair<MongoID, TaskConditionCounterDescriptor>, TaskConditionCounter>(Profile.CG_Ctor1.CG_Ctor1.method_2));
			this.InsuredItems = descriptor.InsuredItems;
			this.WishlistManager = new WishlistManager(descriptor.WishList);
			this.Notes = new NotesManager(descriptor.Notes);
			IEnumerable<Bonus> enumerable = descriptor.Bonuses.Select<BonusDescriptor, Bonus>(new Func<BonusDescriptor, Bonus>(Profile.CG_Ctor1.CG_Ctor1.method_3));
			this.BonusController = new BonusController(enumerable, this.Skills);
			Stash stash = this.Inventory.Stash;
			if (stash != null)
			{
				stash.UpdateBonuses(this.BonusController);
			}
			this.Skills.Init(this.BonusController);
			this.Hideout = descriptor.Hideout;
			this.RagfairInfo = descriptor.RagfairInfo;
			MongoID fenceId = Singleton<GlobalConfiguration>.Instance.FenceSettings.FenceId;
			IEnumerable<MongoID> keys = Singleton<GlobalConfiguration>.Instance.TradersSettings.Keys;
			this.TradersInfo = new Dictionary<MongoID, Profile.TraderInfo>();
			foreach (MongoID mongoID in keys)
			{
				Profile.CG_Ctor cg_Ctor = new Profile.CG_Ctor();
				cg_Ctor.profile_0 = this;
				TraderInfoDescriptor traderInfoDescriptor;
				if (!descriptor.TradersInfo.TryGetValue(mongoID, out traderInfoDescriptor))
				{
					traderInfoDescriptor = new TraderInfoDescriptor();
				}
				if (mongoID != fenceId)
				{
					cg_Ctor.traderInfo = new Profile.TraderInfo(mongoID, traderInfoDescriptor, this.Info);
				}
				else
				{
					this.FenceInfo = new Profile.FenceTraderInfo(mongoID, traderInfoDescriptor, this);
					cg_Ctor.traderInfo = this.FenceInfo;
				}
				this.TradersInfo[mongoID] = cg_Ctor.traderInfo;
				cg_Ctor.traderInfo.OnLoyaltyChanged += cg_Ctor.method_0;
				cg_Ctor.traderInfo.OnStandingChanged += cg_Ctor.method_1;
			}
			MongoID mongoID2;
			if (this.Customization.TryGetValue(EBodyModelPart.DogTag, out mongoID2))
			{
				this.SetUpDogTagSlot(mongoID2, null);
			}
		}

		// Token: 0x06008DB2 RID: 36274 RVA: 0x001D7125 File Offset: 0x001D5325
		public virtual ProfileInfo ProfileInfoFactory(ProfileInfoDescriptor descriptor)
		{
			return new ProfileInfo(descriptor);
		}

		// Token: 0x06008DB3 RID: 36275 RVA: 0x001D712D File Offset: 0x001D532D
		public Profile Clone()
		{
			return new Profile(new ProfileDescriptor(this, FullySearchedSearchController.Instance));
		}

		// Token: 0x1700158B RID: 5515
		// (get) Token: 0x06008DB4 RID: 36276 RVA: 0x001D713F File Offset: 0x001D533F
		public Dictionary<MongoID, Profile.TraderInfo> TradersInfo { get; }

		// Token: 0x1700158C RID: 5516
		// (get) Token: 0x06008DB5 RID: 36277 RVA: 0x001D7147 File Offset: 0x001D5347
		// (set) Token: 0x06008DB6 RID: 36278 RVA: 0x001D714F File Offset: 0x001D534F
		public BonusController BonusController { get; set; }

		// Token: 0x1700158D RID: 5517
		// (get) Token: 0x06008DB7 RID: 36279 RVA: 0x001D7158 File Offset: 0x001D5358
		public string Nickname
		{
			get
			{
				return this.Info.Nickname;
			}
		}

		// Token: 0x1700158E RID: 5518
		// (get) Token: 0x06008DB8 RID: 36280 RVA: 0x001D7165 File Offset: 0x001D5365
		public string ProfileId
		{
			get
			{
				return this.Id;
			}
		}

		// Token: 0x1700158F RID: 5519
		// (get) Token: 0x06008DB9 RID: 36281 RVA: 0x001D716D File Offset: 0x001D536D
		[JsonIgnore]
		public IInventoryProfileSkillInfo SkillsInfo
		{
			get
			{
				return this.Skills;
			}
		}

		// Token: 0x17001590 RID: 5520
		// (get) Token: 0x06008DBA RID: 36282 RVA: 0x001D7175 File Offset: 0x001D5375
		[JsonIgnore]
		public Inventory InventoryInfo
		{
			get
			{
				return this.Inventory;
			}
		}

		// Token: 0x17001591 RID: 5521
		// (get) Token: 0x06008DBB RID: 36283 RVA: 0x001D717D File Offset: 0x001D537D
		// (set) Token: 0x06008DBC RID: 36284 RVA: 0x001D718A File Offset: 0x001D538A
		public int Experience
		{
			get
			{
				return this.Info.Experience;
			}
			set
			{
				this.Info.Experience = value;
			}
		}

		// Token: 0x06008DBD RID: 36285 RVA: 0x004A31DC File Offset: 0x004A13DC
		public void SetUpDogTagSlot(MongoID dogTagId, ItemController itemController = null)
		{
			bool flag;
			if (flag = itemController == null)
			{
				itemController = new ItemController(Singleton<ItemFactory>.Instance.CreateFakeStash(null), this.ProfileId, this.ProfileId, true, EOwnerType.Profile);
			}
			Item itemClone = Singleton<CustomizationSolver>.Instance.GetDogTag(dogTagId).GetItemClone(this.Side);
			Slot slot = this.Inventory.Equipment.GetSlot(EquipmentSlot.Dogtag);
			if (slot.ContainedItem != null)
			{
				OperationResult<ContainerRemoveResult> operationResult = slot.RemoveItemWithoutRestrictions();
				if (operationResult.Failed)
				{
					Debug.LogError(operationResult.Error);
					return;
				}
				if (!flag)
				{
					operationResult.Value.RaiseEvents(itemController, CommandStatus.Begin);
					operationResult.Value.RaiseEvents(itemController, CommandStatus.Succeed);
				}
			}
			OperationResult<AddResult> operationResult2 = ItemManipulator.AddWithoutRestrictions(itemClone, slot.CreateItemAddress(), itemController);
			if (operationResult2.Failed)
			{
				Debug.LogError(operationResult2.Error);
				return;
			}
			if (!flag)
			{
				operationResult2.Value.RaiseEvents(itemController, CommandStatus.Begin);
				operationResult2.Value.RaiseEvents(itemController, CommandStatus.Succeed);
			}
		}

		// Token: 0x06008DBE RID: 36286 RVA: 0x001D7198 File Offset: 0x001D5398
		public bool ForgetInEncyclopedia(MongoID itemId)
		{
			return this.Encyclopedia.Remove(itemId);
		}

		// Token: 0x06008DBF RID: 36287 RVA: 0x001D71A6 File Offset: 0x001D53A6
		public void LearnInEncyclopedia(MongoID itemId)
		{
			this.Encyclopedia.Add(itemId, false);
		}

		// Token: 0x06008DC0 RID: 36288 RVA: 0x001D71B5 File Offset: 0x001D53B5
		public bool IsCheckedChambers(MongoID weaponId)
		{
			return this.CheckedChambers.Contains(weaponId);
		}

		// Token: 0x06008DC1 RID: 36289 RVA: 0x001D71C3 File Offset: 0x001D53C3
		public void CheckChamber(MongoID weaponId)
		{
			this.CheckedChambers.Add(weaponId);
		}

		// Token: 0x06008DC2 RID: 36290 RVA: 0x001D71D1 File Offset: 0x001D53D1
		public void UnCheckChamber(MongoID weaponId)
		{
			this.CheckedChambers.Remove(weaponId);
		}

		// Token: 0x06008DC3 RID: 36291 RVA: 0x001D71E0 File Offset: 0x001D53E0
		public bool IsCheckedMagazines(MongoID magazineId)
		{
			return this.CheckedMagazines.ContainsKey(magazineId);
		}

		// Token: 0x06008DC4 RID: 36292 RVA: 0x001D71EE File Offset: 0x001D53EE
		public void CheckMagazines(MongoID magazineId, int value)
		{
			this.CheckedMagazines[magazineId] = value;
		}

		// Token: 0x06008DC5 RID: 36293 RVA: 0x001D71FD File Offset: 0x001D53FD
		public void UnCheckMagazines(MongoID magazineId)
		{
			this.CheckedMagazines.Remove(magazineId);
		}

		// Token: 0x06008DC6 RID: 36294 RVA: 0x001D720C File Offset: 0x001D540C
		public int CheckMagazinesValue(MongoID magazineId)
		{
			return this.CheckedMagazines[magazineId];
		}

		// Token: 0x06008DC7 RID: 36295 RVA: 0x001D721A File Offset: 0x001D541A
		public void AddSessionCounterLong(int examineExperience, CountersCollection.Identifier identifier)
		{
			this.EftStats.SessionCounters.AddLong((long)examineExperience, identifier);
		}

		// Token: 0x17001592 RID: 5522
		// (get) Token: 0x06008DC8 RID: 36296 RVA: 0x001D722F File Offset: 0x001D542F
		public EPlayerSide Side
		{
			get
			{
				return this.Info.Side;
			}
		}

		// Token: 0x17001593 RID: 5523
		// (get) Token: 0x06008DC9 RID: 36297 RVA: 0x001D723C File Offset: 0x001D543C
		public int PrestigeLevel
		{
			get
			{
				return this.Info.PrestigeLevel;
			}
		}

		// Token: 0x17001594 RID: 5524
		// (get) Token: 0x06008DCA RID: 36298 RVA: 0x001D7249 File Offset: 0x001D5449
		string IProfileDataContainer.ProfileId
		{
			get
			{
				return this.Id;
			}
		}

		// Token: 0x17001595 RID: 5525
		// (get) Token: 0x06008DCB RID: 36299 RVA: 0x001D7251 File Offset: 0x001D5451
		// (set) Token: 0x06008DCC RID: 36300 RVA: 0x001D7259 File Offset: 0x001D5459
		public Profile.FenceTraderInfo FenceInfo { get; set; }

		// Token: 0x06008DCD RID: 36301 RVA: 0x004A32CC File Offset: 0x004A14CC
		public PlayerVisualRepresentation GetVisualEquipmentState(bool firstLevelItemsOnly = true)
		{
			return new PlayerVisualRepresentation(new PlayerInfo
			{
				Level = this.Info.Level,
				MemberCategory = ((this.Info.Side != EPlayerSide.Savage) ? this.Info.SelectedMemberCategory : EMemberCategory.Default),
				SelectedMemberCategory = this.Info.SelectedMemberCategory,
				Nickname = this.Info.Nickname,
				Side = this.Info.Side,
				Health = this.Health
			}, this.Customization, firstLevelItemsOnly ? this.Inventory.Equipment.CloneVisibleItem<InventoryEquipment>() : this.Inventory.Equipment);
		}

		// Token: 0x06008DCE RID: 36302 RVA: 0x001D7262 File Offset: 0x001D5462
		public bool TryGetTraderInfo(string traderId, out Profile.TraderInfo traderInfo)
		{
			return this.TradersInfo.TryGetValue(traderId, out traderInfo);
		}

		// Token: 0x17001596 RID: 5526
		// (get) Token: 0x06008DCF RID: 36303 RVA: 0x001D7276 File Offset: 0x001D5476
		public int MagDrillsMastering
		{
			get
			{
				return this.Skills.MagDrills.Level / 10;
			}
		}

		// Token: 0x14000209 RID: 521
		// (add) Token: 0x06008DD0 RID: 36304 RVA: 0x004A337C File Offset: 0x004A157C
		// (remove) Token: 0x06008DD1 RID: 36305 RVA: 0x004A33B4 File Offset: 0x004A15B4
		public event Action<string, string> OnItemZoneDropped;

		// Token: 0x1400020A RID: 522
		// (add) Token: 0x06008DD2 RID: 36306 RVA: 0x004A33EC File Offset: 0x004A15EC
		// (remove) Token: 0x06008DD3 RID: 36307 RVA: 0x004A3424 File Offset: 0x004A1624
		public event Action<Profile.TraderInfo> OnTraderStandingChanged;

		// Token: 0x1400020B RID: 523
		// (add) Token: 0x06008DD4 RID: 36308 RVA: 0x004A345C File Offset: 0x004A165C
		// (remove) Token: 0x06008DD5 RID: 36309 RVA: 0x004A3494 File Offset: 0x004A1694
		public event Action<Profile.TraderInfo> OnTraderLoyaltyChanged;

		// Token: 0x06008DD6 RID: 36310 RVA: 0x004A34CC File Offset: 0x004A16CC
		public double GetTraderStanding(string traderId)
		{
			Profile.TraderInfo traderInfo;
			if (this.TryGetTraderInfo(traderId, out traderInfo))
			{
				return traderInfo.Standing;
			}
			return -1.0;
		}

		// Token: 0x06008DD7 RID: 36311 RVA: 0x004A34F4 File Offset: 0x004A16F4
		public int GetTraderLoyalty(string traderId)
		{
			Profile.TraderInfo traderInfo;
			if (this.TryGetTraderInfo(traderId, out traderInfo))
			{
				return traderInfo.LoyaltyLevel;
			}
			return -1;
		}

		// Token: 0x06008DD8 RID: 36312 RVA: 0x004A3514 File Offset: 0x004A1714
		public int GetExfiltrationPrice(int price, MarkOfUnknown markOfUnknown)
		{
			float num = this.FenceInfo.FenceLoyalty.ExfiltrationPriceModifier * (float)price;
			float num2 = ((markOfUnknown != null) ? markOfUnknown.TradersDiscount : 1f);
			return Math.Max((int)(num * num2 * (1f - this.Skills.CharismaExfiltrationDiscount)), 1);
		}

		// Token: 0x06008DD9 RID: 36313 RVA: 0x004A3568 File Offset: 0x004A1768
		public TaskConditionCounter GetTaskConditionCounter(IConditional source, MongoID conditionId)
		{
			Condition conditionCounterTemplate = source.GetConditionCounterTemplate(conditionId);
			if (!this.TaskConditionCounters.ContainsKey(conditionId))
			{
				this.TaskConditionCounters[conditionId] = new TaskConditionCounter(source, conditionCounterTemplate);
			}
			return this.TaskConditionCounters[conditionId];
		}

		// Token: 0x17001597 RID: 5527
		// (get) Token: 0x06008DDA RID: 36314 RVA: 0x004A35AC File Offset: 0x004A17AC
		// (set) Token: 0x06008DDB RID: 36315 RVA: 0x001D728B File Offset: 0x001D548B
		public ProfileStats EftStats
		{
			get
			{
				ProfileStats profileStats;
				if ((profileStats = this.Stats.Eft) == null)
				{
					profileStats = (this.Stats.Eft = new ProfileStats(new ProfileStatsDescriptor()));
				}
				return profileStats;
			}
			set
			{
				this.Stats.Eft = value;
			}
		}

		// Token: 0x06008DDC RID: 36316 RVA: 0x004A35E0 File Offset: 0x004A17E0
		public int CheckedMagazineSkillLevel(MongoID id)
		{
			int num;
			if (!this.CheckedMagazines.TryGetValue(id, out num))
			{
				return 0;
			}
			return num;
		}

		// Token: 0x06008DDD RID: 36317 RVA: 0x001D7299 File Offset: 0x001D5499
		public void AddToCarriedQuestItems(string id)
		{
			if (!this.EftStats.CarriedQuestItems.Contains(id))
			{
				this.EftStats.CarriedQuestItems.Add(id);
			}
		}

		// Token: 0x17001598 RID: 5528
		// (get) Token: 0x06008DDE RID: 36318 RVA: 0x001D72C9 File Offset: 0x001D54C9
		public ProfileStats.ESurvivorClass SurvivorClass
		{
			get
			{
				if (this.Info.Level >= 20)
				{
					return this.EftStats.SurvivorClass;
				}
				return ProfileStats.ESurvivorClass.Unknown;
			}
		}

		// Token: 0x06008DDF RID: 36319 RVA: 0x001D72E7 File Offset: 0x001D54E7
		public bool Examined(Item item)
		{
			return this.Encyclopedia == null || this.Encyclopedia.ContainsKey(item.TemplateId) || item.ExaminedByDefault;
		}

		// Token: 0x06008DE0 RID: 36320 RVA: 0x001D730E File Offset: 0x001D550E
		public bool Examined(MongoID templateId)
		{
			return this.Encyclopedia == null || this.Encyclopedia.ContainsKey(templateId);
		}

		// Token: 0x06008DE1 RID: 36321 RVA: 0x004A3600 File Offset: 0x004A1800
		public void LearnAll()
		{
			foreach (Item item in this.Inventory.GetPlayerItems(EPlayerItems.NonQuestItems).Where<Item>(new Func<Item, bool>(this.CG_LearnAll)))
			{
				this.Encyclopedia.Add(item.TemplateId, false);
			}
		}

		// Token: 0x06008DE2 RID: 36322 RVA: 0x001D7326 File Offset: 0x001D5526
		public void ItemDroppedAtPlace(string itemId, string zoneId)
		{
			Action<string, string> onItemZoneDropped = this.OnItemZoneDropped;
			if (onItemZoneDropped == null)
			{
				return;
			}
			onItemZoneDropped(itemId, zoneId);
		}

		// Token: 0x06008DE3 RID: 36323 RVA: 0x001D733A File Offset: 0x001D553A
		public IEnumerable<ResourceKey> GetAllPrefabPaths(bool allCustomization = true)
		{
			CustomizationSolver instance = Singleton<CustomizationSolver>.Instance;
			BodyCustomization partsWithVisual = this.Customization.GetPartsWithVisual();
			if (instance != null)
			{
				Dictionary<EBodyModelPart, MongoID>.Enumerator enumerator = partsWithVisual.GetEnumerator();
				for (;;)
				{
					MongoID mongoID2;
					try
					{
						IL_00C0:
						while (enumerator.MoveNext())
						{
							KeyValuePair<EBodyModelPart, MongoID> keyValuePair = enumerator.Current;
							EBodyModelPart ebodyModelPart;
							MongoID mongoID;
							keyValuePair.Deconstruct(out ebodyModelPart, out mongoID);
							EBodyModelPart ebodyModelPart2 = ebodyModelPart;
							mongoID2 = mongoID;
							bool flag = ebodyModelPart2 == EBodyModelPart.Body || ebodyModelPart2 == EBodyModelPart.Feet || ebodyModelPart2 == EBodyModelPart.Head;
							if (allCustomization || flag)
							{
								goto IL_012E;
							}
						}
						break;
						IL_0078:
						goto IL_00C0;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					break;
					IL_012E:
					yield return instance.GetBundle(mongoID2);
					goto IL_0078;
				}
				enumerator = default(Dictionary<EBodyModelPart, MongoID>.Enumerator);
			}
			CustomizationSolver customizationSolver = instance;
			ResourceKey resourceKey = ((customizationSolver != null) ? customizationSolver.GetWatchBundle(partsWithVisual[EBodyModelPart.Hands]).WatchPrefab : null);
			if (resourceKey != null && !string.IsNullOrEmpty(resourceKey.path))
			{
				yield return resourceKey;
			}
			IEnumerable<ItemTemplate> enumerable = this.Inventory.Equipment.GetAllItemsFromCollection().Select<Item, ItemTemplate>(new Func<Item, ItemTemplate>(Profile.CG_Ctor1.CG_Ctor1.method_4));
			IEnumerator<ItemTemplate> enumerator2 = enumerable.GetEnumerator();
			for (;;)
			{
				IEnumerator<ResourceKey> enumerator3;
				try
				{
					while (enumerator2.MoveNext())
					{
						ItemTemplate itemTemplate = enumerator2.Current;
						enumerator3 = itemTemplate.AllResources.GetEnumerator();
						while (!enumerator3.MoveNext())
						{
							goto IL_01AD;
							Block_17:
							try
							{
								continue;
								IL_01AD:;
							}
							finally
							{
								if (enumerator3 != null)
								{
									enumerator3.Dispose();
								}
							}
							goto JumpOutOfTryFinally-5;
						}
						goto IL_026A;
						JumpOutOfTryFinally-5:
						enumerator3 = null;
					}
					break;
					IL_01A3:
					goto Block_17;
				}
				finally
				{
					if (enumerator2 != null)
					{
						enumerator2.Dispose();
					}
				}
				break;
				IL_026A:
				ResourceKey resourceKey2 = enumerator3.Current;
				yield return resourceKey2;
				goto IL_01A3;
			}
			enumerator2 = null;
			CustomizationSolver customizationSolver2 = instance;
			string text;
			if (customizationSolver2 != null)
			{
				CustomizationPlayerVoice voice = customizationSolver2.GetVoice(this.Customization[EBodyModelPart.Voice]);
				if (voice != null)
				{
					text = voice.Name;
					goto IL_0234;
				}
			}
			text = null;
			IL_0234:
			string text2 = text;
			if (!text2.IsNullOrEmpty())
			{
				yield return new ResourceKey
				{
					path = InGameBundles.TakePhrasePath(text2),
					rcid = text2
				};
			}
			yield break;
			yield break;
		}

		// Token: 0x06008DE4 RID: 36324 RVA: 0x004A3674 File Offset: 0x004A1874
		public void SetSpawnedInSession(bool value)
		{
			foreach (Item item in this.Inventory.GetPlayerItems(EPlayerItems.All))
			{
				item.SpawnedInSession = value;
			}
		}

		// Token: 0x06008DE5 RID: 36325 RVA: 0x001D7351 File Offset: 0x001D5551
		public void SetDefaultFenceInfo()
		{
			this.FenceInfo = new Profile.FenceTraderInfo(Singleton<GlobalConfiguration>.Instance.FenceSettings.FenceId, new TraderInfoDescriptor(), this);
		}

		// Token: 0x06008DE6 RID: 36326 RVA: 0x001D7373 File Offset: 0x001D5573
		[CompilerGenerated]
		public bool CG_LearnAll(Item item)
		{
			return !this.Encyclopedia.ContainsKey(item.TemplateId);
		}

		// Token: 0x04007584 RID: 30084
		public string Id;

		// Token: 0x04007585 RID: 30085
		public readonly string AccountId;

		// Token: 0x04007586 RID: 30086
		public readonly MongoID? PetId;

		// Token: 0x04007587 RID: 30087
		public readonly float KarmaValue;

		// Token: 0x04007588 RID: 30088
		public readonly ProfileInfo Info;

		// Token: 0x04007589 RID: 30089
		public BodyCustomization Customization;

		// Token: 0x0400758A RID: 30090
		public readonly Dictionary<MongoID, bool> Encyclopedia;

		// Token: 0x0400758B RID: 30091
		public Profile.HealthInfo Health;

		// Token: 0x0400758C RID: 30092
		public Inventory Inventory;

		// Token: 0x0400758D RID: 30093
		public InsuredProfileItems[] InsuredItems;

		// Token: 0x0400758E RID: 30094
		public SkillManager Skills;

		// Token: 0x0400758F RID: 30095
		public readonly NotesManager Notes;

		// Token: 0x04007590 RID: 30096
		public readonly Dictionary<MongoID, TaskConditionCounter> TaskConditionCounters;

		// Token: 0x04007591 RID: 30097
		public List<QuestDataClass> QuestsData;

		// Token: 0x04007592 RID: 30098
		public readonly Dictionary<MongoID, int> AchievementsData;

		// Token: 0x04007593 RID: 30099
		public readonly IReadOnlyList<PrestigeStatusData> PrestigeData;

		// Token: 0x04007594 RID: 30100
		public readonly ProfileVariablesStorage ProfileVariables;

		// Token: 0x04007596 RID: 30102
		public readonly Profile.UnlockedInfo UnlockedRecipeInfo;

		// Token: 0x04007597 RID: 30103
		public readonly Profile.MoneyTransferLimitData TransferLimitData;

		// Token: 0x04007598 RID: 30104
		public readonly HideoutInfo Hideout;

		// Token: 0x04007599 RID: 30105
		public readonly ProfileRagfairInfo RagfairInfo;

		// Token: 0x0400759A RID: 30106
		public readonly WishlistManager WishlistManager;

		// Token: 0x0400759C RID: 30108
		[NonSerialized]
		public Dictionary<MongoID, int> _profileVariables;

		// Token: 0x040075A1 RID: 30113
		public readonly ProfileStatsSeparator Stats;

		// Token: 0x040075A2 RID: 30114
		public readonly Dictionary<MongoID, int> CheckedMagazines;

		// Token: 0x040075A3 RID: 30115
		public readonly List<MongoID> CheckedChambers;

		// Token: 0x02002A0A RID: 10762
		[GenerateBinarySerialization]
		public class HealthInfo
		{
			// Token: 0x0400EFD7 RID: 61399
			[JsonProperty("BodyParts")]
			public Dictionary<EBodyPart, Profile.HealthInfo.BodyPartInfo> BodyParts = new Dictionary<EBodyPart, Profile.HealthInfo.BodyPartInfo>();

			// Token: 0x0400EFD8 RID: 61400
			[JsonProperty("Energy")]
			public Profile.HealthInfo.ValueInfo Energy = new Profile.HealthInfo.ValueInfo();

			// Token: 0x0400EFD9 RID: 61401
			[JsonProperty("Hydration")]
			public Profile.HealthInfo.ValueInfo Hydration = new Profile.HealthInfo.ValueInfo();

			// Token: 0x0400EFDA RID: 61402
			[JsonProperty("Temperature")]
			public Profile.HealthInfo.ValueInfo Temperature = Singleton<GlobalConfiguration>.Instance.Health.ProfileHealthSettings.HealthFactorsSettings[EHealthFactorType.Temperature].ValueInfo;

			// Token: 0x0400EFDB RID: 61403
			[JsonProperty("Poison")]
			public Profile.HealthInfo.ValueInfo Poison = new Profile.HealthInfo.ValueInfo
			{
				Current = 0f,
				Minimum = 0f,
				Maximum = 100f
			};

			// Token: 0x0400EFDC RID: 61404
			[JsonProperty("UpdateTime")]
			public int? UpdateTime;

			// Token: 0x02003A06 RID: 14854
			[GenerateBinarySerialization]
			public class ValueInfo
			{
				// Token: 0x04012A2A RID: 76330
				[JsonProperty("Current")]
				public float Current;

				// Token: 0x04012A2B RID: 76331
				[JsonProperty("Minimum")]
				public float Minimum;

				// Token: 0x04012A2C RID: 76332
				[JsonProperty("Maximum")]
				public float Maximum;

				// Token: 0x04012A2D RID: 76333
				[JsonProperty("OverDamageReceivedMultiplier")]
				public float OverDamageReceivedMultiplier;

				// Token: 0x04012A2E RID: 76334
				[JsonProperty("EnvironmentDamageMultiplier")]
				public float EnvironmentDamageMultiplier;
			}

			// Token: 0x02003A07 RID: 14855
			[GenerateBinarySerialization]
			public class EffectInfo
			{
				// Token: 0x04012A2F RID: 76335
				[JsonProperty("Time")]
				public float Time = -1f;
			}

			// Token: 0x02003A08 RID: 14856
			[GenerateBinarySerialization]
			public class BodyPartInfo
			{
				// Token: 0x04012A30 RID: 76336
				[JsonProperty("Health")]
				public Profile.HealthInfo.ValueInfo Health = new Profile.HealthInfo.ValueInfo();

				// Token: 0x04012A31 RID: 76337
				[JsonProperty("Effects")]
				public Dictionary<string, Profile.HealthInfo.EffectInfo> Effects = new Dictionary<string, Profile.HealthInfo.EffectInfo>();
			}
		}

		// Token: 0x02002A0B RID: 10763
		public enum ETraderType
		{
			// Token: 0x0400EFDE RID: 61406
			None = -1,
			// Token: 0x0400EFDF RID: 61407
			Lightkeeper,
			// Token: 0x0400EFE0 RID: 61408
			Btr,
			// Token: 0x0400EFE1 RID: 61409
			Ragman,
			// Token: 0x0400EFE2 RID: 61410
			ArenaManager,
			// Token: 0x0400EFE3 RID: 61411
			Prapor,
			// Token: 0x0400EFE4 RID: 61412
			Terapevt,
			// Token: 0x0400EFE5 RID: 61413
			Fence,
			// Token: 0x0400EFE6 RID: 61414
			Mechanic,
			// Token: 0x0400EFE7 RID: 61415
			Skier,
			// Token: 0x0400EFE8 RID: 61416
			Peacekeeper
		}

		// Token: 0x02002A0C RID: 10764
		public class TraderInfo : GlobalConfiguration.ITraderInfo
		{
			// Token: 0x14000488 RID: 1160
			// (add) Token: 0x060128A6 RID: 75942 RVA: 0x00688A38 File Offset: 0x00686C38
			// (remove) Token: 0x060128A7 RID: 75943 RVA: 0x00688A70 File Offset: 0x00686C70
			public event Action OnStandingChanged;

			// Token: 0x14000489 RID: 1161
			// (add) Token: 0x060128A8 RID: 75944 RVA: 0x00688AA8 File Offset: 0x00686CA8
			// (remove) Token: 0x060128A9 RID: 75945 RVA: 0x00688AE0 File Offset: 0x00686CE0
			public event Action OnSalesSumChanged;

			// Token: 0x1400048A RID: 1162
			// (add) Token: 0x060128AA RID: 75946 RVA: 0x00688B18 File Offset: 0x00686D18
			// (remove) Token: 0x060128AB RID: 75947 RVA: 0x00688B50 File Offset: 0x00686D50
			public event Action OnLoyaltyChanged;

			// Token: 0x1400048B RID: 1163
			// (add) Token: 0x060128AC RID: 75948 RVA: 0x00688B88 File Offset: 0x00686D88
			// (remove) Token: 0x060128AD RID: 75949 RVA: 0x00688BC0 File Offset: 0x00686DC0
			public event Action OnAvailabilityChanged;

			// Token: 0x1400048C RID: 1164
			// (add) Token: 0x060128AE RID: 75950 RVA: 0x00688BF8 File Offset: 0x00686DF8
			// (remove) Token: 0x060128AF RID: 75951 RVA: 0x00688C30 File Offset: 0x00686E30
			public event Action OnResupplyTimeChanged;

			// Token: 0x1400048D RID: 1165
			// (add) Token: 0x060128B0 RID: 75952 RVA: 0x00688C68 File Offset: 0x00686E68
			// (remove) Token: 0x060128B1 RID: 75953 RVA: 0x00688CA0 File Offset: 0x00686EA0
			public event Action OnTraderServicesUpdated;

			// Token: 0x1400048E RID: 1166
			// (add) Token: 0x060128B2 RID: 75954 RVA: 0x00688CD8 File Offset: 0x00686ED8
			// (remove) Token: 0x060128B3 RID: 75955 RVA: 0x00688D10 File Offset: 0x00686F10
			public event Action<string, int> OnSoldToTrader;

			// Token: 0x17002FE7 RID: 12263
			// (get) Token: 0x060128B4 RID: 75956 RVA: 0x00241C57 File Offset: 0x0023FE57
			// (set) Token: 0x060128B5 RID: 75957 RVA: 0x00241C5F File Offset: 0x0023FE5F
			public int LoyaltyLevel { get; set; }

			// Token: 0x17002FE8 RID: 12264
			// (get) Token: 0x060128B6 RID: 75958 RVA: 0x00241C68 File Offset: 0x0023FE68
			// (set) Token: 0x060128B7 RID: 75959 RVA: 0x00241C70 File Offset: 0x0023FE70
			public long SalesSum { get; set; }

			// Token: 0x17002FE9 RID: 12265
			// (get) Token: 0x060128B8 RID: 75960 RVA: 0x00241C79 File Offset: 0x0023FE79
			// (set) Token: 0x060128B9 RID: 75961 RVA: 0x00241C81 File Offset: 0x0023FE81
			public double Standing { get; set; }

			// Token: 0x17002FEA RID: 12266
			// (get) Token: 0x060128BA RID: 75962 RVA: 0x00241C8A File Offset: 0x0023FE8A
			// (set) Token: 0x060128BB RID: 75963 RVA: 0x00241C92 File Offset: 0x0023FE92
			public int NextResupply { get; set; }

			// Token: 0x17002FEB RID: 12267
			// (get) Token: 0x060128BC RID: 75964 RVA: 0x00241C9B File Offset: 0x0023FE9B
			// (set) Token: 0x060128BD RID: 75965 RVA: 0x00241CA3 File Offset: 0x0023FEA3
			public bool Unlocked { get; set; }

			// Token: 0x17002FEC RID: 12268
			// (get) Token: 0x060128BE RID: 75966 RVA: 0x00241CAC File Offset: 0x0023FEAC
			// (set) Token: 0x060128BF RID: 75967 RVA: 0x00241CB4 File Offset: 0x0023FEB4
			public bool Disabled { get; set; }

			// Token: 0x17002FED RID: 12269
			// (get) Token: 0x060128C0 RID: 75968 RVA: 0x00241CBD File Offset: 0x0023FEBD
			public bool Available
			{
				get
				{
					return !this.Disabled && this.Unlocked && !this._banned;
				}
			}

			// Token: 0x17002FEE RID: 12270
			// (get) Token: 0x060128C1 RID: 75969 RVA: 0x00241CDA File Offset: 0x0023FEDA
			public int ProfileLevel
			{
				get
				{
					return this._profileInfo.Level;
				}
			}

			// Token: 0x17002FEF RID: 12271
			// (get) Token: 0x060128C2 RID: 75970 RVA: 0x00241CE7 File Offset: 0x0023FEE7
			public string GameVersion
			{
				get
				{
					return this._profileInfo.GameVersion;
				}
			}

			// Token: 0x17002FF0 RID: 12272
			// (get) Token: 0x060128C3 RID: 75971 RVA: 0x00241CF4 File Offset: 0x0023FEF4
			// (set) Token: 0x060128C4 RID: 75972 RVA: 0x00241CFC File Offset: 0x0023FEFC
			public GlobalConfiguration.TraderSettings Settings { get; set; }

			// Token: 0x17002FF1 RID: 12273
			// (get) Token: 0x060128C5 RID: 75973 RVA: 0x00241D05 File Offset: 0x0023FF05
			// (set) Token: 0x060128C6 RID: 75974 RVA: 0x00241D0D File Offset: 0x0023FF0D
			public GlobalConfiguration.TraderLoyaltyLevel CurrentLoyalty { get; set; }

			// Token: 0x17002FF2 RID: 12274
			// (get) Token: 0x060128C7 RID: 75975 RVA: 0x00688D48 File Offset: 0x00686F48
			public int MaxLoyaltyLevel
			{
				get
				{
					GlobalConfiguration.TraderSettings settings = this.Settings;
					int? num;
					if (settings == null)
					{
						num = null;
					}
					else
					{
						GlobalConfiguration.TraderLoyaltyLevel[] loyaltyLevels = settings.LoyaltyLevels;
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

			// Token: 0x17002FF3 RID: 12275
			// (get) Token: 0x060128C8 RID: 75976 RVA: 0x00241D16 File Offset: 0x0023FF16
			public virtual double SellToTraderPriceModifier
			{
				get
				{
					return 1.0 - this.CurrentLoyalty.SellToTraderPriceCoef / 100.0;
				}
			}

			// Token: 0x060128C9 RID: 75977 RVA: 0x00688D98 File Offset: 0x00686F98
			public TraderInfo(MongoID id, TraderInfoDescriptor descriptor, ProfileInfo profileInfo)
			{
				this.Id = id;
				this.LoyaltyLevel = descriptor.LoyaltyLevel;
				this.SalesSum = descriptor.SalesSum;
				this.Standing = descriptor.Standing;
				this.NextResupply = descriptor.NextResupply;
				this.Unlocked = descriptor.Unlocked;
				this.Disabled = descriptor.Disabled;
				this._profileInfo = profileInfo;
				this.Settings = Singleton<GlobalConfiguration>.Instance.TradersSettings[this.Id];
				this.Unlocked |= this.Settings.UnlockedByDefault;
				this.NextResupply = this.Settings.NextResupply;
				profileInfo.OnLevelChanged += this.method_1;
				profileInfo.OnBanChanged += this.BanChangedHandler;
				this.BanChangedHandler(EBanType.Trading);
				this.UpdateLevel();
			}

			// Token: 0x060128CA RID: 75978 RVA: 0x00241D37 File Offset: 0x0023FF37
			public void SetSoldToTraderItem(string templateId, int count)
			{
				Action<string, int> onSoldToTrader = this.OnSoldToTrader;
				if (onSoldToTrader == null)
				{
					return;
				}
				onSoldToTrader(templateId, count);
			}

			// Token: 0x060128CB RID: 75979 RVA: 0x00241D4B File Offset: 0x0023FF4B
			public virtual double ApplyPriceModifier(double basePrice)
			{
				return Math.Floor(basePrice * this.SellToTraderPriceModifier);
			}

			// Token: 0x060128CC RID: 75980 RVA: 0x00241D5A File Offset: 0x0023FF5A
			public bool IsServiceAvailable(ETraderServiceType serviceType)
			{
				return this._availableServices.Contains(serviceType);
			}

			// Token: 0x060128CD RID: 75981 RVA: 0x00241D68 File Offset: 0x0023FF68
			public bool IsServiceAvailableForPurchase(ETraderServiceType serviceType)
			{
				return this._availableForPurchaseServices.Contains(serviceType);
			}

			// Token: 0x060128CE RID: 75982 RVA: 0x00241D76 File Offset: 0x0023FF76
			public bool IsServiceAlreadyPurchased(ETraderServiceType serviceType)
			{
				return this._alreadyPurchasedServices.Contains(serviceType);
			}

			// Token: 0x060128CF RID: 75983 RVA: 0x00688EA4 File Offset: 0x006870A4
			public void SetServiceAvailability(ETraderServiceType serviceType, bool availabilityState, bool wasPurchasedInRaid)
			{
				if (availabilityState)
				{
					this._availableForPurchaseServices.Add(serviceType);
				}
				else
				{
					this._availableForPurchaseServices.Remove(serviceType);
				}
				if (wasPurchasedInRaid)
				{
					this._alreadyPurchasedServices.Add(serviceType);
				}
				else
				{
					this._alreadyPurchasedServices.Remove(serviceType);
				}
				this._availableServices.Add(serviceType);
				Action onTraderServicesUpdated = this.OnTraderServicesUpdated;
				if (onTraderServicesUpdated == null)
				{
					return;
				}
				onTraderServicesUpdated();
			}

			// Token: 0x060128D0 RID: 75984 RVA: 0x00241D84 File Offset: 0x0023FF84
			public bool CanBuyItem(Item item)
			{
				return item.GetAllItems().Where<Item>(new Func<Item, bool>(Profile.TraderInfo.CG_Class1411.CG_Class1411.method_0)).All<Item>(new Func<Item, bool>(this.method_2));
			}

			// Token: 0x060128D1 RID: 75985 RVA: 0x00241DC1 File Offset: 0x0023FFC1
			public bool CanBuyItem(ItemTemplate itemTemplate)
			{
				return !this.Settings.DoesNotBuyItems.Contains(itemTemplate) && this.Settings.BuysItems.Contains(itemTemplate);
			}

			// Token: 0x060128D2 RID: 75986 RVA: 0x00241DE9 File Offset: 0x0023FFE9
			public bool CanTransferItem(ItemTemplate itemTemplate)
			{
				return !this.Settings.ProhibitedTransferableItems.Contains(itemTemplate) && this.Settings.TransferableItems.Contains(itemTemplate);
			}

			// Token: 0x060128D3 RID: 75987 RVA: 0x00688F0C File Offset: 0x0068710C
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
					flag = true;
					if (!flag2)
					{
						list.Add(item2);
					}
				}
				return true;
			}

			// Token: 0x060128D4 RID: 75988 RVA: 0x00688F8C File Offset: 0x0068718C
			public bool TryGetNextLoyalty(out GlobalConfiguration.TraderLoyaltyLevel nextLoyalty)
			{
				GlobalConfiguration.TraderSettings settings = this.Settings;
				GlobalConfiguration.TraderLoyaltyLevel? traderLoyaltyLevel = ((settings != null) ? settings.GetLoyaltyLevelSettings(this.LoyaltyLevel + 1) : null);
				nextLoyalty = traderLoyaltyLevel.GetValueOrDefault();
				return traderLoyaltyLevel != null;
			}

			// Token: 0x060128D5 RID: 75989 RVA: 0x00688FD0 File Offset: 0x006871D0
			public virtual void UpdateLevel()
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
				GlobalConfiguration.TraderLoyaltyLevel? loyaltyLevelSettings = this.Settings.GetLoyaltyLevelSettings(this.LoyaltyLevel);
				if (loyaltyLevelSettings == null)
				{
					throw new IndexOutOfRangeException(string.Format("Loyalty level {0} not found.", this.LoyaltyLevel));
				}
				this.CurrentLoyalty = loyaltyLevelSettings.Value;
				Action onLoyaltyChanged = this.OnLoyaltyChanged;
				if (onLoyaltyChanged == null)
				{
					return;
				}
				onLoyaltyChanged();
			}

			// Token: 0x060128D6 RID: 75990 RVA: 0x00689058 File Offset: 0x00687258
			public void BanChangedHandler(EBanType banType = EBanType.Trading)
			{
				if (banType != EBanType.Trading)
				{
					return;
				}
				bool flag = this._profileInfo.GetBan(EBanType.Trading) != null;
				if (this._banned == flag)
				{
					return;
				}
				this._banned = flag;
				Action onAvailabilityChanged = this.OnAvailabilityChanged;
				if (onAvailabilityChanged == null)
				{
					return;
				}
				onAvailabilityChanged();
			}

			// Token: 0x060128D7 RID: 75991 RVA: 0x00241E11 File Offset: 0x00240011
			public virtual void SetStanding(double value)
			{
				if (this.Standing.ApproxEquals(value))
				{
					return;
				}
				this.Standing = value;
				this.UpdateLevel();
				Action onStandingChanged = this.OnStandingChanged;
				if (onStandingChanged == null)
				{
					return;
				}
				onStandingChanged();
			}

			// Token: 0x060128D8 RID: 75992 RVA: 0x00241E3F File Offset: 0x0024003F
			public void SetSalesSum(long value)
			{
				if (this.SalesSum == value)
				{
					return;
				}
				this.SalesSum = value;
				this.UpdateLevel();
				Action onSalesSumChanged = this.OnSalesSumChanged;
				if (onSalesSumChanged == null)
				{
					return;
				}
				onSalesSumChanged();
			}

			// Token: 0x060128D9 RID: 75993 RVA: 0x00241E68 File Offset: 0x00240068
			public void SetUnlocked(bool unlocked)
			{
				unlocked |= this.Settings.UnlockedByDefault;
				if (this.Unlocked == unlocked)
				{
					return;
				}
				this.Unlocked = unlocked;
				Action onAvailabilityChanged = this.OnAvailabilityChanged;
				if (onAvailabilityChanged == null)
				{
					return;
				}
				onAvailabilityChanged();
			}

			// Token: 0x060128DA RID: 75994 RVA: 0x00241E9C File Offset: 0x0024009C
			public void SetDisabled(bool disabled)
			{
				if (this.Disabled == disabled)
				{
					return;
				}
				this.Disabled = disabled;
				Action onAvailabilityChanged = this.OnAvailabilityChanged;
				if (onAvailabilityChanged == null)
				{
					return;
				}
				onAvailabilityChanged();
			}

			// Token: 0x060128DB RID: 75995 RVA: 0x00241EBF File Offset: 0x002400BF
			public void SetResupplyTime(int resupplyTime)
			{
				if (this.NextResupply == resupplyTime)
				{
					return;
				}
				this.NextResupply = resupplyTime;
				Action onResupplyTimeChanged = this.OnResupplyTimeChanged;
				if (onResupplyTimeChanged == null)
				{
					return;
				}
				onResupplyTimeChanged();
			}

			// Token: 0x060128DD RID: 75997 RVA: 0x00241EE2 File Offset: 0x002400E2
			[CompilerGenerated]
			public void method_1(int _, int __)
			{
				this.UpdateLevel();
			}

			// Token: 0x060128DE RID: 75998 RVA: 0x00241EEA File Offset: 0x002400EA
			[CompilerGenerated]
			public bool method_2(Item subItem)
			{
				return this.CanBuyItem(subItem.Template);
			}

			// Token: 0x0400EFE9 RID: 61417
			public const string LIGHT_KEEPER_TRADER_ID = "638f541a29ffd1183d187f57";

			// Token: 0x0400EFEA RID: 61418
			public const string BTR_TRADER_ID = "656f0f98d80a697f855d34b1";

			// Token: 0x0400EFEB RID: 61419
			public const string RAGMAN_TRADER_ID = "5ac3b934156ae10c4430e83c";

			// Token: 0x0400EFEC RID: 61420
			public const string ARENA_MANAGER_TRADER_ID = "6617beeaa9cfa777ca915b7c";

			// Token: 0x0400EFED RID: 61421
			public const string FENCE_ID = "579dc571d53a0658a154fbec";

			// Token: 0x0400EFEE RID: 61422
			public const string PEACEKEEPER_ID = "5935c25fb3acc3127c3d8cd9";

			// Token: 0x0400EFEF RID: 61423
			public const string SKIER_ID = "58330581ace78e27b8b10cee";

			// Token: 0x0400EFF0 RID: 61424
			public const string PRAPOR_TRADER_ID = "54cb50c76803fa8b248b4571";

			// Token: 0x0400EFF1 RID: 61425
			public const string TERAPEVT_TRADER_ID = "54cb57776803fa99248b456e";

			// Token: 0x0400EFF2 RID: 61426
			public const string STORYTELLER_TRADER_ID = "6864e812f9fe664cb8b8e152";

			// Token: 0x0400EFF3 RID: 61427
			public const float LIGHTHOUSE_KEEPER_SERVICES_SCREW_UP_STANDING = 0.01f;

			// Token: 0x0400EFF4 RID: 61428
			public const float DEFAULT_MAX_STANDING_LEVEL = 6f;

			// Token: 0x0400EFF5 RID: 61429
			[NonSerialized]
			public const int DEFAULT_MAX_LOYALTY_LEVEL = 4;

			// Token: 0x0400EFF6 RID: 61430
			public static readonly IReadOnlyDictionary<MongoID, Profile.ETraderType> TraderIdToType = new Dictionary<MongoID, Profile.ETraderType>
			{
				{
					"5ac3b934156ae10c4430e83c",
					Profile.ETraderType.Ragman
				},
				{
					"6617beeaa9cfa777ca915b7c",
					Profile.ETraderType.ArenaManager
				},
				{
					"638f541a29ffd1183d187f57",
					Profile.ETraderType.Lightkeeper
				},
				{
					"656f0f98d80a697f855d34b1",
					Profile.ETraderType.Btr
				},
				{
					"54cb50c76803fa8b248b4571",
					Profile.ETraderType.Prapor
				},
				{
					"54cb57776803fa99248b456e",
					Profile.ETraderType.Terapevt
				},
				{
					"579dc571d53a0658a154fbec",
					Profile.ETraderType.Fence
				},
				{
					"5935c25fb3acc3127c3d8cd9",
					Profile.ETraderType.Peacekeeper
				},
				{
					"58330581ace78e27b8b10cee",
					Profile.ETraderType.Skier
				}
			};

			// Token: 0x0400EFF7 RID: 61431
			public static readonly IReadOnlyDictionary<Profile.ETraderType, MongoID> TraderTypeToId = Profile.TraderInfo.TraderIdToType.ToDictionary<KeyValuePair<MongoID, Profile.ETraderType>, Profile.ETraderType, MongoID>(new Func<KeyValuePair<MongoID, Profile.ETraderType>, Profile.ETraderType>(Profile.TraderInfo.CG_Class1411.CG_Class1411.method_1), new Func<KeyValuePair<MongoID, Profile.ETraderType>, MongoID>(Profile.TraderInfo.CG_Class1411.CG_Class1411.method_2), EnumHelper<Profile.ETraderType>.EqualityComparer);

			// Token: 0x0400F005 RID: 61445
			[NonSerialized]
			public ProfileInfo _profileInfo;

			// Token: 0x0400F006 RID: 61446
			[NonSerialized]
			public bool _banned;

			// Token: 0x0400F007 RID: 61447
			[NonSerialized]
			public HashSet<ETraderServiceType> _availableServices = new HashSet<ETraderServiceType>();

			// Token: 0x0400F008 RID: 61448
			[NonSerialized]
			public HashSet<ETraderServiceType> _availableForPurchaseServices = new HashSet<ETraderServiceType>();

			// Token: 0x0400F009 RID: 61449
			[NonSerialized]
			public HashSet<ETraderServiceType> _alreadyPurchasedServices = new HashSet<ETraderServiceType>();

			// Token: 0x0400F00A RID: 61450
			public readonly string Id;

			// Token: 0x02003A09 RID: 14857
			[CompilerGenerated]
			[Serializable]
			public class CG_Class1411
			{
				// Token: 0x06015F9A RID: 90010 RVA: 0x0026856F File Offset: 0x0026676F
				public bool method_0(Item subItem)
				{
					return !(subItem is Stash);
				}

				// Token: 0x06015F9B RID: 90011 RVA: 0x0026857D File Offset: 0x0026677D
				public Profile.ETraderType method_1(KeyValuePair<MongoID, Profile.ETraderType> kvp)
				{
					return kvp.Value;
				}

				// Token: 0x06015F9C RID: 90012 RVA: 0x00268586 File Offset: 0x00266786
				public MongoID method_2(KeyValuePair<MongoID, Profile.ETraderType> kvp)
				{
					return kvp.Key;
				}

				// Token: 0x04012A32 RID: 76338
				public static readonly Profile.TraderInfo.CG_Class1411 CG_Class1411 = new Profile.TraderInfo.CG_Class1411();

				// Token: 0x04012A33 RID: 76339
				public static Func<Item, bool> func_0;
			}
		}

		// Token: 0x02002A0D RID: 10765
		public class FenceTraderInfo : Profile.TraderInfo
		{
			// Token: 0x17002FF4 RID: 12276
			// (get) Token: 0x060128DF RID: 75999 RVA: 0x00241EF8 File Offset: 0x002400F8
			// (set) Token: 0x060128E0 RID: 76000 RVA: 0x00241F00 File Offset: 0x00240100
			public FenceLoyaltyLevel FenceLoyalty { get; set; }

			// Token: 0x17002FF5 RID: 12277
			// (get) Token: 0x060128E1 RID: 76001 RVA: 0x00241F09 File Offset: 0x00240109
			public int AvailableExitsCount
			{
				get
				{
					return this.FenceLoyalty.AvailableExits;
				}
			}

			// Token: 0x17002FF6 RID: 12278
			// (get) Token: 0x060128E2 RID: 76002 RVA: 0x00241F16 File Offset: 0x00240116
			public double FenceLoyaltyPriceModifier
			{
				get
				{
					return (double)this.FenceLoyalty.PriceModifier;
				}
			}

			// Token: 0x060128E3 RID: 76003 RVA: 0x00241F24 File Offset: 0x00240124
			public override double ApplyPriceModifier(double basePrice)
			{
				basePrice = Math.Floor(basePrice * Math.Round(this.SellToTraderPriceModifier, 3));
				return Math.Floor(basePrice / Math.Round(this.FenceLoyaltyPriceModifier, 3));
			}

			// Token: 0x060128E4 RID: 76004 RVA: 0x00241F50 File Offset: 0x00240150
			public FenceTraderInfo(MongoID id, TraderInfoDescriptor descriptor, Profile profile)
				: base(id, descriptor, profile.Info)
			{
				this._sessionCounters = profile.EftStats.SessionCounters;
				this._charismaFenceDiscount = profile.Skills.CharismaEliteFenceRepPenaltyReduction;
			}

			// Token: 0x060128E5 RID: 76005 RVA: 0x00241F87 File Offset: 0x00240187
			public override void UpdateLevel()
			{
				this.FenceLoyalty = Singleton<GlobalConfiguration>.Instance.FenceSettings.GetSettings(base.Standing);
				base.UpdateLevel();
			}

			// Token: 0x060128E6 RID: 76006 RVA: 0x00241FAA File Offset: 0x002401AA
			public int NewExfiltrationPrice(int price)
			{
				return (int)(this.FenceLoyalty.ExfiltrationPriceModifier * (float)price);
			}

			// Token: 0x060128E7 RID: 76007 RVA: 0x00689184 File Offset: 0x00687384
			public void AddStanding(double dif, EFenceStandingSource standingSource, bool charismaFenceDiscount = true)
			{
				bool flag;
				if (standingSource != EFenceStandingSource.ScavKill)
				{
					if (standingSource != EFenceStandingSource.BossKill)
					{
						flag = false;
						goto IL_0013;
					}
				}
				flag = dif.Negative();
				IL_0013:
				if (flag && charismaFenceDiscount)
				{
					dif *= (double)(1f - this._charismaFenceDiscount);
					dif = Math.Floor(dif * 100.0) / 100.0;
				}
				if (standingSource == EFenceStandingSource.PmcBotKill)
				{
					dif *= (double)Singleton<GlobalConfiguration>.Instance.FenceSettings.PmcBotKillStandingMultiplier;
				}
				base.SetStanding(base.Standing + dif);
				this._sessionCounters.AddDouble(dif, new object[]
				{
					CounterTag.FenceStanding,
					standingSource
				});
			}

			// Token: 0x060128E8 RID: 76008 RVA: 0x00241FBB File Offset: 0x002401BB
			public override void SetStanding(double value)
			{
				base.SetStanding(value);
			}

			// Token: 0x0400F00E RID: 61454
			[NonSerialized]
			public CountersCollection _sessionCounters;

			// Token: 0x0400F00F RID: 61455
			[NonSerialized]
			public float _charismaFenceDiscount;
		}

		// Token: 0x02002A0E RID: 10766
		[GenerateBinarySerialization]
		public class UnlockedInfo
		{
			// Token: 0x0400F010 RID: 61456
			[JsonProperty("unlockedProductionRecipe")]
			public List<MongoID> unlockedSchemeList = new List<MongoID>();
		}

		// Token: 0x02002A0F RID: 10767
		[GenerateBinarySerialization]
		public class MoneyTransferLimitData
		{
			// Token: 0x0400F011 RID: 61457
			[JsonProperty("nextResetTime")]
			public int nextResetTime;

			// Token: 0x0400F012 RID: 61458
			[JsonProperty("remainingLimit")]
			public int remainingLimit;

			// Token: 0x0400F013 RID: 61459
			[JsonProperty("totalLimit")]
			public int totalLimit;

			// Token: 0x0400F014 RID: 61460
			[JsonProperty("resetInterval")]
			public int resetInterval;
		}

		// Token: 0x02002A10 RID: 10768
		[CompilerGenerated]
		[Serializable]
		public class CG_Ctor1
		{
			// Token: 0x060128ED RID: 76013 RVA: 0x00241FF3 File Offset: 0x002401F3
			public PrestigeStatusData method_0(KeyValuePair<MongoID, int> data)
			{
				return new PrestigeStatusData(data.Key, data.Value);
			}

			// Token: 0x060128EE RID: 76014 RVA: 0x00242008 File Offset: 0x00240208
			public MongoID method_1(KeyValuePair<MongoID, TaskConditionCounterDescriptor> counter)
			{
				return counter.Key;
			}

			// Token: 0x060128EF RID: 76015 RVA: 0x00242011 File Offset: 0x00240211
			public TaskConditionCounter method_2(KeyValuePair<MongoID, TaskConditionCounterDescriptor> counter)
			{
				return new TaskConditionCounter(counter.Value);
			}

			// Token: 0x060128F0 RID: 76016 RVA: 0x0024201F File Offset: 0x0024021F
			public Bonus method_3(BonusDescriptor bonus)
			{
				return bonus.ToBonus();
			}

			// Token: 0x060128F1 RID: 76017 RVA: 0x00242027 File Offset: 0x00240227
			public ItemTemplate method_4(Item x)
			{
				return x.Template;
			}

			// Token: 0x0400F015 RID: 61461
			public static readonly Profile.CG_Ctor1 CG_Ctor1 = new Profile.CG_Ctor1();

			// Token: 0x0400F016 RID: 61462
			public static Func<KeyValuePair<MongoID, int>, PrestigeStatusData> func_0;

			// Token: 0x0400F017 RID: 61463
			public static Func<KeyValuePair<MongoID, TaskConditionCounterDescriptor>, MongoID> func_1;

			// Token: 0x0400F018 RID: 61464
			public static Func<KeyValuePair<MongoID, TaskConditionCounterDescriptor>, TaskConditionCounter> func_2;

			// Token: 0x0400F019 RID: 61465
			public static Func<BonusDescriptor, Bonus> func_3;

			// Token: 0x0400F01A RID: 61466
			public static Func<Item, ItemTemplate> func_4;
		}

		// Token: 0x02002A11 RID: 10769
		[CompilerGenerated]
		public class CG_Ctor
		{
			// Token: 0x060128F3 RID: 76019 RVA: 0x00242037 File Offset: 0x00240237
			public void method_0()
			{
				Action<Profile.TraderInfo> onTraderLoyaltyChanged = this.profile_0.OnTraderLoyaltyChanged;
				if (onTraderLoyaltyChanged == null)
				{
					return;
				}
				onTraderLoyaltyChanged(this.traderInfo);
			}

			// Token: 0x060128F4 RID: 76020 RVA: 0x00242054 File Offset: 0x00240254
			public void method_1()
			{
				Action<Profile.TraderInfo> onTraderStandingChanged = this.profile_0.OnTraderStandingChanged;
				if (onTraderStandingChanged == null)
				{
					return;
				}
				onTraderStandingChanged(this.traderInfo);
			}

			// Token: 0x0400F01B RID: 61467
			public Profile.TraderInfo traderInfo;

			// Token: 0x0400F01C RID: 61468
			public Profile profile_0;
		}
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using ComponentAce.Compression.Libs.zlib;
using Diz.LanguageExtensions;
using Diz.Utils;
using EFT.AssetsManager;
using EFT.Ballistics;
using EFT.Game.Spawning;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.MovingPlatforms;
using EFT.NextObservedPlayer;
using EFT.Quests;
using JetBrains.Annotations;
using Systems.Effects;
using UnityEngine;

namespace EFT
{
	// Token: 0x02000FDB RID: 4059
	[GAttribute8(-2000)]
	public class GameWorld : MonoBehaviour, IDisposable, IEnumerable, IEnumerable<IPlayer>, GInterface82, IPlayersCollection
	{
		// Token: 0x0600641D RID: 25629 RVA: 0x001DC5D4 File Offset: 0x001DA7D4
		public static TGameWorld Create<TGameWorld>(GameObject gameObject, PoolManager objectsFactory, EUpdateQueue updateQueue, string currentProfileId) where TGameWorld : GameWorld
		{
			TGameWorld tgameWorld = gameObject.AddComponent<TGameWorld>();
			tgameWorld.ObjectsFactory = objectsFactory;
			tgameWorld.eupdateQueue_0 = updateQueue;
			tgameWorld.SpeakerManager = gameObject.AddComponent<SpeakerManager>();
			tgameWorld.ExfiltrationController = new ExfiltrationControllerClass();
			tgameWorld.BufferZoneController = new GClass2747();
			tgameWorld.CurrentProfileId = currentProfileId;
			tgameWorld.UnityTickListener = GameWorldUnityTickListener.Create(gameObject, tgameWorld);
			return tgameWorld;
		}

		// Token: 0x140000F7 RID: 247
		// (add) Token: 0x0600641E RID: 25630 RVA: 0x001DC658 File Offset: 0x001DA858
		// (remove) Token: 0x0600641F RID: 25631 RVA: 0x001DC68C File Offset: 0x001DA88C
		public static event Action OnDispose
		{
			[CompilerGenerated]
			add
			{
				Action action = GameWorld.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action action3 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref GameWorld.action_0, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = GameWorld.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action action3 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref GameWorld.action_0, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x06006420 RID: 25632 RVA: 0x001DC6BF File Offset: 0x001DA8BF
		// (set) Token: 0x06006421 RID: 25633 RVA: 0x001DC6C7 File Offset: 0x001DA8C7
		public ExfiltrationControllerClass ExfiltrationController { get; set; }

		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x06006422 RID: 25634 RVA: 0x001DC6D0 File Offset: 0x001DA8D0
		// (set) Token: 0x06006423 RID: 25635 RVA: 0x001DC6D8 File Offset: 0x001DA8D8
		public GClass2747 BufferZoneController { get; set; }

		// Token: 0x17000D1D RID: 3357
		// (get) Token: 0x06006424 RID: 25636 RVA: 0x001DC6E1 File Offset: 0x001DA8E1
		// (set) Token: 0x06006425 RID: 25637 RVA: 0x001DC6E9 File Offset: 0x001DA8E9
		public string LocationId { get; set; }

		// Token: 0x140000F8 RID: 248
		// (add) Token: 0x06006426 RID: 25638 RVA: 0x001DC6F4 File Offset: 0x001DA8F4
		// (remove) Token: 0x06006427 RID: 25639 RVA: 0x001DC72C File Offset: 0x001DA92C
		public event Action AfterGameStarted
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

		// Token: 0x140000F9 RID: 249
		// (add) Token: 0x06006428 RID: 25640 RVA: 0x001DC764 File Offset: 0x001DA964
		// (remove) Token: 0x06006429 RID: 25641 RVA: 0x001DC79C File Offset: 0x001DA99C
		public event Action<IPlayer> OnPersonAdd
		{
			[CompilerGenerated]
			add
			{
				Action<IPlayer> action = this.action_2;
				Action<IPlayer> action2;
				do
				{
					action2 = action;
					Action<IPlayer> action3 = (Action<IPlayer>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<IPlayer>>(ref this.action_2, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<IPlayer> action = this.action_2;
				Action<IPlayer> action2;
				do
				{
					action2 = action;
					Action<IPlayer> action3 = (Action<IPlayer>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<IPlayer>>(ref this.action_2, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x0600642A RID: 25642 RVA: 0x001DC7D4 File Offset: 0x001DA9D4
		public float DeltaTime
		{
			get
			{
				float num = this.gclass650_0.DeltaTime;
				if (num > 1f)
				{
					num = 1f;
				}
				return num;
			}
		}

		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x0600642B RID: 25643 RVA: 0x001DC7FC File Offset: 0x001DA9FC
		// (set) Token: 0x0600642C RID: 25644 RVA: 0x001DC804 File Offset: 0x001DAA04
		public GInterface305 ClientBallisticCalculator { get; private set; }

		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x0600642D RID: 25645 RVA: 0x001DC80D File Offset: 0x001DAA0D
		// (set) Token: 0x0600642E RID: 25646 RVA: 0x001DC815 File Offset: 0x001DAA15
		public GInterface305 SharedBallisticsCalculator
		{
			get
			{
				return this._sharedBallisticsCalculator;
			}
			private set
			{
				this._sharedBallisticsCalculator = value as BallisticsCalculator;
			}
		}

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x0600642F RID: 25647 RVA: 0x001DC823 File Offset: 0x001DAA23
		public IEnumerable<Player> AllPlayersEverExisted
		{
			get
			{
				return this.dictionary_0.Values;
			}
		}

		// Token: 0x06006430 RID: 25648 RVA: 0x001DC830 File Offset: 0x001DAA30
		public Player GetEverExistedPlayerByID(string profileID)
		{
			Player player;
			if (this.dictionary_0.TryGetValue(profileID, out player))
			{
				return player;
			}
			return null;
		}

		// Token: 0x06006431 RID: 25649 RVA: 0x001DC850 File Offset: 0x001DAA50
		public ObservedPlayerView GetObservedPlayerByProfileID(string profileID)
		{
			ObservedPlayerView observedPlayerView;
			if (this.allObservedPlayersByID.TryGetValue(profileID, out observedPlayerView))
			{
				return observedPlayerView;
			}
			return null;
		}

		// Token: 0x06006432 RID: 25650 RVA: 0x001DC870 File Offset: 0x001DAA70
		public GInterface80 GetEverExistedBridgeByProfileID(string profileID)
		{
			if (profileID == null)
			{
				return null;
			}
			GInterface80 ginterface;
			if (this.dictionary_3.TryGetValue(profileID, out ginterface))
			{
				return ginterface;
			}
			return null;
		}

		// Token: 0x06006433 RID: 25651 RVA: 0x001DC898 File Offset: 0x001DAA98
		public GInterface80 GetAlivePlayerBridgeByProfileID(string profileID)
		{
			if (profileID == null)
			{
				return null;
			}
			GInterface80 ginterface;
			if (this.dictionary_1.TryGetValue(profileID, out ginterface))
			{
				return ginterface;
			}
			return null;
		}

		// Token: 0x06006434 RID: 25652 RVA: 0x001DC8C0 File Offset: 0x001DAAC0
		public GInterface80 GetAlivePlayerBridgeByCollider(Collider col)
		{
			GInterface80 ginterface;
			if (this.dictionary_2.TryGetValue(col, out ginterface))
			{
				return ginterface;
			}
			return null;
		}

		// Token: 0x06006435 RID: 25653 RVA: 0x001DC8E0 File Offset: 0x001DAAE0
		public Player GetAlivePlayerByProfileID(string profileID)
		{
			Player player;
			if (this.allAlivePlayersByID.TryGetValue(profileID, out player))
			{
				return player;
			}
			return null;
		}

		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x06006436 RID: 25654 RVA: 0x001DC900 File Offset: 0x001DAB00
		// (set) Token: 0x06006437 RID: 25655 RVA: 0x001DC92A File Offset: 0x001DAB2A
		public MovingPlatform[] Platforms
		{
			get
			{
				MovingPlatform[] array;
				if ((array = this.movingPlatform_0) == null)
				{
					array = (this.movingPlatform_0 = LocationScene.GetAllObjectsAndWhenISayAllIActuallyMeanIt<MovingPlatform>().ToArray<MovingPlatform>());
				}
				return array;
			}
			set
			{
				this.movingPlatform_0 = value;
			}
		}

		// Token: 0x06006438 RID: 25656 RVA: 0x001DC933 File Offset: 0x001DAB33
		public IEnumerator<IPlayer> GetEnumerator()
		{
			return this.RegisteredPlayers.Where<IPlayer>(new Func<IPlayer, bool>(GameWorld.Class814.class814_0.method_0)).GetEnumerator();
		}

		// Token: 0x06006439 RID: 25657 RVA: 0x001DC964 File Offset: 0x001DAB64
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x0600643A RID: 25658 RVA: 0x001DC96C File Offset: 0x001DAB6C
		protected Dictionary<Collider, IPlayer> PlayersColliders { get; } = new Dictionary<Collider, IPlayer>(40);

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x0600643B RID: 25659 RVA: 0x001DC974 File Offset: 0x001DAB74
		public EUpdateQueue UpdateQueue
		{
			get
			{
				return this.eupdateQueue_0;
			}
		}

		// Token: 0x140000FA RID: 250
		// (add) Token: 0x0600643C RID: 25660 RVA: 0x001DC97C File Offset: 0x001DAB7C
		// (remove) Token: 0x0600643D RID: 25661 RVA: 0x001DC9B4 File Offset: 0x001DABB4
		public event Action<GInterface7> OnLootItemDestroyed
		{
			[CompilerGenerated]
			add
			{
				Action<GInterface7> action = this.action_3;
				Action<GInterface7> action2;
				do
				{
					action2 = action;
					Action<GInterface7> action3 = (Action<GInterface7>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<GInterface7>>(ref this.action_3, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<GInterface7> action = this.action_3;
				Action<GInterface7> action2;
				do
				{
					action2 = action;
					Action<GInterface7> action3 = (Action<GInterface7>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<GInterface7>>(ref this.action_3, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x0600643E RID: 25662 RVA: 0x001DC9E9 File Offset: 0x001DABE9
		public GClass597 GrenadeFactory
		{
			get
			{
				return this.gclass597_0;
			}
		}

		// Token: 0x0600643F RID: 25663 RVA: 0x001DC9F4 File Offset: 0x001DABF4
		[CanBeNull]
		public MovingPlatform GetPlatformAtPosition(Vector3 position)
		{
			foreach (MovingPlatform movingPlatform in Singleton<GameWorld>.Instance.Platforms)
			{
				if (movingPlatform.Area != null && movingPlatform.Area.ContainsPointConsiderCenter(position))
				{
					return movingPlatform;
				}
			}
			return null;
		}

		// Token: 0x06006440 RID: 25664 RVA: 0x001DCA40 File Offset: 0x001DAC40
		public void BoardIfOnPlatform(MovingPlatform.GInterface298 transportee, Vector3 position)
		{
			MovingPlatform platformAtPosition = this.GetPlatformAtPosition(position);
			if (platformAtPosition)
			{
				transportee.Board(platformAtPosition);
			}
		}

		// Token: 0x06006441 RID: 25665 RVA: 0x001DCA64 File Offset: 0x001DAC64
		public AmmoPoolObject SpawnShellInTheWorld(ref AmmoPoolObject shell)
		{
			AmmoPoolObject ammoPoolObject = shell;
			shell = null;
			this.list_0.Add(ammoPoolObject);
			return ammoPoolObject;
		}

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06006442 RID: 25666 RVA: 0x001DCA84 File Offset: 0x001DAC84
		public bool WorldSpawned
		{
			get
			{
				return this.world_1.WorldSpawned;
			}
		}

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06006443 RID: 25667 RVA: 0x001DCA94 File Offset: 0x001DAC94
		private World World_0
		{
			get
			{
				World world;
				if ((world = this.world_1) == null)
				{
					world = (this.world_1 = base.GetComponent<World>());
				}
				return world;
			}
		}

		// Token: 0x06006444 RID: 25668 RVA: 0x001DCABA File Offset: 0x001DACBA
		GInterface305 GInterface82.CreateBallisticCalculator(int seed)
		{
			return this.SharedBallisticsCalculator;
		}

		// Token: 0x06006445 RID: 25669 RVA: 0x00014C31 File Offset: 0x00012E31
		public void RemoveBallisticCalculator(Item weapon)
		{
		}

		// Token: 0x06006446 RID: 25670 RVA: 0x001DCAC2 File Offset: 0x001DACC2
		public GInterface305 CreateClientBallisticsCalculator()
		{
			if (this.ClientBallisticCalculator == null)
			{
				this.ClientBallisticCalculator = BallisticsCalculator.Create(base.gameObject, 0, new GDelegate42(this.ShotDelegate), true);
			}
			return this.ClientBallisticCalculator;
		}

		// Token: 0x06006447 RID: 25671 RVA: 0x00014C31 File Offset: 0x00012E31
		public void RemoveClientBallisticsCalculator()
		{
		}

		// Token: 0x06006448 RID: 25672 RVA: 0x001DCAF4 File Offset: 0x001DACF4
		public void RegisterGrenade(Throwable grenade)
		{
			try
			{
				this.Grenades.Add(grenade.Id, grenade);
				grenade.DestroyEvent += this.method_1;
			}
			catch (Exception)
			{
				Debug.LogError(string.Format("There is a problem to add the grenade: grenade.Id:{0}", grenade.Id));
				Throwable throwable;
				if (this.Grenades.TryGetByKey(grenade.Id, out throwable))
				{
					Debug.LogError(string.Format("Registered: throwable.Id:{0} ", throwable.Id));
				}
			}
		}

		// Token: 0x06006449 RID: 25673 RVA: 0x001DCB84 File Offset: 0x001DAD84
		private void method_0(Throwable grenade)
		{
			grenade.DestroyEvent -= this.method_1;
			this.method_2(grenade);
			this.Grenades.Remove(grenade.Id);
		}

		// Token: 0x0600644A RID: 25674 RVA: 0x001DCBB1 File Offset: 0x001DADB1
		private void method_1(Throwable grenade)
		{
			this.method_0(grenade);
		}

		// Token: 0x0600644B RID: 25675 RVA: 0x001DCBBC File Offset: 0x001DADBC
		private void method_2(Throwable grenade)
		{
			if (grenade.HasNetData)
			{
				GStruct123 netPacket = grenade.GetNetPacket();
				this.GrenadesCriticalStates.Add(netPacket);
			}
		}

		// Token: 0x0600644C RID: 25676 RVA: 0x001DCBE4 File Offset: 0x001DADE4
		protected virtual void Awake()
		{
			Grenade.GrenadeRandoms = new GClass2776(128, 1337);
			this.gclass597_0 = this.CreateGrenadeFactory();
			foreach (WorldInteractiveObject worldInteractiveObject in LocationScene.GetAllObjects<WorldInteractiveObject>(false))
			{
				worldInteractiveObject.OnDoorStateChanged += this.method_16;
			}
		}

		// Token: 0x0600644D RID: 25677 RVA: 0x001DCC5C File Offset: 0x001DAE5C
		protected virtual GClass597 CreateGrenadeFactory()
		{
			return new GClass597();
		}

		// Token: 0x0600644E RID: 25678 RVA: 0x001DCC63 File Offset: 0x001DAE63
		internal virtual void vmethod_0(World world)
		{
			this.world_0 = world;
			this.ExfiltrationController.StatusChanged += this.world_0.OnExfiltrationPointUpdate;
		}

		// Token: 0x0600644F RID: 25679 RVA: 0x001DCC88 File Offset: 0x001DAE88
		public void RegisterInteractiveObject(Turnable t)
		{
			if (!this.Turnables.ContainsKey(t.NetId))
			{
				this.Turnables.Add(t.NetId, t);
				return;
			}
			Debug.LogError(string.Format("Already registered object - Turnable.NetId:{0}", t.NetId));
		}

		// Token: 0x06006450 RID: 25680 RVA: 0x001DCCD5 File Offset: 0x001DAED5
		public void ChangeLampState(Turnable turnable, Turnable.EState state)
		{
			turnable.Switch(state);
		}

		// Token: 0x06006451 RID: 25681 RVA: 0x001DCCE0 File Offset: 0x001DAEE0
		public void RegisterWindow(WindowBreaker window)
		{
			WindowBreaker windowBreaker;
			if (!this.Windows.TryGetByKey(window.NetId, out windowBreaker))
			{
				this.Windows.Add(window.NetId, window);
				return;
			}
			Debug.LogError(string.Concat(new string[]
			{
				"Already registered WindowBreaker's Id:",
				window.Id,
				" Scene:",
				windowBreaker.gameObject.scene.name,
				" Path:",
				windowBreaker.transform.GetFullPath(false)
			}), window);
		}

		// Token: 0x06006452 RID: 25682 RVA: 0x00009D5A File Offset: 0x00007F5A
		public virtual bool IsLocalGame()
		{
			return false;
		}

		// Token: 0x06006453 RID: 25683 RVA: 0x00014C31 File Offset: 0x00012E31
		public virtual void InitAirdrop(bool takeNearbyPoint = false, Vector3 position = default(Vector3))
		{
		}

		// Token: 0x06006454 RID: 25684 RVA: 0x001DCD6C File Offset: 0x001DAF6C
		public void RegisterWorldInteractionObject(WorldInteractiveObject worldInteractiveObject)
		{
			this.World_0.RegisterWorldInteractionObject(worldInteractiveObject);
		}

		// Token: 0x06006455 RID: 25685 RVA: 0x001DCD7C File Offset: 0x001DAF7C
		public virtual async Task InitLevel(ItemFactory itemFactory, GClass1666 config, bool loadBundlesAndCreatePools = true, List<ResourceKey> resources = null, IProgress<GStruct113> progress = null, CancellationToken ct = default(CancellationToken))
		{
			GClass477.LogMemoryConsumption("InitLevel {");
			GClass2784.FillPool();
			if (base.transform.parent == null)
			{
				global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			}
			await this.PreloadAdditionalData();
			await EFTHardSettings.Load();
			GClass1952.Int();
			using (GClass21.StartWithToken("InitializeEffects"))
			{
				await this.method_3();
			}
			GClass21.GStruct3 gstruct = default(GClass21.GStruct3);
			this.bool_0 = loadBundlesAndCreatePools;
			if (this.bool_0)
			{
				using (GClass21.StartWithToken("RegisterLoadBundlesAndCreatePools"))
				{
					if (resources == null)
					{
						resources = new List<ResourceKey>();
					}
					resources.AddRange(GClass1279.BUNDLES_TO_PRELOAD.Select<string, ResourceKey>(new Func<string, ResourceKey>(GameWorld.Class814.class814_0.method_1)));
					await this.ObjectsFactory.RegisterLoadBundlesAndCreatePools(PoolManager.PoolsCategory.Raid, base.transform, config, this.IsLocalGame() ? PoolManager.AssemblyType.Local : PoolManager.AssemblyType.Online, resources.ToArray(), JobPriority.General, progress, ct);
				}
				gstruct = default(GClass21.GStruct3);
			}
			this.SharedBallisticsCalculator = BallisticsCalculator.Create(base.gameObject, 0, new GDelegate42(this.ShotDelegate), true);
			this.ballisticCollider_0 = this.SharedBallisticsCalculator.DefaultHitBody;
			this.ballisticCollider_0.transform.SetParent(base.transform, true);
			Singleton<BetterAudio>.Instance.LoadSoundBundles();
			GClass477.LogMemoryConsumption("InitLevel }");
			try
			{
				BallisticCalculatorPrewarmer ballisticCalculatorPrewarmer = base.gameObject.AddComponent<BallisticCalculatorPrewarmer>();
				GClass2784 gclass = ballisticCalculatorPrewarmer.SimulateShot();
				this.ShotDelegate(gclass);
				global::UnityEngine.Object.Destroy(ballisticCalculatorPrewarmer);
				GClass2784.Release(gclass);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Failed prewarm shot delegate because " + ex);
			}
			this.MineManager = new GClass533();
			this.gclass2514_0 = Singleton<ItemFactory>.Instance.CreateFakeStash("shared temp stash");
			this.gclass2318_0 = new GClass2318("shared temp grid", 100, 100, true, true, Array.Empty<ItemFilter>(), this.gclass2514_0);
			this.gclass2514_0.Grids[0] = this.gclass2318_0;
			this.gclass2569_0 = new TraderControllerClass(this.gclass2514_0, "shared temp controller", string.Empty, true, EOwnerType.Profile, null, null);
			this.ItemOwners.Add(this.gclass2569_0, default(GameWorld.GStruct112));
		}

		// Token: 0x06006456 RID: 25686 RVA: 0x001DCDEC File Offset: 0x001DAFEC
		private async Task method_3()
		{
			this.gclass3114_0 = Singleton<IEasyAssets>.Instance.Retain(new string[] { "assets/systems/effects/particlesystems/effects.bundle" }, null, default(CancellationToken));
			await GClass1339.LoadBundles(this.gclass3114_0);
			GameObject gameObject = Singleton<IEasyAssets>.Instance.InstantiateAsset<GameObject>("assets/systems/effects/particlesystems/effects.bundle");
			gameObject.transform.SetParent(base.transform, true);
			gameObject.transform.position = Vector3.zero;
			gameObject.transform.rotation = Quaternion.identity;
			if (Singleton<Effects>.Instantiated)
			{
				if (Singleton<Effects>.Instance.gameObject != null)
				{
					global::UnityEngine.Object.DestroyImmediate(Singleton<Effects>.Instance.gameObject);
				}
				Singleton<Effects>.Release(Singleton<Effects>.Instance);
			}
			Singleton<Effects>.Create(gameObject.GetComponent<Effects>());
			Singleton<Effects>.Instance.CacheEffects();
		}

		// Token: 0x06006457 RID: 25687 RVA: 0x001DCE31 File Offset: 0x001DB031
		public bool IsTempItem(Item item)
		{
			return item.CurrentAddress != null && item.CurrentAddress.GetOwner() == this.gclass2569_0;
		}

		// Token: 0x06006458 RID: 25688 RVA: 0x001DCE50 File Offset: 0x001DB050
		public GStruct376<Item> CreateTempItem(GClass1389 descriptor)
		{
			Item item = GClass1413.DeserializeItem(Singleton<ItemFactory>.Instance, new Dictionary<string, Item>(), descriptor);
			GClass2580 gclass = this.gclass2318_0.FindLocationForItem(item);
			if (gclass == null)
			{
				return new GClass3020(item);
			}
			GStruct376<int> gstruct = gclass.AddWithoutRestrictions(item, Array.Empty<string>());
			if (gstruct.Failed)
			{
				return gstruct.Error;
			}
			return item;
		}

		// Token: 0x06006459 RID: 25689 RVA: 0x001DCEB3 File Offset: 0x001DB0B3
		public GStruct374 RemoveTempItem(Item item)
		{
			return GClass2585.Remove(item, this.gclass2569_0, false, true);
		}

		// Token: 0x0600645A RID: 25690 RVA: 0x001DCEC8 File Offset: 0x001DB0C8
		public void RegisterLoot<T>(T loot) where T : InteractableObject
		{
			this.LootList.Add(loot);
			LootItem lootItem;
			if ((lootItem = loot as LootItem) != null)
			{
				this.ItemOwners.Add(lootItem.ItemOwner, new GameWorld.GStruct112
				{
					Transform = loot.TrackableTransform,
					DoNotPerformPickUpValidation = !lootItem.PerformPickUpValidation,
					ItemOwner = lootItem.ItemOwner
				});
				int netId = lootItem.GetNetId();
				try
				{
					this.LootItems.Add(netId, lootItem);
				}
				catch (Exception)
				{
					Debug.LogError(string.Format("there is a problem to add the loot item: lootItem.ItemId:{0} lootItem.Item.Id:{1} netId:{2} owner:{3} lootItem:{4}", new object[]
					{
						lootItem.ItemId,
						lootItem.Item.Id,
						netId,
						lootItem.ItemOwner,
						lootItem
					}));
					LootItem lootItem2;
					if (this.LootItems.TryGetByKey(netId, out lootItem2))
					{
						Debug.LogError(string.Format("registered: exists.ItemId:{0} exists.Item.Id{1} netId:{2} owner:{3} exists:{4}", new object[]
						{
							lootItem2.ItemId,
							lootItem2.Item.Id,
							lootItem2.GetNetId(),
							lootItem2.ItemOwner,
							lootItem2
						}));
					}
				}
			}
			LootableContainer lootableContainer;
			if ((lootableContainer = loot as LootableContainer) != null)
			{
				this.ItemOwners.Add(lootableContainer.ItemOwner, new GameWorld.GStruct112
				{
					Transform = lootableContainer.TrackableTransform
				});
			}
		}

		// Token: 0x0600645B RID: 25691 RVA: 0x001DD044 File Offset: 0x001DB244
		public void DestroyAllLoot()
		{
			foreach (LootItem lootItem in this.LootList.OfType<LootItem>().ToArray<LootItem>())
			{
				this.DestroyLoot(lootItem);
			}
		}

		// Token: 0x0600645C RID: 25692 RVA: 0x001DD07C File Offset: 0x001DB27C
		public void DestroyLoot(string id)
		{
			GameWorld.Class815 @class = new GameWorld.Class815();
			@class.id = id;
			LootItem lootItem = this.LootList.OfType<LootItem>().FirstOrDefault<LootItem>(new Func<LootItem, bool>(@class.method_0));
			if (lootItem != null)
			{
				this.DestroyLoot(lootItem);
				return;
			}
			Debug.LogError("Loot item with id (" + @class.id + ") has not been found in a loot list.");
		}

		// Token: 0x0600645D RID: 25693 RVA: 0x001DD0E0 File Offset: 0x001DB2E0
		public void DestroyLoot(GInterface7 loot)
		{
			if (this.action_3 != null)
			{
				this.action_3(loot);
			}
			this.LootList.Remove(loot);
			LootItem lootItem = loot as LootItem;
			if (lootItem != null)
			{
				this.ItemOwners.Remove(lootItem.ItemOwner);
				this.LootItems.Remove(lootItem.GetNetId());
				GClass520.GDelegate11 onTakeItem = this.OnTakeItem;
				if (onTakeItem != null)
				{
					onTakeItem(lootItem);
				}
			}
			if (loot is LootableContainer && ((LootableContainer)loot).ItemOwner != null)
			{
				this.ItemOwners.Remove(((LootableContainer)loot).ItemOwner);
			}
			foreach (IPlayer player in this.RegisteredPlayers)
			{
				Player alivePlayerByProfileID = this.GetAlivePlayerByProfileID(player.ProfileId);
				if (!(alivePlayerByProfileID == null))
				{
					alivePlayerByProfileID.ResetInteractionRaycast(loot);
				}
			}
			loot.Kill();
		}

		// Token: 0x0600645E RID: 25694 RVA: 0x001DD1E4 File Offset: 0x001DB3E4
		internal GClass1114 method_4(GClass1114 lootItems)
		{
			GClass1114 gclass = new GClass1114();
			foreach (LootItemPositionClass lootItemPositionClass in lootItems)
			{
				if (lootItemPositionClass.Item.QuestItem)
				{
					this.list_1.Add(lootItemPositionClass);
				}
				else
				{
					gclass.Add(lootItemPositionClass);
				}
			}
			return gclass;
		}

		// Token: 0x0600645F RID: 25695 RVA: 0x001DD258 File Offset: 0x001DB458
		protected virtual LootItem CreateStaticLoot(GameObject lootObject, Item item, string lootName, GameWorld gameWorld, bool randomRotation, [CanBeNull] string[] validProfiles, string staticId = null, Vector3 shift = default(Vector3))
		{
			return LootItem.CreateStaticLoot<LootItem>(lootObject, item, lootName, gameWorld, randomRotation, validProfiles, staticId, true, shift);
		}

		// Token: 0x06006460 RID: 25696 RVA: 0x001DD278 File Offset: 0x001DB478
		internal void method_5(GClass1114 lootItems, bool initial)
		{
			this.Platforms = LocationScene.GetAllObjectsAndWhenISayAllIActuallyMeanIt<MovingPlatform>().ToArray<MovingPlatform>();
			Locomotive[] array = this.Platforms.OfType<Locomotive>().ToArray<Locomotive>();
			this.PlatformAdapters = new MovingPlatform.GClass2731[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				this.PlatformAdapters[i] = new MovingPlatform.GClass2731
				{
					Platform = array[i],
					Id = (byte)i
				};
			}
			GInterface20[] array2 = LocationScene.GetAllObjects<StaticLoot>(false).Cast<GInterface20>().Concat<GInterface20>(LocationScene.GetAllObjects<LootableContainer>(false).Cast<GInterface20>())
				.Concat<GInterface20>(LocationScene.GetAllObjects<StationaryWeapon>(false).Cast<GInterface20>())
				.ToArray<GInterface20>();
			if (initial)
			{
				array2 = this.method_6(lootItems, array2);
			}
			foreach (LootItemPositionClass lootItemPositionClass in lootItems)
			{
				GameWorld.Class816 @class = new GameWorld.Class816();
				@class.lootId = lootItemPositionClass.Id;
				Item item = lootItemPositionClass.Item;
				string shortName = item.ShortName;
				this.AllLoot.Add(lootItemPositionClass);
				if (initial)
				{
					item.SpawnedInSession = true;
					ContainerCollection containerCollection;
					if ((containerCollection = item as ContainerCollection) != null)
					{
						foreach (Item item2 in containerCollection.GetAllItemsFromCollection())
						{
							item2.SpawnedInSession = true;
						}
					}
				}
				GClass1112 gclass;
				if (lootItemPositionClass.IsContainer)
				{
					GInterface20 ginterface = array2.FirstOrDefault<GInterface20>(new Func<GInterface20, bool>(@class.method_0));
					if (ginterface != null)
					{
						StaticLoot staticLoot;
						if ((staticLoot = ginterface as StaticLoot) == null)
						{
							LootableContainer lootableContainer;
							if ((lootableContainer = ginterface as LootableContainer) == null)
							{
								StationaryWeapon stationaryWeapon;
								if ((stationaryWeapon = ginterface as StationaryWeapon) != null)
								{
									LootItem.CreateStationaryWeapon(stationaryWeapon, item, shortName, this, @class.lootId);
								}
							}
							else
							{
								LootItem.CreateLootContainer(lootableContainer, item, shortName, this, @class.lootId);
							}
						}
						else
						{
							StaticLoot staticLoot2 = staticLoot;
							new TraderControllerClass(item, item.Id, shortName, true, EOwnerType.Profile, null, null);
							this.CreateStaticLoot(staticLoot2.gameObject, item, shortName, this, lootItemPositionClass.randomRotation, lootItemPositionClass.ValidProfiles, @class.lootId, lootItemPositionClass.Shift);
						}
					}
					else
					{
						Debug.LogError(@class.lootId + " is missing");
					}
				}
				else if ((gclass = lootItemPositionClass as GClass1112) != null)
				{
					this.SpawnLootCorpse(gclass);
				}
				else
				{
					if (lootItemPositionClass.PlatformId > -1)
					{
						Debug.Log("SERIALIZE LOOT IS ON PLATFORM".Yellow());
					}
					this.method_12(lootItemPositionClass, initial, null, (lootItemPositionClass.PlatformId > -1) ? this.Platforms[(int)lootItemPositionClass.PlatformId] : null);
				}
			}
		}

		// Token: 0x06006461 RID: 25697 RVA: 0x001DD53C File Offset: 0x001DB73C
		protected virtual void SpawnLootCorpse(GClass1112 lootItem)
		{
			this.SpawnLootCorpse<Corpse>(lootItem);
		}

		// Token: 0x06006462 RID: 25698 RVA: 0x001DD545 File Offset: 0x001DB745
		protected void SpawnLootCorpse<T>(GClass1112 corpseJson) where T : Corpse
		{
			Corpse.CreateStillCorpse<T>(Singleton<GameWorld>.Instance, corpseJson, (corpseJson.PlatformId > -1) ? this.Platforms[(int)corpseJson.PlatformId] : null);
		}

		// Token: 0x06006463 RID: 25699 RVA: 0x001DD56C File Offset: 0x001DB76C
		private GInterface20[] method_6(GClass1114 lootItems, GInterface20[] staticLootSpawns)
		{
			this.method_7(lootItems, ref staticLootSpawns);
			return staticLootSpawns.Where<GInterface20>(new Func<GInterface20, bool>(GameWorld.Class814.class814_0.method_2)).ToArray<GInterface20>();
		}

		// Token: 0x06006464 RID: 25700 RVA: 0x001DD5A4 File Offset: 0x001DB7A4
		public void DevelopSetContainerVisibility(int command, string id)
		{
			GameWorld.Class817 @class = new GameWorld.Class817();
			@class.gameWorld_0 = this;
			@class.id = id;
			switch (command)
			{
			case 0:
				foreach (GameObject gameObject in this.list_2)
				{
					gameObject.SetActive(true);
				}
				this.list_2.Clear();
				return;
			case 1:
			{
				if (@class.id.IsNullOrEmpty())
				{
					Debug.LogError("Can't hide container, empty id");
					return;
				}
				LootableContainer lootableContainer = this.LootList.OfType<LootableContainer>().FirstOrDefault<LootableContainer>(new Func<LootableContainer, bool>(@class.method_1));
				if (lootableContainer == null)
				{
					Debug.LogError("Can't find lootable container with id:" + @class.id + " to delete");
					return;
				}
				@class.method_0(lootableContainer);
				return;
			}
			case 2:
				foreach (LootableContainer lootableContainer2 in this.LootList.OfType<LootableContainer>())
				{
					@class.method_0(lootableContainer2);
				}
				return;
			default:
				return;
			}
		}

		// Token: 0x06006465 RID: 25701 RVA: 0x001DD6D0 File Offset: 0x001DB8D0
		private void method_7(GClass1114 lootItems, ref GInterface20[] staticLootSpawns)
		{
			this.list_2.Clear();
			GInterface20[] array = staticLootSpawns;
			for (int i = 0; i < array.Length; i++)
			{
				GameWorld.Class818 @class = new GameWorld.Class818();
				@class.staticLootSpawn = array[i];
				if (lootItems.All<LootItemPositionClass>(new Func<LootItemPositionClass, bool>(@class.method_0)))
				{
					GameObject gameObject = ((MonoBehaviour)@class.staticLootSpawn).gameObject;
					string text = string.Join("/", Enumerable.Repeat<string>(gameObject.scene.name, 1).Concat<string>(GameWorld.smethod_0(gameObject.transform).Reverse<Transform>().Select<Transform, string>(new Func<Transform, string>(GameWorld.Class814.class814_0.method_3))).ToArray<string>());
					Debug.LogWarning(string.Concat(new string[]
					{
						"Static loot ",
						@class.staticLootSpawn.Id,
						" not found in json. (",
						text,
						") Destroying the loot component..."
					}), gameObject);
					LootableContainer lootableContainer;
					if ((lootableContainer = @class.staticLootSpawn as LootableContainer) != null && !lootableContainer.GameObjectsToDestroy.IsNullOrEmpty<GameObject>())
					{
						this.list_2.AddRange(lootableContainer.GameObjectsToDestroy);
					}
				}
			}
			foreach (GameObject gameObject2 in this.list_2)
			{
				gameObject2.SetActive(false);
			}
			this.list_2.Clear();
		}

		// Token: 0x06006466 RID: 25702 RVA: 0x001DD854 File Offset: 0x001DBA54
		private static IEnumerable<Transform> smethod_0(Transform transform)
		{
			GameWorld.Class819 @class = new GameWorld.Class819(-2);
			@class.transform_2 = transform;
			return @class;
		}

		// Token: 0x06006467 RID: 25703 RVA: 0x001DD864 File Offset: 0x001DBA64
		internal void method_8(GClass1114 lootItems)
		{
			GInterface20[] array = LocationScene.GetAllObjects<StaticLoot>(false).Concat<GInterface20>(LocationScene.GetAllObjects<LootableContainer>(false).Cast<GInterface20>()).ToArray<GInterface20>();
			this.method_7(lootItems, ref array);
		}

		// Token: 0x06006468 RID: 25704 RVA: 0x001DD898 File Offset: 0x001DBA98
		public virtual LootItem CreateLootWithRigidbody(GameObject lootObject, Item item, string objectName, GameWorld gameWorld, bool randomRotation, [CanBeNull] string[] validProfiles, out BoxCollider objectCollider, bool forceLayerSetup = false, bool syncable = true, bool performPickUpValidation = true, float makeVisibleAfterDelay = 0f)
		{
			return LootItem.CreateLootWithRigidbody<LootItem>(lootObject, item, objectName, gameWorld, randomRotation, validProfiles, out objectCollider, forceLayerSetup, performPickUpValidation, makeVisibleAfterDelay);
		}

		// Token: 0x06006469 RID: 25705 RVA: 0x001DD8BB File Offset: 0x001DBABB
		internal void method_9(byte[] bytes)
		{
			this.queue_0.Enqueue(bytes);
			this.method_10();
		}

		// Token: 0x0600646A RID: 25706 RVA: 0x001DD8D0 File Offset: 0x001DBAD0
		private async void method_10()
		{
			try
			{
				if (this.task_0 == null)
				{
					this.task_0 = this.method_11();
					await this.task_0;
				}
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				this.task_0 = null;
				this.method_10();
			}
		}

		// Token: 0x0600646B RID: 25707 RVA: 0x001DD90C File Offset: 0x001DBB0C
		private async Task method_11()
		{
			while (this.queue_0.Count > 0)
			{
				GameWorld.Class820 @class = new GameWorld.Class820();
				@class.bytes = this.queue_0.Dequeue();
				@class.lootItem = null;
				TaskAwaiter taskAwaiter = AsyncWorker.RunOnBackgroundThread(new Action(@class.method_0)).GetAwaiter();
				if (!taskAwaiter.IsCompleted)
				{
					await taskAwaiter;
					TaskAwaiter taskAwaiter2;
					taskAwaiter = taskAwaiter2;
					taskAwaiter2 = default(TaskAwaiter);
				}
				taskAwaiter.GetResult();
				if (@class.lootItem != null)
				{
					this.method_12(@class.lootItem, true, null, null);
				}
				YieldAwaitable.YieldAwaiter yieldAwaiter = Task.Yield().GetAwaiter();
				if (!yieldAwaiter.IsCompleted)
				{
					await yieldAwaiter;
					YieldAwaitable.YieldAwaiter yieldAwaiter2;
					yieldAwaiter = yieldAwaiter2;
					yieldAwaiter2 = default(YieldAwaitable.YieldAwaiter);
				}
				yieldAwaiter.GetResult();
				@class = null;
			}
			this.task_0 = null;
		}

		// Token: 0x0600646C RID: 25708 RVA: 0x001DD954 File Offset: 0x001DBB54
		[CanBeNull]
		private LootItem method_12(LootItemPositionClass lootItem, bool initial, Player questPlayer = null, MovingPlatform platform = null)
		{
			Item item = ((questPlayer == null) ? lootItem.Item : lootItem.Item.CloneItem(null));
			new TraderControllerClass(item, item.Id, item.ShortName, true, EOwnerType.Profile, null, null);
			GameObject gameObject = Singleton<PoolManager>.Instance.CreateLootPrefab(item);
			gameObject.SetActive(true);
			if (platform != null)
			{
				gameObject.transform.position = platform.transform.TransformPoint(lootItem.Position);
			}
			else
			{
				gameObject.transform.position = lootItem.Position;
				gameObject.transform.rotation = Quaternion.Euler(lootItem.Rotation);
			}
			BoxCollider boxCollider;
			LootItem lootItem2 = (lootItem.useGravity ? this.CreateLootWithRigidbody(gameObject, item, item.ShortName, this, lootItem.randomRotation, lootItem.ValidProfiles, out boxCollider, false, false, true, 0f) : this.CreateStaticLoot(gameObject, item, item.ShortName, this, lootItem.randomRotation, lootItem.ValidProfiles, null, lootItem.Shift));
			if (platform != null)
			{
				lootItem2.Board(platform);
				gameObject.transform.localRotation = Quaternion.Euler(lootItem.Rotation);
				return lootItem2;
			}
			PreviewPivot component = gameObject.GetComponent<PreviewPivot>();
			if (!(component == null) && !(component.SpawnPosition == Vector3.zero))
			{
				GameObject gameObject2 = new GameObject("Weapon spawn root");
				gameObject2.transform.position = lootItem.Position;
				gameObject2.transform.rotation = Quaternion.Euler(lootItem.Rotation);
				Transform transform = lootItem2.transform;
				transform.SetParent(gameObject2.transform);
				transform.localPosition = (initial ? (-component.SpawnPosition) : Vector3.zero);
				if (lootItem.randomRotation)
				{
					transform.rotation = Quaternion.Euler(new Vector3(0f, (float)global::UnityEngine.Random.Range(0, 360), 0f));
				}
				transform.localScale = Vector3.one;
				return lootItem2;
			}
			return lootItem2;
		}

		// Token: 0x0600646D RID: 25709 RVA: 0x001DDB46 File Offset: 0x001DBD46
		protected virtual Task PreloadBundles()
		{
			return Task.CompletedTask;
		}

		// Token: 0x0600646E RID: 25710 RVA: 0x001DDB46 File Offset: 0x001DBD46
		protected virtual Task PreloadAdditionalData()
		{
			return Task.CompletedTask;
		}

		// Token: 0x0600646F RID: 25711 RVA: 0x001DDB50 File Offset: 0x001DBD50
		public LootItem ThrowItem(Item item, IPlayer player, Vector3? direction)
		{
			Vector3 vector = direction ?? (Quaternion.Euler(Mathf.Clamp(player.Rotation.y, -90f, 45f), player.Rotation.x, 0f) * new Vector3(0f, 1f, 1f));
			vector *= 2f;
			Vector3 vector2 = player.PlayerColliderPointOnCenterAxis(0.65f) + player.Velocity * Time.deltaTime;
			Quaternion quaternion = player.PlayerBones.WeaponRoot.rotation * Quaternion.Euler(90f, 0f, 0f);
			Vector3 vector3 = new Vector3(global::UnityEngine.Random.Range(-3f, 3f), global::UnityEngine.Random.Range(-3f, 3f), 2f * Mathf.Sign((float)global::UnityEngine.Random.Range(-1, 2)));
			return this.ThrowItem(item, player, vector2, quaternion, vector + player.Velocity / 2f, vector3, true, true, EFTHardSettings.Instance.ThrowLootMakeVisibleDelay);
		}

		// Token: 0x06006470 RID: 25712 RVA: 0x001DDC78 File Offset: 0x001DBE78
		public LootItem ThrowItem(Item item, IPlayer player, Vector3 position, Quaternion rotation, Vector3 velocity, Vector3 angularVelocity, bool syncable = true, bool performPickUpValidation = true, float makeVisibleAfterDelay = 0f)
		{
			try
			{
				if (item == null)
				{
					Debug.LogError("item is null");
				}
				new TraderControllerClass(item, (item != null) ? item.Id : null, (item != null) ? item.ShortName : null, true, EOwnerType.Profile, null, null);
				if (Singleton<PoolManager>.Instance == null)
				{
					Debug.LogError("Singleton<ObjectsFactory>.Instance is null");
				}
				GameObject gameObject = Singleton<PoolManager>.Instance.CreateLootPrefab(item);
				if (gameObject == null)
				{
					Debug.LogError("Prefab is null");
				}
				gameObject.SetActive(true);
				BoxCollider boxCollider;
				LootItem lootItem = this.CreateLootWithRigidbody(gameObject, item, (item != null) ? item.ShortName : null, this, false, null, out boxCollider, true, syncable, performPickUpValidation, makeVisibleAfterDelay);
				try
				{
					lootItem.transform.SetPositionAndRotation(position, rotation);
					lootItem.RigidBody.velocity = velocity;
					lootItem.RigidBody.angularVelocity = angularVelocity;
					lootItem.LastOwner = player;
					lootItem.CacheParameters();
					GClass520.GDelegate10 onThrowItem = this.OnThrowItem;
					if (onThrowItem != null)
					{
						onThrowItem(lootItem);
					}
				}
				catch (Exception ex)
				{
					Debug.LogError(string.Format("{0} {1} loot: {2}: {3} \n {4}", new object[]
					{
						(item != null) ? item.Name : null,
						(item != null) ? item.Id : null,
						lootItem,
						ex.Message,
						ex.StackTrace
					}));
				}
				return lootItem;
			}
			catch (Exception ex2)
			{
				Debug.LogError(string.Concat(new string[]
				{
					(item != null) ? item.Name : null,
					" ",
					(item != null) ? item.Id : null,
					" : ",
					ex2.Message,
					" \n ",
					ex2.StackTrace
				}));
			}
			return null;
		}

		// Token: 0x06006471 RID: 25713 RVA: 0x001DDE40 File Offset: 0x001DC040
		public LootItem SetupItem(Item item, IPlayer player, Vector3 position, Quaternion rotation)
		{
			new TraderControllerClass(item, item.Id, item.ShortName, true, EOwnerType.Profile, null, null);
			GameObject gameObject = Singleton<PoolManager>.Instance.CreateLootPrefab(item);
			gameObject.SetActive(true);
			BoxCollider boxCollider;
			LootItem lootItem = this.CreateLootWithRigidbody(gameObject, item, item.ShortName, this, false, null, out boxCollider, false, true, true, 0f);
			lootItem.GetComponent<Rigidbody>().isKinematic = true;
			lootItem.transform.SetPositionAndRotation(position + rotation * lootItem.Shift, rotation);
			lootItem.LastOwner = player;
			return lootItem;
		}

		// Token: 0x06006472 RID: 25714 RVA: 0x001DDEC8 File Offset: 0x001DC0C8
		protected virtual void Start()
		{
			GameWorld.int_0 = LayerMask.GetMask(new string[] { "Interactive", "Deadbody", "Loot" });
			GameWorld.int_1 = LayerMask.GetMask(new string[] { "Interactive", "Deadbody", "Player", "Loot" });
			GameWorld.int_2 = LayerMask.GetMask(new string[] { "Player" });
			GameWorld.int_3 = LayerMask.GetMask(new string[] { "HighPolyCollider", "TransparentCollider" });
		}

		// Token: 0x06006473 RID: 25715 RVA: 0x001DDF68 File Offset: 0x001DC168
		public virtual void ShotDelegate(GClass2784 shotResult)
		{
			if (!shotResult.IsFlyingOutOfTime)
			{
				DamageInfo damageInfo = new DamageInfo(EDamageType.Bullet, shotResult);
				GStruct357 gstruct = new GStruct357(shotResult.Ammo.Id, shotResult.FragmentIndex);
				GClass1560 gclass = shotResult.HittedBallisticCollider.ApplyHit(damageInfo, gstruct);
				shotResult.AddClientHitPosition(gclass);
				GClass2315 itemComponent = shotResult.Ammo.GetItemComponent<GClass2315>();
				if (itemComponent != null && shotResult.TimeSinceShot >= itemComponent.Template.FuzeArmTimeSec)
				{
					string explosionType = itemComponent.Template.ExplosionType;
					if (!string.IsNullOrEmpty(explosionType) && shotResult.IsFirstHit)
					{
						Singleton<Effects>.Instance.EmitGrenade(explosionType, shotResult.HitPoint, shotResult.HitNormal, (float)(shotResult.IsForwardHit ? 1 : 0));
					}
					Grenade.Explosion(null, itemComponent, shotResult.HitPoint, shotResult.Player.iPlayer.ProfileId, this.SharedBallisticsCalculator, shotResult.Weapon, shotResult.HitNormal * 0.08f);
				}
			}
		}

		// Token: 0x06006474 RID: 25716 RVA: 0x00014C31 File Offset: 0x00012E31
		public virtual void NetworkWorldOnGrenadeHit(Vector3 pos)
		{
		}

		// Token: 0x06006475 RID: 25717 RVA: 0x001DE05B File Offset: 0x001DC25B
		public virtual GClass1560 HackShot(DamageInfo damageInfo)
		{
			if (null == damageInfo.HittedBallisticCollider)
			{
				damageInfo.HittedBallisticCollider = this.ballisticCollider_0;
			}
			return damageInfo.HittedBallisticCollider.ApplyHit(damageInfo, GStruct357.EMPTY_SHOT_ID);
		}

		// Token: 0x06006476 RID: 25718 RVA: 0x001DE08C File Offset: 0x001DC28C
		protected void Update()
		{
			this.gclass650_0.RecordDeltaTime();
			if (CameraClass.Instance.Camera == null)
			{
				return;
			}
			for (int i = this.list_0.Count - 1; i >= 0; i--)
			{
				AmmoPoolObject ammoPoolObject = this.list_0[i];
				if (ammoPoolObject.ShouldBeDestroyed)
				{
					this.list_0.RemoveAt(i);
					AssetPoolObject.ReturnToPool(ammoPoolObject.gameObject, true);
				}
			}
		}

		// Token: 0x06006477 RID: 25719 RVA: 0x001DE0FC File Offset: 0x001DC2FC
		public void DoWorldTick(float dt)
		{
			this.BeforeWorldTick(dt);
			this.BeforePlayerTick(dt);
			this.PlayerTick(dt);
			this.BallisticsTick(dt);
			this.AfterPlayerTick(dt);
			this.OtherElseWorldTick(dt);
			this.AfterWorldTick(dt);
		}

		// Token: 0x06006478 RID: 25720 RVA: 0x001DE12F File Offset: 0x001DC32F
		public void DoOtherWorldTick(float dt)
		{
			this.SafePlayerOperation(new Action<Player>(GameWorld.Class814.class814_0.method_4));
		}

		// Token: 0x06006479 RID: 25721 RVA: 0x00014C31 File Offset: 0x00012E31
		protected virtual void BeforeWorldTick(float dt)
		{
		}

		// Token: 0x0600647A RID: 25722 RVA: 0x001DE147 File Offset: 0x001DC347
		protected virtual void BallisticsTick(float dt)
		{
			GInterface305 sharedBallisticsCalculator = this.SharedBallisticsCalculator;
			if (sharedBallisticsCalculator == null)
			{
				return;
			}
			sharedBallisticsCalculator.ManualUpdate(dt);
		}

		// Token: 0x0600647B RID: 25723 RVA: 0x00014C31 File Offset: 0x00012E31
		protected virtual void BeforePlayerTick(float dt)
		{
		}

		// Token: 0x0600647C RID: 25724 RVA: 0x001DE15A File Offset: 0x001DC35A
		protected virtual void PlayerTick(float dt)
		{
			this.SafePlayerOperation(new Action<Player>(GameWorld.Class814.class814_0.method_5));
		}

		// Token: 0x0600647D RID: 25725 RVA: 0x001DE172 File Offset: 0x001DC372
		protected virtual void AfterPlayerTick(float dt)
		{
			this.SafePlayerOperation(new Action<Player>(GameWorld.Class814.class814_0.method_6));
		}

		// Token: 0x0600647E RID: 25726 RVA: 0x001DE18A File Offset: 0x001DC38A
		protected virtual void OtherElseWorldTick(float dt)
		{
			this.SpeakerManager.ManualUpdate(dt);
		}

		// Token: 0x0600647F RID: 25727 RVA: 0x00014C31 File Offset: 0x00012E31
		protected virtual void AfterWorldTick(float dt)
		{
		}

		// Token: 0x06006480 RID: 25728 RVA: 0x00014C31 File Offset: 0x00012E31
		public virtual void LateUpdateWorld(float dt)
		{
		}

		// Token: 0x06006481 RID: 25729 RVA: 0x001DE198 File Offset: 0x001DC398
		protected void SafePlayerOperation(Action<Player> operation)
		{
			for (int i = this.AllAlivePlayersList.Count - 1; i >= 0; i--)
			{
				try
				{
					operation(this.AllAlivePlayersList[i]);
				}
				catch (Exception ex)
				{
					Debug.LogErrorFormat("[{0}] tick operation exception: {1}", new object[]
					{
						this.AllAlivePlayersList[i].FullIdInfo,
						ex
					});
				}
			}
		}

		// Token: 0x06006482 RID: 25730 RVA: 0x00014C31 File Offset: 0x00012E31
		protected virtual void OnDestroy()
		{
		}

		// Token: 0x06006483 RID: 25731 RVA: 0x001DE210 File Offset: 0x001DC410
		public virtual void Dispose()
		{
			using (GClass21.StartWithToken("loot.Kill"))
			{
				for (int i = this.LootList.Count - 1; i >= 0; i--)
				{
					try
					{
						GInterface7 ginterface = this.LootList[i];
						if ((global::UnityEngine.Object)ginterface != null)
						{
							ginterface.Kill();
						}
					}
					catch (Exception ex)
					{
						Debug.LogException(ex);
					}
				}
			}
			foreach (AmmoPoolObject ammoPoolObject in this.list_0)
			{
				AssetPoolObject.ReturnToPool(ammoPoolObject.gameObject, true);
			}
			this.list_0.Clear();
			this.LootList.Clear();
			this.LootItems.Clear();
			if (this.bool_0)
			{
				using (GClass21.StartWithToken("ClearPools"))
				{
					if (this.ObjectsFactory != null)
					{
						this.ObjectsFactory.UnloadTemporaryPools(true);
						this.ObjectsFactory.UnloadBundles();
					}
				}
			}
			if (this.gclass3114_0 != null)
			{
				this.gclass3114_0.Release();
				this.gclass3114_0 = null;
			}
			this.CompositeDisposable.Dispose();
			this.ExfiltrationController.Dispose();
			this.BufferZoneController.Dispose();
			GClass2735.Instance.Dispose();
			this.world_0 = null;
			Action action = GameWorld.action_0;
			if (action != null)
			{
				action();
			}
			GameWorld.action_0 = null;
		}

		// Token: 0x06006484 RID: 25732 RVA: 0x001DE3B0 File Offset: 0x001DC5B0
		public static bool InteractionSense(Vector3 origin, Vector3 direction, float radius, float distance)
		{
			RaycastHit raycastHit;
			bool flag = Physics.SphereCast(origin, radius, direction, out raycastHit, distance, GameWorld.int_0);
			LootItem lootItem = null;
			Switch @switch = null;
			if (flag)
			{
				lootItem = raycastHit.collider.gameObject.GetComponentInParent<LootItem>();
				if (lootItem == null)
				{
					Switch component = raycastHit.collider.gameObject.GetComponent<Switch>();
					if (component != null && component.Operatable && component.DoorState == EDoorState.Shut)
					{
						@switch = component;
					}
				}
			}
			Weapon weapon;
			return (lootItem != null && !(lootItem is Corpse) && ((weapon = lootItem.Item as Weapon) == null || !weapon.IsOneOff || weapon.Repairable.Durability != 0f) && lootItem.enabled) || @switch != null;
		}

		// Token: 0x06006485 RID: 25733 RVA: 0x001DE46C File Offset: 0x001DC66C
		[CanBeNull]
		public static GameObject FindInteractable(Ray ray, out RaycastHit hit)
		{
			GameObject gameObject = (GClass570.Raycast(ray, out hit, Mathf.Max(EFTHardSettings.Instance.LOOT_RAYCAST_DISTANCE, EFTHardSettings.Instance.PLAYER_RAYCAST_DISTANCE + EFTHardSettings.Instance.BEHIND_CAST), GameWorld.int_1) ? hit.collider.gameObject : null);
			if (gameObject && !Physics.Linecast(ray.origin, hit.point, GameWorld.int_3))
			{
				return gameObject;
			}
			return null;
		}

		// Token: 0x06006486 RID: 25734 RVA: 0x001DE4E0 File Offset: 0x001DC6E0
		public static Player FindInteractablePlayer(Ray ray, out RaycastHit hit)
		{
			GameObject gameObject = (Physics.Raycast(ray, out hit, EFTHardSettings.Instance.PLAYER_RAYCAST_DISTANCE, GameWorld.int_2) ? hit.collider.gameObject : null);
			if (gameObject && !Physics.Linecast(ray.origin, hit.point, GameWorld.int_3))
			{
				return gameObject.GetComponent<Player>();
			}
			return null;
		}

		// Token: 0x06006487 RID: 25735 RVA: 0x001DE540 File Offset: 0x001DC740
		public LootItemPositionClass[] GetJsonLootItems()
		{
			LootItemPositionClass[] array;
			try
			{
				array = this.method_13();
			}
			catch (NullReferenceException ex)
			{
				Debug.LogException(ex);
				for (int i = this.LootList.Count - 1; i >= 0; i--)
				{
					if (this.LootList[i] == null)
					{
						this.LootList.RemoveAt(i);
					}
				}
				array = this.method_13();
			}
			return array;
		}

		// Token: 0x06006488 RID: 25736 RVA: 0x001DE5A8 File Offset: 0x001DC7A8
		private LootItemPositionClass[] method_13()
		{
			List<LootItemPositionClass> list = new List<LootItemPositionClass>(this.LootList.Count);
			using (List<GInterface7>.Enumerator enumerator = this.LootList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					LootItem lootItem;
					if ((lootItem = enumerator.Current as LootItem) != null)
					{
						list.Add(this.SerializeLootItem(lootItem));
					}
				}
			}
			foreach (LootableContainer lootableContainer in LocationScene.GetAllObjects<LootableContainer>(false))
			{
				if (lootableContainer.ItemOwner != null)
				{
					list.Add(new LootItemPositionClass
					{
						Position = lootableContainer.transform.position,
						Rotation = lootableContainer.transform.rotation.eulerAngles,
						Item = lootableContainer.ItemOwner.RootItem,
						ValidProfiles = null,
						Id = lootableContainer.Id,
						IsContainer = true
					});
				}
			}
			foreach (StationaryWeapon stationaryWeapon in LocationScene.GetAllObjects<StationaryWeapon>(false))
			{
				if (!(stationaryWeapon == null) && stationaryWeapon.ItemController != null)
				{
					list.Add(new LootItemPositionClass
					{
						Position = stationaryWeapon.transform.position,
						Rotation = stationaryWeapon.transform.rotation.eulerAngles,
						Item = stationaryWeapon.ItemController.RootItem,
						ValidProfiles = null,
						Id = stationaryWeapon.Id,
						IsContainer = true
					});
				}
			}
			LootItemPositionClass[] array = list.ToArray();
			Array.Sort<LootItemPositionClass>(array, new Comparison<LootItemPositionClass>(GameWorld.Class814.class814_0.method_7));
			return array;
		}

		// Token: 0x06006489 RID: 25737 RVA: 0x001DE7A8 File Offset: 0x001DC9A8
		public LootItemPositionClass SerializeLootItem(LootItem lootItem)
		{
			short num = -1;
			if (this.Platforms.Length != 0 && lootItem.Platform != null)
			{
				num = (short)Array.IndexOf<MovingPlatform>(this.Platforms, lootItem.Platform);
			}
			Corpse corpse;
			LootItemPositionClass lootItemPositionClass;
			if ((corpse = lootItem as Corpse) != null)
			{
				lootItemPositionClass = new GClass1112
				{
					Customization = corpse.Customization,
					Side = corpse.Side,
					Bones = ((num > -1) ? corpse.TransformSyncsRelativeToPlatform : corpse.TransformSyncs),
					ProfileID = corpse.PlayerProfileID
				};
			}
			else
			{
				lootItemPositionClass = new LootItemPositionClass();
			}
			Transform transform = lootItem.transform;
			lootItemPositionClass.Position = ((num > -1) ? transform.localPosition : transform.position);
			lootItemPositionClass.Rotation = ((num > -1) ? transform.localRotation.eulerAngles : transform.rotation.eulerAngles);
			lootItemPositionClass.Item = lootItem.ItemOwner.RootItem;
			lootItemPositionClass.ValidProfiles = lootItem.ValidProfiles;
			lootItemPositionClass.Id = lootItem.StaticId;
			lootItemPositionClass.IsContainer = lootItem.StaticId != null;
			lootItemPositionClass.Shift = lootItem.Shift;
			lootItemPositionClass.PlatformId = num;
			return lootItemPositionClass;
		}

		// Token: 0x0600648A RID: 25738 RVA: 0x001DE8CC File Offset: 0x001DCACC
		[CanBeNull]
		public static LootItem FindLootItem(string itemId, Vector3 position)
		{
			Collider[] array = Physics.OverlapSphere(position, 100f, GameWorld.int_0, QueryTriggerInteraction.Collide);
			for (int i = 0; i < array.Length; i++)
			{
				LootItem componentInParent = array[i].gameObject.GetComponentInParent<LootItem>();
				if (componentInParent != null && componentInParent.enabled && componentInParent.ItemOwner.RootItem.Id == itemId)
				{
					return componentInParent;
				}
			}
			Debug.LogError(string.Concat(new object[] { "Failed FindLootItem itemId:", itemId, " at position:", position }));
			return GameWorld.DevelopFindLootItem(itemId);
		}

		// Token: 0x0600648B RID: 25739 RVA: 0x001DE968 File Offset: 0x001DCB68
		[CanBeNull]
		public static IItemOwner FindLootOrContainer(string itemId, Vector3 position)
		{
			Collider[] array = Physics.OverlapSphere(position, 100f, GameWorld.int_0, QueryTriggerInteraction.Collide);
			int i = 0;
			while (i < array.Length)
			{
				Collider collider = array[i];
				LootItem componentInParent = collider.gameObject.GetComponentInParent<LootItem>();
				if (!(componentInParent != null) || !componentInParent.enabled)
				{
					goto IL_0077;
				}
				if (componentInParent.ItemOwner == null)
				{
					Debug.LogErrorFormat(componentInParent, "Loot object {0} doesn't have itemowner", new object[] { componentInParent });
				}
				else
				{
					if (!(componentInParent.ItemOwner.RootItem.Id == itemId))
					{
						goto IL_0077;
					}
					return componentInParent.ItemOwner;
				}
				IL_00EF:
				i++;
				continue;
				IL_0077:
				LootableContainer componentInParent2 = collider.gameObject.GetComponentInParent<LootableContainer>();
				bool flag = componentInParent2 != null && componentInParent2.DoorState == EDoorState.Locked;
				if (!(componentInParent2 != null) || !componentInParent2.enabled || flag)
				{
					goto IL_00EF;
				}
				if (componentInParent2.ItemOwner == null)
				{
					Debug.LogErrorFormat(componentInParent2, "container object {0} doesn't have itemowner", new object[] { componentInParent2 });
					goto IL_00EF;
				}
				if (!(componentInParent2.ItemOwner.RootItem.Id == itemId))
				{
					goto IL_00EF;
				}
				return componentInParent2.ItemOwner;
			}
			Debug.LogError(string.Concat(new object[] { "Failed FindLootItem itemId:", itemId, " at position:", position }));
			return null;
		}

		// Token: 0x0600648C RID: 25740 RVA: 0x001DEAB0 File Offset: 0x001DCCB0
		[CanBeNull]
		public static LootItem DevelopFindLootItem(string itemId)
		{
			foreach (LootItem lootItem in GClass692.FindUnityObjectsOfType<LootItem>())
			{
				if (lootItem.enabled && lootItem.ItemOwner.RootItem.Id == itemId)
				{
					return lootItem;
				}
			}
			Debug.LogError("Failed DevelopFindLootItem itemId:" + itemId);
			return null;
		}

		// Token: 0x0600648D RID: 25741 RVA: 0x001DEB08 File Offset: 0x001DCD08
		public WorldInteractiveObject FindDoor(string doorId)
		{
			return this.World_0.FindDoor(doorId);
		}

		// Token: 0x0600648E RID: 25742 RVA: 0x001DEB18 File Offset: 0x001DCD18
		public StationaryWeapon FindStationaryWeapon(string id)
		{
			GameWorld.Class821 @class = new GameWorld.Class821();
			@class.id = id;
			return LocationScene.GetAllObjects<StationaryWeapon>(false).FirstOrDefault<StationaryWeapon>(new Func<StationaryWeapon, bool>(@class.method_0));
		}

		// Token: 0x0600648F RID: 25743 RVA: 0x001DEB4C File Offset: 0x001DCD4C
		public StationaryWeapon FindStationaryWeaponByItemId(string itemId)
		{
			GameWorld.Class822 @class = new GameWorld.Class822();
			@class.itemId = itemId;
			return LocationScene.GetAllObjects<StationaryWeapon>(false).FirstOrDefault<StationaryWeapon>(new Func<StationaryWeapon, bool>(@class.method_0));
		}

		// Token: 0x06006490 RID: 25744 RVA: 0x001DEB80 File Offset: 0x001DCD80
		public virtual void RegisterPlayer(IPlayer iPlayer)
		{
			this.RegisteredPlayers.Add(iPlayer);
			Collider collider = iPlayer.CharacterController.GetCollider();
			Player player = iPlayer as Player;
			ObservedPlayerView observedPlayerView;
			if (player != null)
			{
				if (!this.AllAlivePlayersList.Contains(player))
				{
					this.AllAlivePlayersList.Add(player);
				}
				this.allAlivePlayersByID[player.ProfileId] = player;
				this.dictionary_0[player.ProfileId] = player;
				if (iPlayer.IsYourPlayer)
				{
					this.MainPlayer = player;
				}
				Transform transform = (GClass474.Config.UseSpiritPlayer ? player.Spirit.GetActiveTransform() : player.gameObject.transform);
				this.ItemOwners.Add(player.GClass2572_0, new GameWorld.GStruct112
				{
					Transform = transform
				});
				if (GClass474.Config.UseSpiritPlayer)
				{
					Collider collider2 = player.Spirit.CharacterController.GetCollider();
					this.PlayersColliders[collider2] = player;
					Collider collider3 = player.Spirit.PlayerSpiritAura.GetCollider();
					this.PlayersColliders[collider3] = player;
				}
				player.SetDeltaTimeDelegate(new Player.GDelegate44(this.method_17));
				this.dictionary_1[player.ProfileId] = new GClass1201(player);
				this.dictionary_3[player.ProfileId] = this.dictionary_1[player.ProfileId];
				this.dictionary_2[collider] = this.dictionary_1[player.ProfileId];
			}
			else if ((observedPlayerView = iPlayer as ObservedPlayerView) != null)
			{
				this.allObservedPlayersByID[observedPlayerView.ProfileId] = observedPlayerView;
				this.dictionary_1[observedPlayerView.ProfileId] = new GClass1202(observedPlayerView);
				this.dictionary_3[observedPlayerView.ProfileId] = this.dictionary_1[observedPlayerView.ProfileId];
				this.dictionary_2[collider] = this.dictionary_1[observedPlayerView.ProfileId];
			}
			this.PlayersColliders[collider] = iPlayer;
			Action<IPlayer> action = this.action_2;
			if (action == null)
			{
				return;
			}
			action(iPlayer);
		}

		// Token: 0x06006491 RID: 25745 RVA: 0x001DED9C File Offset: 0x001DCF9C
		public virtual void UnregisterPlayer(IPlayer iPlayer)
		{
			if (!this.RegisteredPlayers.Contains(iPlayer))
			{
				return;
			}
			this.RegisteredPlayers.Remove(iPlayer);
			Collider collider = iPlayer.CharacterController.GetCollider();
			this.PlayersColliders.Remove(collider);
			this.allAlivePlayersByID.Remove(iPlayer.ProfileId);
			this.dictionary_1.Remove(iPlayer.ProfileId);
			this.dictionary_2.Remove(collider);
			this.allObservedPlayersByID.Remove(iPlayer.ProfileId);
			Player player = iPlayer as Player;
			if (player != null)
			{
				this.AllAlivePlayersList.Remove(player);
				this.ItemOwners.Remove(player.GClass2572_0);
				if (GClass474.Config.UseSpiritPlayer)
				{
					Collider collider2 = player.Spirit.CharacterController.GetCollider();
					this.PlayersColliders.Remove(collider2);
					Collider collider3 = player.Spirit.PlayerSpiritAura.GetCollider();
					this.PlayersColliders.Remove(collider3);
				}
				player.SetDeltaTimeDelegate(null);
			}
		}

		// Token: 0x06006492 RID: 25746 RVA: 0x001DEE9F File Offset: 0x001DD09F
		public virtual void RegisterPlayerCollider(Player player, Collider playerCollider)
		{
			this.PlayersColliders[playerCollider] = player;
		}

		// Token: 0x06006493 RID: 25747 RVA: 0x001DEEAE File Offset: 0x001DD0AE
		public virtual void UnregisterPlayerCollider(Collider playerCollider)
		{
			this.PlayersColliders.Remove(playerCollider);
		}

		// Token: 0x06006494 RID: 25748 RVA: 0x001DEEC0 File Offset: 0x001DD0C0
		internal async Task method_14(Player player)
		{
			List<Task<byte[]>> list = new List<Task<byte[]>>(this.list_1.Count);
			foreach (LootItemPositionClass lootItemPositionClass in this.list_1)
			{
				GameWorld.Class823 @class = new GameWorld.Class823();
				IEnumerable<Item> questItems = player.Profile.Inventory.QuestItems;
				if (questItems == null)
				{
					Debug.LogError("Quest stashes are missing for (" + player.Profile.Nickname + ") !");
					return;
				}
				lootItemPositionClass.ValidProfiles = new string[20];
				int num = 0;
				if (!questItems.Select<Item, string>(new Func<Item, string>(GameWorld.Class814.class814_0.method_8)).Contains(lootItemPositionClass.Item.TemplateId))
				{
					foreach (QuestClass questClass in player.GClass2021_0.Quests.Where<QuestClass>(new Func<QuestClass, bool>(GameWorld.Class814.class814_0.method_9)))
					{
						try
						{
							foreach (ConditionFindItem conditionFindItem in questClass.GetConditions<ConditionFindItem>(EQuestStatus.AvailableForFinish))
							{
								if (conditionFindItem.target.Contains(lootItemPositionClass.Item.TemplateId) && !questClass.ConditionHandlers[conditionFindItem].Test() && !questClass.CompletedConditions.Contains(conditionFindItem.id))
								{
									lootItemPositionClass.ValidProfiles[num] = player.ProfileId;
									num++;
								}
							}
						}
						catch (Exception ex)
						{
							Debug.LogError(string.Concat(new object[] { "Something awful happened with a quest: ", questClass.Id, ". Exception: ", ex }));
						}
					}
					if (num == 0)
					{
						lootItemPositionClass.ValidProfiles = null;
					}
					LootItem lootItem = this.method_12(lootItemPositionClass, true, player, null);
					if (!(lootItem == null) && !(this.World_0 == null))
					{
						@class.jsonLootItem = this.SerializeLootItem(lootItem);
						Task<byte[]> task = AsyncWorker.RunOnBackgroundThread<byte[]>(new Func<byte[]>(@class.method_0));
						list.Add(task);
					}
				}
			}
			if (list.Count > 0)
			{
				foreach (byte[] array2 in await Task.WhenAll<byte[]>(list))
				{
					this.World_0.AddSpawnQuestLootPacket(array2);
				}
			}
		}

		// Token: 0x06006495 RID: 25749 RVA: 0x001DEF10 File Offset: 0x001DD110
		[CanBeNull]
		public Player GetPlayerByCollider(Collider col)
		{
			IPlayer player;
			this.PlayersColliders.TryGetValue(col, out player);
			Player player2;
			if ((player2 = player as Player) != null)
			{
				return player2;
			}
			return null;
		}

		// Token: 0x06006496 RID: 25750 RVA: 0x001DEF3C File Offset: 0x001DD13C
		public GStruct376<ItemAddress> ToItemAddress(GClass1414 descriptor)
		{
			IItemOwner itemOwner;
			if (descriptor is GClass1418)
			{
				itemOwner = this.FindOwnerById(descriptor.Container.ParentId);
				if (itemOwner == null)
				{
					return new GameWorld.GClass2995(descriptor.Container.ParentId);
				}
			}
			else
			{
				GStruct376<Item> gstruct = this.FindItemById(descriptor.Container.ParentId);
				if (gstruct.Failed)
				{
					return gstruct.Error;
				}
				itemOwner = gstruct.Value.Parent.GetOwnerOrNull();
				if (itemOwner == null)
				{
					return new GameWorld.GClass3003(gstruct.Value);
				}
			}
			ItemAddress itemAddress = itemOwner.ToItemAddress(descriptor);
			if (itemAddress == null)
			{
				return new GameWorld.GClass2996(descriptor.Container.ContainerId);
			}
			return itemAddress;
		}

		// Token: 0x06006497 RID: 25751 RVA: 0x001DEFF0 File Offset: 0x001DD1F0
		[CanBeNull]
		public IItemOwner FindOwnerById(string ownerId)
		{
			return this.FindOwnerWithWorldData(ownerId).Key;
		}

		// Token: 0x06006498 RID: 25752 RVA: 0x001DF00C File Offset: 0x001DD20C
		public KeyValuePair<IItemOwner, GameWorld.GStruct112> FindOwnerWithWorldData(string ownerId)
		{
			GameWorld.Class824 @class = new GameWorld.Class824();
			@class.ownerId = ownerId;
			return this.ItemOwners.FirstOrDefault<KeyValuePair<IItemOwner, GameWorld.GStruct112>>(new Func<KeyValuePair<IItemOwner, GameWorld.GStruct112>, bool>(@class.method_0));
		}

		// Token: 0x06006499 RID: 25753 RVA: 0x001DF040 File Offset: 0x001DD240
		public GStruct376<Item> FindItemById(string itemId)
		{
			return this.FindItemWithWorldData(itemId).Select<Item>(new Func<ValueTuple<Item, GameWorld.GStruct112>, Item>(GameWorld.Class814.class814_0.method_10));
		}

		// Token: 0x0600649A RID: 25754 RVA: 0x001DF07C File Offset: 0x001DD27C
		[return: TupleElementNames(new string[] { "item", "data" })]
		public GStruct376<ValueTuple<Item, GameWorld.GStruct112>> FindItemWithWorldData(string itemId)
		{
			using (GClass2987.BeginSampleWithToken("GameWorld.FindItemById.Cached", "FindItemWithWorldData"))
			{
				Item item;
				if (Singleton<GClass1377>.Instance.TryGetById(itemId, out item))
				{
					IItemOwner owner = item.Owner;
					GameWorld.GStruct112 gstruct2;
					Item item2;
					if (owner != null && this.ItemOwners.TryGetValue(owner, out gstruct2) && this.method_15(itemId, owner, out item2))
					{
						GameWorld.GStruct112 gstruct3 = gstruct2;
						gstruct3.ItemOwner = owner;
						return new ValueTuple<Item, GameWorld.GStruct112>(item2, gstruct3);
					}
				}
			}
			using (GClass2987.BeginSampleWithToken("GameWorld.FindItemById", "FindItemWithWorldData"))
			{
				foreach (KeyValuePair<IItemOwner, GameWorld.GStruct112> keyValuePair in this.ItemOwners)
				{
					IItemOwner itemOwner;
					GameWorld.GStruct112 gstruct4;
					keyValuePair.Deconstruct<IItemOwner, GameWorld.GStruct112>(out itemOwner, out gstruct4);
					IItemOwner itemOwner2 = itemOwner;
					GameWorld.GStruct112 gstruct5 = gstruct4;
					Item item3;
					if (this.method_15(itemId, itemOwner2, out item3))
					{
						GameWorld.GStruct112 gstruct6 = gstruct5;
						gstruct6.ItemOwner = itemOwner2;
						return new ValueTuple<Item, GameWorld.GStruct112>(item3, gstruct6);
					}
				}
			}
			return new GameWorld.GClass2997(itemId);
		}

		// Token: 0x0600649B RID: 25755 RVA: 0x001DF1C0 File Offset: 0x001DD3C0
		private bool method_15(string itemId, IItemOwner inventoryController, out Item item)
		{
			bool flag;
			try
			{
				item = ((inventoryController != null) ? inventoryController.FindItem(itemId) : null);
				flag = item != null;
			}
			catch (Exception)
			{
				item = null;
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600649C RID: 25756 RVA: 0x001DF200 File Offset: 0x001DD400
		[CanBeNull]
		public TraderControllerClass FindControllerById(string id)
		{
			using (Dictionary<IItemOwner, GameWorld.GStruct112>.KeyCollection.Enumerator enumerator = this.ItemOwners.Keys.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TraderControllerClass traderControllerClass;
					if ((traderControllerClass = enumerator.Current as TraderControllerClass) != null && traderControllerClass.ID == id)
					{
						return traderControllerClass;
					}
				}
			}
			return null;
		}

		// Token: 0x0600649D RID: 25757 RVA: 0x001DF270 File Offset: 0x001DD470
		public int CulledPlayersCount()
		{
			int num = 0;
			foreach (IPlayer player in this.RegisteredPlayers)
			{
				if (player != null)
				{
					ObservedPlayerView observedPlayerView;
					if ((observedPlayerView = player as ObservedPlayerView) == null)
					{
						Player player2;
						if ((player2 = player as Player) != null)
						{
							Player player3 = player2;
							num += (player3.IsVisible ? 1 : 0);
						}
					}
					else
					{
						ObservedPlayerView observedPlayerView2 = observedPlayerView;
						num += (observedPlayerView2.IsVisible ? 1 : 0);
					}
				}
			}
			return num;
		}

		// Token: 0x0600649E RID: 25758 RVA: 0x001DF304 File Offset: 0x001DD504
		public int TotalPlayersCountToCull()
		{
			int num = 0;
			using (List<IPlayer>.Enumerator enumerator = this.RegisteredPlayers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.IsYourPlayer)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x0600649F RID: 25759 RVA: 0x001DF360 File Offset: 0x001DD560
		public virtual ulong TotalOutgoingBytes
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x060064A0 RID: 25760 RVA: 0x001DF360 File Offset: 0x001DD560
		public virtual ulong TotalIngoingBytes
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x060064A1 RID: 25761 RVA: 0x001DF36C File Offset: 0x001DD56C
		public void OnSmokeGrenadesDeserialized(List<GStruct33> netGrenadeData)
		{
			foreach (GStruct33 gstruct in netGrenadeData)
			{
				SmokeGrenade smokeGrenade = this.gclass597_0.CreateStillSmokeGrenade(gstruct.Id, gstruct.Template, gstruct.Position, gstruct.Orientation, (float)gstruct.Time, (gstruct.PlatformId > -1) ? this.Platforms[(int)gstruct.PlatformId] : null);
				this.RegisterGrenade(smokeGrenade);
			}
		}

		// Token: 0x060064A2 RID: 25762 RVA: 0x001DF400 File Offset: 0x001DD600
		private void method_16(WorldInteractiveObject door, EDoorState stateBefore, EDoorState stateAfter)
		{
			if (stateAfter != EDoorState.Interacting)
			{
				if (stateAfter != EDoorState.Breaching)
				{
					this.list_3.Remove(door);
					return;
				}
			}
			this.list_3.Add(door);
		}

		// Token: 0x060064A3 RID: 25763 RVA: 0x001DF428 File Offset: 0x001DD628
		public int CanPlayerSeepThrough(Collider collider)
		{
			if (collider.gameObject.layer == LayerMaskClass.PlayerLayer)
			{
				using (List<IPlayer>.Enumerator enumerator = this.RegisteredPlayers.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.CharacterController.GetCollider() == collider)
						{
							return 0;
						}
					}
					return -1;
				}
				int num;
				return num;
			}
			if (collider.gameObject.layer == LayerMaskClass.DoorLayer)
			{
				for (int i = 0; i < this.list_3.Count; i++)
				{
					if (this.list_3[i].Collider == collider)
					{
						return 1;
					}
				}
			}
			return -1;
		}

		// Token: 0x060064A4 RID: 25764 RVA: 0x001DF4E4 File Offset: 0x001DD6E4
		public void RegisterBorderZones()
		{
			this.BorderZones = LocationScene.GetAllObjects<BorderZone>(false).ToArray<BorderZone>();
			for (int i = 0; i < this.BorderZones.Length; i++)
			{
				this.BorderZones[i].Id = i;
			}
			this.World_0.SubscribeToBorderZones(this.BorderZones);
		}

		// Token: 0x060064A5 RID: 25765 RVA: 0x00014C31 File Offset: 0x00012E31
		public void RegisterRestrictableZones()
		{
		}

		// Token: 0x060064A6 RID: 25766 RVA: 0x001DF534 File Offset: 0x001DD734
		public virtual void OnGameStarted()
		{
			Action action = this.action_1;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x060064A8 RID: 25768 RVA: 0x001DF6A5 File Offset: 0x001DD8A5
		[CompilerGenerated]
		private float method_17()
		{
			return this.DeltaTime;
		}

		// Token: 0x04005FAF RID: 24495
		[CompilerGenerated]
		private static Action action_0;

		// Token: 0x04005FB0 RID: 24496
		[CompilerGenerated]
		private ExfiltrationControllerClass gclass1161_0;

		// Token: 0x04005FB1 RID: 24497
		[CompilerGenerated]
		private GClass2747 gclass2747_0;

		// Token: 0x04005FB2 RID: 24498
		[CompilerGenerated]
		private string string_0;

		// Token: 0x04005FB3 RID: 24499
		public GameDateTime GameDateTime;

		// Token: 0x04005FB4 RID: 24500
		public GameWorldUnityTickListener UnityTickListener;

		// Token: 0x04005FB5 RID: 24501
		public bool SpeedLimitsEnabled;

		// Token: 0x04005FB6 RID: 24502
		public GClass1607.Config SpeedLimits = GClass1607.DefaultSpeedLimits;

		// Token: 0x04005FB7 RID: 24503
		public string CurrentProfileId;

		// Token: 0x04005FB8 RID: 24504
		[CompilerGenerated]
		private Action action_1;

		// Token: 0x04005FB9 RID: 24505
		[CompilerGenerated]
		private Action<IPlayer> action_2;

		// Token: 0x04005FBA RID: 24506
		private readonly GClass650 gclass650_0 = new GClass650();

		// Token: 0x04005FBB RID: 24507
		public AudioSourceCulling AudioSourceCulling;

		// Token: 0x04005FBC RID: 24508
		[CompilerGenerated]
		private GInterface305 ginterface305_0;

		// Token: 0x04005FBD RID: 24509
		public BallisticsCalculator _sharedBallisticsCalculator;

		// Token: 0x04005FBE RID: 24510
		private StashClass gclass2514_0;

		// Token: 0x04005FBF RID: 24511
		private GClass2318 gclass2318_0;

		// Token: 0x04005FC0 RID: 24512
		private TraderControllerClass gclass2569_0;

		// Token: 0x04005FC1 RID: 24513
		public readonly List<GInterface7> LootList = new List<GInterface7>(1000);

		// Token: 0x04005FC2 RID: 24514
		public readonly Dictionary<IItemOwner, GameWorld.GStruct112> ItemOwners = new Dictionary<IItemOwner, GameWorld.GStruct112>(100);

		// Token: 0x04005FC3 RID: 24515
		public readonly GClass644<int, LootItem> LootItems = new GClass644<int, LootItem>(1000);

		// Token: 0x04005FC4 RID: 24516
		public readonly Dictionary<int, ObservedCorpse> ObservedPlayersCorpes = new Dictionary<int, ObservedCorpse>(60);

		// Token: 0x04005FC5 RID: 24517
		public readonly List<LootItemPositionClass> AllLoot = new List<LootItemPositionClass>();

		// Token: 0x04005FC6 RID: 24518
		public readonly List<IPlayer> RegisteredPlayers = new List<IPlayer>(40);

		// Token: 0x04005FC7 RID: 24519
		private Dictionary<string, Player> dictionary_0 = new Dictionary<string, Player>();

		// Token: 0x04005FC8 RID: 24520
		public Dictionary<string, Player> allAlivePlayersByID = new Dictionary<string, Player>();

		// Token: 0x04005FC9 RID: 24521
		public List<Player> AllAlivePlayersList = new List<Player>();

		// Token: 0x04005FCA RID: 24522
		private Dictionary<string, GInterface80> dictionary_1 = new Dictionary<string, GInterface80>();

		// Token: 0x04005FCB RID: 24523
		private Dictionary<Collider, GInterface80> dictionary_2 = new Dictionary<Collider, GInterface80>();

		// Token: 0x04005FCC RID: 24524
		private Dictionary<string, GInterface80> dictionary_3 = new Dictionary<string, GInterface80>();

		// Token: 0x04005FCD RID: 24525
		public Dictionary<string, ObservedPlayerView> allObservedPlayersByID = new Dictionary<string, ObservedPlayerView>();

		// Token: 0x04005FCE RID: 24526
		public MovingPlatform.GClass2731[] PlatformAdapters = Array.Empty<MovingPlatform.GClass2731>();

		// Token: 0x04005FCF RID: 24527
		public BorderZone[] BorderZones;

		// Token: 0x04005FD0 RID: 24528
		private MovingPlatform[] movingPlatform_0;

		// Token: 0x04005FD1 RID: 24529
		public Player MainPlayer;

		// Token: 0x04005FD2 RID: 24530
		protected readonly GClass687 CompositeDisposable = new GClass687();

		// Token: 0x04005FD3 RID: 24531
		[CompilerGenerated]
		private readonly Dictionary<Collider, IPlayer> dictionary_4;

		// Token: 0x04005FD4 RID: 24532
		private readonly List<AmmoPoolObject> list_0 = new List<AmmoPoolObject>(100);

		// Token: 0x04005FD5 RID: 24533
		private readonly List<LootItemPositionClass> list_1 = new List<LootItemPositionClass>();

		// Token: 0x04005FD6 RID: 24534
		private static int int_0;

		// Token: 0x04005FD7 RID: 24535
		private static int int_1;

		// Token: 0x04005FD8 RID: 24536
		private static int int_2;

		// Token: 0x04005FD9 RID: 24537
		private static int int_3;

		// Token: 0x04005FDA RID: 24538
		public SpeakerManager SpeakerManager;

		// Token: 0x04005FDB RID: 24539
		private static int int_4;

		// Token: 0x04005FDC RID: 24540
		private EUpdateQueue eupdateQueue_0;

		// Token: 0x04005FDD RID: 24541
		public SynchronizableObjectLogicProcessorClass SynchronizableObjectLogicProcessor;

		// Token: 0x04005FDE RID: 24542
		public GClass533 MineManager;

		// Token: 0x04005FDF RID: 24543
		[CompilerGenerated]
		private Action<GInterface7> action_3;

		// Token: 0x04005FE0 RID: 24544
		protected readonly Dictionary<int, Turnable> Turnables = new Dictionary<int, Turnable>(512);

		// Token: 0x04005FE1 RID: 24545
		public readonly GClass644<int, WindowBreaker> Windows = new GClass644<int, WindowBreaker>(512);

		// Token: 0x04005FE2 RID: 24546
		public readonly GClass644<int, Throwable> Grenades = new GClass644<int, Throwable>(0);

		// Token: 0x04005FE3 RID: 24547
		public List<GStruct123> GrenadesCriticalStates = new List<GStruct123>();

		// Token: 0x04005FE4 RID: 24548
		private GClass597 gclass597_0;

		// Token: 0x04005FE5 RID: 24549
		private bool bool_0;

		// Token: 0x04005FE6 RID: 24550
		private DependencyGraph<IEasyBundle>.GClass3114 gclass3114_0;

		// Token: 0x04005FE7 RID: 24551
		public GClass520.GDelegate10 OnThrowItem;

		// Token: 0x04005FE8 RID: 24552
		public GClass520.GDelegate11 OnTakeItem;

		// Token: 0x04005FE9 RID: 24553
		private readonly List<GameObject> list_2 = new List<GameObject>(100);

		// Token: 0x04005FEA RID: 24554
		protected EffectsCommutator _effectsCommutator;

		// Token: 0x04005FEB RID: 24555
		private BallisticCollider ballisticCollider_0;

		// Token: 0x04005FEC RID: 24556
		internal World world_0;

		// Token: 0x04005FED RID: 24557
		private World world_1;

		// Token: 0x04005FEE RID: 24558
		protected PoolManager ObjectsFactory;

		// Token: 0x04005FEF RID: 24559
		private readonly Queue<byte[]> queue_0 = new Queue<byte[]>();

		// Token: 0x04005FF0 RID: 24560
		private Task task_0;

		// Token: 0x04005FF1 RID: 24561
		private List<WorldInteractiveObject> list_3 = new List<WorldInteractiveObject>();

		// Token: 0x02000FDC RID: 4060
		public struct GStruct112
		{
			// Token: 0x04005FF2 RID: 24562
			public Transform Transform;

			// Token: 0x04005FF3 RID: 24563
			public bool DoNotPerformPickUpValidation;

			// Token: 0x04005FF4 RID: 24564
			public IItemOwner ItemOwner;
		}

		// Token: 0x02000FDD RID: 4061
		public class GClass2995 : Error
		{
			// Token: 0x060064A9 RID: 25769 RVA: 0x001DF6AD File Offset: 0x001DD8AD
			public GClass2995(string itemOwnerId)
			{
				this.ItemOwnerId = itemOwnerId;
			}

			// Token: 0x060064AA RID: 25770 RVA: 0x001DF6BC File Offset: 0x001DD8BC
			public override string ToString()
			{
				return "Could not find item owner with id: " + this.ItemOwnerId;
			}

			// Token: 0x04005FF5 RID: 24565
			public readonly string ItemOwnerId;
		}

		// Token: 0x02000FDE RID: 4062
		public class GClass2996 : Error
		{
			// Token: 0x060064AB RID: 25771 RVA: 0x001DF6CE File Offset: 0x001DD8CE
			public GClass2996(string itemAddressId)
			{
				this.ItemAddressId = itemAddressId;
			}

			// Token: 0x060064AC RID: 25772 RVA: 0x001DF6DD File Offset: 0x001DD8DD
			public override string ToString()
			{
				return "Could not find address with id: " + this.ItemAddressId;
			}

			// Token: 0x04005FF6 RID: 24566
			public readonly string ItemAddressId;
		}

		// Token: 0x02000FDF RID: 4063
		public class GClass2997 : Error
		{
			// Token: 0x060064AD RID: 25773 RVA: 0x001DF6EF File Offset: 0x001DD8EF
			public GClass2997(string itemId)
			{
				this.ItemId = itemId;
			}

			// Token: 0x060064AE RID: 25774 RVA: 0x001DF6FE File Offset: 0x001DD8FE
			public override string ToString()
			{
				return "Could not find item with id: " + this.ItemId;
			}

			// Token: 0x04005FF7 RID: 24567
			public readonly string ItemId;
		}

		// Token: 0x02000FE0 RID: 4064
		public sealed class GClass2998 : Error
		{
			// Token: 0x060064AF RID: 25775 RVA: 0x001DF710 File Offset: 0x001DD910
			public GClass2998(Item item, Vector3 playerPosition, Vector3 itemPosition)
			{
				this.Item = item;
				this.PlayerPosition = playerPosition;
				this.ItemPosition = itemPosition;
			}

			// Token: 0x060064B0 RID: 25776 RVA: 0x001DF72D File Offset: 0x001DD92D
			public override string ToString()
			{
				return string.Format("{0} at {1} is too far away from {2}", this.Item, this.ItemPosition, this.PlayerPosition);
			}

			// Token: 0x04005FF8 RID: 24568
			public readonly Item Item;

			// Token: 0x04005FF9 RID: 24569
			public readonly Vector3 PlayerPosition;

			// Token: 0x04005FFA RID: 24570
			public readonly Vector3 ItemPosition;
		}

		// Token: 0x02000FE1 RID: 4065
		public sealed class GClass2999 : Error
		{
			// Token: 0x060064B1 RID: 25777 RVA: 0x001DF755 File Offset: 0x001DD955
			public GClass2999(Player currentPlayer, Item item, [CanBeNull] Player fromPlayer, [CanBeNull] Player toPlayer)
			{
				this.Item = item;
				this.CurrentPlayer = currentPlayer;
				this.FromPlayer = fromPlayer;
				this.ToPlayer = toPlayer;
				this.KnownDirection = true;
			}

			// Token: 0x060064B2 RID: 25778 RVA: 0x001DF781 File Offset: 0x001DD981
			public GClass2999(Player currentPlayer, Player anotherPlayer, Item item)
			{
				this.Item = item;
				this.CurrentPlayer = currentPlayer;
				this.ToPlayer = anotherPlayer;
				this.KnownDirection = false;
			}

			// Token: 0x060064B3 RID: 25779 RVA: 0x001DF7A8 File Offset: 0x001DD9A8
			public override string ToString()
			{
				if (!this.KnownDirection)
				{
					return string.Format("Player {0} attempts to manipulate with {1} in {2} inventory.", this.CurrentPlayer.FullIdInfo, this.Item, this.method_0(this.ToPlayer));
				}
				return string.Format("Player {0} transfers {1} from {2} to {3}.", new object[]
				{
					this.CurrentPlayer.FullIdInfo,
					this.Item,
					this.method_0(this.FromPlayer),
					this.method_0(this.ToPlayer)
				});
			}

			// Token: 0x060064B4 RID: 25780 RVA: 0x001DF82A File Offset: 0x001DDA2A
			[CompilerGenerated]
			private string method_0(Player player)
			{
				if (player == this.CurrentPlayer)
				{
					return "{SELF}";
				}
				if (!(player == null))
				{
					return "alive player " + player.FullIdInfo;
				}
				return "external container";
			}

			// Token: 0x04005FFB RID: 24571
			public readonly Item Item;

			// Token: 0x04005FFC RID: 24572
			public readonly Player CurrentPlayer;

			// Token: 0x04005FFD RID: 24573
			[CanBeNull]
			public readonly Player FromPlayer;

			// Token: 0x04005FFE RID: 24574
			[CanBeNull]
			public readonly Player ToPlayer;

			// Token: 0x04005FFF RID: 24575
			public readonly bool KnownDirection;
		}

		// Token: 0x02000FE2 RID: 4066
		public sealed class GClass3000 : Error
		{
			// Token: 0x060064B5 RID: 25781 RVA: 0x001DF85F File Offset: 0x001DDA5F
			public GClass3000(Player player)
			{
				this.Player = player;
			}

			// Token: 0x060064B6 RID: 25782 RVA: 0x001DF86E File Offset: 0x001DDA6E
			public override string ToString()
			{
				return "Player " + this.Player.FullIdInfo + " transfers his Equipment to another player.";
			}

			// Token: 0x04006000 RID: 24576
			public readonly Player Player;
		}

		// Token: 0x02000FE3 RID: 4067
		public sealed class GClass3001 : Error
		{
			// Token: 0x060064B7 RID: 25783 RVA: 0x001DF88A File Offset: 0x001DDA8A
			public GClass3001(Player player)
			{
				this.Player = player;
			}

			// Token: 0x060064B8 RID: 25784 RVA: 0x001DF899 File Offset: 0x001DDA99
			public override string ToString()
			{
				return "Player " + this.Player.FullIdInfo + " try to pick up OneOff break weapon.";
			}

			// Token: 0x04006001 RID: 24577
			public readonly Player Player;
		}

		// Token: 0x02000FE4 RID: 4068
		public class GClass3002 : Error
		{
			// Token: 0x060064B9 RID: 25785 RVA: 0x001DF8B5 File Offset: 0x001DDAB5
			public GClass3002(IItemOwner itemOwner, Item item, Vector3 ownerPosition, Vector3 itemPosition)
			{
				this.ItemOwner = itemOwner;
				this.Item = item;
				this.OwnerPosition = ownerPosition;
				this.ItemPosition = itemPosition;
			}

			// Token: 0x060064BA RID: 25786 RVA: 0x001DF8DC File Offset: 0x001DDADC
			public override string ToString()
			{
				return string.Concat(new object[] { this.Item, " at ", this.ItemPosition, " is too far away from ", this.ItemOwner, " at ", this.OwnerPosition });
			}

			// Token: 0x04006002 RID: 24578
			public readonly IItemOwner ItemOwner;

			// Token: 0x04006003 RID: 24579
			public readonly Item Item;

			// Token: 0x04006004 RID: 24580
			public readonly Vector3 OwnerPosition;

			// Token: 0x04006005 RID: 24581
			public readonly Vector3 ItemPosition;
		}

		// Token: 0x02000FE5 RID: 4069
		public class GClass3003 : Error
		{
			// Token: 0x060064BB RID: 25787 RVA: 0x001DF93A File Offset: 0x001DDB3A
			public GClass3003(Item item)
			{
				this.Item = item;
			}

			// Token: 0x060064BC RID: 25788 RVA: 0x001DF949 File Offset: 0x001DDB49
			public override string ToString()
			{
				return "Owner of " + this.Item + " is null";
			}

			// Token: 0x04006006 RID: 24582
			public readonly Item Item;
		}

		// Token: 0x02000FE6 RID: 4070
		[CompilerGenerated]
		[Serializable]
		private sealed class Class814
		{
			// Token: 0x060064BF RID: 25791 RVA: 0x001DF96C File Offset: 0x001DDB6C
			internal bool method_0(IPlayer x)
			{
				return x.HealthController.IsAlive;
			}

			// Token: 0x060064C0 RID: 25792 RVA: 0x001DF979 File Offset: 0x001DDB79
			internal ResourceKey method_1(string x)
			{
				return new ResourceKey
				{
					path = x
				};
			}

			// Token: 0x060064C1 RID: 25793 RVA: 0x0004B087 File Offset: 0x00049287
			internal bool method_2(GInterface20 x)
			{
				return x != null;
			}

			// Token: 0x060064C2 RID: 25794 RVA: 0x000CF26A File Offset: 0x000CD46A
			internal string method_3(Transform x)
			{
				return x.name;
			}

			// Token: 0x060064C3 RID: 25795 RVA: 0x001DF987 File Offset: 0x001DDB87
			internal void method_4(Player player)
			{
				if (player.UpdateQueue == EUpdateQueue.Update)
				{
					player.FixedUpdateTick();
					return;
				}
				if (player.UpdateQueue == EUpdateQueue.FixedUpdate)
				{
					player.UpdateTick();
				}
			}

			// Token: 0x060064C4 RID: 25796 RVA: 0x001DF9A7 File Offset: 0x001DDBA7
			internal void method_5(Player player)
			{
				if (player.UpdateQueue == EUpdateQueue.Update)
				{
					player.UpdateTick();
					return;
				}
				if (player.UpdateQueue == EUpdateQueue.FixedUpdate)
				{
					player.FixedUpdateTick();
				}
			}

			// Token: 0x060064C5 RID: 25797 RVA: 0x001DF9C7 File Offset: 0x001DDBC7
			internal void method_6(Player player)
			{
				player.AfterMainTick();
			}

			// Token: 0x060064C6 RID: 25798 RVA: 0x001DF9CF File Offset: 0x001DDBCF
			internal int method_7(LootItemPositionClass a, LootItemPositionClass b)
			{
				return string.Compare(a.Id, b.Id, StringComparison.Ordinal);
			}

			// Token: 0x060064C7 RID: 25799 RVA: 0x001C3A1B File Offset: 0x001C1C1B
			internal string method_8(Item x)
			{
				return x.TemplateId;
			}

			// Token: 0x060064C8 RID: 25800 RVA: 0x001DF9E3 File Offset: 0x001DDBE3
			internal bool method_9(QuestClass quest)
			{
				return quest.QuestStatus == EQuestStatus.Started;
			}

			// Token: 0x060064C9 RID: 25801 RVA: 0x001DF9EE File Offset: 0x001DDBEE
			internal Item method_10([TupleElementNames(new string[] { "item", "data" })] ValueTuple<Item, GameWorld.GStruct112> e)
			{
				return e.Item1;
			}

			// Token: 0x04006007 RID: 24583
			public static readonly GameWorld.Class814 class814_0 = new GameWorld.Class814();

			// Token: 0x04006008 RID: 24584
			public static Func<IPlayer, bool> func_0;

			// Token: 0x04006009 RID: 24585
			public static Func<string, ResourceKey> func_1;

			// Token: 0x0400600A RID: 24586
			public static Func<GInterface20, bool> func_2;

			// Token: 0x0400600B RID: 24587
			public static Func<Transform, string> func_3;

			// Token: 0x0400600C RID: 24588
			public static Comparison<LootItemPositionClass> comparison_0;

			// Token: 0x0400600D RID: 24589
			public static Func<Item, string> func_4;

			// Token: 0x0400600E RID: 24590
			public static Func<QuestClass, bool> func_5;

			// Token: 0x0400600F RID: 24591
			[TupleElementNames(new string[] { "item", "data" })]
			public static Func<ValueTuple<Item, GameWorld.GStruct112>, Item> func_6;
		}

		// Token: 0x02000FE9 RID: 4073
		[CompilerGenerated]
		private sealed class Class815
		{
			// Token: 0x060064CF RID: 25807 RVA: 0x001E0022 File Offset: 0x001DE222
			internal bool method_0(LootItem x)
			{
				return x.ItemId.Equals(this.id);
			}

			// Token: 0x0400601E RID: 24606
			public string id;
		}

		// Token: 0x02000FEA RID: 4074
		[CompilerGenerated]
		private sealed class Class816
		{
			// Token: 0x060064D1 RID: 25809 RVA: 0x001E0035 File Offset: 0x001DE235
			internal bool method_0(GInterface20 x)
			{
				return x.Id == this.lootId;
			}

			// Token: 0x0400601F RID: 24607
			public string lootId;
		}

		// Token: 0x02000FEB RID: 4075
		[CompilerGenerated]
		private sealed class Class817
		{
			// Token: 0x060064D3 RID: 25811 RVA: 0x001E0048 File Offset: 0x001DE248
			internal void method_0(LootableContainer container)
			{
				if (!container.GameObjectsToDestroy.IsNullOrEmpty<GameObject>())
				{
					using (List<GameObject>.Enumerator enumerator = container.GameObjectsToDestroy.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							GameObject gameObject = enumerator.Current;
							this.gameWorld_0.list_2.Add(gameObject);
							gameObject.SetActive(false);
						}
						return;
					}
				}
				Transform parent = container.transform.parent;
				this.gameWorld_0.list_2.Add(parent.gameObject);
				parent.gameObject.SetActive(false);
			}

			// Token: 0x060064D4 RID: 25812 RVA: 0x001E00E8 File Offset: 0x001DE2E8
			internal bool method_1(LootableContainer x)
			{
				return x.Id.Equals(this.id);
			}

			// Token: 0x04006020 RID: 24608
			public GameWorld gameWorld_0;

			// Token: 0x04006021 RID: 24609
			public string id;
		}

		// Token: 0x02000FEC RID: 4076
		[CompilerGenerated]
		private sealed class Class818
		{
			// Token: 0x060064D6 RID: 25814 RVA: 0x001E00FB File Offset: 0x001DE2FB
			internal bool method_0(LootItemPositionClass lootItem)
			{
				return lootItem.Id != this.staticLootSpawn.Id;
			}

			// Token: 0x04006022 RID: 24610
			public GInterface20 staticLootSpawn;
		}

		// Token: 0x02000FEF RID: 4079
		[CompilerGenerated]
		private sealed class Class820
		{
			// Token: 0x060064E2 RID: 25826 RVA: 0x001E02E4 File Offset: 0x001DE4E4
			internal void method_0()
			{
				using (MemoryStream memoryStream = new MemoryStream(SimpleZlib.DecompressToBytes(this.bytes)))
				{
					using (BinaryReader binaryReader = new BinaryReader(memoryStream))
					{
						this.lootItem = GClass1413.DeserializeJsonLootItem(Singleton<ItemFactory>.Instance, new Dictionary<string, Item>(), binaryReader.ReadPolymorph<GClass1410>());
					}
				}
			}

			// Token: 0x0400602C RID: 24620
			public byte[] bytes;

			// Token: 0x0400602D RID: 24621
			public LootItemPositionClass lootItem;
		}

		// Token: 0x02000FF1 RID: 4081
		[CompilerGenerated]
		private sealed class Class821
		{
			// Token: 0x060064E6 RID: 25830 RVA: 0x001E051E File Offset: 0x001DE71E
			internal bool method_0(StationaryWeapon x)
			{
				return x.Id == this.id;
			}

			// Token: 0x04006034 RID: 24628
			public string id;
		}

		// Token: 0x02000FF2 RID: 4082
		[CompilerGenerated]
		private sealed class Class822
		{
			// Token: 0x060064E8 RID: 25832 RVA: 0x001E0531 File Offset: 0x001DE731
			internal bool method_0(StationaryWeapon x)
			{
				return x.Item.Id == this.itemId;
			}

			// Token: 0x04006035 RID: 24629
			public string itemId;
		}

		// Token: 0x02000FF3 RID: 4083
		[CompilerGenerated]
		private sealed class Class823
		{
			// Token: 0x060064EA RID: 25834 RVA: 0x001E054C File Offset: 0x001DE74C
			internal byte[] method_0()
			{
				byte[] array2;
				using (MemoryStream memoryStream = new MemoryStream())
				{
					using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
					{
						binaryWriter.WritePolymorph(GClass1413.SerializeJsonLootItem(this.jsonLootItem));
						byte[] array = memoryStream.ToArray();
						array2 = SimpleZlib.CompressToBytes(array, array.Length, 9);
					}
				}
				return array2;
			}

			// Token: 0x04006036 RID: 24630
			public LootItemPositionClass jsonLootItem;
		}

		// Token: 0x02000FF5 RID: 4085
		[CompilerGenerated]
		private sealed class Class824
		{
			// Token: 0x060064EE RID: 25838 RVA: 0x001E09A2 File Offset: 0x001DEBA2
			internal bool method_0(KeyValuePair<IItemOwner, GameWorld.GStruct112> x)
			{
				return x.Key.ID == this.ownerId;
			}

			// Token: 0x0400603C RID: 24636
			public string ownerId;
		}
	}
}

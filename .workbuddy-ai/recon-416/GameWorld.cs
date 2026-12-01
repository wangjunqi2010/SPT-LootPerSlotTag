using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Audio.RadioSystem;
using Comfort.Common;
using CommonAssets.Scripts.ArtilleryShelling.Client;
using CommonAssets.Scripts.Game;
using Diz.DependencyManager;
using Diz.Jobs;
using Diz.LanguageExtensions;
using Diz.Resources;
using EFT.AssetsManager;
using EFT.Ballistics;
using EFT.BufferZone;
using EFT.CameraControl;
using EFT.DataProviding;
using EFT.Game.Spawning;
using EFT.GameRandoms;
using EFT.GameTriggers;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.MovingPlatforms;
using EFT.NextObservedPlayer;
using EFT.Quests;
using EFT.SynchronizableObjects;
using EFT.UnityProfilerWrapper;
using EFT.Utilities;
using EFT.Vehicle;
using JetBrains.Annotations;
using JsonType;
using Mirror;
using Systems.Effects;
using UnityEngine;

namespace EFT
{
	// Token: 0x02000F4C RID: 3916
	[ScriptOrder(-2000)]
	public abstract class GameWorld : MonoBehaviour, IGameLevel, IPlayersCollection, IEnumerable<IPlayer>, IEnumerable, IDisposable, ISyncEnvironment
	{
		// Token: 0x06007AEE RID: 31470 RVA: 0x00466370 File Offset: 0x00464570
		public static TGameWorld Create<TGameWorld>(GameObject gameObject, ObjectsFactory objectsFactory, EUpdateQueue updateQueue, MongoID? currentProfileId) where TGameWorld : GameWorld
		{
			TGameWorld tgameWorld = gameObject.AddComponent<TGameWorld>();
			tgameWorld.ObjectsFactory = objectsFactory;
			tgameWorld._updateQueue = updateQueue;
			tgameWorld.SpeakerManager = gameObject.AddComponent<SpeakerManager>();
			tgameWorld.ExfiltrationController = new ExfiltrationController();
			tgameWorld.BufferZoneController = new BufferZoneController();
			tgameWorld.CurrentProfileId = currentProfileId;
			tgameWorld.UnityTickListener = GameWorldUnityTickListener.Create(gameObject, tgameWorld);
			tgameWorld.AudioSourceCulling = gameObject.GetOrAddComponent<AudioSourceCulling>();
			return tgameWorld;
		}

		// Token: 0x140001A2 RID: 418
		// (add) Token: 0x06007AEF RID: 31471 RVA: 0x00466404 File Offset: 0x00464604
		// (remove) Token: 0x06007AF0 RID: 31472 RVA: 0x00466438 File Offset: 0x00464638
		public static event Action OnDispose
		{
			[CompilerGenerated]
			add
			{
				Action action = GameWorld._onDispose;
				Action action2;
				do
				{
					action2 = action;
					Action action3 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref GameWorld._onDispose, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = GameWorld._onDispose;
				Action action2;
				do
				{
					action2 = action;
					Action action3 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref GameWorld._onDispose, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x170011DD RID: 4573
		// (get) Token: 0x06007AF1 RID: 31473 RVA: 0x001CA57A File Offset: 0x001C877A
		// (set) Token: 0x06007AF2 RID: 31474 RVA: 0x001CA582 File Offset: 0x001C8782
		[CanBeNull]
		public TransitController TransitController { get; set; }

		// Token: 0x170011DE RID: 4574
		// (get) Token: 0x06007AF3 RID: 31475 RVA: 0x001CA58B File Offset: 0x001C878B
		// (set) Token: 0x06007AF4 RID: 31476 RVA: 0x001CA593 File Offset: 0x001C8793
		[CanBeNull]
		public RunddansController RunddansController { get; set; }

		// Token: 0x170011DF RID: 4575
		// (get) Token: 0x06007AF5 RID: 31477 RVA: 0x001CA59C File Offset: 0x001C879C
		// (set) Token: 0x06007AF6 RID: 31478 RVA: 0x001CA5A4 File Offset: 0x001C87A4
		public ExfiltrationController ExfiltrationController { get; set; }

		// Token: 0x170011E0 RID: 4576
		// (get) Token: 0x06007AF7 RID: 31479 RVA: 0x001CA5AD File Offset: 0x001C87AD
		// (set) Token: 0x06007AF8 RID: 31480 RVA: 0x001CA5B5 File Offset: 0x001C87B5
		public BufferZoneController BufferZoneController { get; set; }

		// Token: 0x170011E1 RID: 4577
		// (get) Token: 0x06007AF9 RID: 31481 RVA: 0x001CA5BE File Offset: 0x001C87BE
		// (set) Token: 0x06007AFA RID: 31482 RVA: 0x001CA5C6 File Offset: 0x001C87C6
		public HalloweenEventController HalloweenEventController { get; set; }

		// Token: 0x170011E2 RID: 4578
		// (get) Token: 0x06007AFB RID: 31483 RVA: 0x001CA5CF File Offset: 0x001C87CF
		// (set) Token: 0x06007AFC RID: 31484 RVA: 0x001CA5D7 File Offset: 0x001C87D7
		public ISeasonsController SeasonsController { get; set; }

		// Token: 0x170011E3 RID: 4579
		// (get) Token: 0x06007AFD RID: 31485 RVA: 0x001CA5E0 File Offset: 0x001C87E0
		// (set) Token: 0x06007AFE RID: 31486 RVA: 0x001CA5E8 File Offset: 0x001C87E8
		public BtrController BtrController { get; set; }

		// Token: 0x170011E4 RID: 4580
		// (get) Token: 0x06007AFF RID: 31487 RVA: 0x001CA5F1 File Offset: 0x001C87F1
		// (set) Token: 0x06007B00 RID: 31488 RVA: 0x001CA5F9 File Offset: 0x001C87F9
		public TriggersModule TriggersModule { get; set; }

		// Token: 0x170011E5 RID: 4581
		// (get) Token: 0x06007B01 RID: 31489 RVA: 0x001CA602 File Offset: 0x001C8802
		// (set) Token: 0x06007B02 RID: 31490 RVA: 0x001CA60A File Offset: 0x001C880A
		public TriggersEmitter TriggersEmitter { get; set; }

		// Token: 0x170011E6 RID: 4582
		// (get) Token: 0x06007B03 RID: 31491 RVA: 0x001CA613 File Offset: 0x001C8813
		// (set) Token: 0x06007B04 RID: 31492 RVA: 0x001CA61B File Offset: 0x001C881B
		public SyncModule SyncModule { get; set; }

		// Token: 0x170011E7 RID: 4583
		// (get) Token: 0x06007B05 RID: 31493 RVA: 0x001CA624 File Offset: 0x001C8824
		// (set) Token: 0x06007B06 RID: 31494 RVA: 0x001CA62C File Offset: 0x001C882C
		public ArtilleryShellingControllerServer ServerShellingController { get; set; }

		// Token: 0x170011E8 RID: 4584
		// (get) Token: 0x06007B07 RID: 31495 RVA: 0x001CA635 File Offset: 0x001C8835
		// (set) Token: 0x06007B08 RID: 31496 RVA: 0x001CA63D File Offset: 0x001C883D
		public ArtilleryShellingControllerClient ClientShellingController { get; set; }

		// Token: 0x170011E9 RID: 4585
		// (get) Token: 0x06007B09 RID: 31497 RVA: 0x001CA646 File Offset: 0x001C8846
		// (set) Token: 0x06007B0A RID: 31498 RVA: 0x001CA64E File Offset: 0x001C884E
		public ClientBroadcastSyncController ClientBroadcastSyncController { get; set; }

		// Token: 0x170011EA RID: 4586
		// (get) Token: 0x06007B0B RID: 31499 RVA: 0x001CA657 File Offset: 0x001C8857
		// (set) Token: 0x06007B0C RID: 31500 RVA: 0x001CA65F File Offset: 0x001C885F
		public string LocationId { get; set; }

		// Token: 0x140001A3 RID: 419
		// (add) Token: 0x06007B0D RID: 31501 RVA: 0x0046646C File Offset: 0x0046466C
		// (remove) Token: 0x06007B0E RID: 31502 RVA: 0x004664A4 File Offset: 0x004646A4
		public event Action AfterGameStarted
		{
			[CompilerGenerated]
			add
			{
				Action action = this._afterGameStarted;
				Action action2;
				do
				{
					action2 = action;
					Action action3 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this._afterGameStarted, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this._afterGameStarted;
				Action action2;
				do
				{
					action2 = action;
					Action action3 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this._afterGameStarted, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x140001A4 RID: 420
		// (add) Token: 0x06007B0F RID: 31503 RVA: 0x004664DC File Offset: 0x004646DC
		// (remove) Token: 0x06007B10 RID: 31504 RVA: 0x00466514 File Offset: 0x00464714
		public event Action<IPlayer> OnPersonAdd
		{
			[CompilerGenerated]
			add
			{
				Action<IPlayer> action = this._onPersonAdd;
				Action<IPlayer> action2;
				do
				{
					action2 = action;
					Action<IPlayer> action3 = (Action<IPlayer>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<IPlayer>>(ref this._onPersonAdd, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<IPlayer> action = this._onPersonAdd;
				Action<IPlayer> action2;
				do
				{
					action2 = action;
					Action<IPlayer> action3 = (Action<IPlayer>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<IPlayer>>(ref this._onPersonAdd, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x140001A5 RID: 421
		// (add) Token: 0x06007B11 RID: 31505 RVA: 0x0046654C File Offset: 0x0046474C
		// (remove) Token: 0x06007B12 RID: 31506 RVA: 0x00466584 File Offset: 0x00464784
		public event Action<float> OnBeforeWorldTick
		{
			[CompilerGenerated]
			add
			{
				Action<float> action = this._onBeforeWorldTick;
				Action<float> action2;
				do
				{
					action2 = action;
					Action<float> action3 = (Action<float>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<float>>(ref this._onBeforeWorldTick, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<float> action = this._onBeforeWorldTick;
				Action<float> action2;
				do
				{
					action2 = action;
					Action<float> action3 = (Action<float>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<float>>(ref this._onBeforeWorldTick, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x140001A6 RID: 422
		// (add) Token: 0x06007B13 RID: 31507 RVA: 0x004665BC File Offset: 0x004647BC
		// (remove) Token: 0x06007B14 RID: 31508 RVA: 0x004665F4 File Offset: 0x004647F4
		public event Action<float> OnLateUpdate
		{
			[CompilerGenerated]
			add
			{
				Action<float> action = this._onLateUpdate;
				Action<float> action2;
				do
				{
					action2 = action;
					Action<float> action3 = (Action<float>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<float>>(ref this._onLateUpdate, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<float> action = this._onLateUpdate;
				Action<float> action2;
				do
				{
					action2 = action;
					Action<float> action3 = (Action<float>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<float>>(ref this._onLateUpdate, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x170011EB RID: 4587
		// (get) Token: 0x06007B15 RID: 31509 RVA: 0x0046662C File Offset: 0x0046482C
		public float DeltaTime
		{
			get
			{
				float num = this._hardwareTime.DeltaTime;
				if (num > 1f)
				{
					num = 1f;
				}
				return num;
			}
		}

		// Token: 0x170011EC RID: 4588
		// (get) Token: 0x06007B16 RID: 31510 RVA: 0x001CA668 File Offset: 0x001C8868
		// (set) Token: 0x06007B17 RID: 31511 RVA: 0x001CA670 File Offset: 0x001C8870
		public IBallisticsCalculator ClientBallisticCalculator { get; set; }

		// Token: 0x170011ED RID: 4589
		// (get) Token: 0x06007B18 RID: 31512 RVA: 0x001CA679 File Offset: 0x001C8879
		// (set) Token: 0x06007B19 RID: 31513 RVA: 0x001CA681 File Offset: 0x001C8881
		public IBallisticsCalculator SharedBallisticsCalculator
		{
			get
			{
				return this._sharedBallisticsCalculator;
			}
			set
			{
				this._sharedBallisticsCalculator = value as BallisticsCalculator;
			}
		}

		// Token: 0x170011EE RID: 4590
		// (get) Token: 0x06007B1A RID: 31514 RVA: 0x001CA68F File Offset: 0x001C888F
		public IEnumerable<Player> AllPlayersEverExisted
		{
			get
			{
				return this._allPlayersEverExisted.Values;
			}
		}

		// Token: 0x06007B1B RID: 31515 RVA: 0x00466654 File Offset: 0x00464854
		public Player GetEverExistedPlayerByID(string profileID)
		{
			Player player;
			if (this._allPlayersEverExisted.TryGetValue(profileID, out player))
			{
				return player;
			}
			return null;
		}

		// Token: 0x06007B1C RID: 31516 RVA: 0x00466674 File Offset: 0x00464874
		public ObservedPlayerView GetObservedPlayerByProfileID(string profileID)
		{
			ObservedPlayerView observedPlayerView;
			if (this.allObservedPlayersByID.TryGetValue(profileID, out observedPlayerView))
			{
				return observedPlayerView;
			}
			return null;
		}

		// Token: 0x06007B1D RID: 31517 RVA: 0x00466694 File Offset: 0x00464894
		public bool TryGetObservedPlayer(int id, out ObservedPlayerView observedPlayer)
		{
			foreach (KeyValuePair<string, ObservedPlayerView> keyValuePair in this.allObservedPlayersByID)
			{
				string text;
				ObservedPlayerView observedPlayerView;
				keyValuePair.Deconstruct(out text, out observedPlayerView);
				ObservedPlayerView observedPlayerView2 = observedPlayerView;
				if (observedPlayerView2.Id == id)
				{
					observedPlayer = observedPlayerView2;
					return true;
				}
			}
			observedPlayer = null;
			return false;
		}

		// Token: 0x06007B1E RID: 31518 RVA: 0x0046670C File Offset: 0x0046490C
		public bool TryGetAlivePlayer(int id, out Player alivePlayer)
		{
			foreach (KeyValuePair<string, Player> keyValuePair in this.allAlivePlayersByID)
			{
				string text;
				Player player;
				keyValuePair.Deconstruct(out text, out player);
				Player player2 = player;
				if (player2.Id == id)
				{
					alivePlayer = player2;
					return true;
				}
			}
			alivePlayer = null;
			return false;
		}

		// Token: 0x06007B1F RID: 31519 RVA: 0x00466784 File Offset: 0x00464984
		public void FillLampControllers()
		{
			this._lampControllers.Clear();
			foreach (LampController lampController in LocationScene.GetAllObjects<LampController>(false))
			{
				this._lampControllers[lampController.Id] = lampController;
			}
			foreach (ControlledLampGroup controlledLampGroup in LocationScene.GetAllObjects<ControlledLampGroup>(false))
			{
				this._lampGroups[controlledLampGroup.ID] = controlledLampGroup;
			}
		}

		// Token: 0x06007B20 RID: 31520 RVA: 0x00466830 File Offset: 0x00464A30
		public bool TryGetAlivePlayerByID(int id, out IPlayer player)
		{
			foreach (KeyValuePair<string, IObserverToPlayerBridge> keyValuePair in this.AllAlivePlayerBridges)
			{
				string text;
				IObserverToPlayerBridge observerToPlayerBridge;
				keyValuePair.Deconstruct(out text, out observerToPlayerBridge);
				IObserverToPlayerBridge observerToPlayerBridge2 = observerToPlayerBridge;
				if (observerToPlayerBridge2.iPlayer.Id == id)
				{
					player = observerToPlayerBridge2.iPlayer;
					return true;
				}
			}
			player = null;
			return false;
		}

		// Token: 0x06007B21 RID: 31521 RVA: 0x001CA69C File Offset: 0x001C889C
		public virtual SynchronizableObjectLogicProcessor SyncObjectProcessorFactory()
		{
			return new SynchronizableObjectLogicProcessor();
		}

		// Token: 0x06007B22 RID: 31522 RVA: 0x004668B0 File Offset: 0x00464AB0
		public IObserverToPlayerBridge GetEverExistedBridgeByProfileID(string profileID)
		{
			if (profileID == null)
			{
				return null;
			}
			IObserverToPlayerBridge observerToPlayerBridge;
			if (this.AllPlayerBridgesEverExisted.TryGetValue(profileID, out observerToPlayerBridge))
			{
				return observerToPlayerBridge;
			}
			return null;
		}

		// Token: 0x06007B23 RID: 31523 RVA: 0x004668D8 File Offset: 0x00464AD8
		public IObserverToPlayerBridge GetAlivePlayerBridgeByProfileID(string profileID)
		{
			if (profileID == null)
			{
				return null;
			}
			IObserverToPlayerBridge observerToPlayerBridge;
			if (this.AllAlivePlayerBridges.TryGetValue(profileID, out observerToPlayerBridge))
			{
				return observerToPlayerBridge;
			}
			return null;
		}

		// Token: 0x06007B24 RID: 31524 RVA: 0x00466900 File Offset: 0x00464B00
		public IObserverToPlayerBridge GetAlivePlayerBridgeByCollider(Collider col)
		{
			IObserverToPlayerBridge observerToPlayerBridge;
			if (this.AllAlivePlayerBridgesByCollider.TryGetValue(col, out observerToPlayerBridge))
			{
				return observerToPlayerBridge;
			}
			return null;
		}

		// Token: 0x06007B25 RID: 31525 RVA: 0x00466920 File Offset: 0x00464B20
		public Player GetAlivePlayerByProfileID(string profileID)
		{
			Player player;
			if (this.allAlivePlayersByID.TryGetValue(profileID, out player))
			{
				return player;
			}
			return null;
		}

		// Token: 0x170011EF RID: 4591
		// (get) Token: 0x06007B26 RID: 31526 RVA: 0x00466940 File Offset: 0x00464B40
		// (set) Token: 0x06007B27 RID: 31527 RVA: 0x001CA6A3 File Offset: 0x001C88A3
		public MovingPlatform[] Platforms
		{
			get
			{
				MovingPlatform[] array;
				if ((array = this._platforms) == null)
				{
					array = (this._platforms = LocationScene.GetAllObjectsAndWhenISayAllIActuallyMeanIt<MovingPlatform>().ToArray<MovingPlatform>());
				}
				return array;
			}
			set
			{
				this._platforms = value;
			}
		}

		// Token: 0x06007B28 RID: 31528 RVA: 0x001CA6AC File Offset: 0x001C88AC
		public IEnumerator<IPlayer> GetEnumerator()
		{
			return this.RegisteredPlayers.Where<IPlayer>(new Func<IPlayer, bool>(GameWorld.CG_Class1111.CG_Class1111.method_0)).GetEnumerator();
		}

		// Token: 0x06007B29 RID: 31529 RVA: 0x001CA6DD File Offset: 0x001C88DD
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170011F0 RID: 4592
		// (get) Token: 0x06007B2A RID: 31530 RVA: 0x001CA6E5 File Offset: 0x001C88E5
		public Dictionary<Collider, IPlayer> PlayersColliders { get; } = new Dictionary<Collider, IPlayer>(40);

		// Token: 0x170011F1 RID: 4593
		// (get) Token: 0x06007B2B RID: 31531 RVA: 0x001CA6ED File Offset: 0x001C88ED
		public static int InteractiveLootMaskWPlayer
		{
			get
			{
				return GameWorld._interactiveLootMaskWPlayer;
			}
		}

		// Token: 0x170011F2 RID: 4594
		// (get) Token: 0x06007B2C RID: 31532 RVA: 0x001CA6F4 File Offset: 0x001C88F4
		public static int LootMaskObstruction
		{
			get
			{
				return GameWorld._lootMaskObstruction;
			}
		}

		// Token: 0x170011F3 RID: 4595
		// (get) Token: 0x06007B2D RID: 31533 RVA: 0x001CA6FB File Offset: 0x001C88FB
		// (set) Token: 0x06007B2E RID: 31534 RVA: 0x001CA703 File Offset: 0x001C8903
		public SynchronizableObjectLogicProcessor SynchronizableObjectLogicProcessor { get; set; }

		// Token: 0x170011F4 RID: 4596
		// (get) Token: 0x06007B2F RID: 31535 RVA: 0x001CA70C File Offset: 0x001C890C
		public EUpdateQueue UpdateQueue
		{
			get
			{
				return this._updateQueue;
			}
		}

		// Token: 0x140001A7 RID: 423
		// (add) Token: 0x06007B30 RID: 31536 RVA: 0x0046696C File Offset: 0x00464B6C
		// (remove) Token: 0x06007B31 RID: 31537 RVA: 0x004669A4 File Offset: 0x00464BA4
		public event Action<IKillable> OnLootItemDestroyed
		{
			[CompilerGenerated]
			add
			{
				Action<IKillable> action = this._onLootItemDestroyed;
				Action<IKillable> action2;
				do
				{
					action2 = action;
					Action<IKillable> action3 = (Action<IKillable>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<IKillable>>(ref this._onLootItemDestroyed, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<IKillable> action = this._onLootItemDestroyed;
				Action<IKillable> action2;
				do
				{
					action2 = action;
					Action<IKillable> action3 = (Action<IKillable>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<IKillable>>(ref this._onLootItemDestroyed, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x170011F5 RID: 4597
		// (get) Token: 0x06007B32 RID: 31538 RVA: 0x001CA714 File Offset: 0x001C8914
		public GrenadeFactory GrenadeFactory
		{
			get
			{
				return this._grenadeFactory;
			}
		}

		// Token: 0x170011F6 RID: 4598
		// (get) Token: 0x06007B33 RID: 31539 RVA: 0x001CA71C File Offset: 0x001C891C
		public BaseRestrictableZone[] RestrictableZones
		{
			get
			{
				return this._restrictableZones;
			}
		}

		// Token: 0x06007B34 RID: 31540 RVA: 0x004669DC File Offset: 0x00464BDC
		[CanBeNull]
		public MovingPlatform GetPlatformAtPosition(Vector3 position)
		{
			foreach (MovingPlatform movingPlatform in this.Platforms)
			{
				if (movingPlatform.Area != null && movingPlatform.Area.ContainsPointConsiderCenter(position))
				{
					return movingPlatform;
				}
			}
			return null;
		}

		// Token: 0x06007B35 RID: 31541 RVA: 0x00466A24 File Offset: 0x00464C24
		public void BoardIfOnPlatform(MovingPlatform.IPlatformTransportee transportee, Vector3 position)
		{
			MovingPlatform platformAtPosition = this.GetPlatformAtPosition(position);
			if (platformAtPosition)
			{
				transportee.Board(platformAtPosition);
			}
		}

		// Token: 0x06007B36 RID: 31542 RVA: 0x00466A48 File Offset: 0x00464C48
		public AmmoPoolObject SpawnShellInTheWorld(ref AmmoPoolObject shell)
		{
			AmmoPoolObject ammoPoolObject = shell;
			shell = null;
			this._ammoShells.Add(ammoPoolObject);
			return ammoPoolObject;
		}

		// Token: 0x170011F7 RID: 4599
		// (get) Token: 0x06007B37 RID: 31543 RVA: 0x00466A68 File Offset: 0x00464C68
		public World World
		{
			get
			{
				World world;
				if ((world = this._world) == null)
				{
					world = (this._world = base.GetComponent<World>());
				}
				return world;
			}
		}

		// Token: 0x06007B38 RID: 31544 RVA: 0x001CA724 File Offset: 0x001C8924
		IBallisticsCalculator IGameLevel.CreateBallisticCalculator(int seed)
		{
			return this.SharedBallisticsCalculator;
		}

		// Token: 0x06007B39 RID: 31545 RVA: 0x001CA72C File Offset: 0x001C892C
		public void RemoveBallisticCalculator(Item weapon)
		{
		}

		// Token: 0x06007B3A RID: 31546 RVA: 0x001CA72E File Offset: 0x001C892E
		public IBallisticsCalculator CreateClientBallisticsCalculator()
		{
			if (this.ClientBallisticCalculator == null)
			{
				this.ClientBallisticCalculator = BallisticsCalculator.Create(base.gameObject, 0, new ShotDelegate(this.ShotDelegate), true);
			}
			return this.ClientBallisticCalculator;
		}

		// Token: 0x06007B3B RID: 31547 RVA: 0x001CA75E File Offset: 0x001C895E
		public void RemoveClientBallisticsCalculator()
		{
		}

		// Token: 0x06007B3C RID: 31548 RVA: 0x00466A90 File Offset: 0x00464C90
		public void RegisterGrenade(Throwable grenade)
		{
			this.AddNewGrenade(grenade);
			try
			{
				this.Grenades.Add(grenade.Id, grenade);
				grenade.DestroyEvent += this.UnregisterGrenade;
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

		// Token: 0x06007B3D RID: 31549 RVA: 0x001CA760 File Offset: 0x001C8960
		public void AddNewGrenade(Throwable grenade)
		{
			grenade.DestroyEvent -= this.UnregisterGrenade;
			this.GrenadeDestroyEvent(grenade);
			this.Grenades.Remove(grenade.Id);
		}

		// Token: 0x06007B3E RID: 31550 RVA: 0x00466B28 File Offset: 0x00464D28
		public void UnregisterGrenade(string id)
		{
			int stableHashCode = id.GetStableHashCode();
			if (!this.Grenades.ContainsKey(stableHashCode))
			{
				return;
			}
			this.Grenades.Remove(stableHashCode);
		}

		// Token: 0x06007B3F RID: 31551 RVA: 0x001CA78D File Offset: 0x001C898D
		public void UnregisterGrenade(Throwable grenade)
		{
			this.AddNewGrenade(grenade);
		}

		// Token: 0x06007B40 RID: 31552 RVA: 0x00466B58 File Offset: 0x00464D58
		public void GrenadeDestroyEvent(Throwable grenade)
		{
			if (grenade.HasNetData)
			{
				GrenadeSyncPacket netPacket = grenade.GetNetPacket();
				this.GrenadesCriticalStates.Add(netPacket);
			}
		}

		// Token: 0x06007B41 RID: 31553 RVA: 0x00466B80 File Offset: 0x00464D80
		public virtual void Awake()
		{
			Grenade.GrenadeRandoms = new PrecalculatedRandoms(128, 1337);
			this._grenadeFactory = this.CreateGrenadeFactory();
			foreach (WorldInteractiveObject worldInteractiveObject in LocationScene.GetAllObjects<WorldInteractiveObject>(false))
			{
				worldInteractiveObject.OnDoorStateChanged += this.WorldInteractiveObjectOnDoorStateChanged;
			}
		}

		// Token: 0x06007B42 RID: 31554 RVA: 0x001CA796 File Offset: 0x001C8996
		public virtual GrenadeFactory CreateGrenadeFactory()
		{
			return new GrenadeFactory();
		}

		// Token: 0x06007B43 RID: 31555 RVA: 0x001CA79D File Offset: 0x001C899D
		public virtual void ConnectWithNetworkWorld(World world)
		{
			this.NetworkWorld = world;
			this.ExfiltrationController.StatusChanged += this.NetworkWorld.OnExfiltrationPointUpdate;
		}

		// Token: 0x06007B44 RID: 31556 RVA: 0x00466BF8 File Offset: 0x00464DF8
		public void RegisterInteractiveObject(Turnable t)
		{
			if (!this.Turnables.ContainsKey(t.NetId))
			{
				this.Turnables.Add(t.NetId, t);
				return;
			}
			Debug.LogError(string.Format("Already registered object - Turnable.NetId:{0} {1}", t.NetId, t.gameObject.name));
		}

		// Token: 0x06007B45 RID: 31557 RVA: 0x001CA7C3 File Offset: 0x001C89C3
		public virtual void ChangeLampState(Turnable turnable, Turnable.EState state)
		{
			turnable.Switch(state);
		}

		// Token: 0x06007B46 RID: 31558 RVA: 0x00466C50 File Offset: 0x00464E50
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

		// Token: 0x06007B47 RID: 31559 RVA: 0x001CA7CC File Offset: 0x001C89CC
		public virtual bool IsLocalGame()
		{
			return false;
		}

		// Token: 0x06007B48 RID: 31560 RVA: 0x001CA7CF File Offset: 0x001C89CF
		public virtual void InitAirdrop(string lootTemplateId = null, bool takeNearbyPoint = false, Vector3 position = default(Vector3))
		{
		}

		// Token: 0x06007B49 RID: 31561 RVA: 0x001CA7D1 File Offset: 0x001C89D1
		public void RegisterWorldInteractionObject(WorldInteractiveObject worldInteractiveObject)
		{
			this.World.RegisterWorldInteractionObject(worldInteractiveObject);
		}

		// Token: 0x06007B4A RID: 31562 RVA: 0x00466CDC File Offset: 0x00464EDC
		public virtual async Task InitLevel(ItemFactory itemFactory, ObjectsFactoryConfig config, bool loadBundlesAndCreatePools = true, List<ResourceKey> resources = null, IProgress<InitLevelProgress> progress = null, CancellationToken ct = default(CancellationToken))
		{
			PerformanceLogger.LogMemoryConsumption("InitLevel {");
			Shot.FillPool();
			if (base.transform.parent == null)
			{
				global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			}
			this.SynchronizableObjectLogicProcessor = this.SyncObjectProcessorFactory();
			await this.PreloadAdditionalData();
			await EFTHardSettings.Load();
			FastRndom.Int();
			using (DebugTimeMeasurer.StartWithToken("InitializeEffects"))
			{
				await this.InitializeEffects();
			}
			DebugTimeMeasurer.Token token = default(DebugTimeMeasurer.Token);
			this._controlBundlesAndPools = loadBundlesAndCreatePools;
			if (this._controlBundlesAndPools)
			{
				using (DebugTimeMeasurer.StartWithToken("RegisterLoadBundlesAndCreatePools"))
				{
					if (resources == null)
					{
						resources = new List<ResourceKey>();
					}
					resources.AddRange(InGameBundles.BUNDLES_TO_PRELOAD.Select<string, ResourceKey>(new Func<string, ResourceKey>(GameWorld.CG_Class1111.CG_Class1111.method_1)));
					resources.AddRange(InGameBundles.SynchronizableObjectPath.Values);
					await this.ObjectsFactory.RegisterLoadBundlesAndCreatePools(ObjectsFactory.PoolsCategory.Raid, base.transform, config, this.IsLocalGame() ? ObjectsFactory.AssemblyType.Local : ObjectsFactory.AssemblyType.Online, resources.ToArray(), JobYieldPriority.General, progress, ct);
				}
				token = default(DebugTimeMeasurer.Token);
			}
			this.SharedBallisticsCalculator = BallisticsCalculator.Create(base.gameObject, 0, new ShotDelegate(this.ShotDelegate), true);
			this._defaultBallisticCollider = this.SharedBallisticsCalculator.DefaultHitBody;
			this._defaultBallisticCollider.transform.SetParent(base.transform, true);
			Singleton<BetterAudio>.Instance.LoadSoundBundles();
			PerformanceLogger.LogMemoryConsumption("InitLevel }");
			try
			{
				BallisticCalculatorPrewarmer ballisticCalculatorPrewarmer = base.gameObject.AddComponent<BallisticCalculatorPrewarmer>();
				Shot shot = ballisticCalculatorPrewarmer.SimulateShot();
				this.ShotDelegate(shot);
				global::UnityEngine.Object.Destroy(ballisticCalculatorPrewarmer);
				Shot.Release(shot);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Failed prewarm shot delegate because " + ((ex != null) ? ex.ToString() : null));
			}
			this.MineManager = new MineDirectionalManager();
		}

		// Token: 0x06007B4B RID: 31563 RVA: 0x00466D4C File Offset: 0x00464F4C
		public async Task InitializeEffects()
		{
			this._effectsResources = Singleton<IEasyAssets>.Instance.Retain(new string[] { "assets/systems/effects/particlesystems/effects.bundle" }, null, default(CancellationToken));
			await EasyAssetsExtensions.LoadBundles(this._effectsResources);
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

		// Token: 0x06007B4C RID: 31564 RVA: 0x00466D90 File Offset: 0x00464F90
		public void RegisterLoot<T>(T loot) where T : InteractableObject
		{
			this.LootList.Add(loot);
			LootItem lootItem = loot as LootItem;
			if (lootItem != null)
			{
				this.ItemOwners.Add(lootItem.ItemOwner, new GameWorld.ItemOwnerWorldData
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
			LootableContainer lootableContainer = loot as LootableContainer;
			if (lootableContainer != null)
			{
				this.ItemOwners.Add(lootableContainer.ItemOwner, new GameWorld.ItemOwnerWorldData
				{
					Transform = lootableContainer.TrackableTransform
				});
			}
		}

		// Token: 0x06007B4D RID: 31565 RVA: 0x00466F0C File Offset: 0x0046510C
		public void DestroyAllLoot()
		{
			foreach (LootItem lootItem in this.LootList.OfType<LootItem>().ToArray<LootItem>())
			{
				this.DestroyLoot(lootItem);
			}
		}

		// Token: 0x06007B4E RID: 31566 RVA: 0x00466F44 File Offset: 0x00465144
		public void DestroyLoot(string id)
		{
			GameWorld.CG_DestroyLoot cg_DestroyLoot = new GameWorld.CG_DestroyLoot();
			cg_DestroyLoot.id = id;
			LootItem lootItem = this.LootList.OfType<LootItem>().FirstOrDefault<LootItem>(new Func<LootItem, bool>(cg_DestroyLoot.method_0));
			if (lootItem != null)
			{
				this.DestroyLoot(lootItem);
				return;
			}
			Debug.LogError("Loot item with id (" + cg_DestroyLoot.id + ") has not been found in a loot list.");
		}

		// Token: 0x06007B4F RID: 31567 RVA: 0x00466FA8 File Offset: 0x004651A8
		public void DestroyLoot(IKillable loot)
		{
			if (this._onLootItemDestroyed != null)
			{
				this._onLootItemDestroyed(loot);
			}
			this.LootList.Remove(loot);
			LootItem lootItem = loot as LootItem;
			if (lootItem != null)
			{
				this.ItemOwners.Remove(lootItem.ItemOwner);
				this.LootItems.Remove(lootItem.GetNetId());
				GlobalEventDispatcher.GDelegate16 onTakeItem = this.OnTakeItem;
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

		// Token: 0x06007B50 RID: 31568 RVA: 0x004670AC File Offset: 0x004652AC
		public LootData GetQuestLootReady(LootData lootItems)
		{
			LootData lootData = new LootData();
			foreach (JsonLootItem jsonLootItem in lootItems)
			{
				if (jsonLootItem.Item.QuestItem)
				{
					this._questLootItems.Add(jsonLootItem);
				}
				else
				{
					lootData.Add(jsonLootItem);
				}
			}
			return lootData;
		}

		// Token: 0x06007B51 RID: 31569 RVA: 0x00467120 File Offset: 0x00465320
		public virtual LootItem CreateStaticLoot(GameObject lootObject, Item item, string lootName, bool randomRotation, [CanBeNull] MongoID[] validProfiles, string staticId = null, Vector3 shift = default(Vector3))
		{
			return LootItem.CreateStaticLoot<LootItem>(lootObject, item, lootName, this, randomRotation, validProfiles, staticId, true, shift);
		}

		// Token: 0x06007B52 RID: 31570 RVA: 0x00467140 File Offset: 0x00465340
		public void SpawnLoot(LootData lootItems, bool initial)
		{
			this.Platforms = LocationScene.GetAllObjectsAndWhenISayAllIActuallyMeanIt<MovingPlatform>().ToArray<MovingPlatform>();
			Locomotive[] array = this.Platforms.OfType<Locomotive>().ToArray<Locomotive>();
			this.PlatformAdapters = new MovingPlatform.NetworkAdapter[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				this.PlatformAdapters[i] = new MovingPlatform.NetworkAdapter
				{
					Platform = array[i],
					Id = (byte)i
				};
			}
			IStaticLoot[] array2 = LocationScene.GetAllObjects<StaticLoot>(false).Cast<IStaticLoot>().Concat<IStaticLoot>(LocationScene.GetAllObjects<LootableContainer>(false))
				.Concat<IStaticLoot>(LocationScene.GetAllObjects<StationaryWeapon>(false))
				.ToArray<IStaticLoot>();
			if (initial)
			{
				array2 = this.DestroyBadLootContainers(lootItems, array2);
			}
			List<Vector3> list = new List<Vector3>();
			foreach (JsonLootItem jsonLootItem in lootItems)
			{
				GameWorld.CG_SpawnLoot cg_SpawnLoot = new GameWorld.CG_SpawnLoot();
				cg_SpawnLoot.lootId = jsonLootItem.Id;
				Item item = jsonLootItem.Item;
				string shortName = item.ShortName;
				this.AllLoot.Add(jsonLootItem);
				if (initial)
				{
					item.SpawnedInSession = true;
					ContainerCollection containerCollection = item as ContainerCollection;
					if (containerCollection != null)
					{
						foreach (Item item2 in containerCollection.GetAllItemsFromCollection())
						{
							item2.SpawnedInSession = true;
						}
					}
				}
				if (jsonLootItem.IsContainer)
				{
					IStaticLoot staticLoot = array2.FirstOrDefault<IStaticLoot>(new Func<IStaticLoot, bool>(cg_SpawnLoot.method_0));
					if (staticLoot != null)
					{
						StaticLoot staticLoot2 = staticLoot as StaticLoot;
						if (staticLoot2 == null)
						{
							LootableContainer lootableContainer = staticLoot as LootableContainer;
							if (lootableContainer == null)
							{
								StationaryWeapon stationaryWeapon = staticLoot as StationaryWeapon;
								if (stationaryWeapon != null)
								{
									LootItem.CreateStationaryWeapon(stationaryWeapon, item, shortName, this, cg_SpawnLoot.lootId);
									list.Add(stationaryWeapon.transform.position);
								}
							}
							else
							{
								LootItem.CreateLootContainer(lootableContainer, item, shortName, this, cg_SpawnLoot.lootId);
								list.Add(lootableContainer.transform.position);
							}
						}
						else
						{
							new ItemController(item, item.Id, shortName, true, EOwnerType.Profile);
							this.CreateStaticLoot(staticLoot2.gameObject, item, shortName, jsonLootItem.randomRotation, jsonLootItem.ValidProfiles, cg_SpawnLoot.lootId, jsonLootItem.Shift);
							list.Add(staticLoot2.gameObject.transform.position);
						}
					}
					else
					{
						Debug.LogError(cg_SpawnLoot.lootId + " is missing");
					}
				}
				else
				{
					JsonCorpse jsonCorpse = jsonLootItem as JsonCorpse;
					if (jsonCorpse != null)
					{
						this.SpawnLootCorpse(jsonCorpse);
					}
					else
					{
						if (jsonLootItem.PlatformId > -1)
						{
							Debug.Log("SERIALIZE LOOT IS ON PLATFORM".Yellow());
						}
						this.SpawnLootItem(jsonLootItem, initial, null, (jsonLootItem.PlatformId > -1) ? this.Platforms[(int)jsonLootItem.PlatformId] : null);
					}
					list.Add(jsonLootItem.Position);
				}
			}
			if (Singleton<GlobalEventDispatcher>.Instantiated)
			{
				Singleton<GlobalEventDispatcher>.Instance.SpawnLoot(list);
			}
		}

		// Token: 0x06007B53 RID: 31571 RVA: 0x001CA7DF File Offset: 0x001C89DF
		public virtual void SpawnLootCorpse(JsonCorpse lootItem)
		{
			this.SpawnLootCorpse<Corpse>(lootItem);
		}

		// Token: 0x06007B54 RID: 31572 RVA: 0x001CA7E8 File Offset: 0x001C89E8
		public void SpawnLootCorpse<T>(JsonCorpse corpseJson) where T : Corpse
		{
			Corpse.CreateStillCorpse<T>(this, corpseJson, (corpseJson.PlatformId > -1) ? this.Platforms[(int)corpseJson.PlatformId] : null);
		}

		// Token: 0x06007B55 RID: 31573 RVA: 0x001CA80B File Offset: 0x001C8A0B
		public IStaticLoot[] DestroyBadLootContainers(LootData lootItems, IStaticLoot[] staticLootSpawns)
		{
			this.DestroyContainers(lootItems, ref staticLootSpawns);
			return staticLootSpawns.Where<IStaticLoot>(new Func<IStaticLoot, bool>(GameWorld.CG_Class1111.CG_Class1111.method_2)).ToArray<IStaticLoot>();
		}

		// Token: 0x06007B56 RID: 31574 RVA: 0x00467458 File Offset: 0x00465658
		public void DevelopSetContainerVisibility(int command, string id)
		{
			GameWorld.CG_DevelopSetContainerVisibility cg_DevelopSetContainerVisibility = new GameWorld.CG_DevelopSetContainerVisibility();
			cg_DevelopSetContainerVisibility.gameWorld_0 = this;
			cg_DevelopSetContainerVisibility.id = id;
			switch (command)
			{
			case 0:
				foreach (GameObject gameObject in this._preAllocatedGameObjectsToDelete)
				{
					gameObject.SetActive(true);
				}
				this._preAllocatedGameObjectsToDelete.Clear();
				return;
			case 1:
			{
				if (cg_DevelopSetContainerVisibility.id.IsNullOrEmpty())
				{
					Debug.LogError("Can't hide container, empty id");
					return;
				}
				LootableContainer lootableContainer = this.LootList.OfType<LootableContainer>().FirstOrDefault<LootableContainer>(new Func<LootableContainer, bool>(cg_DevelopSetContainerVisibility.method_1));
				if (lootableContainer == null)
				{
					Debug.LogError("Can't find lootable container with id:" + cg_DevelopSetContainerVisibility.id + " to delete");
					return;
				}
				cg_DevelopSetContainerVisibility.method_0(lootableContainer);
				return;
			}
			case 2:
				foreach (LootableContainer lootableContainer2 in this.LootList.OfType<LootableContainer>())
				{
					cg_DevelopSetContainerVisibility.method_0(lootableContainer2);
				}
				return;
			default:
				return;
			}
		}

		// Token: 0x06007B57 RID: 31575 RVA: 0x00467584 File Offset: 0x00465784
		public void DestroyContainers(LootData lootItems, ref IStaticLoot[] staticLootSpawns)
		{
			this._preAllocatedGameObjectsToDelete.Clear();
			IStaticLoot[] array = staticLootSpawns;
			for (int i = 0; i < array.Length; i++)
			{
				GameWorld.CG_DestroyContainers cg_DestroyContainers = new GameWorld.CG_DestroyContainers();
				cg_DestroyContainers.staticLootSpawn = array[i];
				if (lootItems.All<JsonLootItem>(new Func<JsonLootItem, bool>(cg_DestroyContainers.method_0)))
				{
					GameObject gameObject = ((MonoBehaviour)cg_DestroyContainers.staticLootSpawn).gameObject;
					string text = string.Join("/", Enumerable.Repeat<string>(gameObject.scene.name, 1).Concat<string>(GameWorld.GetParentList(gameObject.transform).Reverse<Transform>().Select<Transform, string>(new Func<Transform, string>(GameWorld.CG_Class1111.CG_Class1111.method_3))).ToArray<string>());
					Debug.LogWarning(string.Concat(new string[]
					{
						"Static loot ",
						cg_DestroyContainers.staticLootSpawn.Id,
						" not found in json. (",
						text,
						") Destroying the loot component..."
					}), gameObject);
					LootableContainer lootableContainer = cg_DestroyContainers.staticLootSpawn as LootableContainer;
					if (lootableContainer != null && !lootableContainer.GameObjectsToDestroy.IsNullOrEmpty<GameObject>())
					{
						this._preAllocatedGameObjectsToDelete.AddRange(lootableContainer.GameObjectsToDestroy);
					}
				}
			}
			foreach (GameObject gameObject2 in this._preAllocatedGameObjectsToDelete)
			{
				gameObject2.SetActive(false);
			}
			this._preAllocatedGameObjectsToDelete.Clear();
		}

		// Token: 0x06007B58 RID: 31576 RVA: 0x001CA840 File Offset: 0x001C8A40
		public static IEnumerable<Transform> GetParentList(Transform transform)
		{
			GameWorld.CG_GetParentList cg_GetParentList = new GameWorld.CG_GetParentList(-2);
			cg_GetParentList.transform_2 = transform;
			return cg_GetParentList;
		}

		// Token: 0x06007B59 RID: 31577 RVA: 0x00467708 File Offset: 0x00465908
		public void DestroyBadLootContainers(LootData lootItems)
		{
			IStaticLoot[] array = LocationScene.GetAllObjects<StaticLoot>(false).Concat<IStaticLoot>(LocationScene.GetAllObjects<LootableContainer>(false).Cast<IStaticLoot>()).ToArray<IStaticLoot>();
			this.DestroyContainers(lootItems, ref array);
		}

		// Token: 0x06007B5A RID: 31578 RVA: 0x0046773C File Offset: 0x0046593C
		public virtual LootItem CreateLootWithRigidbody(GameObject lootObject, Item item, string objectName, bool randomRotation, [CanBeNull] MongoID[] validProfiles, out BoxCollider objectCollider, bool syncable, bool performPickUpValidation = true, float makeVisibleAfterDelay = 0f)
		{
			return LootItem.CreateLootWithRigidbody<LootItem>(lootObject, item, objectName, this, randomRotation, validProfiles, out objectCollider, performPickUpValidation, makeVisibleAfterDelay);
		}

		// Token: 0x06007B5B RID: 31579 RVA: 0x0046775C File Offset: 0x0046595C
		public void SpawnLootItem(JsonLootItem lootItem, bool initial, Player questPlayer = null, MovingPlatform platform = null)
		{
			Item item = ((questPlayer == null) ? lootItem.Item : lootItem.Item.CloneItem(null));
			new ItemController(item, item.Id, item.ShortName, true, EOwnerType.Profile);
			GameObject gameObject = Singleton<ObjectsFactory>.Instance.CreateLootPrefab(item, ECameraType.Default, null);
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
			LootItem lootItem2 = (lootItem.useGravity ? this.CreateLootWithRigidbody(gameObject, item, item.ShortName, lootItem.randomRotation, lootItem.ValidProfiles, out boxCollider, false, true, 0f) : this.CreateStaticLoot(gameObject, item, item.ShortName, lootItem.randomRotation, lootItem.ValidProfiles, null, lootItem.Shift));
			if (platform != null)
			{
				lootItem2.Board(platform);
				gameObject.transform.localRotation = Quaternion.Euler(lootItem.Rotation);
				return;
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
				return;
			}
		}

		// Token: 0x06007B5C RID: 31580 RVA: 0x001CA850 File Offset: 0x001C8A50
		public virtual Task PreloadAdditionalData()
		{
			return Task.CompletedTask;
		}

		// Token: 0x06007B5D RID: 31581 RVA: 0x00467944 File Offset: 0x00465B44
		public LootItem ThrowItem(Item item, IPlayer player, Vector3? direction)
		{
			Vector3 vector = direction ?? (Quaternion.Euler(Mathf.Clamp(player.Rotation.y, -90f, 45f), player.Rotation.x, 0f) * new Vector3(0f, 1f, 1f));
			vector *= 2f;
			Vector3 vector2 = player.PlayerColliderPointOnCenterAxis(0.65f) + player.Velocity * Time.deltaTime;
			Quaternion quaternion = player.PlayerBones.WeaponRoot.rotation * Quaternion.Euler(90f, 0f, 0f);
			Vector3 vector3 = new Vector3(global::UnityEngine.Random.Range(-3f, 3f), global::UnityEngine.Random.Range(-3f, 3f), 2f * Mathf.Sign((float)global::UnityEngine.Random.Range(-1, 2)));
			return this.ThrowItem(item, player, vector2, quaternion, vector + player.Velocity / 2f, vector3, true, true, EFTHardSettings.Instance.ThrowLootMakeVisibleDelay);
		}

		// Token: 0x06007B5E RID: 31582 RVA: 0x00467A6C File Offset: 0x00465C6C
		public LootItem ThrowItem(Item item, IPlayer player, Vector3 position, Quaternion rotation, Vector3 velocity, Vector3 angularVelocity, bool syncable, bool performPickUpValidation = true, float makeVisibleAfterDelay = 0f)
		{
			try
			{
				if (item == null)
				{
					Debug.LogError("item is null");
				}
				new ItemController(item, (item != null) ? item.Id : null, (item != null) ? item.ShortName : null, true, EOwnerType.Profile);
				if (Singleton<ObjectsFactory>.Instance == null)
				{
					throw new Exception("Singleton<ObjectsFactory>.Instance is null");
				}
				GameObject gameObject = Singleton<ObjectsFactory>.Instance.CreateLootPrefab(item, Player.GetVisibleToCamera(player), null);
				if (gameObject == null)
				{
					throw new Exception("Prefab is null");
				}
				gameObject.SetActive(true);
				BoxCollider boxCollider;
				LootItem lootItem = this.CreateLootWithRigidbody(gameObject, item, (item != null) ? item.ShortName : null, false, null, out boxCollider, syncable, performPickUpValidation, makeVisibleAfterDelay);
				try
				{
					lootItem.transform.SetPositionAndRotation(position, rotation);
					lootItem.RigidBody.velocity = velocity;
					lootItem.RigidBody.angularVelocity = angularVelocity;
					lootItem.LastOwner = player;
					lootItem.CacheParameters();
					GlobalEventDispatcher.GDelegate15 onThrowItem = this.OnThrowItem;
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

		// Token: 0x06007B5F RID: 31583 RVA: 0x00467C38 File Offset: 0x00465E38
		public LootItem SetupItem(Item item, IPlayer player, Vector3 position, Quaternion rotation)
		{
			new ItemController(item, item.Id, item.ShortName, true, EOwnerType.Profile);
			GameObject gameObject = Singleton<ObjectsFactory>.Instance.CreateLootPrefab(item, Player.GetVisibleToCamera(player), null);
			gameObject.SetActive(true);
			BoxCollider boxCollider;
			LootItem lootItem = this.CreateLootWithRigidbody(gameObject, item, item.ShortName, false, null, out boxCollider, true, true, 0f);
			lootItem.GetComponent<Rigidbody>().isKinematic = true;
			lootItem.transform.SetPositionAndRotation(position + rotation * lootItem.Shift, rotation);
			lootItem.LastOwner = player;
			return lootItem;
		}

		// Token: 0x06007B60 RID: 31584 RVA: 0x00467CC4 File Offset: 0x00465EC4
		public virtual void PlantTripwire(Item item, string profileId, Vector3 fromPosition, Vector3 toPosition)
		{
			ThrowWeap throwWeap = item as ThrowWeap;
			if (throwWeap == null)
			{
				return;
			}
			TripwireSynchronizableObject tripwireSynchronizableObject = (TripwireSynchronizableObject)this.SynchronizableObjectLogicProcessor.TakeFromPool(SynchronizableObjectType.Tripwire);
			tripwireSynchronizableObject.transform.SetPositionAndRotation(fromPosition, Quaternion.identity);
			this.SynchronizableObjectLogicProcessor.InitSyncObject(tripwireSynchronizableObject, fromPosition, Vector3.forward, -1);
			tripwireSynchronizableObject.SetupGrenade(throwWeap, profileId, fromPosition, toPosition);
			this.SynchronizableObjectLogicProcessor.TripwireManager.AddTripwire(tripwireSynchronizableObject);
			Vector3 vector = (fromPosition + toPosition) * 0.5f;
			Singleton<GlobalEventDispatcher>.Instance.PlantTripwire(tripwireSynchronizableObject, vector);
		}

		// Token: 0x06007B61 RID: 31585 RVA: 0x001CA857 File Offset: 0x001C8A57
		public void SpawnTripwire(ISynchronizableLogic tripwire)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06007B62 RID: 31586 RVA: 0x001CA85E File Offset: 0x001C8A5E
		public virtual void TriggerTripwire(TripwireSynchronizableObject tripwire)
		{
			this.SynchronizableObjectLogicProcessor.TripwireManager.RemoveTripwire(tripwire);
			tripwire.TriggerTripwire();
		}

		// Token: 0x06007B63 RID: 31587 RVA: 0x001CA877 File Offset: 0x001C8A77
		public virtual void DeActivateTripwire(TripwireSynchronizableObject tripwire)
		{
			this.SynchronizableObjectLogicProcessor.TripwireManager.RemoveTripwire(tripwire);
			tripwire.DisableTripwire();
		}

		// Token: 0x06007B64 RID: 31588 RVA: 0x00467D50 File Offset: 0x00465F50
		public virtual void Start()
		{
			GameWorld._interactiveLootMask = LayerMask.GetMask(new string[] { "Interactive", "Deadbody", "Loot" });
			GameWorld._interactiveLootMaskWPlayer = LayerMask.GetMask(new string[] { "Interactive", "Deadbody", "Player", "Loot" });
			GameWorld._playerMask = LayerMask.GetMask(new string[] { "Player" });
			GameWorld._lootMaskObstruction = LayerMask.GetMask(new string[] { "HighPolyCollider", "TransparentCollider" });
		}

		// Token: 0x06007B65 RID: 31589 RVA: 0x00467DF0 File Offset: 0x00465FF0
		public virtual void ShotDelegate(Shot shotResult)
		{
			if (!shotResult.IsFlyingOutOfTime && !shotResult.AvoidAdditionalDamage)
			{
				DamageInfo damageInfo = new DamageInfo(EDamageType.Bullet, shotResult);
				ShotId shotId = new ShotId(shotResult.Ammo.Id, shotResult.FragmentIndex);
				PlayerHitInfo playerHitInfo = shotResult.HittedBallisticCollider.ApplyHit(damageInfo, shotId);
				shotResult.AddClientHitPosition(playerHitInfo);
				ExplosiveAmmoComponent itemComponent = shotResult.Ammo.GetItemComponent<ExplosiveAmmoComponent>();
				if (itemComponent != null && shotResult.TimeSinceShot >= itemComponent.Template.FuzeArmTimeSec)
				{
					string explosionType = itemComponent.Template.ExplosionType;
					if (!string.IsNullOrEmpty(explosionType) && shotResult.IsFirstHit)
					{
						Singleton<Effects>.Instance.EmitGrenade(explosionType, shotResult.HitPoint, shotResult.HitNormal, (float)(shotResult.IsForwardHit ? 1 : 0));
					}
					Grenade.Explosion(null, itemComponent, shotResult.HitPoint, shotResult.Player.iPlayer.ProfileId, this.SharedBallisticsCalculator, shotResult.Weapon, shotResult.HitNormal * 0.08f, false);
				}
			}
		}

		// Token: 0x06007B66 RID: 31590 RVA: 0x001CA890 File Offset: 0x001C8A90
		public virtual void NetworkWorldOnGrenadeHit(Vector3 pos)
		{
		}

		// Token: 0x06007B67 RID: 31591 RVA: 0x001CA892 File Offset: 0x001C8A92
		public virtual PlayerHitInfo HackShot(DamageInfo damageInfo)
		{
			if (null == damageInfo.HittedBallisticCollider)
			{
				damageInfo.HittedBallisticCollider = this._defaultBallisticCollider;
			}
			return damageInfo.HittedBallisticCollider.ApplyHit(damageInfo, ShotId.EMPTY_SHOT_ID);
		}

		// Token: 0x06007B68 RID: 31592 RVA: 0x00467EF0 File Offset: 0x004660F0
		public void Update()
		{
			this._hardwareTime.RecordDeltaTime();
			if (CameraManager.Instance.Camera == null)
			{
				return;
			}
			for (int i = this._ammoShells.Count - 1; i >= 0; i--)
			{
				AmmoPoolObject ammoPoolObject = this._ammoShells[i];
				if (ammoPoolObject.ShouldBeDestroyed)
				{
					this._ammoShells.RemoveAt(i);
					AssetPoolObject.ReturnToPool(ammoPoolObject.gameObject, true);
				}
			}
		}

		// Token: 0x06007B69 RID: 31593 RVA: 0x001CA8C0 File Offset: 0x001C8AC0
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

		// Token: 0x06007B6A RID: 31594 RVA: 0x001CA8F3 File Offset: 0x001C8AF3
		public void DoOtherWorldTick(float dt)
		{
			this.SafePlayerOperation(new Action<Player>(GameWorld.CG_DoOtherWorldTick));
		}

		// Token: 0x06007B6B RID: 31595 RVA: 0x001CA907 File Offset: 0x001C8B07
		public virtual void BeforeWorldTick(float dt)
		{
			Action<float> onBeforeWorldTick = this._onBeforeWorldTick;
			if (onBeforeWorldTick == null)
			{
				return;
			}
			onBeforeWorldTick(dt);
		}

		// Token: 0x06007B6C RID: 31596 RVA: 0x001CA91A File Offset: 0x001C8B1A
		public virtual void BallisticsTick(float dt)
		{
			IBallisticsCalculator sharedBallisticsCalculator = this.SharedBallisticsCalculator;
			if (sharedBallisticsCalculator == null)
			{
				return;
			}
			sharedBallisticsCalculator.ManualUpdate(dt);
		}

		// Token: 0x06007B6D RID: 31597 RVA: 0x001CA92D File Offset: 0x001C8B2D
		public virtual void BeforePlayerTick(float dt)
		{
		}

		// Token: 0x06007B6E RID: 31598 RVA: 0x001CA92F File Offset: 0x001C8B2F
		public virtual void PlayerTick(float dt)
		{
			this.SafePlayerOperation(new Action<Player>(GameWorld.CG_PlayerTick));
		}

		// Token: 0x06007B6F RID: 31599 RVA: 0x001CA943 File Offset: 0x001C8B43
		public virtual void AfterPlayerTick(float dt)
		{
			this.SafePlayerOperation(new Action<Player>(GameWorld.CG_AfterPlayerTick));
		}

		// Token: 0x06007B70 RID: 31600 RVA: 0x001CA957 File Offset: 0x001C8B57
		public virtual void OtherElseWorldTick(float dt)
		{
			this.SpeakerManager.ManualUpdate(dt);
		}

		// Token: 0x06007B71 RID: 31601 RVA: 0x001CA965 File Offset: 0x001C8B65
		public virtual void AfterWorldTick(float dt)
		{
		}

		// Token: 0x06007B72 RID: 31602 RVA: 0x001CA967 File Offset: 0x001C8B67
		public virtual void LateUpdateWorld(float dt)
		{
			Action<float> onLateUpdate = this._onLateUpdate;
			if (onLateUpdate == null)
			{
				return;
			}
			onLateUpdate(dt);
		}

		// Token: 0x06007B73 RID: 31603 RVA: 0x00467F60 File Offset: 0x00466160
		public void SafePlayerOperation(Action<Player> operation)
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

		// Token: 0x06007B74 RID: 31604 RVA: 0x001CA97A File Offset: 0x001C8B7A
		public virtual void OnDestroy()
		{
		}

		// Token: 0x06007B75 RID: 31605 RVA: 0x00467FD8 File Offset: 0x004661D8
		public virtual void Dispose()
		{
			using (DebugTimeMeasurer.StartWithToken("loot.Kill"))
			{
				for (int i = this.LootList.Count - 1; i >= 0; i--)
				{
					try
					{
						IKillable killable = this.LootList[i];
						if ((global::UnityEngine.Object)killable != null)
						{
							killable.Kill();
						}
					}
					catch (Exception ex)
					{
						Debug.LogException(ex);
					}
				}
			}
			foreach (AmmoPoolObject ammoPoolObject in this._ammoShells)
			{
				AssetPoolObject.ReturnToPool(ammoPoolObject.gameObject, true);
			}
			this._ammoShells.Clear();
			this.LootList.Clear();
			this.LootItems.Clear();
			if (this._controlBundlesAndPools)
			{
				using (DebugTimeMeasurer.StartWithToken("ClearPools"))
				{
					if (this.ObjectsFactory != null)
					{
						this.ObjectsFactory.UnloadTemporaryPools(true);
						this.ObjectsFactory.UnloadBundles();
					}
				}
			}
			if (this._effectsResources != null)
			{
				this._effectsResources.Release();
				this._effectsResources = null;
			}
			IBallisticsCalculator clientBallisticCalculator = this.ClientBallisticCalculator;
			if (clientBallisticCalculator != null)
			{
				clientBallisticCalculator.ClearShots();
			}
			IBallisticsCalculator sharedBallisticsCalculator = this.SharedBallisticsCalculator;
			if (sharedBallisticsCalculator != null)
			{
				sharedBallisticsCalculator.ClearShots();
			}
			ArtilleryShellingControllerClient clientShellingController = this.ClientShellingController;
			if (clientShellingController != null)
			{
				clientShellingController.Dispose();
			}
			ArtilleryShellingControllerServer serverShellingController = this.ServerShellingController;
			if (serverShellingController != null)
			{
				serverShellingController.Dispose();
			}
			ClientBroadcastSyncController clientBroadcastSyncController = this.ClientBroadcastSyncController;
			if (clientBroadcastSyncController != null)
			{
				clientBroadcastSyncController.Dispose();
			}
			this.CompositeDisposable.Dispose();
			this.ExfiltrationController.Dispose();
			TransitController transitController = this.TransitController;
			if (transitController != null)
			{
				transitController.Dispose();
			}
			RunddansController runddansController = this.RunddansController;
			if (runddansController != null)
			{
				runddansController.Dispose();
			}
			this.BufferZoneController.Dispose();
			HalloweenEventController halloweenEventController = this.HalloweenEventController;
			if (halloweenEventController != null)
			{
				halloweenEventController.Dispose();
			}
			ISeasonsController seasonsController = this.SeasonsController;
			if (seasonsController != null)
			{
				seasonsController.Dispose();
			}
			this.SeasonsController = null;
			BtrController btrController = this.BtrController;
			if (btrController != null)
			{
				btrController.Dispose();
			}
			TriggersEmitter triggersEmitter = this.TriggersEmitter;
			if (triggersEmitter != null)
			{
				triggersEmitter.Dispose();
			}
			DataProvider.Instance.Dispose();
			this.NetworkWorld = null;
			Action onDispose = GameWorld._onDispose;
			if (onDispose != null)
			{
				onDispose();
			}
			GameWorld._onDispose = null;
			this.DisposePlayersLists();
		}

		// Token: 0x06007B76 RID: 31606 RVA: 0x00468240 File Offset: 0x00466440
		public void DisposePlayersLists()
		{
			foreach (KeyValuePair<string, IObserverToPlayerBridge> keyValuePair in this.AllPlayerBridgesEverExisted)
			{
				IObserverToPlayerBridge value = keyValuePair.Value;
				if (value != null)
				{
					value.Dispose();
				}
			}
			this.allAlivePlayersByID.Clear();
			this.AllAlivePlayersList.Clear();
			this.AllAlivePlayerBridges.Clear();
			this.AllAlivePlayerBridgesByCollider.Clear();
			this.AllPlayerBridgesEverExisted.Clear();
			this.allObservedPlayersByID.Clear();
		}

		// Token: 0x06007B77 RID: 31607 RVA: 0x004682E4 File Offset: 0x004664E4
		public static bool InteractionSense(Vector3 origin, Vector3 direction, float radius, float distance)
		{
			RaycastHit raycastHit;
			bool flag = Physics.SphereCast(origin, radius, direction, out raycastHit, distance, GameWorld._interactiveLootMask);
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
			if (lootItem != null && !(lootItem is Corpse))
			{
				Weapon weapon = lootItem.Item as Weapon;
				if ((weapon == null || !weapon.IsOneOff || weapon.Repairable.Durability != 0f) && lootItem.enabled)
				{
					return true;
				}
			}
			return @switch != null;
		}

		// Token: 0x06007B78 RID: 31608 RVA: 0x004683A0 File Offset: 0x004665A0
		[CanBeNull]
		public static GameObject FindInteractable(Ray ray, out RaycastHit hit)
		{
			GameObject gameObject = (PhysicsExtensions.Raycast(ray, out hit, Mathf.Max(EFTHardSettings.Instance.LOOT_RAYCAST_DISTANCE, EFTHardSettings.Instance.PLAYER_RAYCAST_DISTANCE + EFTHardSettings.Instance.BEHIND_CAST), GameWorld._interactiveLootMaskWPlayer) ? hit.collider.gameObject : null);
			if (gameObject && !Physics.Linecast(ray.origin, hit.point, GameWorld._lootMaskObstruction))
			{
				return gameObject;
			}
			return null;
		}

		// Token: 0x06007B79 RID: 31609 RVA: 0x001CA97C File Offset: 0x001C8B7C
		public WorldInteractiveObject FindDoor(string doorId)
		{
			return this.World.FindDoor(doorId);
		}

		// Token: 0x06007B7A RID: 31610 RVA: 0x001CA98A File Offset: 0x001C8B8A
		public IEnumerable<WorldInteractiveObject> WorldInteractiveObjects()
		{
			return this.World.WorldInteractiveObjects();
		}

		// Token: 0x06007B7B RID: 31611 RVA: 0x001CA997 File Offset: 0x001C8B97
		public bool TryGetLampController(string id, out LampController lampController)
		{
			return this._lampControllers.TryGetValue(id, out lampController);
		}

		// Token: 0x06007B7C RID: 31612 RVA: 0x001CA9A6 File Offset: 0x001C8BA6
		public bool TryGetControlledLampGroup(ulong id, out ControlledLampGroup controlledLampGroup)
		{
			return this._lampGroups.TryGetValue(id, out controlledLampGroup);
		}

		// Token: 0x06007B7D RID: 31613 RVA: 0x00468414 File Offset: 0x00466614
		public StationaryWeapon FindStationaryWeapon(string id)
		{
			GameWorld.CG_FindStationaryWeapon cg_FindStationaryWeapon = new GameWorld.CG_FindStationaryWeapon();
			cg_FindStationaryWeapon.id = id;
			return LocationScene.GetAllObjects<StationaryWeapon>(false).FirstOrDefault<StationaryWeapon>(new Func<StationaryWeapon, bool>(cg_FindStationaryWeapon.method_0));
		}

		// Token: 0x06007B7E RID: 31614 RVA: 0x00468448 File Offset: 0x00466648
		public StationaryWeapon FindStationaryWeaponByItemId(string itemId)
		{
			GameWorld.CG_FindStationaryWeaponByItemId cg_FindStationaryWeaponByItemId = new GameWorld.CG_FindStationaryWeaponByItemId();
			cg_FindStationaryWeaponByItemId.itemId = itemId;
			return LocationScene.GetAllObjects<StationaryWeapon>(false).FirstOrDefault<StationaryWeapon>(new Func<StationaryWeapon, bool>(cg_FindStationaryWeaponByItemId.method_0));
		}

		// Token: 0x06007B7F RID: 31615 RVA: 0x0046847C File Offset: 0x0046667C
		public virtual void RegisterPlayer(IPlayer iPlayer)
		{
			this.RegisteredPlayers.Add(iPlayer);
			Collider collider = iPlayer.CharacterController.GetCollider();
			Player player = iPlayer as Player;
			string profileId = iPlayer.ProfileId;
			Transform transform;
			if (player != null)
			{
				if (!this.AllAlivePlayersList.Contains(player))
				{
					this.AllAlivePlayersList.Add(player);
				}
				this.allAlivePlayersByID[player.ProfileId] = player;
				this._allPlayersEverExisted[player.ProfileId] = player;
				if (iPlayer.IsYourPlayer)
				{
					this.MainPlayer = player;
				}
				if (AppEnvironment.Config.UseSpiritPlayer)
				{
					transform = player.Spirit.GetActiveTransform();
					Collider collider2 = player.Spirit.CharacterController.GetCollider();
					this.PlayersColliders[collider2] = player;
					Collider collider3 = player.Spirit.PlayerSpiritAura.GetCollider();
					this.PlayersColliders[collider3] = player;
				}
				else
				{
					transform = player.gameObject.transform;
				}
				player.SetDeltaTimeDelegate(new Player.DeltaTimeDelegate(this.CG_RegisterPlayer));
				this.AllAlivePlayerBridges[profileId] = new PlayerBridge(player);
			}
			else
			{
				transform = iPlayer.Transform.Original;
			}
			this.ItemOwners.Add(iPlayer.InventoryController, new GameWorld.ItemOwnerWorldData
			{
				Transform = transform
			});
			this.AllAlivePlayerBridgesByCollider[collider] = this.AllAlivePlayerBridges[profileId];
			this.AllPlayerBridgesEverExisted[profileId] = this.AllAlivePlayerBridges[profileId];
			this.PlayersColliders[collider] = iPlayer;
			Action<IPlayer> onPersonAdd = this._onPersonAdd;
			if (onPersonAdd == null)
			{
				return;
			}
			onPersonAdd(iPlayer);
		}

		// Token: 0x06007B80 RID: 31616 RVA: 0x00468614 File Offset: 0x00466814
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
			this.AllAlivePlayerBridges.Remove(iPlayer.ProfileId);
			this.AllAlivePlayerBridgesByCollider.Remove(collider);
			this.allObservedPlayersByID.Remove(iPlayer.ProfileId);
			Player player = iPlayer as Player;
			if (player != null)
			{
				this.AllAlivePlayersList.Remove(player);
				this.ItemOwners.Remove(player.InventoryController);
				if (AppEnvironment.Config.UseSpiritPlayer)
				{
					Collider collider2 = player.Spirit.CharacterController.GetCollider();
					this.PlayersColliders.Remove(collider2);
					Collider collider3 = player.Spirit.PlayerSpiritAura.GetCollider();
					this.PlayersColliders.Remove(collider3);
				}
				player.SetDeltaTimeDelegate(null);
			}
		}

		// Token: 0x06007B81 RID: 31617 RVA: 0x001CA9B5 File Offset: 0x001C8BB5
		public virtual void RegisterPlayerCollider(Player player, Collider playerCollider)
		{
			this.PlayersColliders[playerCollider] = player;
		}

		// Token: 0x06007B82 RID: 31618 RVA: 0x001CA9C4 File Offset: 0x001C8BC4
		public virtual void UnregisterPlayerCollider(Collider playerCollider)
		{
			this.PlayersColliders.Remove(playerCollider);
		}

		// Token: 0x06007B83 RID: 31619 RVA: 0x00468718 File Offset: 0x00466918
		public async Task ManageQuestLoot(Player player)
		{
			foreach (JsonLootItem jsonLootItem in this._questLootItems)
			{
				IEnumerable<Item> playerItems = player.Profile.Inventory.GetPlayerItems(EPlayerItems.QuestItems);
				if (playerItems == null)
				{
					Debug.LogError("Quest stashes are missing for (" + player.Profile.Nickname + ") !");
					break;
				}
				jsonLootItem.ValidProfiles = new MongoID[20];
				int num = 0;
				if (!playerItems.Select<Item, MongoID>(new Func<Item, MongoID>(GameWorld.CG_Class1111.CG_Class1111.method_4)).Contains(jsonLootItem.Item.TemplateId))
				{
					foreach (Quest quest in player.QuestController.Quests.Where<Quest>(new Func<Quest, bool>(GameWorld.CG_Class1111.CG_Class1111.method_5)))
					{
						try
						{
							foreach (ConditionFindItem conditionFindItem in quest.GetConditions<ConditionFindItem>(EQuestStatus.AvailableForFinish))
							{
								if (conditionFindItem.target.Contains(jsonLootItem.Item.StringTemplateId) && !quest.ProgressCheckers[conditionFindItem].Test() && !quest.CompletedConditions.Contains(conditionFindItem.id))
								{
									jsonLootItem.ValidProfiles[num] = player.ProfileId;
									num++;
								}
							}
						}
						catch (Exception ex)
						{
							string text = "Something awful happened with a quest: ";
							string id = quest.Id;
							string text2 = ". Exception: ";
							Exception ex2 = ex;
							Debug.LogError(text + id + text2 + ((ex2 != null) ? ex2.ToString() : null));
						}
					}
					if (num == 0)
					{
						jsonLootItem.ValidProfiles = null;
					}
					this.SpawnLootItem(jsonLootItem, true, player, null);
				}
			}
		}

		// Token: 0x06007B84 RID: 31620 RVA: 0x00468764 File Offset: 0x00466964
		[CanBeNull]
		public Player GetPlayerByCollider(Collider col)
		{
			if (col == null)
			{
				return null;
			}
			IPlayer player;
			this.PlayersColliders.TryGetValue(col, out player);
			Player player2 = player as Player;
			if (player2 != null)
			{
				return player2;
			}
			return null;
		}

		// Token: 0x06007B85 RID: 31621 RVA: 0x00468798 File Offset: 0x00466998
		public Option<ItemAddress> ToItemAddress(ItemAddressDescriptor descriptor)
		{
			IItemOwner itemOwner;
			if (descriptor is OwnerItselfDescriptor)
			{
				MongoID? mongoID = descriptor.Container.ParentId;
				itemOwner = this.FindOwnerById((mongoID != null) ? mongoID.GetValueOrDefault() : null);
				if (itemOwner == null)
				{
					mongoID = descriptor.Container.ParentId;
					return new GameWorld.ItemOwnerNotFoundError((mongoID != null) ? mongoID.GetValueOrDefault() : null);
				}
			}
			else
			{
				MongoID? mongoID = descriptor.Container.ParentId;
				Option<Item> option = this.FindItemById((mongoID != null) ? mongoID.GetValueOrDefault() : null);
				if (option.Failed)
				{
					return option.Error;
				}
				itemOwner = option.Value.Parent.GetOwnerOrNull();
				if (itemOwner == null)
				{
					return new GameWorld.ItemOwnerNullError(option.Value);
				}
			}
			ItemAddress itemAddress;
			Option<ItemAddress> option2;
			try
			{
				itemAddress = itemOwner.ToItemAddress(descriptor);
				goto IL_011A;
			}
			catch (InventoryException)
			{
				MongoID? mongoID = descriptor.Container.ParentId;
				option2 = new GameWorld.ItemAddressNotFoundError((mongoID != null) ? mongoID.GetValueOrDefault() : null, descriptor.Container.ContainerId);
			}
			return option2;
			IL_011A:
			return itemAddress;
		}

		// Token: 0x06007B86 RID: 31622 RVA: 0x004688D8 File Offset: 0x00466AD8
		[CanBeNull]
		public IItemOwner FindOwnerById(string ownerId)
		{
			return this.FindOwnerWithWorldData(ownerId).Key;
		}

		// Token: 0x06007B87 RID: 31623 RVA: 0x004688F4 File Offset: 0x00466AF4
		public KeyValuePair<IItemOwner, GameWorld.ItemOwnerWorldData> FindOwnerWithWorldData(string ownerId)
		{
			GameWorld.CG_FindOwnerWithWorldData cg_FindOwnerWithWorldData = new GameWorld.CG_FindOwnerWithWorldData();
			cg_FindOwnerWithWorldData.ownerId = ownerId;
			return this.ItemOwners.FirstOrDefault<KeyValuePair<IItemOwner, GameWorld.ItemOwnerWorldData>>(new Func<KeyValuePair<IItemOwner, GameWorld.ItemOwnerWorldData>, bool>(cg_FindOwnerWithWorldData.method_0));
		}

		// Token: 0x06007B88 RID: 31624 RVA: 0x00468928 File Offset: 0x00466B28
		public Option<Item> FindItemById(string itemId)
		{
			return this.FindItemWithWorldData(itemId).Cast<Item>(new Func<ValueTuple<Item, GameWorld.ItemOwnerWorldData>, Item>(GameWorld.CG_Class1111.CG_Class1111.method_6));
		}

		// Token: 0x06007B89 RID: 31625 RVA: 0x00468964 File Offset: 0x00466B64
		[return: TupleElementNames(new string[] { "item", "data" })]
		public Option<ValueTuple<Item, GameWorld.ItemOwnerWorldData>> FindItemWithWorldData(string itemId)
		{
			using (Profiler.BeginSampleWithToken("GameWorld.FindItemById", "FindItemWithWorldData"))
			{
				foreach (KeyValuePair<IItemOwner, GameWorld.ItemOwnerWorldData> keyValuePair in this.ItemOwners)
				{
					IItemOwner itemOwner;
					GameWorld.ItemOwnerWorldData itemOwnerWorldData;
					keyValuePair.Deconstruct(out itemOwner, out itemOwnerWorldData);
					IItemOwner itemOwner2 = itemOwner;
					GameWorld.ItemOwnerWorldData itemOwnerWorldData2 = itemOwnerWorldData;
					Item item = null;
					try
					{
						if (itemOwner2.TryFindItem(itemId, out item))
						{
							goto IL_005D;
						}
					}
					catch (Exception ex)
					{
						Debug.LogException(ex);
						goto IL_005D;
					}
					continue;
					IL_005D:
					GameWorld.ItemOwnerWorldData itemOwnerWorldData3 = itemOwnerWorldData2;
					itemOwnerWorldData3.ItemOwner = itemOwner2;
					return new ValueTuple<Item, GameWorld.ItemOwnerWorldData>(item, itemOwnerWorldData3);
				}
			}
			return new GameWorld.ItemNotFoundError(itemId);
		}

		// Token: 0x06007B8A RID: 31626 RVA: 0x00468A40 File Offset: 0x00466C40
		public int CulledPlayersCount()
		{
			int num = 0;
			foreach (IPlayer player in this.RegisteredPlayers)
			{
				ObservedPlayerView observedPlayerView = player as ObservedPlayerView;
				if (observedPlayerView == null)
				{
					Player player2 = player as Player;
					if (player2 != null)
					{
						num += (player2.IsVisible ? 1 : 0);
					}
				}
				else
				{
					num += (observedPlayerView.IsVisible ? 1 : 0);
				}
			}
			return num;
		}

		// Token: 0x06007B8B RID: 31627 RVA: 0x00468AC8 File Offset: 0x00466CC8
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

		// Token: 0x170011F8 RID: 4600
		// (get) Token: 0x06007B8C RID: 31628 RVA: 0x001CA9D3 File Offset: 0x001C8BD3
		public virtual ulong TotalOutgoingBytes
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x170011F9 RID: 4601
		// (get) Token: 0x06007B8D RID: 31629 RVA: 0x001CA9DE File Offset: 0x001C8BDE
		public virtual ulong TotalIngoingBytes
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x06007B8E RID: 31630 RVA: 0x00468B24 File Offset: 0x00466D24
		public void OnSmokeGrenadesDeserialized(List<SmokeGrenadeNetworkData> netGrenadeData)
		{
			foreach (SmokeGrenadeNetworkData smokeGrenadeNetworkData in netGrenadeData)
			{
				SmokeGrenade smokeGrenade = this._grenadeFactory.CreateStillSmokeGrenade(smokeGrenadeNetworkData.Id, smokeGrenadeNetworkData.Template, smokeGrenadeNetworkData.Position, smokeGrenadeNetworkData.Orientation, (float)smokeGrenadeNetworkData.Time, (smokeGrenadeNetworkData.PlatformId > -1) ? this.Platforms[(int)smokeGrenadeNetworkData.PlatformId] : null);
				this.RegisterGrenade(smokeGrenade);
			}
		}

		// Token: 0x06007B8F RID: 31631 RVA: 0x001CA9E9 File Offset: 0x001C8BE9
		public void WorldInteractiveObjectOnDoorStateChanged(WorldInteractiveObject door, EDoorState stateBefore, EDoorState stateAfter)
		{
			if (stateAfter != EDoorState.Interacting)
			{
				if (stateAfter != EDoorState.Breaching)
				{
					this._openingDoors.Remove(door);
					return;
				}
			}
			this._openingDoors.Add(door);
		}

		// Token: 0x06007B90 RID: 31632 RVA: 0x00468BB8 File Offset: 0x00466DB8
		public int CanPlayerSeepThrough(Collider collider)
		{
			if (collider.gameObject.layer == LayersMaskController.PlayerLayer)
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
			if (collider.gameObject.layer == LayersMaskController.DoorLayer)
			{
				for (int i = 0; i < this._openingDoors.Count; i++)
				{
					if (this._openingDoors[i].Collider == collider)
					{
						return 1;
					}
				}
			}
			return -1;
		}

		// Token: 0x06007B91 RID: 31633 RVA: 0x00468C74 File Offset: 0x00466E74
		public void RegisterBorderZones()
		{
			this.BorderZones = LocationScene.GetAllObjects<BorderZone>(false).ToArray<BorderZone>();
			for (int i = 0; i < this.BorderZones.Length; i++)
			{
				this.BorderZones[i].Id = i;
			}
			this.World.SubscribeToBorderZones(this.BorderZones);
		}

		// Token: 0x06007B92 RID: 31634 RVA: 0x001CAA10 File Offset: 0x001C8C10
		public void RegisterRestrictableZones()
		{
			this._restrictableZones = LocationScene.GetAllObjects<BaseRestrictableZone>(false).ToArray<BaseRestrictableZone>();
		}

		// Token: 0x06007B93 RID: 31635 RVA: 0x00468CC4 File Offset: 0x00466EC4
		public virtual void OnGameStarted()
		{
			bool flag = this.MainPlayer == null || this.MainPlayer.Profile.Side != EPlayerSide.Savage;
			if (!flag)
			{
				this.MainPlayer.Profile.SetSpawnedInSession(true);
			}
			Action afterGameStarted = this._afterGameStarted;
			if (afterGameStarted == null)
			{
				return;
			}
			afterGameStarted();
		}

		// Token: 0x06007B94 RID: 31636 RVA: 0x00468D2C File Offset: 0x00466F2C
		public GameWorld()
		{
		}

		// Token: 0x06007B95 RID: 31637 RVA: 0x001CAA23 File Offset: 0x001C8C23
		[CompilerGenerated]
		public static void CG_DoOtherWorldTick(Player player)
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

		// Token: 0x06007B96 RID: 31638 RVA: 0x001CAA43 File Offset: 0x001C8C43
		[CompilerGenerated]
		public static void CG_PlayerTick(Player player)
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

		// Token: 0x06007B97 RID: 31639 RVA: 0x001CAA63 File Offset: 0x001C8C63
		[CompilerGenerated]
		public static void CG_AfterPlayerTick(Player player)
		{
			player.AfterMainTick();
		}

		// Token: 0x06007B98 RID: 31640 RVA: 0x001CAA6B File Offset: 0x001C8C6B
		[CompilerGenerated]
		public float CG_RegisterPlayer()
		{
			return this.DeltaTime;
		}

		// Token: 0x040067CD RID: 26573
		[CompilerGenerated]
		private static Action _onDispose;

		// Token: 0x040067CE RID: 26574
		[CompilerGenerated]
		private TransitController _transitController;

		// Token: 0x040067CF RID: 26575
		[CompilerGenerated]
		private RunddansController _runddansController;

		// Token: 0x040067D0 RID: 26576
		[CompilerGenerated]
		private ExfiltrationController _exfiltrationController;

		// Token: 0x040067D1 RID: 26577
		[CompilerGenerated]
		private BufferZoneController _bufferZoneController;

		// Token: 0x040067D2 RID: 26578
		[CompilerGenerated]
		private HalloweenEventController _halloweenEventController;

		// Token: 0x040067D3 RID: 26579
		[CompilerGenerated]
		private ISeasonsController _seasonsController;

		// Token: 0x040067D4 RID: 26580
		[CompilerGenerated]
		private BtrController _btrController;

		// Token: 0x040067D5 RID: 26581
		[CompilerGenerated]
		private TriggersModule _triggersModule;

		// Token: 0x040067D6 RID: 26582
		[CompilerGenerated]
		private TriggersEmitter _triggersEmitter;

		// Token: 0x040067D7 RID: 26583
		[CompilerGenerated]
		private SyncModule _syncModule;

		// Token: 0x040067D8 RID: 26584
		public readonly TraderServicesHandler TraderServicesHandler = new TraderServicesHandler();

		// Token: 0x040067D9 RID: 26585
		[CompilerGenerated]
		private ArtilleryShellingControllerServer _serverShellingController;

		// Token: 0x040067DA RID: 26586
		[CompilerGenerated]
		private ArtilleryShellingControllerClient _clientShellingController;

		// Token: 0x040067DB RID: 26587
		[CompilerGenerated]
		private ClientBroadcastSyncController _clientBroadcastSyncController;

		// Token: 0x040067DC RID: 26588
		[CompilerGenerated]
		private string _locationId;

		// Token: 0x040067DD RID: 26589
		public GameDateTime GameDateTime;

		// Token: 0x040067DE RID: 26590
		public GameWorldUnityTickListener UnityTickListener;

		// Token: 0x040067DF RID: 26591
		public bool SpeedLimitsEnabled;

		// Token: 0x040067E0 RID: 26592
		public SpeedLimiter.Config SpeedLimits = SpeedLimiter.DefaultSpeedLimits;

		// Token: 0x040067E1 RID: 26593
		public MongoID? CurrentProfileId;

		// Token: 0x040067E2 RID: 26594
		[CompilerGenerated]
		private Action _afterGameStarted;

		// Token: 0x040067E3 RID: 26595
		[CompilerGenerated]
		private Action<IPlayer> _onPersonAdd;

		// Token: 0x040067E4 RID: 26596
		[CompilerGenerated]
		private Action<float> _onBeforeWorldTick;

		// Token: 0x040067E5 RID: 26597
		[CompilerGenerated]
		private Action<float> _onLateUpdate;

		// Token: 0x040067E6 RID: 26598
		private readonly HardwareTime _hardwareTime = new HardwareTime();

		// Token: 0x040067E7 RID: 26599
		public AudioSourceCulling AudioSourceCulling;

		// Token: 0x040067E8 RID: 26600
		public ObjectPool<TrajectoryCalculator> TrajectoryCalculatorPool = new ObjectPool<TrajectoryCalculator>(40, new Func<TrajectoryCalculator>(GameWorld.CG_Class1111.CG_Class1111.method_7), new Action<TrajectoryCalculator>(GameWorld.CG_Class1111.CG_Class1111.method_8), null);

		// Token: 0x040067E9 RID: 26601
		[CompilerGenerated]
		private IBallisticsCalculator _clientBallisticCalculator;

		// Token: 0x040067EA RID: 26602
		private BallisticsCalculator _sharedBallisticsCalculator;

		// Token: 0x040067EB RID: 26603
		public readonly List<IKillable> LootList = new List<IKillable>(1000);

		// Token: 0x040067EC RID: 26604
		public readonly Dictionary<IItemOwner, GameWorld.ItemOwnerWorldData> ItemOwners = new Dictionary<IItemOwner, GameWorld.ItemOwnerWorldData>(100);

		// Token: 0x040067ED RID: 26605
		public readonly DictionaryListHydra<int, LootItem> LootItems = new DictionaryListHydra<int, LootItem>(1000);

		// Token: 0x040067EE RID: 26606
		public readonly Dictionary<int, ObservedCorpse> ObservedPlayersCorpses = new Dictionary<int, ObservedCorpse>(60);

		// Token: 0x040067EF RID: 26607
		public readonly List<JsonLootItem> AllLoot = new List<JsonLootItem>();

		// Token: 0x040067F0 RID: 26608
		public readonly List<IPlayer> RegisteredPlayers = new List<IPlayer>(40);

		// Token: 0x040067F1 RID: 26609
		private readonly Dictionary<string, Player> _allPlayersEverExisted = new Dictionary<string, Player>();

		// Token: 0x040067F2 RID: 26610
		private readonly Dictionary<string, LampController> _lampControllers = new Dictionary<string, LampController>();

		// Token: 0x040067F3 RID: 26611
		private readonly Dictionary<ulong, ControlledLampGroup> _lampGroups = new Dictionary<ulong, ControlledLampGroup>();

		// Token: 0x040067F4 RID: 26612
		public readonly Dictionary<string, Player> allAlivePlayersByID = new Dictionary<string, Player>();

		// Token: 0x040067F5 RID: 26613
		public readonly List<Player> AllAlivePlayersList = new List<Player>();

		// Token: 0x040067F6 RID: 26614
		protected readonly Dictionary<string, IObserverToPlayerBridge> AllAlivePlayerBridges = new Dictionary<string, IObserverToPlayerBridge>();

		// Token: 0x040067F7 RID: 26615
		protected readonly Dictionary<Collider, IObserverToPlayerBridge> AllAlivePlayerBridgesByCollider = new Dictionary<Collider, IObserverToPlayerBridge>();

		// Token: 0x040067F8 RID: 26616
		protected readonly Dictionary<string, IObserverToPlayerBridge> AllPlayerBridgesEverExisted = new Dictionary<string, IObserverToPlayerBridge>();

		// Token: 0x040067F9 RID: 26617
		public Dictionary<string, ObservedPlayerView> allObservedPlayersByID = new Dictionary<string, ObservedPlayerView>();

		// Token: 0x040067FA RID: 26618
		public MovingPlatform.NetworkAdapter[] PlatformAdapters = Array.Empty<MovingPlatform.NetworkAdapter>();

		// Token: 0x040067FB RID: 26619
		public BorderZone[] BorderZones;

		// Token: 0x040067FC RID: 26620
		private MovingPlatform[] _platforms;

		// Token: 0x040067FD RID: 26621
		public Player MainPlayer;

		// Token: 0x040067FE RID: 26622
		protected readonly CompositeDisposable CompositeDisposable = new CompositeDisposable();

		// Token: 0x040067FF RID: 26623
		[CompilerGenerated]
		private readonly Dictionary<Collider, IPlayer> _playersColliders;

		// Token: 0x04006800 RID: 26624
		private readonly List<AmmoPoolObject> _ammoShells = new List<AmmoPoolObject>(100);

		// Token: 0x04006801 RID: 26625
		private readonly List<JsonLootItem> _questLootItems = new List<JsonLootItem>();

		// Token: 0x04006802 RID: 26626
		protected static int _interactiveLootMask;

		// Token: 0x04006803 RID: 26627
		private static int _interactiveLootMaskWPlayer;

		// Token: 0x04006804 RID: 26628
		private static int _playerMask;

		// Token: 0x04006805 RID: 26629
		private static int _lootMaskObstruction;

		// Token: 0x04006806 RID: 26630
		public SpeakerManager SpeakerManager;

		// Token: 0x04006807 RID: 26631
		private static int _obstaclesCollider;

		// Token: 0x04006808 RID: 26632
		private EUpdateQueue _updateQueue;

		// Token: 0x04006809 RID: 26633
		[CompilerGenerated]
		private SynchronizableObjectLogicProcessor _synchronizableObjectLogicProcessor;

		// Token: 0x0400680A RID: 26634
		public MineDirectionalManager MineManager;

		// Token: 0x0400680B RID: 26635
		[CompilerGenerated]
		private Action<IKillable> _onLootItemDestroyed;

		// Token: 0x0400680C RID: 26636
		protected readonly Dictionary<int, Turnable> Turnables = new Dictionary<int, Turnable>(512);

		// Token: 0x0400680D RID: 26637
		public readonly DictionaryListHydra<int, WindowBreaker> Windows = new DictionaryListHydra<int, WindowBreaker>(512);

		// Token: 0x0400680E RID: 26638
		public readonly DictionaryListHydra<int, Throwable> Grenades = new DictionaryListHydra<int, Throwable>(0);

		// Token: 0x0400680F RID: 26639
		public List<GrenadeSyncPacket> GrenadesCriticalStates = new List<GrenadeSyncPacket>();

		// Token: 0x04006810 RID: 26640
		public List<ArtilleryProjectileSyncPacket> ArtilleryProjectilesStates = new List<ArtilleryProjectileSyncPacket>();

		// Token: 0x04006811 RID: 26641
		private GrenadeFactory _grenadeFactory;

		// Token: 0x04006812 RID: 26642
		private bool _controlBundlesAndPools;

		// Token: 0x04006813 RID: 26643
		private DependencyGraph<IEasyBundle>.Token _effectsResources;

		// Token: 0x04006814 RID: 26644
		public GlobalEventDispatcher.GDelegate15 OnThrowItem;

		// Token: 0x04006815 RID: 26645
		public GlobalEventDispatcher.GDelegate16 OnTakeItem;

		// Token: 0x04006816 RID: 26646
		private readonly List<GameObject> _preAllocatedGameObjectsToDelete = new List<GameObject>(100);

		// Token: 0x04006817 RID: 26647
		private BaseRestrictableZone[] _restrictableZones;

		// Token: 0x04006818 RID: 26648
		protected EffectsCommutator _effectsCommutator;

		// Token: 0x04006819 RID: 26649
		private BallisticCollider _defaultBallisticCollider;

		// Token: 0x0400681A RID: 26650
		internal World NetworkWorld;

		// Token: 0x0400681B RID: 26651
		private World _world;

		// Token: 0x0400681C RID: 26652
		protected ObjectsFactory ObjectsFactory;

		// Token: 0x0400681D RID: 26653
		private List<WorldInteractiveObject> _openingDoors = new List<WorldInteractiveObject>();

		// Token: 0x02002876 RID: 10358
		public struct ItemOwnerWorldData
		{
			// Token: 0x0400E910 RID: 59664
			public Transform Transform;

			// Token: 0x0400E911 RID: 59665
			public bool DoNotPerformPickUpValidation;

			// Token: 0x0400E912 RID: 59666
			public IItemOwner ItemOwner;
		}

		// Token: 0x02002877 RID: 10359
		public class ItemOwnerNotFoundError : Error
		{
			// Token: 0x06012072 RID: 73842 RVA: 0x0023C0DC File Offset: 0x0023A2DC
			public ItemOwnerNotFoundError(string itemOwnerId)
			{
				this.ItemOwnerId = itemOwnerId;
			}

			// Token: 0x06012073 RID: 73843 RVA: 0x0023C0EB File Offset: 0x0023A2EB
			public override string ToString()
			{
				return "Could not find item owner with id: " + this.ItemOwnerId;
			}

			// Token: 0x0400E913 RID: 59667
			public readonly string ItemOwnerId;
		}

		// Token: 0x02002878 RID: 10360
		public class ItemAddressNotFoundError : Error
		{
			// Token: 0x06012074 RID: 73844 RVA: 0x0023C0FD File Offset: 0x0023A2FD
			public ItemAddressNotFoundError(string parentId, string containerId)
			{
				this._parentId = parentId;
				this._containerId = containerId;
			}

			// Token: 0x06012075 RID: 73845 RVA: 0x0023C113 File Offset: 0x0023A313
			public override string ToString()
			{
				return "Could not find item address with id. ParentId: " + this._parentId + ", ContainerId: " + this._containerId;
			}

			// Token: 0x0400E914 RID: 59668
			[NonSerialized]
			public string _parentId;

			// Token: 0x0400E915 RID: 59669
			[NonSerialized]
			public string _containerId;
		}

		// Token: 0x02002879 RID: 10361
		public class ItemNotFoundError : Error
		{
			// Token: 0x06012076 RID: 73846 RVA: 0x0023C130 File Offset: 0x0023A330
			public ItemNotFoundError(string itemId)
			{
				this.ItemId = itemId;
			}

			// Token: 0x06012077 RID: 73847 RVA: 0x0023C13F File Offset: 0x0023A33F
			public override string ToString()
			{
				return "Could not find item with id: " + this.ItemId;
			}

			// Token: 0x0400E916 RID: 59670
			public readonly string ItemId;
		}

		// Token: 0x0200287A RID: 10362
		public class ItemTooFarError : Error
		{
			// Token: 0x06012078 RID: 73848 RVA: 0x0023C151 File Offset: 0x0023A351
			public ItemTooFarError(Item item, Vector3 playerPosition, Vector3 itemPosition)
			{
				this.Item = item;
				this.PlayerPosition = playerPosition;
				this.ItemPosition = itemPosition;
			}

			// Token: 0x06012079 RID: 73849 RVA: 0x0023C16E File Offset: 0x0023A36E
			public override string ToString()
			{
				return string.Format("{0} at {1} is too far away from {2}", this.Item, this.ItemPosition, this.PlayerPosition);
			}

			// Token: 0x0400E917 RID: 59671
			public readonly Item Item;

			// Token: 0x0400E918 RID: 59672
			public readonly Vector3 PlayerPosition;

			// Token: 0x0400E919 RID: 59673
			public readonly Vector3 ItemPosition;
		}

		// Token: 0x0200287B RID: 10363
		public class TransferBetweenAlivePlayersError : Error
		{
			// Token: 0x0601207A RID: 73850 RVA: 0x0023C196 File Offset: 0x0023A396
			public TransferBetweenAlivePlayersError(Player currentPlayer, Item item, [CanBeNull] Player fromPlayer, [CanBeNull] Player toPlayer)
			{
				this.Item = item;
				this.CurrentPlayer = currentPlayer;
				this.FromPlayer = fromPlayer;
				this.ToPlayer = toPlayer;
				this.KnownDirection = true;
			}

			// Token: 0x0601207B RID: 73851 RVA: 0x0023C1C2 File Offset: 0x0023A3C2
			public TransferBetweenAlivePlayersError(Player currentPlayer, Player anotherPlayer, Item item)
			{
				this.Item = item;
				this.CurrentPlayer = currentPlayer;
				this.ToPlayer = anotherPlayer;
				this.KnownDirection = false;
			}

			// Token: 0x0601207C RID: 73852 RVA: 0x00678DEC File Offset: 0x00676FEC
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

			// Token: 0x0601207D RID: 73853 RVA: 0x0023C1E6 File Offset: 0x0023A3E6
			[CompilerGenerated]
			public string method_0(Player player)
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

			// Token: 0x0400E91A RID: 59674
			public readonly Item Item;

			// Token: 0x0400E91B RID: 59675
			public readonly Player CurrentPlayer;

			// Token: 0x0400E91C RID: 59676
			[CanBeNull]
			public readonly Player FromPlayer;

			// Token: 0x0400E91D RID: 59677
			[CanBeNull]
			public readonly Player ToPlayer;

			// Token: 0x0400E91E RID: 59678
			public readonly bool KnownDirection;
		}

		// Token: 0x0200287C RID: 10364
		public class InventoryTransferError : Error
		{
			// Token: 0x0601207E RID: 73854 RVA: 0x0023C21B File Offset: 0x0023A41B
			public InventoryTransferError(Player player)
			{
				this.Player = player;
			}

			// Token: 0x0601207F RID: 73855 RVA: 0x0023C22A File Offset: 0x0023A42A
			public override string ToString()
			{
				return "Player " + this.Player.FullIdInfo + " transfers his Equipment to another player.";
			}

			// Token: 0x0400E91F RID: 59679
			public readonly Player Player;
		}

		// Token: 0x0200287D RID: 10365
		public class TryToPickUpOneOffBreakWeaponError : Error
		{
			// Token: 0x06012080 RID: 73856 RVA: 0x0023C246 File Offset: 0x0023A446
			public TryToPickUpOneOffBreakWeaponError(Player player)
			{
				this.Player = player;
			}

			// Token: 0x06012081 RID: 73857 RVA: 0x0023C255 File Offset: 0x0023A455
			public override string ToString()
			{
				return "Player " + this.Player.FullIdInfo + " try to pick up OneOff break weapon.";
			}

			// Token: 0x0400E920 RID: 59680
			public readonly Player Player;
		}

		// Token: 0x0200287E RID: 10366
		public class ItemOwnerCandidateTooFarError : Error
		{
			// Token: 0x06012082 RID: 73858 RVA: 0x0023C271 File Offset: 0x0023A471
			public ItemOwnerCandidateTooFarError(IItemOwner itemOwner, Item item, Vector3 ownerPosition, Vector3 itemPosition)
			{
				this.ItemOwner = itemOwner;
				this.Item = item;
				this.OwnerPosition = ownerPosition;
				this.ItemPosition = itemPosition;
			}

			// Token: 0x06012083 RID: 73859 RVA: 0x0023C296 File Offset: 0x0023A496
			public override string ToString()
			{
				return string.Format(" {0}  at {1} is too far away from {2} at {3}", new object[] { this.Item, this.ItemPosition, this.ItemOwner, this.OwnerPosition });
			}

			// Token: 0x0400E921 RID: 59681
			public readonly IItemOwner ItemOwner;

			// Token: 0x0400E922 RID: 59682
			public readonly Item Item;

			// Token: 0x0400E923 RID: 59683
			public readonly Vector3 OwnerPosition;

			// Token: 0x0400E924 RID: 59684
			public readonly Vector3 ItemPosition;
		}

		// Token: 0x0200287F RID: 10367
		public class ItemOwnerCandidateWallHackError : Error
		{
			// Token: 0x06012084 RID: 73860 RVA: 0x0023C2D6 File Offset: 0x0023A4D6
			public ItemOwnerCandidateWallHackError(IItemOwner itemOwner, Item item, Vector3 ownerPosition, Vector3 itemPosition, string colliderName)
			{
				this.ItemOwner = itemOwner;
				this.Item = item;
				this.OwnerPosition = ownerPosition;
				this.ItemPosition = itemPosition;
				this.ColliderName = colliderName;
			}

			// Token: 0x06012085 RID: 73861 RVA: 0x00678E70 File Offset: 0x00677070
			public override string ToString()
			{
				return string.Format(" {0}  at {1} is blocked from {2} at {3} with {4}", new object[] { this.Item, this.ItemPosition, this.ItemOwner, this.OwnerPosition, this.ColliderName });
			}

			// Token: 0x0400E925 RID: 59685
			public readonly IItemOwner ItemOwner;

			// Token: 0x0400E926 RID: 59686
			public readonly Item Item;

			// Token: 0x0400E927 RID: 59687
			public readonly Vector3 OwnerPosition;

			// Token: 0x0400E928 RID: 59688
			public readonly Vector3 ItemPosition;

			// Token: 0x0400E929 RID: 59689
			public string ColliderName;
		}

		// Token: 0x02002880 RID: 10368
		public class ItemOwnerCandidateCantFindLootError : Error
		{
			// Token: 0x06012086 RID: 73862 RVA: 0x0023C303 File Offset: 0x0023A503
			public ItemOwnerCandidateCantFindLootError(IItemOwner itemOwner, Item item, Vector3 ownerPosition, Vector3 itemPosition)
			{
				this.ItemOwner = itemOwner;
				this.Item = item;
				this.OwnerPosition = ownerPosition;
				this.ItemPosition = itemPosition;
			}

			// Token: 0x06012087 RID: 73863 RVA: 0x0023C328 File Offset: 0x0023A528
			public override string ToString()
			{
				return string.Format(" {0}  at {1} cant find by {2} at {3}", new object[] { this.Item, this.ItemPosition, this.ItemOwner, this.OwnerPosition });
			}

			// Token: 0x0400E92A RID: 59690
			public readonly IItemOwner ItemOwner;

			// Token: 0x0400E92B RID: 59691
			public readonly Item Item;

			// Token: 0x0400E92C RID: 59692
			public readonly Vector3 OwnerPosition;

			// Token: 0x0400E92D RID: 59693
			public readonly Vector3 ItemPosition;
		}

		// Token: 0x02002881 RID: 10369
		public class ItemOwnerNullError : Error
		{
			// Token: 0x06012088 RID: 73864 RVA: 0x0023C368 File Offset: 0x0023A568
			public ItemOwnerNullError(Item item)
			{
				this.Item = item;
			}

			// Token: 0x06012089 RID: 73865 RVA: 0x0023C377 File Offset: 0x0023A577
			public override string ToString()
			{
				string text = "Owner of ";
				Item item = this.Item;
				return text + ((item != null) ? item.ToString() : null) + " is null";
			}

			// Token: 0x0400E92E RID: 59694
			public readonly Item Item;
		}

		// Token: 0x02002882 RID: 10370
		[CompilerGenerated]
		[Serializable]
		public class CG_Class1111
		{
			// Token: 0x0601208C RID: 73868 RVA: 0x0023C3AE File Offset: 0x0023A5AE
			public bool method_0(IPlayer x)
			{
				return x.HealthController.IsAlive;
			}

			// Token: 0x0601208D RID: 73869 RVA: 0x0023C3BB File Offset: 0x0023A5BB
			public ResourceKey method_1(string x)
			{
				return new ResourceKey
				{
					path = x
				};
			}

			// Token: 0x0601208E RID: 73870 RVA: 0x0023C3C9 File Offset: 0x0023A5C9
			public bool method_2(IStaticLoot x)
			{
				return x != null;
			}

			// Token: 0x0601208F RID: 73871 RVA: 0x0023C3CF File Offset: 0x0023A5CF
			public string method_3(Transform x)
			{
				return x.name;
			}

			// Token: 0x06012090 RID: 73872 RVA: 0x0023C3D7 File Offset: 0x0023A5D7
			public MongoID method_4(Item x)
			{
				return x.TemplateId;
			}

			// Token: 0x06012091 RID: 73873 RVA: 0x0023C3DF File Offset: 0x0023A5DF
			public bool method_5(Quest quest)
			{
				return quest.QuestStatus == EQuestStatus.Started;
			}

			// Token: 0x06012092 RID: 73874 RVA: 0x0023C3EA File Offset: 0x0023A5EA
			public Item method_6([TupleElementNames(new string[] { "item", "data" })] ValueTuple<Item, GameWorld.ItemOwnerWorldData> e)
			{
				return e.Item1;
			}

			// Token: 0x06012093 RID: 73875 RVA: 0x0023C3F2 File Offset: 0x0023A5F2
			public TrajectoryCalculator method_7()
			{
				return new TrajectoryCalculator();
			}

			// Token: 0x06012094 RID: 73876 RVA: 0x0023C3F9 File Offset: 0x0023A5F9
			public void method_8(TrajectoryCalculator calculator)
			{
				calculator.ClearClass();
			}

			// Token: 0x0400E92F RID: 59695
			public static readonly GameWorld.CG_Class1111 CG_Class1111 = new GameWorld.CG_Class1111();

			// Token: 0x0400E930 RID: 59696
			public static Func<IPlayer, bool> func_0;

			// Token: 0x0400E931 RID: 59697
			public static Func<string, ResourceKey> func_1;

			// Token: 0x0400E932 RID: 59698
			public static Func<IStaticLoot, bool> func_2;

			// Token: 0x0400E933 RID: 59699
			public static Func<Transform, string> func_3;

			// Token: 0x0400E934 RID: 59700
			public static Func<Item, MongoID> func_4;

			// Token: 0x0400E935 RID: 59701
			public static Func<Quest, bool> func_5;

			// Token: 0x0400E936 RID: 59702
			[TupleElementNames(new string[] { "item", "data" })]
			public static Func<ValueTuple<Item, GameWorld.ItemOwnerWorldData>, Item> func_6;

			// Token: 0x0400E937 RID: 59703
			public static Func<TrajectoryCalculator> func_7;

			// Token: 0x0400E938 RID: 59704
			public static Action<TrajectoryCalculator> action_0;
		}

		// Token: 0x02002883 RID: 10371
		[CompilerGenerated]
		public class CG_DestroyLoot
		{
			// Token: 0x06012096 RID: 73878 RVA: 0x0023C409 File Offset: 0x0023A609
			public bool method_0(LootItem x)
			{
				return x.ItemId.Equals(this.id);
			}

			// Token: 0x0400E939 RID: 59705
			public string id;
		}

		// Token: 0x02002884 RID: 10372
		[CompilerGenerated]
		public class CG_SpawnLoot
		{
			// Token: 0x06012098 RID: 73880 RVA: 0x0023C424 File Offset: 0x0023A624
			public bool method_0(IStaticLoot x)
			{
				return x.Id == this.lootId;
			}

			// Token: 0x0400E93A RID: 59706
			public string lootId;
		}

		// Token: 0x02002885 RID: 10373
		[CompilerGenerated]
		public class CG_DevelopSetContainerVisibility
		{
			// Token: 0x0601209A RID: 73882 RVA: 0x00678EC4 File Offset: 0x006770C4
			public void method_0(LootableContainer container)
			{
				if (!container.GameObjectsToDestroy.IsNullOrEmpty<GameObject>())
				{
					using (List<GameObject>.Enumerator enumerator = container.GameObjectsToDestroy.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							GameObject gameObject = enumerator.Current;
							this.gameWorld_0._preAllocatedGameObjectsToDelete.Add(gameObject);
							gameObject.SetActive(false);
						}
						return;
					}
				}
				Transform parent = container.transform.parent;
				this.gameWorld_0._preAllocatedGameObjectsToDelete.Add(parent.gameObject);
				parent.gameObject.SetActive(false);
			}

			// Token: 0x0601209B RID: 73883 RVA: 0x0023C43F File Offset: 0x0023A63F
			public bool method_1(LootableContainer x)
			{
				return x.Id.Equals(this.id);
			}

			// Token: 0x0400E93B RID: 59707
			public GameWorld gameWorld_0;

			// Token: 0x0400E93C RID: 59708
			public string id;
		}

		// Token: 0x02002886 RID: 10374
		[CompilerGenerated]
		public class CG_DestroyContainers
		{
			// Token: 0x0601209D RID: 73885 RVA: 0x0023C45A File Offset: 0x0023A65A
			public bool method_0(JsonLootItem lootItem)
			{
				return lootItem.Id != this.staticLootSpawn.Id;
			}

			// Token: 0x0400E93D RID: 59709
			public IStaticLoot staticLootSpawn;
		}

		// Token: 0x02002887 RID: 10375
		[CompilerGenerated]
		public class CG_FindStationaryWeapon
		{
			// Token: 0x0601209F RID: 73887 RVA: 0x0023C47A File Offset: 0x0023A67A
			public bool method_0(StationaryWeapon x)
			{
				return x.Id == this.id;
			}

			// Token: 0x0400E93E RID: 59710
			public string id;
		}

		// Token: 0x02002888 RID: 10376
		[CompilerGenerated]
		public class CG_FindStationaryWeaponByItemId
		{
			// Token: 0x060120A1 RID: 73889 RVA: 0x0023C495 File Offset: 0x0023A695
			public bool method_0(StationaryWeapon x)
			{
				return x.Item.Id == this.itemId;
			}

			// Token: 0x0400E93F RID: 59711
			public string itemId;
		}

		// Token: 0x02002889 RID: 10377
		[CompilerGenerated]
		public class CG_FindOwnerWithWorldData
		{
			// Token: 0x060120A3 RID: 73891 RVA: 0x0023C4B5 File Offset: 0x0023A6B5
			public bool method_0(KeyValuePair<IItemOwner, GameWorld.ItemOwnerWorldData> x)
			{
				return x.Key.ID == this.ownerId;
			}

			// Token: 0x0400E940 RID: 59712
			public string ownerId;
		}
	}
}

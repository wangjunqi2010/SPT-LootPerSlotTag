using System;
using Comfort.Common;
using EFT.CameraControl;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CFC RID: 7420
	public class ObservedLootItem : LootItem
	{
		// Token: 0x0600E40B RID: 58379 RVA: 0x005A34AC File Offset: 0x005A16AC
		public static ObservedLootItem CreateLootWithRigidbody(GameObject gameObject, Item item, string name, GameWorld gameWorld, bool randomRotation, [CanBeNull] MongoID[] validProfiles, out BoxCollider collider, bool performPickUpValidation = true, float makeVisibleAfterDelay = 0f)
		{
			ObservedLootItem observedLootItem = LootItem.CreateLootWithRigidbody<ObservedLootItem>(gameObject, item, name, gameWorld, randomRotation, validProfiles, out collider, performPickUpValidation, makeVisibleAfterDelay);
			observedLootItem._isNetworkGame = gameWorld is ClientNetworkGameWorld;
			return observedLootItem;
		}

		// Token: 0x0600E40C RID: 58380 RVA: 0x005A34DC File Offset: 0x005A16DC
		public override ObjectVisibility GetVisibilityChecker()
		{
			if (CameraManager.Instance.Camera != null && this._isNetworkGame)
			{
				return new ObjectVisibility(CameraManager.Instance.Camera, base.gameObject, AppEnvironment.Config.Physics.CullingForLoot);
			}
			return null;
		}

		// Token: 0x0600E40D RID: 58381 RVA: 0x005A352C File Offset: 0x005A172C
		public override bool IsRigidbodyDone()
		{
			if (!this._isNetworkGame)
			{
				return base.IsRigidbodyDone();
			}
			if (this._rigidBody.collisionDetectionMode == CollisionDetectionMode.Continuous && this._rigidBody.velocity.sqrMagnitude <= 0.008f)
			{
				return this._currentPhysicsTime >= 15f;
			}
			return this._currentPhysicsTime >= 30f;
		}

		// Token: 0x0600E40E RID: 58382 RVA: 0x005A3594 File Offset: 0x005A1794
		public void ApplyNetPacket(LootSyncPacket packet)
		{
			base.transform.SetPositionAndRotation(packet.Position, packet.Rotation);
			if (this._rigidBody != null)
			{
				this._rigidBody.velocity = packet.Velocity;
				this._rigidBody.angularVelocity = packet.AngularVelocity;
			}
			if (packet.Done)
			{
				if (base.Platform == null)
				{
					Singleton<GameWorld>.Instance.BoardIfOnPlatform(this, base.transform.position);
				}
				base.PlayDropSound();
				base.StopPhysics();
			}
		}

		// Token: 0x1700276D RID: 10093
		// (get) Token: 0x0600E40F RID: 58383 RVA: 0x0020FAC0 File Offset: 0x0020DCC0
		public override float PhysicsQuality
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x0400AC53 RID: 44115
		private bool _isNetworkGame;
	}
}

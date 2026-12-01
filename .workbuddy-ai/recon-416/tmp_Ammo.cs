using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Diz.LanguageExtensions;
using JsonType;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x02001920 RID: 6432
	public class Ammo : StackableItem
	{
		// Token: 0x1700209B RID: 8347
		// (get) Token: 0x0600C874 RID: 51316 RVA: 0x001FC4C5 File Offset: 0x001FA6C5
		public override bool ImportantForCheckSpawnedInSession
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700209C RID: 8348
		// (get) Token: 0x0600C875 RID: 51317 RVA: 0x001FC4C8 File Offset: 0x001FA6C8
		// (set) Token: 0x0600C876 RID: 51318 RVA: 0x001FC4CB File Offset: 0x001FA6CB
		public override bool SpawnedInSession
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x1700209D RID: 8349
		// (get) Token: 0x0600C877 RID: 51319 RVA: 0x001FC4CD File Offset: 0x001FA6CD
		public string Caliber
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().Caliber.Replace("Caliber", string.Empty);
			}
		}

		// Token: 0x1700209E RID: 8350
		// (get) Token: 0x0600C878 RID: 51320 RVA: 0x001FC4E9 File Offset: 0x001FA6E9
		public float GetBulletSpeed
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().InitialSpeed;
			}
		}

		// Token: 0x1700209F RID: 8351
		// (get) Token: 0x0600C879 RID: 51321 RVA: 0x001FC4F6 File Offset: 0x001FA6F6
		public float DurabilityBurnModificator
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().DurabilityBurnModificator;
			}
		}

		// Token: 0x170020A0 RID: 8352
		// (get) Token: 0x0600C87A RID: 51322 RVA: 0x001FC503 File Offset: 0x001FA703
		public float HeatFactor
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().HeatFactor;
			}
		}

		// Token: 0x170020A1 RID: 8353
		// (get) Token: 0x0600C87B RID: 51323 RVA: 0x001FC510 File Offset: 0x001FA710
		public float BulletMassGram
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().BulletMassGram;
			}
		}

		// Token: 0x170020A2 RID: 8354
		// (get) Token: 0x0600C87C RID: 51324 RVA: 0x001FC51D File Offset: 0x001FA71D
		public float BulletDiameterMilimeters
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().BulletDiameterMilimeters;
			}
		}

		// Token: 0x170020A3 RID: 8355
		// (get) Token: 0x0600C87D RID: 51325 RVA: 0x001FC52A File Offset: 0x001FA72A
		public AmmoTemplate AmmoTemplate
		{
			get
			{
				return this.Template as AmmoTemplate;
			}
		}

		// Token: 0x170020A4 RID: 8356
		// (get) Token: 0x0600C87E RID: 51326 RVA: 0x001FC537 File Offset: 0x001FA737
		public override IEnumerable<EItemInfoButton> ItemInteractionButtons
		{
			get
			{
				return base.ItemInteractionButtons.Append(EItemInfoButton.ApplyMagPreset);
			}
		}

		// Token: 0x0600C87F RID: 51327 RVA: 0x001FC546 File Offset: 0x001FA746
		public Ammo(string id, AmmoTemplate template)
			: base(id, template)
		{
			this.Attributes = template.GetCachedReadonlyQualities();
			this.SonicType = template.GetCachedSonicType();
		}

		// Token: 0x170020A5 RID: 8357
		// (get) Token: 0x0600C880 RID: 51328 RVA: 0x001FC56F File Offset: 0x001FA76F
		public float AmmoFactor
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().AmmoFactor;
			}
		}

		// Token: 0x170020A6 RID: 8358
		// (get) Token: 0x0600C881 RID: 51329 RVA: 0x001FC57C File Offset: 0x001FA77C
		public string ammoType
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().ammoType;
			}
		}

		// Token: 0x170020A7 RID: 8359
		// (get) Token: 0x0600C882 RID: 51330 RVA: 0x001FC589 File Offset: 0x001FA789
		public int Damage
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().Damage;
			}
		}

		// Token: 0x170020A8 RID: 8360
		// (get) Token: 0x0600C883 RID: 51331 RVA: 0x001FC596 File Offset: 0x001FA796
		public int ammoAccr
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().ammoAccr;
			}
		}

		// Token: 0x170020A9 RID: 8361
		// (get) Token: 0x0600C884 RID: 51332 RVA: 0x001FC5A3 File Offset: 0x001FA7A3
		public int ammoRec
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().ammoRec;
			}
		}

		// Token: 0x170020AA RID: 8362
		// (get) Token: 0x0600C885 RID: 51333 RVA: 0x001FC5B0 File Offset: 0x001FA7B0
		public int ArmorDamage
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().ArmorDamage;
			}
		}

		// Token: 0x170020AB RID: 8363
		// (get) Token: 0x0600C886 RID: 51334 RVA: 0x001FC5BD File Offset: 0x001FA7BD
		public float ArmorDamagePortion
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().ArmorDamagePortion;
			}
		}

		// Token: 0x170020AC RID: 8364
		// (get) Token: 0x0600C887 RID: 51335 RVA: 0x001FC5CA File Offset: 0x001FA7CA
		public int ammoDist
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().ammoDist;
			}
		}

		// Token: 0x170020AD RID: 8365
		// (get) Token: 0x0600C888 RID: 51336 RVA: 0x001FC5D7 File Offset: 0x001FA7D7
		public int buckshotBullets
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().buckshotBullets;
			}
		}

		// Token: 0x170020AE RID: 8366
		// (get) Token: 0x0600C889 RID: 51337 RVA: 0x001FC5E4 File Offset: 0x001FA7E4
		public int PenetrationPower
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().PenetrationPower;
			}
		}

		// Token: 0x170020AF RID: 8367
		// (get) Token: 0x0600C88A RID: 51338 RVA: 0x001FC5F1 File Offset: 0x001FA7F1
		public float PenetrationPowerDiviation
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().PenetrationPowerDiviation;
			}
		}

		// Token: 0x170020B0 RID: 8368
		// (get) Token: 0x0600C88B RID: 51339 RVA: 0x001FC5FE File Offset: 0x001FA7FE
		public int ammoHear
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().ammoHear;
			}
		}

		// Token: 0x170020B1 RID: 8369
		// (get) Token: 0x0600C88C RID: 51340 RVA: 0x001FC60B File Offset: 0x001FA80B
		public string ammoSfx
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().ammoSfx;
			}
		}

		// Token: 0x170020B2 RID: 8370
		// (get) Token: 0x0600C88D RID: 51341 RVA: 0x001FC618 File Offset: 0x001FA818
		public float MisfireChance
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().MisfireChance;
			}
		}

		// Token: 0x170020B3 RID: 8371
		// (get) Token: 0x0600C88E RID: 51342 RVA: 0x001FC625 File Offset: 0x001FA825
		public int MinFragmentsCount
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().MinFragmentsCount;
			}
		}

		// Token: 0x170020B4 RID: 8372
		// (get) Token: 0x0600C88F RID: 51343 RVA: 0x001FC632 File Offset: 0x001FA832
		public int MaxFragmentsCount
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().MaxFragmentsCount;
			}
		}

		// Token: 0x170020B5 RID: 8373
		// (get) Token: 0x0600C890 RID: 51344 RVA: 0x001FC63F File Offset: 0x001FA83F
		public int ammoShiftChance
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().ammoShiftChance;
			}
		}

		// Token: 0x170020B6 RID: 8374
		// (get) Token: 0x0600C891 RID: 51345 RVA: 0x001FC64C File Offset: 0x001FA84C
		public string casingName
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().casingName;
			}
		}

		// Token: 0x170020B7 RID: 8375
		// (get) Token: 0x0600C892 RID: 51346 RVA: 0x001FC659 File Offset: 0x001FA859
		public float casingEjectPower
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().casingEjectPower;
			}
		}

		// Token: 0x170020B8 RID: 8376
		// (get) Token: 0x0600C893 RID: 51347 RVA: 0x001FC666 File Offset: 0x001FA866
		public float casingMass
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().casingMass;
			}
		}

		// Token: 0x170020B9 RID: 8377
		// (get) Token: 0x0600C894 RID: 51348 RVA: 0x001FC673 File Offset: 0x001FA873
		public string casingSounds
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().casingSounds;
			}
		}

		// Token: 0x170020BA RID: 8378
		// (get) Token: 0x0600C895 RID: 51349 RVA: 0x001FC680 File Offset: 0x001FA880
		public int ProjectileCount
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().ProjectileCount;
			}
		}

		// Token: 0x170020BB RID: 8379
		// (get) Token: 0x0600C896 RID: 51350 RVA: 0x001FC68D File Offset: 0x001FA88D
		public float InitialSpeed
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().InitialSpeed;
			}
		}

		// Token: 0x170020BC RID: 8380
		// (get) Token: 0x0600C897 RID: 51351 RVA: 0x001FC69A File Offset: 0x001FA89A
		public float PenetrationDamageMod
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().PenetrationDamageMod;
			}
		}

		// Token: 0x170020BD RID: 8381
		// (get) Token: 0x0600C898 RID: 51352 RVA: 0x001FC6A7 File Offset: 0x001FA8A7
		public float PenetrationChanceObstacle
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().PenetrationChanceObstacle;
			}
		}

		// Token: 0x170020BE RID: 8382
		// (get) Token: 0x0600C899 RID: 51353 RVA: 0x001FC6B4 File Offset: 0x001FA8B4
		public float RicochetChance
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().RicochetChance;
			}
		}

		// Token: 0x170020BF RID: 8383
		// (get) Token: 0x0600C89A RID: 51354 RVA: 0x001FC6C1 File Offset: 0x001FA8C1
		public float FragmentationChance
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().FragmentationChance;
			}
		}

		// Token: 0x170020C0 RID: 8384
		// (get) Token: 0x0600C89B RID: 51355 RVA: 0x001FC6CE File Offset: 0x001FA8CE
		public float BallisticCoeficient
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().BallisticCoeficient;
			}
		}

		// Token: 0x170020C1 RID: 8385
		// (get) Token: 0x0600C89C RID: 51356 RVA: 0x001FC6DB File Offset: 0x001FA8DB
		public bool Tracer
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().Tracer;
			}
		}

		// Token: 0x170020C2 RID: 8386
		// (get) Token: 0x0600C89D RID: 51357 RVA: 0x001FC6E8 File Offset: 0x001FA8E8
		public TaxonomyColor TracerColor
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().TracerColor;
			}
		}

		// Token: 0x170020C3 RID: 8387
		// (get) Token: 0x0600C89E RID: 51358 RVA: 0x001FC6F5 File Offset: 0x001FA8F5
		public float TracerDistance
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().TracerDistance;
			}
		}

		// Token: 0x170020C4 RID: 8388
		// (get) Token: 0x0600C89F RID: 51359 RVA: 0x001FC702 File Offset: 0x001FA902
		public float StaminaBurnRate
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().StaminaBurnPerDamage;
			}
		}

		// Token: 0x170020C5 RID: 8389
		// (get) Token: 0x0600C8A0 RID: 51360 RVA: 0x001FC70F File Offset: 0x001FA90F
		public float HeavyBleedingDelta
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().HeavyBleedingDelta;
			}
		}

		// Token: 0x170020C6 RID: 8390
		// (get) Token: 0x0600C8A1 RID: 51361 RVA: 0x001FC71C File Offset: 0x001FA91C
		public float LightBleedingDelta
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().LightBleedingDelta;
			}
		}

		// Token: 0x170020C7 RID: 8391
		// (get) Token: 0x0600C8A2 RID: 51362 RVA: 0x001FC729 File Offset: 0x001FA929
		public bool ShowBullet
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().ShowBullet;
			}
		}

		// Token: 0x170020C8 RID: 8392
		// (get) Token: 0x0600C8A3 RID: 51363 RVA: 0x001FC736 File Offset: 0x001FA936
		public float AmmoLifeTimeSec
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().AmmoLifeTimeSec;
			}
		}

		// Token: 0x170020C9 RID: 8393
		// (get) Token: 0x0600C8A4 RID: 51364 RVA: 0x001FC743 File Offset: 0x001FA943
		public float MalfMisfireChance
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().MalfMisfireChance;
			}
		}

		// Token: 0x170020CA RID: 8394
		// (get) Token: 0x0600C8A5 RID: 51365 RVA: 0x001FC750 File Offset: 0x001FA950
		public float MalfFeedChance
		{
			get
			{
				return base.GetTemplate<AmmoTemplate>().MalfFeedChance;
			}
		}

		// Token: 0x0600C8A6 RID: 51366 RVA: 0x00553788 File Offset: 0x00551988
		public static OperationResult<ISyncOperationResult> ApplyToAmmo(Item from, Item to, int count, ItemController itemController, bool simulate)
		{
			int num = Mathf.Min(new int[]
			{
				from.StackMaxSize,
				from.StackObjectsCount,
				to.StackMaxSize - to.StackObjectsCount,
				count
			});
			OperationResult<TransferResult> operationResult = ItemManipulator.TransferMaxStackCount(from, to, num, itemController, true);
			if (operationResult.Failed)
			{
				return operationResult.Error;
			}
			if (operationResult.Value.Count == 0)
			{
				return new StringError("Nothing to tranfer");
			}
			if (from.StackObjectsCount == operationResult.Value.Count)
			{
				return ItemManipulator.Merge(from, to, itemController, simulate).Cast<MergeResult, ISyncOperationResult>();
			}
			if (!simulate)
			{
				operationResult.Value.Execute();
			}
			return operationResult.Cast<TransferResult, ISyncOperationResult>();
		}

		// Token: 0x0600C8A7 RID: 51367 RVA: 0x00553840 File Offset: 0x00551A40
		public static OperationResult<ISyncOperationResult> ApplyToAddress(Item from, ItemAddress toLocation, int count, ItemController itemController, bool simulate)
		{
			int num = Mathf.Min(new int[] { from.StackMaxSize, from.StackObjectsCount, count });
			if (num == from.StackObjectsCount)
			{
				return ItemManipulator.Move(from, toLocation, itemController, simulate).Cast<MoveResult, ISyncOperationResult>();
			}
			return ItemManipulator.SplitMax(from, num, toLocation, itemController, itemController, simulate).Cast<SplitResult, ISyncOperationResult>();
		}

		// Token: 0x0600C8A8 RID: 51368 RVA: 0x001FC75D File Offset: 0x001FA95D
		public Ammo Clone(string id)
		{
			return new Ammo(id, (AmmoTemplate)this.Template)
			{
				IsUsed = this.IsUsed
			};
		}

		// Token: 0x04009D4D RID: 40269
		public float buckshotDispersion;

		// Token: 0x04009D4E RID: 40270
		public SonicBulletSoundPlayer.SonicType SonicType = SonicBulletSoundPlayer.SonicType.Sonic545;

		// Token: 0x04009D4F RID: 40271
		[DefaultValue(false)]
		[Diffable]
		public bool IsUsed;
	}
}

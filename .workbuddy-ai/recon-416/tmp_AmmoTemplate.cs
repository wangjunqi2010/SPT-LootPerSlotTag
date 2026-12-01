using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.UI;
using JsonType;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x0200191F RID: 6431
	public class AmmoTemplate : StackableItemTemplate, IExplosiveAmmoTemplate, IItemTemplate
	{
		// Token: 0x1700208C RID: 8332
		// (get) Token: 0x0600C84B RID: 51275 RVA: 0x001FC26D File Offset: 0x001FA46D
		public float AmmoFactor
		{
			get
			{
				if (this.ammoAccr <= 0)
				{
					return (100f + (float)Mathf.Abs(this.ammoAccr)) / 100f;
				}
				return 100f / (float)(100 + this.ammoAccr);
			}
		}

		// Token: 0x1700208D RID: 8333
		// (get) Token: 0x0600C84C RID: 51276 RVA: 0x001FC2A1 File Offset: 0x001FA4A1
		public float ArmorDamagePortion
		{
			get
			{
				return (float)this.ArmorDamage / 100f;
			}
		}

		// Token: 0x1700208E RID: 8334
		// (get) Token: 0x0600C84D RID: 51277 RVA: 0x001FC2B0 File Offset: 0x001FA4B0
		float IExplosiveAmmoTemplate.FuzeArmTimeSec
		{
			get
			{
				return this.FuzeArmTimeSec;
			}
		}

		// Token: 0x1700208F RID: 8335
		// (get) Token: 0x0600C84E RID: 51278 RVA: 0x001FC2B8 File Offset: 0x001FA4B8
		float IExplosiveAmmoTemplate.MinExplosionDistance
		{
			get
			{
				return this.MinExplosionDistance;
			}
		}

		// Token: 0x17002090 RID: 8336
		// (get) Token: 0x0600C84F RID: 51279 RVA: 0x001FC2C0 File Offset: 0x001FA4C0
		float IExplosiveAmmoTemplate.MaxExplosionDistance
		{
			get
			{
				return this.MaxExplosionDistance;
			}
		}

		// Token: 0x17002091 RID: 8337
		// (get) Token: 0x0600C850 RID: 51280 RVA: 0x001FC2C8 File Offset: 0x001FA4C8
		int IExplosiveAmmoTemplate.FragmentsCount
		{
			get
			{
				return this.FragmentsCount;
			}
		}

		// Token: 0x17002092 RID: 8338
		// (get) Token: 0x0600C851 RID: 51281 RVA: 0x001FC2D0 File Offset: 0x001FA4D0
		string IExplosiveAmmoTemplate.FragmentType
		{
			get
			{
				return this.FragmentType;
			}
		}

		// Token: 0x17002093 RID: 8339
		// (get) Token: 0x0600C852 RID: 51282 RVA: 0x001FC2D8 File Offset: 0x001FA4D8
		string IExplosiveAmmoTemplate.ExplosionType
		{
			get
			{
				return this.ExplosionType;
			}
		}

		// Token: 0x17002094 RID: 8340
		// (get) Token: 0x0600C853 RID: 51283 RVA: 0x001FC2E0 File Offset: 0x001FA4E0
		float IExplosiveAmmoTemplate.ExplosionStrength
		{
			get
			{
				return this.ExplosionStrength;
			}
		}

		// Token: 0x17002095 RID: 8341
		// (get) Token: 0x0600C854 RID: 51284 RVA: 0x001FC2E8 File Offset: 0x001FA4E8
		bool IExplosiveAmmoTemplate.ShowHitEffectOnExplode
		{
			get
			{
				return this.ShowHitEffectOnExplode;
			}
		}

		// Token: 0x17002096 RID: 8342
		// (get) Token: 0x0600C855 RID: 51285 RVA: 0x001FC2F0 File Offset: 0x001FA4F0
		Vector3 IExplosiveAmmoTemplate.ArmorDistanceDistanceDamage
		{
			get
			{
				return this.ArmorDistanceDistanceDamage;
			}
		}

		// Token: 0x17002097 RID: 8343
		// (get) Token: 0x0600C856 RID: 51286 RVA: 0x001FC2F8 File Offset: 0x001FA4F8
		Vector3 IExplosiveAmmoTemplate.Contusion
		{
			get
			{
				return this.Contusion;
			}
		}

		// Token: 0x17002098 RID: 8344
		// (get) Token: 0x0600C857 RID: 51287 RVA: 0x001FC300 File Offset: 0x001FA500
		Vector3 IExplosiveAmmoTemplate.Blindness
		{
			get
			{
				return this.Blindness;
			}
		}

		// Token: 0x17002099 RID: 8345
		// (get) Token: 0x0600C858 RID: 51288 RVA: 0x001FC308 File Offset: 0x001FA508
		public bool GrenadeComponentIsDummy
		{
			get
			{
				return this.Blindness.y < float.Epsilon && this.Contusion.y < float.Epsilon && this.MaxExplosionDistance < float.Epsilon;
			}
		}

		// Token: 0x1700209A RID: 8346
		// (get) Token: 0x0600C859 RID: 51289 RVA: 0x001FC33D File Offset: 0x001FA53D
		public string AirDropTemplateId
		{
			get
			{
				return this.airDropTemplateId;
			}
		}

		// Token: 0x0600C85A RID: 51290 RVA: 0x005531AC File Offset: 0x005513AC
		public bool ContainsType(FlareEventType flareEventType)
		{
			if (this.FlareTypes == null)
			{
				return false;
			}
			FlareEventType[] flareTypes = this.FlareTypes;
			for (int i = 0; i < flareTypes.Length; i++)
			{
				if (flareTypes[i] == flareEventType)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600C85B RID: 51291 RVA: 0x001FC345 File Offset: 0x001FA545
		public override void OnInit()
		{
			AmmoTemplate.MaxMalfFeedChance = Math.Max(this.MalfFeedChance, AmmoTemplate.MaxMalfFeedChance);
			AmmoTemplate.MaxMalfMisfireChance = Math.Max(this.MalfMisfireChance, AmmoTemplate.MaxMalfMisfireChance);
		}

		// Token: 0x0600C85C RID: 51292 RVA: 0x005531E4 File Offset: 0x005513E4
		public List<ItemAttribute> GetCachedReadonlyQualities()
		{
			if (this._cachedQualities != null)
			{
				return this._cachedQualities;
			}
			this._cachedQualities = new List<ItemAttribute>(6);
			ItemAttribute itemAttribute = new ItemAttribute(EItemAttributeId.MaxAmmoDamage);
			itemAttribute.Name = EItemAttributeId.MaxAmmoDamage.GetName();
			itemAttribute.Base = new Func<float>(this.CG_GetCachedReadonlyQualities);
			itemAttribute.StringValue = new Func<string>(this.CG_GetCachedReadonlyQualities1);
			itemAttribute.DisplayType = new Func<EItemAttributeDisplayType>(AmmoTemplate.CG_GetCachedReadonlyQualities.CG_GetCachedReadonlyQualities.method_0);
			this.SafelyAddQualityToList(itemAttribute);
			ItemAttribute itemAttribute2 = new ItemAttribute(EItemAttributeId.AmmoPenetrationPower);
			itemAttribute2.Name = EItemAttributeId.AmmoPenetrationPower.GetName();
			itemAttribute2.Base = new Func<float>(this.CG_GetCachedReadonlyQualities2);
			itemAttribute2.StringValue = new Func<string>(this.CG_GetCachedReadonlyQualities3);
			itemAttribute2.MultiLineInfo = new Func<MultiLineInfo>(this.CG_GetCachedReadonlyQualities4);
			itemAttribute2.DisplayType = new Func<EItemAttributeDisplayType>(AmmoTemplate.CG_GetCachedReadonlyQualities.CG_GetCachedReadonlyQualities.method_1);
			this.SafelyAddQualityToList(itemAttribute2);
			List<ItemAttribute> cachedQualities = this._cachedQualities;
			ItemAttribute itemAttribute3 = new ItemAttribute(EItemAttributeId.Caliber);
			itemAttribute3.Name = EItemAttributeId.Caliber.GetName();
			itemAttribute3.Base = new Func<float>(AmmoTemplate.CG_GetCachedReadonlyQualities.CG_GetCachedReadonlyQualities.method_2);
			itemAttribute3.StringValue = new Func<string>(this.CG_GetCachedReadonlyQualities5);
			itemAttribute3.DisplayType = new Func<EItemAttributeDisplayType>(AmmoTemplate.CG_GetCachedReadonlyQualities.CG_GetCachedReadonlyQualities.method_3);
			cachedQualities.Add(itemAttribute3);
			if (this.ProjectileCount > 1)
			{
				ItemAttribute itemAttribute4 = new ItemAttribute(EItemAttributeId.AmmoProjectileCount);
				itemAttribute4.Name = EItemAttributeId.AmmoProjectileCount.GetName();
				itemAttribute4.Base = new Func<float>(this.CG_GetCachedReadonlyQualities6);
				itemAttribute4.StringValue = new Func<string>(this.CG_GetCachedReadonlyQualities7);
				itemAttribute4.DisplayType = new Func<EItemAttributeDisplayType>(AmmoTemplate.CG_GetCachedReadonlyQualities.CG_GetCachedReadonlyQualities.method_4);
				this.SafelyAddQualityToList(itemAttribute4);
			}
			ItemAttribute itemAttribute5 = new ItemAttribute(EItemAttributeId.BulletSpeed);
			itemAttribute5.Name = EItemAttributeId.BulletSpeed.GetName();
			itemAttribute5.Base = new Func<float>(this.CG_GetCachedReadonlyQualities8);
			itemAttribute5.StringValue = new Func<string>(this.CG_GetCachedReadonlyQualities9);
			itemAttribute5.DisplayType = new Func<EItemAttributeDisplayType>(AmmoTemplate.CG_GetCachedReadonlyQualities.CG_GetCachedReadonlyQualities.method_5);
			this.SafelyAddQualityToList(itemAttribute5);
			ItemAttribute itemAttribute6 = new ItemAttribute(EItemAttributeId.CenterOfImpact);
			itemAttribute6.Name = EItemAttributeId.CenterOfImpact.GetName();
			itemAttribute6.Base = new Func<float>(this.CG_GetCachedReadonlyQualities10);
			itemAttribute6.StringValue = new Func<string>(this.CG_GetCachedReadonlyQualities11);
			itemAttribute6.DisplayType = new Func<EItemAttributeDisplayType>(AmmoTemplate.CG_GetCachedReadonlyQualities.CG_GetCachedReadonlyQualities.method_6);
			itemAttribute6.LabelVariations = EItemAttributeLabelVariations.Colored;
			this.SafelyAddQualityToList(itemAttribute6);
			ItemAttribute itemAttribute7 = new ItemAttribute(EItemAttributeId.Recoil);
			itemAttribute7.Name = EItemAttributeId.Recoil.GetName();
			itemAttribute7.Base = new Func<float>(this.CG_GetCachedReadonlyQualities12);
			itemAttribute7.StringValue = new Func<string>(this.CG_GetCachedReadonlyQualities13);
			itemAttribute7.DisplayType = new Func<EItemAttributeDisplayType>(AmmoTemplate.CG_GetCachedReadonlyQualities.CG_GetCachedReadonlyQualities.method_7);
			itemAttribute7.LabelVariations = EItemAttributeLabelVariations.Colored;
			itemAttribute7.LessIsGood = true;
			this.SafelyAddQualityToList(itemAttribute7);
			ItemAttribute itemAttribute8 = new ItemAttribute(EItemAttributeId.HeavyBleedingDelta);
			itemAttribute8.Name = EItemAttributeId.HeavyBleedingDelta.GetName();
			itemAttribute8.Base = new Func<float>(this.CG_GetCachedReadonlyQualities14);
			itemAttribute8.StringValue = new Func<string>(this.CG_GetCachedReadonlyQualities15);
			itemAttribute8.DisplayType = new Func<EItemAttributeDisplayType>(AmmoTemplate.CG_GetCachedReadonlyQualities.CG_GetCachedReadonlyQualities.method_8);
			this.SafelyAddQualityToList(itemAttribute8);
			ItemAttribute itemAttribute9 = new ItemAttribute(EItemAttributeId.LightBleedingDelta);
			itemAttribute9.Name = EItemAttributeId.LightBleedingDelta.GetName();
			itemAttribute9.Base = new Func<float>(this.CG_GetCachedReadonlyQualities16);
			itemAttribute9.StringValue = new Func<string>(this.CG_GetCachedReadonlyQualities17);
			itemAttribute9.DisplayType = new Func<EItemAttributeDisplayType>(AmmoTemplate.CG_GetCachedReadonlyQualities.CG_GetCachedReadonlyQualities.method_9);
			this.SafelyAddQualityToList(itemAttribute9);
			return this._cachedQualities;
		}

		// Token: 0x0600C85D RID: 51293 RVA: 0x001FC371 File Offset: 0x001FA571
		public void SafelyAddQualityToList(ItemAttribute itemAttribute)
		{
			if (!itemAttribute.Base().IsZero())
			{
				this._cachedQualities.Add(itemAttribute);
			}
		}

		// Token: 0x0600C85E RID: 51294 RVA: 0x00553604 File Offset: 0x00551804
		public SonicBulletSoundPlayer.SonicType GetCachedSonicType()
		{
			if (this._cachedSonicType != null)
			{
				return this._cachedSonicType.Value;
			}
			if (!this.casingSounds.Contains("pistol") && !this.casingSounds.Contains("40mm"))
			{
				if (this.casingSounds.Contains("762"))
				{
					this._cachedSonicType = new SonicBulletSoundPlayer.SonicType?(SonicBulletSoundPlayer.SonicType.Sonic762);
				}
				else if (!this.casingSounds.Contains("shotgun") && !this.casingSounds.Contains("50cal"))
				{
					this._cachedSonicType = new SonicBulletSoundPlayer.SonicType?(SonicBulletSoundPlayer.SonicType.Sonic545);
				}
				else
				{
					this._cachedSonicType = new SonicBulletSoundPlayer.SonicType?(SonicBulletSoundPlayer.SonicType.SonicShotgun);
				}
			}
			else
			{
				this._cachedSonicType = new SonicBulletSoundPlayer.SonicType?(SonicBulletSoundPlayer.SonicType.Sonic9);
			}
			return this._cachedSonicType.Value;
		}

		// Token: 0x0600C85F RID: 51295 RVA: 0x005536C8 File Offset: 0x005518C8
		public override List<IItemComponent> CreateReadonlyComponentsCollection()
		{
			List<IItemComponent> list = base.CreateReadonlyComponentsCollection();
			if (this.HasGrenaderComponent)
			{
				list.Add(new ExplosiveAmmoComponent(this));
			}
			return list;
		}

		// Token: 0x0600C862 RID: 51298 RVA: 0x001FC3CE File Offset: 0x001FA5CE
		[CompilerGenerated]
		public float CG_GetCachedReadonlyQualities()
		{
			return (float)this.Damage;
		}

		// Token: 0x0600C863 RID: 51299 RVA: 0x001FC3D7 File Offset: 0x001FA5D7
		[CompilerGenerated]
		public string CG_GetCachedReadonlyQualities1()
		{
			return this.Damage.ToString();
		}

		// Token: 0x0600C864 RID: 51300 RVA: 0x001FC3E4 File Offset: 0x001FA5E4
		[CompilerGenerated]
		public float CG_GetCachedReadonlyQualities2()
		{
			return (float)this.PenetrationPower;
		}

		// Token: 0x0600C865 RID: 51301 RVA: 0x001FC3ED File Offset: 0x001FA5ED
		[CompilerGenerated]
		public string CG_GetCachedReadonlyQualities3()
		{
			return this.PenetrationPower.ToString();
		}

		// Token: 0x0600C866 RID: 51302 RVA: 0x001FC3FA File Offset: 0x001FA5FA
		[CompilerGenerated]
		public MultiLineInfo CG_GetCachedReadonlyQualities4()
		{
			return new MultiLineInfo((float)this.PenetrationPower);
		}

		// Token: 0x0600C867 RID: 51303 RVA: 0x001FC408 File Offset: 0x001FA608
		[CompilerGenerated]
		public string CG_GetCachedReadonlyQualities5()
		{
			return this.Caliber.Localized(null);
		}

		// Token: 0x0600C868 RID: 51304 RVA: 0x001FC416 File Offset: 0x001FA616
		[CompilerGenerated]
		public float CG_GetCachedReadonlyQualities6()
		{
			return (float)this.ProjectileCount;
		}

		// Token: 0x0600C869 RID: 51305 RVA: 0x001FC41F File Offset: 0x001FA61F
		[CompilerGenerated]
		public string CG_GetCachedReadonlyQualities7()
		{
			return this.ProjectileCount.ToString();
		}

		// Token: 0x0600C86A RID: 51306 RVA: 0x001FC42C File Offset: 0x001FA62C
		[CompilerGenerated]
		public float CG_GetCachedReadonlyQualities8()
		{
			return this.InitialSpeed;
		}

		// Token: 0x0600C86B RID: 51307 RVA: 0x001FC434 File Offset: 0x001FA634
		[CompilerGenerated]
		public string CG_GetCachedReadonlyQualities9()
		{
			return this.InitialSpeed.ToString() + " " + "m/s".Localized(null);
		}

		// Token: 0x0600C86C RID: 51308 RVA: 0x001FC456 File Offset: 0x001FA656
		[CompilerGenerated]
		public float CG_GetCachedReadonlyQualities10()
		{
			return (float)this.ammoAccr;
		}

		// Token: 0x0600C86D RID: 51309 RVA: 0x001FC45F File Offset: 0x001FA65F
		[CompilerGenerated]
		public string CG_GetCachedReadonlyQualities11()
		{
			return this.ammoAccr.ToString("F1") + "%";
		}

		// Token: 0x0600C86E RID: 51310 RVA: 0x001FC47B File Offset: 0x001FA67B
		[CompilerGenerated]
		public float CG_GetCachedReadonlyQualities12()
		{
			return (float)this.ammoRec;
		}

		// Token: 0x0600C86F RID: 51311 RVA: 0x001FC484 File Offset: 0x001FA684
		[CompilerGenerated]
		public string CG_GetCachedReadonlyQualities13()
		{
			return this.ammoRec.ToString();
		}

		// Token: 0x0600C870 RID: 51312 RVA: 0x001FC491 File Offset: 0x001FA691
		[CompilerGenerated]
		public float CG_GetCachedReadonlyQualities14()
		{
			return this.HeavyBleedingDelta;
		}

		// Token: 0x0600C871 RID: 51313 RVA: 0x001FC499 File Offset: 0x001FA699
		[CompilerGenerated]
		public string CG_GetCachedReadonlyQualities15()
		{
			return this.HeavyBleedingDelta.ToString("P0");
		}

		// Token: 0x0600C872 RID: 51314 RVA: 0x001FC4AB File Offset: 0x001FA6AB
		[CompilerGenerated]
		public float CG_GetCachedReadonlyQualities16()
		{
			return this.LightBleedingDelta;
		}

		// Token: 0x0600C873 RID: 51315 RVA: 0x001FC4B3 File Offset: 0x001FA6B3
		[CompilerGenerated]
		public string CG_GetCachedReadonlyQualities17()
		{
			return this.LightBleedingDelta.ToString("P0");
		}

		// Token: 0x04009D0C RID: 40204
		[NonSerialized]
		public static float MaxMalfMisfireChance;

		// Token: 0x04009D0D RID: 40205
		[NonSerialized]
		public static float MaxMalfFeedChance;

		// Token: 0x04009D0E RID: 40206
		[NonSerialized]
		public static string[] MalfChancesKeys = new string[] { "Malfunction/NoneChance", "Malfunction/VeryLowChance", "Malfunction/LowChance", "Malfunction/MediumChance", "Malfunction/HighChance", "Malfunction/VeryHighChance" };

		// Token: 0x04009D0F RID: 40207
		public string ammoType;

		// Token: 0x04009D10 RID: 40208
		public int Damage;

		// Token: 0x04009D11 RID: 40209
		public int ammoAccr;

		// Token: 0x04009D12 RID: 40210
		public int ammoRec;

		// Token: 0x04009D13 RID: 40211
		public int ammoDist;

		// Token: 0x04009D14 RID: 40212
		public int buckshotBullets;

		// Token: 0x04009D15 RID: 40213
		public int PenetrationPower = 40;

		// Token: 0x04009D16 RID: 40214
		public float PenetrationPowerDiviation;

		// Token: 0x04009D17 RID: 40215
		public int ammoHear;

		// Token: 0x04009D18 RID: 40216
		public string ammoSfx;

		// Token: 0x04009D19 RID: 40217
		public float MisfireChance;

		// Token: 0x04009D1A RID: 40218
		public int MinFragmentsCount = 2;

		// Token: 0x04009D1B RID: 40219
		public int MaxFragmentsCount = 3;

		// Token: 0x04009D1C RID: 40220
		public int ammoShiftChance;

		// Token: 0x04009D1D RID: 40221
		public string casingName;

		// Token: 0x04009D1E RID: 40222
		public float casingEjectPower;

		// Token: 0x04009D1F RID: 40223
		public float casingMass;

		// Token: 0x04009D20 RID: 40224
		public string casingSounds;

		// Token: 0x04009D21 RID: 40225
		public int ProjectileCount = 1;

		// Token: 0x04009D22 RID: 40226
		public float InitialSpeed = 700f;

		// Token: 0x04009D23 RID: 40227
		public float PenetrationDamageMod = 0.1f;

		// Token: 0x04009D24 RID: 40228
		public float PenetrationChanceObstacle = 0.2f;

		// Token: 0x04009D25 RID: 40229
		public float RicochetChance = 0.1f;

		// Token: 0x04009D26 RID: 40230
		public float FragmentationChance = 0.03f;

		// Token: 0x04009D27 RID: 40231
		public float BallisticCoeficient = 1f;

		// Token: 0x04009D28 RID: 40232
		public bool Tracer;

		// Token: 0x04009D29 RID: 40233
		public TaxonomyColor TracerColor;

		// Token: 0x04009D2A RID: 40234
		public float TracerDistance;

		// Token: 0x04009D2B RID: 40235
		public int ArmorDamage;

		// Token: 0x04009D2C RID: 40236
		public string Caliber;

		// Token: 0x04009D2D RID: 40237
		public float StaminaBurnPerDamage;

		// Token: 0x04009D2E RID: 40238
		public bool HasGrenaderComponent;

		// Token: 0x04009D2F RID: 40239
		public float FuzeArmTimeSec;

		// Token: 0x04009D30 RID: 40240
		public float MinExplosionDistance;

		// Token: 0x04009D31 RID: 40241
		public float MaxExplosionDistance;

		// Token: 0x04009D32 RID: 40242
		public int FragmentsCount;

		// Token: 0x04009D33 RID: 40243
		public string FragmentType;

		// Token: 0x04009D34 RID: 40244
		public string ExplosionType;

		// Token: 0x04009D35 RID: 40245
		public bool ShowHitEffectOnExplode;

		// Token: 0x04009D36 RID: 40246
		public float ExplosionStrength;

		// Token: 0x04009D37 RID: 40247
		public bool ShowBullet;

		// Token: 0x04009D38 RID: 40248
		public float AmmoLifeTimeSec = 2f;

		// Token: 0x04009D39 RID: 40249
		public float MalfMisfireChance;

		// Token: 0x04009D3A RID: 40250
		public float MalfFeedChance;

		// Token: 0x04009D3B RID: 40251
		public Vector3 ArmorDistanceDistanceDamage;

		// Token: 0x04009D3C RID: 40252
		public Vector3 Contusion;

		// Token: 0x04009D3D RID: 40253
		public Vector3 Blindness;

		// Token: 0x04009D3E RID: 40254
		public float LightBleedingDelta;

		// Token: 0x04009D3F RID: 40255
		public float HeavyBleedingDelta;

		// Token: 0x04009D40 RID: 40256
		public bool IsLightAndSoundShot;

		// Token: 0x04009D41 RID: 40257
		public float LightAndSoundShotAngle;

		// Token: 0x04009D42 RID: 40258
		public float LightAndSoundShotSelfContusionTime;

		// Token: 0x04009D43 RID: 40259
		public float LightAndSoundShotSelfContusionStrength;

		// Token: 0x04009D44 RID: 40260
		public float DurabilityBurnModificator = 1f;

		// Token: 0x04009D45 RID: 40261
		public float HeatFactor = 1f;

		// Token: 0x04009D46 RID: 40262
		public float BulletMassGram;

		// Token: 0x04009D47 RID: 40263
		public float BulletDiameterMilimeters;

		// Token: 0x04009D48 RID: 40264
		public bool RemoveShellAfterFire;

		// Token: 0x04009D49 RID: 40265
		public string airDropTemplateId;

		// Token: 0x04009D4A RID: 40266
		public FlareEventType[] FlareTypes;

		// Token: 0x04009D4B RID: 40267
		[NonSerialized]
		public List<ItemAttribute> _cachedQualities;

		// Token: 0x04009D4C RID: 40268
		[NonSerialized]
		public SonicBulletSoundPlayer.SonicType? _cachedSonicType;

		// Token: 0x020030F9 RID: 12537
		[CompilerGenerated]
		[Serializable]
		public class CG_GetCachedReadonlyQualities
		{
			// Token: 0x06013E88 RID: 81544 RVA: 0x00250690 File Offset: 0x0024E890
			public EItemAttributeDisplayType method_0()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013E89 RID: 81545 RVA: 0x00250693 File Offset: 0x0024E893
			public EItemAttributeDisplayType method_1()
			{
				return EItemAttributeDisplayType.CompactWithTooltip;
			}

			// Token: 0x06013E8A RID: 81546 RVA: 0x00250696 File Offset: 0x0024E896
			public float method_2()
			{
				return 0f;
			}

			// Token: 0x06013E8B RID: 81547 RVA: 0x0025069D File Offset: 0x0024E89D
			public EItemAttributeDisplayType method_3()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013E8C RID: 81548 RVA: 0x002506A0 File Offset: 0x0024E8A0
			public EItemAttributeDisplayType method_4()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013E8D RID: 81549 RVA: 0x002506A3 File Offset: 0x0024E8A3
			public EItemAttributeDisplayType method_5()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013E8E RID: 81550 RVA: 0x002506A6 File Offset: 0x0024E8A6
			public EItemAttributeDisplayType method_6()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013E8F RID: 81551 RVA: 0x002506A9 File Offset: 0x0024E8A9
			public EItemAttributeDisplayType method_7()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013E90 RID: 81552 RVA: 0x002506AC File Offset: 0x0024E8AC
			public EItemAttributeDisplayType method_8()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013E91 RID: 81553 RVA: 0x002506AF File Offset: 0x0024E8AF
			public EItemAttributeDisplayType method_9()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x040109E5 RID: 68069
			public static readonly AmmoTemplate.CG_GetCachedReadonlyQualities CG_GetCachedReadonlyQualities = new AmmoTemplate.CG_GetCachedReadonlyQualities();

			// Token: 0x040109E6 RID: 68070
			public static Func<EItemAttributeDisplayType> func_0;

			// Token: 0x040109E7 RID: 68071
			public static Func<EItemAttributeDisplayType> func_1;

			// Token: 0x040109E8 RID: 68072
			public static Func<float> func_2;

			// Token: 0x040109E9 RID: 68073
			public static Func<EItemAttributeDisplayType> func_3;

			// Token: 0x040109EA RID: 68074
			public static Func<EItemAttributeDisplayType> func_4;

			// Token: 0x040109EB RID: 68075
			public static Func<EItemAttributeDisplayType> func_5;

			// Token: 0x040109EC RID: 68076
			public static Func<EItemAttributeDisplayType> func_6;

			// Token: 0x040109ED RID: 68077
			public static Func<EItemAttributeDisplayType> func_7;

			// Token: 0x040109EE RID: 68078
			public static Func<EItemAttributeDisplayType> func_8;

			// Token: 0x040109EF RID: 68079
			public static Func<EItemAttributeDisplayType> func_9;
		}
	}
}

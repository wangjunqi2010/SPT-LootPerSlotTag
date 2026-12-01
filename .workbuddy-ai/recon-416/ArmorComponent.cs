using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.Ballistics;
using EFT.HealthSystem;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x02001899 RID: 6297
	public class ArmorComponent : ItemComponent
	{
		// Token: 0x17001F89 RID: 8073
		// (get) Token: 0x0600C59C RID: 50588 RVA: 0x001FA8A0 File Offset: 0x001F8AA0
		public MaterialType Material
		{
			get
			{
				return this.Template.Material;
			}
		}

		// Token: 0x17001F8A RID: 8074
		// (get) Token: 0x0600C59D RID: 50589 RVA: 0x001FA8AD File Offset: 0x001F8AAD
		public int ArmorClass
		{
			get
			{
				return this.Template.ArmorClass;
			}
		}

		// Token: 0x17001F8B RID: 8075
		// (get) Token: 0x0600C59E RID: 50590 RVA: 0x001FA8BA File Offset: 0x001F8ABA
		public float SpeedPenalty
		{
			get
			{
				return this.Template.SpeedPenaltyPercent;
			}
		}

		// Token: 0x17001F8C RID: 8076
		// (get) Token: 0x0600C59F RID: 50591 RVA: 0x001FA8C7 File Offset: 0x001F8AC7
		public float MousePenalty
		{
			get
			{
				return this.Template.MousePenalty;
			}
		}

		// Token: 0x17001F8D RID: 8077
		// (get) Token: 0x0600C5A0 RID: 50592 RVA: 0x001FA8D4 File Offset: 0x001F8AD4
		public float WeaponErgonomicPenalty
		{
			get
			{
				return this.Template.WeaponErgonomicPenalty;
			}
		}

		// Token: 0x17001F8E RID: 8078
		// (get) Token: 0x0600C5A1 RID: 50593 RVA: 0x001FA8E1 File Offset: 0x001F8AE1
		public EDeafStrength Deaf
		{
			get
			{
				return this.Template.Deaf;
			}
		}

		// Token: 0x17001F8F RID: 8079
		// (get) Token: 0x0600C5A2 RID: 50594 RVA: 0x001FA8EE File Offset: 0x001F8AEE
		public float BluntThroughput
		{
			get
			{
				return this.Template.BluntThroughput;
			}
		}

		// Token: 0x17001F90 RID: 8080
		// (get) Token: 0x0600C5A3 RID: 50595 RVA: 0x001FA8FB File Offset: 0x001F8AFB
		public EArmorType ArmorType
		{
			get
			{
				return this.Template.ArmorType;
			}
		}

		// Token: 0x17001F91 RID: 8081
		// (get) Token: 0x0600C5A4 RID: 50596 RVA: 0x001FA908 File Offset: 0x001F8B08
		public bool IsDestroyed
		{
			get
			{
				return this.Repairable.Durability < 0.01f;
			}
		}

		// Token: 0x17001F92 RID: 8082
		// (get) Token: 0x0600C5A5 RID: 50597 RVA: 0x0054CA30 File Offset: 0x0054AC30
		public IEnumerable<EBodyPartColliderType> ArmorColliders
		{
			get
			{
				SlotItemAddress slotItemAddress = this.Item.CurrentAddress as SlotItemAddress;
				if (slotItemAddress == null)
				{
					return this.Template.ArmorColliders;
				}
				ArmorSlot armorSlot = slotItemAddress.Slot as ArmorSlot;
				if (armorSlot == null)
				{
					return this.Template.ArmorColliders;
				}
				return this.GetBothColliders(armorSlot);
			}
		}

		// Token: 0x17001F93 RID: 8083
		// (get) Token: 0x0600C5A6 RID: 50598 RVA: 0x0054CA80 File Offset: 0x0054AC80
		public EArmorPlateCollider ArmorPlateCollidersMask
		{
			get
			{
				SlotItemAddress slotItemAddress = this.Item.CurrentAddress as SlotItemAddress;
				if (slotItemAddress == null)
				{
					return this.Template.ArmorPlateColliders;
				}
				ArmorSlot armorSlot = slotItemAddress.Slot as ArmorSlot;
				if (armorSlot == null)
				{
					return this.Template.ArmorPlateColliders;
				}
				return this.GetBothArmorPlates(armorSlot);
			}
		}

		// Token: 0x0600C5A7 RID: 50599 RVA: 0x001FA91C File Offset: 0x001F8B1C
		public IEnumerable<EBodyPartColliderType> GetBothColliders(ArmorSlot armorSlot)
		{
			ArmorComponent.CG_GetBothColliders cg_GetBothColliders = new ArmorComponent.CG_GetBothColliders(-2);
			cg_GetBothColliders.armorComponent_0 = this;
			cg_GetBothColliders.ArmorSlot_1 = armorSlot;
			return cg_GetBothColliders;
		}

		// Token: 0x0600C5A8 RID: 50600 RVA: 0x001FA933 File Offset: 0x001F8B33
		public EArmorPlateCollider GetBothArmorPlates(ArmorSlot armorSlot)
		{
			return this.Template.ArmorPlateColliders & armorSlot.ArmorPlateColliderMask;
		}

		// Token: 0x0600C5A9 RID: 50601 RVA: 0x001FA947 File Offset: 0x001F8B47
		public IEnumerable<EArmorPlateCollider> GetArmorPlateColliders()
		{
			ArmorComponent.CG_GetArmorPlateColliders cg_GetArmorPlateColliders = new ArmorComponent.CG_GetArmorPlateColliders(-2);
			cg_GetArmorPlateColliders.armorComponent_0 = this;
			return cg_GetArmorPlateColliders;
		}

		// Token: 0x0600C5AA RID: 50602 RVA: 0x0054CAD0 File Offset: 0x0054ACD0
		public ArmorComponent(Item item, IArmorComponentTemplate template, RepairableComponent repairable, BuffComponent buffComponent)
		{
			ArmorComponent.CG_Ctor cg_Ctor = new ArmorComponent.CG_Ctor();
			cg_Ctor.item = item;
			base..ctor(cg_Ctor.item);
			cg_Ctor.armorComponent_0 = this;
			this.Template = template;
			this.Repairable = repairable;
			this.Buff = buffComponent;
			cg_Ctor.item.SafelyAddAttributeToList(new ItemAttribute(EItemAttributeId.ArmorZone)
			{
				Name = EItemAttributeId.ArmorZone.GetName(),
				Base = new Func<float>(cg_Ctor.method_0),
				StringValue = new Func<string>(cg_Ctor.method_1),
				DisplayType = new Func<EItemAttributeDisplayType>(cg_Ctor.method_2)
			});
			cg_Ctor.item.Attributes.Add(new ItemAttribute(EItemAttributeId.ArmorClass)
			{
				Name = EItemAttributeId.ArmorClass.GetName(),
				StringValue = new Func<string>(cg_Ctor.method_3),
				DisplayType = new Func<EItemAttributeDisplayType>(cg_Ctor.method_4)
			});
			List<ItemAttribute> attributes = cg_Ctor.item.Attributes;
			ItemAttribute itemAttribute = new ItemAttribute(EItemAttributeId.ArmorMaterial);
			itemAttribute.Name = EItemAttributeId.ArmorMaterial.GetName();
			itemAttribute.StringValue = new Func<string>(cg_Ctor.method_5);
			itemAttribute.DisplayType = new Func<EItemAttributeDisplayType>(ArmorComponent.CG_Class2278.CG_Class2278.method_1);
			attributes.Add(itemAttribute);
			if (this.ArmorType == EArmorType.Light || this.ArmorType == EArmorType.Heavy)
			{
				List<ItemAttribute> attributes2 = cg_Ctor.item.Attributes;
				ItemAttribute itemAttribute2 = new ItemAttribute(EItemAttributeId.ArmorType);
				itemAttribute2.Name = EItemAttributeId.ArmorType.GetName();
				itemAttribute2.StringValue = new Func<string>(cg_Ctor.method_6);
				itemAttribute2.DisplayType = new Func<EItemAttributeDisplayType>(ArmorComponent.CG_Class2278.CG_Class2278.method_2);
				attributes2.Add(itemAttribute2);
			}
		}

		// Token: 0x0600C5AB RID: 50603 RVA: 0x0054CC88 File Offset: 0x0054AE88
		public IEnumerable<string> UniqueLocalizedZones()
		{
			return this.GetArmorPlateColliders().Select<EArmorPlateCollider, string>(new Func<EArmorPlateCollider, string>(ArmorComponent.CG_Class2278.CG_Class2278.method_3)).Concat<string>(this.ArmorColliders.Select<EBodyPartColliderType, string>(new Func<EBodyPartColliderType, string>(ArmorComponent.CG_Class2278.CG_Class2278.method_4)))
				.Select<string, string>(new Func<string, string>(ArmorComponent.CG_Class2278.CG_Class2278.method_5))
				.Distinct<string>();
		}

		// Token: 0x0600C5AC RID: 50604 RVA: 0x001FA957 File Offset: 0x001F8B57
		public virtual bool ShotMatches(EBodyPartColliderType colliderType, EArmorPlateCollider armorPlateCollider)
		{
			if (armorPlateCollider == (EArmorPlateCollider)0)
			{
				return this.ArmorColliders.Contains(colliderType);
			}
			return this.ArmorPlateCollidersMask.HasFlag(armorPlateCollider);
		}

		// Token: 0x0600C5AD RID: 50605 RVA: 0x0054CD18 File Offset: 0x0054AF18
		public bool Deflects(Vector3 shotDirection, Vector3 hitNormal, Shot shot)
		{
			Vector3 ricochetVals = this.Template.RicochetVals;
			if (ricochetVals.x > 0f)
			{
				float num = Vector3.Angle(-shotDirection, hitNormal);
				if (num > ricochetVals.z)
				{
					float num2 = Mathf.InverseLerp(90f, ricochetVals.z, num);
					float num3 = Mathf.Lerp(ricochetVals.x, ricochetVals.y, num2);
					if (shot.Randoms.GetRandomFloat(shot.RandomSeed) < num3)
					{
						shot.DeflectedBy = this.Item.Id;
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600C5AE RID: 50606 RVA: 0x0054CDA8 File Offset: 0x0054AFA8
		public void SetPenetrationStatus(Shot shot)
		{
			if (this.Repairable.Durability <= 0f)
			{
				return;
			}
			float penetrationPower = shot.PenetrationPower;
			if (ShotSharedMethods.RealResistance(this.Repairable.Durability, (float)this.Repairable.TemplateDurability, this.ArmorClass, penetrationPower).GetPenetrationChance(penetrationPower) - shot.Randoms.GetRandomFloat(shot.RandomSeed) * 100f < 0f)
			{
				shot.BlockedBy = this.Item.Id;
				Debug.Log(">>> Shot blocked by armor piece");
			}
		}

		// Token: 0x0600C5AF RID: 50607 RVA: 0x0054CE3C File Offset: 0x0054B03C
		public float ApplyDamage(ref DamageInfo damageInfo, EBodyPartColliderType colliderType, EArmorPlateCollider armorPlateCollider, bool damageInfoIsLocal, List<ArmorComponent> armorComponents, SkillManager.FloatBuff lightVestsDamageReduction, SkillManager.FloatBuff heavyVestsDamageReduction)
		{
			EDamageType damageType = damageInfo.DamageType;
			if (!damageType.IsWeaponInduced() && damageType != EDamageType.GrenadeFragment)
			{
				return 0f;
			}
			Player player = ((damageInfo.Player != null) ? Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(damageInfo.Player.iPlayer.ProfileId) : null);
			if (player != null)
			{
				this.TryShatter(player, damageInfoIsLocal);
			}
			if (this.Repairable.Durability <= 0f)
			{
				return 0f;
			}
			if (damageInfo.DeflectedBy != null)
			{
				damageInfo.Damage /= 2f;
				damageInfo.ArmorDamage /= 2f;
				damageInfo.PenetrationPower /= 2f;
			}
			float num = this.Template.BluntThroughput;
			if (this.Template.ArmorType == EArmorType.Heavy)
			{
				num *= 1f - heavyVestsDamageReduction;
			}
			SlotItemAddress slotItemAddress = this.Item.CurrentAddress as SlotItemAddress;
			if (slotItemAddress != null)
			{
				ArmorSlot armorSlot = slotItemAddress.Slot as ArmorSlot;
				if (armorSlot != null && armorSlot.BluntDamageReduceFromSoftArmor)
				{
					num *= Singleton<GlobalConfiguration>.Instance.BluntDamageReduceFromSoftArmorMod;
				}
			}
			float penetrationPower = damageInfo.PenetrationPower;
			ArmorResistanceData armorResistanceData = ShotSharedMethods.RealResistance(this.Repairable.Durability, (float)this.Repairable.TemplateDurability, this.ArmorClass, penetrationPower);
			float num2;
			if (!(damageInfo.BlockedBy == this.Item.Id) && !(damageInfo.DeflectedBy == this.Item.Id))
			{
				if (armorPlateCollider != (EArmorPlateCollider)0)
				{
					damageInfo.Damage = 0f;
				}
				damageInfo.Damage *= armorResistanceData.CF;
				damageInfo.PenetrationPower *= armorResistanceData.CF;
				num2 = damageInfo.PenetrationPower * damageInfo.ArmorDamage * Mathf.Clamp(penetrationPower / armorResistanceData.ArmorClassResistance, 0.5f, 0.9f) * Singleton<GlobalConfiguration>.Instance.ArmorMaterials[this.Template.ArmorMaterial].Destructibility;
				if (this.Template.ArmorType == EArmorType.Light && damageInfo.DamageType == EDamageType.Melee)
				{
					damageInfo.Damage *= 1f - lightVestsDamageReduction;
				}
			}
			else
			{
				num2 = damageInfo.PenetrationPower * damageInfo.ArmorDamage * Mathf.Clamp(penetrationPower / armorResistanceData.ArmorClassResistance, 0.6f, 1.1f) * Singleton<GlobalConfiguration>.Instance.ArmorMaterials[this.Template.ArmorMaterial].Destructibility;
				damageInfo.Damage *= num * Mathf.Clamp(1f - 0.03f * (armorResistanceData.RealResistance - penetrationPower), 0.2f, 1f);
				damageInfo.StaminaBurnRate *= ((num > 0f) ? (3f / Mathf.Sqrt(num)) : 1f);
			}
			if (this.Buff.IsActive && this.Buff.BuffType == ERepairBuffType.DamageReduction)
			{
				damageInfo.Damage *= (float)this.Buff.DamageReduction;
			}
			num2 = Mathf.Max(1f, num2);
			this.ApplyDurabilityDamage(num2, armorComponents);
			return num2;
		}

		// Token: 0x0600C5B0 RID: 50608 RVA: 0x0054D1C8 File Offset: 0x0054B3C8
		public void TryShatter(Player damageSource, bool damageInfoIsLocal = true)
		{
			if (this.Material != MaterialType.GlassVisor)
			{
				return;
			}
			FaceShieldComponent itemComponent = this.Item.GetItemComponent<FaceShieldComponent>();
			if (itemComponent == null)
			{
				return;
			}
			itemComponent.StoreValidationTimestamp();
			if (damageSource == null)
			{
				return;
			}
			damageSource.FaceshieldMarkOperation(itemComponent, damageInfoIsLocal);
		}

		// Token: 0x14000359 RID: 857
		// (add) Token: 0x0600C5B1 RID: 50609 RVA: 0x0054D208 File Offset: 0x0054B408
		// (remove) Token: 0x0600C5B2 RID: 50610 RVA: 0x0054D23C File Offset: 0x0054B43C
		public static event Action<string, float, List<ArmorComponent>> OnDurabilityChanged
		{
			[CompilerGenerated]
			add
			{
				Action<string, float, List<ArmorComponent>> action = ArmorComponent._onDurabilityChanged;
				Action<string, float, List<ArmorComponent>> action2;
				do
				{
					action2 = action;
					Action<string, float, List<ArmorComponent>> action3 = (Action<string, float, List<ArmorComponent>>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<string, float, List<ArmorComponent>>>(ref ArmorComponent._onDurabilityChanged, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string, float, List<ArmorComponent>> action = ArmorComponent._onDurabilityChanged;
				Action<string, float, List<ArmorComponent>> action2;
				do
				{
					action2 = action;
					Action<string, float, List<ArmorComponent>> action3 = (Action<string, float, List<ArmorComponent>>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<string, float, List<ArmorComponent>>>(ref ArmorComponent._onDurabilityChanged, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600C5B3 RID: 50611 RVA: 0x0054D270 File Offset: 0x0054B470
		public void ApplyDurabilityDamage(float armorDamage, List<ArmorComponent> armorComponents)
		{
			this.Repairable.Durability -= armorDamage;
			this.Buff.TryDisableComponent(this.Repairable.Durability);
			if (this.Repairable.Durability < 0f)
			{
				this.Repairable.Durability = 0f;
			}
			this.Item.RaiseRefreshEvent(false, false);
			Action<string, float, List<ArmorComponent>> onDurabilityChanged = ArmorComponent._onDurabilityChanged;
			if (onDurabilityChanged == null)
			{
				return;
			}
			onDurabilityChanged(this.Item.Id, this.Repairable.Durability, armorComponents);
		}

		// Token: 0x0600C5B4 RID: 50612 RVA: 0x001FA97F File Offset: 0x001F8B7F
		public float ApplyExplosionDurabilityDamage(float armorDamage, DamageInfo damageInfo, List<ArmorComponent> armorComponents)
		{
			armorDamage *= Singleton<GlobalConfiguration>.Instance.ArmorMaterials[this.Template.ArmorMaterial].ExplosionDestructibility;
			this.TryShatterIfNeeded(damageInfo, armorDamage);
			this.ApplyDurabilityDamage(armorDamage, armorComponents);
			return armorDamage;
		}

		// Token: 0x0600C5B5 RID: 50613 RVA: 0x0054D2FC File Offset: 0x0054B4FC
		public void TryShatterIfNeeded(DamageInfo damageInfo, float modifiedArmorDamage)
		{
			if (modifiedArmorDamage / (float)this.Repairable.TemplateDurability < 0.4f)
			{
				return;
			}
			IObserverToPlayerBridge player = damageInfo.Player;
			bool flag;
			if (player == null)
			{
				flag = null != null;
			}
			else
			{
				IPlayer iPlayer = player.iPlayer;
				flag = ((iPlayer != null) ? iPlayer.ProfileId : null) != null;
			}
			if (!flag)
			{
				return;
			}
			Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(damageInfo.Player.iPlayer.ProfileId);
			if (alivePlayerByProfileID == null)
			{
				return;
			}
			this.TryShatter(alivePlayerByProfileID, true);
		}

		// Token: 0x0600C5B6 RID: 50614 RVA: 0x0054D370 File Offset: 0x0054B570
		public override string ToString()
		{
			string text = "[Armor] class {0}, ({1}/{2}), zones: {3}";
			object[] array = new object[4];
			array[0] = this.ArmorClass;
			array[1] = this.Repairable.Durability;
			array[2] = this.Repairable.MaxDurability;
			int num = 3;
			object obj;
			if (!this.ArmorColliders.Any<EBodyPartColliderType>())
			{
				obj = "None";
			}
			else
			{
				obj = string.Join(", ", this.ArmorColliders.Select<EBodyPartColliderType, string>(new Func<EBodyPartColliderType, string>(ArmorComponent.CG_Class2278.CG_Class2278.method_6)).ToArray<string>());
			}
			array[num] = obj;
			return string.Format(text, array);
		}

		// Token: 0x04009BD6 RID: 39894
		public readonly IArmorComponentTemplate Template;

		// Token: 0x04009BD7 RID: 39895
		public readonly RepairableComponent Repairable;

		// Token: 0x04009BD8 RID: 39896
		public readonly BuffComponent Buff;

		// Token: 0x04009BD9 RID: 39897
		[CompilerGenerated]
		private static Action<string, float, List<ArmorComponent>> _onDurabilityChanged;

		// Token: 0x020030A9 RID: 12457
		[CompilerGenerated]
		[Serializable]
		public class CG_Class2278
		{
			// Token: 0x06013D6C RID: 81260 RVA: 0x006DB908 File Offset: 0x006D9B08
			public string method_0(CompositeArmorComponent x)
			{
				return x.Item.ShortName.Localized(null) + ": " + x.ArmorClass.ToString();
			}

			// Token: 0x06013D6D RID: 81261 RVA: 0x0024F86F File Offset: 0x0024DA6F
			public EItemAttributeDisplayType method_1()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013D6E RID: 81262 RVA: 0x0024F872 File Offset: 0x0024DA72
			public EItemAttributeDisplayType method_2()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013D6F RID: 81263 RVA: 0x0024F875 File Offset: 0x0024DA75
			public string method_3(EArmorPlateCollider apc)
			{
				return apc.ToString();
			}

			// Token: 0x06013D70 RID: 81264 RVA: 0x0024F884 File Offset: 0x0024DA84
			public string method_4(EBodyPartColliderType ac)
			{
				return ac.ToString();
			}

			// Token: 0x06013D71 RID: 81265 RVA: 0x0024F893 File Offset: 0x0024DA93
			public string method_5(string zone)
			{
				return ("Armor Zone " + zone).Localized(null);
			}

			// Token: 0x06013D72 RID: 81266 RVA: 0x0024F8A6 File Offset: 0x0024DAA6
			public string method_6(EBodyPartColliderType x)
			{
				return x.ToString();
			}

			// Token: 0x040108FC RID: 67836
			public static readonly ArmorComponent.CG_Class2278 CG_Class2278 = new ArmorComponent.CG_Class2278();

			// Token: 0x040108FD RID: 67837
			public static Func<CompositeArmorComponent, string> func_0;

			// Token: 0x040108FE RID: 67838
			public static Func<EItemAttributeDisplayType> func_1;

			// Token: 0x040108FF RID: 67839
			public static Func<EItemAttributeDisplayType> func_2;

			// Token: 0x04010900 RID: 67840
			public static Func<EArmorPlateCollider, string> func_3;

			// Token: 0x04010901 RID: 67841
			public static Func<EBodyPartColliderType, string> func_4;

			// Token: 0x04010902 RID: 67842
			public static Func<string, string> func_5;

			// Token: 0x04010903 RID: 67843
			public static Func<EBodyPartColliderType, string> func_6;
		}

		// Token: 0x020030AA RID: 12458
		[CompilerGenerated]
		public class CG_Ctor
		{
			// Token: 0x06013D74 RID: 81268 RVA: 0x0024F8BD File Offset: 0x0024DABD
			public float method_0()
			{
				return (float)this.armorComponent_0.UniqueLocalizedZones().Count<string>();
			}

			// Token: 0x06013D75 RID: 81269 RVA: 0x006DB940 File Offset: 0x006D9B40
			public string method_1()
			{
				IEnumerable<string> enumerable = this.armorComponent_0.UniqueLocalizedZones();
				return string.Join("\n", enumerable);
			}

			// Token: 0x06013D76 RID: 81270 RVA: 0x0024F8D0 File Offset: 0x0024DAD0
			public EItemAttributeDisplayType method_2()
			{
				if (this.armorComponent_0.UniqueLocalizedZones().Count<string>() <= 1)
				{
					return EItemAttributeDisplayType.Compact;
				}
				return EItemAttributeDisplayType.CompactWithTooltip;
			}

			// Token: 0x06013D77 RID: 81271 RVA: 0x006DB964 File Offset: 0x006D9B64
			public string method_3()
			{
				CompositeArmorComponent[] array = this.item.GetItemComponentsInChildren<CompositeArmorComponent>(true).ToArray<CompositeArmorComponent>();
				if (array.Length > 1)
				{
					return array.Select<CompositeArmorComponent, string>(new Func<CompositeArmorComponent, string>(ArmorComponent.CG_Class2278.CG_Class2278.method_0)).CastToStringValue<string>("\n", true);
				}
				return this.armorComponent_0.ArmorClass.ToString();
			}

			// Token: 0x06013D78 RID: 81272 RVA: 0x0024F8E8 File Offset: 0x0024DAE8
			public EItemAttributeDisplayType method_4()
			{
				if (this.item.GetItemComponentsInChildren<CompositeArmorComponent>(true).ToArray<CompositeArmorComponent>().Length <= 1)
				{
					return EItemAttributeDisplayType.Compact;
				}
				return EItemAttributeDisplayType.CompactWithTooltip;
			}

			// Token: 0x06013D79 RID: 81273 RVA: 0x006DB9D0 File Offset: 0x006D9BD0
			public string method_5()
			{
				return ("Mat" + this.armorComponent_0.Template.ArmorMaterial.ToString()).Localized(null);
			}

			// Token: 0x06013D7A RID: 81274 RVA: 0x006DBA0C File Offset: 0x006D9C0C
			public string method_6()
			{
				return this.armorComponent_0.ArmorType.ToString().Localized(null);
			}

			// Token: 0x04010904 RID: 67844
			public ArmorComponent armorComponent_0;

			// Token: 0x04010905 RID: 67845
			public Item item;
		}
	}
}

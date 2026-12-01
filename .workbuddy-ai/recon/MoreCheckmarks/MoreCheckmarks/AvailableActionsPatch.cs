using System;
using System.Collections.Generic;
using EFT;
using EFT.Interactive;
using EFT.UI;
using HarmonyLib;
using UnityEngine;

namespace MoreCheckmarks
{
	// Token: 0x02000008 RID: 8
	[HarmonyPatch]
	internal class AvailableActionsPatch
	{
		// Token: 0x0600001A RID: 26 RVA: 0x00005A9C File Offset: 0x00003C9C
		[HarmonyPatch(typeof(GClass1726), "smethod_3")]
		private static void Postfix(GamePlayerOwner owner, LootItem lootItem, ref GClass2805 __result)
		{
			try
			{
				foreach (GClass2804 gclass in __result.Actions)
				{
					if (gclass.Name.Equals("Take"))
					{
						List<string> list = null;
						NeededStruct needed = MoreCheckmarksMod.GetNeeded(lootItem.TemplateId, ref list);
						string text = "";
						MoreCheckmarksMod.GetNeededCraft(lootItem.TemplateId, ref text, false);
						bool flag = ItemUiContext.Instance.IsInWishList(lootItem.TemplateId);
						bool flag2 = MoreCheckmarksMod.IsQuestItem(owner.Player.Profile.QuestsData, lootItem.TemplateId);
						if (needed.foundNeeded)
						{
							if (flag && MoreCheckmarksMod.wishlistPriority > MoreCheckmarksMod.hideoutPriority)
							{
								if (flag2 && MoreCheckmarksMod.questPriority > MoreCheckmarksMod.wishlistPriority)
								{
									gclass.Name = "<font=\"BenderBold\"><color=#FFE433>Take</color></font>";
									break;
								}
								gclass.Name = "<font=\"BenderBold\"><color=#" + ColorUtility.ToHtmlStringRGB(MoreCheckmarksMod.wishlistColor) + ">Take</color></font>";
								break;
							}
							else
							{
								if (flag2 && MoreCheckmarksMod.questPriority > MoreCheckmarksMod.hideoutPriority)
								{
									gclass.Name = "<font=\"BenderBold\"><color=#FFE433>Take</color></font>";
									break;
								}
								gclass.Name = "<font=\"BenderBold\"><color=#" + ColorUtility.ToHtmlStringRGB(MoreCheckmarksMod.needMoreColor) + ">Take</color></font>";
								break;
							}
						}
						else if (needed.foundFulfilled)
						{
							if (flag && MoreCheckmarksMod.wishlistPriority > MoreCheckmarksMod.hideoutPriority)
							{
								if (flag2 && MoreCheckmarksMod.questPriority > MoreCheckmarksMod.wishlistPriority)
								{
									gclass.Name = "<font=\"BenderBold\"><color=#FFE433>Take</color></font>";
									break;
								}
								gclass.Name = "<font=\"BenderBold\"><color=#" + ColorUtility.ToHtmlStringRGB(MoreCheckmarksMod.wishlistColor) + ">Take</color></font>";
								break;
							}
							else if (MoreCheckmarksMod.fulfilledAnyCanBeUpgraded)
							{
								if (flag2 && MoreCheckmarksMod.questPriority > MoreCheckmarksMod.hideoutPriority)
								{
									gclass.Name = "<font=\"BenderBold\"><color=#FFE433>Take</color></font>";
									break;
								}
								gclass.Name = "<font=\"BenderBold\"><color=#" + ColorUtility.ToHtmlStringRGB(MoreCheckmarksMod.fulfilledColor) + ">Take</color></font>";
								break;
							}
							else if (needed.possessedCount >= needed.requiredCount)
							{
								if (flag2 && MoreCheckmarksMod.questPriority > MoreCheckmarksMod.hideoutPriority)
								{
									gclass.Name = "<font=\"BenderBold\"><color=#FFE433>Take</color></font>";
									break;
								}
								gclass.Name = "<font=\"BenderBold\"><color=#" + ColorUtility.ToHtmlStringRGB(MoreCheckmarksMod.fulfilledColor) + ">Take</color></font>";
								break;
							}
							else
							{
								if (flag2 && MoreCheckmarksMod.questPriority > MoreCheckmarksMod.hideoutPriority)
								{
									gclass.Name = "<font=\"BenderBold\"><color=#FFE433>Take</color></font>";
									break;
								}
								gclass.Name = "<font=\"BenderBold\"><color=#" + ColorUtility.ToHtmlStringRGB(MoreCheckmarksMod.needMoreColor) + ">Take</color></font>";
								break;
							}
						}
						else if (flag)
						{
							if (flag2 && MoreCheckmarksMod.questPriority > MoreCheckmarksMod.wishlistPriority)
							{
								gclass.Name = "<font=\"BenderBold\"><color=#FFE433>Take</color></font>";
								break;
							}
							gclass.Name = "<font=\"BenderBold\"><color=#" + ColorUtility.ToHtmlStringRGB(MoreCheckmarksMod.wishlistColor) + ">Take</color></font>";
							break;
						}
						else
						{
							if (flag2)
							{
								gclass.Name = "<font=\"BenderBold\"><color=#FFE433>Take</color></font>";
								break;
							}
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				MoreCheckmarksMod.LogError("Failed to process available actions for loose item: " + ex.Message + "\n" + ex.StackTrace);
			}
		}
	}
}

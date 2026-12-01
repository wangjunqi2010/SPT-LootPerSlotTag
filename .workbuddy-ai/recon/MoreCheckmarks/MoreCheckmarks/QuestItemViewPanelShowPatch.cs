using System;
using System.Collections.Generic;
using System.Linq;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.UI;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MoreCheckmarks
{
	// Token: 0x02000005 RID: 5
	[HarmonyPatch]
	internal class QuestItemViewPanelShowPatch
	{
		// Token: 0x06000012 RID: 18 RVA: 0x00004D90 File Offset: 0x00002F90
		[HarmonyPatch(typeof(QuestItemViewPanel), "Show")]
		private static bool Prefix(Profile profile, Item item, SimpleTooltip tooltip, QuestItemViewPanel __instance, ref Image ____questIconImage, ref Sprite ____foundInRaidSprite, ref string ___string_5, ref SimpleTooltip ___simpleTooltip_0, TextMeshProUGUI ____questItemLabel)
		{
			try
			{
				__instance.HideGameObject();
				int num = 0;
				int num2 = 0;
				if (profile != null)
				{
					IEnumerable<Item> enumerable = Singleton<HideoutClass>.Instance.AllStashItems.Where<Item>((Item x) => x.TemplateId == item.TemplateId);
					if (enumerable == null)
					{
						goto IL_00A2;
					}
					using (IEnumerator<Item> enumerator = enumerable.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Item item2 = enumerator.Current;
							if (item2.MarkedAsSpawnedInSession)
							{
								num2 += item2.StackObjectsCount;
							}
							num += item2.StackObjectsCount;
						}
						goto IL_00A2;
					}
				}
				MoreCheckmarksMod.LogError("Profile null for item " + item.Template.Name);
				IL_00A2:
				List<string> list = new List<string>();
				NeededStruct needed = MoreCheckmarksMod.GetNeeded(item.TemplateId, ref list);
				string text = "";
				bool flag = MoreCheckmarksMod.showCraft && MoreCheckmarksMod.GetNeededCraft(item.TemplateId, ref text, true);
				MoreCheckmarksMod.QuestPair questPair;
				MoreCheckmarksMod.questDataStartByItemTemplateID.TryGetValue(item.TemplateId, out questPair);
				MoreCheckmarksMod.QuestPair questPair2;
				MoreCheckmarksMod.questDataCompleteByItemTemplateID.TryGetValue(item.TemplateId, out questPair2);
				bool flag2 = item.MarkedAsSpawnedInSession && ((item.QuestItem || MoreCheckmarksMod.includeFutureQuests) ? ((questPair != null && questPair.questData.Count > 0) || (questPair2 != null && questPair2.questData.Count > 0)) : (___string_5 != null && ___string_5.Contains("quest")));
				bool flag3 = ItemUiContext.Instance.IsInWishList(item.TemplateId);
				List<List<KeyValuePair<string, int>>> barters = MoreCheckmarksMod.GetBarters(item.TemplateId);
				bool flag4 = false;
				if (barters != null)
				{
					for (int i = 0; i < barters.Count; i++)
					{
						if (barters[i] != null && barters[i].Count > 0)
						{
							flag4 = true;
							break;
						}
					}
				}
				if (____questItemLabel != null)
				{
					if (flag2)
					{
						____questItemLabel.text = "QUEST ITEM";
					}
					____questItemLabel.gameObject.SetActive(flag2);
				}
				MoreCheckmarksMod.neededFor[0] = false;
				MoreCheckmarksMod.neededFor[1] = needed.foundNeeded || needed.foundFulfilled;
				MoreCheckmarksMod.neededFor[2] = flag3;
				MoreCheckmarksMod.neededFor[3] = false;
				MoreCheckmarksMod.neededFor[4] = false;
				int num3 = -1;
				int num4 = -1;
				for (int j = 0; j < 5; j++)
				{
					if (MoreCheckmarksMod.neededFor[j] && MoreCheckmarksMod.priorities[j] > num4)
					{
						num3 = j;
						num4 = MoreCheckmarksMod.priorities[j];
					}
				}
				if (num3 > -1)
				{
					if (num3 == 1)
					{
						if (needed.foundNeeded)
						{
							QuestItemViewPanelShowPatch.SetCheckmark(__instance, ____questIconImage, ____foundInRaidSprite, MoreCheckmarksMod.needMoreColor);
						}
						else if (needed.foundFulfilled)
						{
							if (MoreCheckmarksMod.fulfilledAnyCanBeUpgraded)
							{
								QuestItemViewPanelShowPatch.SetCheckmark(__instance, ____questIconImage, ____foundInRaidSprite, MoreCheckmarksMod.fulfilledColor);
							}
							else if (needed.possessedCount >= needed.requiredCount)
							{
								QuestItemViewPanelShowPatch.SetCheckmark(__instance, ____questIconImage, ____foundInRaidSprite, MoreCheckmarksMod.fulfilledColor);
							}
							else
							{
								QuestItemViewPanelShowPatch.SetCheckmark(__instance, ____questIconImage, ____foundInRaidSprite, MoreCheckmarksMod.needMoreColor);
							}
						}
					}
					else
					{
						QuestItemViewPanelShowPatch.SetCheckmark(__instance, ____questIconImage, ____foundInRaidSprite, MoreCheckmarksMod.colors[num3]);
					}
				}
				else if (item.MarkedAsSpawnedInSession)
				{
					QuestItemViewPanelShowPatch.SetCheckmark(__instance, ____questIconImage, ____foundInRaidSprite, Color.white);
				}
				QuestItemViewPanelShowPatch.SetTooltip(profile, list, ref ___string_5, ref ___simpleTooltip_0, ref tooltip, item, questPair, questPair2, num, num2, needed.requiredCount, flag3, barters, flag4, flag, text);
				return false;
			}
			catch (Exception ex)
			{
				if (item != null)
				{
					MoreCheckmarksMod.LogError(string.Concat(new string[]
					{
						"QuestItemViewPanelShowPatch failed on item: ",
						item.TemplateId,
						" named ",
						GClass1720.LocalizedName(item),
						":\n",
						ex.Message,
						":\n",
						ex.StackTrace
					}));
				}
				else
				{
					MoreCheckmarksMod.LogError("QuestItemViewPanelShowPatch failed, item null:\n" + ex.Message + ":\n" + ex.StackTrace);
				}
			}
			return true;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000051D8 File Offset: 0x000033D8
		private static void SetCheckmark(QuestItemViewPanel __instance, Image ____questIconImage, Sprite sprite, Color color)
		{
			try
			{
				__instance.ShowGameObject();
				____questIconImage.sprite = sprite;
				____questIconImage.color = color;
			}
			catch
			{
				MoreCheckmarksMod.LogError("SetCheckmark failed");
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00005218 File Offset: 0x00003418
		private static void SetTooltip(Profile profile, List<string> areaNames, ref string ___string_5, ref SimpleTooltip ___simpleTooltip_0, ref SimpleTooltip tooltip, Item item, MoreCheckmarksMod.QuestPair startQuests, MoreCheckmarksMod.QuestPair completeQuests, int possessedCount, int possessedQuestCount, int requiredCount, bool wishlist, List<List<KeyValuePair<string, int>>> bartersByTrader, bool gotBarters, bool craftRequired, string craftTooltip)
		{
			try
			{
				___string_5 = string.Concat(new string[]
				{
					GClass1720.Localized("STASH", null),
					": <color=#dd831a>",
					possessedQuestCount.ToString(),
					"</color>/",
					possessedCount.ToString()
				});
				if (item.MarkedAsSpawnedInSession)
				{
					___string_5 = ___string_5 + "\n" + GClass1720.Localized("Item found in raid", null);
				}
				bool flag = false;
				if (item.MarkedAsSpawnedInSession)
				{
					if (MoreCheckmarksMod.includeFutureQuests)
					{
						string text = "<color=#dd831a>";
						bool flag2 = false;
						bool flag3 = false;
						int num = 0;
						if (startQuests != null)
						{
							if (startQuests.questData.Count > 0)
							{
								flag2 = true;
								num = startQuests.count;
							}
							if (startQuests.questData.Count > 1)
							{
								flag3 = true;
							}
							int count = startQuests.questData.Count;
							int num2 = 0;
							foreach (KeyValuePair<string, string> keyValuePair in startQuests.questData)
							{
								string text2 = GClass1720.Localized(keyValuePair.Key, null);
								if (keyValuePair.Key.Equals(text2))
								{
									if (GClass1191.IsNullOrEmpty(keyValuePair.Value))
									{
										text += "Unknown Quest";
									}
									else
									{
										text += keyValuePair.Value;
									}
								}
								else
								{
									text += text2;
								}
								if (num2 != count - 1)
								{
									text += ",\n  ";
								}
								else
								{
									text += "</color>";
								}
								num2++;
							}
						}
						if (flag2)
						{
							flag = true;
							___string_5 = string.Concat(new string[]
							{
								"\nNeeded (",
								possessedQuestCount.ToString(),
								"/",
								num.ToString(),
								") to start quest",
								flag3 ? "s" : "",
								":\n  ",
								text
							});
						}
						string text3 = "<color=#dd831a>";
						bool flag4 = false;
						bool flag5 = false;
						if (completeQuests != null)
						{
							if (completeQuests.questData.Count > 0)
							{
								flag4 = true;
								num = completeQuests.count;
							}
							if (completeQuests.questData.Count > 1)
							{
								flag5 = true;
							}
							int count2 = completeQuests.questData.Count;
							int num3 = 0;
							foreach (KeyValuePair<string, string> keyValuePair2 in completeQuests.questData)
							{
								string text4 = GClass1720.Localized(keyValuePair2.Key, null);
								if (keyValuePair2.Key.Equals(text4))
								{
									if (GClass1191.IsNullOrEmpty(keyValuePair2.Value))
									{
										text3 += "Unknown Quest";
									}
									else
									{
										text3 += keyValuePair2.Value;
									}
								}
								else
								{
									text3 += text4;
								}
								if (num3 != count2 - 1)
								{
									text3 += ",\n  ";
								}
								else
								{
									text3 += "</color>";
								}
								num3++;
							}
						}
						if (flag4)
						{
							flag = true;
							___string_5 = string.Concat(new string[]
							{
								___string_5,
								"\nNeeded (",
								possessedQuestCount.ToString(),
								"/",
								num.ToString(),
								") to complete quest",
								flag5 ? "s" : "",
								":\n  ",
								text3
							});
						}
					}
					else
					{
						RawQuestClass rawQuestClass = null;
						ConditionItem conditionItem = null;
						foreach (QuestDataClass questDataClass in profile.QuestsData)
						{
							if (questDataClass.Status == 2 && questDataClass.Template != null)
							{
								foreach (KeyValuePair<EQuestStatus, GClass3091> keyValuePair3 in questDataClass.Template.Conditions)
								{
									EQuestStatus equestStatus;
									GClass3091 gclass;
									GClass681.Deconstruct<EQuestStatus, GClass3091>(keyValuePair3, ref equestStatus, ref gclass);
									foreach (Condition condition in gclass)
									{
										ConditionItem conditionItem2;
										if (!questDataClass.CompletedConditions.Contains(condition.id) && (conditionItem2 = condition as ConditionItem) != null && conditionItem2.target.Contains(item.TemplateId))
										{
											rawQuestClass = questDataClass.Template;
											conditionItem = conditionItem2;
											break;
										}
									}
								}
							}
						}
						if (rawQuestClass != null)
						{
							string text5 = "<color=#dd831a>" + rawQuestClass.Name + "</color>";
							if (item.QuestItem)
							{
								flag = true;
								___string_5 += string.Format(GClass1720.Localized("\nItem is related to an active {0} quest", null), text5);
							}
							Weapon weapon;
							ConditionWeaponAssembly conditionWeaponAssembly;
							if (!flag && (weapon = item as Weapon) != null && (conditionWeaponAssembly = conditionItem as ConditionWeaponAssembly) != null && Inventory.IsWeaponFitsCondition(weapon, conditionWeaponAssembly, false))
							{
								flag = true;
								___string_5 += string.Format(GClass1720.Localized("\nItem fits the active {0} quest requirements", null), text5);
							}
							if (!flag && item.MarkedAsSpawnedInSession)
							{
								flag = true;
								___string_5 += string.Format(GClass1720.Localized("\nItem that has been found in raid for the {0} quest", null), text5);
							}
						}
					}
				}
				bool flag6 = areaNames.Count > 0;
				string text6 = "";
				for (int i = 0; i < areaNames.Count; i++)
				{
					text6 = text6 + "\n  " + areaNames[i];
				}
				if (!text6.Equals(""))
				{
					___string_5 += string.Format("\nNeeded ({1}/{2}) for area" + ((areaNames.Count == 1) ? "" : "s") + ":{0}", text6, possessedCount, requiredCount);
				}
				if (wishlist)
				{
					___string_5 += string.Format("\nOn {0}", "<color=#" + ColorUtility.ToHtmlStringRGB(MoreCheckmarksMod.wishlistColor) + ">Wish List</color>");
				}
				if (craftRequired)
				{
					___string_5 += string.Format("\nNeeded for crafting:{0}", craftTooltip);
				}
				if (gotBarters)
				{
					bool flag7 = false;
					if (bartersByTrader != null)
					{
						for (int j = 0; j < bartersByTrader.Count; j++)
						{
							if (bartersByTrader[j] != null && bartersByTrader[j].Count > 0)
							{
								if (!flag7)
								{
									___string_5 = ___string_5 + "\n" + GClass1720.Localized("Barter", null) + ":";
									flag7 = true;
								}
								string text7 = "\n With " + ((MoreCheckmarksMod.traders.Length > j) ? MoreCheckmarksMod.traders[j] : ("Custom Trader " + j.ToString())) + ":";
								for (int k = 0; k < bartersByTrader[j].Count; k++)
								{
									text7 = string.Concat(new string[]
									{
										text7,
										"\n  <color=#",
										ColorUtility.ToHtmlStringRGB(MoreCheckmarksMod.barterColor),
										">",
										GClass1720.LocalizedName(bartersByTrader[j][k].Key),
										"</color> (",
										bartersByTrader[j][k].Value.ToString(),
										")"
									});
								}
								___string_5 += text7;
							}
						}
					}
				}
				if (flag || flag6 || wishlist || gotBarters || craftRequired || item.MarkedAsSpawnedInSession)
				{
					___simpleTooltip_0 = tooltip;
				}
			}
			catch
			{
				MoreCheckmarksMod.LogError("SetToolTip failed");
			}
		}
	}
}

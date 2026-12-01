using System;
using System.Collections.Generic;
using EFT.Quests;
using HarmonyLib;

namespace MoreCheckmarks
{
	// Token: 0x02000009 RID: 9
	[HarmonyPatch]
	internal class QuestClassStatusPatch
	{
		// Token: 0x0600001C RID: 28 RVA: 0x000020F7 File Offset: 0x000002F7
		[HarmonyPatch(typeof(QuestClass), "set_QuestStatus")]
		private static void Prefix(QuestClass __instance)
		{
			QuestClassStatusPatch.preStatus = __instance.QuestStatus;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00005DD8 File Offset: 0x00003FD8
		[HarmonyPatch(typeof(QuestClass), "set_QuestStatus")]
		private static void Postfix(QuestClass __instance)
		{
			if (__instance == null)
			{
				MoreCheckmarksMod.LogError("Attempted setting queststatus but instance is null");
				return;
			}
			if (__instance.Template == null)
			{
				return;
			}
			MoreCheckmarksMod.LogInfo("Quest " + __instance.Template.Name + " queststatus set to " + __instance.QuestStatus.ToString());
			try
			{
				if (__instance.QuestStatus != QuestClassStatusPatch.preStatus)
				{
					switch (__instance.QuestStatus)
					{
					case 2:
					{
						Dictionary<string, int> dictionary;
						if (QuestClassStatusPatch.preStatus == 1 && MoreCheckmarksMod.neededStartItemsByQuest.TryGetValue(__instance.Template.Id, out dictionary))
						{
							foreach (KeyValuePair<string, int> keyValuePair in dictionary)
							{
								MoreCheckmarksMod.QuestPair questPair;
								if (MoreCheckmarksMod.questDataStartByItemTemplateID.TryGetValue(keyValuePair.Key, out questPair))
								{
									questPair.questData.Remove(__instance.Template.Id);
									questPair.count -= keyValuePair.Value;
									if (questPair.questData.Count == 0)
									{
										MoreCheckmarksMod.questDataStartByItemTemplateID.Remove(keyValuePair.Key);
									}
								}
							}
							MoreCheckmarksMod.neededStartItemsByQuest.Remove(__instance.Template.Id);
						}
						break;
					}
					case 4:
					case 5:
					case 8:
					{
						Dictionary<string, int> dictionary2;
						if (MoreCheckmarksMod.neededCompleteItemsByQuest.TryGetValue(__instance.Template.Id, out dictionary2))
						{
							foreach (KeyValuePair<string, int> keyValuePair2 in dictionary2)
							{
								MoreCheckmarksMod.QuestPair questPair2;
								if (MoreCheckmarksMod.questDataCompleteByItemTemplateID.TryGetValue(keyValuePair2.Key, out questPair2))
								{
									questPair2.questData.Remove(__instance.Template.Id);
									questPair2.count -= keyValuePair2.Value;
									if (questPair2.questData.Count == 0)
									{
										MoreCheckmarksMod.questDataCompleteByItemTemplateID.Remove(keyValuePair2.Key);
									}
								}
							}
							MoreCheckmarksMod.neededCompleteItemsByQuest.Remove(__instance.Template.Id);
						}
						break;
					}
					}
				}
			}
			catch (Exception ex)
			{
				MoreCheckmarksMod.LogError(string.Concat(new string[]
				{
					"Failed to process change in status for quest ",
					__instance.Template.Name,
					" to ",
					__instance.QuestStatus.ToString(),
					": ",
					ex.Message,
					"\n",
					ex.StackTrace
				}));
			}
		}

		// Token: 0x0400002C RID: 44
		private static EQuestStatus preStatus;
	}
}

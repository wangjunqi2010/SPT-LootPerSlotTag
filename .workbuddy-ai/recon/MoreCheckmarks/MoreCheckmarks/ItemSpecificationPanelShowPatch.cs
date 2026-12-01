using System;
using System.Reflection;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using UnityEngine.UI;

namespace MoreCheckmarks
{
	// Token: 0x02000007 RID: 7
	[HarmonyPatch]
	internal class ItemSpecificationPanelShowPatch
	{
		// Token: 0x06000018 RID: 24 RVA: 0x00005A2C File Offset: 0x00003C2C
		[HarmonyPatch(typeof(ItemSpecificationPanel), "method_2")]
		private static void Postfix(ref Item ___item_0, ref QuestItemViewPanel ____questItemViewPanel)
		{
			try
			{
				if (____questItemViewPanel != null)
				{
					BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
					Image image = typeof(QuestItemViewPanel).GetField("_questIconImage", bindingFlags).GetValue(____questItemViewPanel) as Image;
					if (image != null)
					{
						image.sprite = MoreCheckmarksMod.whiteCheckmark;
					}
				}
			}
			catch
			{
				MoreCheckmarksMod.LogError("ItemSpecificationPanelShowPatch failed");
			}
		}
	}
}

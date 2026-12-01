using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Aki.Common.Http;
using BepInEx;
using Comfort.Common;
using EFT.Hideout;
using EFT.Quests;
using HarmonyLib;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;

namespace MoreCheckmarks
{
	// Token: 0x02000003 RID: 3
	[BepInPlugin("VIP.TommySoucy.MoreCheckmarks", "MoreCheckmarks", "1.5.9")]
	public class MoreCheckmarksMod : BaseUnityPlugin
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002064 File Offset: 0x00000264
		private void Start()
		{
			base.Logger.LogInfo("MoreCheckmarks Started");
			MoreCheckmarksMod.modInstance = this;
			this.Init();
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002110 File Offset: 0x00000310
		private void Init()
		{
			MoreCheckmarksMod.modPath = Path.GetDirectoryName(Assembly.GetAssembly(typeof(MoreCheckmarksMod)).Location);
			MoreCheckmarksMod.modPath.Replace('\\', '/');
			this.LoadConfig();
			this.LoadAssets();
			this.LoadData();
			MoreCheckmarksMod.DoPatching();
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002164 File Offset: 0x00000364
		public void LoadData()
		{
			MoreCheckmarksMod.LogInfo("Loading data");
			MoreCheckmarksMod.LogInfo("\tQuests");
			JArray jarray = JArray.Parse(RequestHandler.GetJson("/MoreCheckmarksRoutes/quests", false));
			MoreCheckmarksMod.questDataStartByItemTemplateID.Clear();
			MoreCheckmarksMod.neededStartItemsByQuest.Clear();
			MoreCheckmarksMod.questDataCompleteByItemTemplateID.Clear();
			MoreCheckmarksMod.neededCompleteItemsByQuest.Clear();
			for (int i = 0; i < jarray.Count; i++)
			{
				JArray jarray2 = jarray[i]["conditions"]["AvailableForFinish"] as JArray;
				for (int j = 0; j < jarray2.Count; j++)
				{
					if (jarray2[j]["_parent"].ToString().Equals("HandoverItem"))
					{
						JArray jarray3 = jarray2[j]["_props"]["target"] as JArray;
						for (int k = 0; k < jarray3.Count; k++)
						{
							MoreCheckmarksMod.QuestPair questPair;
							if (MoreCheckmarksMod.questDataCompleteByItemTemplateID.TryGetValue(jarray3[k].ToString(), out questPair))
							{
								if (!questPair.questData.ContainsKey(jarray[i]["name"].ToString()))
								{
									questPair.questData.Add(jarray[i]["name"].ToString(), jarray[i]["QuestName"].ToString());
								}
								int num;
								int.TryParse(jarray2[j]["_props"]["value"].ToString(), out num);
								questPair.count += num;
							}
							else
							{
								MoreCheckmarksMod.QuestPair questPair2 = new MoreCheckmarksMod.QuestPair();
								questPair2.questData.Add(jarray[i]["name"].ToString(), jarray[i]["QuestName"].ToString());
								int num2;
								int.TryParse(jarray2[j]["_props"]["value"].ToString(), out num2);
								questPair2.count = num2;
								MoreCheckmarksMod.questDataCompleteByItemTemplateID.Add(jarray3[k].ToString(), questPair2);
							}
							Dictionary<string, int> dictionary;
							if (MoreCheckmarksMod.neededCompleteItemsByQuest.TryGetValue(jarray[i]["_id"].ToString(), out dictionary))
							{
								if (!dictionary.ContainsKey(jarray3[k].ToString()))
								{
									dictionary.Add(jarray3[k].ToString(), 0);
								}
								int num3;
								int.TryParse(jarray2[j]["_props"]["value"].ToString(), out num3);
								Dictionary<string, int> dictionary2 = dictionary;
								string text = jarray3[k].ToString();
								dictionary2[text] += num3;
							}
							else
							{
								Dictionary<string, int> dictionary3 = new Dictionary<string, int>();
								int num4;
								int.TryParse(jarray2[j]["_props"]["value"].ToString(), out num4);
								dictionary3.Add(jarray3[k].ToString(), num4);
								MoreCheckmarksMod.neededCompleteItemsByQuest.Add(jarray[i]["_id"].ToString(), dictionary3);
							}
						}
					}
					if (jarray2[j]["_parent"].ToString().Equals("FindItem"))
					{
						JArray jarray4 = jarray2[j]["_props"]["target"] as JArray;
						for (int l = 0; l < jarray4.Count; l++)
						{
							bool flag = false;
							for (int m = 0; m < jarray2.Count; m++)
							{
								if (jarray2[m]["_parent"].ToString().Equals("HandoverItem"))
								{
									JArray jarray5 = jarray2[m]["_props"]["target"] as JArray;
									int num5;
									int num6;
									if (jarray5 != null && this.StringJArrayContainsString(jarray5, jarray4[l].ToString()) && (!int.TryParse(jarray2[m]["_props"]["value"].ToString(), out num5) || !int.TryParse(jarray2[j]["_props"]["value"].ToString(), out num6) || num5 == num6))
									{
										flag = true;
										break;
									}
								}
							}
							if (!flag)
							{
								MoreCheckmarksMod.QuestPair questPair3;
								if (MoreCheckmarksMod.questDataCompleteByItemTemplateID.TryGetValue(jarray4[l].ToString(), out questPair3))
								{
									if (!questPair3.questData.ContainsKey(jarray[i]["name"].ToString()))
									{
										questPair3.questData.Add(jarray[i]["name"].ToString(), jarray[i]["QuestName"].ToString());
									}
									int num7;
									int.TryParse(jarray2[j]["_props"]["value"].ToString(), out num7);
									questPair3.count += num7;
								}
								else
								{
									MoreCheckmarksMod.QuestPair questPair4 = new MoreCheckmarksMod.QuestPair();
									questPair4.questData.Add(jarray[i]["name"].ToString(), jarray[i]["QuestName"].ToString());
									int num8;
									int.TryParse(jarray2[j]["_props"]["value"].ToString(), out num8);
									questPair4.count = num8;
									MoreCheckmarksMod.questDataCompleteByItemTemplateID.Add(jarray4[l].ToString(), questPair4);
								}
								Dictionary<string, int> dictionary4;
								if (MoreCheckmarksMod.neededCompleteItemsByQuest.TryGetValue(jarray[i]["_id"].ToString(), out dictionary4))
								{
									if (!dictionary4.ContainsKey(jarray4[l].ToString()))
									{
										dictionary4.Add(jarray4[l].ToString(), 0);
									}
									int num9;
									int.TryParse(jarray2[j]["_props"]["value"].ToString(), out num9);
									Dictionary<string, int> dictionary2 = dictionary4;
									string text = jarray4[l].ToString();
									dictionary2[text] += num9;
								}
								else
								{
									Dictionary<string, int> dictionary5 = new Dictionary<string, int>();
									int num10;
									int.TryParse(jarray2[j]["_props"]["value"].ToString(), out num10);
									dictionary5.Add(jarray4[l].ToString(), num10);
									MoreCheckmarksMod.neededCompleteItemsByQuest.Add(jarray[i]["_id"].ToString(), dictionary5);
								}
							}
						}
					}
					if (jarray2[j]["_parent"].ToString().Equals("LeaveItemAtLocation"))
					{
						JArray jarray6 = jarray2[j]["_props"]["target"] as JArray;
						for (int n = 0; n < jarray6.Count; n++)
						{
							MoreCheckmarksMod.QuestPair questPair5;
							if (MoreCheckmarksMod.questDataCompleteByItemTemplateID.TryGetValue(jarray6[n].ToString(), out questPair5))
							{
								if (!questPair5.questData.ContainsKey(jarray[i]["name"].ToString()))
								{
									questPair5.questData.Add(jarray[i]["name"].ToString(), jarray[i]["QuestName"].ToString());
								}
								int num11;
								int.TryParse(jarray2[j]["_props"]["value"].ToString(), out num11);
								questPair5.count += num11;
							}
							else
							{
								MoreCheckmarksMod.QuestPair questPair6 = new MoreCheckmarksMod.QuestPair();
								questPair6.questData.Add(jarray[i]["name"].ToString(), jarray[i]["QuestName"].ToString());
								int num12;
								int.TryParse(jarray2[j]["_props"]["value"].ToString(), out num12);
								questPair6.count = num12;
								MoreCheckmarksMod.questDataCompleteByItemTemplateID.Add(jarray6[n].ToString(), questPair6);
							}
							Dictionary<string, int> dictionary6;
							if (MoreCheckmarksMod.neededCompleteItemsByQuest.TryGetValue(jarray[i]["_id"].ToString(), out dictionary6))
							{
								if (!dictionary6.ContainsKey(jarray6[n].ToString()))
								{
									dictionary6.Add(jarray6[n].ToString(), 0);
								}
								int num13;
								int.TryParse(jarray2[j]["_props"]["value"].ToString(), out num13);
								Dictionary<string, int> dictionary2 = dictionary6;
								string text = jarray6[n].ToString();
								dictionary2[text] += num13;
							}
							else
							{
								Dictionary<string, int> dictionary7 = new Dictionary<string, int>();
								int num14;
								int.TryParse(jarray2[j]["_props"]["value"].ToString(), out num14);
								dictionary7.Add(jarray6[n].ToString(), num14);
								MoreCheckmarksMod.neededCompleteItemsByQuest.Add(jarray[i]["_id"].ToString(), dictionary7);
							}
						}
					}
					if (jarray2[j]["_parent"].ToString().Equals("PlaceBeacon"))
					{
						JArray jarray7 = jarray2[j]["_props"]["target"] as JArray;
						for (int num15 = 0; num15 < jarray7.Count; num15++)
						{
							MoreCheckmarksMod.QuestPair questPair7;
							if (MoreCheckmarksMod.questDataCompleteByItemTemplateID.TryGetValue(jarray7[num15].ToString(), out questPair7))
							{
								if (!questPair7.questData.ContainsKey(jarray[i]["name"].ToString()))
								{
									questPair7.questData.Add(jarray[i]["name"].ToString(), jarray[i]["QuestName"].ToString());
								}
								int num16;
								int.TryParse(jarray2[j]["_props"]["value"].ToString(), out num16);
								questPair7.count += num16;
							}
							else
							{
								MoreCheckmarksMod.QuestPair questPair8 = new MoreCheckmarksMod.QuestPair();
								questPair8.questData.Add(jarray[i]["name"].ToString(), jarray[i]["QuestName"].ToString());
								int num17;
								int.TryParse(jarray2[j]["_props"]["value"].ToString(), out num17);
								questPair8.count = num17;
								MoreCheckmarksMod.questDataCompleteByItemTemplateID.Add(jarray7[num15].ToString(), questPair8);
							}
							Dictionary<string, int> dictionary8;
							if (MoreCheckmarksMod.neededCompleteItemsByQuest.TryGetValue(jarray[i]["_id"].ToString(), out dictionary8))
							{
								if (!dictionary8.ContainsKey(jarray7[num15].ToString()))
								{
									dictionary8.Add(jarray7[num15].ToString(), 0);
								}
								int num18;
								int.TryParse(jarray2[j]["_props"]["value"].ToString(), out num18);
								Dictionary<string, int> dictionary2 = dictionary8;
								string text = jarray7[num15].ToString();
								dictionary2[text] += num18;
							}
							else
							{
								Dictionary<string, int> dictionary9 = new Dictionary<string, int>();
								int num19;
								int.TryParse(jarray2[j]["_props"]["value"].ToString(), out num19);
								dictionary9.Add(jarray7[num15].ToString(), num19);
								MoreCheckmarksMod.neededCompleteItemsByQuest.Add(jarray[i]["_id"].ToString(), dictionary9);
							}
						}
					}
				}
				JArray jarray8 = jarray[i]["conditions"]["AvailableForStart"] as JArray;
				for (int num20 = 0; num20 < jarray8.Count; num20++)
				{
					if (jarray8[num20]["_parent"].ToString().Equals("HandoverItem"))
					{
						JArray jarray9 = jarray8[num20]["_props"]["target"] as JArray;
						for (int num21 = 0; num21 < jarray9.Count; num21++)
						{
							MoreCheckmarksMod.QuestPair questPair9;
							if (MoreCheckmarksMod.questDataStartByItemTemplateID.TryGetValue(jarray9[num21].ToString(), out questPair9))
							{
								if (!questPair9.questData.ContainsKey(jarray[i]["name"].ToString()))
								{
									questPair9.questData.Add(jarray[i]["name"].ToString(), jarray[i]["QuestName"].ToString());
								}
								int num22;
								int.TryParse(jarray8[num20]["_props"]["value"].ToString(), out num22);
								questPair9.count += num22;
							}
							else
							{
								MoreCheckmarksMod.QuestPair questPair10 = new MoreCheckmarksMod.QuestPair();
								questPair10.questData.Add(jarray[i]["name"].ToString(), jarray[i]["QuestName"].ToString());
								int num23;
								int.TryParse(jarray8[num20]["_props"]["value"].ToString(), out num23);
								questPair10.count = num23;
								MoreCheckmarksMod.questDataStartByItemTemplateID.Add(jarray9[num21].ToString(), questPair10);
							}
							Dictionary<string, int> dictionary10;
							if (MoreCheckmarksMod.neededStartItemsByQuest.TryGetValue(jarray[i]["_id"].ToString(), out dictionary10))
							{
								if (!dictionary10.ContainsKey(jarray9[num21].ToString()))
								{
									dictionary10.Add(jarray9[num21].ToString(), 0);
								}
								int num24;
								int.TryParse(jarray8[num20]["_props"]["value"].ToString(), out num24);
								Dictionary<string, int> dictionary2 = dictionary10;
								string text = jarray9[num21].ToString();
								dictionary2[text] += num24;
							}
							else
							{
								Dictionary<string, int> dictionary11 = new Dictionary<string, int>();
								int num25;
								int.TryParse(jarray8[num20]["_props"]["value"].ToString(), out num25);
								dictionary11.Add(jarray9[num21].ToString(), num25);
								MoreCheckmarksMod.neededStartItemsByQuest.Add(jarray[i]["_id"].ToString(), dictionary11);
							}
						}
					}
					if (jarray8[num20]["_parent"].ToString().Equals("FindItem"))
					{
						JArray jarray10 = jarray8[num20]["_props"]["target"] as JArray;
						for (int num26 = 0; num26 < jarray10.Count; num26++)
						{
							bool flag2 = false;
							for (int num27 = 0; num27 < jarray8.Count; num27++)
							{
								if (jarray8[num27]["_parent"].ToString().Equals("HandoverItem"))
								{
									JArray jarray11 = jarray8[num27]["_props"]["target"] as JArray;
									int num28;
									int num29;
									if (jarray11 != null && this.StringJArrayContainsString(jarray11, jarray10[num26].ToString()) && (!int.TryParse(jarray8[num27]["_props"]["value"].ToString(), out num28) || !int.TryParse(jarray8[num20]["_props"]["value"].ToString(), out num29) || num28 == num29))
									{
										flag2 = true;
										break;
									}
								}
							}
							if (!flag2)
							{
								MoreCheckmarksMod.QuestPair questPair11;
								if (MoreCheckmarksMod.questDataStartByItemTemplateID.TryGetValue(jarray10[num26].ToString(), out questPair11))
								{
									if (!questPair11.questData.ContainsKey(jarray[i]["name"].ToString()))
									{
										questPair11.questData.Add(jarray[i]["name"].ToString(), jarray[i]["QuestName"].ToString());
									}
									int num30;
									int.TryParse(jarray8[num20]["_props"]["value"].ToString(), out num30);
									questPair11.count += num30;
								}
								else
								{
									MoreCheckmarksMod.QuestPair questPair12 = new MoreCheckmarksMod.QuestPair();
									questPair12.questData.Add(jarray[i]["name"].ToString(), jarray[i]["QuestName"].ToString());
									int num31;
									int.TryParse(jarray8[num20]["_props"]["value"].ToString(), out num31);
									questPair12.count = num31;
									MoreCheckmarksMod.questDataStartByItemTemplateID.Add(jarray10[num26].ToString(), questPair12);
								}
								Dictionary<string, int> dictionary12;
								if (MoreCheckmarksMod.neededStartItemsByQuest.TryGetValue(jarray[i]["_id"].ToString(), out dictionary12))
								{
									if (!dictionary12.ContainsKey(jarray10[num26].ToString()))
									{
										dictionary12.Add(jarray10[num26].ToString(), 0);
									}
									int num32;
									int.TryParse(jarray8[num20]["_props"]["value"].ToString(), out num32);
									Dictionary<string, int> dictionary2 = dictionary12;
									string text = jarray10[num26].ToString();
									dictionary2[text] += num32;
								}
								else
								{
									Dictionary<string, int> dictionary13 = new Dictionary<string, int>();
									int num33;
									int.TryParse(jarray8[num20]["_props"]["value"].ToString(), out num33);
									dictionary13.Add(jarray10[num26].ToString(), num33);
									MoreCheckmarksMod.neededStartItemsByQuest.Add(jarray[i]["_id"].ToString(), dictionary13);
								}
							}
						}
					}
					if (jarray8[num20]["_parent"].ToString().Equals("LeaveItemAtLocation"))
					{
						JArray jarray12 = jarray8[num20]["_props"]["target"] as JArray;
						for (int num34 = 0; num34 < jarray12.Count; num34++)
						{
							MoreCheckmarksMod.QuestPair questPair13;
							if (MoreCheckmarksMod.questDataStartByItemTemplateID.TryGetValue(jarray12[num34].ToString(), out questPair13))
							{
								if (!questPair13.questData.ContainsKey(jarray[i]["name"].ToString()))
								{
									questPair13.questData.Add(jarray[i]["name"].ToString(), jarray[i]["QuestName"].ToString());
								}
								int num35;
								int.TryParse(jarray8[num20]["_props"]["value"].ToString(), out num35);
								questPair13.count += num35;
							}
							else
							{
								MoreCheckmarksMod.QuestPair questPair14 = new MoreCheckmarksMod.QuestPair();
								questPair14.questData.Add(jarray[i]["name"].ToString(), jarray[i]["QuestName"].ToString());
								int num36;
								int.TryParse(jarray8[num20]["_props"]["value"].ToString(), out num36);
								questPair14.count = num36;
								MoreCheckmarksMod.questDataStartByItemTemplateID.Add(jarray12[num34].ToString(), questPair14);
							}
							Dictionary<string, int> dictionary14;
							if (MoreCheckmarksMod.neededStartItemsByQuest.TryGetValue(jarray[i]["_id"].ToString(), out dictionary14))
							{
								if (!dictionary14.ContainsKey(jarray12[num34].ToString()))
								{
									dictionary14.Add(jarray12[num34].ToString(), 0);
								}
								int num37;
								int.TryParse(jarray8[num20]["_props"]["value"].ToString(), out num37);
								Dictionary<string, int> dictionary2 = dictionary14;
								string text = jarray12[num34].ToString();
								dictionary2[text] += num37;
							}
							else
							{
								Dictionary<string, int> dictionary15 = new Dictionary<string, int>();
								int num38;
								int.TryParse(jarray8[num20]["_props"]["value"].ToString(), out num38);
								dictionary15.Add(jarray12[num34].ToString(), num38);
								MoreCheckmarksMod.neededStartItemsByQuest.Add(jarray[i]["_id"].ToString(), dictionary15);
							}
						}
					}
					if (jarray8[num20]["_parent"].ToString().Equals("PlaceBeacon"))
					{
						JArray jarray13 = jarray8[num20]["_props"]["target"] as JArray;
						for (int num39 = 0; num39 < jarray13.Count; num39++)
						{
							MoreCheckmarksMod.QuestPair questPair15;
							if (MoreCheckmarksMod.questDataStartByItemTemplateID.TryGetValue(jarray13[num39].ToString(), out questPair15))
							{
								if (!questPair15.questData.ContainsKey(jarray[i]["name"].ToString()))
								{
									questPair15.questData.Add(jarray[i]["name"].ToString(), jarray[i]["QuestName"].ToString());
								}
								int num40;
								int.TryParse(jarray8[num20]["_props"]["value"].ToString(), out num40);
								questPair15.count += num40;
							}
							else
							{
								MoreCheckmarksMod.QuestPair questPair16 = new MoreCheckmarksMod.QuestPair();
								questPair16.questData.Add(jarray[i]["name"].ToString(), jarray[i]["QuestName"].ToString());
								int num41;
								int.TryParse(jarray8[num20]["_props"]["value"].ToString(), out num41);
								questPair16.count = num41;
								MoreCheckmarksMod.questDataStartByItemTemplateID.Add(jarray13[num39].ToString(), questPair16);
							}
							Dictionary<string, int> dictionary16;
							if (MoreCheckmarksMod.neededStartItemsByQuest.TryGetValue(jarray[i]["_id"].ToString(), out dictionary16))
							{
								if (!dictionary16.ContainsKey(jarray13[num39].ToString()))
								{
									dictionary16.Add(jarray13[num39].ToString(), 0);
								}
								int num42;
								int.TryParse(jarray8[num20]["_props"]["value"].ToString(), out num42);
								Dictionary<string, int> dictionary2 = dictionary16;
								string text = jarray13[num39].ToString();
								dictionary2[text] += num42;
							}
							else
							{
								Dictionary<string, int> dictionary17 = new Dictionary<string, int>();
								int num43;
								int.TryParse(jarray8[num20]["_props"]["value"].ToString(), out num43);
								dictionary17.Add(jarray13[num39].ToString(), num43);
								MoreCheckmarksMod.neededStartItemsByQuest.Add(jarray[i]["_id"].ToString(), dictionary17);
							}
						}
					}
				}
			}
			MoreCheckmarksMod.LogInfo("\tItems");
			string text2 = "569668774bdc2da2298b4568";
			string text3 = "5449016a4bdc2d6f028b456f";
			string text4 = "5696686a4bdc2da3298b456a";
			if (MoreCheckmarksMod.itemData == null)
			{
				MoreCheckmarksMod.itemData = JObject.Parse(RequestHandler.GetJson("/MoreCheckmarksRoutes/items", false));
			}
			MoreCheckmarksMod.LogInfo("\tAssorts");
			JArray jarray14 = JArray.Parse(RequestHandler.GetJson("/MoreCheckmarksRoutes/assorts", false));
			MoreCheckmarksMod.bartersByItemByTrader.Clear();
			for (int num44 = 0; num44 < jarray14.Count; num44++)
			{
				MoreCheckmarksMod.bartersByItemByTrader.Add(new Dictionary<string, List<KeyValuePair<string, int>>>());
				JArray jarray15 = jarray14[num44]["items"] as JArray;
				for (int num45 = 0; num45 < jarray15.Count; num45++)
				{
					if (jarray15[num45]["parentId"].ToString().Equals("hideout"))
					{
						JArray jarray16 = jarray14[num44]["barter_scheme"][jarray15[num45]["_id"].ToString()] as JArray;
						for (int num46 = 0; num46 < jarray16.Count; num46++)
						{
							JArray jarray17 = jarray16[num46] as JArray;
							for (int num47 = 0; num47 < jarray17.Count; num47++)
							{
								string text5 = jarray17[num47]["_tpl"].ToString();
								if (!text5.Equals(text2) && !text5.Equals(text3) && !text5.Equals(text4))
								{
									List<KeyValuePair<string, int>> list;
									if (MoreCheckmarksMod.bartersByItemByTrader[num44].TryGetValue(text5, out list))
									{
										list.Add(new KeyValuePair<string, int>(jarray15[num45]["_tpl"].ToString(), (int)jarray17[num47]["count"]));
									}
									else
									{
										MoreCheckmarksMod.bartersByItemByTrader[num44].Add(text5, new List<KeyValuePair<string, int>>
										{
											new KeyValuePair<string, int>(jarray15[num45]["_tpl"].ToString(), (int)jarray17[num47]["count"])
										});
									}
								}
							}
						}
					}
				}
			}
			MoreCheckmarksMod.LogInfo("\tProductions");
			JArray jarray18 = JArray.Parse(RequestHandler.GetJson("/MoreCheckmarksRoutes/productions", false));
			MoreCheckmarksMod.productionEndProductByID.Clear();
			for (int num48 = 0; num48 < jarray18.Count; num48++)
			{
				MoreCheckmarksMod.productionEndProductByID.Add(jarray18[num48]["_id"].ToString(), jarray18[num48]["endProduct"].ToString());
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00003D30 File Offset: 0x00001F30
		private bool StringJArrayContainsString(JArray arr, string s)
		{
			for (int i = 0; i < arr.Count; i++)
			{
				if (arr[i].ToString().Equals(s))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00003D68 File Offset: 0x00001F68
		private void LoadConfig()
		{
			try
			{
				MoreCheckmarksMod.config = JObject.Parse(File.ReadAllText(MoreCheckmarksMod.modPath + "/Config.json"));
				if (MoreCheckmarksMod.config["fulfilledAnyCanBeUpgraded"] != null)
				{
					MoreCheckmarksMod.fulfilledAnyCanBeUpgraded = (bool)MoreCheckmarksMod.config["fulfilledAnyCanBeUpgraded"];
				}
				if (MoreCheckmarksMod.config["questPriority"] != null)
				{
					MoreCheckmarksMod.questPriority = (int)MoreCheckmarksMod.config["questPriority"];
					MoreCheckmarksMod.priorities[0] = MoreCheckmarksMod.questPriority;
				}
				if (MoreCheckmarksMod.config["hideoutPriority"] != null)
				{
					MoreCheckmarksMod.hideoutPriority = (int)MoreCheckmarksMod.config["hideoutPriority"];
					MoreCheckmarksMod.priorities[1] = MoreCheckmarksMod.hideoutPriority;
				}
				if (MoreCheckmarksMod.config["wishlistPriority"] != null)
				{
					MoreCheckmarksMod.wishlistPriority = (int)MoreCheckmarksMod.config["wishlistPriority"];
					MoreCheckmarksMod.priorities[2] = MoreCheckmarksMod.wishlistPriority;
				}
				if (MoreCheckmarksMod.config["barterPriority"] != null)
				{
					MoreCheckmarksMod.barterPriority = (int)MoreCheckmarksMod.config["barterPriority"];
					MoreCheckmarksMod.priorities[3] = MoreCheckmarksMod.barterPriority;
				}
				if (MoreCheckmarksMod.config["craftPriority"] != null)
				{
					MoreCheckmarksMod.craftPriority = (int)MoreCheckmarksMod.config["craftPriority"];
					MoreCheckmarksMod.priorities[4] = MoreCheckmarksMod.craftPriority;
				}
				if (MoreCheckmarksMod.config["showFutureModulesLevels"] != null)
				{
					MoreCheckmarksMod.showFutureModulesLevels = (bool)MoreCheckmarksMod.config["showFutureModulesLevels"];
				}
				if (MoreCheckmarksMod.config["showBarter"] != null)
				{
					MoreCheckmarksMod.showBarter = (bool)MoreCheckmarksMod.config["showBarter"];
				}
				if (MoreCheckmarksMod.config["needMoreColor"] != null)
				{
					MoreCheckmarksMod.needMoreColor = new Color((float)MoreCheckmarksMod.config["needMoreColor"][0], (float)MoreCheckmarksMod.config["needMoreColor"][1], (float)MoreCheckmarksMod.config["needMoreColor"][2]);
				}
				if (MoreCheckmarksMod.config["fulfilledColor"] != null)
				{
					MoreCheckmarksMod.fulfilledColor = new Color((float)MoreCheckmarksMod.config["fulfilledColor"][0], (float)MoreCheckmarksMod.config["fulfilledColor"][1], (float)MoreCheckmarksMod.config["fulfilledColor"][2]);
				}
				if (MoreCheckmarksMod.config["wishlistColor"] != null)
				{
					MoreCheckmarksMod.wishlistColor = new Color((float)MoreCheckmarksMod.config["wishlistColor"][0], (float)MoreCheckmarksMod.config["wishlistColor"][1], (float)MoreCheckmarksMod.config["wishlistColor"][2]);
					MoreCheckmarksMod.colors[2] = MoreCheckmarksMod.wishlistColor;
				}
				if (MoreCheckmarksMod.config["barterColor"] != null)
				{
					MoreCheckmarksMod.barterColor = new Color((float)MoreCheckmarksMod.config["barterColor"][0], (float)MoreCheckmarksMod.config["barterColor"][1], (float)MoreCheckmarksMod.config["barterColor"][2]);
					MoreCheckmarksMod.colors[3] = MoreCheckmarksMod.barterColor;
				}
				if (MoreCheckmarksMod.config["craftColor"] != null)
				{
					MoreCheckmarksMod.craftColor = new Color((float)MoreCheckmarksMod.config["craftColor"][0], (float)MoreCheckmarksMod.config["craftColor"][1], (float)MoreCheckmarksMod.config["craftColor"][2]);
					MoreCheckmarksMod.colors[4] = MoreCheckmarksMod.craftColor;
				}
				if (MoreCheckmarksMod.config["includeFutureQuests"] != null)
				{
					MoreCheckmarksMod.includeFutureQuests = (bool)MoreCheckmarksMod.config["includeFutureQuests"];
				}
				if (MoreCheckmarksMod.config["showCraft"] != null)
				{
					MoreCheckmarksMod.showCraft = (bool)MoreCheckmarksMod.config["showCraft"];
				}
				if (MoreCheckmarksMod.config["showFutureCraft"] != null)
				{
					MoreCheckmarksMod.showFutureCraft = (bool)MoreCheckmarksMod.config["showFutureCraft"];
				}
				base.Logger.LogInfo("Configs loaded");
			}
			catch (FileNotFoundException)
			{
			}
			catch (Exception ex)
			{
				MoreCheckmarksMod.LogError("Couldn't read MoreCheckmarksConfig.txt, using default settings instead. Error: " + ex.Message);
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00004298 File Offset: 0x00002498
		private void LoadAssets()
		{
			AssetBundle assetBundle = AssetBundle.LoadFromFile(MoreCheckmarksMod.modPath + "/MoreCheckmarksAssets");
			if (assetBundle == null)
			{
				MoreCheckmarksMod.LogError("Failed to load assets, inspect window checkmark may be miscolored");
				return;
			}
			MoreCheckmarksMod.whiteCheckmark = assetBundle.LoadAsset<Sprite>("WhiteCheckmark");
			MoreCheckmarksMod.benderBold = assetBundle.LoadAsset<TMP_FontAsset>("BenderBold");
			TMP_Text.OnFontAssetRequest += MoreCheckmarksMod.TMP_Text_onFontAssetRequest;
			MoreCheckmarksMod.LogInfo("Assets loaded");
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002082 File Offset: 0x00000282
		public static TMP_FontAsset TMP_Text_onFontAssetRequest(int hash, string name)
		{
			if (name.Equals("BENDERBOLD"))
			{
				return MoreCheckmarksMod.benderBold;
			}
			return null;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000430C File Offset: 0x0000250C
		public static void DoPatching()
		{
			Type type = null;
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				if (assemblies[i].GetName().Name.Equals("Assembly-CSharp"))
				{
					type = assemblies[i].GetType("Class235").GetNestedType("Class1213", BindingFlags.NonPublic);
				}
			}
			Harmony harmony = new Harmony("VIP.TommySoucy.MoreCheckmarks");
			harmony.PatchAll();
			MethodInfo method = type.GetMethod("method_0", BindingFlags.Instance | BindingFlags.NonPublic);
			MethodInfo method2 = typeof(ProfileSelectionPatch).GetMethod("Postfix", BindingFlags.Static | BindingFlags.NonPublic);
			harmony.Patch(method, null, new HarmonyMethod(method2), null, null, null);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000043B4 File Offset: 0x000025B4
		public static NeededStruct GetNeeded(string itemTemplateID, ref List<string> areaNames)
		{
			NeededStruct neededStruct = default(NeededStruct);
			neededStruct.possessedCount = 0;
			neededStruct.requiredCount = 0;
			try
			{
				foreach (AreaData areaData in Singleton<HideoutClass>.Instance.AreaDatas)
				{
					if (areaData != null && !(areaData.Template == null) && areaData.Template.Name != null && areaData.NextStage != null && !areaData.Template.Name.Equals("Place of fame") && areaData.Status != 9)
					{
						List<Stage> list = new List<Stage>();
						Stage stage = areaData.CurrentStage;
						while ((stage = areaData.StageAt(stage.Level + 1)) != null && stage.Level != 0)
						{
							if (areaData.Status != 3 && areaData.Status != 7)
							{
								list.Add(stage);
								if (!MoreCheckmarksMod.showFutureModulesLevels)
								{
									break;
								}
							}
						}
						if (list.Count != 0)
						{
							foreach (Stage stage2 in list)
							{
								RelatedRequirements requirements = stage2.Requirements;
								try
								{
									foreach (Requirement requirement in requirements)
									{
										if (requirement != null)
										{
											ItemRequirement itemRequirement = requirement as ItemRequirement;
											if (itemRequirement != null)
											{
												string templateId = itemRequirement.TemplateId;
												if (itemTemplateID == templateId)
												{
													neededStruct.requiredCount += itemRequirement.IntCount;
													neededStruct.possessedCount = itemRequirement.UserItemsCount;
													if (requirement.Fulfilled)
													{
														if (!neededStruct.foundNeeded && !neededStruct.foundFulfilled)
														{
															neededStruct.foundFulfilled = true;
														}
														if (areaNames != null)
														{
															areaNames.Add(string.Concat(new string[]
															{
																"<color=#",
																ColorUtility.ToHtmlStringRGB(MoreCheckmarksMod.fulfilledColor),
																">",
																areaData.Template.Name,
																" lvl",
																stage2.Level.ToString(),
																"</color>"
															}));
														}
													}
													else
													{
														if (!neededStruct.foundNeeded)
														{
															neededStruct.foundNeeded = true;
														}
														if (areaNames != null)
														{
															areaNames.Add(string.Concat(new string[]
															{
																"<color=#",
																ColorUtility.ToHtmlStringRGB(MoreCheckmarksMod.needMoreColor),
																">",
																areaData.Template.Name,
																" lvl",
																stage2.Level.ToString(),
																"</color>"
															}));
														}
													}
												}
											}
										}
									}
								}
								catch (Exception)
								{
									MoreCheckmarksMod.LogError("Failed to get whether item " + itemTemplateID + " was needed for hideout area: " + areaData.Template.Name);
								}
							}
						}
					}
				}
			}
			catch (Exception)
			{
				MoreCheckmarksMod.LogError("Failed to get whether item " + itemTemplateID + " was needed for hideout upgrades.");
			}
			return neededStruct;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000473C File Offset: 0x0000293C
		public static bool GetNeededCraft(string itemTemplateID, ref string tooltip, bool needTooltip = true)
		{
			bool flag = false;
			try
			{
				foreach (AreaData areaData in Singleton<HideoutClass>.Instance.AreaDatas)
				{
					if (areaData != null && !(areaData.Template == null) && areaData.Template.Name != null && !areaData.Template.Name.Equals("Place of fame"))
					{
						Stage stage = areaData.CurrentStage;
						if (stage == null)
						{
							int num = 0;
							while (stage == null)
							{
								stage = areaData.StageAt(num++);
							}
						}
						if (stage != null)
						{
							Stage stage2 = areaData.StageAt(stage.Level + 1);
							while (stage2 != null && stage2.Level != 0 && (stage2.Level <= areaData.CurrentLevel || MoreCheckmarksMod.showFutureCraft))
							{
								stage = stage2;
								stage2 = areaData.StageAt(stage.Level + 1);
							}
						}
						if (stage != null && stage.Production != null && stage.Production.Data != null)
						{
							bool flag2 = false;
							foreach (GClass1789 gclass in stage.Production.Data)
							{
								foreach (Requirement requirement in gclass.requirements)
								{
									if (requirement.Type == 1)
									{
										ItemRequirement itemRequirement = requirement as ItemRequirement;
										if (itemTemplateID == itemRequirement.TemplateId)
										{
											flag = true;
											if (!needTooltip)
											{
												return true;
											}
											string text;
											if (MoreCheckmarksMod.productionEndProductByID.TryGetValue(gclass._id, out text))
											{
												if (!flag2)
												{
													tooltip = tooltip + "\n  " + GClass1720.Localized(areaData.Template.Name, null);
													flag2 = true;
												}
												tooltip = string.Concat(new string[]
												{
													tooltip,
													"\n    <color=#",
													ColorUtility.ToHtmlStringRGB(MoreCheckmarksMod.craftColor),
													">",
													GClass1720.Localized(text + " Name", null),
													" lvl",
													gclass.Level.ToString(),
													"</color> (",
													itemRequirement.IntCount.ToString(),
													")"
												});
											}
										}
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				MoreCheckmarksMod.LogError("Failed to get whether item " + itemTemplateID + " was needed for crafting: " + ex.Message);
			}
			return flag;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000049FC File Offset: 0x00002BFC
		public static bool IsQuestItem(IEnumerable<QuestDataClass> quests, string templateID)
		{
			try
			{
				if (MoreCheckmarksMod.includeFutureQuests)
				{
					MoreCheckmarksMod.QuestPair questPair;
					return MoreCheckmarksMod.questDataCompleteByItemTemplateID.TryGetValue(templateID, out questPair) && questPair.questData.Count > 0;
				}
				foreach (QuestDataClass questDataClass in quests)
				{
					if (questDataClass != null && questDataClass.Status == 2 && questDataClass.Template != null && questDataClass.Template.Conditions != null && questDataClass.Template.Conditions.ContainsKey(3))
					{
						IEnumerable<ConditionItem> conditions = questDataClass.Template.GetConditions<ConditionItem>(3);
						if (conditions != null)
						{
							foreach (ConditionItem conditionItem in conditions)
							{
								if (conditionItem != null && conditionItem.target != null && conditionItem.target.Contains(templateID))
								{
									return true;
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				MoreCheckmarksMod.LogError(string.Concat(new string[] { "Failed to get whether item ", templateID, " is quest item: ", ex.Message, "\n", ex.StackTrace }));
			}
			return false;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00004B68 File Offset: 0x00002D68
		public static List<List<KeyValuePair<string, int>>> GetBarters(string ID)
		{
			List<List<KeyValuePair<string, int>>> list = new List<List<KeyValuePair<string, int>>>();
			if (MoreCheckmarksMod.showBarter)
			{
				for (int i = 0; i < MoreCheckmarksMod.bartersByItemByTrader.Count; i++)
				{
					List<KeyValuePair<string, int>> list2 = null;
					if (MoreCheckmarksMod.bartersByItemByTrader[i] != null)
					{
						MoreCheckmarksMod.bartersByItemByTrader[i].TryGetValue(ID, out list2);
					}
					if (list2 == null)
					{
						list2 = new List<KeyValuePair<string, int>>();
					}
					list.Add(list2);
				}
			}
			return list;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002098 File Offset: 0x00000298
		public static void LogInfo(string msg)
		{
			MoreCheckmarksMod.modInstance.Logger.LogInfo(msg);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000020AA File Offset: 0x000002AA
		public static void LogError(string msg)
		{
			MoreCheckmarksMod.modInstance.Logger.LogError(msg);
		}

		// Token: 0x04000005 RID: 5
		public const string pluginGuid = "VIP.TommySoucy.MoreCheckmarks";

		// Token: 0x04000006 RID: 6
		public const string pluginName = "MoreCheckmarks";

		// Token: 0x04000007 RID: 7
		public const string pluginVersion = "1.5.9";

		// Token: 0x04000008 RID: 8
		public static bool fulfilledAnyCanBeUpgraded = false;

		// Token: 0x04000009 RID: 9
		public static int questPriority = 2;

		// Token: 0x0400000A RID: 10
		public static int hideoutPriority = 3;

		// Token: 0x0400000B RID: 11
		public static int wishlistPriority = 4;

		// Token: 0x0400000C RID: 12
		public static int barterPriority = 0;

		// Token: 0x0400000D RID: 13
		public static int craftPriority = 1;

		// Token: 0x0400000E RID: 14
		public static bool showFutureModulesLevels = false;

		// Token: 0x0400000F RID: 15
		public static bool showBarter = true;

		// Token: 0x04000010 RID: 16
		public static bool showCraft = true;

		// Token: 0x04000011 RID: 17
		public static bool showFutureCraft = true;

		// Token: 0x04000012 RID: 18
		public static Color needMoreColor = new Color(1f, 0.37255f, 0.37255f);

		// Token: 0x04000013 RID: 19
		public static Color fulfilledColor = new Color(0.30588f, 1f, 0.27843f);

		// Token: 0x04000014 RID: 20
		public static Color wishlistColor = new Color(0f, 0f, 1f);

		// Token: 0x04000015 RID: 21
		public static Color barterColor = new Color(1f, 0f, 1f);

		// Token: 0x04000016 RID: 22
		public static Color craftColor = new Color(0f, 1f, 1f);

		// Token: 0x04000017 RID: 23
		public static bool includeFutureQuests = true;

		// Token: 0x04000018 RID: 24
		public static JObject config;

		// Token: 0x04000019 RID: 25
		public static Sprite whiteCheckmark;

		// Token: 0x0400001A RID: 26
		private static TMP_FontAsset benderBold;

		// Token: 0x0400001B RID: 27
		public static string modPath;

		// Token: 0x0400001C RID: 28
		public static MoreCheckmarksMod modInstance;

		// Token: 0x0400001D RID: 29
		public static Dictionary<string, MoreCheckmarksMod.QuestPair> questDataStartByItemTemplateID = new Dictionary<string, MoreCheckmarksMod.QuestPair>();

		// Token: 0x0400001E RID: 30
		public static Dictionary<string, Dictionary<string, int>> neededStartItemsByQuest = new Dictionary<string, Dictionary<string, int>>();

		// Token: 0x0400001F RID: 31
		public static Dictionary<string, MoreCheckmarksMod.QuestPair> questDataCompleteByItemTemplateID = new Dictionary<string, MoreCheckmarksMod.QuestPair>();

		// Token: 0x04000020 RID: 32
		public static Dictionary<string, Dictionary<string, int>> neededCompleteItemsByQuest = new Dictionary<string, Dictionary<string, int>>();

		// Token: 0x04000021 RID: 33
		public static JObject itemData;

		// Token: 0x04000022 RID: 34
		public static JObject locales;

		// Token: 0x04000023 RID: 35
		public static Dictionary<string, string> productionEndProductByID = new Dictionary<string, string>();

		// Token: 0x04000024 RID: 36
		public static List<Dictionary<string, List<KeyValuePair<string, int>>>> bartersByItemByTrader = new List<Dictionary<string, List<KeyValuePair<string, int>>>>();

		// Token: 0x04000025 RID: 37
		public static string[] traders = new string[] { "Prapor", "Therapist", "Fence", "Skier", "Peacekeeper", "Mechanic", "Ragman", "Jaeger", "Lighthouse keeper" };

		// Token: 0x04000026 RID: 38
		public static int[] priorities = new int[] { 0, 1, 2, 3, 4 };

		// Token: 0x04000027 RID: 39
		public static bool[] neededFor = new bool[5];

		// Token: 0x04000028 RID: 40
		public static Color[] colors = new Color[]
		{
			Color.yellow,
			MoreCheckmarksMod.needMoreColor,
			MoreCheckmarksMod.wishlistColor,
			MoreCheckmarksMod.barterColor,
			MoreCheckmarksMod.craftColor
		};

		// Token: 0x02000004 RID: 4
		public class QuestPair
		{
			// Token: 0x04000029 RID: 41
			public Dictionary<string, string> questData = new Dictionary<string, string>();

			// Token: 0x0400002A RID: 42
			public int count;
		}
	}
}

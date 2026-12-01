using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.UI;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02002386 RID: 9094
public sealed class GClass2691 : GClass2690<GClass2694>, IBasePriceSource
{
	// Token: 0x0600CF38 RID: 53048 RVA: 0x0036652A File Offset: 0x0036472A
	public GClass2691(HandbookData[] categories, HandbookData[] items, ISession session, Dictionary<string, bool> profileEncyclopedia, List<string> questItems)
	{
		this.Categories = categories;
		this.Items = items;
		this.ginterface129_0 = session;
		this.dictionary_0 = profileEncyclopedia;
		this.list_0 = questItems;
		this.RootNode = new GClass2694();
		this.method_0();
	}

	// Token: 0x17001E2F RID: 7727
	// (get) Token: 0x0600CF39 RID: 53049 RVA: 0x00366568 File Offset: 0x00364768
	// (set) Token: 0x0600CF3A RID: 53050 RVA: 0x00366570 File Offset: 0x00364770
	public GClass3081 StructuredItems { get; private set; }

	// Token: 0x17001E30 RID: 7728
	// (get) Token: 0x0600CF3B RID: 53051 RVA: 0x00366579 File Offset: 0x00364779
	protected override GClass2694 RootNode { get; }

	// Token: 0x17001E31 RID: 7729
	// (get) Token: 0x0600CF3C RID: 53052 RVA: 0x00366581 File Offset: 0x00364781
	protected override Dictionary<string, GClass2694> AllNodes
	{
		get
		{
			return this.dictionary_1;
		}
	}

	// Token: 0x17001E32 RID: 7730
	// (get) Token: 0x0600CF3D RID: 53053 RVA: 0x00366589 File Offset: 0x00364789
	// (set) Token: 0x0600CF3E RID: 53054 RVA: 0x00366591 File Offset: 0x00364791
	public GClass3081 StructuredKnownItems { get; private set; }

	// Token: 0x17001E33 RID: 7731
	// (get) Token: 0x0600CF3F RID: 53055 RVA: 0x0036659A File Offset: 0x0036479A
	// (set) Token: 0x0600CF40 RID: 53056 RVA: 0x003665A2 File Offset: 0x003647A2
	public GClass3081 WeaponNodesWithParent { get; private set; }

	// Token: 0x17001E34 RID: 7732
	// (get) Token: 0x0600CF41 RID: 53057 RVA: 0x003665AB File Offset: 0x003647AB
	// (set) Token: 0x0600CF42 RID: 53058 RVA: 0x003665B3 File Offset: 0x003647B3
	public GClass3081 EncyclopediaNodes { get; private set; }

	// Token: 0x17001E35 RID: 7733
	// (get) Token: 0x0600CF43 RID: 53059 RVA: 0x003665BC File Offset: 0x003647BC
	// (set) Token: 0x0600CF44 RID: 53060 RVA: 0x003665C4 File Offset: 0x003647C4
	public int NewNodesCount
	{
		get
		{
			return this.int_0;
		}
		private set
		{
			this.int_0 = value;
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}
	}

	// Token: 0x14000262 RID: 610
	// (add) Token: 0x0600CF45 RID: 53061 RVA: 0x003665E0 File Offset: 0x003647E0
	// (remove) Token: 0x0600CF46 RID: 53062 RVA: 0x00366618 File Offset: 0x00364818
	public event Action OnNodesCountChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action action3 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, action3, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action action3 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, action3, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600CF47 RID: 53063 RVA: 0x00366650 File Offset: 0x00364850
	private void method_0()
	{
		HandbookData[] array = this.Categories;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Type = ENodeType.Category;
		}
		array = this.Items;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Type = ENodeType.Item;
		}
		this.dictionary_1 = this.method_2(this.Categories.Concat<HandbookData>(this.Items).ToArray<HandbookData>(), false, true);
		Dictionary<string, GClass2694> treeRootNodes = this.GetTreeRootNodes(this.dictionary_1);
		foreach (KeyValuePair<string, GClass2694> keyValuePair in treeRootNodes)
		{
			string text;
			GClass2694 gclass;
			keyValuePair.Deconstruct<string, GClass2694>(out text, out gclass);
			GClass2694 gclass2 = gclass;
			this.RootNode.AddNodeInitial(gclass2);
		}
		this.StructuredItems = new GClass3081(treeRootNodes);
		this.UpdateProfile(this.dictionary_0, this.list_0);
		if (MonoBehaviourSingleton<PreloaderUI>.Instantiated)
		{
			MonoBehaviourSingleton<PreloaderUI>.Instance.MenuTaskBar.InitHandbook(this);
		}
	}

	// Token: 0x0600CF48 RID: 53064 RVA: 0x00366754 File Offset: 0x00364954
	public void UpdateProfile(Dictionary<string, bool> profileEncyclopedia, List<string> questItems)
	{
		this.int_0 = 0;
		this.dictionary_0 = profileEncyclopedia;
		this.list_0 = questItems;
		Dictionary<string, GClass2694> dictionary = this.CreateNodesTree(true);
		this.StructuredKnownItems = new GClass3081(dictionary);
		this.EncyclopediaNodes = new GClass3081(dictionary);
		HandbookData handbookData = new HandbookData
		{
			Id = "Builds",
			ParentId = string.Empty,
			Name = "Builds",
			Type = ENodeType.Category,
			Order = int.MaxValue
		};
		this.WeaponNodesWithParent = new GClass3081(this.method_1(handbookData));
		foreach (KeyValuePair<string, GClass2694> keyValuePair in this.WeaponNodesWithParent)
		{
			this.EncyclopediaNodes.Add(keyValuePair);
		}
	}

	// Token: 0x0600CF49 RID: 53065 RVA: 0x00366828 File Offset: 0x00364A28
	private Dictionary<string, GClass2694> method_1([CanBeNull] HandbookData parentData)
	{
		GClass2691.Class2142 @class = new GClass2691.Class2142();
		List<HandbookData> list = new List<HandbookData>(this.Categories.Select<HandbookData, HandbookData>(new Func<HandbookData, HandbookData>(GClass2691.Class2143.class2143_0.method_0)).Where<HandbookData>(new Func<HandbookData, bool>(GClass2691.Class2143.class2143_0.method_1)));
		@class.categoryIds = list.Select<HandbookData, string>(new Func<HandbookData, string>(GClass2691.Class2143.class2143_0.method_2));
		foreach (HandbookData handbookData in list)
		{
			handbookData.ParentId = ((parentData != null) ? parentData.Id : string.Empty);
		}
		HandbookData[] array = this.Items.Select<HandbookData, HandbookData>(new Func<HandbookData, HandbookData>(GClass2691.Class2143.class2143_0.method_3)).Where<HandbookData>(new Func<HandbookData, bool>(@class.method_0)).ToArray<HandbookData>();
		List<HandbookData> list2 = list.Concat<HandbookData>(array).ToList<HandbookData>();
		if (parentData != null)
		{
			list2.Add(parentData);
		}
		return this.method_2(list2.ToArray(), false, true).Where<KeyValuePair<string, GClass2694>>(new Func<KeyValuePair<string, GClass2694>, bool>(GClass2691.Class2143.class2143_0.method_4)).ToDictionary<KeyValuePair<string, GClass2694>, string, GClass2694>(new Func<KeyValuePair<string, GClass2694>, string>(GClass2691.Class2143.class2143_0.method_5), new Func<KeyValuePair<string, GClass2694>, GClass2694>(GClass2691.Class2143.class2143_0.method_6));
	}

	// Token: 0x0600CF4A RID: 53066 RVA: 0x003669D8 File Offset: 0x00364BD8
	public Dictionary<string, GClass2694> GetTreeRootNodes(Dictionary<string, GClass2694> fromNodes)
	{
		return fromNodes.Where<KeyValuePair<string, GClass2694>>(new Func<KeyValuePair<string, GClass2694>, bool>(GClass2691.Class2143.class2143_0.method_7)).ToDictionary<KeyValuePair<string, GClass2694>, string, GClass2694>(new Func<KeyValuePair<string, GClass2694>, string>(GClass2691.Class2143.class2143_0.method_8), new Func<KeyValuePair<string, GClass2694>, GClass2694>(GClass2691.Class2143.class2143_0.method_9));
	}

	// Token: 0x0600CF4B RID: 53067 RVA: 0x00366A50 File Offset: 0x00364C50
	public Dictionary<string, GClass2694> CreateNodesTree(bool onlyKnown = false)
	{
		return this.method_2(this.Categories.Concat<HandbookData>(this.Items).ToArray<HandbookData>(), onlyKnown, true).Where<KeyValuePair<string, GClass2694>>(new Func<KeyValuePair<string, GClass2694>, bool>(GClass2691.Class2143.class2143_0.method_10)).ToDictionary<KeyValuePair<string, GClass2694>, string, GClass2694>(new Func<KeyValuePair<string, GClass2694>, string>(GClass2691.Class2143.class2143_0.method_11), new Func<KeyValuePair<string, GClass2694>, GClass2694>(GClass2691.Class2143.class2143_0.method_12));
	}

	// Token: 0x0600CF4C RID: 53068 RVA: 0x00366AE4 File Offset: 0x00364CE4
	private Dictionary<string, GClass2694> method_2(HandbookData[] data, bool onlyKnown, bool setChildCount = true)
	{
		GClass2691.Class2144 @class = new GClass2691.Class2144();
		@class.onlyKnown = onlyKnown;
		@class.gclass2691_0 = this;
		Dictionary<string, GClass2694> dictionary = data.Select<HandbookData, GClass2694>(new Func<HandbookData, GClass2694>(GClass2691.Class2143.class2143_0.method_13)).Where<GClass2694>(new Func<GClass2694, bool>(@class.method_0)).ToDictionary<GClass2694, string>(new Func<GClass2694, string>(GClass2691.Class2143.class2143_0.method_14));
		for (int i = dictionary.Count - 1; i >= 0; i--)
		{
			string text;
			GClass2694 gclass;
			dictionary.ElementAt<KeyValuePair<string, GClass2694>>(i).Deconstruct<string, GClass2694>(out text, out gclass);
			string text2 = text;
			GClass2694 gclass2 = gclass;
			if (!string.IsNullOrEmpty(gclass2.Data.ParentId))
			{
				try
				{
					string parentId = gclass2.Data.ParentId;
					if (dictionary.ContainsKey(parentId))
					{
						dictionary[parentId].AddNodeInitial(gclass2);
					}
					else
					{
						Debug.LogError("Node " + text2 + " have no parent.");
						dictionary.Remove(text2);
					}
				}
				catch (Exception)
				{
					dictionary.Remove(text2);
				}
			}
		}
		foreach (GClass2694 gclass3 in dictionary.Values)
		{
			Item item = gclass3.Data.Item;
			if (@class.onlyKnown && this.method_3(gclass3.Data) && gclass3.Data.Type == ENodeType.Item)
			{
				if (item.QuestItem && !this.list_0.Contains(item.TemplateId))
				{
					continue;
				}
				bool flag = !this.dictionary_0.ContainsKey(gclass3.Data.Id) || !this.dictionary_0[gclass3.Data.Id];
				if (item.ExaminedByDefault)
				{
					flag = false;
				}
				gclass3.New = flag;
				if (flag)
				{
					int newNodesCount = this.NewNodesCount;
					this.NewNodesCount = newNodesCount + 1;
				}
			}
			if (setChildCount)
			{
				gclass3.Count = GClass2691.smethod_2(gclass3.ChildrenDict);
			}
		}
		foreach (GClass2694 gclass4 in dictionary.Values)
		{
			if (gclass4.Data.Type == ENodeType.Category)
			{
				gclass4.New = gclass4.Children.Flatten<GClass2694>(new Func<GClass2694, IEnumerable<GClass2694>>(GClass2691.Class2143.class2143_0.method_15)).Any<GClass2694>(new Func<GClass2694, bool>(GClass2691.Class2143.class2143_0.method_16));
			}
			gclass4.CacheParentsAndDepth();
		}
		return dictionary;
	}

	// Token: 0x0600CF4D RID: 53069 RVA: 0x00366DC8 File Offset: 0x00364FC8
	private bool method_3(HandbookData data)
	{
		return this.dictionary_0 == null || data.Type == ENodeType.Category || this.dictionary_0.ContainsKey(data.Id) || data.Item.ExaminedByDefault;
	}

	// Token: 0x0600CF4E RID: 53070 RVA: 0x00366DFC File Offset: 0x00364FFC
	public void ExamineItem(string templateId)
	{
		GClass2694 gclass = this[templateId];
		if (gclass == null)
		{
			return;
		}
		this.method_4(gclass, gclass.Parent);
	}

	// Token: 0x0600CF4F RID: 53071 RVA: 0x00366E24 File Offset: 0x00365024
	private void method_4(GClass2694 node, [CanBeNull] GClass2694 parent)
	{
		if (parent == null)
		{
			return;
		}
		node.New = true;
		GClass2694 gclass = this.StructuredKnownItems[parent.Data.Id];
		if (gclass != null)
		{
			int newNodesCount = this.NewNodesCount;
			this.NewNodesCount = newNodesCount + 1;
			node.Parent = gclass;
			node.New = true;
			gclass.InsertChildren(node);
			return;
		}
		Dictionary<string, GClass2694> dictionary = new Dictionary<string, GClass2694> { { node.Id, node } };
		gclass = new GClass2694
		{
			Category = parent.Category,
			Data = parent.Data,
			Depth = parent.Depth,
			Parent = parent.Parent,
			ChildrenDict = dictionary,
			Count = GClass2691.smethod_2(dictionary),
			New = true
		};
		node.Parent = gclass;
		this.StructuredKnownItems.Add(gclass.Data.Id, gclass);
		this.method_4(gclass, gclass.Parent);
	}

	// Token: 0x0600CF50 RID: 53072 RVA: 0x00366F0C File Offset: 0x0036510C
	public void Forget(string templateId)
	{
		GClass2694 gclass = this[templateId];
		if (gclass == null)
		{
			return;
		}
		int newNodesCount = this.NewNodesCount;
		this.NewNodesCount = newNodesCount - 1;
		GClass2694 parent = gclass.Parent;
		if (parent == null)
		{
			return;
		}
		gclass.New = false;
		parent.RemoveChildren(gclass);
	}

	// Token: 0x0600CF51 RID: 53073 RVA: 0x00366F50 File Offset: 0x00365150
	public void ReadEncyclopedia(GClass2694 node)
	{
		this.method_5(new GClass2694[] { node });
		int newNodesCount = this.NewNodesCount;
		this.NewNodesCount = newNodesCount - 1;
	}

	// Token: 0x0600CF52 RID: 53074 RVA: 0x00366F80 File Offset: 0x00365180
	public void ReadWholeEncyclopedia()
	{
		this.method_5(this.StructuredKnownItems.Values.Flatten<GClass2694>(new Func<GClass2694, IEnumerable<GClass2694>>(GClass2691.Class2143.class2143_0.method_17)).Where<GClass2694>(new Func<GClass2694, bool>(GClass2691.Class2143.class2143_0.method_18)).Where<GClass2694>(new Func<GClass2694, bool>(GClass2691.Class2143.class2143_0.method_19))
			.ToArray<GClass2694>());
		this.NewNodesCount = 0;
	}

	// Token: 0x0600CF53 RID: 53075 RVA: 0x00367018 File Offset: 0x00365218
	private void method_5(GClass2694[] nodes)
	{
		List<string> list = new List<string>();
		foreach (GClass2694 gclass in nodes)
		{
			if (!gclass.New)
			{
				return;
			}
			gclass.SetViewedStatus();
			list.Add(gclass.Data.Id);
		}
		this.ginterface129_0.ReadEncyclopedia(list.ToArray(), new Callback(GClass2691.Class2143.class2143_0.method_20));
	}

	// Token: 0x0600CF54 RID: 53076 RVA: 0x00367090 File Offset: 0x00365290
	private static int smethod_2(Dictionary<string, GClass2694> childrenDict)
	{
		int num = 0;
		if (childrenDict.Any<KeyValuePair<string, GClass2694>>())
		{
			num += childrenDict.Sum<KeyValuePair<string, GClass2694>>(new Func<KeyValuePair<string, GClass2694>, int>(GClass2691.Class2143.class2143_0.method_21));
		}
		return num;
	}

	// Token: 0x0600CF55 RID: 53077 RVA: 0x003670D0 File Offset: 0x003652D0
	public override bool IsCategory(string testId)
	{
		GClass2691.Class2145 @class = new GClass2691.Class2145();
		@class.testId = testId;
		return this.Categories.Any<HandbookData>(new Func<HandbookData, bool>(@class.method_0));
	}

	// Token: 0x17001E36 RID: 7734
	[CanBeNull]
	public GClass2694 this[string id]
	{
		get
		{
			return this.StructuredItems[id];
		}
	}

	// Token: 0x0600CF57 RID: 53079 RVA: 0x00367110 File Offset: 0x00365310
	public double GetBasePrice(string itemId)
	{
		GClass2694 gclass = this.StructuredItems[itemId];
		if (gclass == null)
		{
			Debug.LogError("node for item id: " + itemId + " is null");
			return 0.0;
		}
		return (double)gclass.Data.Price;
	}

	// Token: 0x0400B4E7 RID: 46311
	public const string HANDBOOK_FILES_FOLDER = "/files/handbook/";

	// Token: 0x0400B4E8 RID: 46312
	public const string BUILD_CATEGORY_ID = "Builds";

	// Token: 0x0400B4E9 RID: 46313
	public const string WEAPON_MODS_CATEGORY_ID = "5b5f71a686f77447ed5636ab";

	// Token: 0x0400B4EA RID: 46314
	private const string string_0 = "5b5f78dc86f77409407a7f8e";

	// Token: 0x0400B4EB RID: 46315
	[CompilerGenerated]
	private GClass3081 gclass3081_0;

	// Token: 0x0400B4EC RID: 46316
	[CompilerGenerated]
	private readonly GClass2694 gclass2694_0;

	// Token: 0x0400B4ED RID: 46317
	[CompilerGenerated]
	private GClass3081 gclass3081_1;

	// Token: 0x0400B4EE RID: 46318
	[CompilerGenerated]
	private GClass3081 gclass3081_2;

	// Token: 0x0400B4EF RID: 46319
	[CompilerGenerated]
	private GClass3081 gclass3081_3;

	// Token: 0x0400B4F0 RID: 46320
	public readonly HandbookData[] Categories;

	// Token: 0x0400B4F1 RID: 46321
	public readonly HandbookData[] Items;

	// Token: 0x0400B4F2 RID: 46322
	private readonly ISession ginterface129_0;

	// Token: 0x0400B4F3 RID: 46323
	private Dictionary<string, bool> dictionary_0;

	// Token: 0x0400B4F4 RID: 46324
	private List<string> list_0;

	// Token: 0x0400B4F5 RID: 46325
	private int int_0;

	// Token: 0x0400B4F6 RID: 46326
	private Dictionary<string, GClass2694> dictionary_1;

	// Token: 0x0400B4F7 RID: 46327
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x02002387 RID: 9095
	[CompilerGenerated]
	private sealed class Class2142
	{
		// Token: 0x0600CF59 RID: 53081 RVA: 0x00367158 File Offset: 0x00365358
		internal bool method_0(HandbookData x)
		{
			return this.categoryIds.Contains(x.ParentId);
		}

		// Token: 0x0400B4F8 RID: 46328
		public IEnumerable<string> categoryIds;
	}

	// Token: 0x02002388 RID: 9096
	[CompilerGenerated]
	[Serializable]
	private sealed class Class2143
	{
		// Token: 0x0600CF5C RID: 53084 RVA: 0x00367177 File Offset: 0x00365377
		internal HandbookData method_0(HandbookData x)
		{
			return x.Clone();
		}

		// Token: 0x0600CF5D RID: 53085 RVA: 0x0036717F File Offset: 0x0036537F
		internal bool method_1(HandbookData x)
		{
			return x.ParentId == "5b5f78dc86f77409407a7f8e";
		}

		// Token: 0x0600CF5E RID: 53086 RVA: 0x00367191 File Offset: 0x00365391
		internal string method_2(HandbookData x)
		{
			return x.Id;
		}

		// Token: 0x0600CF5F RID: 53087 RVA: 0x00367199 File Offset: 0x00365399
		internal HandbookData method_3(HandbookData x)
		{
			return x.CloneAsCategory();
		}

		// Token: 0x0600CF60 RID: 53088 RVA: 0x003671A1 File Offset: 0x003653A1
		internal bool method_4(KeyValuePair<string, GClass2694> x)
		{
			return x.Value.Parent == null;
		}

		// Token: 0x0600CF61 RID: 53089 RVA: 0x003671B2 File Offset: 0x003653B2
		internal string method_5(KeyValuePair<string, GClass2694> x)
		{
			return x.Key;
		}

		// Token: 0x0600CF62 RID: 53090 RVA: 0x003671BB File Offset: 0x003653BB
		internal GClass2694 method_6(KeyValuePair<string, GClass2694> x)
		{
			return x.Value;
		}

		// Token: 0x0600CF63 RID: 53091 RVA: 0x003671A1 File Offset: 0x003653A1
		internal bool method_7(KeyValuePair<string, GClass2694> x)
		{
			return x.Value.Parent == null;
		}

		// Token: 0x0600CF64 RID: 53092 RVA: 0x003671B2 File Offset: 0x003653B2
		internal string method_8(KeyValuePair<string, GClass2694> x)
		{
			return x.Key;
		}

		// Token: 0x0600CF65 RID: 53093 RVA: 0x003671BB File Offset: 0x003653BB
		internal GClass2694 method_9(KeyValuePair<string, GClass2694> x)
		{
			return x.Value;
		}

		// Token: 0x0600CF66 RID: 53094 RVA: 0x003671A1 File Offset: 0x003653A1
		internal bool method_10(KeyValuePair<string, GClass2694> x)
		{
			return x.Value.Parent == null;
		}

		// Token: 0x0600CF67 RID: 53095 RVA: 0x003671B2 File Offset: 0x003653B2
		internal string method_11(KeyValuePair<string, GClass2694> x)
		{
			return x.Key;
		}

		// Token: 0x0600CF68 RID: 53096 RVA: 0x003671BB File Offset: 0x003653BB
		internal GClass2694 method_12(KeyValuePair<string, GClass2694> x)
		{
			return x.Value;
		}

		// Token: 0x0600CF69 RID: 53097 RVA: 0x003671C4 File Offset: 0x003653C4
		internal GClass2694 method_13(HandbookData x)
		{
			return new GClass2694
			{
				Data = x.Clone()
			};
		}

		// Token: 0x0600CF6A RID: 53098 RVA: 0x003671D7 File Offset: 0x003653D7
		internal string method_14(GClass2694 x)
		{
			return x.Data.Id;
		}

		// Token: 0x0600CF6B RID: 53099 RVA: 0x003671E4 File Offset: 0x003653E4
		internal IEnumerable<GClass2694> method_15(GClass2694 x)
		{
			return x.Children;
		}

		// Token: 0x0600CF6C RID: 53100 RVA: 0x003671EC File Offset: 0x003653EC
		internal bool method_16(GClass2694 y)
		{
			return y.New;
		}

		// Token: 0x0600CF6D RID: 53101 RVA: 0x003671E4 File Offset: 0x003653E4
		internal IEnumerable<GClass2694> method_17(GClass2694 x)
		{
			return x.Children;
		}

		// Token: 0x0600CF6E RID: 53102 RVA: 0x003671EC File Offset: 0x003653EC
		internal bool method_18(GClass2694 x)
		{
			return x.New;
		}

		// Token: 0x0600CF6F RID: 53103 RVA: 0x003671F4 File Offset: 0x003653F4
		internal bool method_19(GClass2694 x)
		{
			return x.Data.Type == ENodeType.Item;
		}

		// Token: 0x0600CF70 RID: 53104 RVA: 0x00014C31 File Offset: 0x00012E31
		internal void method_20(IResult result)
		{
		}

		// Token: 0x0600CF71 RID: 53105 RVA: 0x00367204 File Offset: 0x00365404
		internal int method_21(KeyValuePair<string, GClass2694> kvp)
		{
			if (kvp.Value.ChildrenDict.Count > 0)
			{
				return GClass2691.smethod_2(kvp.Value.ChildrenDict);
			}
			if (kvp.Value.Data.Type != ENodeType.Item)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x0400B4F9 RID: 46329
		public static readonly GClass2691.Class2143 class2143_0 = new GClass2691.Class2143();

		// Token: 0x0400B4FA RID: 46330
		public static Func<HandbookData, HandbookData> func_0;

		// Token: 0x0400B4FB RID: 46331
		public static Func<HandbookData, bool> func_1;

		// Token: 0x0400B4FC RID: 46332
		public static Func<HandbookData, string> func_2;

		// Token: 0x0400B4FD RID: 46333
		public static Func<HandbookData, HandbookData> func_3;

		// Token: 0x0400B4FE RID: 46334
		public static Func<KeyValuePair<string, GClass2694>, bool> func_4;

		// Token: 0x0400B4FF RID: 46335
		public static Func<KeyValuePair<string, GClass2694>, string> func_5;

		// Token: 0x0400B500 RID: 46336
		public static Func<KeyValuePair<string, GClass2694>, GClass2694> func_6;

		// Token: 0x0400B501 RID: 46337
		public static Func<KeyValuePair<string, GClass2694>, bool> func_7;

		// Token: 0x0400B502 RID: 46338
		public static Func<KeyValuePair<string, GClass2694>, string> func_8;

		// Token: 0x0400B503 RID: 46339
		public static Func<KeyValuePair<string, GClass2694>, GClass2694> func_9;

		// Token: 0x0400B504 RID: 46340
		public static Func<KeyValuePair<string, GClass2694>, bool> func_10;

		// Token: 0x0400B505 RID: 46341
		public static Func<KeyValuePair<string, GClass2694>, string> func_11;

		// Token: 0x0400B506 RID: 46342
		public static Func<KeyValuePair<string, GClass2694>, GClass2694> func_12;

		// Token: 0x0400B507 RID: 46343
		public static Func<HandbookData, GClass2694> func_13;

		// Token: 0x0400B508 RID: 46344
		public static Func<GClass2694, string> func_14;

		// Token: 0x0400B509 RID: 46345
		public static Func<GClass2694, IEnumerable<GClass2694>> func_15;

		// Token: 0x0400B50A RID: 46346
		public static Func<GClass2694, bool> func_16;

		// Token: 0x0400B50B RID: 46347
		public static Func<GClass2694, IEnumerable<GClass2694>> func_17;

		// Token: 0x0400B50C RID: 46348
		public static Func<GClass2694, bool> func_18;

		// Token: 0x0400B50D RID: 46349
		public static Func<GClass2694, bool> func_19;

		// Token: 0x0400B50E RID: 46350
		public static Callback callback_0;

		// Token: 0x0400B50F RID: 46351
		public static Func<KeyValuePair<string, GClass2694>, int> func_20;
	}

	// Token: 0x02002389 RID: 9097
	[CompilerGenerated]
	private sealed class Class2144
	{
		// Token: 0x0600CF73 RID: 53107 RVA: 0x00367243 File Offset: 0x00365443
		internal bool method_0(GClass2694 x)
		{
			return !this.onlyKnown || this.gclass2691_0.method_3(x.Data);
		}

		// Token: 0x0400B510 RID: 46352
		public bool onlyKnown;

		// Token: 0x0400B511 RID: 46353
		public GClass2691 gclass2691_0;
	}

	// Token: 0x0200238A RID: 9098
	[CompilerGenerated]
	private sealed class Class2145
	{
		// Token: 0x0600CF75 RID: 53109 RVA: 0x00367260 File Offset: 0x00365460
		internal bool method_0(HandbookData category)
		{
			return category.Id.Equals(this.testId, StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x0400B512 RID: 46354
		public string testId;
	}
}

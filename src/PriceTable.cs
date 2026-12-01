using System;
using System.Collections.Generic;
using System.IO;
using BepInEx.Logging;
using Newtonsoft.Json;

namespace LootPerSlotTag
{
    /// <summary>
    /// handbook 基准价表：tpl -> 价格。
    /// 数据源 = SPT_Runtime/SPT_Data/database/templates/handbook.json 的 Items[].Price。
    /// 游戏客户端计算商人收购价时用的就是这个基准价（再乘商人系数）。
    ///
    /// 4.1.6 适配：路径从 Aki_Data/Server/... 挪到了 SPT_Runtime/SPT_Data/...
    /// （已在 ModConfig.HandbookPath 默认值里改好），
    /// **JSON 结构没变** —— 仍是 { "Categories": [...], "Items": [ { "Id": ..., "Price": ... } ] }，
    /// 实测 4288 条。所以本文件的解析逻辑一行不用动。
    /// </summary>
    public static class PriceTable
    {
        private static readonly Dictionary<string, double> Map =
            new Dictionary<string, double>(StringComparer.Ordinal);

        public static int Count
        {
            get { return Map.Count; }
        }

        public static bool TryGet(string templateId, out double price)
        {
            if (string.IsNullOrEmpty(templateId))
            {
                price = 0;
                return false;
            }
            return Map.TryGetValue(templateId, out price);
        }

        public static void Load(ManualLogSource log)
        {
            Map.Clear();

            string path = ModConfig.Current.HandbookPath;
            if (!Path.IsPathRooted(path))
            {
                path = Path.Combine(ModConfig.GameRoot, path);
            }

            if (!File.Exists(path))
            {
                log.LogError("[LPS] 找不到 handbook 价格表：" + path + "（将不做任何标记）");
                return;
            }

            try
            {
                string json = File.ReadAllText(path);
                HandbookData data = JsonConvert.DeserializeObject<HandbookData>(json);
                if (data == null || data.Items == null)
                {
                    log.LogError("[LPS] handbook 内容异常，Items 为空。");
                    return;
                }

                for (int i = 0; i < data.Items.Count; i++)
                {
                    HandbookEntry e = data.Items[i];
                    if (e == null || string.IsNullOrEmpty(e.Id))
                    {
                        continue;
                    }
                    Map[e.Id] = e.Price;
                }

                log.LogInfo(string.Format("[LPS] 价格表载入 {0} 条：{1}", Map.Count, path));
            }
            catch (Exception e)
            {
                log.LogError("[LPS] 价格表解析失败：" + e);
            }
        }

        // ===== 反序列化模型 =====
        public class HandbookData
        {
            public List<HandbookEntry> Items;
        }

        public class HandbookEntry
        {
            public string Id;
            public double Price;
        }
    }
}

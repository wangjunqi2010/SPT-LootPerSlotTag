using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001629 RID: 5673
	[Serializable]
	public sealed class SupplyData : IBasePriceSource
	{
		// Token: 0x06008BB2 RID: 35762 RVA: 0x00275E58 File Offset: 0x00274058
		public double GetBasePrice(string itemId)
		{
			double num;
			if (!this.MarketPrices.TryGetValue(itemId, out num))
			{
				Debug.Log(string.Format("Not find item for id {0} name: {1} with price: {2}", itemId, itemId.LocalizedName(), num));
			}
			return num;
		}

		// Token: 0x04007F77 RID: 32631
		[JsonProperty("supplyNextTime")]
		public int SupplyNextTime;

		// Token: 0x04007F78 RID: 32632
		[JsonProperty("prices")]
		public Dictionary<string, double> MarketPrices;

		// Token: 0x04007F79 RID: 32633
		[JsonProperty("currencyCourses")]
		public Dictionary<string, double> CurrencyCourses;
	}
}

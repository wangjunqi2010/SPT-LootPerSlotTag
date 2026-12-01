using System;

namespace EFT
{
	// Token: 0x0200162A RID: 5674
	public interface IBasePriceSource
	{
		// Token: 0x06008BB4 RID: 35764
		double GetBasePrice(string itemId);
	}
}

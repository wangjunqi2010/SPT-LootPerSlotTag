using System;

namespace MoreCheckmarks
{
	// Token: 0x0200000A RID: 10
	internal class ProfileSelectionPatch
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00002104 File Offset: 0x00000304
		private static void Postfix()
		{
			MoreCheckmarksMod.modInstance.LoadData();
		}
	}
}

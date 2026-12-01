using System;
using UnityEngine;

// Token: 0x02000776 RID: 1910
public class HideoutGameWorld : ClientLocalGameWorld
{
	// Token: 0x06003FB8 RID: 16312 RVA: 0x001A2065 File Offset: 0x001A0265
	public override void BallisticsTick(float dt)
	{
		if (base.SharedBallisticsCalculator != null && base.SharedBallisticsCalculator.ActiveShotsCount > 0)
		{
			Physics.SyncTransforms();
		}
		base.BallisticsTick(dt);
	}

	// Token: 0x06003FB9 RID: 16313 RVA: 0x001A2089 File Offset: 0x001A0289
	public override void UpdateSynchronizableObjectLogic(float dt)
	{
	}
}

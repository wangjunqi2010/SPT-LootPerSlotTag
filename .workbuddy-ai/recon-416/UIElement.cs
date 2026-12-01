using System;
using System.Threading;
using JetBrains.Annotations;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F2D RID: 7981
	public class UIElement : SerializedMonoBehaviour, IShowable, IUIView, IDisposable
	{
		// Token: 0x1700296D RID: 10605
		// (get) Token: 0x0600F6FB RID: 63227 RVA: 0x0021E912 File Offset: 0x0021CB12
		[CanBeNull]
		public GameObject GameObject
		{
			get
			{
				if (this != null && base.gameObject != null)
				{
					return base.gameObject;
				}
				return null;
			}
		}

		// Token: 0x1700296E RID: 10606
		// (get) Token: 0x0600F6FC RID: 63228 RVA: 0x005EC290 File Offset: 0x005EA490
		public RectTransform RectTransform
		{
			get
			{
				RectTransform rectTransform;
				if ((rectTransform = this._rectTransform) == null)
				{
					rectTransform = (this._rectTransform = (RectTransform)base.transform);
				}
				return rectTransform;
			}
		}

		// Token: 0x1700296F RID: 10607
		// (get) Token: 0x0600F6FD RID: 63229 RVA: 0x0021E933 File Offset: 0x0021CB33
		public CancellationToken CancellationToken
		{
			get
			{
				return this.UI.CancellationToken;
			}
		}

		// Token: 0x17002970 RID: 10608
		// (get) Token: 0x0600F6FE RID: 63230 RVA: 0x0021E940 File Offset: 0x0021CB40
		public virtual Transform Transform
		{
			get
			{
				return base.transform;
			}
		}

		// Token: 0x0600F6FF RID: 63231 RVA: 0x0021E948 File Offset: 0x0021CB48
		public virtual void CorrectPosition(MarginsRect margins = default(MarginsRect))
		{
			if (this != null && base.transform != null)
			{
				this.RectTransform.CorrectPositionResolution(margins);
			}
		}

		// Token: 0x0600F700 RID: 63232 RVA: 0x0021E96D File Offset: 0x0021CB6D
		public void AddDisposable(Action action)
		{
			this.UI.AddDisposable(action);
		}

		// Token: 0x0600F701 RID: 63233 RVA: 0x0021E97B File Offset: 0x0021CB7B
		public void Dispose()
		{
			this.Close();
		}

		// Token: 0x0600F702 RID: 63234 RVA: 0x0021E983 File Offset: 0x0021CB83
		public virtual void Display()
		{
			this.ShowGameObject();
		}

		// Token: 0x0600F703 RID: 63235 RVA: 0x0021E98B File Offset: 0x0021CB8B
		public virtual void Close()
		{
			this.UI.Dispose();
			this.HideGameObject();
		}

		// Token: 0x0600F704 RID: 63236 RVA: 0x0021E99E File Offset: 0x0021CB9E
		public void ShowGameObject()
		{
			base.gameObject.SetActive(true);
		}

		// Token: 0x0600F705 RID: 63237 RVA: 0x0021E9AC File Offset: 0x0021CBAC
		public void HideGameObject()
		{
			base.gameObject.SetActive(false);
		}

		// Token: 0x0400BD4D RID: 48461
		protected readonly UIParent UI = new UIParent();

		// Token: 0x0400BD4E RID: 48462
		[NonSerialized]
		private RectTransform _rectTransform;
	}
}

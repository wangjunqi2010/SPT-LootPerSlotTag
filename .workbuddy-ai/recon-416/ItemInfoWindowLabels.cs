using System;
using System.Runtime.CompilerServices;
using EFT.UI.WeaponModding;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001E16 RID: 7702
	public class ItemInfoWindowLabels : UIElement
	{
		// Token: 0x17002889 RID: 10377
		// (get) Token: 0x0600ED08 RID: 60680 RVA: 0x00216CD8 File Offset: 0x00214ED8
		public DragTrigger DragTrigger
		{
			get
			{
				if (this._dragTrigger == null)
				{
					this._dragTrigger = this._previewPanel.AddComponent<DragTrigger>();
				}
				return this._dragTrigger;
			}
		}

		// Token: 0x1700288A RID: 10378
		// (get) Token: 0x0600ED09 RID: 60681 RVA: 0x00216CFF File Offset: 0x00214EFF
		public ScrollTrigger ScrollTrigger
		{
			get
			{
				if (this._scrollTrigger == null)
				{
					this._scrollTrigger = this._previewPanel.AddComponent<ScrollTrigger>();
				}
				return this._scrollTrigger;
			}
		}

		// Token: 0x0600ED0A RID: 60682 RVA: 0x005C3944 File Offset: 0x005C1B44
		public void Show(WeaponPreview weaponPreview, bool canDrag = true)
		{
			this._weaponPreview = weaponPreview;
			if (canDrag)
			{
				this.DragTrigger.onDrag += this.Rotate;
				this.UI.AddDisposable(new Action(this.CG_Show));
			}
			this.ScrollTrigger.OnOnScroll += this.Zoom;
			this.UI.AddDisposable(new Action(this.CG_Show1));
			base.ShowGameObject();
		}

		// Token: 0x0600ED0B RID: 60683 RVA: 0x00216D26 File Offset: 0x00214F26
		public void SetCaptionText(string value)
		{
			this._caption.text = value;
		}

		// Token: 0x0600ED0C RID: 60684 RVA: 0x00216D34 File Offset: 0x00214F34
		public void SetItemTypeText(string value, bool addToText = false)
		{
			this._itemType.text = (addToText ? (this._itemType.text + value) : value);
		}

		// Token: 0x0600ED0D RID: 60685 RVA: 0x00216D58 File Offset: 0x00214F58
		public void SetDescriptionText(string value)
		{
			this._description.text = value;
		}

		// Token: 0x0600ED0E RID: 60686 RVA: 0x00216D66 File Offset: 0x00214F66
		public void SetWeightText(string value)
		{
			this._weightText.text = value;
		}

		// Token: 0x0600ED0F RID: 60687 RVA: 0x00216D74 File Offset: 0x00214F74
		public void Rotate(PointerEventData pointerData)
		{
			this._weaponPreview.Rotate(pointerData.delta.x, pointerData.delta.y, 0f, 0f);
		}

		// Token: 0x0600ED10 RID: 60688 RVA: 0x00216DA1 File Offset: 0x00214FA1
		public void Zoom(PointerEventData pointerData)
		{
			this._weaponPreview.Zoom(pointerData.scrollDelta.y * 0.12f);
		}

		// Token: 0x0600ED12 RID: 60690 RVA: 0x00216DC7 File Offset: 0x00214FC7
		[CompilerGenerated]
		public void CG_Show()
		{
			this._dragTrigger.onDrag -= this.Rotate;
		}

		// Token: 0x0600ED13 RID: 60691 RVA: 0x00216DE0 File Offset: 0x00214FE0
		[CompilerGenerated]
		public void CG_Show1()
		{
			this._scrollTrigger.OnOnScroll -= this.Zoom;
		}

		// Token: 0x0400B420 RID: 46112
		private const float ZOOM_SPEED = 0.12f;

		// Token: 0x0400B421 RID: 46113
		[SerializeField]
		public GameObject _previewPanel;

		// Token: 0x0400B422 RID: 46114
		[SerializeField]
		public CustomTextMeshProUGUI _caption;

		// Token: 0x0400B423 RID: 46115
		[SerializeField]
		public CustomTextMeshProUGUI _itemType;

		// Token: 0x0400B424 RID: 46116
		[SerializeField]
		public CustomTextMeshProUGUI _description;

		// Token: 0x0400B425 RID: 46117
		[SerializeField]
		public CustomTextMeshProUGUI _weightText;

		// Token: 0x0400B426 RID: 46118
		private DragTrigger _dragTrigger;

		// Token: 0x0400B427 RID: 46119
		private ScrollTrigger _scrollTrigger;

		// Token: 0x0400B428 RID: 46120
		private WeaponPreview _weaponPreview;
	}
}

using System;
using System.Runtime.CompilerServices;
using EFT.UI.WeaponModding;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x0200270C RID: 9996
	public sealed class ItemInfoWindowLabels : UIElement
	{
		// Token: 0x1700211B RID: 8475
		// (get) Token: 0x0600E43B RID: 58427 RVA: 0x003BA762 File Offset: 0x003B8962
		private DragTrigger DragTrigger_0
		{
			get
			{
				if (this.dragTrigger_0 == null)
				{
					this.dragTrigger_0 = this._previewPanel.AddComponent<DragTrigger>();
				}
				return this.dragTrigger_0;
			}
		}

		// Token: 0x1700211C RID: 8476
		// (get) Token: 0x0600E43C RID: 58428 RVA: 0x003BA789 File Offset: 0x003B8989
		private ScrollTrigger ScrollTrigger_0
		{
			get
			{
				if (this.scrollTrigger_0 == null)
				{
					this.scrollTrigger_0 = this._previewPanel.AddComponent<ScrollTrigger>();
				}
				return this.scrollTrigger_0;
			}
		}

		// Token: 0x0600E43D RID: 58429 RVA: 0x003BA7B0 File Offset: 0x003B89B0
		internal void Show(WeaponPreview weaponPreview, bool canDrag = true)
		{
			this.weaponPreview_0 = weaponPreview;
			if (canDrag)
			{
				this.DragTrigger_0.onDrag += this.method_4;
				this.UI.AddDisposable(new Action(this.method_6));
			}
			this.ScrollTrigger_0.OnOnScroll += this.method_5;
			this.UI.AddDisposable(new Action(this.method_7));
			base.ShowGameObject();
		}

		// Token: 0x0600E43E RID: 58430 RVA: 0x003BA829 File Offset: 0x003B8A29
		internal void method_0(string value)
		{
			this._caption.text = value;
		}

		// Token: 0x0600E43F RID: 58431 RVA: 0x003BA837 File Offset: 0x003B8A37
		internal void method_1(string value, bool addToText = false)
		{
			this._itemType.text = (addToText ? (this._itemType.text + value) : value);
		}

		// Token: 0x0600E440 RID: 58432 RVA: 0x003BA85B File Offset: 0x003B8A5B
		internal void method_2(string value)
		{
			this._description.text = value;
		}

		// Token: 0x0600E441 RID: 58433 RVA: 0x003BA869 File Offset: 0x003B8A69
		internal void method_3(string value)
		{
			this._weightText.text = value;
		}

		// Token: 0x0600E442 RID: 58434 RVA: 0x003BA877 File Offset: 0x003B8A77
		private void method_4(PointerEventData pointerData)
		{
			this.weaponPreview_0.Rotate(pointerData.delta.x, pointerData.delta.y, 0f, 0f);
		}

		// Token: 0x0600E443 RID: 58435 RVA: 0x003BA8A4 File Offset: 0x003B8AA4
		private void method_5(PointerEventData pointerData)
		{
			this.weaponPreview_0.Zoom(pointerData.scrollDelta.y * 0.12f);
		}

		// Token: 0x0600E445 RID: 58437 RVA: 0x003BA8C2 File Offset: 0x003B8AC2
		[CompilerGenerated]
		private void method_6()
		{
			this.dragTrigger_0.onDrag -= this.method_4;
		}

		// Token: 0x0600E446 RID: 58438 RVA: 0x003BA8DB File Offset: 0x003B8ADB
		[CompilerGenerated]
		private void method_7()
		{
			this.scrollTrigger_0.OnOnScroll -= this.method_5;
		}

		// Token: 0x0400C6A7 RID: 50855
		private const float float_0 = 0.12f;

		// Token: 0x0400C6A8 RID: 50856
		[SerializeField]
		private GameObject _previewPanel;

		// Token: 0x0400C6A9 RID: 50857
		[SerializeField]
		private CustomTextMeshProUGUI _caption;

		// Token: 0x0400C6AA RID: 50858
		[SerializeField]
		private CustomTextMeshProUGUI _itemType;

		// Token: 0x0400C6AB RID: 50859
		[SerializeField]
		private CustomTextMeshProUGUI _description;

		// Token: 0x0400C6AC RID: 50860
		[SerializeField]
		private CustomTextMeshProUGUI _weightText;

		// Token: 0x0400C6AD RID: 50861
		private DragTrigger dragTrigger_0;

		// Token: 0x0400C6AE RID: 50862
		private ScrollTrigger scrollTrigger_0;

		// Token: 0x0400C6AF RID: 50863
		private WeaponPreview weaponPreview_0;
	}
}

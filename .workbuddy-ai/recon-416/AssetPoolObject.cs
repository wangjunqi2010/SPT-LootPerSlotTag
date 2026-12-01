using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using JsonType;
using Microsoft.Extensions.ObjectPool;
using UnityEngine;

namespace EFT.AssetsManager
{
	// Token: 0x020020CD RID: 8397
	[DisallowMultipleComponent]
	public class AssetPoolObject : MonoBehaviour
	{
		// Token: 0x0601074A RID: 67402 RVA: 0x0022B3DB File Offset: 0x002295DB
		static AssetPoolObject()
		{
			AssetPoolObject._assetPoolObjectComponentsPool.Preallocate<List<AssetPoolObject>>(10);
		}

		// Token: 0x17002B7D RID: 11133
		// (get) Token: 0x0601074B RID: 67403 RVA: 0x0022B3F8 File Offset: 0x002295F8
		// (set) Token: 0x0601074C RID: 67404 RVA: 0x0022B400 File Offset: 0x00229600
		public bool IsStub { get; set; }

		// Token: 0x17002B7E RID: 11134
		// (get) Token: 0x0601074D RID: 67405 RVA: 0x0022B409 File Offset: 0x00229609
		// (set) Token: 0x0601074E RID: 67406 RVA: 0x0022B411 File Offset: 0x00229611
		public bool IsInPool { get; set; }

		// Token: 0x0601074F RID: 67407 RVA: 0x0062D308 File Offset: 0x0062B508
		public static void ReturnToPool(GameObject gameObject, bool immediate = true)
		{
			if (gameObject == null)
			{
				ObjectsFactory.Logger.LogError("ClearFromChildedPoolObjects.GameObject is null somehow", Array.Empty<object>());
				return;
			}
			AssetPoolObject component = gameObject.GetComponent<AssetPoolObject>();
			if (component == null)
			{
				AssetPoolObject.DestroyGameObject(gameObject, immediate);
				return;
			}
			AssetPoolObject.ReturnToPool(component, immediate);
		}

		// Token: 0x06010750 RID: 67408 RVA: 0x0022B41A File Offset: 0x0022961A
		public static void ReturnToPool(AssetPoolObject assetPoolObject, bool immediate = true)
		{
			if (assetPoolObject != null)
			{
				if (!assetPoolObject.IsStub)
				{
					AssetPoolObject.ReturnToPool(assetPoolObject);
					return;
				}
				AssetPoolObject.ClearChildren(assetPoolObject.gameObject, assetPoolObject, immediate);
				AssetPoolObject.DestroyGameObject(assetPoolObject.gameObject, immediate);
			}
		}

		// Token: 0x06010751 RID: 67409 RVA: 0x0062D354 File Offset: 0x0062B554
		public static void ClearChildren(GameObject gameObject, AssetPoolObject parentAssetPoolObject, bool immediate)
		{
			if (gameObject == null)
			{
				return;
			}
			List<AssetPoolObject> list = AssetPoolObject._assetPoolObjectComponentsPool.Get();
			gameObject.GetComponentsInChildren<AssetPoolObject>(true, list);
			for (int i = list.Count - 1; i >= 0; i--)
			{
				AssetPoolObject assetPoolObject = list[i];
				if (!(assetPoolObject == parentAssetPoolObject))
				{
					if (assetPoolObject.IsStub)
					{
						AssetPoolObject.DestroyGameObject(assetPoolObject.gameObject, immediate);
					}
					else
					{
						AssetPoolObject.ReturnToPool(assetPoolObject);
					}
				}
			}
			AssetPoolObject._assetPoolObjectComponentsPool.Return(list);
		}

		// Token: 0x06010752 RID: 67410 RVA: 0x0062D3CC File Offset: 0x0062B5CC
		public static void ReturnToPool(AssetPoolObject assetPoolObject)
		{
			if (assetPoolObject._assetsPoolParent != null)
			{
				if (assetPoolObject._assetsPoolParent.IsWillBeDestroyedByParent)
				{
					return;
				}
				if (!assetPoolObject.IsInPool)
				{
					assetPoolObject.ReturnToPool();
					return;
				}
				ObjectsFactory.Logger.LogWarnFields(new object[]
				{
					"Object already in pool",
					assetPoolObject.Name,
					"id",
					assetPoolObject.GetHashCode()
				});
				return;
			}
			else
			{
				AssetPoolObject[] components = assetPoolObject.GetComponents<AssetPoolObject>();
				ObjectsFactory.Logger.LogErrorFields(new object[]
				{
					"Can't return to pool cause _assetsPoolParent == null",
					assetPoolObject.Name,
					"Multiple AssetPoolObject",
					components.Length > 1,
					"id",
					assetPoolObject.GetHashCode()
				});
				if (components.Length > 1)
				{
					global::UnityEngine.Object.DestroyImmediate(assetPoolObject);
					return;
				}
				AssetPoolObject.DestroyGameObject(assetPoolObject.gameObject, true);
				return;
			}
		}

		// Token: 0x06010753 RID: 67411 RVA: 0x0022B44D File Offset: 0x0022964D
		public static void DestroyGameObject(GameObject gameObject, bool immediate)
		{
			if (gameObject == null)
			{
				return;
			}
			ObjectsFactory.Logger.LogTraceFields(new object[] { "Destroying not a pool object", gameObject.name });
			if (immediate)
			{
				global::UnityEngine.Object.DestroyImmediate(gameObject);
				return;
			}
			global::UnityEngine.Object.Destroy(gameObject);
		}

		// Token: 0x17002B7F RID: 11135
		// (get) Token: 0x06010754 RID: 67412 RVA: 0x0022B48B File Offset: 0x0022968B
		public string Name
		{
			get
			{
				if (this._assetsPoolParent == null)
				{
					return base.name;
				}
				return this._assetsPoolParent.PoolShortName;
			}
		}

		// Token: 0x06010755 RID: 67413 RVA: 0x0022B4A7 File Offset: 0x002296A7
		public void StoreCollider(Collider coll)
		{
			this.RegisteredCollidersToDisable.Add(new AssetPoolObject.ColliderLayer
			{
				Collider = coll,
				Layer = coll.gameObject.layer,
				WasEnabled = coll.enabled
			});
		}

		// Token: 0x06010756 RID: 67414 RVA: 0x0062D4A8 File Offset: 0x0062B6A8
		public virtual void OnGetFromPool()
		{
			foreach (IPoolComponent poolComponent in this.Components)
			{
				poolComponent.OnGetFromPool(this);
			}
			foreach (Renderer renderer in this.Renderers)
			{
				renderer.forceRenderingOff = false;
			}
			this.IsInPool = false;
		}

		// Token: 0x06010757 RID: 67415 RVA: 0x0062D544 File Offset: 0x0062B744
		public virtual void ReturnToPool()
		{
			AssetPoolObject.ClearChildren(base.gameObject, this, true);
			base.transform.localScale = Vector3.one;
			if (this.IsStub)
			{
				return;
			}
			foreach (IPoolComponent poolComponent in this.Components)
			{
				poolComponent.OnReturnToPool(this);
				poolComponent.enabled = false;
			}
			foreach (Component component in this.RegisteredComponentsToClean)
			{
				if (component is Rigidbody)
				{
					global::UnityEngine.Object.Destroy(component);
				}
				else
				{
					global::UnityEngine.Object.DestroyImmediate(component);
				}
			}
			this.RegisteredComponentsToClean.Clear();
			foreach (AssetPoolObject.ColliderLayer colliderLayer in this.RegisteredCollidersToDisable)
			{
				colliderLayer.Reset();
			}
			this.RegisteredCollidersToDisable.Clear();
			foreach (Renderer renderer in this.Renderers)
			{
				renderer.forceRenderingOff = false;
			}
			if (this._assetsPoolParent == null)
			{
				ObjectsFactory.Logger.LogWarn("Assets pool parent is null", Array.Empty<object>());
				GameObject gameObject = base.gameObject;
				gameObject.SetActive(false);
				global::UnityEngine.Object.Destroy(gameObject);
				return;
			}
			this.DisposeContainerCollectionView();
			if (this._assetsPoolParent.IsDisposed)
			{
				ObjectsFactory.Logger.LogError("Returning asset to pool when the pool is already destroyed. Please find out what causes this.", Array.Empty<object>());
				return;
			}
			this._assetsPoolParent.Push(this);
			this.IsInPool = true;
		}

		// Token: 0x06010758 RID: 67416 RVA: 0x0022B4DD File Offset: 0x002296DD
		public void CollectObjectComponents()
		{
			this.Components = base.gameObject.GetComponentsInChildren<IPoolComponent>().ToList<IPoolComponent>();
		}

		// Token: 0x06010759 RID: 67417 RVA: 0x0022B4F5 File Offset: 0x002296F5
		public void RegisterComponent(IPoolComponent component)
		{
			this.Components.Add(component);
		}

		// Token: 0x0601075A RID: 67418 RVA: 0x0022B503 File Offset: 0x00229703
		public void UnregisterComponent(IPoolComponent component)
		{
			this.Components.Remove(component);
		}

		// Token: 0x0601075B RID: 67419 RVA: 0x0022B512 File Offset: 0x00229712
		public virtual void Init(ResourceTypeInfo resourceType, bool isStub = false)
		{
			this.ResourceType = resourceType;
			this.IsStub = isStub;
		}

		// Token: 0x0601075C RID: 67420 RVA: 0x0062D718 File Offset: 0x0062B918
		public virtual void OnCreatePoolRoleModel()
		{
			this.CollectObjectComponents();
			foreach (IPoolComponent poolComponent in this.Components)
			{
				poolComponent.enabled = false;
				poolComponent.OnCreatePoolRoleModel(this);
			}
			foreach (Collider collider in base.gameObject.GetComponentsInChildren<Collider>(true))
			{
				if (!collider.isTrigger)
				{
					this.Colliders.Add(collider);
				}
			}
			Renderer[] componentsInChildren2 = base.gameObject.GetComponentsInChildren<Renderer>(true);
			this.Renderers.Clear();
			foreach (Renderer renderer in componentsInChildren2)
			{
				this.Renderers.Add(renderer);
			}
			this.IsInPool = true;
		}

		// Token: 0x0601075D RID: 67421 RVA: 0x0062D7EC File Offset: 0x0062B9EC
		public virtual void InheritRoleModelData<TAssetPoolObject>(TAssetPoolObject roleModel) where TAssetPoolObject : AssetPoolObject
		{
			this.CollectObjectComponents();
			for (int i = 0; i < this.Components.Count; i++)
			{
				IPoolComponent poolComponent = this.Components[i];
				IPoolComponent poolComponent2 = roleModel.Components[i];
				poolComponent.InheritRoleModelData(poolComponent2);
			}
		}

		// Token: 0x0601075E RID: 67422 RVA: 0x0062D83C File Offset: 0x0062BA3C
		public virtual void OnCreatePoolObject<TAssetPoolObject>([CanBeNull] AbstractAssetsPool<TAssetPoolObject> assetsPoolParent) where TAssetPoolObject : AssetPoolObject
		{
			this._assetsPoolParent = assetsPoolParent;
			foreach (IPoolComponent poolComponent in this.Components)
			{
				poolComponent.OnCreatePoolObject(this);
			}
			this.IsInPool = true;
		}

		// Token: 0x0601075F RID: 67423 RVA: 0x0022B522 File Offset: 0x00229722
		public void Destroy<TAssetPoolObject>(AbstractAssetsPool<TAssetPoolObject> ownerAssetsPool) where TAssetPoolObject : AssetPoolObject
		{
			if (ownerAssetsPool == this._assetsPoolParent)
			{
				this._isDestroyedByAssetPool = true;
				global::UnityEngine.Object.Destroy(base.gameObject);
			}
		}

		// Token: 0x06010760 RID: 67424 RVA: 0x0022B53F File Offset: 0x0022973F
		public virtual void OnDestroy()
		{
			this.DisposeContainerCollectionView();
			this.Renderers.Clear();
		}

		// Token: 0x06010761 RID: 67425 RVA: 0x0062D89C File Offset: 0x0062BA9C
		public List<Collider> GetColliders(bool includeNestedAssetPoolObjects)
		{
			if (includeNestedAssetPoolObjects)
			{
				AssetPoolObject[] componentsInChildren = base.gameObject.GetComponentsInChildren<AssetPoolObject>(true);
				if (componentsInChildren.Length != 0)
				{
					List<Collider> list = new List<Collider>();
					list.AddRange(this.Colliders);
					foreach (AssetPoolObject assetPoolObject in componentsInChildren)
					{
						list.AddRange(assetPoolObject.Colliders);
					}
					return list;
				}
			}
			return this.Colliders;
		}

		// Token: 0x06010762 RID: 67426 RVA: 0x0022B552 File Offset: 0x00229752
		public void DisposeContainerCollectionView()
		{
			if (this.ContainerCollectionView != null)
			{
				this.ContainerCollectionView.Dispose();
				this.ContainerCollectionView = null;
			}
		}

		// Token: 0x06010763 RID: 67427 RVA: 0x0062D8FC File Offset: 0x0062BAFC
		public void CollectOriginallyEnabledComponents()
		{
			this._originallyEnabledComponents.Clear();
			foreach (Component component in base.GetComponentsInChildren<Component>(true))
			{
				if (component.IsEnabledUniversal())
				{
					this._originallyEnabledComponents.Add(component);
				}
			}
		}

		// Token: 0x06010764 RID: 67428 RVA: 0x0062D944 File Offset: 0x0062BB44
		public void SetOriginalComponentsEnabled(bool enabled)
		{
			for (int i = 0; i < this._originallyEnabledComponents.Count; i++)
			{
				Component component = this._originallyEnabledComponents[i];
				if (component != null)
				{
					component.SetEnabledUniversal(enabled);
				}
			}
		}

		// Token: 0x0400CAD8 RID: 51928
		private static readonly Microsoft.Extensions.ObjectPool.ObjectPool<List<AssetPoolObject>> _assetPoolObjectComponentsPool = new DefaultObjectPool<List<AssetPoolObject>>(new AssetPoolObject.AssetsPoolObjectComponentPoolPolicy());

		// Token: 0x0400CAD9 RID: 51929
		public List<string> PoolHistory = new List<string>();

		// Token: 0x0400CADA RID: 51930
		public List<Collider> Colliders = new List<Collider>();

		// Token: 0x0400CADB RID: 51931
		public List<IPoolComponent> Components = new List<IPoolComponent>();

		// Token: 0x0400CADC RID: 51932
		public List<Renderer> Renderers = new List<Renderer>();

		// Token: 0x0400CADD RID: 51933
		[SerializeField]
		public List<Component> _originallyEnabledComponents = new List<Component>();

		// Token: 0x0400CADE RID: 51934
		[CompilerGenerated]
		private bool _isStub;

		// Token: 0x0400CADF RID: 51935
		[CanBeNull]
		public ContainerCollectionView ContainerCollectionView;

		// Token: 0x0400CAE0 RID: 51936
		[CompilerGenerated]
		private bool _isInPool;

		// Token: 0x0400CAE1 RID: 51937
		protected ResourceTypeInfo ResourceType;

		// Token: 0x0400CAE2 RID: 51938
		private IAssetPool _assetsPoolParent;

		// Token: 0x0400CAE3 RID: 51939
		private bool _isDestroyedByAssetPool;

		// Token: 0x0400CAE4 RID: 51940
		public List<Component> RegisteredComponentsToClean = new List<Component>();

		// Token: 0x0400CAE5 RID: 51941
		public List<AssetPoolObject.ColliderLayer> RegisteredCollidersToDisable = new List<AssetPoolObject.ColliderLayer>();

		// Token: 0x0200383C RID: 14396
		public class AssetsPoolObjectComponentPoolPolicy : PooledObjectPolicy<List<AssetPoolObject>>
		{
			// Token: 0x06015783 RID: 87939 RVA: 0x00261BD0 File Offset: 0x0025FDD0
			public override List<AssetPoolObject> Create()
			{
				return new List<AssetPoolObject>(10);
			}

			// Token: 0x06015784 RID: 87940 RVA: 0x00261BD9 File Offset: 0x0025FDD9
			public override bool Return(List<AssetPoolObject> obj)
			{
				obj.Clear();
				return true;
			}
		}

		// Token: 0x0200383D RID: 14397
		public class ColliderLayer
		{
			// Token: 0x06015786 RID: 87942 RVA: 0x00261BEA File Offset: 0x0025FDEA
			public void Reset()
			{
				this.Collider.gameObject.layer = this.Layer;
				this.Collider.enabled = this.WasEnabled;
			}

			// Token: 0x040123B4 RID: 74676
			public Collider Collider;

			// Token: 0x040123B5 RID: 74677
			public int Layer;

			// Token: 0x040123B6 RID: 74678
			public bool WasEnabled;
		}
	}
}

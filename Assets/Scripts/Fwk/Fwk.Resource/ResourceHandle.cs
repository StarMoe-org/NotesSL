using System;
using UnityEngine;

namespace Fwk.Resource
{
	public class ResourceHandle : IDisposable
	{
		protected readonly ResourceEntity InternalEntity;

		private readonly UnityEngine.Object _asset;

		private bool _disposed;

		public string FilePath => InternalEntity.FilePath;

		public bool IsDisposed => _disposed;

		public bool IsAvailable
		{
			get
			{
				ResourceEntity internalEntity = InternalEntity;
				if (internalEntity != null)
				{
					if (!internalEntity.IsAvailable)
					{
						return false;
					}
					return (uint)(internalEntity._status + -4) < 4294967294u;
				}
				return false;
			}
		}

		public bool SkipCacheOnUnload { get; set; }

		public ResourceHandle(ResourceEntity entity, UnityEngine.Object asset)
		{
			InternalEntity = entity;
			_asset = asset;
			_disposed = false;
		}

		public void Dispose()
		{
			if (!_disposed)
			{
				UnityEngine.Object asset = _asset;
				_disposed = true;
				if (asset is not null && asset is GameObject)
				{
					UnityEngine.Object.Destroy(asset as GameObject);
				}
				bool flag = SkipCacheOnUnload;
				ResourceEntity internalEntity = InternalEntity;
				if (flag)
				{
					internalEntity.SkipCacheOnUnload = true;
				}
				internalEntity.DecrementReference();
			}
		}

		public GameObject? GetLoadedGameObject()
		{
			return GetAsset<GameObject>();
		}

		public Sprite? GetLoadedSprite()
		{
			return GetAsset<Sprite>();
		}

		public UnityEngine.Object? GetLoadedAsset()
		{
			return GetAsset<UnityEngine.Object>();
		}

		protected T? GetAsset<T>() where T : UnityEngine.Object
		{
			return _asset as T;
		}
	}
	public class ResourceHandle<T> : ResourceHandle where T : UnityEngine.Object
	{
		public ResourceHandle(ResourceEntity entity, UnityEngine.Object asset)
			: base(entity, asset)
		{
		}

		public T? GetAsset()
		{
			return GetAsset<T>();
		}
	}
}

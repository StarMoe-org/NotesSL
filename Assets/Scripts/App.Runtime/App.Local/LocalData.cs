using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Fwk.Local;
using Fwk.Master;

namespace App.Local
{
	public sealed class LocalData : SingletonBase<LocalData>, ILocalDataReader, ILocalDataWriter
	{
		private LocalDataLoader _cacheLoader;

		private LocalPersistDataLoader _persistDataLoader;

		private LocalPermanentDataLoader _permanentDataLoader;

		private CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();

		public LocalCacheData Cache => _cacheLoader.Data;

		public LocalPersistData PersistData => _persistDataLoader.Data;

		public LocalPermanentData PermanentData => _permanentDataLoader.Data;

		protected override void OnDispose()
		{
			CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				_cancellationTokenSource?.Dispose();
			}
			_cancellationTokenSource = null;
			_cacheLoader.Dispose();
			_persistDataLoader.Dispose();
			_permanentDataLoader.Dispose();
		}

		public bool IsLoaded()
		{
			if (SingletonBase<LocalData>.ExistsInstance())
			{
				if (Cache == null)
				{
					return false;
				}
				if (PersistData == null)
				{
					return false;
				}
				return PermanentData != null;
			}
			return false;
		}

		public void Boot(ICryptProvider cryptProvider)
		{
			_cacheLoader = new LocalDataLoader();
			_cacheLoader.Boot(cryptProvider);
			_persistDataLoader = new LocalPersistDataLoader();
			_persistDataLoader.Boot(cryptProvider);
			_permanentDataLoader = new LocalPermanentDataLoader();
			_permanentDataLoader.Boot(cryptProvider);
		}

		public void OnUpdate()
		{
			_cacheLoader.OnUpdate();
			_persistDataLoader.OnUpdate();
			_permanentDataLoader.OnUpdate();
		}

		public async UniTask LoadAsync(CancellationToken token = default(CancellationToken))
		{
			UniTask[] array = new UniTask[3]
			{
				_cacheLoader.LoadAsync(token),
				default,
				default
			};
			UniTask uniTask = _persistDataLoader.LoadAsync(token);
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = uniTask;
			array[2] = _permanentDataLoader.LoadAsync(token);
			await UniTask.WhenAll(array);
		}

		public void Save()
		{
			_cacheLoader.Save();
			_persistDataLoader.Save();
			_permanentDataLoader.Save();
		}

		public async UniTask SaveAsync(CancellationToken token = default(CancellationToken))
		{
			UniTask[] array = new UniTask[3]
			{
				_cacheLoader.SaveAsync(token),
				default,
				default
			};
			UniTask uniTask = _persistDataLoader.SaveAsync(token);
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = uniTask;
			array[2] = _permanentDataLoader.SaveAsync(token);
			await UniTask.WhenAll(array);
		}

		public void SavePersistData()
		{
			_persistDataLoader.Save();
		}
	}
}

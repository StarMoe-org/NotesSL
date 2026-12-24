using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Fwk.Resource.Cache;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace Fwk.Resource
{
	[Serializable]
	public sealed class ResourceEntity : CachedResourceBase, IDisposable
	{
		public enum StatusType
		{
			Loading,
			Available,
			LoadingFailed,
			Disposed
		}

		[CompilerGenerated]
		internal sealed class _003C_003Ec__DisplayClass58_0<T> where T : notnull, UnityEngine.Object
		{
			public AsyncOperationHandle<T> handle;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CInternalLoadAsync_003Ed__58<T> : IAsyncStateMachine where T : notnull, UnityEngine.Object
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public ResourceEntity _003C_003E4__this;

			internal _003C_003Ec__DisplayClass58_0<T> _003C_003E8__1;

			internal CancellationTokenSource _003ClinkedCts_003E5__2;

			internal UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				int num4;
				Exception exception;
				try
				{
					int num = _003C_003E1__state;
					ResourceEntity resourceEntity = _003C_003E4__this;
					int num2;
					if (num != 0)
					{
						_003C_003E8__1 = new _003C_003Ec__DisplayClass58_0<T>();
						_003ClinkedCts_003E5__2 = CancellationTokenSource.CreateLinkedTokenSource(resourceEntity._cts.Token);
						if (num != 0)
						{
							num2 = 0;
							goto IL_012b;
						}
					}
					num2 = 1;
					IL_012b:
					bool flag = default;
					bool flag3 = default;
					Exception ex5;
					try
					{
						int num3;
						UniTask.Awaiter awaiter2 = default;
						bool flag2 = default;
						switch (num2)
						{
						default:
						{
							flag = (uint)num >> 31 != 0;
							AssetReference assetReference = resourceEntity.AssetRef;
							object key = ((assetReference == null) ? ((object)resourceEntity._FilePath) : ((object)assetReference));
							_003C_003Ec__DisplayClass58_0<T> obj = _003C_003E8__1;
							flag = (uint)num >> 31 != 0;
							AsyncOperationHandle<T> handle = Addressables.LoadAssetAsync<T>(key);
							flag = (uint)num >> 31 != 0;
							obj.handle = handle;
							flag = (uint)num >> 31 != 0;
							if (num != 0)
							{
								num3 = 0;
								break;
							}
							goto case 1;
						}
						case 1:
						{
							UniTask.Awaiter awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							_003C_003E1__state = -1;
							awaiter2 = awaiter;
							flag2 = true;
							num3 = 1;
							break;
						}
						}
						Exception ex3;
						try
						{
							switch (num3)
							{
							default:
							{
								_003C_003Ec__DisplayClass58_0<T> obj2 = _003C_003E8__1;
								flag3 = (uint)num >> 31 != 0;
								AsyncOperationHandle<T> asyncOperationHandle = obj2.handle;
								flag3 = (uint)num >> 31 != 0;
								AsyncOperationHandle operationHandle = asyncOperationHandle;
								flag3 = (uint)num >> 31 != 0;
								resourceEntity._operationHandle = operationHandle;
								flag3 = (uint)num >> 31 != 0;
								_003C_003Ec__DisplayClass58_0<T> CS_0024_003C_003E8__locals1 = _003C_003E8__1;
								flag3 = (uint)num >> 31 != 0;
								Func<bool> predicate = () => CS_0024_003C_003E8__locals1.handle.IsDone;
								flag3 = (uint)num >> 31 != 0;
								CancellationTokenSource cancellationTokenSource = _003ClinkedCts_003E5__2;
								flag3 = (uint)num >> 31 != 0;
								flag3 = (uint)num >> 31 != 0;
								CancellationToken token = cancellationTokenSource.Token;
								flag3 = (uint)num >> 31 != 0;
								UniTask task = UniTask.WaitUntil(predicate, PlayerLoopTiming.Update, token);
								flag3 = (uint)num >> 31 != 0;
								flag3 = (uint)num >> 31 != 0;
								if (task.Status != UniTaskStatus.Pending)
								{
									UniTask.Awaiter awaiter3 = new UniTask.Awaiter(in task);
									flag2 = flag3;
									awaiter2 = awaiter3;
									break;
								}
								_003C_003E1__state = 0;
								_003C_003Eu__1 = new UniTask.Awaiter(in task);
								flag3 = false;
								UniTask.Awaiter awaiter4 = new UniTask.Awaiter(in task);
								flag3 = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
								goto IL_0b48;
							}
							case 1:
								break;
							}
							flag3 = flag2;
							awaiter2.GetResult();
							_003C_003Ec__DisplayClass58_0<T> obj3 = _003C_003E8__1;
							flag3 = flag2;
							flag3 = flag2;
							if (obj3.handle.Status == AsyncOperationStatus.Succeeded)
							{
								_003C_003Ec__DisplayClass58_0<T> obj4 = _003C_003E8__1;
								flag3 = flag2;
								flag3 = flag2;
								T result = obj4.handle.Result;
								flag3 = flag2;
								flag3 = flag2;
								resourceEntity.SetAvailable(result);
							}
							else
							{
								_003C_003Ec__DisplayClass58_0<T> obj5 = _003C_003E8__1;
								flag3 = flag2;
								flag3 = flag2;
								Exception ex = obj5.handle.OperationException;
								flag3 = flag2;
								StringBuilder stringBuilder = new StringBuilder();
								flag3 = flag2;
								if (ex != null)
								{
									flag3 = flag2;
									do
									{
										flag3 = flag2;
										if (stringBuilder.Length >= 1)
										{
											flag3 = flag2;
											StringBuilder stringBuilder2 = stringBuilder.Append(" <- ");
										}
										flag3 = flag2;
										Type type = ex.GetType();
										flag3 = flag2;
										flag3 = flag2;
										string name = type.Name;
										flag3 = flag2;
										StringBuilder stringBuilder3 = stringBuilder.Append(name);
										flag3 = flag2;
										flag3 = flag2;
										StringBuilder stringBuilder4 = stringBuilder3.Append(':');
										flag3 = flag2;
										string message = ex.Message;
										flag3 = flag2;
										flag3 = flag2;
										StringBuilder stringBuilder5 = stringBuilder4.Append(message);
										ex = ex.InnerException;
									}
									while (ex != null);
								}
								flag3 = flag2;
								string filePath = resourceEntity._FilePath;
								flag3 = flag2;
								object arg = Time.frameCount;
								flag3 = flag2;
								flag3 = flag2;
								string text = $"Addressable load failed: {filePath} f:{arg}";
								_003C_003Ec__DisplayClass58_0<T> obj6 = _003C_003E8__1;
								flag3 = flag2;
								flag3 = flag2;
								object arg2 = obj6.handle.Status;
								flag3 = flag2;
								flag3 = flag2;
								object arg3 = Application.internetReachability;
								flag3 = flag2;
								flag3 = flag2;
								string text2 = $" status:{arg2} reachability:{arg3}";
								_003C_003Ec__DisplayClass58_0<T> obj7 = _003C_003E8__1;
								flag3 = flag2;
								flag3 = flag2;
								Exception operationException = obj7.handle.OperationException;
								string text3;
								if (operationException != null)
								{
									flag3 = flag2;
									text3 = operationException.Message;
								}
								else
								{
									text3 = null;
								}
								flag3 = flag2;
								string message2 = text + text2 + " exception:" + text3;
								flag3 = flag2;
								Debug.LogError(message2);
							}
						}
						catch (Exception ex2)
						{
							ex3 = ex2;
							num4 = 0;
							goto IL_0bc9;
						}
						flag3 = flag2;
						num4 = 16;
						ex3 = null;
						goto IL_0bc9;
						IL_0b48:
						flag3 = false;
						num4 = 8;
						ex3 = null;
						IL_0bc9:
						if (flag3)
						{
							flag = flag3;
							resourceEntity._loadTask = null;
							flag = flag3;
							flag = flag3;
							if (resourceEntity.IsLoading)
							{
								flag = flag3;
								flag = flag3;
								if (!resourceEntity.IsDisposed)
								{
									flag = flag3;
									resourceEntity._status = StatusType.LoadingFailed;
								}
							}
						}
						if (ex3 != null)
						{
							flag = flag3;
							throw ex3;
						}
					}
					catch (Exception ex4)
					{
						ex5 = ex4;
						flag3 = flag;
						num4 = 0;
						goto IL_0d6d;
					}
					if ((num4 | 0x10) != 16)
					{
						ex5 = null;
					}
					else
					{
						ex5 = null;
						num4 = 17;
					}
					IL_0d6d:
					if (flag3)
					{
						((IDisposable)_003ClinkedCts_003E5__2)?.Dispose();
					}
					if (ex5 != null)
					{
						throw ex5;
					}
				}
				catch (Exception ex6)
				{
					exception = ex6;
					goto IL_0eab;
				}
				switch (num4)
				{
				default:
					return;
				case 0:
					break;
				case 17:
					_003C_003E1__state = -2;
					_003C_003E8__1 = null;
					_003ClinkedCts_003E5__2 = null;
					_003C_003Et__builder.SetResult();
					return;
				}
				exception = null;
				IL_0eab:
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003ClinkedCts_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		internal StatusType _status;

		private int _referenceCount;

		private Type _assetType;

		private AsyncOperationHandle _operationHandle;

		private SceneInstance _sceneInstance;

		private CancellationTokenSource? _cts = new CancellationTokenSource();

		private UniTask? _loadTask;

		private UnityEngine.Object? _loadedAsset;

		internal string _FilePath;

		public AsyncOperationHandle OperationHandle
		{
			get
			{
				return _operationHandle;
			}
			set
			{
				_operationHandle = value;
			}
		}

		public SceneInstance? SceneInstance
		{
			get
			{
				SceneInstance sceneInstance = _sceneInstance;
				SceneInstance? sceneInstance2 = null;
				return sceneInstance;
			}
		}

		public int Id { get; }

		public string FilePath => _FilePath;

		public AssetReference? AssetRef { get; }

		public bool IsDone => _status == StatusType.Available;

		public bool IsLoading => _status == StatusType.Loading;

		public bool IsAvailable
		{
			get
			{
				if (_status == StatusType.Available)
				{
					return _loadedAsset != null;
				}
				return false;
			}
		}

		public bool IsDisposed => _status == StatusType.Disposed;

		public bool IsReferenced => _referenceCount > 0;

		public bool SkipCacheOnUnload { get; set; }

		public bool ShouldBeDiscarded
		{
			get
			{
				if (_status == StatusType.Available)
				{
					return _loadedAsset == null;
				}
				return false;
			}
		}

		public event Action<ResourceEntity> OnUnused;

		internal ResourceEntity(int inId, Type assetType)
		{
			_assetType = assetType;
			Id = inId;
			_status = StatusType.Loading;
			_referenceCount = 0;
		}

		public ResourceEntity(int inId, string inFilePath, Type inType)
			: this(inId, inType)
		{
			_FilePath = inFilePath;
		}

		public async UniTask LoadAsync<T>(CancellationToken token = default(CancellationToken)) where T : UnityEngine.Object
		{
			if (IsAvailable)
			{
				return;
			}
			if (!IsDisposed)
			{
				if (!((UniTask?)_loadTask).HasValue)
				{
					_loadTask = InternalLoadAsync<T>();
				}
				try
				{
					await _loadTask.Value.AttachExternalCancellation(token);
					return;
				}
				catch (Exception ex)
				{
					bool flag = ex is OperationCanceledException;
					if (flag)
					{
					}
					if (flag)
					{
						throw;
					}
					_loadTask = null;
					_status = StatusType.LoadingFailed;
					throw;
				}
			}
			throw new ObjectDisposedException("ResourceEntity with filePath " + _FilePath + " is already disposed.");
		}

		public override void Dispose()
		{
			if (_status == StatusType.Disposed)
			{
				return;
			}
			_status = StatusType.Disposed;
			if (_operationHandle.IsValid())
			{
				Addressables.Release(_operationHandle);
			}
			CancellationTokenSource cts = _cts;
			if (cts != null)
			{
				cts.Cancel();
				CancellationTokenSource cts2 = _cts;
				if (cts2 == null)
				{
					_cts = null;
					return;
				}
				cts2.Dispose();
				_cts = null;
			}
			else
			{
				_cts = null;
			}
		}

		public ResourceHandle CreateOperationHandle(Transform parent = null, GameObject unloadBindTarget = null, bool autoUnloadWhenDestroy = true)
		{
			UnityEngine.Object obj = _loadedAsset;
			GameObject gameObject;
			ResourceHandle resourceHandle;
			if (obj is null)
			{
				obj = null;
			}
			else if (obj is GameObject)
			{
				GameObject prefab = obj as GameObject;
				if (_assetType == typeof(GameObject))
				{
					gameObject = SafeInstantiate(prefab, parent);
					resourceHandle = new ResourceHandle(this, gameObject);
					goto IL_0104;
				}
				obj = _loadedAsset;
			}
			resourceHandle = new ResourceHandle(this, obj);
			if (unloadBindTarget != null)
			{
				gameObject = unloadBindTarget;
			}
			else
			{
				return resourceHandle;
			}
			IL_0104:
			if (!autoUnloadWhenDestroy)
			{
				return resourceHandle;
			}
			AttachAutoUnload(gameObject, resourceHandle);
			return resourceHandle;
		}

		public ResourceHandle<T> CreateOperationHandle<T>(Transform parent = null, GameObject unloadBindTarget = null, bool autoUnloadWhenDestroy = true) where T : notnull, UnityEngine.Object
		{
			UnityEngine.Object obj = _loadedAsset;
			GameObject gameObject;
			ResourceHandle<T> resourceHandle;
			if (obj is null)
			{
				obj = null;
			}
			else if (obj is GameObject)
			{
				GameObject prefab = obj as GameObject;
				if (_assetType == typeof(GameObject))
				{
					gameObject = SafeInstantiate(prefab, parent);
					resourceHandle = new ResourceHandle<T>(this, gameObject);
					goto IL_0104;
				}
				obj = _loadedAsset;
			}
			resourceHandle = new ResourceHandle<T>(this, obj);
			if (unloadBindTarget != null)
			{
				gameObject = unloadBindTarget;
			}
			else
			{
				return resourceHandle;
			}
			IL_0104:
			if (!autoUnloadWhenDestroy)
			{
				return resourceHandle;
			}
			AttachAutoUnload(gameObject, resourceHandle);
			return resourceHandle;
		}

		public void IncrementReference(string? borrowerClassName = null)
		{
			if (_status != StatusType.Disposed)
			{
				_referenceCount++;
			}
		}

		public void DecrementReference(string? borrowerClassName = null)
		{
			if (_status != StatusType.Disposed)
			{
				int referenceCount = _referenceCount;
				_referenceCount = referenceCount + -1;
				if (referenceCount + -1 <= 0)
				{
					this.OnUnused?.Invoke(this);
				}
			}
		}

		public void SetAvailable(object result)
		{
			if (result != null)
			{
				if (!(result is SceneInstance))
				{
					_loadedAsset = result as UnityEngine.Object;
					if (result is UnityEngine.Object)
					{
						UnityEngine.Object obj = result as UnityEngine.Object;
					}
				}
				else
				{
					_sceneInstance = (SceneInstance)result;
				}
			}
			else
			{
				_loadedAsset = null;
			}
			_status = StatusType.Available;
		}

		[AsyncStateMachine(typeof(_003CInternalLoadAsync_003Ed__58<>))]
		private UniTask InternalLoadAsync<T>() where T : UnityEngine.Object
		{
			_003CInternalLoadAsync_003Ed__58<T> obj = new _003CInternalLoadAsync_003Ed__58<T>
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		private GameObject SafeInstantiate(GameObject prefab, Transform parent)
		{
			return UnityEngine.Object.Instantiate(prefab, parent);
		}

		protected override string GetKey()
		{
			return _FilePath;
		}

		private void AttachAutoUnload(GameObject target, ResourceHandle handle)
		{
			ResourceAutoUnload resourceAutoUnload = target.GetComponent<ResourceAutoUnload>();
			if (resourceAutoUnload == null)
			{
				resourceAutoUnload = target.AddComponent<ResourceAutoUnload>();
			}
			resourceAutoUnload.Register(handle);
		}
	}
}

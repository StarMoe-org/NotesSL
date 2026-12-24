using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.ResourceManagement;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace CriWare.Assets
{
	[DisplayName("Cri Resource Provider")]
	public class CriResourceProvider : ResourceProviderBase
	{
		[CompilerGenerated]
		internal sealed class _003C_003Ec__DisplayClass3_0
		{
			public AssetBundleRequestOptions data;

			public UnityWebRequest request;

			public ulong currentBytes;

			public float currentTime;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CProvideAsync_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public ProvideHandle providerInterface;

			internal _003C_003Ec__DisplayClass3_0 _003C_003E8__1;

			internal (string remote, string local) _003Cpathset_003E5__2;

			internal string _003CtmpPath_003E5__3;

			internal AnonymousUpdateReciever _003CupdateReciever_003E5__4;

			internal TaskAwaiter<UnityWebRequestAsyncOperation> _003C_003Eu__1;

			internal TaskAwaiter<bool> _003C_003Eu__2;

			internal TaskAwaiter _003C_003Eu__3;

			internal uint _003Cbind_003E5__5;

			public void MoveNext()
			{
				uint bindId = default;
				try
				{
					int num = _003C_003E1__state;
					TaskAwaiter awaiter;
					bool flag;
					Task<bool> task;
					if ((uint)(num + -1) >= 2u)
					{
						TaskAwaiter<UnityWebRequestAsyncOperation> awaiter2;
						if (num != 0)
						{
							if (num == 3)
							{
								awaiter = _003C_003Eu__3;
								_003C_003Eu__3 = default;
								_003C_003E1__state = -1;
								goto IL_10d0;
							}
							_003C_003E8__1 = new _003C_003Ec__DisplayClass3_0();
							IResourceLocation location = providerInterface.Location;
							_003Cpathset_003E5__2 = CriAddressables.ResourceLocation2Path(location);
							_003C_003Ec__DisplayClass3_0 obj = _003C_003E8__1;
							object data = location.Data;
							if (data != null)
							{
								obj.data = data as AssetBundleRequestOptions;
								if (data is AssetBundleRequestOptions)
								{
									AssetBundleRequestOptions assetBundleRequestOptions = data as AssetBundleRequestOptions;
								}
							}
							else
							{
								obj.data = null;
							}
							if (File.Exists(_003Cpathset_003E5__2.local) || !(_003Cpathset_003E5__2.remote != _003Cpathset_003E5__2.local))
							{
								goto IL_0ecf;
							}
							string item = _003Cpathset_003E5__2.local;
							RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
							string directoryName = Path.GetDirectoryName(item);
							if (Directory.Exists(directoryName))
							{
								Directory.Delete(directoryName, recursive: true);
							}
							string item2 = _003Cpathset_003E5__2.remote;
							RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
							string text = Path.GetFileName(item2).Split('?')[0];
							_003C_003E8__1.request = new UnityWebRequest(_003Cpathset_003E5__2.remote.Replace(text, Uri.EscapeDataString(text)), "GET");
							_003CtmpPath_003E5__3 = Path.Combine(directoryName, Guid.NewGuid().ToString().Replace("-", ""));
							DownloadHandlerFile downloadHandler = new DownloadHandlerFile(_003CtmpPath_003E5__3)
							{
								removeFileOnAbort = true
							};
							_003C_003E8__1.request.downloadHandler = downloadHandler;
							((ProvideHandle)providerInterface).ResourceManager.WebRequestOverride?.Invoke(_003C_003E8__1.request);
							CriWare.Assets.CriResourceProvider._003C_003Ec__DisplayClass3_0 _003C_003E8__1Capture = _003C_003E8__1;
							Func<float> progressCallback = () => _003C_003E8__1Capture.request.downloadProgress;
							providerInterface.SetProgressCallback(progressCallback);
							CriWare.Assets.CriResourceProvider._003C_003Ec__DisplayClass3_0 _003C_003E8__1Capture2 = _003C_003E8__1;
							Func<DownloadStatus> downloadProgressCallbacks = () =>
							{
								bool isDone = _003C_003E8__1Capture2.request.isDone;
								ulong downloadedBytes = _003C_003E8__1Capture2.request.downloadedBytes;
								long bundleSize = _003C_003E8__1Capture2.data.BundleSize;
								return new DownloadStatus
								{
									TotalBytes = bundleSize,
									DownloadedBytes = (long)downloadedBytes,
									IsDone = isDone
								};
							};
							providerInterface.SetDownloadProgressCallbacks(downloadProgressCallbacks);
							awaiter2 = WebRequestQueue.QueueRequest(_003C_003E8__1.request).ToTask().GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								_003C_003E1__state = 0;
								_003C_003Eu__1 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							flag = (uint)num >> 31 != 0;
						}
						else
						{
							awaiter2 = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							_003C_003E1__state = -1;
							num = -1;
							flag = true;
						}
						task = awaiter2.GetResult().ToTask();
						_003C_003Ec__DisplayClass3_0 CS_0024_003C_003E8__locals12 = _003C_003E8__1;
						AssetBundleRequestOptions assetBundleRequestOptions2 = CS_0024_003C_003E8__locals12.data;
						CS_0024_003C_003E8__locals12.currentTime = 0f;
						CS_0024_003C_003E8__locals12.currentBytes = 0uL;
						_003CupdateReciever_003E5__4 = ((assetBundleRequestOptions2.Timeout <= 0) ? null : new AnonymousUpdateReciever((float deltaTime) =>
						{
							if (CS_0024_003C_003E8__locals12.request.downloadedBytes != CS_0024_003C_003E8__locals12.currentBytes)
							{
								CS_0024_003C_003E8__locals12.currentTime = 0f;
							}
							ulong downloadedBytes = CS_0024_003C_003E8__locals12.request.downloadedBytes;
							float num3 = CS_0024_003C_003E8__locals12.currentTime;
							AssetBundleRequestOptions assetBundleRequestOptions5 = CS_0024_003C_003E8__locals12.data;
							CS_0024_003C_003E8__locals12.currentBytes = downloadedBytes;
							CS_0024_003C_003E8__locals12.currentTime = num3 + deltaTime;
							if (num3 + deltaTime > (float)assetBundleRequestOptions5.Timeout)
							{
								CS_0024_003C_003E8__locals12.request.Abort();
							}
						}));
					}
					else
					{
						flag = (uint)num >> 31 != 0;
						task = null;
					}
					try
					{
						TaskAwaiter awaiter3;
						TaskAwaiter<bool> awaiter4;
						if (num != 1)
						{
							if (num == 2)
							{
								awaiter3 = _003C_003Eu__3;
								_003C_003Eu__3 = default;
								_003C_003E1__state = -1;
								flag = true;
								awaiter3.GetResult();
								goto end_IL_088b;
							}
							awaiter4 = task.GetAwaiter();
							if (!awaiter4.IsCompleted)
							{
								_003C_003E1__state = 1;
								_003C_003Eu__2 = awaiter4;
								flag = false;
								flag = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
								flag = false;
								return;
							}
						}
						else
						{
							awaiter4 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							_003C_003E1__state = -1;
							flag = true;
						}
						bool result = awaiter4.GetResult();
						if (_003C_003E8__1.request.result != UnityWebRequest.Result.ConnectionError && _003C_003E8__1.request.result != UnityWebRequest.Result.DataProcessingError && _003C_003E8__1.request.result != UnityWebRequest.Result.ProtocolError)
						{
							File.Move(_003CtmpPath_003E5__3, _003Cpathset_003E5__2.local);
							string item3 = _003Cpathset_003E5__2.local;
							RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
							string path = Path.Combine(Path.GetDirectoryName(item3), "__info");
							if (!File.Exists(path))
							{
								string item4 = _003Cpathset_003E5__2.local;
								RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
								awaiter3 = File.WriteAllTextAsync(path, "-1\n0\n1\n" + Path.GetFileName(item4) + "\n").GetAwaiter();
								if (awaiter3.IsCompleted)
								{
									awaiter3.GetResult();
									goto end_IL_088b;
								}
								_003C_003E1__state = 2;
								_003C_003Eu__3 = awaiter3;
								flag = false;
								flag = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
								flag = false;
								return;
							}
						}
						else
						{
							if (File.Exists(_003CtmpPath_003E5__3))
							{
								File.Delete(_003CtmpPath_003E5__3);
							}
							string url = _003C_003E8__1.request.url;
							_003C_003Ec__DisplayClass3_0 obj2 = _003C_003E8__1;
							int timeout = obj2.data.Timeout;
							Exception exception = new Exception(string.Format("CriResourceProvider unable to load from url {0}, result='{1}'.", url, (!(obj2.currentTime > (float)timeout)) ? obj2.request.error : "Request timeout"));
							providerInterface.Complete<CriDummyAssetBundleResource>(null, status: false, exception);
							goto end_IL_0006;
						}
						end_IL_088b:;
					}
					finally
					{
						if (flag)
						{
							((IDisposable)_003CupdateReciever_003E5__4)?.Dispose();
						}
					}
					_003CtmpPath_003E5__3 = null;
					_003CupdateReciever_003E5__4 = null;
					goto IL_0ecf;
					IL_1000:
					if (CriFsBinder.GetStatus(bindId) == CriFsBinder.Status.Analyze)
					{
						awaiter = Task.Delay(10).GetAwaiter();
						if (awaiter.IsCompleted)
						{
							goto IL_10d0;
						}
						_003C_003E1__state = 3;
						_003C_003Eu__3 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					uint bindId2 = _003Cbind_003E5__5;
					bool contentsFileInfoByIndex = CriFsBinder.GetContentsFileInfoByIndex(bindId2, 0, CriFsBinder.GetNumContentsFiles(bindId2), out var info);
					if (info.Length >= 1)
					{
						long num2 = 0L;
						while (true)
						{
							string fileName = info[(nint)num2].fileName;
							uint readSize = info[(nint)num2].readSize;
							CriAddressables.AddCpkFile(fileName);
							CriAddressables.AddCachePath(fileName, fileName, readSize);
							if (num2 + 1L >= info.Length)
							{
								break;
							}
							num2++;
						}
					}
					CriDummyAssetBundleResource result2 = new CriDummyAssetBundleResource(_003Cbind_003E5__5);
					providerInterface.Complete(result2, status: true, null);
					_003C_003E8__1 = null;
					_003Cpathset_003E5__2 = default;
					goto IL_1480;
					IL_0ecf:
					AssetBundleRequestOptions assetBundleRequestOptions3 = _003C_003E8__1.data;
#if ENABLE_CACHING
					bool flag2 = Caching.MarkAsUsed(assetBundleRequestOptions3.BundleName, Hash128.Parse(assetBundleRequestOptions3.Hash));
#endif
					if (_003C_003E8__1.data.BundleName.StartsWith("cpk_"))
					{
						bindId = (_003Cbind_003E5__5 = CriAddressables.CpkBinder.BindCpk(null, _003Cpathset_003E5__2.local));
						goto IL_1000;
					}
					string item5 = _003Cpathset_003E5__2.local;
					RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
					CriAddressables.AddCachePath(Path.GetFileName(item5), _003Cpathset_003E5__2.local, _003C_003E8__1.data.BundleSize);
					AssetBundleRequestOptions assetBundleRequestOptions4 = _003C_003E8__1.data;
					CriAddressables.AddCachePath(assetBundleRequestOptions4.BundleName, _003Cpathset_003E5__2.local, assetBundleRequestOptions4.BundleSize);
					CriDummyAssetBundleResource result3 = new CriDummyAssetBundleResource(0u);
					providerInterface.Complete(result3, status: true, null);
					_003C_003E8__1 = null;
					_003Cpathset_003E5__2 = default;
					goto IL_1480;
					IL_10d0:
					awaiter.GetResult();
					bindId = _003Cbind_003E5__5;
					goto IL_1000;
					end_IL_0006:;
				}
				catch (Exception exception2)
				{
					try
					{
						providerInterface.Complete<CriDummyAssetBundleResource>(null, status: false, exception2);
					}
					catch (Exception exception3)
					{
						_003C_003E1__state = -2;
						_003C_003Et__builder.SetException(exception3);
						return;
					}
				}
				IL_1480:
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult();
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		public override string ProviderId => GetType().FullName;

		public override void Provide(ProvideHandle providerInterface)
		{
			Task task = ProvideAsync(providerInterface);
		}

		[AsyncStateMachine(typeof(_003CProvideAsync_003Ed__3))]
		private Task ProvideAsync(ProvideHandle providerInterface)
		{
			_003CProvideAsync_003Ed__3 stateMachine = default;
			stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.providerInterface = providerInterface;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		public override Type GetDefaultType(IResourceLocation location)
		{
			return typeof(IAssetBundleResource);
		}

		public override void Release(IResourceLocation location, object asset)
		{
			if (asset != null && asset is CriDummyAssetBundleResource)
			{
				(asset as CriDummyAssetBundleResource).Release();
			}
		}
	}
}

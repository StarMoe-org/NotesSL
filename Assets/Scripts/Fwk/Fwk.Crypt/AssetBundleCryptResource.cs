using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Fwk.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;
using UnityEngine.Profiling;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace Fwk.Crypt
{
	public sealed class AssetBundleCryptResource : IAssetBundleResource
	{
		private enum LoadSource
		{
			Bundled,
			Cache,
			Downloaded
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CDownloadOnceAsync_003Ed__39 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public string finalCachePath;

			public AssetBundleCryptResource _003C_003E4__this;

			public string url;

			public CancellationToken token;

			internal string _003CtempPath_003E5__2;

			internal UniTask<UnityWebRequest>.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				UniTask<UnityWebRequest>.Awaiter awaiter2 = default;
				long num4 = default;
				bool flag = default;
				try
				{
					int num = _003C_003E1__state;
					AssetBundleCryptResource assetBundleCryptResource = _003C_003E4__this;
					long result = 0L;
					string uri = default;
					int num2;
					long num3;
					if (num != 0)
					{
						_003CtempPath_003E5__2 = finalCachePath + ".partial";
						DeleteIfExists(_003CtempPath_003E5__2);
						result = -1L;
						if (num != 0)
						{
							uri = url;
							num2 = 0;
							goto IL_00e9;
						}
						num3 = -1L;
					}
					else
					{
						num3 = 0L;
					}
					UniTask<UnityWebRequest>.Awaiter awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					_003C_003E1__state = -1;
					awaiter2 = awaiter;
					flag = true;
					num4 = num3;
					num2 = 1;
					IL_00e9:
					bool flag2 = default;
					long num5;
					ulong num6;
					try
					{
						bool flag4;
						try
						{
							switch (num2)
							{
							default:
							{
								flag2 = (uint)num >> 31 != 0;
								num5 = -1L;
								num6 = 0uL;
								UnityWebRequest webRequest = UnityWebRequest.Get(uri);
								flag2 = (uint)num >> 31 != 0;
								num5 = -1L;
								num6 = 0uL;
								assetBundleCryptResource._webRequest = webRequest;
								flag2 = (uint)num >> 31 != 0;
								num5 = -1L;
								num6 = 0uL;
								flag2 = (uint)num >> 31 != 0;
								num5 = -1L;
								num6 = 0uL;
								Action<UnityWebRequest> webRequestOverride = Addressables.WebRequestOverride;
								if (webRequestOverride != null)
								{
									flag2 = (uint)num >> 31 != 0;
									num5 = -1L;
									num6 = 0uL;
									UnityWebRequest webRequest2 = assetBundleCryptResource._webRequest;
									flag2 = (uint)num >> 31 != 0;
									num5 = -1L;
									num6 = 0uL;
									webRequestOverride(webRequest2);
								}
								flag2 = (uint)num >> 31 != 0;
								num5 = -1L;
								num6 = 0uL;
								UnityWebRequest webRequest3 = assetBundleCryptResource._webRequest;
								string path = _003CtempPath_003E5__2;
								flag2 = (uint)num >> 31 != 0;
								num5 = -1L;
								num6 = 0uL;
								DownloadHandlerFile downloadHandlerFile = new DownloadHandlerFile(path, append: false);
								flag2 = (uint)num >> 31 != 0;
								num5 = -1L;
								num6 = 0uL;
								flag2 = (uint)num >> 31 != 0;
								num5 = -1L;
								num6 = 0uL;
								flag2 = (uint)num >> 31 != 0;
								num5 = -1L;
								num6 = 0uL;
								downloadHandlerFile.removeFileOnAbort = true;
								flag2 = (uint)num >> 31 != 0;
								num5 = -1L;
								num6 = 0uL;
								flag2 = (uint)num >> 31 != 0;
								num5 = -1L;
								num6 = 0uL;
								webRequest3.downloadHandler = downloadHandlerFile;
								flag2 = (uint)num >> 31 != 0;
								num5 = -1L;
								num6 = 0uL;
								UnityWebRequest webRequest4 = assetBundleCryptResource._webRequest;
								flag2 = (uint)num >> 31 != 0;
								num5 = -1L;
								num6 = 0uL;
								flag2 = (uint)num >> 31 != 0;
								num5 = -1L;
								num6 = 0uL;
								UnityWebRequestAsyncOperation asyncOperation = webRequest4.SendWebRequest();
								CancellationToken cancellationToken = token;
								flag2 = (uint)num >> 31 != 0;
								num5 = -1L;
								num6 = 0uL;
								UniTask<UnityWebRequest> task = asyncOperation.ToUniTask(null, PlayerLoopTiming.Update, cancellationToken);
								flag2 = (uint)num >> 31 != 0;
								num5 = -1L;
								num6 = 0uL;
								UniTask<UnityWebRequest>.Awaiter awaiter3 = new UniTask<UnityWebRequest>.Awaiter(in task);
								flag2 = (uint)num >> 31 != 0;
								num5 = -1L;
								num6 = 0uL;
								if (awaiter3.IsCompleted)
								{
									UniTask<UnityWebRequest>.Awaiter awaiter4 = awaiter3;
									bool flag3 = (uint)num >> 31 != 0;
									num4 = -1L;
									flag = flag3;
									awaiter2 = awaiter4;
									break;
								}
								_003C_003E1__state = 0;
								_003C_003Eu__1 = awaiter3;
								flag2 = false;
								num5 = -1L;
								num6 = 0uL;
								flag2 = false;
								num5 = -1L;
								num6 = 0uL;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
								flag2 = false;
								num5 = -1L;
								num6 = 0uL;
								return;
							}
							case 1:
								break;
							}
							flag2 = flag;
							num5 = num4;
							num6 = 0uL;
							awaiter2.GetResult();
							flag2 = flag;
							num5 = num4;
							num6 = 0uL;
							UnityWebRequest webRequest5 = assetBundleCryptResource._webRequest;
							flag2 = flag;
							num5 = num4;
							num6 = 0uL;
							flag2 = flag;
							num5 = num4;
							num6 = 0uL;
							if (webRequest5.result != UnityWebRequest.Result.Success)
							{
								flag2 = flag;
								num5 = num4;
								num6 = 0uL;
								UnityWebRequest webRequest6 = assetBundleCryptResource._webRequest;
								flag2 = flag;
								num5 = num4;
								num6 = 0uL;
								flag2 = flag;
								num5 = num4;
								num6 = 0uL;
								string error = webRequest6.error;
								flag2 = flag;
								num5 = num4;
								num6 = 0uL;
								UnityWebRequest webRequest7 = assetBundleCryptResource._webRequest;
								flag2 = flag;
								num5 = num4;
								num6 = 0uL;
								flag2 = flag;
								num5 = num4;
								num6 = 0uL;
								string arg = webRequest7.url;
								flag2 = flag;
								num5 = num4;
								num6 = 0uL;
								UnityWebRequest webRequest8 = assetBundleCryptResource._webRequest;
								flag2 = flag;
								num5 = num4;
								num6 = 0uL;
								flag2 = flag;
								num5 = num4;
								num6 = 0uL;
								UnityWebRequest.Result result2 = webRequest8.result;
								flag2 = flag;
								num5 = num4;
								num6 = 0uL;
								object arg2 = result2;
								flag2 = flag;
								num5 = num4;
								num6 = 0uL;
								flag2 = flag;
								num5 = num4;
								num6 = 0uL;
								flag2 = flag;
								num5 = num4;
								num6 = 0uL;
								string message = $"UnityWebRequest failed: {error} (url={arg}, result={arg2})";
								flag2 = flag;
								num5 = num4;
								num6 = 0uL;
								flag2 = flag;
								num5 = num4;
								num6 = 0uL;
								Exception ex = new Exception(message);
								flag2 = flag;
								num5 = num4;
								num6 = 0uL;
								flag2 = flag;
								num5 = num4;
								num6 = 0uL;
								flag2 = flag;
								num5 = num4;
								num6 = 0uL;
								throw ex;
							}
							flag2 = flag;
							num5 = num4;
							num6 = 0uL;
							UnityWebRequest webRequest9 = assetBundleCryptResource._webRequest;
							flag2 = flag;
							num5 = num4;
							num6 = 0uL;
							flag2 = flag;
							num5 = num4;
							num6 = 0uL;
							num6 = webRequest9.downloadedBytes;
							flag2 = flag;
							num5 = num4;
							UnityWebRequest webRequest10 = assetBundleCryptResource._webRequest;
							flag2 = flag;
							num5 = num4;
							flag2 = flag;
							num5 = num4;
							num5 = webRequest10.responseCode;
							flag2 = flag;
							UnityWebRequest webRequest11 = assetBundleCryptResource._webRequest;
							flag2 = flag;
							flag2 = flag;
							string responseHeader = webRequest11.GetResponseHeader("Content-Length");
							flag2 = flag;
							flag4 = long.TryParse(responseHeader, out result);
						}
						catch (Exception ex2)
						{
							if (ex2 is object)
							{
								DeleteIfExists(_003CtempPath_003E5__2);
								throw;
							}
							throw ex2;
						}
						if (flag4)
						{
							flag2 = flag;
						}
						else
						{
							result = -1L;
							flag2 = flag;
						}
					}
					finally
					{
						if (flag2)
						{
							UnityWebRequest webRequest12 = assetBundleCryptResource._webRequest;
							if (webRequest12 == null)
							{
								assetBundleCryptResource._webRequest = null;
							}
							else
							{
								webRequest12.Dispose();
								assetBundleCryptResource._webRequest = null;
							}
						}
					}
					string text = LongPathUtility.ToExtendedPathIfNeeded(_003CtempPath_003E5__2);
					string text2 = LongPathUtility.ToExtendedPathIfNeeded(finalCachePath);
					if (!File.Exists(text))
					{
						throw new Exception("[AssetBundleCryptResource] SendWebRequest 报告成功但 .partial 未落盘: " + $"url={url} tempPath={_003CtempPath_003E5__2} responseCode={num5} " + $"downloadedBytes={(long)num6} contentLength={result}");
					}
					if (File.Exists(text2))
					{
						File.Replace(text, text2, null);
					}
					else
					{
						File.Move(text, text2);
					}
					string path2 = finalCachePath;
					RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
					AssetBundleCryptCacheIndex.Add(Path.GetFileName(path2));
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003CtempPath_003E5__2 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003CtempPath_003E5__2 = null;
				_003C_003Et__builder.SetResult();
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CDownloadWithRetryAsync_003Ed__38 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public CancellationToken token;

			public AssetBundleCryptResource _003C_003E4__this;

			public string url;

			public string finalCachePath;

			internal Exception _003ClastException_003E5__2;

			internal int _003Cattempt_003E5__3;

			internal UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				int num2 = default;
				int num4 = default;
				int num5 = default;
				try
				{
					int num = _003C_003E1__state;
					AssetBundleCryptResource assetBundleCryptResource = _003C_003E4__this;
					if (num == 0)
					{
						goto IL_00af;
					}
					UniTask.Awaiter awaiter;
					num2 = default;
					if (num == 1)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						num2 = -1;
						goto IL_084e;
					}
					_003ClastException_003E5__2 = null;
					int num3 = 1;
					num4 = num;
					goto IL_088c;
					IL_00f0:
					int num6 = default;
					UniTask.Awaiter awaiter3 = default;
					try
					{
						switch (num5)
						{
						default:
							num2 = num6;
							awaiter3.GetResult();
							break;
						case 1:
						{
							num2 = num4;
							string text = url;
							string text2 = finalCachePath;
							CancellationToken cancellationToken = token;
							num2 = num4;
							UniTask task = assetBundleCryptResource.DownloadOnceAsync(text, text2, cancellationToken);
							num2 = num4;
							num2 = num4;
							if (task.Status != UniTaskStatus.Pending)
							{
								UniTask.Awaiter awaiter2 = new UniTask.Awaiter(in task);
								num6 = num2;
								awaiter3 = awaiter2;
								goto default;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = new UniTask.Awaiter(in task);
							num2 = 0;
							UniTask.Awaiter awaiter4 = new UniTask.Awaiter(in task);
							num2 = 0;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
							return;
						}
						}
					}
					catch (Exception ex)
					{
						bool flag = ex is OperationCanceledException;
						if (!flag)
						{
						}
						if (!flag)
						{
							if (ex != null)
							{
								bool flag2 = ex is Exception;
								if (!flag2)
								{
									throw new InvalidCastException();
								}
								Exception ex2 = ex as Exception;
								if (!flag2)
								{
									throw new InvalidCastException();
								}
							}
							Exception ex3 = (_003ClastException_003E5__2 = ex as Exception);
							Debug.LogWarning($"[AssetBundleCryptResource] Download attempt {_003Cattempt_003E5__3}/{3} failed: {ex3.Message} (url={url})");
							int num7 = _003Cattempt_003E5__3;
							if (num7 == 3)
							{
								goto IL_08ee;
							}
							UniTask task2 = UniTask.Delay(TimeSpan.FromSeconds(Math.Pow(2.0, num7 + -1)), ignoreTimeScale: false, PlayerLoopTiming.Update, token);
							if (task2.Status != UniTaskStatus.Pending)
							{
								awaiter = new UniTask.Awaiter(in task2);
								goto IL_084e;
							}
							_003C_003E1__state = 1;
							_003C_003Eu__1 = new UniTask.Awaiter(in task2);
							UniTask.Awaiter awaiter5 = new UniTask.Awaiter(in task2);
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter5, ref this);
							return;
						}
						throw;
					}
					goto end_IL_0006;
					IL_08ee:
					Exception ex4 = _003ClastException_003E5__2;
					if (ex4 == null)
					{
						ex4 = new Exception($"Download failed after {3} attempts: {url}");
					}
					throw ex4;
					IL_00af:
					UniTask.Awaiter awaiter6 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					_003C_003E1__state = -1;
					awaiter3 = awaiter6;
					num6 = -1;
					num5 = 0;
					goto IL_00f0;
					IL_084e:
					awaiter.GetResult();
					num3 = _003Cattempt_003E5__3 + 1;
					num4 = num2;
					IL_088c:
					_003Cattempt_003E5__3 = num3;
					if (num3 >= 4)
					{
						goto IL_08ee;
					}
					token.ThrowIfCancellationRequested();
					if (num4 != 0)
					{
						num5 = 1;
						goto IL_00f0;
					}
					goto IL_00af;
					end_IL_0006:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003ClastException_003E5__2 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003ClastException_003E5__2 = null;
				_003C_003Et__builder.SetResult();
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private static readonly int MaxCacheFileNameBytes = 239 - Encoding.UTF8.GetByteCount(".partial");

		private static readonly HashSet<string> TouchedCachePaths = new HashSet<string>(StringComparer.Ordinal);

		private AssetBundle? _assetBundle;

		private FileStream? _fileStream;

		private AssetBundleCryptStream? _decryptStream;

		private AssetBundleCreateRequest? _loadRequest;

		private UnityWebRequest? _webRequest;

		private ProvideHandle _provideHandle;

		private CancellationTokenSource? _cts;

		private string? _remoteCachePath;

		private string? _loadPath;

		private LoadSource _loadSource;

		private bool _completed;

		private bool _unloadRequested;

		private AssetBundleRequestOptions? _options;

		private long _bytesToDownload;

		private long _downloadedBytes;

		private bool _downloadOnly;

		private bool _unloaded;

		private Action? _onUnloaded;

		private Action<bool>? _onLoadFinished;

		public static Action<string>? OnCacheDirectoryCreated;

		private static string? s_encryptedCacheDir;

		public AssetBundle? GetAssetBundle()
		{
			return _assetBundle;
		}

		public void Start(ProvideHandle provideHandle, bool downloadOnly)
		{
			_provideHandle = provideHandle;
			_cts = new CancellationTokenSource();
			_downloadOnly = downloadOnly;
			ProvideHandle provideHandle2 = provideHandle;
			IResourceLocation location = provideHandle2.Location;
			object data = location.Data;
			if (data != null)
			{
				_options = data as AssetBundleRequestOptions;
				if (data is AssetBundleRequestOptions)
				{
					AssetBundleRequestOptions assetBundleRequestOptions = data as AssetBundleRequestOptions;
				}
			}
			else
			{
				_options = null;
			}
			provideHandle2.SetProgressCallback(PercentComplete);
			provideHandle2.SetDownloadProgressCallbacks(GetDownloadStatus);
			_bytesToDownload = ComputeBytesToDownload();
			string text = provideHandle2.ResourceManager.TransformInternalId(location);
			if (IsRemotePath(text))
			{
				StartRemoteLoadAsync(text, location, _cts.Token).Forget();
			}
			else if (downloadOnly)
			{
				CompleteDownloadOnly();
			}
			else
			{
				StartLocalLoad(text, location);
			}
		}

		private void StartLocalLoad(string path, IResourceLocation location)
		{
			SystemException ex;
			if (IsInsideApk(path))
			{
				CancellationTokenSource cts = _cts;
				if (cts != null)
				{
					StartApkLoadAsync(path, location, cts.Token).Forget();
					return;
				}
				ex = new InvalidOperationException("CancellationTokenSource is not initialized.");
			}
			else
			{
				if (File.Exists(LongPathUtility.ToExtendedPathIfNeeded(path)))
				{
					OpenAndLoad(path, location, LoadSource.Bundled);
					return;
				}
				ex = new FileNotFoundException("Encrypted bundle not found: " + path);
			}
			FailWith(ex);
		}

		private async UniTaskVoid StartApkLoadAsync(string path, IResourceLocation location, CancellationToken token)
		{
			try
			{
				bool flag = path.StartsWith("jar:");
				string text = path;
				if (!flag)
				{
					text = "file://" + text;
				}
				_webRequest = UnityWebRequest.Get(text);
				await _webRequest.SendWebRequest().ToUniTask(null, PlayerLoopTiming.Update, token);
				if (_webRequest.result == UnityWebRequest.Result.Success)
				{
					byte[] data = _webRequest.downloadHandler.data;
					_webRequest.Dispose();
					_webRequest = null;
					string internalId = location.InternalId;
					RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
					byte[] nonceFor = AssetBundleCryptKey.GetNonceFor(Path.GetFileName(internalId));
					_loadSource = LoadSource.Bundled;
					_decryptStream = new AssetBundleCryptStream(new MemoryStream(data, writable: false), AssetBundleCryptKey.Key, nonceFor, AssetBundleCryptKey.EncryptedHeaderSize);
					_loadRequest = AssetBundle.LoadFromStreamAsync(crc: ResolveCrc(location), stream: _decryptStream);
					_loadRequest.completed += OnLoadCompleted;
					return;
				}
				string[] array = new string[5] { "APK bundle read failed: ", null, null, null, null };
				string error = _webRequest.error;
				if ((uint)array.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[1] = error;
				array[2] = " (path=";
				if ((uint)array.Length >> 2 << 2 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[3] = path;
				array[4] = ")";
				FailWith(new Exception(string.Concat(array)));
			}
			catch (Exception ex)
			{
				bool flag2 = ex is OperationCanceledException;
				if (!flag2)
				{
				}
				if (!flag2)
				{
					FailWith(ex);
				}
			}
		}

		private static bool IsInsideApk(string path)
		{
			if ((uint)path.IndexOf(".apk!/", StringComparison.OrdinalIgnoreCase) >> 31 << 31 == 0)
			{
				return true;
			}
			return (uint)path.IndexOf(".aab!/", StringComparison.OrdinalIgnoreCase) >> 31 == 0;
		}

		private async UniTaskVoid StartRemoteLoadAsync(string url, IResourceLocation location, CancellationToken token)
		{
			try
			{
				string cachePath = (_remoteCachePath = GetCachePathFor(location));
				if (File.Exists(LongPathUtility.ToExtendedPathIfNeeded(cachePath)))
				{
					if (!token.IsCancellationRequested)
					{
						bool downloadOnly = _downloadOnly;
						string text = cachePath;
						if (downloadOnly)
						{
							TouchCacheFile(text);
							CompleteDownloadOnly();
						}
						else
						{
							OpenAndLoad(text, location, LoadSource.Cache);
							TouchCacheFile(cachePath);
						}
					}
					return;
				}
				EnsureCacheDirectory(cachePath);
				await DownloadWithRetryAsync(url, cachePath, token);
				if (!token.IsCancellationRequested)
				{
					if (_downloadOnly)
					{
						CompleteDownloadOnly();
					}
					else
					{
						OpenAndLoad(cachePath, location, LoadSource.Downloaded);
					}
				}
			}
			catch (Exception ex)
			{
				bool flag = ex is OperationCanceledException;
				if (!flag)
				{
				}
				if (!flag)
				{
					FailWith(ex);
				}
			}
		}

		[AsyncStateMachine(typeof(_003CDownloadWithRetryAsync_003Ed__38))]
		private UniTask DownloadWithRetryAsync(string url, string finalCachePath, CancellationToken token)
		{
			_003CDownloadWithRetryAsync_003Ed__38 obj = new _003CDownloadWithRetryAsync_003Ed__38
			{
				_003C_003E1__state = -1,
				token = token,
				_003C_003E4__this = this,
				url = url,
				finalCachePath = finalCachePath
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		[AsyncStateMachine(typeof(_003CDownloadOnceAsync_003Ed__39))]
		private UniTask DownloadOnceAsync(string url, string finalCachePath, CancellationToken token)
		{
			_003CDownloadOnceAsync_003Ed__39 obj = new _003CDownloadOnceAsync_003Ed__39
			{
				_003C_003E1__state = -1,
				finalCachePath = finalCachePath,
				_003C_003E4__this = this,
				url = url,
				token = token
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		private void OpenAndLoad(string path, IResourceLocation location, LoadSource source)
		{
			_loadPath = path;
			_loadSource = source;
			try
			{
				_fileStream = File.OpenRead(LongPathUtility.ToExtendedPathIfNeeded(path));
				string internalId = location.InternalId;
				RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
				_decryptStream = new AssetBundleCryptStream(nonce: AssetBundleCryptKey.GetNonceFor(Path.GetFileName(internalId)), baseStream: _fileStream, key: AssetBundleCryptKey.Key, encryptedBoundary: AssetBundleCryptKey.EncryptedHeaderSize, leaveOpen: true);
				_loadRequest = AssetBundle.LoadFromStreamAsync(crc: ResolveCrc(location), stream: _decryptStream);
				_loadRequest.completed += OnLoadCompleted;
			}
			catch (Exception ex)
			{
				CleanupStreams();
				FailWith(ex);
			}
		}

		private void OnLoadCompleted(AsyncOperation op)
		{
			AssetBundle assetBundle = _loadRequest?.assetBundle;
			if (_unloadRequested)
			{
				if (assetBundle != null)
				{
					assetBundle.UnloadAsync(unloadAllLoadedObjects: true).completed += (AsyncOperation _) =>
					{
						CleanupStreams();
						DisposeCts();
						NotifyUnloaded();
					};
				}
				else
				{
					CleanupStreams();
					DisposeCts();
					NotifyUnloaded();
				}
			}
			else if (!_completed)
			{
				_assetBundle = assetBundle;
				_completed = true;
				bool flag = assetBundle != null;
				Exception exception;
				if (flag)
				{
					DisposeCts();
					exception = null;
				}
				else
				{
					LogLoadFailure();
					CleanupStreams();
					RemoveInvalidRemoteCache();
					DisposeCts();
					exception = new Exception("AssetBundle.LoadFromStreamAsync returned null.");
				}
				_provideHandle.Complete(this, flag, exception);
				Action<bool> onLoadFinished = _onLoadFinished;
				_onLoadFinished = null;
				onLoadFinished?.Invoke(flag);
			}
		}

		private void LogLoadFailure()
		{
			try
			{
				long num = _decryptStream?.Length ?? (-1L);
				string loadPath = _loadPath;
				if (loadPath != null)
				{
					FileInfo fileInfo = new FileInfo(LongPathUtility.ToExtendedPathIfNeeded(loadPath));
					num = ((!fileInfo.Exists) ? (-1L) : fileInfo.Length);
				}
				string text = _options?.BundleName;
				IEnumerator<AssetBundle> enumerator = AssetBundle.GetAllLoadedAssetBundles().GetEnumerator();
				bool flag = false;
				int num2 = 0;
				int num3;
				try
				{
					while (true)
					{
						num3 = num2;
						num3 = num2;
						if (!enumerator.MoveNext())
						{
							break;
						}
						num3 = num2;
						num3 = num2;
						AssetBundle current = enumerator.Current;
						num3 = num2 + 1;
						if (string.IsNullOrEmpty(text))
						{
							num2++;
							continue;
						}
						num3 = num2 + 1;
						num3 = num2 + 1;
						string name = current.name;
						RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
						num3 = num2 + 1;
						string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(name);
						num3 = num2 + 1;
						bool num4 = fileNameWithoutExtension == text || flag;
						num2++;
						flag = num4;
					}
					num3 = num2;
				}
				finally
				{
					enumerator?.Dispose();
				}
				string[] array = new string[9] { "[AssetBundleCryptResource] bundle open failed.", null, null, null, null, null, null, null, null };
				string text2 = $" source:{_loadSource} fileSize:{num} catalogSize:{_options?.BundleSize ?? (-1L)}";
				if ((uint)array.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[1] = text2;
				array[2] = $" readPosition:{_decryptStream?.Position ?? (-1L)}";
				string text3 = $" sameNameLoaded:{flag} loadedBundles:{num3}";
				if ((uint)array.Length >> 2 << 2 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[3] = text3;
				array[4] = $" allocatedMB:{(long)((ulong)Profiler.GetTotalAllocatedMemoryLong() >> 20 << 20) >> 20}";
				array[5] = $" reservedMB:{(long)((ulong)Profiler.GetTotalReservedMemoryLong() >> 20 << 20) >> 20}";
				array[6] = $" systemMB:{SystemInfo.systemMemorySize}";
				if ((uint)array.Length >> 3 << 3 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[7] = " name:";
				string internalId = _provideHandle.Location.InternalId;
				RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
				array[8] = Path.GetFileName(internalId);
				Debug.LogError(string.Concat(array));
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[AssetBundleCryptResource] 失敗状況の取得に失敗: " + ex.Message);
			}
		}

		private void CompleteDownloadOnly()
		{
			if (!_completed)
			{
				_completed = true;
				DisposeCts();
				Action<bool> onLoadFinished = _onLoadFinished;
				_onLoadFinished = null;
				onLoadFinished?.Invoke(obj: true);
				_provideHandle.Complete<AssetBundleCryptResource>(null, status: true, null);
			}
		}

		private void CleanupStreams()
		{
			_decryptStream?.Dispose();
			_decryptStream = null;
			_fileStream?.Dispose();
			_fileStream = null;
			Action<bool> onLoadFinished = _onLoadFinished;
			_onLoadFinished = null;
			onLoadFinished?.Invoke(obj: false);
		}

		private void FailWith(Exception ex)
		{
			if (!_completed)
			{
				_completed = true;
				CleanupStreams();
				_webRequest?.Dispose();
				_webRequest = null;
				RemoveInvalidRemoteCache();
				DisposeCts();
				_provideHandle.Complete<AssetBundleCryptResource>(null, status: false, ex);
			}
		}

		private void RemoveInvalidRemoteCache()
		{
			string remoteCachePath = _remoteCachePath;
			if (string.IsNullOrEmpty(remoteCachePath))
			{
				return;
			}
			_remoteCachePath = null;
			string path = LongPathUtility.ToExtendedPathIfNeeded(remoteCachePath);
			if (!File.Exists(path))
			{
				return;
			}
			try
			{
				File.Delete(path);
				RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
				AssetBundleCryptCacheIndex.Remove(Path.GetFileName(remoteCachePath));
				Debug.LogWarning("[AssetBundleCryptResource] ロード失敗のためキャッシュを破棄: " + remoteCachePath);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[AssetBundleCryptResource] キャッシュ破棄に失敗: " + remoteCachePath + " (" + ex.Message + ")");
			}
		}

		public void Unload()
		{
			if (_unloaded)
			{
				return;
			}
			CancellationTokenSource cts = _cts;
			_completed = true;
			_unloadRequested = true;
			if (cts != null)
			{
				try
				{
					cts.Cancel();
				}
				catch (Exception ex)
				{
					if (!(ex is object))
					{
						throw ex;
					}
				}
			}
			UnityWebRequest webRequest = _webRequest;
			if (webRequest != null)
			{
				try
				{
					webRequest.Abort();
				}
				catch (Exception ex2)
				{
					if (!(ex2 is object))
					{
						throw ex2;
					}
				}
				_webRequest.Dispose();
				_webRequest = null;
			}
			if (_assetBundle != null)
			{
				AssetBundle assetBundle = _assetBundle;
				_assetBundle = null;
				assetBundle.UnloadAsync(unloadAllLoadedObjects: true).completed += (AsyncOperation _) =>
				{
					CleanupStreams();
					DisposeCts();
					NotifyUnloaded();
				};
				return;
			}
			AssetBundleCreateRequest loadRequest = _loadRequest;
			if (loadRequest != null)
			{
				if (loadRequest.isDone)
				{
					CleanupStreams();
					DisposeCts();
					NotifyUnloaded();
				}
			}
			else
			{
				CleanupStreams();
				DisposeCts();
				NotifyUnloaded();
			}
		}

		public void OnUnloaded(Action callback)
		{
			if (_unloaded)
			{
				callback();
				return;
			}
			Delegate obj = Delegate.Combine(_onUnloaded, callback);
			if (obj is not null)
			{
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
				_onUnloaded = obj as Action;
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_onUnloaded = null;
			}
		}

		public void OnLoadFinished(Action<bool> callback)
		{
			if (_completed)
			{
				callback(_assetBundle != null);
				return;
			}
			Delegate obj = Delegate.Combine(_onLoadFinished, callback);
			if (obj is not null)
			{
				if (!(obj is Action<bool> onLoadFinished))
				{
					throw new InvalidCastException();
				}
				_onLoadFinished = onLoadFinished;
				if (!(obj is Action<bool>))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_onLoadFinished = null;
			}
		}

		private void NotifyUnloaded()
		{
			if (!_unloaded)
			{
				Action onUnloaded = _onUnloaded;
				_unloaded = true;
				_onUnloaded = null;
				onUnloaded?.Invoke();
			}
		}

		private void DisposeCts()
		{
			CancellationTokenSource cts = _cts;
			if (cts != null)
			{
				cts.Dispose();
				_cts = null;
			}
		}

		private long ComputeBytesToDownload()
		{
			if (_options != null)
			{
				IResourceLocation location = _provideHandle.Location;
				if (!IsRemotePath(((ProvideHandle)_provideHandle).ResourceManager.TransformInternalId(location)))
				{
					return 0L;
				}
				if (File.Exists(LongPathUtility.ToExtendedPathIfNeeded(GetCachePathFor(location))))
				{
					return 0L;
				}
				return _options.BundleSize;
			}
			return 0L;
		}

		private float PercentComplete()
		{
			if (_completed)
			{
				return 1f;
			}
			long bytesToDownload = _bytesToDownload;
			if (bytesToDownload >= 1L)
			{
				long downloadedBytes = _downloadedBytes;
				return ((float)downloadedBytes / (float)bytesToDownload < 0f) ? 0f : ((!((float)downloadedBytes / (float)bytesToDownload > 1f)) ? ((float)downloadedBytes / (float)bytesToDownload) : 1f);
			}
			return 0f;
		}

		private DownloadStatus GetDownloadStatus()
		{
			long num;
			bool flag;
			long downloadedBytes;
			if (_options != null)
			{
				num = _bytesToDownload;
				flag = _completed;
				if (num >= 1L)
				{
					if (flag)
					{
						_downloadedBytes = num;
						downloadedBytes = _downloadedBytes;
					}
					else
					{
						UnityWebRequest webRequest = _webRequest;
						if (webRequest == null)
						{
							downloadedBytes = _downloadedBytes;
						}
						else if (!string.IsNullOrEmpty(webRequest.error))
						{
							downloadedBytes = _downloadedBytes;
						}
						else
						{
							_downloadedBytes = (long)_webRequest.downloadedBytes;
							downloadedBytes = _downloadedBytes;
						}
					}
				}
				else
				{
					downloadedBytes = _downloadedBytes;
				}
			}
			else
			{
				num = 0L;
				downloadedBytes = 0L;
				flag = false;
			}
			return new DownloadStatus
			{
				TotalBytes = num,
				DownloadedBytes = downloadedBytes,
				IsDone = flag
			};
		}

		private static uint ResolveCrc(IResourceLocation location)
		{
			object data = location.Data;
			if (data == null)
			{
				return 0u;
			}
			if (data is AssetBundleRequestOptions)
			{
				return (data as AssetBundleRequestOptions).Crc;
			}
			return 0u;
		}

		internal static bool IsRemotePath(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return false;
			}
			if (path.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return path.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
		}

		public static string GetEncryptedCacheDir()
		{
			string text = s_encryptedCacheDir;
			if (text == null)
			{
				text = (s_encryptedCacheDir = Path.Combine(Application.persistentDataPath, "EncryptedBundles"));
			}
			return text;
		}

		internal static string GetCachePathFor(IResourceLocation location)
		{
			object data = location.Data;
			string text = ((data == null) ? null : ((data is AssetBundleRequestOptions) ? (data as AssetBundleRequestOptions).Hash : null));
			string fileName = Path.GetFileName(location.InternalId);
			return Path.Combine(GetEncryptedCacheDir(), BuildCacheFileName((text != null) ? text : "no-hash", fileName));
		}

		public static string BuildCacheFileName(string hash, string bundleName)
		{
			string text = ComputeNameDigest(bundleName);
			int byteCount = Encoding.UTF8.GetByteCount(hash);
			int byteCount2 = Encoding.UTF8.GetByteCount(".bundle");
			int num = MaxCacheFileNameBytes - (byteCount + byteCount2) + -18;
			int num2 = ((num >= 100) ? 100 : num);
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(bundleName);
			string[] array = new string[6] { hash, null, null, null, null, null };
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = "_";
			array[2] = TruncateUtf8(fileNameWithoutExtension, num2 & ~((int)((uint)num2 >> 31 << 31) >> 31));
			if ((uint)array.Length >> 2 << 2 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[3] = "_";
			array[4] = text;
			array[5] = ".bundle";
			return string.Concat(array);
		}

		private static string ComputeNameDigest(string bundleName)
		{
			using SHA256 sHA = SHA256.Create();
			byte[] array = sHA.ComputeHash(Encoding.UTF8.GetBytes(bundleName));
			StringBuilder stringBuilder = new StringBuilder(16);
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				if ((uint)num >= (uint)array.Length)
				{
					throw new IndexOutOfRangeException();
				}
				StringBuilder stringBuilder2 = stringBuilder.Append(array[num2].ToString("x2"));
				if (num + 1L == 8L)
				{
					break;
				}
				num++;
				num2++;
			}
			return stringBuilder.ToString();
		}

		private static string TruncateUtf8(string value, int maxBytes)
		{
			if (Encoding.UTF8.GetByteCount(value) > maxBytes)
			{
				byte[] bytes = Encoding.UTF8.GetBytes(value);
				int count;
				if (maxBytes < 1)
				{
					count = maxBytes;
				}
				else
				{
					long num = (uint)maxBytes;
					count = maxBytes;
					while (true)
					{
						if ((byte)((uint)bytes[(nint)num] >> (6 & 7)) << 6 != 128)
						{
							return Encoding.UTF8.GetString(bytes, 0, count);
						}
						if (count < 2)
						{
							break;
						}
						num = (uint)(count + -1);
						count += -1;
					}
					count = 0;
				}
				return Encoding.UTF8.GetString(bytes, 0, count);
			}
			return value;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetTouchedCachePathsOnPlayStart()
		{
			TouchedCachePaths.Clear();
		}

		private static void TouchCacheFile(string cachePath)
		{
			if (!TouchedCachePaths.Add(cachePath))
			{
				return;
			}
			DateTime utcNow = DateTime.UtcNow;
			string path = cachePath;
			DateTime utcNow2 = utcNow;
			string ioPath = LongPathUtility.ToExtendedPathIfNeeded(path);
			UniTask.RunOnThreadPool(() =>
			{
				string path2 = ioPath;
				DateTime lastWriteTimeUtc = utcNow2;
				try
				{
					File.SetLastWriteTimeUtc(path2, lastWriteTimeUtc);
				}
				catch (Exception ex)
				{
					Debug.LogWarning("[AssetBundleCryptResource] 最終使用時刻の更新に失敗: " + cachePath + " (" + ex.Message + ")");
				}
			}).Forget();
		}

		internal static string GetCacheFileName(IResourceLocation location)
		{
			return Path.GetFileName(GetCachePathFor(location));
		}

		private static void EnsureCacheDirectory(string filePath)
		{
			string directoryName = Path.GetDirectoryName(filePath);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				DirectoryInfo directoryInfo = Directory.CreateDirectory(directoryName);
				OnCacheDirectoryCreated?.Invoke(directoryName);
			}
		}

		private static void DeleteIfExists(string path)
		{
			string path2 = LongPathUtility.ToExtendedPathIfNeeded(path);
			if (!File.Exists(path2))
			{
				return;
			}
			try
			{
				File.Delete(path2);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[AssetBundleCryptResource] Failed to delete " + path + ": " + ex.Message);
			}
		}
	}
}

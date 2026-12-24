using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using FTLiveSimulator;
using Fwk.Video;
using LiveLogger;
using UnityEngine;

namespace App.Live.Background
{
	public sealed class LiveBackgroundMonitor : MonoBehaviour, ILivePausable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CRestartAsync_003Ed__32 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public LiveBackgroundMonitor _003C_003E4__this;

			public CancellationToken ct;

			internal CancellationTokenSource _003CtimeoutCts_003E5__2;

			internal UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				int num4;
				Exception exception;
				try
				{
					int num = _003C_003E1__state;
					LiveBackgroundMonitor liveBackgroundMonitor = default;
					int num2;
					CancellationTokenSource cancellationTokenSource = default;
					if (num != 0)
					{
						liveBackgroundMonitor = _003C_003E4__this;
						liveBackgroundMonitor.StateInitialize();
						liveBackgroundMonitor._leftMonitor.SetActive(isActive: true);
						liveBackgroundMonitor._rightMonitor.SetActive(isActive: true);
						_003CtimeoutCts_003E5__2 = CancellationTokenSource.CreateLinkedTokenSource(ct);
						if (num == 0)
						{
							num2 = 0;
						}
						else
						{
							cancellationTokenSource = _003CtimeoutCts_003E5__2;
							num2 = 1;
						}
					}
					else
					{
						num2 = 0;
					}
					bool flag = default;
					Exception ex = default;
					bool flag3 = default;
					Exception ex2;
					try
					{
						int num3;
						UniTask.Awaiter awaiter2 = default;
						bool flag2 = default;
						switch (num2)
						{
						case 1:
						{
							flag = (uint)num >> 31 != 0;
							ex = null;
							TimeSpan delay = TimeSpan.FromSeconds(3.0);
							flag = (uint)num >> 31 != 0;
							ex = null;
							flag = (uint)num >> 31 != 0;
							ex = null;
							cancellationTokenSource.CancelAfter(delay);
							if (num == 0)
							{
								goto default;
							}
							num3 = 0;
							break;
						}
						default:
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
						try
						{
							switch (num3)
							{
							default:
							{
								flag3 = (uint)num >> 31 != 0;
								Func<bool> predicate = liveBackgroundMonitor._003CRestartAsync_003Eb__32_0;
								flag3 = (uint)num >> 31 != 0;
								CancellationTokenSource cancellationTokenSource2 = _003CtimeoutCts_003E5__2;
								flag3 = (uint)num >> 31 != 0;
								flag3 = (uint)num >> 31 != 0;
								CancellationToken token = cancellationTokenSource2.Token;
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
								goto IL_068c;
							}
							case 1:
								break;
							}
							flag3 = flag2;
							awaiter2.GetResult();
							flag3 = flag2;
							ex2 = null;
							num4 = 10;
							exception = null;
						}
						catch (Exception ex3)
						{
							flag = flag3;
							ex = null;
							bool flag4 = ex3 is OperationCanceledException;
							flag = flag3;
							ex = null;
							if (flag4)
							{
								flag = flag3;
								ex = ex3;
								flag = flag3;
								ex = ex3;
								if (!ct.IsCancellationRequested)
								{
									flag = flag3;
									ex = ex3;
									flag = flag3;
									ex = ex3;
									flag = flag3;
									ex = ex3;
									LiveLog.LogError("[LiveBackgroundMonitor] RestartAsync timed out while waiting for video to stop.", LiveCategory.Exeption, throwException: false);
								}
								goto IL_06bd;
							}
							flag = flag3;
							ex = null;
							throw ex3;
						}
					}
					catch (Exception ex4)
					{
						ex2 = ex4;
						flag3 = flag;
						num4 = 0;
						exception = ex;
					}
					goto IL_06d6;
					IL_068c:
					flag3 = false;
					ex2 = null;
					num4 = 6;
					exception = null;
					goto IL_06d6;
					IL_06bd:
					ex2 = null;
					num4 = 10;
					exception = null;
					IL_06d6:
					if (flag3)
					{
						((IDisposable)_003CtimeoutCts_003E5__2)?.Dispose();
					}
					if (ex2 != null)
					{
						throw ex2;
					}
				}
				catch (Exception ex5)
				{
					exception = ex5;
					goto IL_0802;
				}
				switch (num4)
				{
				default:
					return;
				case 10:
					_003C_003E1__state = -2;
					_003CtimeoutCts_003E5__2 = null;
					_003C_003Et__builder.SetResult();
					return;
				case 0:
					break;
				}
				IL_0802:
				_003C_003E1__state = -2;
				_003CtimeoutCts_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		[SerializeField]
		private UsmVideoRenderer _usmVideoRenderer;

		[SerializeField]
		private LiveBackgroundSideMonitor _leftMonitor;

		[SerializeField]
		private LiveBackgroundSideMonitor _rightMonitor;

		[SerializeField]
		private SpriteRenderer _blurJacketRenderer;

		[SerializeField]
		private SpriteRenderer _jacketRenderer;

		[SerializeField]
		private Material _jacketMaterial;

		[SerializeField]
		private LiveBackgroundMonitorCutIn _cutin;

		private ManualStopWatch _manualStopWatch;

		private Material[] _sideMonitorMaterials;

		private static readonly int _MainTex = Shader.PropertyToID("_BaseMap");

		private static readonly int _leftIndex = 0;

		private static readonly int _rightIndex = 1;

		private readonly int[] _monitorSubCameraIndices = new int[2];

		private bool _isStopped;

		public void Initialize(ILiveResourceContainer resourceContainer, Camera stageCamera, LiveBackgroundCharacterScreenChecker screenChecker)
		{
			_sideMonitorMaterials = new Material[2];
			int[] monitorSubCameraIndices = _monitorSubCameraIndices;
			int leftIndex = _leftIndex;
			int[] monitorSubCameraIndices2 = _monitorSubCameraIndices;
			monitorSubCameraIndices[leftIndex] = leftIndex;
			int rightIndex = _rightIndex;
			monitorSubCameraIndices2[rightIndex] = rightIndex;
			_manualStopWatch = new ManualStopWatch();
			_manualStopWatch.Start();
			_usmVideoRenderer.SetActive(isActive: false);
			_leftMonitor.ShowLive2D();
			_rightMonitor.ShowLive2D();
			_cutin.Initialize(stageCamera, screenChecker);
			_cutin.SetActive(isActive: false);
			if (resourceContainer != null)
			{
				Sprite musicJacket = resourceContainer.MusicJacket;
				if (musicJacket != null)
				{
					_jacketMaterial.SetTexture(_MainTex, musicJacket.texture);
					_jacketRenderer.sprite = musicJacket;
					_blurJacketRenderer.sprite = resourceContainer.MusicBlurJacket;
				}
				Sprite logoSprite = resourceContainer.LogoSprite;
				bool flag = logoSprite != null;
				LiveBackgroundSideMonitor leftMonitor = _leftMonitor;
				if (flag)
				{
					leftMonitor.SetLogoSprite(logoSprite);
					_rightMonitor.SetLogoSprite(logoSprite);
				}
				else
				{
					leftMonitor.HideLogoSprite();
					_rightMonitor.HideLogoSprite();
				}
			}
		}

		public void Stop()
		{
			_usmVideoRenderer.SetActive(isActive: false);
			_leftMonitor.SetActive(isActive: false);
			_rightMonitor.SetActive(isActive: false);
			_isStopped = true;
		}

		public void HideJacket()
		{
			_jacketRenderer.gameObject.SetActive(value: false);
			_blurJacketRenderer.gameObject.SetActive(value: false);
			_leftMonitor.HideLogoSprite();
			_rightMonitor.HideLogoSprite();
		}

		public void PlayVideo()
		{
			_usmVideoRenderer.SetActive(isActive: true);
			_usmVideoRenderer.Play();
		}

		public void Clear()
		{
			_usmVideoRenderer.ResetVideo();
		}

		public void SetSideScreenTexture(RenderTexture[] textures)
		{
			int num = textures.Length;
			int leftIndex = _leftIndex;
			if ((uint)leftIndex >= (uint)num)
			{
				throw new IndexOutOfRangeException();
			}
			LiveBackgroundSideMonitor leftMonitor = _leftMonitor;
			if (leftMonitor is null)
			{
				throw new NullReferenceException();
			}
			RenderTexture renderTexture = textures[leftIndex];
			Material material = leftMonitor.Live2DRenderer.material;
			material.SetTexture(_MainTex, renderTexture);
			RenderTexureHelper.SetRenderTextureToMaterial(material, _leftMonitor.AspectRatio, (float)renderTexture.width / (float)renderTexture.height, RenderTexureHelper.Align.Top);
			Material[] sideMonitorMaterials = _sideMonitorMaterials;
			if (sideMonitorMaterials == null)
			{
				throw new NullReferenceException();
			}
			int leftIndex2 = _leftIndex;
			object obj = material;
			if (((!sideMonitorMaterials.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) != null)
			{
				sideMonitorMaterials[leftIndex2] = material;
				int num2 = textures.Length;
				int rightIndex = _rightIndex;
				if ((uint)rightIndex >= (uint)num2)
				{
					throw new IndexOutOfRangeException();
				}
				LiveBackgroundSideMonitor rightMonitor = _rightMonitor;
				if (rightMonitor is null)
				{
					throw new NullReferenceException();
				}
				RenderTexture renderTexture2 = textures[rightIndex];
				Material material2 = rightMonitor.Live2DRenderer.material;
				material2.SetTexture(_MainTex, renderTexture2);
				RenderTexureHelper.SetRenderTextureToMaterial(material2, _rightMonitor.AspectRatio, (float)renderTexture2.width / (float)renderTexture2.height, RenderTexureHelper.Align.Top);
				Material[] sideMonitorMaterials2 = _sideMonitorMaterials;
				if (sideMonitorMaterials2 == null)
				{
					throw new NullReferenceException();
				}
				int rightIndex2 = _rightIndex;
				object obj2 = material2;
				if (((!sideMonitorMaterials2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
				{
					throw new ArrayTypeMismatchException();
				}
				sideMonitorMaterials2[rightIndex2] = material2;
				return;
			}
			throw new ArrayTypeMismatchException();
		}

		public void SetSideScreenSubCamera(int cameraIndex)
		{
			Material[] sideMonitorMaterials = _sideMonitorMaterials;
			int num = sideMonitorMaterials.Length;
			LiveBackgroundSideMonitor leftMonitor = _leftMonitor;
			Material sideScreenMaterial = sideMonitorMaterials[cameraIndex];
			leftMonitor.SetSideScreenMaterial(sideScreenMaterial);
			_rightMonitor.SetSideScreenMaterial(sideScreenMaterial);
			int[] monitorSubCameraIndices = _monitorSubCameraIndices;
			int leftIndex = _leftIndex;
			int[] monitorSubCameraIndices2 = _monitorSubCameraIndices;
			monitorSubCameraIndices[leftIndex] = cameraIndex;
			monitorSubCameraIndices2[_rightIndex] = cameraIndex;
		}

		public void SetSideScreenSubCameraEach()
		{
			LiveBackgroundSideMonitor leftMonitor = _leftMonitor;
			Material[] sideMonitorMaterials = _sideMonitorMaterials;
			int num = sideMonitorMaterials.Length;
			leftMonitor.SetSideScreenMaterial(sideMonitorMaterials[_leftIndex]);
			Material[] sideMonitorMaterials2 = _sideMonitorMaterials;
			int num2 = sideMonitorMaterials2.Length;
			int rightIndex = _rightIndex;
			_rightMonitor.SetSideScreenMaterial(sideMonitorMaterials2[rightIndex]);
			int[] monitorSubCameraIndices = _monitorSubCameraIndices;
			int leftIndex = _leftIndex;
			monitorSubCameraIndices[leftIndex] = leftIndex;
			int rightIndex2 = _rightIndex;
			monitorSubCameraIndices[rightIndex2] = rightIndex2;
		}

		public void EvaluateSubCameraNeeded(Plane[] frustumPlanes, bool[] results)
		{
			bool flag = _leftMonitor.IsLive2DVisible(frustumPlanes);
			bool flag2 = _rightMonitor.IsLive2DVisible(frustumPlanes);
			if (results.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				int num3 = _monitorSubCameraIndices[_leftIndex];
				sbyte b = (sbyte)((flag && num == (uint)num3) ? 1 : ((sbyte)((flag2 ? 1 : 0) & (int)(byte)(((num == (uint)_monitorSubCameraIndices[_rightIndex]) ? 1 : 0) & 1))));
				int num4 = results.Length;
				if ((uint)num >= (uint)num4)
				{
					throw new IndexOutOfRangeException();
				}
				results[num2] = (byte)b != 0;
				if (num + 1L >= num4)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void ManualUpdate(float deltaTime, IReadOnlyLiveFrameResult liveFrameResult)
		{
			if (!_isStopped)
			{
				_leftMonitor.ManualUpdate(deltaTime);
				_rightMonitor.ManualUpdate(deltaTime);
			}
		}

		public void ManualLateUpdate(bool isStageCameraRenderingThisFrame)
		{
			if (!_isStopped)
			{
				_cutin.ManualLateUpdate(isStageCameraRenderingThisFrame);
			}
		}

		public void SetMVVideo(VideoInfo videoInfo)
		{
			_usmVideoRenderer.SetVideo(videoInfo);
		}

		public void SetCutinActive(bool isActive)
		{
			_cutin.SetActive(isActive);
			_usmVideoRenderer.SetActive(!isActive);
		}

		public void SetCutinMeshActive(bool isActive)
		{
			_cutin.SetActive(isActive);
		}

		public void Pause()
		{
			_usmVideoRenderer.Pause();
		}

		public void Resume()
		{
			_usmVideoRenderer.Resume();
		}

		public void StateInitialize()
		{
			UsmVideoRenderer usmVideoRenderer = _usmVideoRenderer;
			_isStopped = false;
			usmVideoRenderer.Stop();
			_usmVideoRenderer.SetActive(isActive: false);
			_cutin.SetActive(isActive: false);
			_cutin.DiscardPendingRects();
		}

		[AsyncStateMachine(typeof(_003CRestartAsync_003Ed__32))]
		public UniTask RestartAsync(CancellationToken ct)
		{
			_003CRestartAsync_003Ed__32 obj = new _003CRestartAsync_003Ed__32
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this,
				ct = ct
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		[CompilerGenerated]
		private bool _003CRestartAsync_003Eb__32_0()
		{
			return _usmVideoRenderer.IsStopComplete();
		}
	}
}

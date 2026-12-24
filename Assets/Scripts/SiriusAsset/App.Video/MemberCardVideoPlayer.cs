using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CriWare.CriMana;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Fwk.Sound;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UI;

namespace App.Video
{
	public sealed class MemberCardVideoPlayer : MonoBehaviour
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryPrepareCoreAsync_003Ed__48 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public MemberCardVideoPlayer _003C_003E4__this;

			public long memberCardId;

			public MemberCardVideoPart startPart;

			public bool hasSound;

			public CancellationToken cancellationToken;

			internal bool _003Csuccess_003E5__2;

			internal PooledObject<List<UniTask>> _003C__003E5__3;

			internal UniTask.Awaiter _003C_003Eu__1;

			internal UniTask<(bool, bool)>.Awaiter _003C_003Eu__2;

			public void MoveNext()
			{
				bool flag4;
				int num6;
				Exception exception;
				try
				{
					int num = _003C_003E1__state;
					MemberCardVideoPlayer memberCardVideoPlayer = _003C_003E4__this;
					if (!((uint)num < 2u))
					{
						if (!memberCardVideoPlayer.IsLoaded(memberCardId, startPart, hasSound))
						{
							memberCardVideoPlayer.Unload();
							if (!memberCardVideoPlayer.TryBuildGroups(startPart))
							{
								flag4 = false;
								goto IL_0dd9;
							}
							_003Csuccess_003E5__2 = false;
							if (memberCardVideoPlayer._elevateDecodePriority)
							{
								MemberCardVideoDecodePriority.BeginElevatedWindow();
							}
							goto IL_013a;
						}
						goto end_IL_0006;
					}
					IL_013a:
					bool flag = default;
					bool flag2 = default;
					bool flag3 = default;
					Exception ex3;
					try
					{
						List<UniTask> list;
						if ((uint)num <= 1u)
						{
							list = null;
						}
						else
						{
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							_003C__003E5__3 = CollectionPool<List<UniTask>, UniTask>.Get(out var value);
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							list = value;
						}
						Exception ex2;
						try
						{
							UniTask.Awaiter awaiter;
							if (num == 0)
							{
								awaiter = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								_003C_003E1__state = -1;
								flag3 = true;
								goto IL_07ad;
							}
							UniTask<(bool, bool)>.Awaiter awaiter2;
							if (num == 1)
							{
								awaiter2 = _003C_003Eu__2;
								_003C_003Eu__2 = default;
								_003C_003E1__state = -1;
								flag3 = true;
							}
							else
							{
								flag3 = (uint)num >> 31 != 0;
								MemberCardVideoGroup animeGroup = memberCardVideoPlayer._animeGroup;
								if (animeGroup != null)
								{
									long num2 = memberCardId;
									CancellationToken cancellationToken = this.cancellationToken;
									flag3 = (uint)num >> 31 != 0;
									UniTask item = animeGroup.LoadAsync(num2, cancellationToken);
									flag3 = (uint)num >> 31 != 0;
									flag3 = (uint)num >> 31 != 0;
									list.Add(item);
								}
								flag3 = (uint)num >> 31 != 0;
								MemberCardVideoGroup live2dGroup = memberCardVideoPlayer._live2dGroup;
								flag3 = (uint)num >> 31 != 0;
								long num3 = memberCardId;
								CancellationToken cancellationToken2 = this.cancellationToken;
								flag3 = (uint)num >> 31 != 0;
								UniTask item2 = live2dGroup.LoadAsync(num3, cancellationToken2);
								flag3 = (uint)num >> 31 != 0;
								flag3 = (uint)num >> 31 != 0;
								list.Add(item2);
								if (hasSound)
								{
									flag3 = (uint)num >> 31 != 0;
									flag3 = (uint)num >> 31 != 0;
									memberCardVideoPlayer._sound = new MemberCardVideoSound();
									flag3 = (uint)num >> 31 != 0;
									flag3 = (uint)num >> 31 != 0;
									MemberCardVideoSound sound = memberCardVideoPlayer._sound;
									flag3 = (uint)num >> 31 != 0;
									long num4 = memberCardId;
									CancellationToken cancellationToken3 = this.cancellationToken;
									flag3 = (uint)num >> 31 != 0;
									UniTask item3 = sound.LoadAsync(num4, cancellationToken3);
									flag3 = (uint)num >> 31 != 0;
									flag3 = (uint)num >> 31 != 0;
									list.Add(item3);
								}
								flag3 = (uint)num >> 31 != 0;
								UniTask task = UniTask.WhenAll(list);
								flag3 = (uint)num >> 31 != 0;
								flag3 = (uint)num >> 31 != 0;
								if (task.Status != UniTaskStatus.Pending)
								{
									awaiter = new UniTask.Awaiter(in task);
									goto IL_07ad;
								}
								_003C_003E1__state = 0;
								_003C_003Eu__1 = new UniTask.Awaiter(in task);
								flag3 = false;
								UniTask.Awaiter awaiter3 = new UniTask.Awaiter(in task);
								flag3 = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
								goto end_IL_01f9;
							}
							IL_09bd:
							(bool, bool) result = awaiter2.GetResult();
							string message;
							if (!result.Item1)
							{
								message = "[MemberCardVideoPlayer] アニメグループの準備でエラーが発生しました";
							}
							else
							{
								if (result.Item2)
								{
									string overrideShaderName = memberCardVideoPlayer._overrideShaderName;
									long num5 = memberCardId;
									memberCardVideoPlayer._preparedShaderName = overrideShaderName;
									memberCardVideoPlayer._memberCardId = num5;
									memberCardVideoPlayer._startPart = startPart;
									goto IL_0b32;
								}
								message = "[MemberCardVideoPlayer] Live2Dグループの準備でエラーが発生しました";
							}
							Debug.LogError(message);
							flag4 = false;
							num6 = 4;
							ex2 = null;
							goto IL_0baa;
							IL_07ad:
							awaiter.GetResult();
							this.cancellationToken.ThrowIfCancellationRequested();
							MemberCardVideoGroup animeGroup2 = memberCardVideoPlayer._animeGroup;
							if ((animeGroup2 != null && !animeGroup2.LoadSucceeded) || !memberCardVideoPlayer._live2dGroup.LoadSucceeded)
							{
								flag4 = false;
								num6 = 4;
								ex2 = null;
								goto IL_0baa;
							}
							memberCardVideoPlayer.CachePartInfo();
							awaiter2 = new UniTask<(bool, bool)>.Awaiter(UniTask.WhenAll(memberCardVideoPlayer._animeGroup?.PrepareAsync(memberCardVideoPlayer._overrideShaderName, this.cancellationToken) ?? UniTask.FromResult(value: true), memberCardVideoPlayer._live2dGroup.PrepareAsync(memberCardVideoPlayer._overrideShaderName, this.cancellationToken)));
							if (awaiter2.IsCompleted)
							{
								goto IL_09bd;
							}
							_003C_003E1__state = 1;
							_003C_003Eu__2 = awaiter2;
							flag3 = false;
							flag3 = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							end_IL_01f9:;
						}
						catch (Exception ex)
						{
							ex2 = ex;
							num6 = 0;
							flag4 = false;
							goto IL_0baa;
						}
						flag3 = false;
						num6 = 12;
						flag4 = false;
						ex2 = null;
						IL_0baa:
						if (flag3)
						{
							flag = flag3;
							flag2 = flag4;
							((System.IDisposable)_003C__003E5__3).Dispose();
						}
						if (ex2 != null)
						{
							flag = flag3;
							flag2 = flag4;
							throw ex2;
						}
						ex3 = null;
						goto end_IL_013a;
						IL_0b32:
						memberCardVideoPlayer._isPrepared = true;
						_003Csuccess_003E5__2 = true;
						flag4 = true;
						num6 = 4;
						ex2 = null;
						goto IL_0baa;
						end_IL_013a:;
					}
					catch (Exception ex4)
					{
						ex3 = ex4;
						flag3 = flag;
						num6 = 0;
						flag4 = flag2;
					}
					if (flag3)
					{
						if (memberCardVideoPlayer._elevateDecodePriority)
						{
							MemberCardVideoDecodePriority.ApplyGlobalDefaults();
						}
						if (!_003Csuccess_003E5__2)
						{
							memberCardVideoPlayer.Unload();
						}
					}
					if (ex3 == null)
					{
						goto IL_0d93;
					}
					throw ex3;
					end_IL_0006:;
				}
				catch (Exception ex5)
				{
					exception = ex5;
					goto IL_0dff;
				}
				flag4 = true;
				goto IL_0dd9;
				IL_0d93:
				if (num6 != 4)
				{
					if (num6 != 0)
					{
						return;
					}
					exception = null;
					goto IL_0dff;
				}
				IL_0dd9:
				AsyncUniTaskMethodBuilder<bool> asyncUniTaskMethodBuilder = _003C_003Et__builder;
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(flag4);
				return;
				IL_0dff:
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		[SerializeField]
		private Graphic _videoTarget;

		[SerializeField]
		private AspectRatioFitter _aspectRatioFitter;

		[SerializeField]
		private bool _autoUpdateLifeCycleEnabled;

		private MemberCardVideoSound _sound;

		private MemberCardVideoGroup _animeGroup;

		private MemberCardVideoGroup _live2dGroup;

		private readonly double[] _partDurations = new double[4];

		private readonly Vector2[] _partDisplaySizes = new Vector2[4];

		private long _memberCardId;

		private float? _authoredAspectRatio;

		private MemberCardVideoPart _startPart;

		private string _overrideShaderName;

		private string _preparedShaderName;

		private bool _isPlaying;

		private bool _isPrepared;

		private MemberCardVideoClock _playbackClock;

		private double _handoffTimeMs;

		private bool _isHandedOff;

		private bool _elevateDecodePriority;

		public double PlaybackClockSeconds
		{
			get
			{
				MemberCardVideoClock playbackClock = _playbackClock;
				if (playbackClock != null)
				{
					return playbackClock.TimeMs / 1000.0;
				}
				return 0.0;
			}
		}

		public MemberCardVideoPart CurrentPart
		{
			get
			{
				MemberCardVideoGroup animeGroup = _animeGroup;
				MemberCardVideoPart firstPart;
				uint cntConcatenatedMovie;
				if (animeGroup == null)
				{
					animeGroup = _live2dGroup;
					if (animeGroup != null)
					{
						firstPart = animeGroup.FirstPart;
						cntConcatenatedMovie = animeGroup.CntConcatenatedMovie;
						return ((int)cntConcatenatedMovie + (int)firstPart >= 3) ? MemberCardVideoPart.Live2DLoop : ((MemberCardVideoPart)((int)cntConcatenatedMovie + (int)firstPart));
					}
					return _startPart;
				}
				firstPart = animeGroup.FirstPart;
				cntConcatenatedMovie = animeGroup.CntConcatenatedMovie;
				return ((int)cntConcatenatedMovie + (int)firstPart >= 3) ? MemberCardVideoPart.Live2DLoop : ((MemberCardVideoPart)((int)cntConcatenatedMovie + (int)firstPart));
			}
		}

		private void Awake()
		{
			if (_videoTarget == null)
			{
				_videoTarget = GetComponent<Graphic>();
			}
		}

		public void SetVideoTarget(Graphic videoTarget)
		{
			_videoTarget = videoTarget;
		}

		public void SetOverrideShaderName(string shaderName)
		{
			_overrideShaderName = shaderName;
		}

		public void SetPaused(bool paused)
		{
			_animeGroup?.SetPaused(paused);
			_live2dGroup?.SetPaused(paused);
		}

		public bool IsError()
		{
			MemberCardVideoGroup animeGroup = _animeGroup;
			if (animeGroup != null && animeGroup.IsError())
			{
				return true;
			}
			return _live2dGroup?.IsError() ?? false;
		}

		public void CollectMaterials(ICollection<Material> results)
		{
			Material material = _animeGroup?.Material;
			if (material != null)
			{
				results.Add(material);
			}
			Material material2 = _live2dGroup?.Material;
			if (material2 != null)
			{
				results.Add(material2);
			}
		}

		private void OnDestroy()
		{
			Unload();
		}

		public void OnUpdate()
		{
			_animeGroup?.OnUpdate();
			bool isPlaying = _isPlaying;
			if (!isPlaying || _animeGroup == null)
			{
				MemberCardVideoGroup live2dGroup = _live2dGroup;
				int num;
				if (live2dGroup == null)
				{
					num = (isPlaying ? 1 : 0);
				}
				else
				{
					live2dGroup.OnUpdate();
					num = (_isPlaying ? 1 : 0);
				}
				if (num != 0)
				{
					AdvanceToLive2DGroupIfReady();
				}
			}
			else
			{
				AdvanceToLive2DGroupIfReady();
			}
		}

		public bool IsLoaded(long memberCardId, MemberCardVideoPart startPart, bool hasSound)
		{
			if (_isPrepared)
			{
				if (_memberCardId != memberCardId)
				{
					return false;
				}
				if (_startPart != startPart)
				{
					return false;
				}
				MemberCardVideoSound sound = _sound;
				if ((sound != null && sound.IsActive) != hasSound)
				{
					return false;
				}
				string text = _overrideShaderName;
				if (text == null)
				{
					text = string.Empty;
				}
				string text2 = _preparedShaderName;
				if (text2 == null)
				{
					text2 = string.Empty;
				}
				return text == text2;
			}
			return false;
		}

		public double GetPartDuration(MemberCardVideoPart part)
		{
			if ((uint)part >> 31 << 31 != 0)
			{
				return 0.0;
			}
			double[] partDurations = _partDurations;
			if (partDurations.Length <= (int)part)
			{
				return 0.0;
			}
			return partDurations[(int)part];
		}

		public Vector2 GetPartDisplaySize(MemberCardVideoPart part)
		{
			if ((uint)part >> 31 << 31 == 0)
			{
				Vector2[] partDisplaySizes = _partDisplaySizes;
				if (partDisplaySizes.Length <= (int)part)
				{
					return Vector2.zero;
				}
				return partDisplaySizes[(int)part];
			}
			return Vector2.zero;
		}

		public double GetPartStartTime(MemberCardVideoPart part)
		{
			MemberCardVideoPart memberCardVideoPart = _startPart;
			if (memberCardVideoPart < part)
			{
				bool flag = (uint)memberCardVideoPart >> 31 != 0;
				ulong num = (uint)memberCardVideoPart;
				double num2 = 0.0;
				long num3 = (long)num;
				bool flag2 = flag;
				double num4;
				while (true)
				{
					if (flag2)
					{
						num4 = 0.0;
					}
					else
					{
						double[] partDurations = _partDurations;
						num4 = (((int)memberCardVideoPart < partDurations.Length) ? partDurations[(nint)num3] : 0.0);
					}
					if (part == memberCardVideoPart + 1)
					{
						break;
					}
					bool flag3 = (uint)(memberCardVideoPart + 1) >> 31 != 0;
					MemberCardVideoPart num5 = memberCardVideoPart + 1;
					ulong num6 = (uint)(memberCardVideoPart + 1);
					num2 += num4;
					num3 = (long)num6;
					memberCardVideoPart = num5;
					flag2 = flag3;
				}
				return num2 + num4;
			}
			return 0.0;
		}

		public async UniTask<bool> TryPrepareAsync(long memberCardId, MemberCardVideoPart startPart, CancellationToken cancellationToken)
		{
			return await TryPrepareCoreAsync(memberCardId, startPart, hasSound: false, cancellationToken);
		}

		[AsyncStateMachine(typeof(_003CTryPrepareCoreAsync_003Ed__48))]
		private UniTask<bool> TryPrepareCoreAsync(long memberCardId, MemberCardVideoPart startPart, bool hasSound, CancellationToken cancellationToken)
		{
			_003CTryPrepareCoreAsync_003Ed__48 obj = new _003CTryPrepareCoreAsync_003Ed__48
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this,
				memberCardId = memberCardId,
				startPart = startPart,
				hasSound = hasSound,
				cancellationToken = cancellationToken
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder<bool>)obj._003C_003Et__builder).Task;
		}

		public void Play()
		{
			if (!_isPrepared || _isPlaying)
			{
				return;
			}
			MemberCardVideoGroup memberCardVideoGroup = _animeGroup;
			string message;
			if (memberCardVideoGroup == null)
			{
				memberCardVideoGroup = _live2dGroup;
				if (memberCardVideoGroup == null)
				{
					message = $"[MemberCardVideoPlayer] 開始パート {_startPart} を含むグループがありません";
					goto IL_0301;
				}
			}
			if (memberCardVideoGroup.FirstPart == _startPart)
			{
				_isPlaying = true;
				AssignMaterial(memberCardVideoGroup);
				ISoundInfo soundInfo = _sound?.Play();
				_handoffTimeMs = ((_animeGroup == null) ? 0.0 : (GetPartStartTime(MemberCardVideoPart.Live2DIn) * 1000.0));
				_playbackClock = new MemberCardVideoClock(soundInfo);
				_animeGroup?.SetPlaybackClock(_playbackClock);
				_live2dGroup.SetPlaybackClock(_playbackClock);
				MemberCardVideoClock playbackClock = _playbackClock;
				playbackClock._started = true;
				int frameCount = Time.frameCount;
				if (memberCardVideoGroup == null)
				{
					throw new NullReferenceException();
				}
				playbackClock._lastAdvancedFrame = frameCount;
				memberCardVideoGroup.Play();
				MemberCardVideoDecodePriority.SetCurrentDecodeThreadsPriority((!_elevateDecodePriority) ? 1 : (-8));
				return;
			}
			message = $"[MemberCardVideoPlayer] 開始グループの先頭パート {memberCardVideoGroup.FirstPart} が開始パート {_startPart} と一致しません";
			IL_0301:
			Debug.LogError(message);
		}

		public void Unload()
		{
			if (_videoTarget != null)
			{
				if (_animeGroup == null)
				{
					if (_live2dGroup != null)
					{
						_videoTarget.material = null;
					}
				}
				else
				{
					_videoTarget.material = null;
				}
			}
			_animeGroup?.Dispose();
			_animeGroup = null;
			_live2dGroup?.Dispose();
			_live2dGroup = null;
			_sound?.Dispose();
			_sound = null;
			double[] partDurations = _partDurations;
			long num = 4L;
			while (true)
			{
				int num2 = partDurations.Length;
				if (num + -4L >= num2)
				{
					break;
				}
				if ((uint)(num + -4L) >= (uint)num2)
				{
					throw new IndexOutOfRangeException();
				}
				Vector2[] partDisplaySizes = _partDisplaySizes;
				partDurations[(nint)(num + -4L)] = 0.0;
				partDisplaySizes[(nint)(num + -4L)] = Vector2.zero;
				partDurations = _partDurations;
				num++;
			}
			_playbackClock = null;
			_memberCardId = 0L;
			_isPlaying = false;
			_isPrepared = false;
			_handoffTimeMs = 0.0;
			_isHandedOff = false;
		}

		private void CachePartInfo()
		{
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				MemberCardVideoGroup animeGroup = _animeGroup;
				double num3;
				if (animeGroup != null)
				{
					num3 = animeGroup.GetPartDuration((MemberCardVideoPart)num);
					if (!(num3 <= 0.0))
					{
						goto IL_00bb;
					}
				}
				num3 = _live2dGroup?.GetPartDuration((MemberCardVideoPart)num) ?? 0.0;
				IL_00bb:
				double[] partDurations = _partDurations;
				MemberCardVideoGroup animeGroup2 = _animeGroup;
				partDurations[(nint)num2] = num3;
				float x;
				float num4;
				if (animeGroup2 != null)
				{
					Vector2 partDisplaySize = animeGroup2.GetPartDisplaySize((MemberCardVideoPart)num);
					float y = partDisplaySize.y;
					x = partDisplaySize.x;
					num4 = y;
				}
				else
				{
					x = Vector2.zero.x;
					num4 = Vector2.zero.y;
				}
				if (num4 <= 0f)
				{
					MemberCardVideoGroup live2dGroup = _live2dGroup;
					if (live2dGroup != null)
					{
						Vector2 partDisplaySize2 = live2dGroup.GetPartDisplaySize((MemberCardVideoPart)num);
						float x2 = partDisplaySize2.x;
						num4 = partDisplaySize2.y;
						x = x2;
					}
					else
					{
						x = Vector2.zero.x;
						num4 = Vector2.zero.y;
					}
				}
				_partDisplaySizes[(nint)num2] = new Vector2
				{
					x = x,
					y = num4
				};
				if (num2 + 1L == 4L)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private bool TryBuildGroups(MemberCardVideoPart startPart)
		{
			List<MemberCardVideoPart> list = new List<MemberCardVideoPart>();
			List<MemberCardVideoPart> list2 = new List<MemberCardVideoPart>();
			if (startPart <= MemberCardVideoPart.Live2DLoop)
			{
				MemberCardVideoPart memberCardVideoPart = startPart;
				long num = (uint)startPart;
				while (true)
				{
					if ((uint)memberCardVideoPart >= 2u)
					{
						if ((int)(((ulong)num >> 1) & 0x7FFFFFFFL) << 1 == 2)
						{
							list2.Add(memberCardVideoPart);
						}
					}
					else
					{
						list.Add(memberCardVideoPart);
					}
					if (memberCardVideoPart + 1 == (MemberCardVideoPart)4)
					{
						break;
					}
					num = (uint)(memberCardVideoPart + 1);
					memberCardVideoPart++;
				}
			}
			int count = list2.Count;
			if (count != 0)
			{
				_animeGroup = ((list.Count < 1) ? null : new MemberCardVideoGroup(list));
				_live2dGroup = new MemberCardVideoGroup(list2);
			}
			else
			{
				Debug.LogError($"[MemberCardVideoPlayer] Live2Dグループが構築されませんでした (start={startPart})");
			}
			return count != 0;
		}

		private void AdvanceToLive2DGroupIfReady()
		{
			MemberCardVideoGroup animeGroup = _animeGroup;
			if (animeGroup == null || _live2dGroup == null)
			{
				return;
			}
			if (!animeGroup.IsError())
			{
				if (_isHandedOff)
				{
					return;
				}
				MemberCardVideoClock playbackClock = _playbackClock;
				if (playbackClock == null || (playbackClock.TimeMs < _handoffTimeMs && !_animeGroup.IsPlayFinished()))
				{
					return;
				}
				if (_live2dGroup.IsError())
				{
					Debug.LogError("[MemberCardVideoPlayer] Live2Dグループの再生でエラーが発生しました");
					return;
				}
				MemberCardVideoClock playbackClock2 = _playbackClock;
				double handoffTimeMs = _handoffTimeMs;
				if (playbackClock2.TimeMs < handoffTimeMs)
				{
					playbackClock2.SkipTo(handoffTimeMs / 1000.0);
				}
				else
				{
					playbackClock2.SetContentOffset(handoffTimeMs / 1000.0);
				}
				AssignMaterial(_live2dGroup);
				_live2dGroup.Play();
				MemberCardVideoGroup animeGroup2 = _animeGroup;
				_isHandedOff = true;
				animeGroup2.Dispose();
				_animeGroup = null;
			}
			else
			{
				Debug.LogError("[MemberCardVideoPlayer] アニメグループの再生でエラーが発生しました");
			}
		}

		private void AssignMaterial(MemberCardVideoGroup chain)
		{
			bool flag = _videoTarget == null;
			if (chain != null && !flag)
			{
				Material material = chain.Material;
				if (!(material == null))
				{
					_videoTarget.material = material;
					ApplyAspectRatio(chain);
				}
			}
		}

		private void ApplyAspectRatio(MemberCardVideoGroup chain)
		{
			if (!(_aspectRatioFitter == null))
			{
				if (!((float?)_authoredAspectRatio).HasValue)
				{
					float aspectRatio = _aspectRatioFitter.aspectRatio;
					float? num = null;
					_authoredAspectRatio = aspectRatio;
				}
				float aspectRatio2 = chain.AspectRatio;
				if (!(aspectRatio2 <= 0f))
				{
					_aspectRatioFitter.aspectRatio = aspectRatio2;
					return;
				}
				Debug.LogWarning($"[MemberCardVideoPlayer] パート {chain.FirstPart} の表示比を取得できませんでした (member={_memberCardId})");
				_aspectRatioFitter.aspectRatio = _authoredAspectRatio.Value;
			}
		}

		private void Update()
		{
			if (_autoUpdateLifeCycleEnabled)
			{
				OnUpdate();
			}
		}
	}
}

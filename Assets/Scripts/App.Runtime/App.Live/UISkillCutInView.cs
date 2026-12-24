using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using App.LiveLogic;
using App.Video;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;
using ZLinq;

namespace App.Live
{
	public class UISkillCutInView : MonoBehaviour, ILivePausable
	{
		[Serializable]
		private class SizeParam
		{
			public MemberRarity Rarity;

			public float Size = 1f;
		}

		private enum Phase
		{
			Idle,
			LeftPlay,
			RightPlay,
			RightOut
		}

		private enum VideoPrepareState
		{
			None,
			Preparing,
			Ready,
			Failed
		}

		[Serializable]
		private class CutInColorTarget
		{
			[SerializeField]
			internal Image _cutinMaskImage;

			[SerializeField]
			internal ParticleSystem[] _glitterParticles;

			[SerializeField]
			internal Image[] _shootingStarImages;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CWarmupMovieShaderAsync_003Ed__48 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public UISkillCutInView _003C_003E4__this;

			public CancellationToken ct;

			internal MemberCardVideoPlayer _003Cplayer_003E5__2;

			internal float _003CoriginalAlpha_003E5__3;

			internal CancellationTokenSource _003CtimeoutCts_003E5__4;

			internal float _003CstartTime_003E5__5;

			internal UniTask<bool> _003CprepareTask_003E5__6;

			internal UniTask<(bool IsCanceled, bool Result)>.Awaiter _003C_003Eu__1;

			internal UniTask.Awaiter _003C_003Eu__2;

			internal UniTask<bool>.Awaiter _003C_003Eu__3;

			public void MoveNext()
			{
				int num2;
				Exception exception = default;
				try
				{
					int num = _003C_003E1__state;
					UISkillCutInView uISkillCutInView = _003C_003E4__this;
					if ((uint)num < 4u)
					{
						goto IL_021f;
					}
					IReadOnlyList<long> movieAssetIds = uISkillCutInView._movieAssetIds;
					if (movieAssetIds != null && movieAssetIds.Count != 0)
					{
						UISkillCutInMemberView[] liveSkillMemberViews = uISkillCutInView._liveSkillMemberViews;
						if ((uint)liveSkillMemberViews.Length >> 1 << 1 == 0)
						{
							throw new IndexOutOfRangeException();
						}
						_003Cplayer_003E5__2 = liveSkillMemberViews[1].GetOrCreateVideoPlayer();
						if (!(_003Cplayer_003E5__2 == null))
						{
							_003CoriginalAlpha_003E5__3 = uISkillCutInView._canvasGroup.alpha;
							_003CtimeoutCts_003E5__4 = CancellationTokenSource.CreateLinkedTokenSource(ct);
							goto IL_021f;
						}
					}
					goto end_IL_0006;
					IL_0c12:
					_003CprepareTask_003E5__6 = default;
					Exception ex = null;
					num2 = 26;
					exception = null;
					IL_0c37:
					bool flag = default;
					try
					{
						if (flag)
						{
							uISkillCutInView._canvasGroup.alpha = _003CoriginalAlpha_003E5__3;
						}
						if (ex != null)
						{
							throw ex;
						}
						switch (num2)
						{
						case 26:
							num2 = 5;
							goto end_IL_0c37;
						case 0:
							num2 = 5;
							goto end_IL_0c37;
						}
						goto IL_0daa;
						end_IL_0c37:;
					}
					finally
					{
						if (flag)
						{
							((IDisposable)_003CtimeoutCts_003E5__4)?.Dispose();
						}
					}
					goto end_IL_0006;
					IL_021f:
					try
					{
						UniTask<(bool, bool)>.Awaiter awaiter;
						UniTask.Awaiter awaiter2;
						UniTask<bool>.Awaiter awaiter3;
						UniTask.Awaiter awaiter4;
						if (num <= 1)
						{
							if (num == 0)
							{
								awaiter = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								_003C_003E1__state = -1;
								flag = true;
								goto IL_07a6;
							}
							if (num == 1)
							{
								awaiter2 = _003C_003Eu__2;
								_003C_003Eu__2 = default;
								_003C_003E1__state = -1;
								flag = true;
								goto IL_06fd;
							}
						}
						else
						{
							if (num == 2)
							{
								awaiter3 = _003C_003Eu__3;
								_003C_003Eu__3 = default;
								_003C_003E1__state = -1;
								flag = true;
								goto IL_08e5;
							}
							if (num == 3)
							{
								awaiter4 = _003C_003Eu__2;
								_003C_003Eu__2 = default;
								_003C_003E1__state = -1;
								flag = true;
								goto IL_0aa7;
							}
						}
						flag = (uint)num >> 31 != 0;
						_003CstartTime_003E5__5 = Time.realtimeSinceStartup;
						flag = (uint)num >> 31 != 0;
						IReadOnlyList<long> movieAssetIds2 = uISkillCutInView._movieAssetIds;
						flag = (uint)num >> 31 != 0;
						MemberCardVideoPlayer memberCardVideoPlayer = _003Cplayer_003E5__2;
						flag = (uint)num >> 31 != 0;
						long memberCardId = movieAssetIds2[0];
						CancellationTokenSource cancellationTokenSource = _003CtimeoutCts_003E5__4;
						flag = (uint)num >> 31 != 0;
						flag = (uint)num >> 31 != 0;
						CancellationToken token = cancellationTokenSource.Token;
						flag = (uint)num >> 31 != 0;
						flag = (uint)num >> 31 != 0;
						UniTask<bool> uniTask = memberCardVideoPlayer.TryPrepareAsync(memberCardId, MemberCardVideoPart.AnimePart2, token);
						flag = (uint)num >> 31 != 0;
						_003CprepareTask_003E5__6 = uniTask.Preserve();
						flag = (uint)num >> 31 != 0;
						flag = (uint)num >> 31 != 0;
						goto IL_058f;
						IL_06fd:
						awaiter2.GetResult();
						goto IL_058f;
						IL_07a6:
						awaiter.GetResult();
						ex = null;
						num2 = 5;
						exception = null;
						goto IL_0c37;
						IL_0aa7:
						awaiter4.GetResult();
						goto IL_0c12;
						IL_08e5:
						if (!awaiter3.GetResult())
						{
							ex = null;
							num2 = 5;
							exception = null;
							goto IL_0c37;
						}
						uISkillCutInView._canvasGroup.alpha = 1f;
						UISkillCutInMemberView[] liveSkillMemberViews2 = uISkillCutInView._liveSkillMemberViews;
						if ((uint)liveSkillMemberViews2.Length >> 1 << 1 == 0)
						{
							throw new IndexOutOfRangeException();
						}
						UniTask task = liveSkillMemberViews2[1].RenderMovieMaterialsOneFrame(ct);
						if (task.Status != UniTaskStatus.Pending)
						{
							awaiter4 = new UniTask.Awaiter(in task);
							goto IL_0aa7;
						}
						_003C_003E1__state = 3;
						_003C_003Eu__2 = new UniTask.Awaiter(in task);
						flag = false;
						UniTask.Awaiter awaiter5 = new UniTask.Awaiter(in task);
						flag = false;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter5, ref this);
						goto end_IL_021f;
						IL_058f:
						if (_003CprepareTask_003E5__6.Status == UniTaskStatus.Pending)
						{
							if (!(Time.realtimeSinceStartup - _003CstartTime_003E5__5 > 5f))
							{
								_003Cplayer_003E5__2.OnUpdate();
								UniTask task2 = UniTask.NextFrame(ct);
								if (task2.Status != UniTaskStatus.Pending)
								{
									awaiter2 = new UniTask.Awaiter(in task2);
									goto IL_06fd;
								}
								_003C_003E1__state = 1;
								_003C_003Eu__2 = new UniTask.Awaiter(in task2);
								flag = false;
								UniTask.Awaiter awaiter6 = new UniTask.Awaiter(in task2);
								flag = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter6, ref this);
							}
							else
							{
								Debug.LogWarning("[UISkillCutInView] カットイン動画シェーダのウォームアップが時間内に完了しなかったため中断します");
								_003CtimeoutCts_003E5__4.Cancel();
								awaiter = new UniTask<(bool, bool)>.Awaiter(_003CprepareTask_003E5__6.SuppressCancellationThrow());
								if (awaiter.IsCompleted)
								{
									goto IL_07a6;
								}
								_003C_003E1__state = 0;
								_003C_003Eu__1 = awaiter;
								flag = false;
								flag = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							}
						}
						else
						{
							awaiter3 = new UniTask<bool>.Awaiter((UniTask<bool>)_003CprepareTask_003E5__6);
							if (awaiter3.IsCompleted)
							{
								goto IL_08e5;
							}
							_003C_003E1__state = 2;
							_003C_003Eu__3 = awaiter3;
							flag = false;
							flag = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
						}
						end_IL_021f:;
					}
					catch (Exception ex2)
					{
						try
						{
							exception = null;
							bool flag2 = ex2 is OperationCanceledException;
							exception = null;
							if (!flag2)
							{
								exception = null;
								exception = null;
							}
							if (flag2)
							{
								exception = null;
								throw;
							}
							exception = ex2;
							exception = ex2;
							string message = $"[UISkillCutInView] カットイン動画シェーダのウォームアップに失敗しました\n{ex2}";
							exception = ex2;
							Debug.LogError(message);
						}
						catch (Exception ex3)
						{
							ex = ex3;
							num2 = 0;
							goto IL_0c37;
						}
						ex = null;
						num2 = 26;
						exception = null;
						goto IL_0c37;
					}
					flag = false;
					ex = null;
					num2 = 16;
					exception = null;
					goto IL_0c37;
					end_IL_0006:;
				}
				catch (Exception ex4)
				{
					exception = ex4;
					goto IL_0e23;
				}
				goto IL_0deb;
				IL_0daa:
				if (num2 == 5)
				{
					goto IL_0deb;
				}
				if (num2 != 0)
				{
					return;
				}
				IL_0e23:
				_003C_003E1__state = -2;
				_003Cplayer_003E5__2 = null;
				_003CtimeoutCts_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
				IL_0deb:
				_003C_003E1__state = -2;
				_003Cplayer_003E5__2 = null;
				_003CtimeoutCts_003E5__4 = null;
				_003C_003Et__builder.SetResult();
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		[SerializeField]
		private UISkillCutInMemberView[] _liveSkillMemberViews;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private Animator _leftAnimator;

		[SerializeField]
		private Animator _rightAnimator;

		[SerializeField]
		private string _rightOutStateName = "skill_cutin_right_out";

		[SerializeField]
		private string _leftLoopStateName = "skill_cutin_left_loop";

		[SerializeField]
		private string _rightLoopStateName = "skill_cutin_right_loop";

		[SerializeField]
		private string _rightMovieOutStateName = "skill_cutin_right_movie_out";

		[SerializeField]
		private float _fadeDuration = 0.2f;

		[SerializeField]
		private float _leftMinDisplayDuration;

		[SerializeField]
		private float _RightMinDisplayDuration;

		[SerializeField]
		private CutInColorTarget _leftColorTarget;

		[SerializeField]
		private CutInColorTarget _rightColorTarget;

		[SerializeField]
		private SizeParam[] _sizeParams;

		private static readonly int InTriggerHash = Animator.StringToHash("In");

		private static readonly int OutTriggerHash = Animator.StringToHash("Out");

		private static readonly int InMovieTriggerHash = Animator.StringToHash("InMovie");

		private int _rightOutStateHash;

		private int _leftLoopStateHash;

		private int _rightLoopStateHash;

		private int _rightMovieOutStateHash;

		private bool _rightOutEntered;

		private IReadOnlyList<long> _movieAssetIds;

		private IReadOnlyDictionary<long, Vector2> _faceCenterPivotMap;

		private bool? _hasMovieTrigger;

		private bool _isRightVideoMode;

		private long _rightVideoAssetId;

		private VideoPrepareState _videoPrepareState;

		private int _videoWatchdogLimitMs;

		private MemberCardVideoPlayer _videoPlayer;

		private CancellationTokenSource _videoPrepareCts;

		private Phase _phase;

		private Action<int> _onPlayVoice;

		private Func<bool> _isVoicePlaying;

		private Tween _fadeTween;

		private int _phaseStartTimeMs;

		private Dictionary<long, IMemberData> _memberCharacterMap;

		private IReadOnlyDictionary<long, ICharacterData> _characterDataDictionary;

		private void OnDestroy()
		{
			CancelVideoPrepare();
		}

		public void Initialize(IMemberDataContainer memberDataContainer, ILiveResourceContainer liveResourceContainer, Action<int> onPlayVoice, Func<bool> isVoicePlaying)
		{
			_liveSkillMemberViews[0].Initialize(memberDataContainer, liveResourceContainer);
			UISkillCutInMemberView[] liveSkillMemberViews = _liveSkillMemberViews;
			if ((uint)liveSkillMemberViews.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			liveSkillMemberViews[1].Initialize(memberDataContainer, liveResourceContainer);
			int rightOutStateHash = Animator.StringToHash(_rightOutStateName);
			string leftLoopStateName = _leftLoopStateName;
			_rightOutStateHash = rightOutStateHash;
			int leftLoopStateHash = Animator.StringToHash(leftLoopStateName);
			string rightLoopStateName = _rightLoopStateName;
			_leftLoopStateHash = leftLoopStateHash;
			int rightLoopStateHash = Animator.StringToHash(rightLoopStateName);
			string rightMovieOutStateName = _rightMovieOutStateName;
			_rightLoopStateHash = rightLoopStateHash;
			_rightMovieOutStateHash = Animator.StringToHash(rightMovieOutStateName);
			_movieAssetIds = liveResourceContainer.SkillCutInMovieAssetIds;
			_faceCenterPivotMap = liveResourceContainer.SkillCutInFaceCenterPivotDictionary;
			IReadOnlyList<long> movieAssetIds = _movieAssetIds;
			if (movieAssetIds != null && movieAssetIds.Count >= 1)
			{
				UISkillCutInMemberView[] liveSkillMemberViews2 = _liveSkillMemberViews;
				if ((uint)liveSkillMemberViews2.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				MemberCardVideoPlayer orCreateVideoPlayer = liveSkillMemberViews2[1].GetOrCreateVideoPlayer();
				UISkillCutInMemberView[] liveSkillMemberViews3 = _liveSkillMemberViews;
				if ((uint)liveSkillMemberViews3.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				liveSkillMemberViews3[1].PrepareVideoTransition();
				bool flag = HasMovieTrigger();
			}
			_memberCharacterMap = memberDataContainer.SelfMemberList.AsValueEnumerable().ToDictionary((IMemberData member) => member.CharacterID, (IMemberData member) => member);
			_characterDataDictionary = memberDataContainer.CharacterDataDictionary;
			_onPlayVoice = onPlayVoice;
			_isVoicePlaying = isVoicePlaying;
		}

		public async UniTask RenderOneFrame(CancellationToken ct)
		{
			UniTask[] array = new UniTask[3]
			{
				_liveSkillMemberViews[0].RenderOneFrame(ct),
				default,
				default
			};
			UISkillCutInMemberView[] liveSkillMemberViews = _liveSkillMemberViews;
			if ((uint)liveSkillMemberViews.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			UniTask uniTask = liveSkillMemberViews[1].RenderOneFrame(ct);
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = uniTask;
			array[2] = LiveEffectWarmupUtility.RenderOneFrameAsync(gameObject, ct);
			await UniTask.WhenAll(array);
			await WarmupMovieShaderAsync(ct);
		}

		[AsyncStateMachine(typeof(_003CWarmupMovieShaderAsync_003Ed__48))]
		private UniTask WarmupMovieShaderAsync(CancellationToken ct)
		{
			_003CWarmupMovieShaderAsync_003Ed__48 obj = new _003CWarmupMovieShaderAsync_003Ed__48
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this,
				ct = ct
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		public void SetupFromCharacterId(long characterId1, long characterId2)
		{
			StartAnimatorEvaluation();
			_liveSkillMemberViews[0].SetupFromCharacterId(characterId1, GetScale(GetCharacterRarity(characterId1)));
			UISkillCutInMemberView[] liveSkillMemberViews = _liveSkillMemberViews;
			if ((uint)liveSkillMemberViews.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			liveSkillMemberViews[1].SetupFromCharacterId(characterId2, GetScale(GetCharacterRarity(characterId2)));
			ApplyCharacterColor(_leftColorTarget, GetCharacterColor(characterId1));
			ApplyCharacterColor(_rightColorTarget, GetCharacterColor(characterId2));
			SetupRightVideoMode(characterId2);
		}

		private void SetupRightVideoMode(long characterId)
		{
			FinishRightVideo();
			IReadOnlyList<long> movieAssetIds = _movieAssetIds;
			if (movieAssetIds == null || movieAssetIds.Count == 0 || !_memberCharacterMap.TryGetValue(characterId, out var value))
			{
				return;
			}
			IReadOnlyList<long> movieAssetIds2 = _movieAssetIds;
			int num = 0;
			while (true)
			{
				if (num >= movieAssetIds2.Count)
				{
					return;
				}
				if (_movieAssetIds[num] == value.AssetID)
				{
					break;
				}
				movieAssetIds2 = _movieAssetIds;
				num++;
			}
			if (HasMovieTrigger())
			{
				_isRightVideoMode = true;
				long assetID = value.AssetID;
				IReadOnlyDictionary<long, Vector2> faceCenterPivotMap = _faceCenterPivotMap;
				_rightVideoAssetId = assetID;
				Vector2 value2;
				Vector2? videoFaceCenterPivot;
				if (faceCenterPivotMap == null)
				{
					videoFaceCenterPivot = null;
				}
				else if (!faceCenterPivotMap.TryGetValue(value.AssetID, out value2))
				{
					videoFaceCenterPivot = null;
				}
				else
				{
					videoFaceCenterPivot = null;
					videoFaceCenterPivot = value2;
				}
				UISkillCutInMemberView[] liveSkillMemberViews = _liveSkillMemberViews;
				if ((uint)liveSkillMemberViews.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				liveSkillMemberViews[1].SetVideoFaceCenterPivot(videoFaceCenterPivot);
			}
		}

		private bool HasMovieTrigger()
		{
			if (((bool?)_hasMovieTrigger).HasValue)
			{
				return _hasMovieTrigger.Value;
			}
			bool flag;
			if (_rightAnimator.isActiveAndEnabled)
			{
				AnimatorControllerParameter[] parameters = _rightAnimator.parameters;
				int num = parameters.Length;
				if (num < 1)
				{
					flag = num > 0;
					Debug.LogWarning("[UISkillCutInView] Right側AnimatorにInMovieトリガーが無いため動画カットインを無効化します");
				}
				else
				{
					flag = num > 0;
					int num2 = 0;
					long num3 = 0L;
					while (parameters[(nint)num3].nameHash != InMovieTriggerHash)
					{
						int num4 = parameters.Length;
						if (num2 + 1 >= num4)
						{
							flag = num2 + 1 < num4;
							Debug.LogWarning("[UISkillCutInView] Right側AnimatorにInMovieトリガーが無いため動画カットインを無効化します");
							break;
						}
						ulong num5 = (uint)(num2 + 1);
						int num6 = num2 + 1;
						flag = num2 + 1 < num4;
						num2 = num6;
						num3 = (long)num5;
					}
				}
				bool? flag2 = null;
				_hasMovieTrigger = flag;
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		public void Show(int currentTimeMs)
		{
			_fadeTween?.Kill(complete: true);
			_canvasGroup.alpha = 1f;
			_phaseStartTimeMs = currentTimeMs;
			StartAnimatorEvaluation();
			_leftAnimator.Rebind();
			_leftAnimator.Update(0f);
			_leftAnimator.speed = 1f;
			_leftAnimator.SetTrigger(InTriggerHash);
			_rightAnimator.Rebind();
			_rightAnimator.Update(0f);
			_rightAnimator.speed = 1f;
			if (_isRightVideoMode)
			{
				_videoPrepareState = VideoPrepareState.Preparing;
				PrepareRightVideoAsync().Forget();
			}
			_onPlayVoice?.Invoke(0);
			_phase = Phase.LeftPlay;
		}

		private async UniTaskVoid PrepareRightVideoAsync()
		{
			UISkillCutInMemberView[] liveSkillMemberViews = _liveSkillMemberViews;
			if ((uint)liveSkillMemberViews.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			MemberCardVideoPlayer player = liveSkillMemberViews[1].GetOrCreateVideoPlayer();
			if (!(player == null))
			{
				_videoPlayer = player;
				_videoPrepareCts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
				CancellationToken token = _videoPrepareCts.Token;
				try
				{
					bool flag = await player.TryPrepareAsync(_rightVideoAssetId, MemberCardVideoPart.AnimePart2, token);
					if (token.IsCancellationRequested)
					{
						return;
					}
					if (flag)
					{
						goto IL_03b2;
					}
				}
				catch (Exception ex)
				{
					bool flag2 = ex is OperationCanceledException;
					if (!flag2)
					{
					}
					if (!flag2 && !token.IsCancellationRequested)
					{
						Debug.LogError($"[UISkillCutInView] カットイン動画の準備に失敗しました (assetId={_rightVideoAssetId})\n{ex}");
						player.Unload();
						_isRightVideoMode = false;
						_videoPrepareState = VideoPrepareState.Failed;
					}
					return;
				}
			}
			_isRightVideoMode = false;
			VideoPrepareState videoPrepareState = VideoPrepareState.Failed;
			goto IL_03de;
			IL_03b2:
			videoPrepareState = VideoPrepareState.Ready;
			IL_03de:
			_videoPrepareState = videoPrepareState;
		}

		public void ManualUpdate(int currentTimeMs)
		{
			if (_phase == Phase.Idle)
			{
				return;
			}
			if (_videoPlayer != null && (_isRightVideoMode || _videoPrepareState == VideoPrepareState.Preparing))
			{
				_videoPlayer.OnUpdate();
				UISkillCutInMemberView[] liveSkillMemberViews = _liveSkillMemberViews;
				if ((uint)liveSkillMemberViews.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				MemberCardVideoPlayer videoPlayer = _videoPlayer;
				if (videoPlayer is null)
				{
					throw new NullReferenceException();
				}
				liveSkillMemberViews[1].TickVideoTransition(videoPlayer.PlaybackClockSeconds);
			}
			switch (_phase)
			{
			case Phase.LeftPlay:
			{
				Func<bool> isVoicePlaying2 = _isVoicePlaying;
				bool flag2 = isVoicePlaying2 == null || !isVoicePlaying2();
				Animator leftAnimator = _leftAnimator;
				int phaseStartTimeMs2 = _phaseStartTimeMs;
				int shortNameHash2 = leftAnimator.GetCurrentAnimatorStateInfo(0).shortNameHash;
				if (flag2)
				{
					VideoPrepareState videoPrepareState = _videoPrepareState;
					if ((currentTimeMs - phaseStartTimeMs2 > 4999 || videoPrepareState != VideoPrepareState.Preparing) && shortNameHash2 == _leftLoopStateHash && _leftMinDisplayDuration * 1000f <= (float)(currentTimeMs - phaseStartTimeMs2))
					{
						TransitionToRight(currentTimeMs);
					}
				}
				break;
			}
			case Phase.RightPlay:
			{
				if (_isRightVideoMode)
				{
					UpdateRightPlayVideo(currentTimeMs);
					break;
				}
				Func<bool> isVoicePlaying = _isVoicePlaying;
				bool flag = isVoicePlaying == null || !isVoicePlaying();
				Animator rightAnimator = _rightAnimator;
				int phaseStartTimeMs = _phaseStartTimeMs;
				int shortNameHash = rightAnimator.GetCurrentAnimatorStateInfo(0).shortNameHash;
				if (flag && shortNameHash == _rightLoopStateHash && _RightMinDisplayDuration * 1000f <= (float)(currentTimeMs - phaseStartTimeMs))
				{
					StartRightOut();
				}
				break;
			}
			case Phase.RightOut:
			{
				AnimatorStateInfo currentAnimatorStateInfo = _rightAnimator.GetCurrentAnimatorStateInfo(0);
				int num;
				int num2;
				if (currentAnimatorStateInfo.shortNameHash != _rightOutStateHash)
				{
					if (currentAnimatorStateInfo.shortNameHash == _rightMovieOutStateHash)
					{
						_rightOutEntered = true;
						float normalizedTime = currentAnimatorStateInfo.normalizedTime;
						num = ((normalizedTime >= 1f) ? 1 : 0) & 1;
						num2 = 0;
					}
					else
					{
						num2 = 1;
						num = 0;
					}
				}
				else
				{
					_rightOutEntered = true;
					float normalizedTime = currentAnimatorStateInfo.normalizedTime;
					num = ((normalizedTime >= 1f) ? 1 : 0) & 1;
					num2 = 0;
				}
				if (((_rightOutEntered ? num2 : 0) | num) != 0)
				{
					Complete();
				}
				break;
			}
			}
		}

		private void TransitionToRight(int currentTimeMs)
		{
			_leftAnimator.SetTrigger(OutTriggerHash);
			if (_isRightVideoMode && _videoPrepareState == VideoPrepareState.Ready)
			{
				double partDuration = _videoPlayer.GetPartDuration(MemberCardVideoPart.AnimePart2);
				double partDuration2 = _videoPlayer.GetPartDuration(MemberCardVideoPart.Live2DIn);
				Animator rightAnimator = _rightAnimator;
				int videoWatchdogLimitMs;
				if ((partDuration + partDuration2) * 1000.0 == double.PositiveInfinity)
				{
					videoWatchdogLimitMs = -2147478648;
				}
				else
				{
					double num = (partDuration + partDuration2) * 1000.0;
					videoWatchdogLimitMs = ((num == num) ? ((!(num < 2147483648.0)) ? int.MaxValue : ((num > -2147483648.0) ? ((int)num) : int.MinValue)) : 0) + 5000;
				}
				_videoWatchdogLimitMs = videoWatchdogLimitMs;
				rightAnimator.SetTrigger(InMovieTriggerHash);
				_videoPlayer.Play();
				UISkillCutInMemberView[] liveSkillMemberViews = _liveSkillMemberViews;
				if ((uint)liveSkillMemberViews.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				liveSkillMemberViews[1].SetVideoVisible(visible: true);
				UISkillCutInMemberView[] liveSkillMemberViews2 = _liveSkillMemberViews;
				if ((uint)liveSkillMemberViews2.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				MemberCardVideoPlayer videoPlayer = _videoPlayer;
				if (videoPlayer is null)
				{
					throw new NullReferenceException();
				}
				liveSkillMemberViews2[1].ScheduleVideoTransition(videoPlayer.GetPartStartTime(MemberCardVideoPart.Live2DIn));
			}
			else
			{
				FinishRightVideo();
				_rightAnimator.SetTrigger(InTriggerHash);
			}
			_onPlayVoice?.Invoke(1);
			_phaseStartTimeMs = currentTimeMs;
			_phase = Phase.RightPlay;
		}

		private void UpdateRightPlayVideo(int currentTimeMs)
		{
			MemberCardVideoPart currentPart;
			Func<bool> isVoicePlaying;
			if (!(_videoPlayer == null))
			{
				if (_videoPlayer.IsError())
				{
					FinishRightVideo();
				}
				else
				{
					currentPart = _videoPlayer.CurrentPart;
					if (currentPart != MemberCardVideoPart.Live2DLoop)
					{
						int phaseStartTimeMs = _phaseStartTimeMs;
						if (_videoWatchdogLimitMs >= currentTimeMs - phaseStartTimeMs)
						{
							isVoicePlaying = _isVoicePlaying;
							if (isVoicePlaying != null)
							{
								goto IL_013e;
							}
							return;
						}
						Debug.LogWarning("[UISkillCutInView] カットイン動画の進行が停滞したため静止画に戻して退場します");
						FinishRightVideo();
					}
					else
					{
						isVoicePlaying = _isVoicePlaying;
						if (isVoicePlaying != null)
						{
							goto IL_013e;
						}
					}
				}
				StartRightOut();
			}
			else
			{
				FinishRightVideo();
				StartRightOut();
			}
			return;
			IL_013e:
			bool flag = isVoicePlaying();
			if (currentPart == MemberCardVideoPart.Live2DLoop && !flag)
			{
				StartRightOut();
			}
		}

		private void StartRightOut()
		{
			_rightAnimator.SetTrigger(OutTriggerHash);
			_rightOutEntered = false;
			_phase = Phase.RightOut;
		}

		private void Complete()
		{
			CanvasGroup canvasGroup = _canvasGroup;
			_phase = Phase.Idle;
			canvasGroup.alpha = 0f;
			FinishRightVideo();
			StopAnimatorEvaluation();
		}

		private void StopAnimatorEvaluation()
		{
			_leftAnimator.enabled = false;
			_rightAnimator.enabled = false;
		}

		private void StartAnimatorEvaluation()
		{
			_leftAnimator.enabled = true;
			_rightAnimator.enabled = true;
		}

		private void FinishRightVideo()
		{
			CancelVideoPrepare();
			if (_videoPlayer != null)
			{
				_videoPlayer.Unload();
				UISkillCutInMemberView[] liveSkillMemberViews = _liveSkillMemberViews;
				if ((uint)liveSkillMemberViews.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				liveSkillMemberViews[1].SetVideoVisible(visible: false);
				UISkillCutInMemberView[] liveSkillMemberViews2 = _liveSkillMemberViews;
				if ((uint)liveSkillMemberViews2.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				liveSkillMemberViews2[1].ResetVideoTransition();
				_videoPlayer = null;
			}
			_isRightVideoMode = false;
			_rightVideoAssetId = 0L;
			_videoPrepareState = VideoPrepareState.None;
		}

		private void CancelVideoPrepare()
		{
			CancellationTokenSource videoPrepareCts = _videoPrepareCts;
			if (videoPrepareCts != null)
			{
				videoPrepareCts.Cancel();
				_videoPrepareCts.Dispose();
				_videoPrepareCts = null;
			}
		}

		private void ApplyCharacterColor(CutInColorTarget target, Color color)
		{
			target._cutinMaskImage.color = color;
			ParticleSystem[] glitterParticles = target._glitterParticles;
			if (glitterParticles.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					ParticleSystem.MainModule main = glitterParticles[(nint)num].main;
					main.startColor = color;
					if (num2 + 1 >= glitterParticles.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			Image[] shootingStarImages = target._shootingStarImages;
			if (shootingStarImages.Length < 1)
			{
				return;
			}
			long num3 = 0L;
			int num4 = 0;
			while (true)
			{
				shootingStarImages[(nint)num3].color = color;
				if (num4 + 1 >= shootingStarImages.Length)
				{
					break;
				}
				num3++;
				num4++;
			}
		}

		private Color GetCharacterColor(long characterId)
		{
			float a;
			float b2;
			float g2;
			float r2;
			if (_characterDataDictionary.TryGetValue(characterId, out var value))
			{
				Color mainColor = value.MainColor;
				float r = mainColor.r;
				float g = mainColor.g;
				float b = mainColor.b;
				a = mainColor.a;
				b2 = b;
				g2 = g;
				r2 = r;
			}
			else
			{
				Debug.LogError($"Character ID {characterId} not found in character data.");
				r2 = 1f;
				g2 = 1f;
				b2 = 1f;
				a = 1f;
			}
			return new Color
			{
				r = r2,
				g = g2,
				b = b2,
				a = a
			};
		}

		private MemberRarity GetCharacterRarity(long characterId)
		{
			if (_memberCharacterMap.TryGetValue(characterId, out var value))
			{
				return value.Rarity;
			}
			Debug.LogError($"Character ID {characterId} not found in member data.");
			return MemberRarity.None;
		}

		public bool IsPlaying()
		{
			return _phase != Phase.Idle;
		}

		public void StateInitialize()
		{
			_fadeTween?.Kill();
			_fadeTween = null;
			_leftAnimator.speed = 1f;
			_rightAnimator.speed = 1f;
			_canvasGroup.alpha = 0f;
			_phase = Phase.Idle;
			FinishRightVideo();
			StopAnimatorEvaluation();
		}

		public void Pause()
		{
			_fadeTween?.Kill(complete: true);
			_leftAnimator.speed = 0f;
			_rightAnimator.speed = 0f;
			_videoPlayer?.SetPaused(paused: true);
			UISkillCutInMemberView[] liveSkillMemberViews = _liveSkillMemberViews;
			if (liveSkillMemberViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveSkillMemberViews[(nint)num].Pause();
				if (num2 + 1 >= liveSkillMemberViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void Resume()
		{
			_leftAnimator.speed = 1f;
			_rightAnimator.speed = 1f;
			_videoPlayer?.SetPaused(paused: false);
			UISkillCutInMemberView[] liveSkillMemberViews = _liveSkillMemberViews;
			if (liveSkillMemberViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveSkillMemberViews[(nint)num].Resume();
				if (num2 + 1 >= liveSkillMemberViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void Cancel()
		{
			Animator leftAnimator = _leftAnimator;
			_phase = Phase.Idle;
			leftAnimator.speed = 0f;
			_rightAnimator.speed = 0f;
			_fadeTween?.Kill(complete: true);
			_fadeTween = _canvasGroup.DOFade(0f, _fadeDuration);
			FinishRightVideo();
		}

		private float GetScale(MemberRarity rarity)
		{
			Span<SizeParam> span = _sizeParams.AsSpan();
			if (span.Length >= 1)
			{
				int num = span.Length;
				int num2 = 0;
				while (true)
				{
					SizeParam sizeParam = span[num2];
					if (sizeParam.Rarity != rarity)
					{
						if (num == 1)
						{
							break;
						}
						num2++;
						num += -1;
						continue;
					}
					return sizeParam.Size;
				}
			}
			Debug.LogError("SizeParam is not set for rarity: " + rarity);
			return 1f;
		}
	}
}

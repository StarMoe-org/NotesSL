using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Skill;
using App.Master;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Fwk;
using Fwk.Generic;

namespace App.Live
{
	public class SoloLiveRetryStateNode : LiveStateNodeBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CInitializeViewAsync_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public SoloLiveRetryStateNode _003C_003E4__this;

			internal UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				SoloLiveRetryStateNode soloLiveRetryStateNode;
				try
				{
					int num = _003C_003E1__state;
					soloLiveRetryStateNode = _003C_003E4__this;
					UniTask.Awaiter awaiter2;
					if (num != 0)
					{
						UniTask task = soloLiveRetryStateNode._property.LiveViewPresenter.RestartAsync(CancellationToken.None);
						if (task.Status == UniTaskStatus.Pending)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = new UniTask.Awaiter(in task);
							UniTask.Awaiter awaiter = new UniTask.Awaiter(in task);
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						awaiter2 = new UniTask.Awaiter(in task);
					}
					else
					{
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
					}
					awaiter2.GetResult();
					if (soloLiveRetryStateNode == null)
					{
						throw new NullReferenceException();
					}
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				soloLiveRetryStateNode._isViewInitialized = true;
				_003C_003Et__builder.SetResult();
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private bool _isViewInitialized;

		private bool _isChallengeAssistRetry;

		public SoloLiveRetryStateNode(LiveStateProperty property)
			: base(property)
		{
		}

		public override void Enter(IFiniteStateMachine finiteStateMachine, IStateTransitionParam param)
		{
			_isViewInitialized = false;
			bool isChallengeAssistRetry = param != null && param is ChallengeAssistRetryParam;
			LiveStateProperty property = _property;
			LiveEntryPoint.SoloLiveRetried?.Invoke();
			_isChallengeAssistRetry = isChallengeAssistRetry;
			LiveExecutor liveExecutor = property.LiveExecutor;
			LiveSoundPlayer liveSoundPlayer = property.LiveSoundPlayer;
			if (liveExecutor != null)
			{
				AssistLiveExecutor assistLiveExecutor;
				int level;
				int point;
				if (!(liveExecutor is AssistLiveExecutor))
				{
					if (liveSoundPlayer == null)
					{
						throw new NullReferenceException();
					}
					assistLiveExecutor = null;
					level = 0;
					point = 0;
				}
				else
				{
					assistLiveExecutor = liveExecutor as AssistLiveExecutor;
					level = assistLiveExecutor.CurrentAssistLevel;
					point = assistLiveExecutor.CurrentAssistPoint;
				}
				IReadOnlyLiveBootData bootData = property.BootData;
				liveSoundPlayer.StopMusic();
				liveExecutor.FinishLive();
				int num = LiveRandom.GenerateAndSetSeed();
				IMemberDataContainer memberDataContainer = SoloLiveDataSetupNode.CreateMemberDataContainerStatic(bootData);
				ISkillDataContainer skillDataContainer = SoloLiveDataSetupNode.CreateSkillDataContainerStatic(memberDataContainer);
				ILiveDataContainer liveDataContainer = _property.LiveDataContainer;
				LiveDataContainer liveDataContainer2 = liveDataContainer as LiveDataContainer;
				if (liveDataContainer != null)
				{
					bool flag = liveDataContainer is LiveDataContainer;
					if (!flag)
					{
						throw new InvalidCastException();
					}
					if (!flag)
					{
						throw new InvalidCastException();
					}
				}
				LiveDataSetupNodeBase.PopulateLiveDataContainer(liveDataContainer2, memberDataContainer, skillDataContainer);
				ILiveDataContainer liveDataContainer3 = _property.LiveDataContainer;
				IMemberDataContainer memberDataContainer2 = liveDataContainer3.MemberDataContainer;
				IReadOnlyLiveMusicScore useMusicScore = _property.UseMusicScore;
				liveExecutor.Initialize(bootData.Gameplay.LiveSettings, bootData.Gameplay.LiveScoreSettings, useMusicScore, memberDataContainer2.SelfDeckTotalPower, bootData.Gameplay.AssistLiveSettings, SingletonBase<MasterLoader>.Instance.GetComboScoreBonusMasterTable());
				if (liveExecutor is AssistLiveExecutor)
				{
					assistLiveExecutor.OverrideCurrentAssistLevelAndPoint(level, point);
				}
				liveSoundPlayer.Initialize(useMusicScore.NoteLineDictionary, bootData.Sound.SoundEffectSet, liveDataContainer3);
				_property.InitializeGekisouController();
				ILiveInputProvider liveInputProvider = LiveInputProviderFactory.CreateScreenTouchInputProvider(_property);
				_property.SetLiveInputProvider(liveInputProvider);
				LiveTrackingLogger.Retry();
				LiveTrackingLogger.SetLiveUniqueId(UuidV7Generator.NewUuidV7().ToString());
				InitializeViewAsync().Forget();
				return;
			}
			liveSoundPlayer.StopMusic();
			throw new NullReferenceException();
		}

		[AsyncStateMachine(typeof(_003CInitializeViewAsync_003Ed__4))]
		private UniTaskVoid InitializeViewAsync()
		{
			_003CInitializeViewAsync_003Ed__4 stateMachine = default;
			stateMachine._003C_003Et__builder = default;
			stateMachine._003C_003E4__this = this;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return default;
		}

		public override void Exit(IFiniteStateMachine finiteStateMachine)
		{
		}

		public override void Update(IFiniteStateMachine finiteStateMachine, float deltaTime)
		{
			if (_isViewInitialized)
			{
				if (_isChallengeAssistRetry)
				{
					finiteStateMachine.ChangeState<SoloLiveChallengeAssistToastStateNode>();
				}
				else
				{
					finiteStateMachine.ChangeState<SoloLiveStartStateNode>();
				}
			}
		}
	}
}

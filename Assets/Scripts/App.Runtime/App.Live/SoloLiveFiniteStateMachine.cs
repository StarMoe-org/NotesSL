using System;
using System.Collections.Generic;
using App.Live.Presenter;
using App.LiveBase;
using App.LiveLogic;
using Fwk;

namespace App.Live
{
	[Serializable]
	public class SoloLiveFiniteStateMachine : LiveFiniteStateMachine
	{
		private readonly Type _initState = typeof(EmptyStateNode);

		private LiveStateNodeBase _currentLiveStateNode;

		public SoloLiveFiniteStateMachine(IReadOnlyLiveBootData bootData, LiveViewPresenter liveViewPresenter, LiveExecutor liveExecutor, LiveSoundPlayer liveSoundPlayer, Action<IReadOnlyLiveResult> onCompleteLive, Action<LiveMode, SoloLiveMode> onForceFinishLive, LiveLogRecorderContainer liveLogRecorderContainer, float playSpeed)
		{
			LiveDataContainer liveDataContainer = new LiveDataContainer();
			LiveStateProperty property = LiveStateProperty.CreateSoloLiveStateProperty(bootData, liveExecutor, liveSoundPlayer, liveViewPresenter, liveLogRecorderContainer, liveDataContainer);
			List<IStateNode> list = new List<IStateNode>
			{
				new EmptyStateNode(),
				new LiveEntryStateNode(property),
				new SoloLiveDataSetupNode(property, liveDataContainer),
				new SoloLiveResourceLoadStateNode(property),
				new SoloLiveInitializeStateNode(property),
				new SoloLiveStartStateNode(property, playSpeed),
				new SoloLivePlayingStateNode(property, playSpeed),
				new SoloGekisouLivePlayingStateNode(property, playSpeed)
			};
			list.Add(new SoloLiveCompleteStateNode(property, onCompleteLive));
			list.Add(new SoloLivePauseStateNode(property));
			list.Add(new SoloLiveRetryStateNode(property));
			list.Add(new SoloLiveChallengeAssistToastStateNode(property));
			list.Add(new SoloLiveForceFinishStateNode(property, () =>
			{
				IReadOnlyLiveBootData readOnlyLiveBootData = bootData;
				onForceFinishLive(LiveMode.Solo, readOnlyLiveBootData.Gameplay.LivePlaySettings.SoloLiveMode);
			}));
			list.Add(new MusicStartAnimationStateNode(property));
			list.Add(new SoloLiveFinishDirectionStateNode(property));
			ILiveDebugStateProvider stateProvider = LiveDebugServiceLocator.StateProvider;
			if (stateProvider != null)
			{
				list.Add(stateProvider.CreateBootDebugStateNode(property, (LiveMode mode) =>
				{
					IReadOnlyLiveBootData readOnlyLiveBootData = bootData;
					onForceFinishLive(mode, readOnlyLiveBootData.Gameplay.LivePlaySettings.SoloLiveMode);
				}));
			}
			base.Initialize(_initState, list.ToArray());
		}

		public override void Shutdown()
		{
			ChangeStateImmediate(typeof(SoloLiveForceFinishStateNode));
			base.Shutdown();
		}

		public override void Execute()
		{
			ChangeStateInternal(typeof(LiveEntryStateNode));
		}

		protected override void OnTransitionState(IStateNode stateNode)
		{
			_currentLiveStateNode = null;
			if (stateNode != null)
			{
				_currentLiveStateNode = stateNode as LiveStateNodeBase;
				if (stateNode is LiveStateNodeBase)
				{
					LiveStateNodeBase liveStateNodeBase = stateNode as LiveStateNodeBase;
				}
			}
			else
			{
				_currentLiveStateNode = null;
			}
		}

		public override void OnApplicationPause(bool pauseStatus)
		{
			_currentLiveStateNode?.PauseApplication(pauseStatus);
		}

		public override void OnBackKeyTapped()
		{
			_currentLiveStateNode?.BackKeyTapped();
		}
	}
}

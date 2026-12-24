using App.Local;
using Fwk;
using Fwk.Generic;
using Fwk.Sound;

namespace App.Live
{
	public class LiveEntryStateNode : LiveStateNodeBase
	{
		public LiveEntryStateNode(LiveStateProperty property)
			: base(property)
		{
		}

		public override void Enter(IFiniteStateMachine finiteStateMachine, IStateTransitionParam param)
		{
			ExecuteEnter(finiteStateMachine);
		}

		public override void Exit(IFiniteStateMachine finiteStateMachine)
		{
		}

		public override void Update(IFiniteStateMachine finiteStateMachine, float deltaTime)
		{
		}

		private void ExecuteEnter(IFiniteStateMachine finiteStateMachine)
		{
			LocalCacheData cache = SingletonBase<LocalData>.Instance.Cache;
			LiveDebugServiceLocator.Service.SetEnableTapDetailLog(cache.DetailInputLog);
			ILiveDebugStateProvider stateProvider = LiveDebugServiceLocator.StateProvider;
			if (stateProvider != null && LiveDebugServiceLocator.Config.IsVisibleLiveEdit())
			{
				finiteStateMachine.ChangeState(stateProvider.BootDebugStateNodeType);
				return;
			}
			SingletonBehaviour<SoundManager>.Instance.StopAll(SoundCategory.Bgm, fadeOut: true);
			IReadOnlyLiveBootData bootData = LiveDataCreator.CreateBootData();
			_property.SetBootData(bootData);
			finiteStateMachine.ChangeState<SoloLiveDataSetupNode>();
		}
	}
}

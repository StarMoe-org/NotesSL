using Fwk;

namespace App.Live
{
	public class SoloLiveFinishDirectionStateNode : LiveStateNodeBase
	{
		private IFiniteStateMachine _finiteStateMachine;

		public SoloLiveFinishDirectionStateNode(LiveStateProperty property)
			: base(property)
		{
		}

		public override void Enter(IFiniteStateMachine finiteStateMachine, IStateTransitionParam param)
		{
			_finiteStateMachine = finiteStateMachine;
			_property.LiveExecutor.FinishLive();
			_finiteStateMachine.ChangeState<SoloLiveCompleteStateNode>();
		}
	}
}

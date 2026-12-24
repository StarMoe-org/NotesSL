using System;
using Fwk;

namespace App.Live
{
	public class SoloLiveForceFinishStateNode : LiveStateNodeBase
	{
		private readonly Action _onFinishLive;

		public SoloLiveForceFinishStateNode(LiveStateProperty property, Action onFinishLive)
			: base(property)
		{
			_onFinishLive = onFinishLive;
		}

		public override void Enter(IFiniteStateMachine finiteStateMachine, IStateTransitionParam param)
		{
			_property.LiveSoundPlayer.StopLongLineSe();
			_property.LiveExecutor.FinishLive();
			_onFinishLive?.Invoke();
		}
	}
}

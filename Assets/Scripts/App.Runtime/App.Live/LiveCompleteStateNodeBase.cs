using System;
using Fwk;

namespace App.Live
{
	public abstract class LiveCompleteStateNodeBase : LiveStateNodeBase
	{
		private readonly Action<IReadOnlyLiveResult> _onComplete;

		protected LiveCompleteStateNodeBase(LiveStateProperty property, Action<IReadOnlyLiveResult> onComplete)
			: base(property)
		{
			_onComplete = onComplete;
		}

		public sealed override void Enter(IFiniteStateMachine finiteStateMachine, IStateTransitionParam param)
		{
			_property.LiveSoundPlayer.StopFinishCheer();
			_property.LiveExecutor.FinishLive();
			OnEnter();
			IReadOnlyLiveResult obj = CreateLiveResult();
			_onComplete?.Invoke(obj);
		}

		protected virtual void OnEnter()
		{
		}

		protected abstract IReadOnlyLiveResult CreateLiveResult();
	}
}

using System;

namespace Fwk
{
	public interface IFiniteStateMachine
	{
		void ChangeState<T>(IStateTransitionParam param = null) where T : IStateNode;

		void ChangeState(Type nextStateType, IStateTransitionParam param = null);

		void ChangeStateImmediate<T>(IStateTransitionParam param = null) where T : IStateNode;
	}
}

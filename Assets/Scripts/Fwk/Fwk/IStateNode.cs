using System;

namespace Fwk
{
	public interface IStateNode : IDisposable
	{
		void Enter(IFiniteStateMachine finiteStateMachine, IStateTransitionParam param);

		void Exit(IFiniteStateMachine finiteStateMachine);

		void Update(IFiniteStateMachine finiteStateMachine, float deltaTime);

		void LateUpdate(IFiniteStateMachine finiteStateMachine, float deltaTime);
	}
}

using System;
using Fwk;

namespace App.Live
{
	public class EmptyStateNode : IStateNode, IDisposable
	{
		public void Enter(IFiniteStateMachine finiteStateMachine, IStateTransitionParam param)
		{
		}

		public void Exit(IFiniteStateMachine finiteStateMachine)
		{
		}

		public void Update(IFiniteStateMachine finiteStateMachine, float deltaTime)
		{
		}

		public void LateUpdate(IFiniteStateMachine finiteStateMachine, float deltaTime)
		{
		}

		public void Dispose()
		{
		}
	}
}

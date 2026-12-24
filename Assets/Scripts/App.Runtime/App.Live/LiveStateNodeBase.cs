using System;
using Fwk;

namespace App.Live
{
	[Serializable]
	public abstract class LiveStateNodeBase : IStateNode, IDisposable
	{
		protected LiveStateProperty _property;

		protected LiveStateNodeBase(LiveStateProperty property)
		{
			_property = property;
			BindEvent();
		}

		protected virtual void BindEvent()
		{
		}

		public virtual void Enter(IFiniteStateMachine finiteStateMachine, IStateTransitionParam param)
		{
		}

		public virtual void Exit(IFiniteStateMachine finiteStateMachine)
		{
		}

		public virtual void Update(IFiniteStateMachine finiteStateMachine, float deltaTime)
		{
		}

		public virtual void LateUpdate(IFiniteStateMachine finiteStateMachine, float deltaTime)
		{
		}

		protected void UpdateBackgroundOnly(float deltaTime)
		{
			_property.LiveViewPresenter.BackgroundViewPresenter.ManualUpdate(deltaTime, null);
		}

		public virtual void Dispose()
		{
		}

		public void PauseApplication(bool pauseStatus)
		{
			OnApplicationPause(pauseStatus);
		}

		protected virtual void OnApplicationPause(bool pauseStatus)
		{
		}

		public void BackKeyTapped()
		{
			OnBackKeyTapped();
		}

		protected virtual void OnBackKeyTapped()
		{
		}
	}
}

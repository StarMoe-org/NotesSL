using System;
using Fwk;

namespace App.Live
{
	[Serializable]
	public abstract class LiveFiniteStateMachine : FiniteStateMachine
	{
		public abstract void Execute();

		public abstract void OnApplicationPause(bool pauseStatus);

		public abstract void OnBackKeyTapped();
	}
}

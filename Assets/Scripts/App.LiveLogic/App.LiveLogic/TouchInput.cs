using System;
using FTLiveSimulator;

namespace App.LiveLogic
{
	[Serializable]
	public struct TouchInput
	{
		public int Index;

		public float Lane;

		public InputState State;

		public int InputTimeMs;
	}
}

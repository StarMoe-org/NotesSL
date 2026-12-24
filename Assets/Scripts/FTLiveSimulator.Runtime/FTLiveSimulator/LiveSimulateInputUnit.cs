using System.Runtime.CompilerServices;
using UnityEngine;

namespace FTLiveSimulator
{
	public class LiveSimulateInputUnit
	{
		[CompilerGenerated]
		private Vector2 ScreenPosition__BackingField;

		public int UnitIndex { get; }

		public InputState InputState { get; set; }

		public Vector2 ScreenPosition
		{
			[CompilerGenerated]
			get
			{
				throw null;
			}
			[CompilerGenerated]
			set
			{
				ScreenPosition__BackingField = value;
			}
		}

		public float Lane { get; set; }

		public int InputTimeMs { get; set; }

		public int FingerIndex { get; set; }

		public LiveSimulateInputUnit(int inputIndex)
		{
			UnitIndex = inputIndex;
		}

		public void Clear()
		{
			InputState = InputState.None;
			Vector2 zero = Vector2.zero;
			Lane = -1f;
			InputTimeMs = -1;
			FingerIndex = -1;
			ScreenPosition = zero;
		}
	}
}

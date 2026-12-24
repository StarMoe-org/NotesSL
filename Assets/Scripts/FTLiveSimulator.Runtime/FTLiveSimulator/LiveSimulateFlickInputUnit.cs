using System.Runtime.CompilerServices;
using UnityEngine;

namespace FTLiveSimulator
{
	public class LiveSimulateFlickInputUnit
	{
		[CompilerGenerated]
		private int FingerIndex__BackingField;

		public int InputUnitIndex { get; set; }

		public bool IsFlickedCurrentFrame { get; set; }

		public Vector2 MoveVector { get; set; }

		public float BeginLane { get; set; }

		public int FingerIndex
		{
			[CompilerGenerated]
			get
			{
				throw null;
			}
			[CompilerGenerated]
			set
			{
				FingerIndex__BackingField = value;
			}
		}

		public LiveSimulateFlickInputUnit(int inputUnitIndex)
		{
			InputUnitIndex = inputUnitIndex;
		}

		public void Clear()
		{
			IsFlickedCurrentFrame = false;
			MoveVector = Vector2.zero;
			BeginLane = -1f;
			FingerIndex = -1;
		}
	}
}

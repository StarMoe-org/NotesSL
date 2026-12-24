using System;
using UnityEngine;

namespace App.LiveLogic
{
	[Serializable]
	public struct FlickInput
	{
		public int Index;

		public float BeginLane;

		public Vector2 MoveVector;

		public int InputTimeMs;
	}
}

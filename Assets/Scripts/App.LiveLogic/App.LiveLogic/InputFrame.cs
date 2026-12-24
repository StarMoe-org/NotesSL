using System;

namespace App.LiveLogic
{
	[Serializable]
	public struct InputFrame
	{
		public int MusicTimeMs;

		public TouchInput[] Touches;

		public FlickInput[] Flicks;

		public int TouchCount;

		public int FlickCount;
	}
}

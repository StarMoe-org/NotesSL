using System;

namespace FTLiveSimulator
{
	public sealed class DefaultCallChangeEvent : CallChangeEvent
	{
		private static readonly float[] DefaultTimes;

		private static readonly MusicScorePosition Start;

		public DefaultCallChangeEvent()
			: base(rhythms: DefaultTimes, position: Start)
		{
		}

		static DefaultCallChangeEvent()
		{
			float[] array = new float[2];
			int num = array.Length;
			array[0] = 0.25f;
			if (num == 1)
			{
				throw new IndexOutOfRangeException();
			}
			DefaultTimes = array;
			array[1] = 0.75f;
			Start = new MusicScorePosition();
		}
	}
}

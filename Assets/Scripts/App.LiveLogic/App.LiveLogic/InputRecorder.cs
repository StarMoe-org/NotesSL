using System;
using System.Diagnostics;
using FTLiveSimulator;
using UnityEngine;

namespace App.LiveLogic
{
	public class InputRecorder
	{
		private readonly string _musicId;

		private readonly string _difficulty;

		private readonly int _maxTouchCount;

		private InputFrame[] _frames;

		private int _capacity;

		public InputRecorder(string musicId, string difficulty, int maxTouchCount, int initialCapacity = 1000)
		{
			_musicId = musicId;
			_difficulty = difficulty;
			_maxTouchCount = maxTouchCount;
			_capacity = initialCapacity;
			_frames = new InputFrame[initialCapacity];
			if (_capacity < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				InputFrame[] frames = _frames;
				if (frames == null)
				{
					throw new NullReferenceException();
				}
				TouchInput[] touches = new TouchInput[maxTouchCount];
				frames[(nint)num].Touches = touches;
				InputFrame[] frames2 = _frames;
				if (frames2 == null)
				{
					throw new NullReferenceException();
				}
				FlickInput[] flicks = new FlickInput[maxTouchCount];
				frames2[(nint)num].Flicks = flicks;
				if (num + 1L >= _capacity)
				{
					break;
				}
				num++;
			}
		}
	}
}

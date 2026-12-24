using System;
using UnityEngine;

namespace FTLiveSimulator
{
	[Serializable]
	public class MusicScorePosition : IReadOnlyMusicScorePosition
	{
		[SerializeField]
		private int _bar;

		[SerializeField]
		private int _rhythm;

		[SerializeField]
		private int _rhythmicUnit;

		[SerializeField]
		private float _barProgress;

		[SerializeField]
		private int _timeMillSeconds;

		public int Bar => _bar;

		public int Rhythm => _rhythm;

		public int RhythmicUnit => _rhythmicUnit;

		public float BarProgress => _barProgress;

		public int TimeMs
		{
			get
			{
				return _timeMillSeconds;
			}
			set
			{
				_timeMillSeconds = value;
			}
		}

		public MusicScorePosition()
		{
		}

		public MusicScorePosition(INoteInfoData noteInfoData, int timeMillSeconds)
		{
			_bar = noteInfoData.Bar;
			_rhythm = noteInfoData.Rhythm;
			_rhythmicUnit = noteInfoData.RhythmicUnit;
			float barProgress = noteInfoData.BarProgress;
			_timeMillSeconds = timeMillSeconds;
			_barProgress = barProgress;
		}

		public void Copy(IReadOnlyMusicScorePosition position)
		{
			_bar = position.Bar;
			_rhythm = position.Rhythm;
			_rhythmicUnit = position.RhythmicUnit;
			_barProgress = position.BarProgress;
			_timeMillSeconds = position.TimeMs;
		}

		public void Apply(int bar, int rhythm, int rhythmicUnit, float barProgress, int timeMillSeconds)
		{
			_bar = bar;
			_rhythm = rhythm;
			_rhythmicUnit = rhythmicUnit;
			_barProgress = barProgress;
			_timeMillSeconds = timeMillSeconds;
		}

		public override string ToString()
		{
			object[] array = new object[5] { _bar, null, null, null, null };
			object obj = _rhythm;
			if (obj != null && !(obj is object))
			{
				throw new ArrayTypeMismatchException();
			}
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = obj;
			array[2] = _rhythmicUnit;
			object obj2 = _barProgress;
			if (obj2 != null && !(obj2 is object))
			{
				throw new ArrayTypeMismatchException();
			}
			if ((uint)array.Length >> 2 << 2 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[3] = obj2;
			object obj3 = _timeMillSeconds;
			if (obj3 != null)
			{
				array[4] = obj3;
				return string.Format("小節:{0} 拍子:{1} 拍:{2} 小節進行度:{3} 時間:{4}", array);
			}
			array[4] = obj3;
			return string.Format("小節:{0} 拍子:{1} 拍:{2} 小節進行度:{3} 時間:{4}", array);
		}
	}
}

using System;
using System.Collections.Generic;
using App.LiveLogic.Gekisou;

namespace App.LiveLogic.Skill
{
	public sealed class GekisouJustIntervalChecker : ISkillConditionChecker
	{
		private readonly Func<IReadOnlyGekisouFrameResult?> _gekisouFrameResultGetter;

		private readonly int _interval;

		private int _prevCheckJustCount;

		public bool IsOverrideTimeMs { get; private set; }

		public int OverrideTimeMs { get; private set; }

		public GekisouJustIntervalChecker(Func<IReadOnlyGekisouFrameResult?> gekisouFrameResultGetter, IReadOnlyList<int> conditionValues)
		{
			_gekisouFrameResultGetter = gekisouFrameResultGetter;
			_interval = conditionValues[0];
		}

		public bool Check(out int hitCount)
		{
			hitCount = 0;
			int interval = _interval;
			IsOverrideTimeMs = false;
			if (interval >= 1)
			{
				IReadOnlyGekisouFrameResult readOnlyGekisouFrameResult = _gekisouFrameResultGetter();
				if (readOnlyGekisouFrameResult == null)
				{
					return false;
				}
				int currentPlayingGekisouRangeIndex = readOnlyGekisouFrameResult.CurrentPlayingGekisouRangeIndex;
				if ((uint)currentPlayingGekisouRangeIndex >> 31 << 31 != 0)
				{
					return false;
				}
				IReadOnlyGekisouRangeState gekisouRangeState = readOnlyGekisouFrameResult.GetGekisouRangeState(currentPlayingGekisouRangeIndex);
				int justJudgedNoteCount = gekisouRangeState.JustJudgedNoteCount;
				if (justJudgedNoteCount > 0)
				{
					int prevCheckJustCount = _prevCheckJustCount;
					if (justJudgedNoteCount == prevCheckJustCount)
					{
						return false;
					}
					if (justJudgedNoteCount < prevCheckJustCount)
					{
						_prevCheckJustCount = justJudgedNoteCount;
						return false;
					}
					int interval2 = _interval;
					_prevCheckJustCount = justJudgedNoteCount;
					int num = justJudgedNoteCount;
					int num2 = interval2;
					int num3 = num;
					uint num4 = num2 switch
					{
						0 => 0u, 
						-1 => (uint)(-num3), 
						_ => (uint)(num3 / num2), 
					};
					int num5 = prevCheckJustCount;
					int num6 = interval2;
					int num7 = num5;
					if ((int)num4 - num6 switch
					{
						0 => 0, 
						-1 => -num7, 
						_ => num7 / num6, 
					} < 1)
					{
						return false;
					}
					int num8 = justJudgedNoteCount;
					int num9 = interval2;
					int num10 = num8;
					uint num11 = num9 switch
					{
						0 => 0u, 
						-1 => (uint)(-num10), 
						_ => (uint)(num10 / num9), 
					};
					int num12 = prevCheckJustCount;
					int num13 = interval2;
					int num14 = num12;
					hitCount = (int)num11 - num13 switch
					{
						0 => 0, 
						-1 => -num14, 
						_ => num14 / num13, 
					};
					if ((uint)gekisouRangeState.LastJustJudgedNoteTimeMs >> 31 << 31 != 0)
					{
						return true;
					}
					IsOverrideTimeMs = true;
					OverrideTimeMs = gekisouRangeState.LastJustJudgedNoteTimeMs;
					return true;
				}
				_prevCheckJustCount = 0;
				return false;
			}
			return false;
		}

		public void Reset()
		{
			_prevCheckJustCount = 0;
			IsOverrideTimeMs = false;
			OverrideTimeMs = 0;
		}
	}
}

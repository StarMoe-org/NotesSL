using System;
using System.Collections.Generic;
using App.LiveLogic.Gekisou;

namespace App.LiveLogic.Skill
{
	public sealed class GekisouJustJudgementCountGreaterEqualTrigger : ISkillConditionChecker
	{
		private readonly Func<IReadOnlyGekisouFrameResult?> _gekisouFrameResultGetter;

		private readonly int _threshold;

		private int _lastRawJudgementCount;

		private int _lastRangeIndex = -1;

		public bool IsOverrideTimeMs { get; private set; }

		public int OverrideTimeMs { get; private set; }

		public GekisouJustJudgementCountGreaterEqualTrigger(Func<IReadOnlyGekisouFrameResult?> gekisouFrameResultGetter, IReadOnlyList<int> conditionValues)
		{
			_gekisouFrameResultGetter = gekisouFrameResultGetter;
			_threshold = conditionValues[0];
		}

		public bool Check(out int hitCount)
		{
			hitCount = 0;
			int threshold = _threshold;
			IsOverrideTimeMs = false;
			if (threshold >= 1)
			{
				IReadOnlyGekisouFrameResult readOnlyGekisouFrameResult = _gekisouFrameResultGetter();
				if (readOnlyGekisouFrameResult != null)
				{
					int currentPlayingGekisouRangeIndex = readOnlyGekisouFrameResult.CurrentPlayingGekisouRangeIndex;
					if ((uint)currentPlayingGekisouRangeIndex >> 31 << 31 == 0)
					{
						if (currentPlayingGekisouRangeIndex != _lastRangeIndex)
						{
							_lastRawJudgementCount = 0;
							_lastRangeIndex = currentPlayingGekisouRangeIndex;
						}
						IReadOnlyGekisouRangeState gekisouRangeState = readOnlyGekisouFrameResult.GetGekisouRangeState(currentPlayingGekisouRangeIndex);
						int rawJustJudgementCount = gekisouRangeState.RawJustJudgementCount;
						int threshold2 = _threshold;
						if (_lastRawJudgementCount < threshold2)
						{
							_lastRawJudgementCount = rawJustJudgementCount;
							if (rawJustJudgementCount < threshold2)
							{
								return false;
							}
							hitCount = 1;
							if ((uint)gekisouRangeState.LastJustJudgedNoteTimeMs >> 31 << 31 != 0)
							{
								return true;
							}
							IsOverrideTimeMs = true;
							OverrideTimeMs = gekisouRangeState.LastJustJudgedNoteTimeMs;
							return true;
						}
						_lastRawJudgementCount = rawJustJudgementCount;
						return false;
					}
					_lastRawJudgementCount = 0;
					_lastRangeIndex = -1;
					return false;
				}
				_lastRawJudgementCount = 0;
				_lastRangeIndex = -1;
				return false;
			}
			return false;
		}

		public void Reset()
		{
			IsOverrideTimeMs = false;
			OverrideTimeMs = 0;
			_lastRawJudgementCount = 0;
			_lastRangeIndex = -1;
		}
	}
}

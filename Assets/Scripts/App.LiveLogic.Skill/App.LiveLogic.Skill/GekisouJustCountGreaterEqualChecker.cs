using System;
using System.Collections.Generic;
using App.LiveLogic.Gekisou;

namespace App.LiveLogic.Skill
{
	public sealed class GekisouJustCountGreaterEqualChecker : ISkillConditionChecker
	{
		private readonly Func<IReadOnlyGekisouFrameResult?> _gekisouFrameResultGetter;

		private readonly int _threshold;

		public bool IsOverrideTimeMs { get; private set; }

		public int OverrideTimeMs { get; private set; }

		public GekisouJustCountGreaterEqualChecker(Func<IReadOnlyGekisouFrameResult?> gekisouFrameResultGetter, IReadOnlyList<int> conditionValues)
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
				if (gekisouRangeState.JustJudgedNoteCount < _threshold)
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
			return false;
		}

		public void Reset()
		{
			IsOverrideTimeMs = false;
			OverrideTimeMs = 0;
		}
	}
}

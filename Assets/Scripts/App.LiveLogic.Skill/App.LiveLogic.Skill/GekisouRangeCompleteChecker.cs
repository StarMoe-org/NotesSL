using System;
using System.Collections.Generic;
using App.LiveLogic.Gekisou;

namespace App.LiveLogic.Skill
{
	public sealed class GekisouRangeCompleteChecker : ISkillConditionChecker
	{
		private readonly Func<IReadOnlyGekisouFrameResult?> _gekisouFrameResultGetter;

		private readonly GekisouRangeSimulateState _detectState;

		public bool IsOverrideTimeMs { get; private set; }

		public int OverrideTimeMs { get; private set; }

		public GekisouRangeCompleteChecker(Func<IReadOnlyGekisouFrameResult?> gekisouFrameResultGetter, IReadOnlyList<int> conditionValues, GekisouRangeSimulateState detectState = GekisouRangeSimulateState.RangeEndFrame)
		{
			_gekisouFrameResultGetter = gekisouFrameResultGetter;
			_detectState = detectState;
		}

		public bool Check(out int hitCount)
		{
			Func<IReadOnlyGekisouFrameResult> gekisouFrameResultGetter = _gekisouFrameResultGetter;
			hitCount = 0;
			IsOverrideTimeMs = false;
			IReadOnlyGekisouFrameResult readOnlyGekisouFrameResult = gekisouFrameResultGetter();
			if (readOnlyGekisouFrameResult == null)
			{
				return false;
			}
			ReadOnlySpan<int> currentFrameStateUpdateRangeIndexList = readOnlyGekisouFrameResult.CurrentFrameStateUpdateRangeIndexList;
			if (currentFrameStateUpdateRangeIndexList.Length >= 1)
			{
				long num = 0L;
				int index;
				GekisouRangeSimulateState gekisouSimulateState;
				while (true)
				{
					index = currentFrameStateUpdateRangeIndexList[(int)num];
					gekisouSimulateState = readOnlyGekisouFrameResult.GetGekisouSimulateState(index);
					if (gekisouSimulateState == _detectState)
					{
						break;
					}
					if (num + 1L != (uint)currentFrameStateUpdateRangeIndexList.Length)
					{
						num++;
						continue;
					}
					return false;
				}
				if (gekisouSimulateState == GekisouRangeSimulateState.RangeEndFrame)
				{
					IsOverrideTimeMs = true;
					OverrideTimeMs = readOnlyGekisouFrameResult.GetGekisouEndTimeMs(index) + 1;
				}
				hitCount = 1;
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

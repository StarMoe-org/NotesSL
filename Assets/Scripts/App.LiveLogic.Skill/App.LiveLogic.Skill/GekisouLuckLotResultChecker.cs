using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic.Gekisou;

namespace App.LiveLogic.Skill
{
	public sealed class GekisouLuckLotResultChecker : ISkillConditionChecker
	{
		private readonly Func<IReadOnlySkillInput?> _inputGetter;

		private readonly ChanceNoteLotResult _targetResult;

		public bool IsOverrideTimeMs { get; private set; }

		public int OverrideTimeMs { get; private set; }

		public GekisouLuckLotResultChecker(Func<IReadOnlySkillInput?> inputGetter, IReadOnlyList<int> conditionValues)
		{
			_inputGetter = inputGetter;
			_targetResult = (ChanceNoteLotResult)conditionValues[0];
		}

		public bool Check(out int hitCount)
		{
			Func<IReadOnlySkillInput> inputGetter = _inputGetter;
			hitCount = 0;
			IsOverrideTimeMs = false;
			IReadOnlySkillInput readOnlySkillInput = inputGetter();
			if (readOnlySkillInput == null)
			{
				return false;
			}
			if (IsLuckRangePlaying(readOnlySkillInput.GekisouFrameResult))
			{
				ReadOnlySpan<ChanceNoteLotResult> prevFrameLuckLotResultList = readOnlySkillInput.GetPrevFrameLuckLotResultList();
				if (prevFrameLuckLotResultList.Length >= 1)
				{
					long num = (uint)prevFrameLuckLotResultList.Length;
					int num2 = 0;
					while (true)
					{
						if (prevFrameLuckLotResultList[num2] == _targetResult)
						{
							hitCount++;
						}
						if (num == 1L)
						{
							break;
						}
						num2++;
						num += -1L;
					}
				}
				if (hitCount == 0)
				{
					return false;
				}
				IsOverrideTimeMs = true;
				OverrideTimeMs = readOnlySkillInput.PrevFrameLuckLotTimeMs;
				return true;
			}
			return false;
		}

		public void Reset()
		{
			IsOverrideTimeMs = false;
		}

		private static bool IsLuckRangePlaying(IReadOnlyGekisouFrameResult? gekisouResult)
		{
			if (gekisouResult != null)
			{
				int currentPlayingGekisouRangeIndex = gekisouResult.CurrentPlayingGekisouRangeIndex;
				if ((uint)currentPlayingGekisouRangeIndex >> 31 << 31 != 0)
				{
					return false;
				}
				if (gekisouResult.GetGekisouMissionType(currentPlayingGekisouRangeIndex) != GekisouMissionType.Luck)
				{
					return false;
				}
				return (uint)(gekisouResult.GetGekisouSimulateState(currentPlayingGekisouRangeIndex) + -3) < 2u;
			}
			return false;
		}
	}
}

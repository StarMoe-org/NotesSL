using System;
using App.LiveBase;
using App.LiveLogic.Gekisou;

namespace App.LiveLogic.Skill
{
	public sealed class GekisouLuckRushPlayingChecker : ISkillConditionChecker
	{
		private readonly Func<IReadOnlyGekisouFrameResult> _gekisouFrameResultGetter;

		private bool _isRush;

		public bool IsOverrideEndTimeMs { get; private set; }

		public int OverrideEndTimeMs { get; private set; }

		public GekisouLuckRushPlayingChecker(Func<IReadOnlyGekisouFrameResult> gekisouFrameResultGetter)
		{
			_gekisouFrameResultGetter = gekisouFrameResultGetter;
		}

		public bool Check(out int hitCount)
		{
			Func<IReadOnlyGekisouFrameResult> gekisouFrameResultGetter = _gekisouFrameResultGetter;
			hitCount = 0;
			IsOverrideEndTimeMs = false;
			if (gekisouFrameResultGetter != null)
			{
				IReadOnlyGekisouFrameResult readOnlyGekisouFrameResult = gekisouFrameResultGetter();
				if (readOnlyGekisouFrameResult == null)
				{
					return false;
				}
				int currentPlayingGekisouRangeIndex = readOnlyGekisouFrameResult.CurrentPlayingGekisouRangeIndex;
				if ((uint)currentPlayingGekisouRangeIndex >> 31 << 31 == 0 && readOnlyGekisouFrameResult.GetGekisouMissionType(currentPlayingGekisouRangeIndex) == GekisouMissionType.Luck && (uint)(readOnlyGekisouFrameResult.GetGekisouSimulateState(currentPlayingGekisouRangeIndex) + -3) <= 1u)
				{
					_isRush = readOnlyGekisouFrameResult.GetGekisouRangeState(currentPlayingGekisouRangeIndex).LuckScore.IsRush;
				}
				ReadOnlySpan<int> currentFrameStateUpdateRangeIndexList = readOnlyGekisouFrameResult.CurrentFrameStateUpdateRangeIndexList;
				if (currentFrameStateUpdateRangeIndexList.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						int index = currentFrameStateUpdateRangeIndexList[(int)num];
						if (readOnlyGekisouFrameResult.GetGekisouMissionType(index) == GekisouMissionType.Luck)
						{
							GekisouRangeSimulateState gekisouSimulateState = readOnlyGekisouFrameResult.GetGekisouSimulateState(index);
							if (gekisouSimulateState == GekisouRangeSimulateState.RangeEndFrame)
							{
								if (_isRush)
								{
									IsOverrideEndTimeMs = true;
									OverrideEndTimeMs = readOnlyGekisouFrameResult.GetGekisouEndTimeMs(index) + 1;
								}
							}
							else if ((uint)(gekisouSimulateState + -9) < 4294967294u)
							{
								goto IL_02ae;
							}
							_isRush = false;
						}
						IL_02ae:
						if (num + 1L == (uint)currentFrameStateUpdateRangeIndexList.Length)
						{
							break;
						}
						num++;
					}
				}
				if (!_isRush)
				{
					return false;
				}
				hitCount = 1;
				return true;
			}
			return false;
		}

		public void Reset()
		{
			_isRush = false;
			IsOverrideEndTimeMs = false;
		}
	}
}

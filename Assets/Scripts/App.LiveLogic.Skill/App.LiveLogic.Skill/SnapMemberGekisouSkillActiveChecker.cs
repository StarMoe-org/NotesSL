using System;
using App.LiveLogic.Gekisou;

namespace App.LiveLogic.Skill
{
	public sealed class SnapMemberGekisouSkillActiveChecker : ISkillConditionChecker
	{
		private readonly Func<IReadOnlyGekisouFrameResult?> _gekisouFrameResultGetter;

		private int _lastFiredRangeIndex = -1;

		public SnapMemberGekisouSkillActiveChecker(Func<IReadOnlyGekisouFrameResult?> gekisouFrameResultGetter)
		{
			_gekisouFrameResultGetter = gekisouFrameResultGetter;
		}

		public bool Check(out int hitCount)
		{
			Func<IReadOnlyGekisouFrameResult> gekisouFrameResultGetter = _gekisouFrameResultGetter;
			hitCount = 0;
			if (gekisouFrameResultGetter != null)
			{
				IReadOnlyGekisouFrameResult readOnlyGekisouFrameResult = gekisouFrameResultGetter();
				if (readOnlyGekisouFrameResult == null)
				{
					return false;
				}
				ReadOnlySpan<int> currentFrameStateUpdateRangeIndexList = readOnlyGekisouFrameResult.CurrentFrameStateUpdateRangeIndexList;
				if (currentFrameStateUpdateRangeIndexList.Length < 1)
				{
					return false;
				}
				long num = 0L;
				while (true)
				{
					int num2 = currentFrameStateUpdateRangeIndexList[(int)num];
					if (readOnlyGekisouFrameResult.GetGekisouSimulateState(num2) == GekisouRangeSimulateState.RangeStartFrame && num2 != _lastFiredRangeIndex)
					{
						_lastFiredRangeIndex = num2;
						hitCount = 1;
						return true;
					}
					if (num + 1L == (uint)currentFrameStateUpdateRangeIndexList.Length)
					{
						break;
					}
					num++;
				}
				return false;
			}
			return false;
		}

		public void Reset()
		{
			_lastFiredRangeIndex = -1;
		}
	}
}

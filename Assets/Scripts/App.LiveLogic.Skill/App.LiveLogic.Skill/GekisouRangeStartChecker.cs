using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic.Gekisou;
using ZLinq;

namespace App.LiveLogic.Skill
{
	public sealed class GekisouRangeStartChecker : ISkillConditionChecker
	{
		private readonly Func<IReadOnlyGekisouFrameResult> _gekisouFrameResultGetter;

		private readonly GekisouMissionType[] _targetMissionTypes;

		private readonly HashSet<int> _triggeredRangeIndexes = new HashSet<int>();

		public bool IsOverrideTimeMs { get; private set; }

		public int OverrideTimeMs { get; private set; }

		public GekisouRangeStartChecker(Func<IReadOnlyGekisouFrameResult> gekisouFrameResultGetter, IReadOnlyList<IReadOnlySkillTarget> targetList)
		{
			_gekisouFrameResultGetter = gekisouFrameResultGetter;
			_targetMissionTypes = ((targetList == null) ? Array.Empty<GekisouMissionType>() : ((targetList.Count <= 0) ? Array.Empty<GekisouMissionType>() : (from t in targetList.AsValueEnumerable()
				where t.SkillTargetType == SkillTargetType.GekisouMission
				select t.GekisouMissionType into m
				where m != GekisouMissionType.None
				select m).ToArray()));
		}

		public bool Check(out int hitCount)
		{
			Func<IReadOnlyGekisouFrameResult> gekisouFrameResultGetter = _gekisouFrameResultGetter;
			hitCount = 0;
			IsOverrideTimeMs = false;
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
					switch (readOnlyGekisouFrameResult.GetGekisouSimulateState(num2))
					{
					case GekisouRangeSimulateState.RangeStartFrame:
					{
						GekisouMissionType[] targetMissionTypes = _targetMissionTypes;
						if ((targetMissionTypes.Length != 0 && !targetMissionTypes.AsValueEnumerable().Contains(GekisouMissionType.All) && !ValueEnumerableExtensions.Contains(_targetMissionTypes.AsValueEnumerable(), readOnlyGekisouFrameResult.GetGekisouMissionType(num2))) || !_triggeredRangeIndexes.Add(num2))
						{
							break;
						}
						hitCount = 1;
						IsOverrideTimeMs = true;
						OverrideTimeMs = readOnlyGekisouFrameResult.GetGekisouStartTimeMs(num2);
						return true;
					}
					case GekisouRangeSimulateState.Finish:
					{
						bool flag = _triggeredRangeIndexes.Remove(num2);
						break;
					}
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
			_triggeredRangeIndexes.Clear();
			IsOverrideTimeMs = false;
		}
	}
}

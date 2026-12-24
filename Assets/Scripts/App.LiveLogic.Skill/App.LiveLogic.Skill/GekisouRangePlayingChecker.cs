using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic.Gekisou;
using ZLinq;

namespace App.LiveLogic.Skill
{
	public sealed class GekisouRangePlayingChecker : ISkillConditionChecker
	{
		private readonly Func<IReadOnlyGekisouFrameResult> _gekisouFrameResultGetter;

		private readonly GekisouMissionType[] _targetMissionTypes;

		private readonly Dictionary<int, GekisouMissionType> _activeRanges = new Dictionary<int, GekisouMissionType>();

		public bool IsOverrideTimeMs { get; private set; }

		public int OverrideTimeMs { get; private set; }

		public bool IsOverrideEndTimeMs { get; private set; }

		public int OverrideEndTimeMs { get; private set; }

		public GekisouRangePlayingChecker(Func<IReadOnlyGekisouFrameResult> gekisouFrameResultGetter, IReadOnlyList<IReadOnlySkillTarget> targetList)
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
			IsOverrideEndTimeMs = false;
			int num2;
			bool flag2;
			if (gekisouFrameResultGetter != null)
			{
				IReadOnlyGekisouFrameResult readOnlyGekisouFrameResult = gekisouFrameResultGetter();
				if (readOnlyGekisouFrameResult != null)
				{
					ReadOnlySpan<int> currentFrameStateUpdateRangeIndexList = readOnlyGekisouFrameResult.CurrentFrameStateUpdateRangeIndexList;
					bool flag;
					int num3;
					if (currentFrameStateUpdateRangeIndexList.Length >= 1)
					{
						long num = 0L;
						num2 = -1;
						flag = true;
						flag2 = true;
						num3 = -1;
						while (true)
						{
							int num4 = currentFrameStateUpdateRangeIndexList[(int)num];
							GekisouRangeSimulateState gekisouSimulateState = readOnlyGekisouFrameResult.GetGekisouSimulateState(num4);
							if ((uint)(gekisouSimulateState + -3) >= 2u)
							{
								if ((uint)(gekisouSimulateState + -7) < 2u)
								{
									bool flag3 = _activeRanges.Remove(num4);
								}
								else if (gekisouSimulateState == GekisouRangeSimulateState.RangeEndFrame && _activeRanges.Remove(num4))
								{
									num2 = Math.Max(num2, readOnlyGekisouFrameResult.GetGekisouEndTimeMs(num4));
									flag2 = (uint)num2 >> 31 != 0;
								}
							}
							else if (!_activeRanges.ContainsKey(num4))
							{
								_activeRanges[num4] = readOnlyGekisouFrameResult.GetGekisouMissionType(num4);
								if (flag)
								{
									num3 = readOnlyGekisouFrameResult.GetGekisouStartTimeMs(num4);
									flag = (uint)num3 >> 31 != 0;
								}
							}
							if (num + 1L == (uint)currentFrameStateUpdateRangeIndexList.Length)
							{
								break;
							}
							num++;
						}
					}
					else
					{
						flag2 = true;
						flag = true;
						num3 = -1;
						num2 = -1;
					}
					if (_activeRanges.Count == 0)
					{
						goto IL_05cb;
					}
					GekisouMissionType[] targetMissionTypes = _targetMissionTypes;
					if (targetMissionTypes.Length != 0 && !targetMissionTypes.AsValueEnumerable().Contains(GekisouMissionType.All))
					{
						Dictionary<int, GekisouMissionType>.Enumerator enumerator = _activeRanges.GetEnumerator();
						while (true)
						{
							bool flag4;
							try
							{
								if (enumerator.MoveNext())
								{
									enumerator.Current.Deconstruct(out var _, out var value);
									flag4 = _targetMissionTypes.AsValueEnumerable().Contains(value);
									goto IL_04c9;
								}
							}
							catch (Exception ex)
							{
								enumerator.Dispose();
								if (ex == null)
								{
									if (flag2)
									{
										return false;
									}
									break;
								}
								throw;
							}
							enumerator.Dispose();
							goto IL_05cb;
							IL_04c9:
							if (!flag4)
							{
								continue;
							}
							if (!flag)
							{
								OverrideTimeMs = num3;
								IsOverrideTimeMs = true;
							}
							hitCount = 1;
							enumerator.Dispose();
							return true;
						}
						goto IL_05fc;
					}
					if (!flag)
					{
						OverrideTimeMs = num3;
						IsOverrideTimeMs = true;
					}
					hitCount = 1;
					return true;
				}
			}
			return false;
			IL_05cb:
			if (flag2)
			{
				return false;
			}
			IL_05fc:
			IsOverrideEndTimeMs = true;
			OverrideEndTimeMs = num2 + 1;
			return false;
		}

		public void Reset()
		{
			_activeRanges.Clear();
			IsOverrideTimeMs = false;
			IsOverrideEndTimeMs = false;
		}
	}
}

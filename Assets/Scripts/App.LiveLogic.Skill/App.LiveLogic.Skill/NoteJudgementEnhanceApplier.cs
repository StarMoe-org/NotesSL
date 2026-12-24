using System;
using System.Collections.Generic;
using App.LiveBase;
using FTLiveSimulator;

namespace App.LiveLogic.Skill
{
	public class NoteJudgementEnhanceApplier : ISkillApplier, IDisposable
	{
		public enum Condition
		{
			Equals,
			GreaterEquals,
			LessEquals
		}

		private struct JudgementParam
		{
			public long skillStateId;

			public int count;

			public int maxCount;

			public List<int> idList;
		}

		private readonly INoteJudgementHandle _handle;

		private readonly Dictionary<long, List<int>> _idMap;

		private readonly Stack<List<int>> _idStack = new Stack<List<int>>();

		private readonly List<JudgementParam> _convertParams = new List<JudgementParam>(5);

		private readonly List<long> _noteIdCache = new List<long>(4);

		private readonly Dictionary<long, int> _limitFinishedIds = new Dictionary<long, int>(3);

		private readonly List<NoteSimulateJudgement> _targetAllJudgements = new List<NoteSimulateJudgement>
		{
			NoteSimulateJudgement.Just,
			NoteSimulateJudgement.Perfect,
			NoteSimulateJudgement.Great,
			NoteSimulateJudgement.Good
		};

		private readonly bool _isAll;

		private readonly Condition _condition;

		public NoteJudgementEnhanceApplier(INoteJudgementHandle handle, bool isAll, Condition condition = Condition.Equals)
		{
			_handle = handle;
			_idMap = new Dictionary<long, List<int>>(3);
			_isAll = isAll;
			int num = 4;
			while (true)
			{
				_idStack.Push(new List<int>(4));
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
			_condition = condition;
		}

		private List<int> GetIdList()
		{
			Stack<List<int>> idStack = _idStack;
			if (idStack.Count >= 1)
			{
				return idStack.Pop();
			}
			return new List<int>(4);
		}

		public void Update(IReadOnlySkillEffectState skillEffectState, IReadOnlySkillFrameResult skillFrameResult, LimitFinishedHandler limitFinishedHandler)
		{
			_noteIdCache.Clear();
			long stateId = skillEffectState.StateId;
			if (_limitFinishedIds.TryGetValue(stateId, out var value))
			{
				bool flag = _limitFinishedIds.Remove(stateId);
				limitFinishedHandler?.Invoke(stateId, value);
			}
			switch (skillEffectState.SimulateState)
			{
			case SkillSimulateState.ExecuteFrame:
			{
				int effectValue = skillEffectState.SkillEffect.EffectValue;
				double num5;
				if ((uint)effectValue >> 31 << 31 == 0)
				{
					double num2 = Math.Truncate((float)effectValue);
					if ((((double)(float)effectValue != num2) ? ((double)(float)effectValue - num2) : (((double)(float)effectValue == 0.0) ? ((double)(float)effectValue) : ((!((double)(float)effectValue < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num3 = 1.0;
						double num4 = num2;
						num5 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (num2 + num3) : num2);
					}
					else
					{
						num5 = Math.Floor((double)(float)effectValue + 0.5);
					}
				}
				else
				{
					double num6 = Math.Truncate((float)effectValue);
					if ((((double)(float)effectValue != num6) ? ((double)(float)effectValue - num6) : (((double)(float)effectValue == 0.0) ? ((double)(float)effectValue) : ((!((double)(float)effectValue < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num3 = -1.0;
						double num7 = num6;
						num5 = (((((num7 != num7) ? 0L : ((!(num7 < 9.223372036854776E+18)) ? long.MaxValue : ((num7 > -9.223372036854776E+18) ? ((long)num7) : long.MinValue))) & 1L) != 0L) ? (num6 + num3) : num6);
					}
					else
					{
						num5 = Math.Ceiling((double)(float)effectValue + -0.5);
					}
				}
				int effectLimitCount = skillEffectState.SkillEffect.EffectLimitCount;
				bool isGekisouSkill = FactorOwnerIdUtility.IsGekisouSkill(skillEffectState);
				List<int> idList = GetIdList();
				if (_isAll)
				{
					foreach (NoteSimulateJudgement targetAllJudgement in _targetAllJudgements)
					{
						int addBeforeJudgeTimeMs;
						Action<INoteSimulateResult> judgementCallback;
						if (effectLimitCount <= 0)
						{
							int num8;
							if (num5 == double.PositiveInfinity)
							{
								num8 = int.MinValue;
							}
							else
							{
								double num9 = num5;
								num8 = ((num9 == num9) ? ((!(num9 < 2147483648.0)) ? int.MaxValue : ((num9 > -2147483648.0) ? ((int)num9) : int.MinValue)) : 0);
							}
							addBeforeJudgeTimeMs = num8;
							judgementCallback = null;
						}
						else
						{
							judgementCallback = OnJudgement;
							int num10;
							if (num5 == double.PositiveInfinity)
							{
								num10 = int.MinValue;
							}
							else
							{
								double num11 = num5;
								num10 = ((num11 == num11) ? ((!(num11 < 2147483648.0)) ? int.MaxValue : ((num11 > -2147483648.0) ? ((int)num11) : int.MinValue)) : 0);
							}
							addBeforeJudgeTimeMs = num10;
						}
						INoteJudgementHandle handle = _handle;
						JudgementTimingChangeParameter judgementTimingChangeParameter = new JudgementTimingChangeParameter
						{
							_judgementCallback = judgementCallback,
							_TargetJudgement = targetAllJudgement,
							_AddBeforeJudgeTimeMs = addBeforeJudgeTimeMs
						};
						int addAfterJudgeTimeMs;
						if (num5 == double.PositiveInfinity)
						{
							addAfterJudgeTimeMs = int.MinValue;
						}
						else
						{
							double num12 = num5;
							addAfterJudgeTimeMs = ((num12 == num12) ? ((num12 < 2147483648.0) ? ((num12 > -2147483648.0) ? ((int)num12) : int.MinValue) : int.MaxValue) : 0);
						}
						judgementTimingChangeParameter._AddAfterJudgeTimeMs = addAfterJudgeTimeMs;
						idList.Add(handle.EnhanceJudgementTiming(judgementTimingChangeParameter, isGekisouSkill));
					}
				}
				else
				{
					NoteSimulateJudgement judgement = skillEffectState.SkillEffect.SkillTargets[0].Judgement;
					foreach (NoteSimulateJudgement targetAllJudgement2 in _targetAllJudgements)
					{
						switch (_condition)
						{
						case Condition.Equals:
							if (targetAllJudgement2 != judgement)
							{
								continue;
							}
							break;
						case Condition.GreaterEquals:
							if (targetAllJudgement2 < judgement)
							{
								continue;
							}
							break;
						case Condition.LessEquals:
							if (targetAllJudgement2 > judgement)
							{
								continue;
							}
							break;
						}
						Action<INoteSimulateResult> judgementCallback2;
						NoteSimulateJudgement targetJudgement;
						if (effectLimitCount <= 0)
						{
							judgementCallback2 = null;
							targetJudgement = targetAllJudgement2;
						}
						else
						{
							judgementCallback2 = OnJudgement;
							targetJudgement = targetAllJudgement2;
						}
						INoteJudgementHandle handle2 = _handle;
						JudgementTimingChangeParameter judgementTimingChangeParameter2 = new JudgementTimingChangeParameter
						{
							_judgementCallback = judgementCallback2,
							_TargetJudgement = targetJudgement
						};
						int addBeforeJudgeTimeMs2;
						if (num5 == double.PositiveInfinity)
						{
							addBeforeJudgeTimeMs2 = int.MinValue;
						}
						else
						{
							double num13 = num5;
							addBeforeJudgeTimeMs2 = ((num13 == num13) ? ((!(num13 < 2147483648.0)) ? int.MaxValue : ((num13 > -2147483648.0) ? ((int)num13) : int.MinValue)) : 0);
						}
						judgementTimingChangeParameter2._AddBeforeJudgeTimeMs = addBeforeJudgeTimeMs2;
						int addAfterJudgeTimeMs2;
						if (num5 == double.PositiveInfinity)
						{
							addAfterJudgeTimeMs2 = int.MinValue;
						}
						else
						{
							double num14 = num5;
							addAfterJudgeTimeMs2 = ((num14 == num14) ? ((!(num14 < 2147483648.0)) ? int.MaxValue : ((num14 > -2147483648.0) ? ((int)num14) : int.MinValue)) : 0);
						}
						judgementTimingChangeParameter2._AddAfterJudgeTimeMs = addAfterJudgeTimeMs2;
						idList.Add(handle2.EnhanceJudgementTiming(judgementTimingChangeParameter2, isGekisouSkill));
					}
				}
				_idMap.Add(skillEffectState.StateId, idList);
				if (effectLimitCount > 0)
				{
					List<JudgementParam> convertParams2 = _convertParams;
					long stateId2 = skillEffectState.StateId;
					convertParams2.Add(new JudgementParam
					{
						skillStateId = stateId2,
						maxCount = effectLimitCount,
						idList = idList
					});
				}
				break;
			}
			case SkillSimulateState.EndFrame:
			{
				if (!_idMap.TryGetValue(stateId, out var value2))
				{
					break;
				}
				foreach (int item in value2)
				{
					_handle.DisableEnhanceJudgementTiming(item);
				}
				value2.Clear();
				_idStack.Push(value2);
				bool flag2 = _idMap.Remove(stateId);
				List<JudgementParam> convertParams = _convertParams;
				int num = 0;
				while (true)
				{
					if (num >= convertParams.Count)
					{
						return;
					}
					if (convertParams[num].skillStateId == stateId)
					{
						break;
					}
					convertParams = _convertParams;
					num++;
				}
				_convertParams.RemoveAt(num);
				break;
			}
			}
		}

		private void OnJudgement(INoteSimulateResult result)
		{
			int noteId = result.NoteId;
			if (_noteIdCache.Contains(noteId))
			{
				return;
			}
			_noteIdCache.Add(noteId);
			int judgementTimeMs = result.JudgementResult.JudgementTimeMs;
			int count = _convertParams.Count;
			if (count + -1 < 0)
			{
				return;
			}
			int num = count + -1;
			while (true)
			{
				JudgementParam judgementParam = _convertParams[num];
				_convertParams[num] = new JudgementParam
				{
					skillStateId = judgementParam.skillStateId,
					count = judgementParam.count + 1,
					maxCount = judgementParam.maxCount,
					idList = judgementParam.idList
				};
				if (judgementParam.maxCount <= judgementParam.count + 1)
				{
					_convertParams.RemoveAt(num);
					foreach (int id in judgementParam.idList)
					{
						_handle.DisableEnhanceJudgementTiming(id);
					}
					if (_idMap.TryGetValue(judgementParam.skillStateId, out var value))
					{
						value.Clear();
						_idStack.Push(value);
						bool flag = _idMap.Remove(judgementParam.skillStateId);
					}
					_limitFinishedIds[judgementParam.skillStateId] = judgementTimeMs;
				}
				if (num <= 0)
				{
					break;
				}
				num += -1;
			}
		}

		public void Dispose()
		{
			_idMap.Clear();
			_convertParams.Clear();
			_limitFinishedIds.Clear();
		}
	}
}

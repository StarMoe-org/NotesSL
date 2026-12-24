using System;
using System.Collections.Generic;
using App.LiveBase;
using FTLiveSimulator;

namespace App.LiveLogic.Skill
{
	public class BPJustJudgementTimingExpansionPercent : ISkillApplier, IDisposable
	{
		private struct JudgementParam
		{
			public long skillStateId;

			public int count;

			public int maxCount;
		}

		private readonly INoteJudgementHandle _handle;

		private readonly int _baseExpansionMs;

		private readonly int _originalJustBeforeMs;

		private readonly Dictionary<long, int> _idMap;

		private readonly List<JudgementParam> _convertParams = new List<JudgementParam>(5);

		private readonly List<long> _noteIdCache = new List<long>(4);

		private readonly Dictionary<long, int> _limitFinishedIds = new Dictionary<long, int>(3);

		private int _expansionRemainingCount;

		public BPJustJudgementTimingExpansionPercent(INoteJudgementHandle handle, int baseExpansionMs, int originalJustBeforeMs = 0)
		{
			_handle = handle;
			_idMap = new Dictionary<long, int>(1);
			_expansionRemainingCount = 0;
			_baseExpansionMs = baseExpansionMs;
			_originalJustBeforeMs = originalJustBeforeMs;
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
				int baseExpansionMs = _baseExpansionMs;
				float num2 = (float)effectValue / 10000f * (float)baseExpansionMs;
				double num6;
				if (!(num2 >= 0f))
				{
					double num3 = Math.Truncate(num2);
					if ((((double)num2 != num3) ? ((double)num2 - num3) : (((double)num2 == 0.0) ? ((double)num2) : ((!((double)num2 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num4 = num3 + -1.0;
						double num5 = num3;
						num6 = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? num4 : num3);
					}
					else
					{
						num6 = Math.Ceiling((double)num2 + -0.5);
					}
				}
				else
				{
					double num7 = Math.Truncate(num2);
					if ((((double)num2 != num7) ? ((double)num2 - num7) : (((double)num2 == 0.0) ? ((double)num2) : ((!((double)num2 < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num8 = num7 + 1.0;
						double num9 = num7;
						num6 = (((((num9 != num9) ? 0L : ((!(num9 < 9.223372036854776E+18)) ? long.MaxValue : ((num9 > -9.223372036854776E+18) ? ((long)num9) : long.MinValue))) & 1L) != 0L) ? num8 : num7);
					}
					else
					{
						num6 = Math.Floor((double)num2 + 0.5);
					}
				}
				Action<INoteSimulateResult> judgementCallback = OnJudgement;
				bool isGekisouSkill = FactorOwnerIdUtility.IsGekisouSkill(skillEffectState);
				INoteJudgementHandle handle = _handle;
				JudgementTimingChangeParameter judgementTimingChangeParameter = new JudgementTimingChangeParameter
				{
					_judgementCallback = judgementCallback,
					_TargetJudgement = NoteSimulateJudgement.Just
				};
				int addBeforeJudgeTimeMs;
				if (num6 == double.PositiveInfinity)
				{
					addBeforeJudgeTimeMs = int.MinValue;
				}
				else
				{
					double num10 = num6;
					addBeforeJudgeTimeMs = ((num10 == num10) ? ((!(num10 < 2147483648.0)) ? int.MaxValue : ((num10 > -2147483648.0) ? ((int)num10) : int.MinValue)) : 0);
				}
				judgementTimingChangeParameter._AddBeforeJudgeTimeMs = addBeforeJudgeTimeMs;
				int addAfterJudgeTimeMs;
				if (num6 == double.PositiveInfinity)
				{
					addAfterJudgeTimeMs = int.MinValue;
				}
				else
				{
					double num11 = num6;
					addAfterJudgeTimeMs = ((num11 == num11) ? ((!(num11 < 2147483648.0)) ? int.MaxValue : ((num11 > -2147483648.0) ? ((int)num11) : int.MinValue)) : 0);
				}
				judgementTimingChangeParameter._AddAfterJudgeTimeMs = addAfterJudgeTimeMs;
				int value3 = handle.EnhanceJudgementTiming(judgementTimingChangeParameter, isGekisouSkill);
				List<JudgementParam> convertParams2 = _convertParams;
				int effectLimitCount = skillEffectState.SkillEffect.EffectLimitCount;
				convertParams2.Add(new JudgementParam
				{
					skillStateId = stateId,
					maxCount = effectLimitCount
				});
				_idMap.Add(stateId, value3);
				UpdateRemainingCount();
				break;
			}
			case SkillSimulateState.EndFrame:
			{
				if (!_idMap.TryGetValue(stateId, out var value2))
				{
					break;
				}
				_handle.DisableEnhanceJudgementTiming(value2);
				bool flag2 = _idMap.Remove(stateId);
				List<JudgementParam> convertParams = _convertParams;
				int num = 0;
				while (true)
				{
					if (num >= convertParams.Count)
					{
						UpdateRemainingCount();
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
				UpdateRemainingCount();
				break;
			}
			}
		}

		private void OnJudgement(INoteSimulateResult result)
		{
			if (result.JudgementResult.Judgement != NoteSimulateJudgement.Just)
			{
				return;
			}
			int judgementDiffTimeMs = result.JudgementResult.JudgementDiffTimeMs;
			if (_originalJustBeforeMs >= 1)
			{
				int originalJustBeforeMs = _originalJustBeforeMs;
				if (((judgementDiffTimeMs < 0) ? (-judgementDiffTimeMs) : judgementDiffTimeMs) <= originalJustBeforeMs)
				{
					return;
				}
			}
			int noteId = result.NoteId;
			if (_noteIdCache.Contains(noteId))
			{
				return;
			}
			_noteIdCache.Add(noteId);
			int judgementTimeMs = result.JudgementResult.JudgementTimeMs;
			int count = _convertParams.Count;
			if (count + -1 >= 0)
			{
				int num = count + -1;
				while (true)
				{
					JudgementParam judgementParam = _convertParams[num];
					_convertParams[num] = new JudgementParam
					{
						skillStateId = judgementParam.skillStateId,
						count = judgementParam.count + 1,
						maxCount = judgementParam.maxCount
					};
					if (judgementParam.count + 1 >= judgementParam.maxCount)
					{
						_convertParams.RemoveAt(num);
						Dictionary<long, int> idMap = _idMap;
						_handle.DisableEnhanceJudgementTiming(idMap[judgementParam.skillStateId]);
						bool flag = _idMap.Remove(judgementParam.skillStateId);
						_limitFinishedIds[judgementParam.skillStateId] = judgementTimeMs;
					}
					if (num <= 0)
					{
						break;
					}
					num += -1;
				}
				UpdateRemainingCount();
			}
			else
			{
				UpdateRemainingCount();
			}
		}

		public void Dispose()
		{
			_idMap.Clear();
			List<JudgementParam> convertParams = _convertParams;
			Dictionary<long, int> limitFinishedIds = _limitFinishedIds;
			convertParams.Clear();
			limitFinishedIds.Clear();
		}

		private void UpdateRemainingCount()
		{
			List<JudgementParam> convertParams = _convertParams;
			_expansionRemainingCount = 0;
			foreach (JudgementParam item in convertParams)
			{
				_expansionRemainingCount = _expansionRemainingCount - item.count + item.maxCount;
			}
		}
	}
}

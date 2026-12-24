using System;
using System.Linq;
using UnityEngine;

namespace FTLiveSimulator
{
	[Serializable]
	public class JudgementTiming : IJudgementTimingParameter
	{
		[SerializeField]
		private NoteJudgementType _judgementType;

		private IJudgementTimingParameter _parameter;

		[SerializeField]
		private JudgementTimingUnit[] _prioritySortedUnits;

		[SerializeField]
		private int _beforeMaxTimeMs;

		[SerializeField]
		private int _afterMaxTimeMs;

		public IJudgementTimingUnit[] JudgementTimingSortedUnits { get; }

		public int AfterMaxTimeMs => _afterMaxTimeMs;

		public JudgementTiming(NoteJudgementType judgementType, IJudgementTimingParameter parameter)
		{
			_parameter = parameter;
			_judgementType = judgementType;
			IJudgementTimingUnit[] array = _parameter.JudgementTimingSortedUnits.OrderBy((IJudgementTimingUnit unit) => unit.JudgementPriority).ToArray();
			int num = array.Length;
			_prioritySortedUnits = new JudgementTimingUnit[num];
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					IJudgementTimingUnit baseUnit = array[(nint)num2];
					JudgementTimingUnit[] prioritySortedUnits = _prioritySortedUnits;
					JudgementTimingUnit judgementTimingUnit = new JudgementTimingUnit(baseUnit);
					if (prioritySortedUnits == null)
					{
						throw new NullReferenceException();
					}
					if (judgementTimingUnit != null)
					{
						object obj = judgementTimingUnit;
						if (((!prioritySortedUnits.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new ArrayTypeMismatchException();
						}
					}
					prioritySortedUnits[(nint)num2] = judgementTimingUnit;
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
			}
			JudgementTimingUnit[] prioritySortedUnits2 = _prioritySortedUnits;
			int num3 = prioritySortedUnits2.Length;
			if ((long)(uint)num3 == 0L)
			{
				throw new IndexOutOfRangeException();
			}
			JudgementTimingUnit judgementTimingUnit2 = prioritySortedUnits2[num3 + -1];
			int beforeMaxTimeMs;
			int afterMaxTimeMs;
			if (judgementTimingUnit2._isEnabled)
			{
				beforeMaxTimeMs = judgementTimingUnit2.DynamicBeforeJudgeTimeMs;
				afterMaxTimeMs = judgementTimingUnit2.DynamicAfterJudgeTimeMs;
			}
			else
			{
				beforeMaxTimeMs = -1;
				afterMaxTimeMs = -1;
			}
			JudgementTimingSortedUnits = prioritySortedUnits2;
			_beforeMaxTimeMs = beforeMaxTimeMs;
			_afterMaxTimeMs = afterMaxTimeMs;
		}

		public void ApplyEnhanceParameter(IJudgementTimingChangeParameter parameter)
		{
			JudgementTimingUnit[] prioritySortedUnits = _prioritySortedUnits;
			if (prioritySortedUnits.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					JudgementTimingUnit judgementTimingUnit = prioritySortedUnits[(nint)num];
					if (judgementTimingUnit.Judgement == parameter.TargetJudgement)
					{
						int dynamicBeforeJudgeTimeMs = judgementTimingUnit.DynamicBeforeJudgeTimeMs;
						int addBeforeJudgeTimeMs = parameter.AddBeforeJudgeTimeMs;
						int dynamicAfterJudgeTimeMs = judgementTimingUnit.DynamicAfterJudgeTimeMs;
						judgementTimingUnit.DynamicBeforeJudgeTimeMs = addBeforeJudgeTimeMs + dynamicBeforeJudgeTimeMs;
						judgementTimingUnit.DynamicAfterJudgeTimeMs = parameter.AddAfterJudgeTimeMs + dynamicAfterJudgeTimeMs;
					}
					if (num2 + 1 >= prioritySortedUnits.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			JudgementTimingUnit[] prioritySortedUnits2 = _prioritySortedUnits;
			int num3 = prioritySortedUnits2.Length;
			if ((long)(uint)num3 == 0L)
			{
				throw new IndexOutOfRangeException();
			}
			JudgementTimingUnit judgementTimingUnit2 = prioritySortedUnits2[num3 + -1];
			int beforeMaxTimeMs;
			int afterMaxTimeMs;
			if (judgementTimingUnit2._isEnabled)
			{
				beforeMaxTimeMs = judgementTimingUnit2.DynamicBeforeJudgeTimeMs;
				afterMaxTimeMs = judgementTimingUnit2.DynamicAfterJudgeTimeMs;
			}
			else
			{
				beforeMaxTimeMs = -1;
				afterMaxTimeMs = -1;
			}
			_beforeMaxTimeMs = beforeMaxTimeMs;
			_afterMaxTimeMs = afterMaxTimeMs;
		}

		public void DisableChangeParameter(IJudgementTimingChangeParameter parameter)
		{
			JudgementTimingUnit[] prioritySortedUnits = _prioritySortedUnits;
			if (prioritySortedUnits.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					JudgementTimingUnit judgementTimingUnit = prioritySortedUnits[(nint)num];
					if (judgementTimingUnit.Judgement == parameter.TargetJudgement)
					{
						int dynamicBeforeJudgeTimeMs = judgementTimingUnit.DynamicBeforeJudgeTimeMs;
						int addBeforeJudgeTimeMs = parameter.AddBeforeJudgeTimeMs;
						int dynamicAfterJudgeTimeMs = judgementTimingUnit.DynamicAfterJudgeTimeMs;
						judgementTimingUnit.DynamicBeforeJudgeTimeMs = dynamicBeforeJudgeTimeMs - addBeforeJudgeTimeMs;
						judgementTimingUnit.DynamicAfterJudgeTimeMs = dynamicAfterJudgeTimeMs - parameter.AddAfterJudgeTimeMs;
					}
					if (num2 + 1 >= prioritySortedUnits.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			JudgementTimingUnit[] prioritySortedUnits2 = _prioritySortedUnits;
			int num3 = prioritySortedUnits2.Length;
			if ((long)(uint)num3 == 0L)
			{
				throw new IndexOutOfRangeException();
			}
			JudgementTimingUnit judgementTimingUnit2 = prioritySortedUnits2[num3 + -1];
			int beforeMaxTimeMs;
			int afterMaxTimeMs;
			if (judgementTimingUnit2._isEnabled)
			{
				beforeMaxTimeMs = judgementTimingUnit2.DynamicBeforeJudgeTimeMs;
				afterMaxTimeMs = judgementTimingUnit2.DynamicAfterJudgeTimeMs;
			}
			else
			{
				beforeMaxTimeMs = -1;
				afterMaxTimeMs = -1;
			}
			_beforeMaxTimeMs = beforeMaxTimeMs;
			_afterMaxTimeMs = afterMaxTimeMs;
		}

		public void SetEnableJudgement(NoteSimulateJudgement judgement, bool isEnabled)
		{
			JudgementTimingUnit[] prioritySortedUnits = _prioritySortedUnits;
			if (prioritySortedUnits.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			JudgementTimingUnit judgementTimingUnit;
			while (true)
			{
				judgementTimingUnit = prioritySortedUnits[(nint)num];
				if (judgementTimingUnit.Judgement == judgement)
				{
					break;
				}
				if (num2 + 1 >= prioritySortedUnits.Length)
				{
					return;
				}
				num++;
				num2++;
			}
			judgementTimingUnit.SetEnabled(isEnabled);
		}
	}
}

using System;
using System.Collections.Generic;
using ZLinq;

namespace App.LiveLogic.Skill
{
	public class SkillConditionCheckers : ISkillConditionChecker
	{
		private readonly SkillConditionLogicType _logicType;

		private readonly ISkillConditionChecker[] _checkers;

		private readonly bool[] _isCountResettable;

		private readonly ICountResettableChecker[] _countResettableCheckers;

		public bool IsOverrideTimeMs { get; private set; }

		public int OverrideTimeMs { get; private set; }

		public bool IsOverrideEndTimeMs { get; private set; }

		public int OverrideEndTimeMs { get; private set; }

		public SkillConditionCheckers(SkillConditionLogicType logicType, IReadOnlyList<ISkillConditionChecker> checkers)
		{
			_logicType = logicType;
			_checkers = checkers.AsValueEnumerable().ToArray();
			_isCountResettable = new bool[_checkers.Length];
			List<ICountResettableChecker> list = new List<ICountResettableChecker>(_checkers.Length);
			ISkillConditionChecker[] checkers2 = _checkers;
			long num = 0L;
			int num2 = 0;
			while (num < checkers2.Length)
			{
				if (checkers2[(nint)num] is ICountResettableChecker item)
				{
					bool[] isCountResettable = _isCountResettable;
					if ((uint)num >= (uint)isCountResettable.Length)
					{
						throw new IndexOutOfRangeException();
					}
					isCountResettable[num2] = true;
					list.Add(item);
				}
				checkers2 = _checkers;
				num++;
				num2++;
			}
			_countResettableCheckers = list.ToArray();
		}

		public bool Check(out int hitCount)
		{
			IsOverrideTimeMs = false;
			ISkillConditionChecker[] checkers = _checkers;
			hitCount = 0;
			IsOverrideEndTimeMs = false;
			OverrideTimeMs = 0;
			OverrideEndTimeMs = 0;
			Span<ISkillConditionChecker> span = checkers.AsSpan();
			SkillConditionLogicType logicType;
			if (span.Length > 0)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					bool flag = span[(int)num].Check(out var hitCount2);
					int num3 = hitCount;
					ISkillConditionChecker checker = span[(int)num];
					hitCount = ((num3 <= hitCount2) ? hitCount2 : num3);
					if (flag)
					{
						CaptureOverrideTimeMs(checker);
						logicType = _logicType;
						if (logicType == SkillConditionLogicType.Or)
						{
							IsOverrideEndTimeMs = false;
							return true;
						}
					}
					else
					{
						CaptureOverrideEndTimeMs(checker);
						logicType = _logicType;
						if (logicType == SkillConditionLogicType.And)
						{
							bool[] isCountResettable = _isCountResettable;
							hitCount = 0;
							IsOverrideTimeMs = false;
							if ((uint)num >= (uint)isCountResettable.Length)
							{
								throw new IndexOutOfRangeException();
							}
							if (!isCountResettable[num2])
							{
								Span<ICountResettableChecker> span2 = _countResettableCheckers.AsSpan();
								if (span2.Length < 1)
								{
									return false;
								}
								long num4 = 0L;
								while (true)
								{
									span2[(int)num4].ResetCount();
									if (num4 + 1L == (uint)span2.Length)
									{
										break;
									}
									num4++;
								}
								return false;
							}
							return false;
						}
					}
					if (num + 1L == (uint)span.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			else
			{
				logicType = _logicType;
			}
			if (logicType == SkillConditionLogicType.And)
			{
				IsOverrideEndTimeMs = false;
				return true;
			}
			hitCount = 0;
			IsOverrideTimeMs = false;
			return false;
		}

		private void CaptureOverrideTimeMs(ISkillConditionChecker checker)
		{
			if (!checker.IsOverrideTimeMs)
			{
				return;
			}
			if (IsOverrideTimeMs)
			{
				if (checker.OverrideTimeMs > OverrideTimeMs)
				{
					IsOverrideTimeMs = true;
					OverrideTimeMs = checker.OverrideTimeMs;
				}
			}
			else
			{
				IsOverrideTimeMs = true;
				OverrideTimeMs = checker.OverrideTimeMs;
			}
		}

		private void CaptureOverrideEndTimeMs(ISkillConditionChecker checker)
		{
			if (!checker.IsOverrideEndTimeMs)
			{
				return;
			}
			if (IsOverrideEndTimeMs)
			{
				if (checker.OverrideEndTimeMs > OverrideEndTimeMs)
				{
					IsOverrideEndTimeMs = true;
					OverrideEndTimeMs = checker.OverrideEndTimeMs;
				}
			}
			else
			{
				IsOverrideEndTimeMs = true;
				OverrideEndTimeMs = checker.OverrideEndTimeMs;
			}
		}

		public virtual void Reset()
		{
			ISkillConditionChecker[] checkers = _checkers;
			IsOverrideTimeMs = false;
			OverrideTimeMs = 0;
			IsOverrideEndTimeMs = false;
			OverrideEndTimeMs = 0;
			Span<ISkillConditionChecker> span = checkers.AsSpan();
			if (span.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				span[(int)num].Reset();
				if (num + 1L == (uint)span.Length)
				{
					break;
				}
				num++;
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Cpp2CS.Layouts;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace FTLiveSimulator
{
	[Serializable]
	public class JudgementTimingController
	{
		private struct PercentEnhanceEntry
		{
			public JudgementTiming Timing;

			public PercentTimingChange Change;
		}

		private struct PercentTimingChange : IJudgementTimingChangeParameter
		{
			private NoteSimulateJudgement _TargetJudgement;

			private int _AddBeforeJudgeTimeMs;

			private int _AddAfterJudgeTimeMs;

			public NoteSimulateJudgement TargetJudgement => _TargetJudgement;

			public int AddBeforeJudgeTimeMs => _AddBeforeJudgeTimeMs;

			public int AddAfterJudgeTimeMs => _AddAfterJudgeTimeMs;

			public PercentTimingChange(NoteSimulateJudgement target, int addBefore, int addAfter)
			{
				this._TargetJudgement = target;
				this._AddBeforeJudgeTimeMs = addBefore;
				this._AddAfterJudgeTimeMs = addAfter;
			}

			public void OnJudgement(int factorId, INoteSimulateResult result)
			{
			}
		}

		private readonly IReadOnlyDictionary<NoteJudgementType, JudgementTiming> _judgementTimingDictionary;

		[SerializeField]
		private JudgementTiming[] _judgementTimingArray;

		private int _idCounter;

		private readonly Dictionary<int, IJudgementTimingChangeParameter> _judgementTimingChangeParameters = new Dictionary<int, IJudgementTimingChangeParameter>(3);

		private List<int> _removeIdList = new List<int>(2);

		private static readonly NoteSimulateJudgement[] RelaxTargetJudgements = new NoteSimulateJudgement[4]
		{
			NoteSimulateJudgement.Just,
			NoteSimulateJudgement.Perfect,
			NoteSimulateJudgement.Great,
			NoteSimulateJudgement.Good
		};

		private readonly Dictionary<int, List<PercentEnhanceEntry>> _percentEnhanceReversal = new Dictionary<int, List<PercentEnhanceEntry>>(2);

		public IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> JudgementTimingDictionary { get; }

		public JudgementTimingController(IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> judgementParameterDictionary)
		{
			Dictionary<NoteJudgementType, JudgementTiming> dictionary = new Dictionary<NoteJudgementType, JudgementTiming>(judgementParameterDictionary.Count);
			foreach (KeyValuePair<NoteJudgementType, IJudgementTimingParameter> item in judgementParameterDictionary)
			{
				item.Deconstruct(out var key, out var value);
				JudgementTiming value2 = new JudgementTiming(key, value);
				dictionary[key] = value2;
			}
			_judgementTimingArray = dictionary.Select((KeyValuePair<NoteJudgementType, JudgementTiming> _) => _.Value).ToArray();
			_judgementTimingDictionary = dictionary;
			JudgementTimingDictionary = ((IEnumerable<KeyValuePair<NoteJudgementType, JudgementTiming>>)dictionary).ToDictionary((Func<KeyValuePair<NoteJudgementType, JudgementTiming>, NoteJudgementType>)((KeyValuePair<NoteJudgementType, JudgementTiming> _) => _.Key), (Func<KeyValuePair<NoteJudgementType, JudgementTiming>, IJudgementTimingParameter>)((KeyValuePair<NoteJudgementType, JudgementTiming> _) => _.Value));
		}

		public int EnhanceJudgement(IJudgementTimingChangeParameter parameter)
		{
			int idCounter = _idCounter;
			Dictionary<int, IJudgementTimingChangeParameter> judgementTimingChangeParameters = _judgementTimingChangeParameters;
			_idCounter = idCounter + 1;
			judgementTimingChangeParameters[idCounter + 1] = parameter;
			using (ValueEnumerator<FromEnumerable<JudgementTiming>, JudgementTiming> valueEnumerator = _judgementTimingDictionary.Values.AsValueEnumerable().GetEnumerator<FromEnumerable<JudgementTiming>, JudgementTiming>())
			{
				while (true)
				{
					bool flag = valueEnumerator.MoveNext();
					JudgementTiming current = valueEnumerator.Current;
					if (!flag)
					{
						break;
					}
					current.ApplyEnhanceParameter(parameter);
				}
			}
			return idCounter + 1;
		}

		public void DisableChangeJudgement(int uniqueId)
		{
			IJudgementTimingChangeParameter parameter = _judgementTimingChangeParameters[uniqueId];
			using (ValueEnumerator<FromEnumerable<JudgementTiming>, JudgementTiming> valueEnumerator = _judgementTimingDictionary.Values.AsValueEnumerable().GetEnumerator<FromEnumerable<JudgementTiming>, JudgementTiming>())
			{
				while (true)
				{
					bool flag = valueEnumerator.MoveNext();
					JudgementTiming current = valueEnumerator.Current;
					if (!flag)
					{
						break;
					}
					current.DisableChangeParameter(parameter);
				}
			}
			_removeIdList.Add(uniqueId);
		}

		public void SetEnableJudgement(NoteSimulateJudgement judgement, bool isEnable)
		{
			using ValueEnumerator<FromEnumerable<JudgementTiming>, JudgementTiming> valueEnumerator = _judgementTimingDictionary.Values.AsValueEnumerable().GetEnumerator<FromEnumerable<JudgementTiming>, JudgementTiming>();
			while (true)
			{
				bool flag = valueEnumerator.MoveNext();
				JudgementTiming current = valueEnumerator.Current;
				if (!flag)
				{
					break;
				}
				current.SetEnableJudgement(judgement, isEnable);
			}
		}

		public void OnJudgementNote(INoteSimulateResult result)
		{
			using ValueEnumerator<FromDictionary<int, IJudgementTimingChangeParameter>, KeyValuePair<int, IJudgementTimingChangeParameter>> valueEnumerator = _judgementTimingChangeParameters.AsValueEnumerable().GetEnumerator<FromDictionary<int, IJudgementTimingChangeParameter>, KeyValuePair<int, IJudgementTimingChangeParameter>>();
			while (true)
			{
				bool flag = valueEnumerator.MoveNext();
				KeyValuePair<int, IJudgementTimingChangeParameter> current = valueEnumerator.Current;
				if (!flag)
				{
					break;
				}
				if (!_removeIdList.Contains(current.Key))
				{
					current.Value.OnJudgement(current.Key, result);
				}
			}
		}

		public void OnFrameFinish()
		{
			foreach (int removeId in _removeIdList)
			{
				bool flag = _judgementTimingChangeParameters.Remove(removeId);
			}
			_removeIdList.Clear();
		}

		public int EnhanceJudgementByPercent(float factor, NoteSimulateJudgement minimumJudgement)
		{
			double num16 = default;
			int baseAfterJudgeTimeMs = default;
			int idCounter = _idCounter;
			_idCounter = idCounter + 1;
			List<PercentEnhanceEntry> list = new List<PercentEnhanceEntry>();
			ValueEnumerable<FromEnumerable<JudgementTiming>, JudgementTiming> valueEnumerable = _judgementTimingDictionary.Values.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<JudgementTiming>, JudgementTiming> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromEnumerable<JudgementTiming> fromEnumerable = valueEnumerable.Enumerator)
			{
				JudgementTiming current;
				while (fromEnumerable.TryGetNext(out current))
				{
					IJudgementTimingUnit[] judgementTimingSortedUnits = current.JudgementTimingSortedUnits;
					int num3;
					int num4;
					if (judgementTimingSortedUnits.Length < 1)
					{
						num3 = 0;
						num4 = 0;
					}
					else
					{
						long num = 0L;
						int num2 = 0;
						IJudgementTimingUnit judgementTimingUnit;
						while (true)
						{
							judgementTimingUnit = judgementTimingSortedUnits[(nint)num];
							if (judgementTimingUnit.Judgement == NoteSimulateJudgement.Miss)
							{
								break;
							}
							if (num2 + 1 >= judgementTimingSortedUnits.Length)
							{
								num3 = 0;
								num4 = 0;
								goto IL_01ad;
							}
							num = (uint)(num2 + 1);
							num2++;
						}
						num3 = judgementTimingUnit.BeforeJudgeTimeMs;
						num4 = judgementTimingUnit.AfterJudgeTimeMs;
					}
					IL_01ad:
					NoteSimulateJudgement[] relaxTargetJudgements = RelaxTargetJudgements;
					if (relaxTargetJudgements.Length < 1)
					{
						continue;
					}
					long num5 = 0L;
					while (true)
					{
						NoteSimulateJudgement noteSimulateJudgement = relaxTargetJudgements[(nint)num5];
						if (noteSimulateJudgement >= minimumJudgement)
						{
							IJudgementTimingUnit[] judgementTimingSortedUnits2 = current.JudgementTimingSortedUnits;
							if (judgementTimingSortedUnits2.Length >= 1)
							{
								long num6 = 0L;
								int num7 = 0;
								while (true)
								{
									IJudgementTimingUnit judgementTimingUnit2 = judgementTimingSortedUnits2[(nint)num6];
									if (judgementTimingUnit2.Judgement != noteSimulateJudgement)
									{
										if (num7 + 1 >= judgementTimingSortedUnits2.Length)
										{
											break;
										}
										num6 = (uint)(num7 + 1);
										num7++;
										continue;
									}
									if (!(judgementTimingUnit2 is JudgementTimingUnit))
									{
										throw new InvalidCastException();
									}
									JudgementTimingUnit judgementTimingUnit3 = judgementTimingUnit2 as JudgementTimingUnit;
									int beforeJudgeTimeMs = ((IJudgementTimingUnit)judgementTimingUnit3).BeforeJudgeTimeMs;
									int afterJudgeTimeMs = ((IJudgementTimingUnit)judgementTimingUnit3).AfterJudgeTimeMs;
									int baseBeforeJudgeTimeMs = judgementTimingUnit3.BaseBeforeJudgeTimeMs;
									float num8 = (float)baseBeforeJudgeTimeMs * factor;
									double num10;
									double num11;
									if (!(num8 >= 0f))
									{
										double num9 = Math.Truncate(num8);
										if ((((double)num8 != num9) ? ((double)num8 - num9) : (((double)num8 == 0.0) ? ((double)num8) : ((!((double)num8 < 0.0)) ? 0.0 : -0.0))) == -0.5)
										{
											num10 = num9 + -1.0;
											goto IL_0529;
										}
										num11 = Math.Ceiling((double)num8 + -0.5);
									}
									else
									{
										double num12 = Math.Truncate(num8);
										if ((((double)num8 != num12) ? ((double)num8 - num12) : (((double)num8 == 0.0) ? ((double)num8) : ((!((double)num8 < 0.0)) ? 0.0 : -0.0))) == 0.5)
										{
											num10 = num12 + 1.0;
											goto IL_0529;
										}
										num11 = Math.Floor((double)num8 + 0.5);
									}
									goto IL_0616;
									IL_07ef:
									double num13 = Math.Truncate((float)baseAfterJudgeTimeMs * factor);
									double num14 = num13;
									double num15 = (((((num14 != num14) ? 0L : ((!(num14 < 9.223372036854776E+18)) ? long.MaxValue : ((num14 > -9.223372036854776E+18) ? ((long)num14) : long.MinValue))) & 1L) != 0L) ? num16 : num13);
									goto IL_08dc;
									IL_0529:
									double num17 = Math.Truncate((float)baseBeforeJudgeTimeMs * factor);
									double num18 = num17;
									num11 = (((((num18 != num18) ? 0L : ((!(num18 < 9.223372036854776E+18)) ? long.MaxValue : ((num18 > -9.223372036854776E+18) ? ((long)num18) : long.MinValue))) & 1L) != 0L) ? num10 : num17);
									IL_0616:
									baseAfterJudgeTimeMs = judgementTimingUnit3.BaseAfterJudgeTimeMs;
									float num19 = (float)baseAfterJudgeTimeMs * factor;
									if (!(num19 >= 0f))
									{
										double num20 = Math.Truncate(num19);
										if ((((double)num19 != num20) ? ((double)num19 - num20) : (((double)num19 == 0.0) ? ((double)num19) : ((!((double)num19 < 0.0)) ? 0.0 : -0.0))) == -0.5)
										{
											num16 = num20 + -1.0;
											goto IL_07ef;
										}
										num15 = Math.Ceiling((double)num19 + -0.5);
									}
									else
									{
										double num21 = Math.Truncate(num19);
										if ((((double)num19 != num21) ? ((double)num19 - num21) : (((double)num19 == 0.0) ? ((double)num19) : ((!((double)num19 < 0.0)) ? 0.0 : -0.0))) == 0.5)
										{
											num16 = num21 + 1.0;
											goto IL_07ef;
										}
										num15 = Math.Floor((double)num19 + 0.5);
									}
									IL_08dc:
									int num22;
									if (num11 == double.PositiveInfinity)
									{
										num22 = int.MinValue;
									}
									else
									{
										double num23 = num11;
										num22 = ((num23 == num23) ? ((!(num23 < 2147483648.0)) ? int.MaxValue : ((num23 > -2147483648.0) ? ((int)num23) : int.MinValue)) : 0);
									}
									int num24 = num22;
									if (((num24 + beforeJudgeTimeMs <= num3) ? num24 : (num3 - beforeJudgeTimeMs)) <= 0)
									{
										int num25;
										if (num15 == double.PositiveInfinity)
										{
											num25 = int.MinValue;
										}
										else
										{
											double num26 = num15;
											num25 = ((num26 == num26) ? ((!(num26 < 2147483648.0)) ? int.MaxValue : ((num26 > -2147483648.0) ? ((int)num26) : int.MinValue)) : 0);
										}
										int num27 = num25;
										if (((num27 + afterJudgeTimeMs <= num4) ? num27 : (num4 - afterJudgeTimeMs)) < 1)
										{
											break;
										}
									}
									int num28;
									if (num15 == double.PositiveInfinity)
									{
										num28 = int.MinValue;
									}
									else
									{
										double num29 = num15;
										num28 = ((num29 == num29) ? ((!(num29 < 2147483648.0)) ? int.MaxValue : ((num29 > -2147483648.0) ? ((int)num29) : int.MinValue)) : 0);
									}
									int num30 = num28;
									int num31 = ((num30 + afterJudgeTimeMs <= num4) ? num30 : (num4 - afterJudgeTimeMs));
									int addAfter = num31 & ~((int)((uint)num31 >> 31 << 31) >> 31);
									int num32;
									if (num11 == double.PositiveInfinity)
									{
										num32 = int.MinValue;
									}
									else
									{
										double num33 = num11;
										num32 = ((num33 == num33) ? ((!(num33 < 2147483648.0)) ? int.MaxValue : ((num33 > -2147483648.0) ? ((int)num33) : int.MinValue)) : 0);
									}
									int num34 = num32;
									int num35 = ((num34 + beforeJudgeTimeMs <= num3) ? num34 : (num3 - beforeJudgeTimeMs));
									int addBefore = num35 & ~((int)((uint)num35 >> 31 << 31) >> 31);
									object parameter = new PercentTimingChange(noteSimulateJudgement, addBefore, addAfter);
									current.ApplyEnhanceParameter((IJudgementTimingChangeParameter)parameter);
									int version = Unsafe.As<Cpp2CS.Layouts.System_Collections_Generic_List_1<PercentEnhanceEntry>>(list)._version;
									PercentEnhanceEntry[] items = Unsafe.As<Cpp2CS.Layouts.System_Collections_Generic_List_1<PercentEnhanceEntry>>(list)._items;
									Unsafe.As<Cpp2CS.Layouts.System_Collections_Generic_List_1<PercentEnhanceEntry>>(list)._version = version + 1;
									int count = list.Count;
									int capacity = list.Capacity;
									if ((uint)list.Count < (uint)capacity)
									{
										Unsafe.As<Cpp2CS.Layouts.System_Collections_Generic_List_1<PercentEnhanceEntry>>(list)._size = count + 1;
										items[count].Timing = current;
										items[count].Change = new PercentTimingChange(noteSimulateJudgement, addBefore, addAfter);
									}
									else
									{
										list.Add(new PercentEnhanceEntry
										{
											Timing = current,
											Change = new PercentTimingChange(noteSimulateJudgement, addBefore, addAfter)
										});
									}
									break;
								}
							}
						}
						if (num5 + 1L >= relaxTargetJudgements.Length)
						{
							break;
						}
						num5++;
					}
				}
			}
			_percentEnhanceReversal[idCounter + 1] = list;
			return idCounter + 1;
		}

		public void DisablePercentEnhancement(int uniqueId)
		{
			if (!_percentEnhanceReversal.TryGetValue(uniqueId, out var value))
			{
				return;
			}
			foreach (PercentEnhanceEntry item in value)
			{
				object parameter = item.Change;
				item.Timing.DisableChangeParameter((IJudgementTimingChangeParameter)parameter);
			}
			bool flag = _percentEnhanceReversal.Remove(uniqueId);
		}
	}
}

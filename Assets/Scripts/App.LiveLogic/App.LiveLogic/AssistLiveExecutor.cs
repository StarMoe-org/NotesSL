using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using FTLiveSimulator;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic
{
	[Serializable]
	public sealed class AssistLiveExecutor : LiveExecutor
	{
		private sealed class AssistOffsetProvider : IJudgementAreaOffsetProvider
		{
			private readonly float _slideOffsetMinNoteLaneWidth;

			private readonly float _slideOffsetMaxNoteLaneWidth;

			private const int OffsetTypeCount = 10;

			private readonly Vector2[] _offsets = new Vector2[10];

			private bool _initialized;

			public void UpdateOffsets(IReadOnlyDictionary<JudgementAreaOffsetType, Vector2> offsetDict)
			{
				for (int i = 0; i < OffsetTypeCount; i++)
				{
					_offsets[i] = Vector2.zero;
				}
				foreach (KeyValuePair<JudgementAreaOffsetType, Vector2> pair in offsetDict.AsValueEnumerable())
				{
					_offsets[(int)pair.Key] = pair.Value;
				}
				_initialized = true;
			}

			public Vector2 GetJudgementAreaOffset(JudgementAreaOffsetType offsetType, float noteWidth)
			{
				float y;
				float x3;
				if (_initialized)
				{
					Vector2[] offsets = _offsets;
					if (offsetType == JudgementAreaOffsetType.Slide)
					{
						int num = offsets.Length;
						if (6u >= (uint)num)
						{
							throw new IndexOutOfRangeException();
						}
						if (num == 7)
						{
							throw new IndexOutOfRangeException();
						}
						float slideOffsetMinNoteLaneWidth = _slideOffsetMinNoteLaneWidth;
						float slideOffsetMaxNoteLaneWidth = _slideOffsetMaxNoteLaneWidth;
						float x = offsets[6].x;
						float x2 = offsets[7].x;
						float num2 = ((slideOffsetMinNoteLaneWidth != slideOffsetMaxNoteLaneWidth) ? (((noteWidth - slideOffsetMinNoteLaneWidth) / (slideOffsetMaxNoteLaneWidth - slideOffsetMinNoteLaneWidth) < 0f) ? 0f : ((!((noteWidth - slideOffsetMinNoteLaneWidth) / (slideOffsetMaxNoteLaneWidth - slideOffsetMinNoteLaneWidth) > 1f)) ? ((noteWidth - slideOffsetMinNoteLaneWidth) / (slideOffsetMaxNoteLaneWidth - slideOffsetMinNoteLaneWidth)) : 1f)) : 0f);
						y = offsets[6].y;
						x3 = x + (x2 - x) * ((!(num2 < 0f)) ? num2 : 0f);
					}
					else
					{
						x3 = offsets[(int)offsetType].x;
						y = offsets[(int)offsetType].y;
					}
				}
				else
				{
					x3 = Vector2.zero.x;
					y = Vector2.zero.y;
				}
				return new Vector2
				{
					x = x3,
					y = y
				};
			}
		}

		private int _initFactorListCapacity = 3;

		[SerializeField]
		private LiveAssistLevelAdjuster _liveAssistLevelAdjuster;

		private JudgementTimingController[] _judgementTimingControllerArray;

		private int _maxAssistLevel;

		private int _registerId;

		private int _currentAssistLevel;

		private int _currentAssistPoint;

		private int _playMaxAssistLevel;

		private Dictionary<int, List<int>> _factorIdListDictionary;

		private Stack<List<int>> _getFactorIdListStack = new Stack<List<int>>(3);

		[SerializeField]
		private AssistOffsetProvider _offsetProvider;

		private IReadOnlyDictionary<JudgementAreaOffsetType, Vector2>[] _offsetDictionaryArray;

		private int _prevOffsetAssistLevel = -1;

		private int _prevTimingAssistLevel = -1;

		public int CurrentAssistLevel => _currentAssistLevel;

		public int CurrentAssistPoint => _currentAssistPoint;

		public void OverrideCurrentAssistLevelAndPoint(int level, int point)
		{
			LiveAssistLevelAdjuster liveAssistLevelAdjuster = _liveAssistLevelAdjuster;
			int playMaxAssistLevel = _playMaxAssistLevel;
			liveAssistLevelAdjuster.OverrideState(level, point);
			_currentAssistLevel = level;
			_currentAssistPoint = point;
			if (playMaxAssistLevel < level)
			{
				_playMaxAssistLevel = level;
			}
		}

		protected override void OnInitialize(IReadOnlyLiveSettings liveSettings)
		{
			NoteJudgementConverter noteJudgementConverter = _noteJudgementConverter;
			_playMaxAssistLevel = 0;
			int registerId = noteJudgementConverter.RegisterConvertJudgementFunc(OnConvertedJudgementFunc, insertAtHead: false);
			Dictionary<int, List<int>> factorIdListDictionary = _factorIdListDictionary;
			_registerId = registerId;
			if (factorIdListDictionary == null || _getFactorIdListStack == null)
			{
				return;
			}
			foreach (List<int> value in factorIdListDictionary.Values)
			{
				Stack<List<int>> getFactorIdListStack = _getFactorIdListStack;
				value.Clear();
				getFactorIdListStack.Push(value);
			}
			_factorIdListDictionary.Clear();
		}

		protected override void OnUpdate(IReadOnlyLiveExecutorFrameResult result)
		{
			LiveAssistLevelAdjuster.IResult result2 = _liveAssistLevelAdjuster.Update(result);
			_currentAssistLevel = result2.AssistLevel;
			int assistPoint = result2.AssistPoint;
			int currentAssistLevel = _currentAssistLevel;
			int playMaxAssistLevel = _playMaxAssistLevel;
			_currentAssistPoint = assistPoint;
			if (currentAssistLevel > playMaxAssistLevel)
			{
				_playMaxAssistLevel = currentAssistLevel;
			}
			LiveExecutorFrameResult frameResult = _frameResult;
			frameResult.AssistLevel = currentAssistLevel;
			frameResult.AssistPoint = assistPoint;
			int perfectContinueCount = result2.PerfectContinueCount;
			AssistOffsetProvider offsetProvider = _offsetProvider;
			int currentAssistLevel2 = _currentAssistLevel;
			frameResult.PerfectContinueCount = perfectContinueCount;
			long num;
			if (offsetProvider == null)
			{
				num = (uint)currentAssistLevel2;
			}
			else if (currentAssistLevel2 == _prevOffsetAssistLevel)
			{
				num = (uint)currentAssistLevel2;
			}
			else
			{
				IReadOnlyDictionary<JudgementAreaOffsetType, Vector2>[] offsetDictionaryArray = _offsetDictionaryArray;
				if (offsetDictionaryArray == null)
				{
					num = (uint)currentAssistLevel2;
					_prevOffsetAssistLevel = currentAssistLevel2;
				}
				else if (currentAssistLevel2 >= offsetDictionaryArray.Length)
				{
					num = (uint)currentAssistLevel2;
					_prevOffsetAssistLevel = currentAssistLevel2;
				}
				else
				{
					offsetProvider.UpdateOffsets(offsetDictionaryArray[currentAssistLevel2]);
					currentAssistLevel2 = _currentAssistLevel;
					num = (uint)currentAssistLevel2;
					_prevOffsetAssistLevel = currentAssistLevel2;
				}
			}
			if (currentAssistLevel2 != _prevTimingAssistLevel)
			{
				JudgementTimingController judgementTimingController = _judgementTimingControllerArray[(nint)num];
				LiveSimulator.UpdateEffectiveTimingForAllNotes(judgementTimingController.JudgementTimingDictionary);
				_prevTimingAssistLevel = _currentAssistLevel;
			}
		}

		public override int EnhanceJudgementTiming(IJudgementTimingChangeParameter parameter, bool isGekisouSkill = false)
		{
			int num = base.EnhanceJudgementTiming(parameter, isGekisouSkill);
			Stack<List<int>> getFactorIdListStack = _getFactorIdListStack;
			List<int> list = ((getFactorIdListStack.Count <= 0) ? new List<int>(_initFactorListCapacity) : getFactorIdListStack.Pop());
			Span<JudgementTimingController> span = _judgementTimingControllerArray.AsSpan();
			if (span.Length >= 1)
			{
				int num2 = span.Length;
				int num3 = 0;
				while (true)
				{
					list.Add(span[num3].EnhanceJudgement(parameter));
					if (num2 == 1)
					{
						break;
					}
					num3++;
					num2 += -1;
				}
				_factorIdListDictionary.Add(num, list);
				return num;
			}
			_factorIdListDictionary.Add(num, list);
			return num;
		}

		public override void DisableEnhanceJudgementTiming(int uniqueId)
		{
			List<int> list = _factorIdListDictionary[uniqueId];
			bool flag = _factorIdListDictionary.Remove(uniqueId);
			_getFactorIdListStack.Push(list);
			if ((uint)_maxAssistLevel >> 31 << 31 == 0)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					JudgementTimingController[] judgementTimingControllerArray = _judgementTimingControllerArray;
					if ((uint)num >= (uint)judgementTimingControllerArray.Length)
					{
						throw new IndexOutOfRangeException();
					}
					if (list == null)
					{
						throw new NullReferenceException();
					}
					judgementTimingControllerArray[(nint)num2].DisableChangeJudgement(list[num]);
					if (num + 1 > _maxAssistLevel)
					{
						break;
					}
					num2 = (uint)(num + 1);
					num++;
				}
				base.DisableEnhanceJudgementTiming(uniqueId);
			}
			else
			{
				base.DisableEnhanceJudgementTiming(uniqueId);
			}
		}

		private NoteSimulateJudgement OnConvertedJudgementFunc(int funcId, INoteSimulateJudgementResult judgementResult)
		{
			NoteSimulateJudgement judgement = judgementResult.Judgement;
			NoteJudgementType judgementType;
			(NoteSimulateJudgement, bool) tuple;
			if ((uint)(judgement + 1) <= 8u)
			{
				if ((((uint)(1 << (int)(judgement + 1)) >> 2) & 0x1F) << 2 == 0)
				{
					tuple = new global::System.ValueTuple<NoteSimulateJudgement, bool>
					{
						Item1 = judgement
					};
					return tuple.Item1;
				}
				if (_currentAssistLevel == 0)
				{
					tuple = new global::System.ValueTuple<NoteSimulateJudgement, bool>
					{
						Item1 = judgement
					};
					return tuple.Item1;
				}
				judgementType = judgementResult.JudgementType;
				if ((uint)judgementType <= 15u)
				{
					if ((((((uint)(1 << (int)judgementType) >> 1) & 3) << 1) | ((((uint)(1 << (int)judgementType) >> 5) & 1) << 5) | ((((uint)(1 << (int)judgementType) >> 10) & 7) << 10) | ((((uint)(1 << (int)judgementType) >> 15) & 1) << 15)) != 0)
					{
						goto IL_0368;
					}
					if (judgementType == NoteJudgementType.None)
					{
						tuple = new global::System.ValueTuple<NoteSimulateJudgement, bool>
						{
							Item1 = judgement
						};
						return tuple.Item1;
					}
					if ((((((uint)(1 << (int)judgementType) >> 3) & 3) << 3) | ((((uint)(1 << (int)judgementType) >> 6) & 0xF) << 6)) != 0)
					{
						throw new ArgumentOutOfRangeException();
					}
				}
				if ((uint)(judgementType + -23) > 4294967293u)
				{
					goto IL_0368;
				}
				throw new ArgumentOutOfRangeException();
			}
			throw new ArgumentOutOfRangeException();
			IL_0368:
			tuple = ResolveAssistJudgement(baseParam: _judgementTimingControllerArray[0].JudgementTimingDictionary[judgementType], currentParam: _judgementTimingControllerArray[_currentAssistLevel].JudgementTimingDictionary[judgementType], originalJudgement: judgement, diffTimeMs: judgementResult.JudgementDiffTimeMs, isEasyFlickJudgement: judgementResult.IsEasyFlickJudgement);
			if ((ulong)(byte)((tuple.Item2 ? 1 : 0) & 1) << 32 == 0L)
			{
				return tuple.Item1;
			}
			int id = judgementResult.Note.Id;
			_dynamicParameterDictionary[id].EnableAssistJudgementFlag();
			return tuple.Item1;
		}

		public static (NoteSimulateJudgement result, bool isAssist) ResolveAssistJudgement(NoteSimulateJudgement originalJudgement, int diffTimeMs, bool isEasyFlickJudgement, IJudgementTimingParameter baseParam, IJudgementTimingParameter currentParam)
		{
			int num = baseParam.JudgementTimingSortedUnits.Length;
			NoteSimulateJudgement noteSimulateJudgement2;
			bool item;
			(NoteSimulateJudgement, bool) tuple;
			if (!(num < 1))
			{
				int num2 = 0;
				long num3 = 0L;
				NoteSimulateJudgement noteSimulateJudgement = originalJudgement;
				while (true)
				{
					IJudgementTimingUnit judgementTimingUnit = baseParam.JudgementTimingSortedUnits[~num2 + num];
					NoteSimulateJudgement judgement = judgementTimingUnit.Judgement;
					if (judgement <= NoteSimulateJudgement.Perfect && judgement > originalJudgement)
					{
						int beforeJudgeTimeMs = judgementTimingUnit.BeforeJudgeTimeMs;
						int afterJudgeTimeMs = judgementTimingUnit.AfterJudgeTimeMs;
						if ((((0 - beforeJudgeTimeMs <= diffTimeMs) ? (((diffTimeMs < 0) ? 1 : 0) & 1) : 0) & 1) != 0 || (((afterJudgeTimeMs < diffTimeMs) ? 1 : (((diffTimeMs < 0) ? 1 : 0) & 1)) & 1) == 0)
						{
							noteSimulateJudgement = judgementTimingUnit.Judgement;
						}
					}
					if (num3 + 1L == (uint)num)
					{
						break;
					}
					num2++;
					num3++;
				}
				if (num < 1)
				{
					noteSimulateJudgement2 = originalJudgement;
				}
				else
				{
					int num4 = 0;
					long num5 = 0L;
					noteSimulateJudgement2 = originalJudgement;
					while (true)
					{
						IJudgementTimingUnit judgementTimingUnit2 = currentParam.JudgementTimingSortedUnits[~num4 + num];
						NoteSimulateJudgement judgement2 = judgementTimingUnit2.Judgement;
						if (judgement2 <= NoteSimulateJudgement.Perfect && judgement2 > originalJudgement)
						{
							int beforeJudgeTimeMs2 = judgementTimingUnit2.BeforeJudgeTimeMs;
							int afterJudgeTimeMs2 = judgementTimingUnit2.AfterJudgeTimeMs;
							if ((((0 - beforeJudgeTimeMs2 <= diffTimeMs) ? (((diffTimeMs < 0) ? 1 : 0) & 1) : 0) & 1) != 0 || (((afterJudgeTimeMs2 < diffTimeMs) ? 1 : (((diffTimeMs < 0) ? 1 : 0) & 1)) & 1) == 0)
							{
								noteSimulateJudgement2 = judgementTimingUnit2.Judgement;
							}
						}
						if (num5 + 1L == (uint)num)
						{
							break;
						}
						num4++;
						num5++;
					}
				}
				if (noteSimulateJudgement2 <= noteSimulateJudgement)
				{
					if (noteSimulateJudgement2 == originalJudgement)
					{
						goto IL_041b;
					}
					item = false;
				}
				else
				{
					item = true;
				}
				tuple = default;
				return (result: noteSimulateJudgement2, isAssist: item);
			}
			IL_041b:
			if (isEasyFlickJudgement)
			{
				noteSimulateJudgement2 = NoteSimulateJudgement.Great;
				item = true;
			}
			else
			{
				noteSimulateJudgement2 = originalJudgement;
				item = false;
			}
			tuple = default;
			return (result: noteSimulateJudgement2, isAssist: item);
		}

		protected override IJudgementAreaOffsetProvider CreateJudgementAreaOffsetProvider(IReadOnlyLiveSettings liveSettings, int laneCount)
		{
			return _offsetProvider;
		}
	}
}

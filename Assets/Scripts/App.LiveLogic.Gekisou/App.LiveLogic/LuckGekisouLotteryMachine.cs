using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using App.LiveBase;
using App.LiveLogic.Gekisou;
using FTLiveSimulator;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic
{
	public class LuckGekisouLotteryMachine : ILuckMinimumResultHandle
	{
		private struct MinimumResultEntry
		{
			public ChanceNoteLotResult Result;

			public int RemainingCount;
		}

		private readonly LotteryTable<BasePointLotteryItem> _goodTable;

		private readonly LotteryTable<BasePointLotteryItem> _greatTable;

		private readonly LotteryTable<BasePointLotteryItem> _perfectTable;

		private readonly LotteryTable<BasePointLotteryItem> _holdTable;

		private readonly LuckSkillLotteryTable<LuckBonusLotteryItem> _luckNormalBonus;

		private readonly LuckSkillLotteryTable<LuckBonusLotteryItem> _luckLowBonus;

		private readonly LuckSkillLotteryTable<LuckBonusLotteryItem> _luckThirdBonus;

		private readonly LuckSkillLotteryTable<LuckBonusLotteryItem> _luckSecondBonus;

		private readonly LuckSkillLotteryTable<LuckBonusLotteryItem> _luckRushBonus;

		private readonly Func<int> _randomProvider;

		private ChanceNoteLotResult _currentLotteryMinimumResult;

		private readonly Func<LuckBonusLotteryItem, bool> _shouldIncludeForMinimumCached;

		private readonly Dictionary<int, MinimumResultEntry> _minimumResultDictionary = new Dictionary<int, MinimumResultEntry>(3);

		private int _minimumResultIdCounter;

		private readonly List<int> _consumeTargetIdsBuffer = new List<int>(3);

		private readonly Dictionary<int, int> _lastConsumedTimeMsDictionary = new Dictionary<int, int>(3);

		private bool ShouldIncludeForMinimum(LuckBonusLotteryItem item)
		{
			return item.Bonus >= _currentLotteryMinimumResult;
		}

		public void SetWeightBuff(int percent)
		{
			_luckNormalBonus.SetWeightBuff((float)percent / 100f);
			_luckLowBonus.SetWeightBuff((float)percent / 100f);
			_luckThirdBonus.SetWeightBuff((float)percent / 100f);
			_luckSecondBonus.SetWeightBuff((float)percent / 100f);
			_luckRushBonus.SetWeightBuff((float)percent / 100f);
		}

		public LuckGekisouLotteryMachine(ILuckNoteConfig config, Func<int> randomProvider)
		{
			_shouldIncludeForMinimumCached = ShouldIncludeForMinimum;
			_randomProvider = randomProvider;
			_goodTable = new LotteryTable<BasePointLotteryItem>(config.GetBasePoints(NoteSimulateJudgement.Good));
			_greatTable = new LotteryTable<BasePointLotteryItem>(config.GetBasePoints(NoteSimulateJudgement.Great));
			_perfectTable = new LotteryTable<BasePointLotteryItem>(config.GetBasePoints(NoteSimulateJudgement.Perfect));
			_holdTable = new LotteryTable<BasePointLotteryItem>(config.GetHoldBasePoints());
			_luckNormalBonus = new LuckSkillLotteryTable<LuckBonusLotteryItem>(config.GetLuckBonuses(ChanceLotType.None));
			_luckLowBonus = new LuckSkillLotteryTable<LuckBonusLotteryItem>(config.GetLuckBonuses(ChanceLotType.ChanceLow));
			_luckThirdBonus = new LuckSkillLotteryTable<LuckBonusLotteryItem>(config.GetLuckBonuses(ChanceLotType.RushThird));
			_luckSecondBonus = new LuckSkillLotteryTable<LuckBonusLotteryItem>(config.GetLuckBonuses(ChanceLotType.RushSecond));
			_luckRushBonus = new LuckSkillLotteryTable<LuckBonusLotteryItem>(config.GetLuckBonuses(ChanceLotType.RushFirst));
		}

		public ChanceNoteLotResult GetLuckBonus(ChanceLotType lotType, int judgementTimeMs)
		{
			return LotteryLuckBonus(lotType, judgementTimeMs);
		}

		private ChanceNoteLotResult LotteryLuckBonus(ChanceLotType lotType, int judgementTimeMs)
		{
			int randomValue = _randomProvider();
			ChanceNoteLotResult maxMinimumResult = GetMaxMinimumResult();
			LuckSkillLotteryTable<LuckBonusLotteryItem> bonusTable = GetBonusTable(lotType);
			ChanceNoteLotResult bonus;
			if (maxMinimumResult >= ChanceNoteLotResult.Hit)
			{
				_currentLotteryMinimumResult = maxMinimumResult;
				bonus = bonusTable.LotteryWithMinimum(randomValue, _shouldIncludeForMinimumCached).Bonus;
				ConsumeMinimumResultEntries(maxMinimumResult, judgementTimeMs);
			}
			else
			{
				bonus = bonusTable.Lottery(randomValue).Bonus;
			}
			return bonus;
		}

		public int EnableMinimumResult(int timeMs, ChanceNoteLotResult minimumResult, int effectLimitCount)
		{
			int minimumResultIdCounter = _minimumResultIdCounter;
			Dictionary<int, MinimumResultEntry> minimumResultDictionary = _minimumResultDictionary;
			_minimumResultIdCounter = minimumResultIdCounter + 1;
			minimumResultDictionary.Add(minimumResultIdCounter + 1, new MinimumResultEntry
			{
				Result = minimumResult,
				RemainingCount = ((effectLimitCount <= 0) ? (-1) : effectLimitCount)
			});
			return _minimumResultIdCounter;
		}

		public void DisableMinimumResult(int timeMs, int id)
		{
			_minimumResultDictionary.Remove(id);
		}

		public bool IsMinimumResultActive(int id)
		{
			return _minimumResultDictionary.ContainsKey(id);
		}

		public int GetLastConsumedTimeMs(int id)
		{
			if (_lastConsumedTimeMsDictionary.TryGetValue(id, out var value))
			{
				bool flag = _lastConsumedTimeMsDictionary.Remove(id);
				return value;
			}
			return -1;
		}

		private ChanceNoteLotResult GetMaxMinimumResult()
		{
			ChanceNoteLotResult maxResult = ChanceNoteLotResult.Miss;
			foreach (KeyValuePair<int, MinimumResultEntry> pair in _minimumResultDictionary.AsValueEnumerable())
			{
				ChanceNoteLotResult result = pair.Value.Result;
				if (result >= maxResult)
				{
					maxResult = result;
				}
			}
			return maxResult;
		}

		private void ConsumeMinimumResultEntries(ChanceNoteLotResult appliedMinimumResult, int judgementTimeMs)
		{
			_consumeTargetIdsBuffer.Clear();
			ValueEnumerable<FromDictionary<int, MinimumResultEntry>, KeyValuePair<int, MinimumResultEntry>> valueEnumerable = _minimumResultDictionary.AsValueEnumerable();
			ValueEnumerator<FromDictionary<int, MinimumResultEntry>, KeyValuePair<int, MinimumResultEntry>> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromDictionary<int, MinimumResultEntry> fromDictionary = valueEnumerable.Enumerator)
			{
				KeyValuePair<int, MinimumResultEntry> current;
				while (fromDictionary.TryGetNext(out current))
				{
					if (current.Value.Result <= appliedMinimumResult)
					{
						_consumeTargetIdsBuffer.Add(current.Key);
					}
				}
			}
			foreach (int item in _consumeTargetIdsBuffer)
			{
				MinimumResultEntry minimumResultEntry = _minimumResultDictionary[item];
				int remainingCount;
				if ((ulong)((uint)minimumResultEntry.RemainingCount >> 31) << 63 == 0L)
				{
					if (minimumResultEntry.RemainingCount == 1)
					{
						_lastConsumedTimeMsDictionary[item] = judgementTimeMs;
						bool flag = _minimumResultDictionary.Remove(item);
						continue;
					}
					remainingCount = minimumResultEntry.RemainingCount + -1;
				}
				else
				{
					remainingCount = minimumResultEntry.RemainingCount;
				}
				_minimumResultDictionary[item] = new MinimumResultEntry
				{
					Result = minimumResultEntry.Result,
					RemainingCount = remainingCount
				};
			}
		}

		private LuckSkillLotteryTable<LuckBonusLotteryItem> GetBonusTable(ChanceLotType lotType)
		{
			return lotType switch
			{
				ChanceLotType.RushFirst => _luckRushBonus, 
				ChanceLotType.RushSecond => _luckSecondBonus, 
				ChanceLotType.RushThird => _luckThirdBonus, 
				ChanceLotType.ChanceLow => _luckLowBonus, 
				ChanceLotType.None => _luckNormalBonus, 
				_ => throw new ArgumentOutOfRangeException("lotType", lotType, null), 
			};
		}

		public int GetBasePoint(NoteOperateType noteType, NoteSimulateJudgement judgement)
		{
			if (noteType > NoteOperateType.HiddenSlideBegin)
			{
				if ((uint)(noteType + -100) >= 6u && noteType != NoteOperateType.HiddenSlideEnd && (uint)(noteType + -123) <= 4294967293u)
				{
					goto IL_00ca;
				}
			}
			else if (noteType != NoteOperateType.None && noteType != NoteOperateType.HiddenSlideBegin)
			{
				goto IL_00ca;
			}
			return 0;
			IL_00ca:
			if ((uint)(judgement + 1) < 9u && ((263u >> (int)(judgement + 1)) & 1) != 0)
			{
				return 0;
			}
			if (noteType != NoteOperateType.SlideConnection && noteType != NoteOperateType.Combo && (uint)noteType >> 2 << 2 != 60)
			{
				return GetBasePoint(judgement);
			}
			return GetBasePointByHold();
		}

		private int GetBasePointByHold()
		{
			Func<int> randomProvider = _randomProvider;
			return _holdTable.Lottery(randomProvider()).Point;
		}

		private int GetBasePoint(NoteSimulateJudgement judgement)
		{
			int randomValue = _randomProvider();
			if ((uint)(judgement + -5) >= 2u)
			{
				return judgement switch
				{
					NoteSimulateJudgement.Good => _goodTable.Lottery(randomValue).Point, 
					NoteSimulateJudgement.Great => _greatTable.Lottery(randomValue).Point, 
					_ => 0, 
				};
			}
			return _perfectTable.Lottery(randomValue).Point;
		}
	}
}

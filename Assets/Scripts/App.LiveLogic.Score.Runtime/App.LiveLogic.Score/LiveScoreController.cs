using System;
using System.Collections.Generic;
using App.LiveBase;
using FTLiveSimulator;
using LiveLogger;
using UnityEngine;

namespace App.LiveLogic.Score
{
	[Serializable]
	public class LiveScoreController : INoteScoreUpFactorHandle, IJudgementNoteScoreUpFactorHandle, IComboBonusHandle
	{
		[SerializeField]
		private LiveScoreCalculator _liveScoreCalculator;

		private readonly ScoreParameter _scoreParameter;

		private readonly IReadOnlyDictionary<NoteOperateType, int> _noteFactorPercentDictionary;

		private readonly Dictionary<int, LiveFactorCommand> _noteScoreUpCommandDictionary = new Dictionary<int, LiveFactorCommand>(64);

		private int _currentFactorId;

		private readonly IReadOnlyLiveScoreRankTable _liveScoreRankTable;

		private bool _allowJustJudgementScore = true;

		public IReadOnlyScoreParameter ScoreParameter => _scoreParameter;

		public int CalculationEndTimeMs { get; }

		public LiveScoreRank GetScoreRank(int score)
		{
			return _liveScoreRankTable.GetRank(score);
		}

		public LiveScoreController(IReadOnlyLiveMusicScore liveMusicScore, IReadOnlyDictionary<LiveJudgementScoreType, int> judgementScoreFactorPercentDictionary, ScoreParameter scoreParameter, int totalPower, float scoreAdjustmentFactor, float lifeOnusFactor, IReadOnlyDictionary<NoteOperateType, int> noteFactorPercentDictionary, float assistModeNoteFactor, IComboGetter comboGetter, IComboScoreBonusMasterTable comboScoreBonusMasterTable, bool allowJustJudgementScore = true)
		{
			_noteFactorPercentDictionary = noteFactorPercentDictionary;
			int timeMs = liveMusicScore.LastTimingNotePosition.TimeMs;
			CalculationEndTimeMs = timeMs + 1000;
			_liveScoreCalculator = new LiveScoreCalculator(totalPower, timeMs + 1000, liveMusicScore.MusicLevel, liveMusicScore.JudgementNoteTotalCount, liveMusicScore.ConvertedNoteCount, scoreAdjustmentFactor, lifeOnusFactor, noteFactorPercentDictionary, judgementScoreFactorPercentDictionary, 1f, assistModeNoteFactor, comboGetter, comboScoreBonusMasterTable);
			_scoreParameter = scoreParameter;
			_allowJustJudgementScore = allowJustJudgementScore;
			_liveScoreRankTable = liveMusicScore.RankTable;
		}

		public void SetGekisouComboInfoGetter(IGekisouComboInfoGetter gekisouComboInfoGetter)
		{
			_liveScoreCalculator.SetGekisouComboInfoGetter(gekisouComboInfoGetter);
		}

		public void SetSkillOrderIndexList(IReadOnlyList<int> skillOrderIndexList)
		{
			_liveScoreCalculator.SetSkillOrderIndexList(skillOrderIndexList);
		}

		public void SetUnitPowerBreakdowns(IReadOnlyList<UnitPowerBreakdown> unitPowerBreakdowns)
		{
			_liveScoreCalculator.SetUnitPowerBreakdowns(unitPowerBreakdowns);
		}

		public IReadOnlyLiveScoreCalculateResult CalculateLiveScore(int timeMs)
		{
			IReadOnlyLiveScoreCalculateResult readOnlyLiveScoreCalculateResult = _liveScoreCalculator.Calculate(timeMs);
			_scoreParameter.SetScore(readOnlyLiveScoreCalculateResult.CurrentScore);
			_scoreParameter.SetFinalScore(readOnlyLiveScoreCalculateResult.CurrentScore);
			_scoreParameter.SetScore(readOnlyLiveScoreCalculateResult.CurrentScore);
			return readOnlyLiveScoreCalculateResult;
		}

		public void AddNoteScore(INoteSimulateResult noteSimulateResult, ILiveNoteParameter noteParameter, int currentLife, bool isConvertedByGekisou = false)
		{
			if (_noteFactorPercentDictionary.ContainsKey(noteSimulateResult.GetNoteOperateType()))
			{
				NoteSimulateJudgement judgement = noteSimulateResult.JudgementResult.Judgement;
				LiveNoteScoreCommand command = LiveNoteScoreCommand.Create(scoreType: LiveScoreUtility.ConvertScoreType((_allowJustJudgementScore || judgement != NoteSimulateJudgement.Just) ? judgement : NoteSimulateJudgement.Perfect), timeMs: noteSimulateResult.Note.MusicScorePosition.TimeMs, currentLife: currentLife, noteId: noteSimulateResult.NoteId, noteOperateType: noteSimulateResult.GetNoteOperateType());
				_liveScoreCalculator.AddScoreCommand(command);
			}
		}

		public void AddNoteScoreWithSoloJudgement(NoteSimulateJudgement soloJudgement, INoteSimulateResult noteSimulateResult, ILiveNoteParameter noteParameter, int currentLife)
		{
			if (_noteFactorPercentDictionary.ContainsKey(noteSimulateResult.GetNoteOperateType()))
			{
				LiveNoteScoreCommand command = LiveNoteScoreCommand.Create(scoreType: LiveScoreUtility.ConvertScoreType((_allowJustJudgementScore || soloJudgement != NoteSimulateJudgement.Just) ? soloJudgement : NoteSimulateJudgement.Perfect), timeMs: noteSimulateResult.Note.MusicScorePosition.TimeMs, currentLife: currentLife, noteId: noteSimulateResult.NoteId, noteOperateType: noteSimulateResult.GetNoteOperateType());
				_liveScoreCalculator.AddScoreCommand(command);
			}
		}

		public int AddNoteScoreUpFactor(int ownerId, int timeMs, float factor, bool isGekisouSkill = false)
		{
			_currentFactorId++;
			int scoreUpFactorDiffMillPercent;
			if ((float)Math.Floor(factor * 100000f) == float.PositiveInfinity)
			{
				scoreUpFactorDiffMillPercent = int.MinValue;
			}
			else
			{
				float num = (float)Math.Floor(factor * 100000f);
				scoreUpFactorDiffMillPercent = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			LiveFactorCommand liveFactorCommand = LiveFactorCommand.CreateNoteScoreUpFactorCommand(ownerId, timeMs, scoreUpFactorDiffMillPercent);
			_noteScoreUpCommandDictionary.Add(_currentFactorId, liveFactorCommand);
			_liveScoreCalculator.AddFactorCommand(liveFactorCommand);
			return _currentFactorId;
		}

		public float GetScoreUpFactor(int factorId)
		{
			if (_noteScoreUpCommandDictionary.TryGetValue(factorId, out var value))
			{
				int noteScoreUpFactorDiffMillPercent = value.NoteScoreUpFactorDiffMillPercent;
				if (noteScoreUpFactorDiffMillPercent == 0)
				{
					return 0f;
				}
				return (float)noteScoreUpFactorDiffMillPercent / 100000f;
			}
			LiveLog.LogError($"Factor ID {factorId} not found in note score up factors.", LiveCategory.Logic);
			return 0f;
		}

		public void DisableNoteScoreUpFactor(int timeMs, int factorId, bool isGekisouSkill = false)
		{
			LiveFactorCommand liveFactorCommand = _noteScoreUpCommandDictionary[factorId];
			LiveFactorCommand command = LiveFactorCommand.CreateNoteScoreUpFactorCommand(liveFactorCommand.FactorOwnerId, timeMs, 0 - liveFactorCommand.NoteScoreUpFactorDiffMillPercent);
			_liveScoreCalculator.AddFactorCommand(command);
			_noteScoreUpCommandDictionary.Remove(factorId);
		}

		public int AddJudgementNoteScoreUpFactor(int ownerId, int timeMs, NoteSimulateJudgement judgement, float factor, bool isGekisouSkill = false)
		{
			float num = factor * 100000f;
			_currentFactorId++;
			double num5;
			if (!(num >= 0f))
			{
				double num2 = Math.Truncate(num);
				if ((((double)num != num2) ? ((double)num - num2) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num3 = num2 + -1.0;
					double num4 = num2;
					num5 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? num3 : num2);
				}
				else
				{
					num5 = Math.Ceiling((double)num + -0.5);
				}
			}
			else
			{
				double num6 = Math.Truncate(num);
				if ((((double)num != num6) ? ((double)num - num6) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num7 = num6 + 1.0;
					double num8 = num6;
					num5 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? num7 : num6);
				}
				else
				{
					num5 = Math.Floor((double)num + 0.5);
				}
			}
			int scoreUpFactorDiffMillPercent;
			if (num5 == double.PositiveInfinity)
			{
				scoreUpFactorDiffMillPercent = int.MinValue;
			}
			else
			{
				double num9 = num5;
				scoreUpFactorDiffMillPercent = ((num9 == num9) ? ((!(num9 < 2147483648.0)) ? int.MaxValue : ((num9 > -2147483648.0) ? ((int)num9) : int.MinValue)) : 0);
			}
			LiveFactorCommand liveFactorCommand = LiveFactorCommand.CreateJudgementNoteScoreUpFactorCommand(ownerId, timeMs, judgement, scoreUpFactorDiffMillPercent);
			_noteScoreUpCommandDictionary.Add(_currentFactorId, liveFactorCommand);
			_liveScoreCalculator.AddFactorCommand(liveFactorCommand);
			return _currentFactorId;
		}

		public void DisableJudgementNoteScoreUpFactor(int timeMs, int factorId, bool isGekisouSkill = false)
		{
			LiveFactorCommand liveFactorCommand = _noteScoreUpCommandDictionary[factorId];
			LiveFactorCommand command = LiveFactorCommand.CreateJudgementNoteScoreUpFactorCommand(judgement: liveFactorCommand.NoteJudgement, ownerId: liveFactorCommand.FactorOwnerId, scoreUpFactorDiffMillPercent: 0 - liveFactorCommand.JudgementNoteScoreUpFactorDiffMillPercent, timeMs: timeMs);
			_liveScoreCalculator.AddFactorCommand(command);
			_noteScoreUpCommandDictionary.Remove(factorId);
		}

		public int AddComboBonus(int ownerId, int timeMs, float factor, bool isGekisouSkill = false)
		{
			float num = factor * 100000f;
			_currentFactorId++;
			double num5;
			if (!(num >= 0f))
			{
				double num2 = Math.Truncate(num);
				if ((((double)num != num2) ? ((double)num - num2) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num3 = num2 + -1.0;
					double num4 = num2;
					num5 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? num3 : num2);
				}
				else
				{
					num5 = Math.Ceiling((double)num + -0.5);
				}
			}
			else
			{
				double num6 = Math.Truncate(num);
				if ((((double)num != num6) ? ((double)num - num6) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num7 = num6 + 1.0;
					double num8 = num6;
					num5 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? num7 : num6);
				}
				else
				{
					num5 = Math.Floor((double)num + 0.5);
				}
			}
			int comboScoreUpFactorDiffMillPercent;
			if (num5 == double.PositiveInfinity)
			{
				comboScoreUpFactorDiffMillPercent = int.MinValue;
			}
			else
			{
				double num9 = num5;
				comboScoreUpFactorDiffMillPercent = ((num9 == num9) ? ((!(num9 < 2147483648.0)) ? int.MaxValue : ((num9 > -2147483648.0) ? ((int)num9) : int.MinValue)) : 0);
			}
			LiveFactorCommand liveFactorCommand = LiveFactorCommand.CreateComboScoreUpFactorCommand(ownerId, timeMs, comboScoreUpFactorDiffMillPercent);
			_noteScoreUpCommandDictionary.Add(_currentFactorId, liveFactorCommand);
			_liveScoreCalculator.AddFactorCommand(liveFactorCommand);
			return _currentFactorId;
		}

		public float GetComboBonusFactor(int factorId)
		{
			if (_noteScoreUpCommandDictionary.TryGetValue(factorId, out var value))
			{
				int comboScoreUpFactorDiffMillPercent = value.ComboScoreUpFactorDiffMillPercent;
				if (comboScoreUpFactorDiffMillPercent == 0)
				{
					return 0f;
				}
				return (float)comboScoreUpFactorDiffMillPercent / 100000f;
			}
			LiveLog.LogError($"Factor ID {factorId} not found in note score up factors.", LiveCategory.Logic);
			return 0f;
		}

		public void DisableComboBonus(int timeMs, int factorId, bool isGekisouSkill = false)
		{
			LiveFactorCommand liveFactorCommand = _noteScoreUpCommandDictionary[factorId];
			LiveFactorCommand command = LiveFactorCommand.CreateComboScoreUpFactorCommand(liveFactorCommand.FactorOwnerId, timeMs, 0 - liveFactorCommand.ComboScoreUpFactorDiffMillPercent);
			_liveScoreCalculator.AddFactorCommand(command);
			_noteScoreUpCommandDictionary.Remove(factorId);
		}

		public int AddLuckBonus(int timeMs, int bonus)
		{
			_currentFactorId++;
			LiveFactorCommand liveFactorCommand = LiveFactorCommand.CreateLuckBonusCommand(timeMs, bonus);
			_noteScoreUpCommandDictionary.Add(_currentFactorId, liveFactorCommand);
			_liveScoreCalculator.AddFactorCommand(liveFactorCommand);
			return _currentFactorId;
		}

		public void DisableLuckBonus(int timeMs, int factorId)
		{
			LiveFactorCommand command = LiveFactorCommand.CreateLuckBonusCommand(timeMs, 0 - _noteScoreUpCommandDictionary[factorId].LuckBonus);
			_liveScoreCalculator.AddFactorCommand(command);
			_noteScoreUpCommandDictionary.Remove(factorId);
		}

		public void AddFixedScore(int ownerId, int timeMs, int score)
		{
			LiveFixedScoreCommand command = LiveFixedScoreCommand.CreateFixedScoreCommand(ownerId, timeMs, score);
			_liveScoreCalculator.AddFixedScoreCommand(command);
		}

		public IReadOnlyList<BattleLiveLogSnapshot> GenerateBattleLiveLogSnapshots(int snapshotIntervalMs, IReadOnlyList<SkillEffectActivationInfo> skillActivationHistory)
		{
			_liveScoreCalculator.CalculateAllOwnerContributions(snapshotIntervalMs);
			return _liveScoreCalculator.GenerateBattleLiveLogSnapshots(skillActivationHistory);
		}
	}
}

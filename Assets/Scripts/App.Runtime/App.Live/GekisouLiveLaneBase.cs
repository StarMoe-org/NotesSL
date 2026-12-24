using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic.Gekisou;
using SiriusAsset;
using UnityEngine;

namespace App.Live
{
	public abstract class GekisouLiveLaneBase : MonoBehaviour, IGekisouLiveLane
	{
		private IReadOnlyGekisouRanking _confirmedGekisouRanking;

		private int _myRank;

		private int _scoreBonusFactor;

		private bool _isCountDownEnabled = true;

		protected abstract IGekisouCountDownView CountDownView { get; }

		protected abstract IGekisouMissionJustCountView MissionJustCountView { get; }

		protected abstract IGekisouMissionComboView MissionComboView { get; }

		protected abstract IGekisouResultView ResultView { get; }

		public void Initialize(IReadOnlyList<IReadOnlyGekisouRange> ranges, GekisouNumberSpriteAsset numberSpriteAsset, GekisouRankNumberSpriteAsset rankNumberSpriteAsset, GekisouEffectMode effectMode)
		{
			ApplyEffectMode(effectMode);
			MissionJustCountView.SetSpriteAssets(numberSpriteAsset);
			MissionComboView.SetSpriteAssets(numberSpriteAsset);
			ResultView.SetSpriteAssets(numberSpriteAsset, rankNumberSpriteAsset);
			CountDownView.Initialize(ranges);
			MissionJustCountView.Initialize();
			MissionComboView.Initialize();
			ResultView.Initialize();
		}

		protected virtual void ApplyEffectMode(GekisouEffectMode effectMode)
		{
		}

		public void SetScale(float scale)
		{
			CountDownView.SetScale(scale);
			MissionJustCountView.SetScale(scale);
			MissionComboView.SetScale(scale);
			ResultView.SetScale(scale);
		}

		public void SetCountDownEnabled(bool isEnabled)
		{
			_isCountDownEnabled = isEnabled;
			if (!isEnabled)
			{
				CountDownView.StateInitialize();
			}
		}

		public void SetMissionCountKeptAfterRangeEnd(bool isKept)
		{
			MissionJustCountView.SetKeptAfterRangeEnd(isKept);
			MissionComboView.SetKeptAfterRangeEnd(isKept);
		}

		public void StateInitialize()
		{
			_confirmedGekisouRanking = null;
			_myRank = 0;
			_scoreBonusFactor = 100;
			CountDownView.StateInitialize();
			MissionJustCountView.Initialize();
			MissionComboView.Initialize();
		}

		public void ManualUpdate(float deltaTime, IReadOnlyLiveFrameResult frameResult)
		{
			if (_confirmedGekisouRanking != null)
			{
				UpdateGekisouRanking(frameResult);
				_confirmedGekisouRanking = null;
				_scoreBonusFactor = 100;
			}
			if (_isCountDownEnabled)
			{
				CountDownView.ManualUpdate(frameResult);
			}
			MissionJustCountView.ManualUpdate(frameResult);
			MissionComboView.ManualUpdate(frameResult);
			IReadOnlyGekisouRankingFrameResult gekisouRankingFrameResult = frameResult.GekisouRankingFrameResult;
			if (gekisouRankingFrameResult != null && gekisouRankingFrameResult.CurrentFrameConfirm)
			{
				_confirmedGekisouRanking = gekisouRankingFrameResult.CurrentFrameConfirmGekisouRanking;
				_scoreBonusFactor = gekisouRankingFrameResult.ScoreBonusPercent;
				_myRank = gekisouRankingFrameResult.MyPlayerRanking;
			}
		}

		private void UpdateGekisouRanking(IReadOnlyLiveFrameResult frameResult)
		{
			IReadOnlyGekisouRanking confirmedGekisouRanking = _confirmedGekisouRanking;
			int myRank = _myRank;
			GekisouMissionType gekisouMissionType = confirmedGekisouRanking.GekisouMissionType;
			if (gekisouMissionType == GekisouMissionType.Luck)
			{
				IReadOnlyGekisouFrameResult gekisouFrameResult = frameResult.GekisouFrameResult;
				if (gekisouFrameResult == null)
				{
					return;
				}
				IReadOnlyGekisouRangeState gekisouRangeState = gekisouFrameResult.GetGekisouRangeState(_confirmedGekisouRanking.GekisouIndex);
				ResultView.SetLuckPoint(gekisouRangeState.LuckScore.TotalBonusPoint);
			}
			ResultView.SetParam(_confirmedGekisouRanking.GekisouMissionType, myRank, _scoreBonusFactor);
			if (gekisouMissionType == GekisouMissionType.Luck)
			{
				ResultView.PlayLuckBonusAnim();
			}
			else if ((uint)(myRank + -6) < 4294967291u)
			{
				if (_scoreBonusFactor >= 101)
				{
					ResultView.PlayBonusAnim();
				}
			}
			else
			{
				ResultView.PlayRankAndBonusAnim();
			}
		}
	}
}

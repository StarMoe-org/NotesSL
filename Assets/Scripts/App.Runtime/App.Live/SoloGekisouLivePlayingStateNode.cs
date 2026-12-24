using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Gekisou;

namespace App.Live
{
	[Serializable]
	public class SoloGekisouLivePlayingStateNode : SoloLivePlayingStateNode
	{
		private BattleLiveGekisouResult[] _gekisouRangeResults;

		public SoloGekisouLivePlayingStateNode(LiveStateProperty property, float playSpeed)
			: base(property, playSpeed)
		{
		}

		protected override void OnEnter()
		{
			base.OnEnter();
			if (!IsResumedFromPause)
			{
				_gekisouRangeResults = new BattleLiveGekisouResult[_property.GekisouController.GekisouRangeList.Count];
			}
		}

		protected override IGekisouRankingUpdater CreateGekisouRankingUpdater()
		{
			return new SoloGekisouRankingUpdater(_property, MyPlayerIndex, _gekisouRankingScoreBonusPercents);
		}

		protected override int OnUpdateGekisouRanking(IReadOnlyGekisouFrameResult gekisouResult)
		{
			int num = base.OnUpdateGekisouRanking(gekisouResult);
			if (num >= 1)
			{
				RecordGekisouRangeResult();
			}
			else
			{
				num &= (int)((uint)num >> 31 << 31) >> 31;
			}
			return num;
		}

		protected override void OnCompleteLive()
		{
			base.OnCompleteLive();
			List<BattleLiveGekisouResult> list = new List<BattleLiveGekisouResult>(_gekisouRangeResults.Length);
			BattleLiveGekisouResult[] gekisouRangeResults = _gekisouRangeResults;
			if (gekisouRangeResults.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					BattleLiveGekisouResult battleLiveGekisouResult = gekisouRangeResults[(nint)num];
					if (battleLiveGekisouResult != null)
					{
						list.Add(battleLiveGekisouResult);
					}
					if (num + 1L >= gekisouRangeResults.Length)
					{
						break;
					}
					num++;
				}
			}
			_property.LiveResultCache.GekisouResults = list;
			using List<BattleLiveGekisouResult>.Enumerator enumerator = list.GetEnumerator();
			while (enumerator.MoveNext())
			{
			}
		}

		private void RecordGekisouRangeResult()
		{
			int gekisouIndex = _gekisouRankingFrameResult.CurrentFrameConfirmGekisouRanking.GekisouIndex;
			ReadOnlySpan<GekisouRangeState> gekisouRangeStateList = _property.GekisouController.GekisouRangeStateList;
			if ((uint)gekisouIndex >= (uint)gekisouRangeStateList.Length)
			{
				throw new IndexOutOfRangeException();
			}
			GekisouRangeState gekisouRangeState = gekisouRangeStateList[gekisouIndex];
			IReadOnlyGekisouRange gekisouRange = gekisouRangeState.GekisouRange;
			LuckScore luckScore = gekisouRangeState.LuckScore;
			BattleLiveGekisouResult[] gekisouRangeResults = _gekisouRangeResults;
			BattleLiveGekisouResult battleLiveGekisouResult = new BattleLiveGekisouResult(gekisouMissionType: (int)gekisouRange.GekisouMissionType, perfectCount: gekisouRangeState.PerfectJudgedNoteCount, justCount: gekisouRangeState.JustJudgedNoteCount, gekisouIndex: gekisouIndex, combo: gekisouRangeState.MaxCombo, luckTotalPoint: luckScore.TotalBonusPoint, score: gekisouRangeState.Score, hasNoInput: !gekisouRangeState.HasTapInput, noLuckCount: luckScore.NoLuckCount, luckyCount: luckScore.LuckyCount, superLuckyCount: luckScore.SuperLuckyCount, luckyRushCount: luckScore.LuckyRushCount);
			if (gekisouRangeResults == null)
			{
				throw new NullReferenceException();
			}
			if (battleLiveGekisouResult != null)
			{
				object obj = battleLiveGekisouResult;
				if (((!gekisouRangeResults.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					throw new ArrayTypeMismatchException();
				}
				gekisouRangeResults[gekisouIndex] = battleLiveGekisouResult;
			}
			else
			{
				gekisouRangeResults[gekisouIndex] = battleLiveGekisouResult;
			}
		}
	}
}

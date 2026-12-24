using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Gekisou;
using App.Network;

namespace App.Live
{
	public static class GekisouLogic
	{
		public static int ConfirmSoloGekisouRanking(IReadOnlyGekisouFrameResult gekisouResult, int myPlayerIndex, IReadOnlyList<int[]> rankingScoreBonusPercents, GekisouController gekisouController, LiveExecutor liveExecutor, GekisouRankingFrameResult gekisouRankingFrameResult)
		{
			ReadOnlySpan<int> currentFrameStateUpdateRangeIndexList = gekisouResult.CurrentFrameStateUpdateRangeIndexList;
			int num2;
			if (currentFrameStateUpdateRangeIndexList.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					IReadOnlyGekisouRangeState gekisouRangeState = gekisouResult.GetGekisouRangeState(currentFrameStateUpdateRangeIndexList[(int)num]);
					if (gekisouRangeState.SimulateState != GekisouRangeSimulateState.Complete)
					{
						if (num + 1L != (uint)currentFrameStateUpdateRangeIndexList.Length)
						{
							num++;
							continue;
						}
						num2 = -1;
						break;
					}
					IReadOnlyGekisouRange gekisouRange = gekisouRangeState.GekisouRange;
					if (gekisouRange == null)
					{
						num2 = -1;
						break;
					}
					SoloGekisouRanking soloGekisouRanking = new SoloGekisouRanking();
					soloGekisouRanking.GekisouIndex = gekisouRange.Index;
					soloGekisouRanking.GekisouMissionType = gekisouRange.GekisouMissionType;
					(int, int) scoreAtTimeMs = liveExecutor.GetScoreAtTimeMs(gekisouRange.StartPosition.TimeMs, gekisouRange.EndPosition.TimeMs);
					gekisouController.UpdateRangeScore(gekisouRange.Index, scoreAtTimeMs.Item1, scoreAtTimeMs.Item2);
					int timeMs = gekisouRange.EndPosition.TimeMs;
					num2 = GetPlayerRank(myPlayerIndex, soloGekisouRanking);
					int scoreBonusPercent;
					int num3;
					if (rankingScoreBonusPercents != null)
					{
						if (gekisouRange.Index < rankingScoreBonusPercents.Count)
						{
							scoreBonusPercent = GetGekisouRankingScoreBonusFactor(soloGekisouRanking.GekisouIndex, num2, rankingScoreBonusPercents);
							ReadOnlySpan<GekisouRangeState> gekisouRangeStateList = gekisouController.GekisouRangeStateList;
							int index = gekisouRange.Index;
							if ((uint)index >= (uint)gekisouRangeStateList.Length)
							{
								throw new IndexOutOfRangeException();
							}
							num3 = CalculateRankingBonusScore(scoreBonusPercent, gekisouRangeStateList[index].Score);
							liveExecutor.AddFixedScore(FactorOwnerId.UndefinedOwnerId, timeMs, num3);
						}
						else
						{
							num3 = 0;
							scoreBonusPercent = 0;
						}
					}
					else
					{
						num3 = 0;
						scoreBonusPercent = 0;
					}
					gekisouRankingFrameResult.CurrentFrameConfirmGekisouRanking = soloGekisouRanking;
					gekisouRankingFrameResult.CurrentFrameConfirm = true;
					gekisouRankingFrameResult.MyPlayerRanking = num2;
					gekisouRankingFrameResult.ScoreBonusGetPoint = num3;
					gekisouRankingFrameResult.ScoreBonusPercent = scoreBonusPercent;
					break;
				}
			}
			else
			{
				num2 = -1;
			}
			return num2;
		}

		public static int GetPlayerRank(int targetPlayerIndex, IReadOnlyGekisouRanking gekisouRanking)
		{
			int num = 0;
			while (true)
			{
				if (num < gekisouRanking.RankingGroupedPlayerIndexList.Count)
				{
					if (gekisouRanking.RankingGroupedPlayerIndexList[num].Contains(targetPlayerIndex))
					{
						break;
					}
					num++;
					continue;
				}
				num = -1;
				break;
			}
			return num + 1;
		}

		public static int GetGekisouRankingScoreBonusFactor(int gekisouIndex, int rank, IReadOnlyList<int[]> gekisouRankingScoreBonusPercents)
		{
			int[] array = gekisouRankingScoreBonusPercents[gekisouIndex];
			if ((uint)(rank + -1) >> 31 << 31 == 0)
			{
				if (rank + -1 >= array.Length)
				{
					return 0;
				}
				return array[rank + -1];
			}
			return 0;
		}

		public static int CalculateRankingBonusScore(int scoreBonusPercent, int baseScore)
		{
			long num = (long)baseScore * (long)scoreBonusPercent;
			ulong num2 = 11805916207174113035uL;
			ulong num3 = (ulong)num;
			ulong num4 = num3 & 0xFFFFFFFFL;
			ulong num5 = num3 >> 32;
			ulong num6 = num2 & 0xFFFFFFFFL;
			ulong num7 = num2 >> 32;
			ulong num8 = num4 * num6;
			ulong num9 = num5 * num6;
			ulong num10 = num4 * num7;
			uint num11 = (uint)(((ulong)((long)(num5 * num7 + (num9 >> 32) + (num10 >> 32) + ((num8 >> 32) + (num9 & 0xFFFFFFFFL) + (num10 & 0xFFFFFFFFL) >> 32) - ((ulong)((long)num3 >> 63) & num2) - ((ulong)((long)num2 >> 63) & num3)) + (long)baseScore * (long)scoreBonusPercent) >> 6) & 0xFFFFFFFFL);
			long num12 = (long)baseScore * (long)scoreBonusPercent;
			ulong num13 = 11805916207174113035uL;
			ulong num14 = (ulong)num12;
			ulong num15 = num14 & 0xFFFFFFFFL;
			ulong num16 = num14 >> 32;
			ulong num17 = num13 & 0xFFFFFFFFL;
			ulong num18 = num13 >> 32;
			ulong num19 = num15 * num17;
			ulong num20 = num16 * num17;
			ulong num21 = num15 * num18;
			return (int)num11 + (int)((ulong)((long)(num16 * num18 + (num20 >> 32) + (num21 >> 32) + ((num19 >> 32) + (num20 & 0xFFFFFFFFL) + (num21 & 0xFFFFFFFFL) >> 32) - ((ulong)((long)num14 >> 63) & num13) - ((ulong)((long)num13 >> 63) & num14)) + (long)baseScore * (long)scoreBonusPercent) >> 63);
		}
	}
}

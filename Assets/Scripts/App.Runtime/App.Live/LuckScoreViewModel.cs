using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Gekisou;
using UnityEngine;

namespace App.Live
{
	public class LuckScoreViewModel
	{
		private readonly Queue<ChanceNoteLotResult> _lotResultQueue = new Queue<ChanceNoteLotResult>();

		public int TotalScore { get; private set; }

		public float GaugeValue { get; private set; }

		public ChanceNoteLotResult Next { get; private set; }

		public GekisouRangeSimulateState GekisouState { get; private set; }

		public GekisouMissionType MissionType { get; private set; }

		public bool IsRushMode => RushCombo > 0;

		public int RushCombo { get; private set; }

		public bool IsActive
		{
			get
			{
				if (GekisouState == GekisouRangeSimulateState.Playing)
				{
					return MissionType == GekisouMissionType.Luck;
				}
				return false;
			}
		}

		public bool IsSkillAddedValueShowable
		{
			get
			{
				if (MissionType == GekisouMissionType.Luck)
				{
					return (uint)(GekisouState + -3) < 2u;
				}
				return false;
			}
		}

		public Action<int> OnScoreChanged { private get; set; }

		public Action<float, ChanceNoteLotResult, bool> OnGaugeChanged { private get; set; }

		public void Update(float deltaTime, IReadOnlyLiveFrameResult frameResult)
		{
			IReadOnlyGekisouFrameResult gekisouFrameResult = frameResult.GekisouFrameResult;
			if (gekisouFrameResult != null)
			{
				int currentPlayingGekisouRangeIndex = gekisouFrameResult.CurrentPlayingGekisouRangeIndex;
				if (currentPlayingGekisouRangeIndex == -1)
				{
					GekisouState = GekisouRangeSimulateState.None;
					return;
				}
				IReadOnlyGekisouRangeState gekisouRangeState = gekisouFrameResult.GetGekisouRangeState(currentPlayingGekisouRangeIndex);
				UpdateGekisouRangeState(gekisouRangeState);
				if (gekisouRangeState.GekisouRange.GekisouMissionType == GekisouMissionType.Luck && (uint)(gekisouRangeState.SimulateState + -3) <= 1u)
				{
					ReadOnlySpan<ChanceNoteLotResult> lotResultList = gekisouFrameResult.LuckEvent.GetLotResultList();
					if (lotResultList.Length >= 1)
					{
						long num = (uint)lotResultList.Length;
						int num2 = 0;
						while (true)
						{
							Queue<ChanceNoteLotResult> lotResultQueue = _lotResultQueue;
							if (lotResultQueue == null)
							{
								throw new NullReferenceException();
							}
							lotResultQueue.Enqueue(lotResultList[num2]);
							if (num == 1L)
							{
								break;
							}
							num2++;
							num += -1L;
						}
					}
				}
				if (IsActive)
				{
					LuckScore luckScore = gekisouRangeState.LuckScore;
					int num3 = TotalScore;
					int totalBonusPoint = luckScore.TotalBonusPoint;
					if (num3 != totalBonusPoint)
					{
						OnScoreChanged?.Invoke(totalBonusPoint);
					}
					float normalizedGaugeValue = luckScore.NormalizedGaugeValue;
					float num4 = GaugeValue;
					float num5 = ((!(Math.Abs(num4) > Math.Abs(normalizedGaugeValue))) ? Math.Abs(normalizedGaugeValue) : Math.Abs(num4)) * 1E-06f;
					float epsilon = Mathf.Epsilon;
					if (!(Math.Abs(normalizedGaugeValue - num4) < ((!(num5 > epsilon * 8f)) ? (epsilon * 8f) : num5)))
					{
						OnGaugeChanged?.Invoke(normalizedGaugeValue, luckScore.Next, IsRushMode);
					}
					int totalBonusPoint2 = luckScore.TotalBonusPoint;
					ChanceNoteLotResult next = luckScore.Next;
					GaugeValue = normalizedGaugeValue;
					TotalScore = totalBonusPoint2;
					Next = next;
				}
			}
			else
			{
				GekisouState = GekisouRangeSimulateState.None;
			}
		}

		public bool TryGetLotResult(out ChanceNoteLotResult lotResult)
		{
			Queue<ChanceNoteLotResult> lotResultQueue = _lotResultQueue;
			if (lotResultQueue.Count >= 1)
			{
				RushCombo = (((lotResult = lotResultQueue.Dequeue()) == ChanceNoteLotResult.Critical) ? (RushCombo + 1) : 0);
				return true;
			}
			lotResult = ChanceNoteLotResult.Miss;
			return false;
		}

		private void UpdateGekisouRangeState(IReadOnlyGekisouRangeState state)
		{
			GekisouRangeSimulateState simulateState = state.SimulateState;
			if (GekisouState != simulateState)
			{
				GekisouState = simulateState;
				switch (simulateState)
				{
				case GekisouRangeSimulateState.RangeStartFrame:
					OnRangeStart(state.GekisouRange.GekisouMissionType);
					break;
				case GekisouRangeSimulateState.RangeEndFrame:
					OnRangeEnd();
					break;
				}
			}
		}

		private void OnRangeStart(GekisouMissionType missionType)
		{
			MissionType = missionType;
		}

		private void OnRangeEnd()
		{
			Queue<ChanceNoteLotResult> lotResultQueue = _lotResultQueue;
			TotalScore = 0;
			GaugeValue = 0f;
			RushCombo = 0;
			lotResultQueue.Clear();
			MissionType = GekisouMissionType.None;
			Next = ChanceNoteLotResult.Miss;
		}
	}
}

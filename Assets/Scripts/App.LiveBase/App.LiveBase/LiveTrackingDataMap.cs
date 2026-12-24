using System;
using System.Collections.Generic;
using FTLiveSimulator;
using UnityEngine;

namespace App.LiveBase
{
	public class LiveTrackingDataMap
	{
		public string LiveUniqueId = string.Empty;

		public long PlayStartUtcTicks;

		public int PauseCount;

		public int AssistLevelAtStart = -1;

		public int AssistLevelMode = -1;

		public LiveOptionSnapshot OptionSnapshot;

		public readonly Dictionary<ChanceLotType, Dictionary<ChanceNoteLotResult, int>> LuckLotCounts = new Dictionary<ChanceLotType, Dictionary<ChanceNoteLotResult, int>>(8);

		public readonly Dictionary<NoteSimulateJudgement, int> JustSeparatedJudgementCounts = new Dictionary<NoteSimulateJudgement, int>(16);

		public readonly Dictionary<NoteJudgementType, Dictionary<NoteSimulateJudgement, int>> JudgementCountsByNoteType = new Dictionary<NoteJudgementType, Dictionary<NoteSimulateJudgement, int>>(16);

		public readonly Dictionary<int, int> JudgementDiffMsBinCounts = new Dictionary<int, int>(64);

		public readonly Dictionary<NoteSimulateJudgement, Dictionary<NoteSimulateJudgement, int>> AssistJudgementConvertCounts = new Dictionary<NoteSimulateJudgement, Dictionary<NoteSimulateJudgement, int>>(16);

		public int AssistFlickConvertCount;

		public readonly List<int> HitchTimeMsList = new List<int>(100);

		public int HitchCount { get; private set; }

		public void AddLuckLotResult(ChanceLotType lotType, ChanceNoteLotResult result)
		{
			Dictionary<ChanceNoteLotResult, int> dictionary = ((!LuckLotCounts.TryGetValue(lotType, out var value)) ? (LuckLotCounts[lotType] = new Dictionary<ChanceNoteLotResult, int>(8)) : value);
			if (!dictionary.TryAdd(result, 1))
			{
				dictionary[result] += 1;
			}
		}

		public void AddJustSeparatedJudgementCount(NoteSimulateJudgement judgement)
		{
			if (!JustSeparatedJudgementCounts.TryAdd(judgement, 1))
			{
				Dictionary<NoteSimulateJudgement, int> justSeparatedJudgementCounts = JustSeparatedJudgementCounts;
				justSeparatedJudgementCounts[judgement] += 1;
			}
		}

		public void AddJudgementCountByNoteType(NoteJudgementType noteType, NoteSimulateJudgement judgement)
		{
			Dictionary<NoteSimulateJudgement, int> dictionary = ((!JudgementCountsByNoteType.TryGetValue(noteType, out var value)) ? (JudgementCountsByNoteType[noteType] = new Dictionary<NoteSimulateJudgement, int>(16)) : value);
			if (!dictionary.TryAdd(judgement, 1))
			{
				dictionary[judgement] += 1;
			}
		}

		public void AddJudgementDiffMsBinCount(int diffMsBin)
		{
			if (diffMsBin == int.MaxValue)
			{
				return;
			}
			int num;
			if (((diffMsBin < 0) ? (-diffMsBin) : diffMsBin) < 11)
			{
				num = ((diffMsBin < 0) ? (-diffMsBin) : diffMsBin);
			}
			else if ((uint)((diffMsBin < 0) ? (-diffMsBin) : diffMsBin) > 50u)
			{
				if ((uint)((diffMsBin < 0) ? (-diffMsBin) : diffMsBin) > 200u)
				{
					num = 999;
				}
				else
				{
					int num2 = (int)((uint)((byte)((byte)(((diffMsBin < 0) ? (-diffMsBin) : diffMsBin) & 0xFF) + (byte)9) * 205) >> 11);
					num = (((num2 << 2) + num2) & 0x7FFFFFFF) << 1;
				}
			}
			else
			{
				int num3 = (int)((uint)((byte)((byte)(((diffMsBin < 0) ? (-diffMsBin) : diffMsBin) & 0xFF) + (byte)4) * 205) >> 10);
				num = (byte)(sbyte)((byte)(sbyte)((byte)(num3 & 0x3F) << (2 & 7)) + (byte)(num3 & 0xFF));
			}
			if (!JudgementDiffMsBinCounts.TryAdd((diffMsBin < 0) ? (-num) : num, 1))
			{
				Dictionary<int, int> judgementDiffMsBinCounts = JudgementDiffMsBinCounts;
				int num4 = judgementDiffMsBinCounts[(diffMsBin < 0) ? (-num) : num];
				judgementDiffMsBinCounts[(diffMsBin < 0) ? (-num) : num] = num4 + 1;
			}
		}

		public void AddAssistJudgementConvertCount(NoteSimulateJudgement before, NoteSimulateJudgement after)
		{
			Dictionary<NoteSimulateJudgement, int> dictionary = ((!AssistJudgementConvertCounts.TryGetValue(before, out var value)) ? (AssistJudgementConvertCounts[before] = new Dictionary<NoteSimulateJudgement, int>(16)) : value);
			if (!dictionary.TryAdd(after, 1))
			{
				dictionary[after] += 1;
			}
		}

		public void RecordFrame(float deltaTime, int musicTimeMs)
		{
			int targetFrameRate = Application.targetFrameRate;
			if (!(1f / ((float)((targetFrameRate <= 0) ? 60 : targetFrameRate) * 0.6f) >= deltaTime))
			{
				int num = HitchCount;
				List<int> hitchTimeMsList = HitchTimeMsList;
				HitchCount = num + 1;
				if (hitchTimeMsList.Count <= 99)
				{
					hitchTimeMsList.Add(musicTimeMs);
				}
			}
		}
	}
}

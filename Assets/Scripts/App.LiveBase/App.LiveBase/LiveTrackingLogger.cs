using System;
using FTLiveSimulator;

namespace App.LiveBase
{
	public static class LiveTrackingLogger
	{
		public static void Clear()
		{
			LiveTrackingLog.Instance.Clear();
		}

		public static void Retry()
		{
			LiveTrackingLog.Instance.Retry();
		}

		public static void SetLiveUniqueId(string liveUniqueId)
		{
			LiveTrackingLog.Instance.Map.LiveUniqueId = liveUniqueId;
		}

		public static void SetPlayStartUtcNow()
		{
			LiveTrackingLog.Instance.Map.PlayStartUtcTicks = DateTime.UtcNow.Ticks;
		}

		public static void AddPauseCount()
		{
			LiveTrackingDataMap map = LiveTrackingLog.Instance.Map;
			map.PauseCount++;
		}

		public static void SetOptionSnapshot(LiveOptionSnapshot snapshot)
		{
			LiveTrackingLog.Instance.Map.OptionSnapshot = snapshot;
		}

		public static void AddLuckLotResult(ChanceLotType lotType, ChanceNoteLotResult result)
		{
			LiveTrackingLog.Instance.Map.AddLuckLotResult(lotType, result);
		}

		public static void RecordFrame(float deltaTime, int musicTimeMs)
		{
			LiveTrackingLog.Instance.Map.RecordFrame(deltaTime, musicTimeMs);
		}

		public static void AddJustSeparatedJudgementCount(NoteSimulateJudgement judgement)
		{
			LiveTrackingLog.Instance.Map.AddJustSeparatedJudgementCount(judgement);
		}

		public static void AddJudgementCountByNoteType(NoteJudgementType noteType, NoteSimulateJudgement judgement)
		{
			LiveTrackingLog.Instance.Map.AddJudgementCountByNoteType(noteType, judgement);
		}

		public static void AddJudgementDiffMsBinCount(int diffMsBin)
		{
			LiveTrackingLog.Instance.Map.AddJudgementDiffMsBinCount(diffMsBin);
		}

		public static void AddAssistJudgementConvertCount(NoteSimulateJudgement before, NoteSimulateJudgement after)
		{
			LiveTrackingLog.Instance.Map.AddAssistJudgementConvertCount(before, after);
		}

		public static void AddAssistFlickConvertCount()
		{
			LiveTrackingDataMap map = LiveTrackingLog.Instance.Map;
			map.AssistFlickConvertCount++;
		}
	}
}

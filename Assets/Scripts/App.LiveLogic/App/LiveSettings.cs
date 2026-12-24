using FTLiveSimulator;

namespace App
{
	public sealed class LiveSettings : IReadOnlyLiveSettings
	{
		public int LaneCountMax { get; }

		public IReadOnlyNoteSettings NoteSettings { get; }

		public IReadOnlyLifeSettings LifeSettings { get; }

		public IReadOnlyJudgementAreaOffsetSettings JudgementAreaOffsetSettings { get; }

		public float FlickDistance { get; }

		public int TimingAdjustmentMs { get; }

		public int ChartPositionMs { get; }

		public LiveSettings(int laneCountMax, IReadOnlyNoteSettings noteSettings, IReadOnlyLifeSettings lifeSettings, IReadOnlyJudgementAreaOffsetSettings judgementAreaOffsetSettings, float flickDistance, int timingAdjustmentMs, int chartPositionMs = 0)
		{
			LaneCountMax = laneCountMax;
			NoteSettings = noteSettings;
			LifeSettings = lifeSettings;
			JudgementAreaOffsetSettings = judgementAreaOffsetSettings;
			FlickDistance = flickDistance;
			TimingAdjustmentMs = timingAdjustmentMs;
			ChartPositionMs = chartPositionMs;
		}
	}
}

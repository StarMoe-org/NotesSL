namespace FTLiveSimulator
{
	public interface IReadOnlyLiveSettings
	{
		int LaneCountMax { get; }

		IReadOnlyNoteSettings NoteSettings { get; }

		IReadOnlyLifeSettings LifeSettings { get; }

		IReadOnlyJudgementAreaOffsetSettings JudgementAreaOffsetSettings { get; }

		float FlickDistance { get; }

		int TimingAdjustmentMs { get; }

		int ChartPositionMs { get; }
	}
}

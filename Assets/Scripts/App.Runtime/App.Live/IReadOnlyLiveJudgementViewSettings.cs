namespace App.Live
{
	public interface IReadOnlyLiveJudgementViewSettings
	{
		bool IsFastSlowDisplay { get; }

		bool IsPerfectFastSlowDisplay { get; }

		bool IsJudgeOffsetMsDisplay { get; }

		JudgeResultPositionType JudgeResultPositionType { get; }

		JudgeDisplayPositionPattern JudgeDisplayPositionPattern { get; }

		int NoteOverlapLaneBuffer { get; }

		bool IsAlwaysShowFastSlow { get; }
	}
}

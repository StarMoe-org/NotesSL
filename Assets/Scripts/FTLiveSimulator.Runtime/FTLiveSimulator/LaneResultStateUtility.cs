namespace FTLiveSimulator
{
	public static class LaneResultStateUtility
	{
		public static LaneResultState GetLaneResultState(NoteOperateType noteOperateType, NoteSimulateJudgement judgement)
		{
			if ((uint)(noteOperateType + -40) <= 2u)
			{
				if ((uint)(judgement + -3) < 4u)
				{
					return (judgement + -3 != NoteSimulateJudgement.Wait) ? LaneResultState.Flick : LaneResultState.Good;
				}
				return LaneResultState.None;
			}
			return (LaneResultState)(((uint)(judgement + -3) < 4u) ? (judgement + -1) : NoteSimulateJudgement.Wait);
		}
	}
}

namespace FTLiveSimulator
{
	public class NoteLineConnectUnit : INoteLineConnectUnit
	{
		public INote StartNote { get; }

		public INote EndNote { get; }

		public float StartCenterLane { get; }

		public float EndCenterLane { get; }

		public float StartWidth { get; }

		public float EndWidth { get; }

		public NoteLineConnectUnit(INote startNote, INote endNote)
		{
			StartNote = startNote;
			EndNote = endNote;
			float laneStartFloat = startNote.LaneStartFloat;
			float laneEndFloat = startNote.LaneEndFloat;
			float laneStartFloat2 = endNote.LaneStartFloat;
			float laneEndFloat2 = endNote.LaneEndFloat;
			StartCenterLane = (laneStartFloat + laneEndFloat) * 0.5f;
			EndCenterLane = (laneStartFloat2 + laneEndFloat2) * 0.5f;
			StartWidth = startNote.Width;
			EndWidth = endNote.Width;
		}
	}
}

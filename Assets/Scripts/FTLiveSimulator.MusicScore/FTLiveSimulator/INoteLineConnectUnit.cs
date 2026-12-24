namespace FTLiveSimulator
{
	public interface INoteLineConnectUnit
	{
		INote StartNote { get; }

		INote EndNote { get; }

		float StartCenterLane { get; }

		float EndCenterLane { get; }

		float StartWidth { get; }

		float EndWidth { get; }
	}
}

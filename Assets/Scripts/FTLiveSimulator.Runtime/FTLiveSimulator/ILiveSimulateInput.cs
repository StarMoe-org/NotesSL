namespace FTLiveSimulator
{
	public interface ILiveSimulateInput
	{
		int CurrentMusicTimeMs { get; set; }

		LiveSimulateInputUnit[] InputStateArray { get; }

		LiveSimulateFlickInputUnit[] CurrentFrameFlickStateArray { get; }

		ILiveSimulateAutoInput AutoInput { get; }

		int GetMusicScoreTimeMs(int inputTime);

		LiveUseSimulateInputUnitPair GetUseSimulateInputUnitPair(NoteOperateType operateType, NoteDirection direction, float minLane, float maxLane, float bodyMinLane, float bodyMaxLane);
	}
}

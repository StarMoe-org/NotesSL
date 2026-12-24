namespace App.LiveLogic
{
	public interface ILiveCharacter
	{
		long LiveVoiceCueSheetID { get; }

		long PerformanceTimeVideoId { get; }

		long CharacterAssetId { get; }
	}
}

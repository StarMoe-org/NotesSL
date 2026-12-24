using App.LiveLogic;

namespace App.Live
{
	internal sealed class CostumeLiveCharacter : ILiveCharacter
	{
		private readonly ILiveCharacter _source;

		public long LiveVoiceCueSheetID => _source.LiveVoiceCueSheetID;

		public long PerformanceTimeVideoId => _source.PerformanceTimeVideoId;

		public long CharacterAssetId { get; }

		public CostumeLiveCharacter(ILiveCharacter source, long characterAssetId)
		{
			_source = source;
			CharacterAssetId = characterAssetId;
		}
	}
}

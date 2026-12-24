using SiriusAsset;

namespace App.Live.GameView
{
	public class LiveTapNoteView : LiveSpritePartsNoteViewBase
	{
		protected override NoteSkinAssetUnit GetTargetNoteSkinAssetUnit(LiveNoteSkinAsset noteSkinAsset)
		{
			return noteSkinAsset.TapNoteAsset;
		}

		protected override NoteSideParts[] GetNoteParts(LiveNoteSkinAsset noteSkinAsset)
		{
			return noteSkinAsset.TapNoteAsset.Parts;
		}

		protected override TiltThreshold[] GetTiltThresholds(LiveNoteSkinAsset noteSkinAsset)
		{
			return noteSkinAsset.TapNoteAsset.TiltThresholds;
		}
	}
}

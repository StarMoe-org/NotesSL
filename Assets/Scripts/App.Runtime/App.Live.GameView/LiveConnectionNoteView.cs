using SiriusAsset;

namespace App.Live.GameView
{
	public class LiveConnectionNoteView : LiveSpritePartsNoteViewBase
	{
		protected override NoteSkinAssetUnit GetTargetNoteSkinAssetUnit(LiveNoteSkinAsset noteSkinAsset)
		{
			return noteSkinAsset.SlideConnectNoteAsset;
		}

		protected override NoteSideParts[] GetNoteParts(LiveNoteSkinAsset noteSkinAsset)
		{
			return noteSkinAsset.SlideConnectNoteAsset.Parts;
		}

		protected override TiltThreshold[] GetTiltThresholds(LiveNoteSkinAsset noteSkinAsset)
		{
			return noteSkinAsset.SlideConnectNoteAsset.TiltThresholds;
		}
	}
}

using SiriusAsset;

namespace App.Live.GameView
{
	public class LiveSlideNoteView : LiveSpritePartsNoteViewBase
	{
		protected override NoteSkinAssetUnit GetTargetNoteSkinAssetUnit(LiveNoteSkinAsset noteSkinAsset)
		{
			return noteSkinAsset.SlideNoteAsset;
		}

		protected override NoteSideParts[] GetNoteParts(LiveNoteSkinAsset noteSkinAsset)
		{
			return noteSkinAsset.SlideNoteAsset.Parts;
		}

		protected override TiltThreshold[] GetTiltThresholds(LiveNoteSkinAsset noteSkinAsset)
		{
			return noteSkinAsset.SlideNoteAsset.TiltThresholds;
		}
	}
}

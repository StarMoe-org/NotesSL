using SiriusAsset;

namespace App.Live.GameView
{
	public class LiveSlideEndNoteView : LiveSpritePartsNoteViewBase
	{
		protected override NoteSkinAssetUnit GetTargetNoteSkinAssetUnit(LiveNoteSkinAsset noteSkinAsset)
		{
			return noteSkinAsset.SlideEndNoteAsset;
		}

		protected override NoteSideParts[] GetNoteParts(LiveNoteSkinAsset noteSkinAsset)
		{
			return noteSkinAsset.SlideEndNoteAsset.Parts;
		}

		protected override TiltThreshold[] GetTiltThresholds(LiveNoteSkinAsset noteSkinAsset)
		{
			return noteSkinAsset.SlideEndNoteAsset.TiltThresholds;
		}
	}
}

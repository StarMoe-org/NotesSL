using SiriusAsset;

namespace App.Live.GameView
{
	public class LiveTraceNoteView : LiveSpritePartsNoteViewBase
	{
		protected override NoteSkinAssetUnit GetTargetNoteSkinAssetUnit(LiveNoteSkinAsset noteSkinAsset)
		{
			return noteSkinAsset.TraceNoteAsset;
		}

		protected override NoteSideParts[] GetNoteParts(LiveNoteSkinAsset noteSkinAsset)
		{
			return noteSkinAsset.TraceNoteAsset.Parts;
		}

		protected override TiltThreshold[] GetTiltThresholds(LiveNoteSkinAsset noteSkinAsset)
		{
			return noteSkinAsset.TraceNoteAsset.TiltThresholds;
		}
	}
}

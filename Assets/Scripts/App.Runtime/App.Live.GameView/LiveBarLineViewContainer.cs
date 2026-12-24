using UnityEngine;

namespace App.Live.GameView
{
	public class LiveBarLineViewContainer : LiveViewElementContainerBase<LiveBarLineView>
	{
		private float _noteOneUnitWidth;

		private Vector3 _liveNoteSpawnRoot;

		private IReadOnlyLiveNoteJudgementRoot _liveNoteJudgementRoot;

		public void BeforeInitialize(float noteOneUnitWidth, Vector3 liveNoteSpawnRoot, IReadOnlyLiveNoteJudgementRoot liveNoteJudgementRoot)
		{
			_liveNoteJudgementRoot = liveNoteJudgementRoot;
			_noteOneUnitWidth = noteOneUnitWidth;
			_liveNoteSpawnRoot = liveNoteSpawnRoot;
		}

		protected override void OnInitializeElementView(LiveBarLineView view)
		{
			view.Initialize(_noteOneUnitWidth, _liveNoteSpawnRoot, _liveNoteJudgementRoot);
		}
	}
}

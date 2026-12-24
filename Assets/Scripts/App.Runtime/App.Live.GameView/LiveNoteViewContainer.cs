using SiriusAsset;
using UnityEngine;

namespace App.Live.GameView
{
	public class LiveNoteViewContainer : LiveViewElementContainerBase<LiveNoteViewBase>
	{
		[SerializeField]
		[Header("種別")]
		private LiveNoteViewType _noteType;

		private float _noteOneUnitWidth;

		private Vector3 _liveNoteSpawnRoot;

		private IReadOnlyLiveNoteJudgementRoot _liveNoteJudgementRoot;

		private LiveNoteSkinAsset _noteSkinAsset;

		private bool _isShowEaseNote;

		public LiveNoteViewType NoteType => _noteType;

		public void BeforeInitialize(float noteOneUnitWidth, Vector3 liveNoteSpawnRoot, IReadOnlyLiveNoteJudgementRoot liveNoteJudgementRoot, LiveNoteSkinAsset noteSkinAsset, bool isShowEaseNote)
		{
			_noteOneUnitWidth = noteOneUnitWidth;
			_liveNoteSpawnRoot = liveNoteSpawnRoot;
			_liveNoteJudgementRoot = liveNoteJudgementRoot;
			_noteSkinAsset = noteSkinAsset;
			_isShowEaseNote = isShowEaseNote;
		}

		protected override void OnInitializeElementView(LiveNoteViewBase view)
		{
			view.Initialize(_noteOneUnitWidth, _liveNoteSpawnRoot, _liveNoteJudgementRoot, _noteSkinAsset, _isShowEaseNote);
		}

		protected override void NotEnoughStacksLog(int currentStackCount, int addStackCount)
		{
			Debug.LogWarning($"{_noteType}：ノーツのキャパシティが不足しそうなので初期キャパシティを増やしてください {currentStackCount}->{addStackCount + currentStackCount}");
		}
	}
}

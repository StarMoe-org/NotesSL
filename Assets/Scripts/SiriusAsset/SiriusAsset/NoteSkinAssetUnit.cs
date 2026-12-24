using UnityEngine;

namespace SiriusAsset
{
	public class NoteSkinAssetUnit : ScriptableObject
	{
		[SerializeField]
		[Tooltip("真ん中のスプライト")]
		private Sprite _mainSprite;

		[SerializeField]
		[Tooltip("傾きごとのスプライト")]
		private NoteSideParts[] _parts;

		[SerializeField]
		[Tooltip("中央からの距離に応じた傾き閾値（昇順で設定）")]
		private TiltThreshold[] _tiltThresholds;

		[SerializeField]
		[Tooltip("中央のマーク用スプライト")]
		private Sprite _centerMarkSprite;

		[Header("リズムサポート（未設定なら通常の画像のまま表示する。4分の拍位置は常に通常の画像）")]
		[SerializeField]
		[Tooltip("8分の拍位置のノーツ")]
		private NoteRhythmSupportSprites _eighthRhythmSupportSprites;

		[SerializeField]
		[Tooltip("4分・8分のどちらにも当たらない拍位置のノーツ")]
		private NoteRhythmSupportSprites _otherRhythmSupportSprites;

		public Sprite MainSprite => _mainSprite;

		public NoteSideParts[] Parts => _parts;

		public TiltThreshold[] TiltThresholds => _tiltThresholds;

		public Sprite CenterMarkSprite => _centerMarkSprite;

		public NoteRhythmSupportSprites EighthRhythmSupportSprites => _eighthRhythmSupportSprites;

		public NoteRhythmSupportSprites OtherRhythmSupportSprites => _otherRhythmSupportSprites;
	}
}

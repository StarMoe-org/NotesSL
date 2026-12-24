using UnityEngine;

namespace SiriusAsset
{
	public class LiveNoteSkinAsset : ScriptableObject
	{
		[Header("タップノーツアセット")]
		public NoteSkinAssetUnit TapNoteAsset;

		[Header("スライドノーツアセット")]
		public NoteSkinAssetUnit SlideNoteAsset;

		[Header("スライド終了ノーツアセット")]
		public NoteSkinAssetUnit SlideEndNoteAsset;

		[Header("スライド中間ノーツアセット")]
		public NoteSkinAssetUnit SlideConnectNoteAsset;

		[Header("スライド帯マテリアル")]
		public Material SlideLineMaterial;

		[Header("スライド帯カラー")]
		public Gradient SlideLineGradient;

		public Gradient SlideLinePressedGradient;

		public Gradient SlideLineDisableGradient;

		[Header("スライド帯の見た目の太さ倍率")]
		[Tooltip("1=従来通り。判定エリアには影響せず見た目のメッシュ幅だけを変える")]
		public float SlideLineWidthScale = 1f;

		[Header("スライド帯サイド発光の範囲倍率")]
		[Tooltip("1=従来通り。縁取り(サイド発光がかかる範囲)の幅だけを変える。判定エリアには影響しない")]
		public float SlideLineGlowRangeScale = 1f;

		[Header("ガイド帯カラーオーバーライド")]
		[Tooltip("有効にするとスキンのガイド帯カラーを使用")]
		public bool OverrideGuideLineColor;

		public Color GuideLineColor;

		[Header("フリックノーツアセット")]
		public FlickNoteSkinAssetUnit FlickNoteAsset;

		[Header("左フリックノーツアセット")]
		public FlickNoteSkinAssetUnit LeftFlickNoteAsset;

		[Header("右フリックノーツアセット")]
		public FlickNoteSkinAssetUnit RightFlickNote;

		[Header("トレースノーツアセット")]
		public NoteSkinAssetUnit TraceNoteAsset;
	}
}

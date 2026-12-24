using UnityEngine;

namespace SiriusAsset
{
	[CreateAssetMenu(fileName = "ArrowGradientSettings", menuName = "Sirius/Live/Arrow Gradient Settings")]
	public class ArrowGradientSettings : ScriptableObject
	{
		[SerializeField]
		[Tooltip("グラデーション矢印マテリアル")]
		private Material _arrowGradientMaterial;

		[SerializeField]
		[Range(0.01f, 2f)]
		[Tooltip("帯が1往復する秒数（小さいほど速い）")]
		private float _gradientDuration = 0.4f;

		[SerializeField]
		[Range(0f, 2f)]
		[Tooltip("1周終わってから次の周回が始まるまでの停止時間（秒）")]
		private float _gradientPauseDuration;

		[SerializeField]
		[Range(0.01f, 1f)]
		[Tooltip("光の帯の幅（UV空間、小さいほど細い）")]
		private float _gradientBandWidth = 0.5f;

		[SerializeField]
		[Range(0f, 1f)]
		[Tooltip("光っていない部分の最小アルファ（0=透明, 1=完全不透明）")]
		private float _gradientMinAlpha = 0.7f;

		public Material ArrowGradientMaterial => _arrowGradientMaterial;

		public float GradientDuration => _gradientDuration;

		public float GradientPauseDuration => _gradientPauseDuration;

		public float GradientBandWidth => _gradientBandWidth;

		public float GradientMinAlpha => _gradientMinAlpha;
	}
}

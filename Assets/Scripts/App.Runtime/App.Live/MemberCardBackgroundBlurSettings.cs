using UnityEngine;

namespace App.Live
{
	[CreateAssetMenu(fileName = "MemberCardBackgroundBlurSettings", menuName = "App/Live/MemberCardBackgroundBlurSettings")]
	public class MemberCardBackgroundBlurSettings : ScriptableObject
	{
		[SerializeField]
		[Range(0f, 8f)]
		private int _iterations = 2;

		[Range(0f, 8f)]
		[SerializeField]
		private float _blurSize = 2f;

		[Range(0.1f, 1f)]
		[SerializeField]
		private float _scale = 0.5f;

		public int Iterations => _iterations;

		public float BlurSize => _blurSize;

		public float Scale => _scale;
	}
}

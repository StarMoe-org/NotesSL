using System;
using App.UI;
using UnityEngine;

namespace SiriusAsset.Live
{
	public class GekisouEffectAsset : MonoBehaviour
	{
		[SerializeField]
		private Animator _gekisouAnimator;

		[SerializeField]
		private string _fadeClipName = "gekisou_start_startfade";

		[SerializeField]
		private string _inClipName = "gekisou_start_in";

		[SerializeField]
		private string _outClipName = "gekisou_spotlight_out";

		[SerializeField]
		private UIVideoImage _backgroundVideoImage;

		[SerializeField]
		private Canvas _videoCanvas;

		[SerializeField]
		private GekisouBgMaterialSetter _gekisouBgMaterialSetter;

		[Header("一時停止時にPauseする対象")]
		[SerializeField]
		private ParticleSystem[] _pauseTargetParticleSystems;

		public Animator GekisouAnimator => _gekisouAnimator;

		public string FadeClipName => _fadeClipName;

		public string InClipName => _inClipName;

		public string OutClipName => _outClipName;

		public UIVideoImage BackgroundVideoImage => _backgroundVideoImage;

		public Canvas VideoCanvas => _videoCanvas;

		public GekisouBgMaterialSetter BgMaterialSetter => _gekisouBgMaterialSetter;

		public ReadOnlySpan<ParticleSystem> PauseTargetParticleSystems => _pauseTargetParticleSystems.AsSpan();
	}
}

using UnityEngine;

namespace Fwk.UI
{
	[RequireComponent(typeof(UIButton))]
	public abstract class ButtonAnimation : MonoBehaviour
	{
		[Header("ドラッグ開始時にアニメーションを維持するか")]
		[SerializeField]
		private bool _keepAnimationWhenDrag = true;

		private bool _isPlaying;

		private bool _isInitialized;

		protected virtual void OnDestroy()
		{
		}

		public void SoftReset()
		{
			bool isInitialized = _isInitialized;
			_isPlaying = false;
			if (isInitialized)
			{
				OnSoftReset();
			}
		}

		public void Init()
		{
			_isInitialized = true;
			OnInit();
		}

		public void PlayPressedAnimation()
		{
			_isPlaying = true;
			OnPlayPressedAnimation();
		}

		public void PlayResetAnimation()
		{
			if (_isPlaying)
			{
				_isPlaying = false;
				OnPlayResetAnimation();
			}
		}

		protected abstract void OnSoftReset();

		protected abstract void OnInit();

		protected abstract void OnPlayPressedAnimation();

		protected abstract void OnPlayResetAnimation();
	}
}

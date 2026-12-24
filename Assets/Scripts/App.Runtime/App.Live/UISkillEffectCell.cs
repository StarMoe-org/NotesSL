using System;
using Fwk.UI;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

namespace App.Live
{
	public class UISkillEffectCell : UIPart, ILivePausable
	{
		[SerializeField]
		private UIText _text;

		[SerializeField]
		private Image _baseImage;

		[SerializeField]
		private Image _frameImage;

		[SerializeField]
		private Image _memberImage;

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private string _showAnimationStateName;

		[SerializeField]
		private string _hideAnimationClipName;

		private int _showAnimationClipHash;

		private AnimationFinishEventTrigger _hideAnimationFinishEventTrigger;

		private Action<UISkillEffectCell> _onCompleteCache;

		[Button(null, EButtonEnableMode.Always)]
		public void Initialize()
		{
			int showAnimationClipHash = Animator.StringToHash(_showAnimationStateName);
			Animator animator = _animator;
			string hideAnimationClipName = _hideAnimationClipName;
			_showAnimationClipHash = showAnimationClipHash;
			_hideAnimationFinishEventTrigger = new AnimationFinishEventTrigger(animator, hideAnimationClipName, OnFinishHideAnimation);
		}

		public void ShowCell(string skillEffectName, Sprite frameSprite, Sprite baseSprite, Sprite memberSprite, Action<UISkillEffectCell> onComplete)
		{
			_text.SetText(skillEffectName);
			_baseImage.sprite = baseSprite;
			_frameImage.sprite = frameSprite;
			if (memberSprite != null)
			{
				_memberImage.sprite = memberSprite;
			}
			_onCompleteCache = onComplete;
			Play();
		}

		[Button(null, EButtonEnableMode.Always)]
		private void Play()
		{
			_animator.Play(_showAnimationClipHash);
		}

		protected override void OnKilled()
		{
			_hideAnimationFinishEventTrigger?.Dispose();
			_hideAnimationFinishEventTrigger = null;
			_onCompleteCache = null;
		}

		public void Pause()
		{
			_animator.speed = 0f;
		}

		public void Resume()
		{
			_animator.speed = 1f;
		}

		private void OnFinishHideAnimation()
		{
			_onCompleteCache?.Invoke(this);
			_onCompleteCache = null;
		}
	}
}

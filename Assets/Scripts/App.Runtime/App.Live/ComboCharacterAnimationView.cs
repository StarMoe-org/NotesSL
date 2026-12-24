using System;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

namespace App.Live
{
	public class ComboCharacterAnimationView : MonoBehaviour, ILivePausable
	{
		private sealed class CutinWaitEventReceiver : MonoBehaviour
		{
			private Action _action;

			public void SetAction(Action action)
			{
				_action = action;
			}

			public void OnComboCutinWaitEvent()
			{
				_action?.Invoke();
			}
		}

		[SerializeField]
		private RawImage _rawImage1;

		[SerializeField]
		private RawImage _rawImage2;

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private AnimationEventHandler _playVoiceEventHandler;

		[SerializeField]
		private string _idleAnimationClipName = "combo_idle";

		[SerializeField]
		private string _commonInAnimationClipName = "combo_anim";

		private int _comboAnimationHash;

		private int _idleAnimationHash;

		private static readonly int _cancelAnimHash = Animator.StringToHash("Cancel");

		private int _currentVoiceEventIndex;

		private Action<int> _onPlayVoice;

		private Action _onComplete;

		private Func<bool> _isVoicePlaying;

		private Func<bool> _isCutinMotionPlaying;

		private bool _hasPendingVoiceRequest;

		private int _pendingVoiceEventIndex;

		private bool _isPausedByLive;

		private bool _isWaitingVoice;

		private float _voiceWaitElapsed;

		private bool _isWaitingCutinEnd;

		private float _cutinWaitElapsed;

		private CutinWaitEventReceiver _cutinWaitEventReceiver;

		private AnimationFinishEventTrigger _finishEventTrigger;

		public void Initialize(RenderTexture[] renderTextures, Action<int> onPlayVoice, Action onComplete, Func<bool> isVoicePlaying, Func<bool> isCutinMotionPlaying)
		{
			_rawImage1.texture = renderTextures[0];
			if ((uint)renderTextures.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			RawImage rawImage = _rawImage2;
			if (rawImage is null)
			{
				throw new NullReferenceException();
			}
			rawImage.texture = renderTextures[1];
			_onPlayVoice = onPlayVoice;
			_isVoicePlaying = isVoicePlaying;
			_isCutinMotionPlaying = isCutinMotionPlaying;
			int comboAnimationHash = Animator.StringToHash(_commonInAnimationClipName);
			string idleAnimationClipName = _idleAnimationClipName;
			_comboAnimationHash = comboAnimationHash;
			int idleAnimationHash = Animator.StringToHash(idleAnimationClipName);
			AnimationEventHandler playVoiceEventHandler = _playVoiceEventHandler;
			_idleAnimationHash = idleAnimationHash;
			playVoiceEventHandler.Register(OnPlayVoice);
			_onComplete = onComplete;
			_finishEventTrigger = new AnimationFinishEventTrigger(_animator, _commonInAnimationClipName, OnComplete);
			if (_cutinWaitEventReceiver == null)
			{
				_cutinWaitEventReceiver = _animator.gameObject.AddComponent<CutinWaitEventReceiver>();
			}
			_cutinWaitEventReceiver.SetAction(OnComboCutinWaitEvent);
		}

		public bool IsPlayingAnimation()
		{
			if (_animator.GetNextAnimatorStateInfo(0).shortNameHash == _idleAnimationHash)
			{
				return false;
			}
			AnimatorStateInfo currentAnimatorStateInfo = _animator.GetCurrentAnimatorStateInfo(0);
			if (!(currentAnimatorStateInfo.normalizedTime < 1f))
			{
				return false;
			}
			return currentAnimatorStateInfo.shortNameHash == _comboAnimationHash;
		}

		[Button(null, EButtonEnableMode.Always)]
		public void PlayAnimation()
		{
			_animator.SetBool(_cancelAnimHash, value: false);
			_currentVoiceEventIndex = 0;
			_hasPendingVoiceRequest = false;
			_isWaitingVoice = false;
			_isWaitingCutinEnd = false;
			ApplyAnimatorSpeed();
			_animator.Play(_comboAnimationHash);
		}

		public void Pause()
		{
			_isPausedByLive = true;
			ApplyAnimatorSpeed();
		}

		public void Resume()
		{
			_isPausedByLive = false;
			ApplyAnimatorSpeed();
		}

		public void CancelAnimation()
		{
			_animator.SetBool(_cancelAnimHash, value: true);
			_hasPendingVoiceRequest = false;
			_isWaitingVoice = false;
			_isWaitingCutinEnd = false;
			ApplyAnimatorSpeed();
		}

		public void ManualUpdate()
		{
			UpdateCutinWait();
			UpdateVoiceWait();
		}

		private void UpdateVoiceWait()
		{
			if (!_hasPendingVoiceRequest)
			{
				return;
			}
			bool isPausedByLive = _isPausedByLive;
			float num = _voiceWaitElapsed;
			if (!isPausedByLive)
			{
				float deltaTime = Time.deltaTime;
				_voiceWaitElapsed = num + deltaTime;
				num += deltaTime;
			}
			if (!(num >= 6f))
			{
				Func<bool> isVoicePlaying = _isVoicePlaying;
				if (isVoicePlaying != null && isVoicePlaying())
				{
					return;
				}
			}
			_onPlayVoice?.Invoke(_pendingVoiceEventIndex);
			_hasPendingVoiceRequest = false;
			_isWaitingVoice = false;
			ApplyAnimatorSpeed();
		}

		private void OnComboCutinWaitEvent()
		{
			if (!_animator.GetBool(_cancelAnimHash) && IsCutinWaitTargetRemaining())
			{
				_cutinWaitElapsed = 0f;
				_isWaitingCutinEnd = true;
				ApplyAnimatorSpeed();
			}
		}

		private void UpdateCutinWait()
		{
			if (!_isWaitingCutinEnd)
			{
				return;
			}
			bool isPausedByLive = _isPausedByLive;
			float num = _cutinWaitElapsed;
			if (!isPausedByLive)
			{
				float deltaTime = Time.deltaTime;
				_cutinWaitElapsed = num + deltaTime;
				num += deltaTime;
			}
			if (!(num >= 10f))
			{
				if (!IsCutinWaitTargetRemaining())
				{
					_isWaitingCutinEnd = false;
					ApplyAnimatorSpeed();
				}
			}
			else
			{
				_isWaitingCutinEnd = false;
				ApplyAnimatorSpeed();
			}
		}

		private bool IsCutinWaitTargetRemaining()
		{
			if (!_hasPendingVoiceRequest)
			{
				Func<bool> isVoicePlaying = _isVoicePlaying;
				if (isVoicePlaying != null && isVoicePlaying())
				{
					return true;
				}
				return _isCutinMotionPlaying?.Invoke() ?? false;
			}
			return true;
		}

		private void OnPlayVoice()
		{
			int currentVoiceEventIndex = _currentVoiceEventIndex;
			if (currentVoiceEventIndex != 0)
			{
				Func<bool> isVoicePlaying = _isVoicePlaying;
				if (isVoicePlaying != null)
				{
					if (isVoicePlaying())
					{
						if (!_animator.GetBool(_cancelAnimHash))
						{
							int currentVoiceEventIndex2 = _currentVoiceEventIndex;
							_hasPendingVoiceRequest = true;
							_isWaitingVoice = true;
							_pendingVoiceEventIndex = currentVoiceEventIndex2;
							_voiceWaitElapsed = 0f;
							ApplyAnimatorSpeed();
							_currentVoiceEventIndex++;
						}
						return;
					}
					currentVoiceEventIndex = _currentVoiceEventIndex;
				}
			}
			Action<int> onPlayVoice = _onPlayVoice;
			if (onPlayVoice != null)
			{
				onPlayVoice(currentVoiceEventIndex);
				currentVoiceEventIndex = _currentVoiceEventIndex;
			}
			_currentVoiceEventIndex = currentVoiceEventIndex + 1;
		}

		private void ApplyAnimatorSpeed()
		{
			bool isPausedByLive = _isPausedByLive;
			Animator animator = _animator;
			int value;
			if (isPausedByLive)
			{
				value = 0;
			}
			else
			{
				if (_isWaitingVoice)
				{
					animator.speed = BitConverter.Int32BitsToSingle(0);
					return;
				}
				value = ((!_isWaitingCutinEnd) ? 1065353216 : 0);
			}
			animator.speed = BitConverter.Int32BitsToSingle(value);
		}

		private void OnComplete()
		{
			_onComplete?.Invoke();
		}

		private void OnDestroy()
		{
			_finishEventTrigger?.Dispose();
		}
	}
}

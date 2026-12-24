using System;
using Fwk.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace Fwk.UI
{
	public class UITransitionWidget : UIWidget
	{
		private enum TransitionState
		{
			Ready,
			FadeOut,
			WaitingFadeIn,
			FadeIn
		}

		public enum Mode
		{
			Alpha,
			Scale
		}

		[SerializeField]
		private Image _fadeImage;

		[SerializeField]
		private AnimationCurve _fadeCurve;

		private TransitionState _state;

		private Mode _transitionMode;

		private float _fadeDuration;

		private float _fadeRemainTime;

		private Action _onFadeOutFinished;

		private Action _onFadeInFinished;

		private float _startScale;

		private float _startAlpha;

		protected override void OnKilled()
		{
			_onFadeOutFinished = null;
			_onFadeInFinished = null;
		}

		protected override void Awake()
		{
		}

		public void Init()
		{
			_fadeImage.enabled = true;
			Image fadeImage = _fadeImage;
			_state = TransitionState.Ready;
			Color color = fadeImage.color;
			Image fadeImage2 = _fadeImage;
			_startAlpha = color.a;
			_startScale = fadeImage2.transform.localScale.x;
			Hide();
		}

		public void FadeOutByColor(in Color fadeInColor, float fadeOutDuration, Action onFadeOutFinished = null)
		{
			TransitionState state = _state;
			if (state <= TransitionState.FadeOut)
			{
				if (state == TransitionState.Ready)
				{
					goto IL_0178;
				}
				if (state == TransitionState.FadeOut)
				{
					Delegate obj = Delegate.Combine(_onFadeOutFinished, onFadeOutFinished);
					if (obj is not null)
					{
						if (!(obj is Action))
						{
							throw new InvalidCastException();
						}
						_onFadeOutFinished = obj as Action;
						if (!(obj is Action))
						{
							throw new InvalidCastException();
						}
					}
					else
					{
						_onFadeOutFinished = null;
					}
					return;
				}
			}
			else
			{
				if (state == TransitionState.WaitingFadeIn)
				{
					onFadeOutFinished?.Invoke();
					return;
				}
				if (state == TransitionState.FadeIn)
				{
					Debug.LogWarning("Run transition during the fade out, is that ok?");
					Action onFadeInFinished = _onFadeInFinished;
					_onFadeInFinished = null;
					onFadeInFinished?.Invoke();
					goto IL_0178;
				}
			}
			IL_020b:
			SetColor(fadeInColor);
			ResetScaleTransitionRatio();
			_transitionMode = Mode.Alpha;
			FadeOutInternal(fadeOutDuration);
			return;
			IL_0178:
			Delegate obj2 = Delegate.Combine(_onFadeOutFinished, onFadeOutFinished);
			if (obj2 is not null)
			{
				if (!(obj2 is Action))
				{
					throw new InvalidCastException();
				}
				_onFadeOutFinished = obj2 as Action;
				if (!(obj2 is Action))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_onFadeOutFinished = null;
			}
			goto IL_020b;
		}

		private void FadeOutInternal(float fadeOutDuration)
		{
			_fadeDuration = fadeOutDuration;
			_fadeRemainTime = fadeOutDuration;
			Show();
			if (_fadeRemainTime > 0f)
			{
				SetTransitionRatio(0f);
				_state = TransitionState.FadeOut;
			}
			else
			{
				SetTransitionRatio(1f);
				_state = TransitionState.WaitingFadeIn;
				OnFadeOutFinished();
			}
		}

		public void FadeIn(float fadeInDuration, bool isForce, Action onFadeInFinished, Color? overrideColor, Mode? overrideMode)
		{
			TransitionState state = _state;
			if (state <= TransitionState.FadeOut)
			{
				if (state != TransitionState.Ready)
				{
					if (state != TransitionState.FadeOut)
					{
						goto IL_0263;
					}
					if (!isForce)
					{
						Debug.LogWarning("Run transition during the fade in, is that ok?");
					}
					Action onFadeOutFinished = _onFadeOutFinished;
					_onFadeOutFinished = null;
					onFadeOutFinished?.Invoke();
				}
				else if (!isForce)
				{
					onFadeInFinished?.Invoke();
					return;
				}
			}
			else if (state != TransitionState.WaitingFadeIn)
			{
				if (state != TransitionState.FadeIn)
				{
					goto IL_0263;
				}
				Delegate obj = Delegate.Combine(_onFadeInFinished, onFadeInFinished);
				if (obj is not null)
				{
					if (!(obj is Action))
					{
						throw new InvalidCastException();
					}
					_onFadeInFinished = obj as Action;
					if (!(obj is Action))
					{
						throw new InvalidCastException();
					}
				}
				else
				{
					_onFadeInFinished = null;
				}
				return;
			}
			Delegate obj2 = Delegate.Combine(_onFadeInFinished, onFadeInFinished);
			if (obj2 is not null)
			{
				if (!(obj2 is Action))
				{
					throw new InvalidCastException();
				}
				_onFadeInFinished = obj2 as Action;
				if (!(obj2 is Action))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_onFadeInFinished = null;
			}
			IL_0263:
			if (overrideColor.HasValue)
			{
				SetColor(((Color?)overrideColor).Value);
			}
			if (overrideMode.HasValue)
			{
				_transitionMode = ((Mode?)overrideMode).Value;
			}
			_fadeDuration = fadeInDuration;
			_fadeRemainTime = fadeInDuration;
			if (fadeInDuration > 0f)
			{
				SetTransitionRatio(1f);
				_state = TransitionState.FadeIn;
				Show();
			}
			else
			{
				SetTransitionRatio(0f);
				_state = TransitionState.Ready;
				OnFadeInFinished();
			}
		}

		private void SetColor(Color c)
		{
			Image fadeImage = _fadeImage;
			Color color = fadeImage.color;
			fadeImage.color = new Color
			{
				r = c.r,
				g = c.g,
				b = c.b,
				a = color.a
			};
		}

		private void ResetScaleTransitionRatio()
		{
			Transform transform = _fadeImage.transform;
			float startScale = _startScale;
			float x = MathUtility.OneVector3.x;
			float y = MathUtility.OneVector3.y;
			float z = MathUtility.OneVector3.z;
			transform.localScale = new Vector3
			{
				x = startScale * x,
				y = startScale * y,
				z = z * startScale
			};
		}

		private void SetTransitionRatio(float ratio)
		{
			switch (_transitionMode)
			{
			case Mode.Alpha:
			{
				Color color = _fadeImage.color;
				_fadeImage.color = new Color
				{
					r = color.r,
					g = color.g,
					b = color.b,
					a = ((ratio < 0f) ? 0f : ((!(ratio > 1f)) ? ratio : 1f))
				};
				break;
			}
			case Mode.Scale:
			{
				Transform transform = _fadeImage.transform;
				AnimationCurve fadeCurve = _fadeCurve;
				float y = MathUtility.OneVector3.y;
				float z = MathUtility.OneVector3.z;
				float x = MathUtility.OneVector3.x;
				float num = fadeCurve.Evaluate((ratio < 0f) ? 0f : ((!(ratio > 1f)) ? ratio : 1f));
				transform.localScale = new Vector3
				{
					x = x * num,
					y = y * num,
					z = z * num
				};
				break;
			}
			}
		}

		public override void OnUpdated(float deltaTime)
		{
			float transitionRatio;
			switch (_state)
			{
			case TransitionState.FadeOut:
			{
				float fadeRemainTime2 = _fadeRemainTime;
				_fadeRemainTime = fadeRemainTime2 - deltaTime;
				if (!(fadeRemainTime2 - deltaTime <= 0f))
				{
					transitionRatio = 1f - (fadeRemainTime2 - deltaTime) / _fadeDuration;
					goto IL_0132;
				}
				SetTransitionRatio(1f);
				_state = TransitionState.WaitingFadeIn;
				OnFadeOutFinished();
				break;
			}
			case TransitionState.FadeIn:
				{
					float fadeRemainTime = _fadeRemainTime;
					_fadeRemainTime = fadeRemainTime - deltaTime;
					if (!(fadeRemainTime - deltaTime <= 0f))
					{
						transitionRatio = (fadeRemainTime - deltaTime) / _fadeDuration;
						goto IL_0132;
					}
					SetTransitionRatio(0f);
					_state = TransitionState.Ready;
					OnFadeInFinished();
					break;
				}
				IL_0132:
				SetTransitionRatio(transitionRatio);
				break;
			}
		}

		public bool IsFadeOutFinished()
		{
			return _state == TransitionState.WaitingFadeIn;
		}

		public bool IsFadeInFinished()
		{
			return _state == TransitionState.Ready;
		}

		private void OnFadeOutFinished()
		{
			Action onFadeOutFinished = _onFadeOutFinished;
			_onFadeOutFinished = null;
			onFadeOutFinished?.Invoke();
		}

		private void OnFadeInFinished()
		{
			Hide();
			Action onFadeInFinished = _onFadeInFinished;
			_onFadeInFinished = null;
			onFadeInFinished?.Invoke();
		}
	}
}

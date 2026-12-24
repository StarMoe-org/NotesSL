using System;
using System.Runtime.CompilerServices;
using App.Runtime.Color;
using Cpp2CS.Layouts;
using Cysharp.Text;
using DG.Tweening;
using Fwk.UI;
using TMPro;
using UnityEngine;

namespace App.Live
{
	public class LiveScoreView : UIPart
	{
		[SerializeField]
		private int _minDisplayDigits = 8;

		[SerializeField]
		private TextMeshProUGUI _scoreText;

		[SerializeField]
		private UICountInfoView _countInfoView;

		[SerializeField]
		private float _animDuration = 0.24f;

		private int _currentScore = -1;

		private int _lastShownScore = int.MinValue;

		private int _prevScore = -1;

		private float _lastTweenValue;

		private string _zeroFillColorTag;

		private Tween _updateTween;

		private float Duration => _animDuration;

		public bool Pause
		{
			get
			{
				Tween updateTween = _updateTween;
				if (updateTween != null)
				{
					return !updateTween.IsPlaying();
				}
				return false;
			}
			set
			{
				Tween updateTween = _updateTween;
				if (value)
				{
					if (updateTween != null)
					{
						Tween tween = updateTween.Pause();
					}
				}
				else if (updateTween != null)
				{
					Tween tween2 = updateTween.Play();
				}
				_countInfoView.Pause = value;
			}
		}

		protected override void OnKilled()
		{
			_updateTween?.Kill();
			_updateTween = null;
		}

		public void Initialize()
		{
			Pause = false;
			_prevScore = 0;
			_currentScore = 0;
			_lastShownScore = int.MinValue;
			_zeroFillColorTag = "<color=#" + ColorName.Gray_ZeroFill.ToHtmlString("B1AFC1") + ">";
			_countInfoView.Initialize();
			OnUpdateTween(0);
			_updateTween = DOTween.To(TweenGetter, TweenSetter, 1f, Duration).SetTarget(this).SetAutoKill(autoKillOnCompletion: false)
				.Pause();
		}

		public void UpdateScore(int score)
		{
			UpdateScore(score, _animDuration);
		}

		private void UpdateScore(int score, float duration)
		{
			int currentScore = _currentScore;
			if (score == currentScore)
			{
				return;
			}
			if (score - currentScore >= 0)
			{
				UICountInfoView countInfoView = _countInfoView;
				_prevScore = currentScore;
				_currentScore = score;
				countInfoView.ShowCount(score - currentScore);
				Tween updateTween = _updateTween;
				_animDuration = duration;
				if (updateTween != null)
				{
					updateTween.Complete();
					_updateTween?.Restart();
				}
			}
			else
			{
				AdjustScoreSilently(score);
			}
		}

		private void AdjustScoreSilently(int score)
		{
			Tween updateTween = _updateTween;
			if (updateTween != null)
			{
				if (!updateTween.IsActive())
				{
					_prevScore = score;
					_currentScore = score;
					OnUpdateTween(score);
					return;
				}
				if (!_updateTween.IsPlaying())
				{
					_prevScore = score;
					_currentScore = score;
					OnUpdateTween(score);
					return;
				}
				float lastTweenValue = _lastTweenValue;
				double num = LerpScore(_prevScore, _currentScore, lastTweenValue);
				if (lastTweenValue < 0.999f)
				{
					num = (num - (double)score * (double)lastTweenValue) / (1.0 - (double)lastTweenValue);
				}
				int prevScore = RoundScore(num);
				_currentScore = score;
				_prevScore = prevScore;
			}
			else
			{
				_prevScore = score;
				_currentScore = score;
				OnUpdateTween(score);
			}
		}

		private float TweenGetter()
		{
			return 0f;
		}

		private void TweenSetter(float value)
		{
			int prevScore = _prevScore;
			int currentScore = _currentScore;
			_lastTweenValue = value;
			OnUpdateTween(RoundScore(LerpScore(prevScore, currentScore, value)));
		}

		private static double LerpScore(int from, int to, float t)
		{
			return ((double)to - (double)from) * (double)((t < 0f) ? 0f : ((!(t > 1f)) ? t : 1f)) + (double)from;
		}

		private static int RoundScore(double value)
		{
			double num4;
			if (!(value >= 0.0))
			{
				double num = Math.Truncate(value);
				if (((value != num) ? (value - num) : ((value == 0.0) ? value : ((!(value < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num2 = -1.0;
					double num3 = num;
					num4 = (((((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue))) & 1L) != 0L) ? (num + num2) : num);
				}
				else
				{
					num4 = Math.Ceiling(value + -0.5);
				}
			}
			else
			{
				double num5 = Math.Truncate(value);
				if (((value != num5) ? (value - num5) : ((value == 0.0) ? value : ((!(value < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num2 = 1.0;
					double num6 = num5;
					num4 = (((((num6 != num6) ? 0L : ((!(num6 < 9.223372036854776E+18)) ? long.MaxValue : ((num6 > -9.223372036854776E+18) ? ((long)num6) : long.MinValue))) & 1L) != 0L) ? (num5 + num2) : num5);
				}
				else
				{
					num4 = Math.Floor(value + 0.5);
				}
			}
			int result;
			if (num4 == double.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				double num7 = num4;
				result = ((num7 == num7) ? ((!(num7 < 2147483648.0)) ? int.MaxValue : ((num7 > -2147483648.0) ? ((int)num7) : int.MinValue)) : 0);
			}
			return result;
		}

		public void OnUpdateTween(int score)
		{
			Utf16ValueStringBuilder utf16ValueStringBuilder = default;
			if (_lastShownScore == score)
			{
				return;
			}
			_lastShownScore = score;
			utf16ValueStringBuilder = ZString.CreateStringBuilder();
			string zeroFillColorTag = _zeroFillColorTag;
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			try
			{
				ReadOnlySpan<char> value = ((zeroFillColorTag != null) ? global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan(zeroFillColorTag)), zeroFillColorTag.Length) : default(ReadOnlySpan<char>));
				RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
				utf16ValueStringBuilder.Append(value);
				int minDisplayDigits = _minDisplayDigits;
				int digitsSize = score.GetDigitsSize();
				if (minDisplayDigits - digitsSize >= 1)
				{
					int num = minDisplayDigits - digitsSize;
					while (true)
					{
						RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
						char[] buffer = Unsafe.As<Utf16ValueStringBuilder, Cysharp_Text_Utf16ValueStringBuilder>(ref utf16ValueStringBuilder).buffer;
						int index = Unsafe.As<Utf16ValueStringBuilder, Cysharp_Text_Utf16ValueStringBuilder>(ref utf16ValueStringBuilder).index;
						int num2 = buffer.Length;
						long num3;
						if (num2 - index >= 1)
						{
							utf16ValueStringBuilder.Advance(1);
							num3 = (uint)index;
						}
						else
						{
							RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
							utf16ValueStringBuilder.Grow(1);
							index = Unsafe.As<Utf16ValueStringBuilder, Cysharp_Text_Utf16ValueStringBuilder>(ref utf16ValueStringBuilder).index;
							buffer = Unsafe.As<Utf16ValueStringBuilder, Cysharp_Text_Utf16ValueStringBuilder>(ref utf16ValueStringBuilder).buffer;
							utf16ValueStringBuilder.Advance(1);
							num2 = buffer.Length;
							num3 = (uint)index;
						}
						if ((uint)index >= (uint)num2)
						{
							throw new IndexOutOfRangeException();
						}
						buffer[(nint)num3] = '0';
						if (num == 1)
						{
							break;
						}
						num += -1;
					}
				}
				RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
				ref char rawStringData = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("</color>"));
				int length = "</color>".Length;
				RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
				utf16ValueStringBuilder.Append(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref rawStringData, length));
				utf16ValueStringBuilder.Append(score);
				_scoreText.SetText(utf16ValueStringBuilder);
			}
			finally
			{
				RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
				utf16ValueStringBuilder.Dispose();
			}
		}
	}
}

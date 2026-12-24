using UnityEngine;
using System;
using Cpp2CS;

namespace Live2DAnimation
{
	public sealed class AdvLipSyncPolicy
	{
		private struct AdvCalmPreset
		{
			public float AttackSeconds;

			public float ReleaseSeconds;

			public float ShortSilenceHoldSeconds;

			public float HighFrequencySuppressionSeconds;

			public float SpeakingThreshold;

			public float SilenceFloor;

			public float SpeechFloor;

			public float MinimumSpeechOpening;

			public float SpeechOnsetVisibleOpening;

			public float OpenScale;

			public float OpenCompression;

			public float OpenCap;

			public float MouthFormScale;

			public float MouthFormOpenSuppression;

			public float MouthFormBaseToDefaultRate;
		}

		internal struct PresentationState
		{
			public float FilteredOpen;

			public float PresentedOpen;

			public float HoldTimer;
		}

		private const float OpeningSuppressionMultiplier = 0.65f;

		private const float SilentGapFormThresholdMultiplier = 0.7f;

		private static readonly AdvCalmPreset FallbackPreset = new AdvCalmPreset
		{
			AttackSeconds = 0.032f,
			ReleaseSeconds = 0.1f,
			ShortSilenceHoldSeconds = 0.06f,
			HighFrequencySuppressionSeconds = 0.022f,
			SpeakingThreshold = 0.026f,
			SilenceFloor = 0.015f,
			SpeechFloor = 0.11f,
			MinimumSpeechOpening = 0.17f,
			SpeechOnsetVisibleOpening = 0.13f,
			OpenScale = 1.03f,
			OpenCompression = 0.07f,
			OpenCap = 0.88f,
			MouthFormScale = 1f
		};

		private static readonly AdvCalmPreset MotionSyncPreset = new AdvCalmPreset
		{
			AttackSeconds = 0.028f,
			ReleaseSeconds = 0.085f,
			ShortSilenceHoldSeconds = 0.05f,
			HighFrequencySuppressionSeconds = 0.018f,
			SpeakingThreshold = 0.022f,
			SilenceFloor = 0.0125f,
			SpeechFloor = 0.1f,
			MinimumSpeechOpening = 0.145f,
			SpeechOnsetVisibleOpening = 0.12f,
			OpenScale = 0.94f,
			OpenCompression = 0.06f,
			OpenCap = 0.82f,
			MouthFormScale = 0.82f,
			MouthFormOpenSuppression = 0.16f,
			MouthFormBaseToDefaultRate = 1f
		};

		internal PresentationState _state;

		internal LipSyncPresentationMode _mode;

		private AdvLipSyncStaticProfile _profile = new AdvLipSyncStaticProfile
		{
			OpenScale = 1f,
			FormScale = 1f,
			UseMouthForm = true
		};

		public LipSyncPresentationMode Mode => _mode;

		public void SetProfile(AdvLipSyncStaticProfile profile)
		{
			_profile.UseMouthForm = profile.UseMouthForm;
			_state = default;
			_profile.OpenScale = (((((uint)(BitConverter.SingleToInt32Bits(profile.OpenScale) & 0x7FFFFFFF) <= 2139095040u) ? profile.OpenScale : 1f) < 0f) ? 0f : (((uint)(BitConverter.SingleToInt32Bits(profile.OpenScale) & 0x7FFFFFFF) <= 2139095040u) ? profile.OpenScale : 1f));
			_profile.FormScale = (((((uint)(BitConverter.SingleToInt32Bits(profile.FormScale) & 0x7FFFFFFF) <= 2139095040u) ? profile.FormScale : 1f) < 0f) ? 0f : (((uint)(BitConverter.SingleToInt32Bits(profile.FormScale) & 0x7FFFFFFF) <= 2139095040u) ? profile.FormScale : 1f));
		}

		public void ResetState()
		{
			_state = default;
		}

		public AdvLipSyncFinalOutput Process(LipSyncPolicySourceType sourceType, AdvLipSyncRawInput input, float deltaTime)
		{
			float mouthForm;
			float openY2;
			if (_mode == LipSyncPresentationMode.AdvCalm)
			{
				if ((uint)(sourceType + -3) >= 2u)
				{
					if (sourceType != LipSyncPolicySourceType.MotionSync)
					{
						if (sourceType != LipSyncPolicySourceType.CriFallback)
						{
							goto IL_0148;
						}
						AdvLipSyncFinalOutput advLipSyncFinalOutput = ProcessAdvCalm(FallbackPreset, input, deltaTime);
						float openY = advLipSyncFinalOutput.OpenY;
						mouthForm = advLipSyncFinalOutput.MouthForm;
						openY2 = openY;
					}
					else
					{
						AdvLipSyncFinalOutput advLipSyncFinalOutput2 = ProcessAdvCalm(MotionSyncPreset, input, deltaTime);
						float openY3 = advLipSyncFinalOutput2.OpenY;
						mouthForm = advLipSyncFinalOutput2.MouthForm;
						openY2 = openY3;
					}
				}
				else
				{
					AdvLipSyncFinalOutput advLipSyncFinalOutput3 = ProcessAdvCalm(FallbackPreset, input, deltaTime);
					float openY4 = advLipSyncFinalOutput3.OpenY;
					mouthForm = advLipSyncFinalOutput3.MouthForm;
					openY2 = openY4;
				}
				return new AdvLipSyncFinalOutput
				{
					OpenY = openY2,
					MouthForm = mouthForm
				};
			}
			IL_0148:
			float num = ((input.OpenY < 0f) ? 0f : ((!(input.OpenY > 1f)) ? input.OpenY : 1f));
			mouthForm = input.MouthForm;
			openY2 = num;
			return new AdvLipSyncFinalOutput
			{
				OpenY = openY2,
				MouthForm = mouthForm
			};
		}

		private AdvLipSyncFinalOutput ProcessAdvCalm(AdvCalmPreset preset, AdvLipSyncRawInput input, float deltaTime)
		{
			float open = Mathf.Clamp01(input.OpenY * preset.OpenScale * _profile.OpenScale);
			open = Mathf.Min(CompressOpen(open, preset.OpenCompression), preset.OpenCap);
			// 说话刚开始的那一帧需要直接给出可见的开口量，wasOpen 用来判断之前是否已经张嘴
			bool wasOpen = _state.HoldTimer > 0f || _state.PresentedOpen >= Mathf.Max(preset.SilenceFloor, preset.MinimumSpeechOpening * 0.5f);
			if (input.IsSpeaking || input.OpenY >= preset.SpeakingThreshold)
			{
				_state.HoldTimer = preset.ShortSilenceHoldSeconds;
				if (open > 0f)
				{
					open = Mathf.Max(open, preset.SpeechFloor);
				}
				open = Mathf.Max(open, preset.MinimumSpeechOpening);
			}
			else
			{
				wasOpen = true;
				_state.HoldTimer = Mathf.Max(0f, _state.HoldTimer - deltaTime);
				if (_state.HoldTimer > 0f)
				{
					if (open > 0f)
					{
						open = Mathf.Max(open, preset.SpeechFloor);
					}
				}
				else if (open < preset.SilenceFloor)
				{
					open = 0f;
				}
			}
			float suppressionSeconds = preset.HighFrequencySuppressionSeconds;
			if (open > _state.FilteredOpen)
			{
				suppressionSeconds *= OpeningSuppressionMultiplier;
			}
			_state.FilteredOpen = Damp(_state.FilteredOpen, open, deltaTime, suppressionSeconds);
			float smoothSeconds = ((_state.FilteredOpen > _state.PresentedOpen) ? preset.AttackSeconds : preset.ReleaseSeconds);
			_state.PresentedOpen = Damp(_state.PresentedOpen, _state.FilteredOpen, deltaTime, smoothSeconds);
			float openY = Mathf.Clamp01(_state.PresentedOpen);
			if (!wasOpen)
			{
				openY = Mathf.Max(openY, preset.SpeechOnsetVisibleOpening);
				_state.FilteredOpen = Mathf.Max(_state.FilteredOpen, openY);
				_state.PresentedOpen = Mathf.Max(_state.PresentedOpen, openY);
			}
			float mouthForm = input.MouthForm;
			if (input.HasMouthForm && input.HasBaseMouthForm && _profile.UseMouthForm)
			{
				float formDelta = (input.HasMouthFormDelta ? input.MouthFormDelta : (input.MouthForm - input.BaseMouthForm));
				bool canBlendBaseToDefault = input.HasMouthFormDelta && input.HasDefaultMouthForm && input.CanBlendMouthFormBaseToDefault;
				float speakingOpen = Mathf.Max(preset.SpeakingThreshold, preset.SpeechFloor);
				float formWeight = Mathf.InverseLerp(speakingOpen * SilentGapFormThresholdMultiplier, speakingOpen, openY);
				float baseMouthForm = input.BaseMouthForm;
				if (canBlendBaseToDefault)
				{
					baseMouthForm = Mathf.Lerp(baseMouthForm, input.DefaultMouthForm, formWeight * preset.MouthFormBaseToDefaultRate);
				}
				float openSuppression = 1f - Mathf.Clamp01(openY) * preset.MouthFormOpenSuppression;
				mouthForm = baseMouthForm + formWeight * (openSuppression * (formDelta * preset.MouthFormScale * _profile.FormScale));
			}
			return new AdvLipSyncFinalOutput
			{
				OpenY = openY,
				MouthForm = mouthForm
			};
		}

		private static float CompressOpen(float value, float compression)
		{
			if (compression <= 0f)
			{
				return value;
			}
			return value / (value * compression + 1f);
		}

		private static float Damp(float current, float target, float deltaTime, float smoothSeconds)
		{
			if (smoothSeconds <= 0f)
			{
				return target;
			}
			float num = NativeImports.expf(-deltaTime / smoothSeconds);
			return (target - current) * ((1f - num < 0f) ? 0f : ((!(1f - num > 1f)) ? (1f - num) : 1f)) + current;
		}
	}
}

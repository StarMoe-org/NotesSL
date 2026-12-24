using System;
using Cpp2CS;
using CriWare;
using Fwk.Generic;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework.MouthMovement;
using Live2D.CubismMotionSyncPlugin.Framework;
using Live2D.CubismMotionSyncPlugin.Framework.Processor;
using Live2D.CubismMotionSyncPlugin.Framework.Processor.CRI;
using UnityEngine;

namespace Live2DAnimation
{
	public class Live2DLipSyncController
	{
		private class PseudoLipSyncParams
		{
			public float Speed = 1f;

			public float Timer;

			public float OpenScale;

			public float DampVelocity;

			public bool IsOpen;

			public void Reset()
			{
				IsOpen = false;
				Speed = 1f;
				Timer = 0f;
				OpenScale = 0.8f;
				DampVelocity = 0f;
			}
		}

		private CubismMouthController _targetRef;

		private float _defaultMouthOpening;

		private float _lipSyncScaleRate = 1f;

		private float _mouthOpening;

		private float _currentLevel;

		private float _beforeLevel;

		private float _manualLevel;

		private float _pseudoLipSyncMultiplier = 1f;

		private readonly AdvLipSyncPolicy _presentationPolicy = new AdvLipSyncPolicy();

		private CubismMotionSyncController _motionSyncController;

		private Live2DMotionSyncCriAudioInput _motionSyncCriAudioInput;

		private CriLipsAtomAnalyzer _criLipsAtomAnalyzer;

		private readonly PseudoLipSyncParams _pseudoLipSyncParams = new PseudoLipSyncParams();

		private float _timedPseudoLipSyncTimer;

		private float _timedPseudoLipSyncStopTimer;

		private CubismParameter[] _motionSyncTargetParameters;

		private float[] _motionSyncBaseValues;

		private float[] _motionSyncNeutralValues;

		private bool[] _motionSyncIsMouthParameter;

		private float _motionSyncMouthFormDelta;

		private bool _hasMotionSyncMouthFormDelta;

		private bool _canBlendMouthFormBaseToDefault;

		private bool _motionSyncNeutralCaptured;

		private int _motionSyncSettingIndex = -1;

		private float _motionSyncSpeechHintTimer;

		public bool IsLipSyncEnabled { get; private set; }

		public bool ExistsMotionSyncController => _motionSyncController != null;

		public LipMode CurrentLipMode { get; private set; }

		public Live2DLipSyncController(CubismMouthController targetRef)
		{
			_targetRef = targetRef;
			_defaultMouthOpening = 0f;
			_lipSyncScaleRate = 1f;
			RefreshMouthControllerEnabledState();
		}

		public void SetLipSyncPresentationProfile(AdvLipSyncStaticProfile profile)
		{
			_presentationPolicy.SetProfile(profile);
		}

		public void SetMotionSyncController(CubismMotionSyncController controller)
		{
			_motionSyncController = controller;
			if (!(_motionSyncController == null))
			{
				_motionSyncCriAudioInput = controller.GetComponent<Live2DMotionSyncCriAudioInput>();
				if (_motionSyncCriAudioInput == null)
				{
					Debug.LogWarning("[Live2DLipSyncController] Live2DMotionSyncCriAudioInput が見つからないため、MotionSync を無効化して CriLipsAtomAnalyzer へ切り替えます: " + controller.gameObject.name, controller);
					_motionSyncController = null;
					return;
				}
				_motionSyncCriAudioInput.Init(48000);
				AdvLipSyncPolicy presentationPolicy = _presentationPolicy;
				_motionSyncCriAudioInput.SetFreshPcmCaptureEnabled(presentationPolicy.Mode == LipSyncPresentationMode.AdvCalm);
				CurrentLipMode = LipMode.MotionSyncVoice;
				RefreshMouthControllerEnabledState();
			}
		}

		private bool TryInitMotionSyncTargetParameters()
		{
			CubismParameter[] motionSyncTargetParameters = _motionSyncTargetParameters;
			if (motionSyncTargetParameters == null || motionSyncTargetParameters.Length <= 0)
			{
				CubismMotionSyncController motionSyncController = _motionSyncController;
				if (motionSyncController is not null)
				{
					ICubismMotionSyncProcessor[] processors = motionSyncController.Processors;
					if (processors == null)
					{
						return false;
					}
					int num = processors.Length;
					if (num < 1)
					{
						return false;
					}
					ulong num2 = (uint)num;
					long num3 = (uint)(num & ~((int)((uint)num >> 31 << 31) >> 31));
					long num4 = 0L;
					long num5 = (long)num2;
					while (true)
					{
						if (num5 == 0L)
						{
							throw new IndexOutOfRangeException();
						}
						ICubismMotionSyncProcessor cubismMotionSyncProcessor = processors[(nint)num4];
						if (cubismMotionSyncProcessor != null && cubismMotionSyncProcessor is CubismMotionSyncCriProcessor)
						{
							CubismMotionSyncCriProcessor cubismMotionSyncCriProcessor = cubismMotionSyncProcessor as CubismMotionSyncCriProcessor;
							CubismParameter[] targetModelParameters = cubismMotionSyncCriProcessor.TargetModelParameters;
							if (targetModelParameters != null && targetModelParameters.Length >= 1)
							{
								_motionSyncTargetParameters = targetModelParameters;
								int settingIndex = cubismMotionSyncCriProcessor.SettingIndex;
								CubismParameter[] motionSyncTargetParameters2 = _motionSyncTargetParameters;
								_motionSyncSettingIndex = settingIndex;
								int num6 = motionSyncTargetParameters2.Length;
								_motionSyncBaseValues = new float[num6];
								_motionSyncNeutralValues = new float[num6];
								_motionSyncIsMouthParameter = new bool[num6];
								if (num6 < 1)
								{
									return true;
								}
								long num7 = 0L;
								int num8 = 0;
								while (true)
								{
									CubismParameter[] motionSyncTargetParameters3 = _motionSyncTargetParameters;
									bool[] motionSyncIsMouthParameter = _motionSyncIsMouthParameter;
									CubismParameter cubismParameter = motionSyncTargetParameters3[(nint)num7];
									bool flag = cubismParameter != null && (cubismParameter.Id == "ParamMouthOpenY" || cubismParameter.Id == "ParamMouthForm");
									if ((uint)num7 >= (uint)motionSyncIsMouthParameter.Length)
									{
										throw new IndexOutOfRangeException();
									}
									motionSyncIsMouthParameter[num8] = flag;
									if ((uint)num6 == num7 + 1L)
									{
										break;
									}
									num7++;
									num8++;
								}
								return true;
							}
						}
						if (num3 + -1L == 0L)
						{
							break;
						}
						num5 += -1L;
						num4++;
						num3 += -1L;
					}
					return false;
				}
				return false;
			}
			return true;
		}

		public void SetLipsAtomAnalyzer(CriLipsAtomAnalyzer analyzer)
		{
			_criLipsAtomAnalyzer = analyzer;
			if (analyzer == null)
			{
				if (IsLipSyncEnabled)
				{
					CurrentLipMode = LipMode.CriSyncVoice;
					RefreshMouthControllerEnabledState();
				}
			}
			else
			{
				CurrentLipMode = LipMode.CriSyncVoice;
				RefreshMouthControllerEnabledState();
			}
			SetMotionSyncEnabledIfPossible(flag: false);
		}

		public void SetLipSyncEnabled(bool flag, bool usePseudo = false)
		{
			SetLipSyncEnabledCommon(flag);
			if (flag)
			{
				if (usePseudo)
				{
					SetMotionSyncEnabledIfPossible(flag: false);
					CurrentLipMode = LipMode.Pseudo;
				}
				else if (ExistsMotionSyncController)
				{
					SetMotionSyncEnabledIfPossible(flag: true);
					CurrentLipMode = LipMode.MotionSyncVoice;
				}
				else
				{
					SetMotionSyncEnabledIfPossible(flag: false);
					CurrentLipMode = LipMode.CriSyncVoice;
				}
			}
			else
			{
				SetMotionSyncEnabledIfPossible(flag: false);
				CurrentLipMode = LipMode.Manual;
			}
			RefreshMouthControllerEnabledState();
		}

		private void SetLipSyncEnabledCommon(bool flag)
		{
			if (!flag && IsLipSyncEnabled)
			{
				_motionSyncNeutralCaptured = false;
			}
			_presentationPolicy.ResetState();
			IsLipSyncEnabled = flag;
			ResetLip();
			RefreshMouthControllerEnabledState();
			_motionSyncSpeechHintTimer = 0f;
			_canBlendMouthFormBaseToDefault = false;
			if (flag)
			{
				if (ShouldUseManagedMotionSyncProcessing())
				{
					_motionSyncNeutralCaptured = TryResolveMotionSyncNeutralValuesFromSilenceMapping();
					_canBlendMouthFormBaseToDefault = CanBlendMouthFormBaseToDefaultForModel();
					ResetMotionSyncProcessorState();
				}
				return;
			}
			AdvLipSyncPolicy presentationPolicy = _presentationPolicy;
			if (presentationPolicy.Mode != LipSyncPresentationMode.Default)
			{
				presentationPolicy._state.FilteredOpen = 0f;
				presentationPolicy._state.PresentedOpen = 0f;
				presentationPolicy._state.HoldTimer = 0f;
				presentationPolicy._mode = LipSyncPresentationMode.Default;
			}
		}

		private void SetMotionSyncEnabledIfPossible(bool flag)
		{
			if (ExistsMotionSyncController)
			{
				_motionSyncController.IsMotionSyncEnabled = flag && !ShouldUseManagedMotionSyncProcessing();
			}
		}

		private bool ShouldUseManagedMotionSyncProcessing()
		{
			if (ExistsMotionSyncController)
			{
				return _presentationPolicy.Mode == LipSyncPresentationMode.AdvCalm;
			}
			return false;
		}

		private void ResetMotionSyncProcessorState()
		{
			if (!ExistsMotionSyncController || _motionSyncController.Processors == null || !TryInitMotionSyncTargetParameters())
			{
				return;
			}
			CubismMotionSyncController motionSyncController = _motionSyncController;
			long num = 0L;
			while (true)
			{
				ICubismMotionSyncProcessor[] processors = motionSyncController.Processors;
				if (num >= processors.Length)
				{
					break;
				}
				ICubismMotionSyncProcessor cubismMotionSyncProcessor = processors[(nint)num];
				if (cubismMotionSyncProcessor != null && cubismMotionSyncProcessor is CubismMotionSyncCriProcessor)
				{
					(cubismMotionSyncProcessor as CubismMotionSyncCriProcessor).ResetProcessorState(_motionSyncNeutralValues);
					motionSyncController = _motionSyncController;
				}
				num++;
			}
		}

		private void CaptureMotionSyncBaseValues()
		{
			if (!TryInitMotionSyncTargetParameters())
			{
				return;
			}
			CubismParameter[] motionSyncTargetParameters = _motionSyncTargetParameters;
			for (long num = 0L; num < motionSyncTargetParameters.Length; num++)
			{
				CubismParameter cubismParameter = motionSyncTargetParameters[(nint)num];
				if (!(cubismParameter == null))
				{
					_motionSyncBaseValues[(nint)num] = ((!(cubismParameter.Id == "ParamMouthOpenY")) ? cubismParameter.Value : 0f);
				}
				motionSyncTargetParameters = _motionSyncTargetParameters;
			}
		}

		private void ApplyMotionSyncOnCapturedBase()
		{
			if (!TryInitMotionSyncTargetParameters() || !ExistsMotionSyncController)
			{
				return;
			}
			CaptureMotionSyncBaseValues();
			CubismMotionSyncController motionSyncController = _motionSyncController;
			motionSyncController.IsMotionSyncEnabled = true;
			motionSyncController.OnLateUpdate();
			CubismMotionSyncController motionSyncController2 = _motionSyncController;
			bool motionSyncNeutralCaptured = _motionSyncNeutralCaptured;
			CubismParameter[] motionSyncTargetParameters = _motionSyncTargetParameters;
			motionSyncController2.IsMotionSyncEnabled = false;
			long num;
			if (motionSyncNeutralCaptured)
			{
				num = 0L;
			}
			else
			{
				for (long num2 = 0L; num2 < motionSyncTargetParameters.Length; num2++)
				{
					CubismParameter cubismParameter = motionSyncTargetParameters[(nint)num2];
					if (cubismParameter != null)
					{
						_motionSyncNeutralValues[(nint)num2] = cubismParameter.Value;
					}
					motionSyncTargetParameters = _motionSyncTargetParameters;
				}
				_motionSyncNeutralCaptured = true;
				num = 0L;
			}
			while (true)
			{
				if (num >= motionSyncTargetParameters.Length)
				{
					return;
				}
				CubismParameter cubismParameter2 = motionSyncTargetParameters[(nint)num];
				if (!(cubismParameter2 == null))
				{
					if (cubismParameter2 is null)
					{
						throw new NullReferenceException();
					}
					float[] motionSyncNeutralValues = _motionSyncNeutralValues;
					if ((uint)num >= (uint)motionSyncNeutralValues.Length)
					{
						throw new IndexOutOfRangeException();
					}
					float[] motionSyncBaseValues = _motionSyncBaseValues;
					if ((uint)num >= (uint)motionSyncBaseValues.Length)
					{
						break;
					}
					float value = cubismParameter2.Value;
					float num3 = motionSyncNeutralValues[(nint)num];
					float num4 = motionSyncBaseValues[(nint)num];
					if (cubismParameter2.Id == "ParamMouthForm")
					{
						float num5 = NormalizeSigned(cubismParameter2, value);
						float num6 = NormalizeSigned(cubismParameter2, num3);
						_hasMotionSyncMouthFormDelta = true;
						_motionSyncMouthFormDelta = num5 - num6;
					}
					float minimumValue = cubismParameter2.MinimumValue;
					float maximumValue = cubismParameter2.MaximumValue;
					cubismParameter2.Value = ((value - num3 + num4 < minimumValue) ? minimumValue : ((!(value - num3 + num4 > maximumValue)) ? (value - num3 + num4) : maximumValue));
				}
				motionSyncTargetParameters = _motionSyncTargetParameters;
				num++;
			}
			throw new IndexOutOfRangeException();
		}

		public void OnPreUpdate()
		{
			if (IsLipSyncEnabled && CurrentLipMode == LipMode.MotionSyncVoice && ShouldUseManagedMotionSyncProcessing())
			{
				_motionSyncController.IsMotionSyncEnabled = false;
			}
		}

		public void OnUpdate()
		{
			if (CurrentLipMode == LipMode.MotionSyncVoice && IsLipSyncEnabled && ExistsMotionSyncController)
			{
				_motionSyncCriAudioInput.OnUpdate();
			}
		}

		public void OnManagedLateUpdate()
		{
			LipMode lipMode = CurrentLipMode;
			_hasMotionSyncMouthFormDelta = false;
			if (lipMode == LipMode.MotionSyncVoice && IsLipSyncEnabled && ShouldUseManagedMotionSyncProcessing())
			{
				ApplyMotionSyncOnCapturedBase();
			}
		}

		public void OnLateUpdate()
		{
			LipMode lipMode = CurrentLipMode;
			if (lipMode > LipMode.Manual)
			{
				if (lipMode != LipMode.Pseudo)
				{
					float num;
					switch (lipMode)
					{
					default:
						return;
					case LipMode.HoldOpenTimedPseudo:
					{
						float systemDeltaTime2 = AppTimeManager.GetSystemDeltaTime();
						float speed2 = _pseudoLipSyncParams.Speed;
						if (!(_timedPseudoLipSyncTimer >= 0f))
						{
							if (_timedPseudoLipSyncStopTimer >= 0f)
							{
								UpdateHoldOpenPseudoLipSync(isStop: true);
								float timedPseudoLipSyncStopTimer2 = _timedPseudoLipSyncStopTimer;
								_timedPseudoLipSyncStopTimer = timedPseudoLipSyncStopTimer2 - systemDeltaTime2 * speed2;
								if (timedPseudoLipSyncStopTimer2 - systemDeltaTime2 * speed2 <= 0f)
								{
									SetMotionSyncEnabledIfPossible(flag: true);
									CurrentLipMode = (ExistsMotionSyncController ? LipMode.MotionSyncVoice : LipMode.CriSyncVoice);
									RefreshMouthControllerEnabledState();
								}
							}
							return;
						}
						UpdateHoldOpenPseudoLipSync();
						num = systemDeltaTime2 * speed2;
						break;
					}
					case LipMode.TimedPseudo:
					{
						float systemDeltaTime = AppTimeManager.GetSystemDeltaTime();
						float speed = _pseudoLipSyncParams.Speed;
						if (!(_timedPseudoLipSyncTimer >= 0f))
						{
							if (_timedPseudoLipSyncStopTimer >= 0f)
							{
								UpdatePseudoLipSync(isStop: true);
								SetMotionSyncEnabledIfPossible(flag: true);
								float timedPseudoLipSyncStopTimer = _timedPseudoLipSyncStopTimer;
								_timedPseudoLipSyncStopTimer = timedPseudoLipSyncStopTimer - systemDeltaTime * speed;
								if (timedPseudoLipSyncStopTimer - systemDeltaTime * speed <= 0f)
								{
									CurrentLipMode = (ExistsMotionSyncController ? LipMode.MotionSyncVoice : LipMode.CriSyncVoice);
									RefreshMouthControllerEnabledState();
								}
							}
							return;
						}
						UpdatePseudoLipSync();
						num = systemDeltaTime * speed;
						break;
					}
					}
					float timedPseudoLipSyncTimer = _timedPseudoLipSyncTimer;
					_timedPseudoLipSyncTimer = timedPseudoLipSyncTimer - num;
					if (timedPseudoLipSyncTimer - num <= 0f)
					{
						_timedPseudoLipSyncStopTimer = 0.3f;
					}
				}
				else
				{
					UpdatePseudoLipSync();
				}
			}
			else
			{
				switch (lipMode)
				{
				case LipMode.Manual:
				{
					CubismMouthController targetRef = _targetRef;
					float manualLevel = _manualLevel;
					float lipSyncScaleRate = _lipSyncScaleRate;
					targetRef.MouthOpening = ((manualLevel * lipSyncScaleRate < 0f) ? 0f : ((!(manualLevel * lipSyncScaleRate > 1f)) ? (manualLevel * lipSyncScaleRate) : 1f));
					break;
				}
				case LipMode.CriSyncVoice:
					UpdateLipSync();
					break;
				}
			}
		}

		private void UpdateLipSync()
		{
			if (IsLipSyncEnabled)
			{
				CriLipsAtomAnalyzer criLipsAtomAnalyzer = _criLipsAtomAnalyzer;
				if (criLipsAtomAnalyzer != null)
				{
					if (!criLipsAtomAnalyzer.isAvailable)
					{
						ResetLip();
						return;
					}
					_criLipsAtomAnalyzer.GetOpenInfo(out var openInfo);
					AdvLipSyncPolicy presentationPolicy = _presentationPolicy;
					_currentLevel = ((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
					{
						openY = 1f
					})).openY;
					float num;
					if (presentationPolicy.Mode == LipSyncPresentationMode.AdvCalm)
					{
						num = presentationPolicy.Process(deltaTime: AppTimeManager.GetSystemDeltaTime(), sourceType: LipSyncPolicySourceType.CriFallback, input: new AdvLipSyncRawInput
						{
							OpenY = ((((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
							{
								openY = 1f
							})).openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
							{
								openY = 1f
							}))).openY
						}).OpenY;
					}
					else
					{
						float num2 = NativeImports.powf(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY + 1f, 6f);
						float beforeLevel = _beforeLevel;
						num = ((((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f) > 0f) ? ((((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f) < 0.125f) ? 0.125f : ((((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f) > 1f) ? 1f : ((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f))) : ((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f)) * ((!(beforeLevel - ((((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f) > 0f) ? ((((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f) < 0.125f) ? 0.125f : ((((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f) > 1f) ? 1f : ((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f))) : ((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f)) > 0.1f) && !(Math.Abs(beforeLevel - ((((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f) > 0f) ? ((((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f) < 0.125f) ? 0.125f : ((((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f) > 1f) ? 1f : ((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f))) : ((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f))) < 0.1f)) ? 0.7f : 0.5f) + beforeLevel * ((!(beforeLevel - ((((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f) > 0f) ? ((((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f) < 0.125f) ? 0.125f : ((((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f) > 1f) ? 1f : ((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f))) : ((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f)) > 0.1f) && !(Math.Abs(beforeLevel - ((((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f) > 0f) ? ((((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f) < 0.125f) ? 0.125f : ((((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f) > 1f) ? 1f : ((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f))) : ((!(((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2 < 0.1f)) ? (((openInfo.openY < 0f) ? default(CriLipsMouth.OpenInfo) : ((!(openInfo.openY > 1f)) ? openInfo : new CriLipsMouth.OpenInfo
						{
							openY = 1f
						})).openY * num2) : 0f))) < 0.1f)) ? 0.3f : 0.5f);
					}
					float num3 = num * _lipSyncScaleRate;
					float mouthOpening = ((num3 < 0f) ? 0f : ((!(num3 > 1f)) ? num3 : 1f));
					_beforeLevel = num;
					CubismMouthController targetRef = _targetRef;
					_mouthOpening = mouthOpening;
					targetRef.MouthOpening = mouthOpening;
					return;
				}
				SetLipSyncEnabled(flag: false);
				SetLipsAtomAnalyzer(null);
			}
			ResetLip();
		}

		public void ApplyMotionSyncPostProcess(CubismParameter mouthOpenYParameter, CubismParameter mouthFormParameter)
		{
			if (_presentationPolicy.Mode != LipSyncPresentationMode.AdvCalm || CurrentLipMode != LipMode.MotionSyncVoice || !IsLipSyncEnabled || mouthOpenYParameter == null)
			{
				return;
			}
			float num = Normalize01(mouthOpenYParameter);
			bool flag = mouthFormParameter != null;
			float num2;
			bool flag2;
			float num3;
			float num4;
			float defaultMouthForm;
			float num5;
			float num6;
			bool hasMouthFormDelta;
			if (flag)
			{
				num2 = NormalizeSigned(mouthFormParameter);
				flag2 = TryGetCapturedBaseValue(mouthFormParameter, out var baseValue);
				num3 = (flag2 ? NormalizeSigned(mouthFormParameter, baseValue) : 0f);
				bool hasMotionSyncMouthFormDelta = _hasMotionSyncMouthFormDelta;
				num4 = (hasMotionSyncMouthFormDelta ? _motionSyncMouthFormDelta : 0f);
				defaultMouthForm = NormalizeSigned(mouthFormParameter, mouthFormParameter.DefaultValue);
				num5 = EstimateMotionSyncSupplementalOpen(mouthOpenYParameter, mouthFormParameter);
				if (hasMotionSyncMouthFormDelta)
				{
					num6 = Math.Abs(num4);
					hasMouthFormDelta = true;
				}
				else if (!flag2)
				{
					flag2 = false;
					hasMouthFormDelta = false;
					num6 = 0f;
				}
				else
				{
					num6 = Math.Abs(num2 - num3);
					hasMouthFormDelta = false;
					flag2 = true;
				}
			}
			else
			{
				num5 = EstimateMotionSyncSupplementalOpen(mouthOpenYParameter, mouthFormParameter);
				num2 = 0f;
				num3 = 0f;
				num4 = 0f;
				defaultMouthForm = 0f;
				flag2 = false;
				hasMouthFormDelta = false;
				num6 = 0f;
			}
			float systemDeltaTime = AppTimeManager.GetSystemDeltaTime();
			bool isSpeaking;
			if (!(num >= 0.03f))
			{
				float motionSyncSpeechHintTimer = _motionSyncSpeechHintTimer;
				_motionSyncSpeechHintTimer = ((!(motionSyncSpeechHintTimer - systemDeltaTime < 0f)) ? (motionSyncSpeechHintTimer - systemDeltaTime) : 0f);
				isSpeaking = (num6 >= 0.16f || num5 >= 0.12f) && ((!(motionSyncSpeechHintTimer - systemDeltaTime < 0f)) ? (motionSyncSpeechHintTimer - systemDeltaTime) : 0f) > 0f;
			}
			else
			{
				_motionSyncSpeechHintTimer = 0.08f;
				isSpeaking = true;
			}
			AdvLipSyncPolicy presentationPolicy = _presentationPolicy;
			if (presentationPolicy == null)
			{
				throw new NullReferenceException();
			}
			bool canBlendMouthFormBaseToDefault = _canBlendMouthFormBaseToDefault;
			AdvLipSyncFinalOutput advLipSyncFinalOutput = presentationPolicy.Process(LipSyncPolicySourceType.MotionSync, new AdvLipSyncRawInput
			{
				OpenY = ((num < 0f) ? 0f : ((!(num > 1f)) ? num : 1f)),
				MouthForm = num2,
				BaseMouthForm = num3,
				HasMouthForm = flag,
				HasBaseMouthForm = flag2,
				IsSpeaking = isSpeaking,
				MouthFormDelta = num4,
				HasMouthFormDelta = hasMouthFormDelta,
				DefaultMouthForm = defaultMouthForm,
				HasDefaultMouthForm = flag,
				CanBlendMouthFormBaseToDefault = canBlendMouthFormBaseToDefault
			}, systemDeltaTime);
			mouthOpenYParameter.Value = Denormalize01(mouthOpenYParameter, advLipSyncFinalOutput.OpenY);
			if (flag)
			{
				mouthFormParameter.Value = DenormalizeSigned(mouthFormParameter, advLipSyncFinalOutput.MouthForm);
			}
		}

		private static float Normalize01(CubismParameter parameter)
		{
			if (parameter == null)
			{
				return 0f;
			}
			float minimumValue = parameter.MinimumValue;
			float maximumValue = parameter.MaximumValue;
			float num = ((!(Math.Abs(minimumValue) > Math.Abs(maximumValue))) ? Math.Abs(maximumValue) : Math.Abs(minimumValue)) * 1E-06f;
			float epsilon = Mathf.Epsilon;
			if (Math.Abs(maximumValue - minimumValue) < ((!(num > epsilon * 8f)) ? (epsilon * 8f) : num))
			{
				return 0f;
			}
			float minimumValue2 = parameter.MinimumValue;
			float maximumValue2 = parameter.MaximumValue;
			if (minimumValue2 == maximumValue2)
			{
				return 0f;
			}
			float value = parameter.Value;
			return ((value - minimumValue2) / (maximumValue2 - minimumValue2) < 0f) ? 0f : ((!((value - minimumValue2) / (maximumValue2 - minimumValue2) > 1f)) ? ((value - minimumValue2) / (maximumValue2 - minimumValue2)) : 1f);
		}

		private static float Normalize01(CubismParameter parameter, float value)
		{
			if (parameter == null)
			{
				return 0f;
			}
			float minimumValue = parameter.MinimumValue;
			float maximumValue = parameter.MaximumValue;
			float num = ((!(Math.Abs(minimumValue) > Math.Abs(maximumValue))) ? Math.Abs(maximumValue) : Math.Abs(minimumValue)) * 1E-06f;
			float epsilon = Mathf.Epsilon;
			if (Math.Abs(maximumValue - minimumValue) < ((!(num > epsilon * 8f)) ? (epsilon * 8f) : num))
			{
				return 0f;
			}
			float minimumValue2 = parameter.MinimumValue;
			float maximumValue2 = parameter.MaximumValue;
			if (minimumValue2 == maximumValue2)
			{
				return 0f;
			}
			return ((value - minimumValue2) / (maximumValue2 - minimumValue2) < 0f) ? 0f : ((!((value - minimumValue2) / (maximumValue2 - minimumValue2) > 1f)) ? ((value - minimumValue2) / (maximumValue2 - minimumValue2)) : 1f);
		}

		private static float Denormalize01(CubismParameter parameter, float value)
		{
			float minimumValue = parameter.MinimumValue;
			float maximumValue = parameter.MaximumValue;
			return minimumValue + ((((value < 0f) ? 0f : ((!(value > 1f)) ? value : 1f)) < 0f) ? 0f : ((value < 0f) ? 0f : ((!(value > 1f)) ? value : 1f))) * (maximumValue - minimumValue);
		}

		private static float NormalizeSigned(CubismParameter parameter)
		{
			if (parameter == null)
			{
				return 0f;
			}
			float minimumValue = parameter.MinimumValue;
			float maximumValue = parameter.MaximumValue;
			float value = parameter.Value;
			float epsilon = Mathf.Epsilon;
			float num = ((value >= 0f) ? Math.Abs(maximumValue) : Math.Abs(minimumValue));
			if (num <= epsilon)
			{
				return 0f;
			}
			return (value / num < -1f) ? (-1f) : ((!(value / num > 1f)) ? (value / num) : 1f);
		}

		private static float DenormalizeSigned(CubismParameter parameter, float value)
		{
			float value2 = ((((value < -1f) ? (-1f) : ((!(value > 1f)) ? value : 1f)) >= 0f) ? parameter.MaximumValue : parameter.MinimumValue);
			return ((value < -1f) ? (-1f) : ((!(value > 1f)) ? value : 1f)) * Math.Abs(value2);
		}

		private bool TryGetCapturedBaseValue(CubismParameter parameter, out float baseValue)
		{
			baseValue = 0f;
			if (!(parameter == null))
			{
				CubismParameter[] motionSyncTargetParameters = _motionSyncTargetParameters;
				if (motionSyncTargetParameters == null)
				{
					return false;
				}
				if (_motionSyncBaseValues == null)
				{
					return false;
				}
				long num = 0L;
				while (true)
				{
					if (num >= motionSyncTargetParameters.Length)
					{
						return false;
					}
					if (!(motionSyncTargetParameters[(nint)num] != parameter))
					{
						break;
					}
					motionSyncTargetParameters = _motionSyncTargetParameters;
					num++;
				}
				baseValue = _motionSyncBaseValues[(nint)num];
				return true;
			}
			return false;
		}

		private bool CanBlendMouthFormBaseToDefaultForModel()
		{
			if (!TryInitMotionSyncTargetParameters())
			{
				return false;
			}
			CubismMotionSyncData motionSyncData = _motionSyncController?.MotionSyncData;
			CubismMotionSyncData.SerializableSetting[] settings = motionSyncData?.Settings;
			if (settings == null || _motionSyncSettingIndex < 0 || _motionSyncSettingIndex >= settings.Length)
			{
				return false;
			}
			CubismMotionSyncData.SerializableSetting setting = settings[_motionSyncSettingIndex];
			CubismMotionSyncData.SerializableMapping[] mappings = setting.Mappings;
			if (mappings == null)
			{
				return false;
			}
			float silenceMouthForm = 0f;
			bool hasSilenceMouthForm = false;
			for (int i = 0; i < mappings.Length; i++)
			{
				CubismMotionSyncData.SerializableMapping mapping = mappings[i];
				if (string.Equals(mapping.AudioParameterId, "Silence"))
				{
					hasSilenceMouthForm = IsEnabledAudioParameter(setting, i, mapping.AudioParameterId) && TryGetMappedMouthForm(mapping, out silenceMouthForm);
					break;
				}
			}
			if (!hasSilenceMouthForm)
			{
				return false;
			}
			for (int i = 0; i < mappings.Length; i++)
			{
				CubismMotionSyncData.SerializableMapping mapping = mappings[i];
				if (IsAnalyzedVowelVisemeId(mapping.AudioParameterId) && IsEnabledAudioParameter(setting, i, mapping.AudioParameterId) && TryGetMappedMouthForm(mapping, out float vowelMouthForm) && !Mathf.Approximately(silenceMouthForm, vowelMouthForm))
				{
					return true;
				}
			}
			return false;
		}

		private static bool IsAnalyzedVowelVisemeId(string audioParameterId)
		{
			if (!string.Equals(audioParameterId, "A"))
			{
				if (string.Equals(audioParameterId, "I"))
				{
					return true;
				}
				if (string.Equals(audioParameterId, "U"))
				{
					return true;
				}
				if (string.Equals(audioParameterId, "E"))
				{
					return true;
				}
				return string.Equals(audioParameterId, "O");
			}
			return true;
		}

		private static bool IsEnabledAudioParameter(CubismMotionSyncData.SerializableSetting setting, int mappingIndex, string audioParameterId)
		{
			if ((uint)mappingIndex >> 31 << 31 != 0)
			{
				return false;
			}
			if (setting.AudioParameters == null)
			{
				return false;
			}
			if (setting.AudioParameters.Length > mappingIndex)
			{
				string id = setting.AudioParameters[mappingIndex].Id;
				float scale = setting.AudioParameters[mappingIndex].Scale;
				bool enabled = setting.AudioParameters[mappingIndex].Enabled;
				if (!string.Equals(id, audioParameterId))
				{
					return false;
				}
				if (!enabled)
				{
					return false;
				}
				return !Mathf.Approximately(scale, 0f);
			}
			return false;
		}

		private static bool TryGetMappedMouthForm(CubismMotionSyncData.SerializableMapping mapping, out float mouthForm)
		{
			mouthForm = 0f;
			if (mapping.Targets == null)
			{
				return false;
			}
			for (int i = 0; i < mapping.Targets.Length; i++)
			{
				CubismMotionSyncData.SerializableTarget target = mapping.Targets[i];
				if (target.Parameter == null || target.Parameter.Id != "ParamMouthForm")
				{
					continue;
				}
				mouthForm = NormalizeSigned(target.Parameter, target.Value);
				return true;
			}
			return false;
		}

		private bool TryResolveMotionSyncNeutralValuesFromSilenceMapping()
		{
			if (TryInitMotionSyncTargetParameters())
			{
				CubismMotionSyncController motionSyncController = _motionSyncController;
				if (motionSyncController is not null)
				{
					CubismMotionSyncData motionSyncData = motionSyncController.MotionSyncData;
					if (motionSyncData != null)
					{
						CubismMotionSyncData.SerializableSetting[] settings = motionSyncData.Settings;
						if (settings != null)
						{
							int motionSyncSettingIndex = _motionSyncSettingIndex;
							if ((uint)motionSyncSettingIndex >> 31 << 31 == 0 && motionSyncSettingIndex < settings.Length)
							{
								CubismMotionSyncData.SerializableMapping[] mappings = settings[motionSyncSettingIndex].Mappings;
								if (mappings != null)
								{
									float[] motionSyncNeutralValues = _motionSyncNeutralValues;
									int num = motionSyncNeutralValues.Length;
									if (num >= 1)
									{
										ulong num2 = (uint)num;
										long num3 = (uint)(num & ~((int)((uint)num >> 31 << 31) >> 31));
										long num4 = 0L;
										long num5 = (long)num2;
										while (true)
										{
											if (num5 == 0L)
											{
												throw new IndexOutOfRangeException();
											}
											motionSyncNeutralValues[(nint)num4] = 0f;
											if (num3 + -1L == 0L)
											{
												break;
											}
											num5 += -1L;
											num4++;
											num3 += -1L;
										}
									}
									int num6 = mappings.Length;
									if (num6 >= 1)
									{
										long num7 = 0L;
										uint num8 = (uint)num6;
										int num9 = 0;
										CubismMotionSyncData.SerializableTarget[] targets;
										while (true)
										{
											if ((uint)num7 >= num8)
											{
												throw new IndexOutOfRangeException();
											}
											string audioParameterId = mappings[num9].AudioParameterId;
											targets = mappings[num9].Targets;
											if (string.Equals(audioParameterId, "Silence"))
											{
												break;
											}
											int num10 = mappings.Length;
											if (num7 + 1L < num10)
											{
												num7++;
												num8 = (uint)num10;
												num9++;
												continue;
											}
											return false;
										}
										if (targets != null && targets.Length >= 1)
										{
											long num11 = 0L;
											int num12 = 0;
											while (true)
											{
												CubismParameter parameter = targets[(nint)num11].Parameter;
												float value = targets[(nint)num11].Value;
												if (!(parameter == null))
												{
													CubismParameter[] motionSyncTargetParameters = _motionSyncTargetParameters;
													long num13 = 0L;
													while (num13 < motionSyncTargetParameters.Length)
													{
														if (motionSyncTargetParameters[(nint)num13] != parameter)
														{
															motionSyncTargetParameters = _motionSyncTargetParameters;
															num13++;
															continue;
														}
														_motionSyncNeutralValues[(nint)num13] = value;
														num12++;
														break;
													}
												}
												if (num11 + 1L >= targets.Length)
												{
													break;
												}
												num11++;
											}
											return num12 > 0;
										}
									}
								}
							}
						}
					}
				}
			}
			return false;
		}

		private float EstimateMotionSyncSupplementalOpen(CubismParameter mouthOpenYParameter, CubismParameter mouthFormParameter)
		{
			CubismParameter[] motionSyncTargetParameters = _motionSyncTargetParameters;
			if (motionSyncTargetParameters == null)
			{
				return 0f;
			}
			if (_motionSyncBaseValues == null)
			{
				return 0f;
			}
			if (_motionSyncIsMouthParameter == null)
			{
				return 0f;
			}
			long num = 0L;
			int num2 = 0;
			float num3 = 0f;
			while (true)
			{
				if (num >= motionSyncTargetParameters.Length)
				{
					return num3;
				}
				CubismParameter cubismParameter = motionSyncTargetParameters[(nint)num];
				if (!(cubismParameter == null) && !(cubismParameter == mouthOpenYParameter))
				{
					bool[] motionSyncIsMouthParameter = _motionSyncIsMouthParameter;
					if ((uint)num >= (uint)motionSyncIsMouthParameter.Length)
					{
						break;
					}
					if (motionSyncIsMouthParameter[num2])
					{
						float num4 = Math.Abs(Normalize01(cubismParameter) - Normalize01(cubismParameter, _motionSyncBaseValues[(nint)num]));
						float num5 = num4 * 0.35f;
						bool flag = cubismParameter == mouthFormParameter;
						num3 = ((num3 > ((!flag) ? num4 : num5)) ? num3 : ((!flag) ? num4 : num5));
					}
				}
				motionSyncTargetParameters = _motionSyncTargetParameters;
				num++;
				num2++;
			}
			throw new IndexOutOfRangeException();
		}

		private static float NormalizeSigned(CubismParameter parameter, float value)
		{
			if (parameter == null)
			{
				return 0f;
			}
			float minimumValue = parameter.MinimumValue;
			float maximumValue = parameter.MaximumValue;
			float epsilon = Mathf.Epsilon;
			float num = ((value >= 0f) ? Math.Abs(maximumValue) : Math.Abs(minimumValue));
			if (num <= epsilon)
			{
				return 0f;
			}
			return (value / num < -1f) ? (-1f) : ((!(value / num > 1f)) ? (value / num) : 1f);
		}

		private void UpdatePseudoLipSync(bool isStop = false)
		{
			if (IsLipSyncEnabled)
			{
				PseudoLipSyncParams pseudoLipSyncParams = _pseudoLipSyncParams;
				if (isStop)
				{
					pseudoLipSyncParams.IsOpen = false;
				}
				else
				{
					float timer = pseudoLipSyncParams.Timer;
					float systemDeltaTime = AppTimeManager.GetSystemDeltaTime();
					PseudoLipSyncParams pseudoLipSyncParams2 = _pseudoLipSyncParams;
					pseudoLipSyncParams.Timer = timer - systemDeltaTime * pseudoLipSyncParams2.Speed;
					if (pseudoLipSyncParams2.Timer <= 0f)
					{
						if (pseudoLipSyncParams2.IsOpen)
						{
							float value = UnityEngine.Random.value;
							pseudoLipSyncParams2 = _pseudoLipSyncParams;
							if (value > 0.75f)
							{
								pseudoLipSyncParams2.IsOpen = false;
								pseudoLipSyncParams2.Timer = UnityEngine.Random.Range(0.05f, 0.15f);
								goto IL_01c2;
							}
						}
						pseudoLipSyncParams2.IsOpen = true;
						pseudoLipSyncParams2.Timer = UnityEngine.Random.Range(0.05f, 0.15f);
						_pseudoLipSyncParams.OpenScale = UnityEngine.Random.Range(0.6f, 1f);
					}
				}
			}
			else
			{
				ResetLip();
				return;
			}
			IL_01c2:
			PseudoLipSyncParams pseudoLipSyncParams3 = _pseudoLipSyncParams;
			float num = ((!pseudoLipSyncParams3.IsOpen) ? 0f : pseudoLipSyncParams3.OpenScale);
			CubismMouthController targetRef = _targetRef;
			_currentLevel = num;
			float mouthOpening = targetRef.MouthOpening;
			float speed = pseudoLipSyncParams3.Speed;
			float num2 = Mathf.SmoothDamp(_beforeLevel, deltaTime: Time.deltaTime, target: num, currentVelocity: ref pseudoLipSyncParams3.DampVelocity, smoothTime: ((num > mouthOpening) ? 0.025f : 0.04f) / speed, maxSpeed: float.PositiveInfinity);
			float pseudoLipSyncMultiplier = _pseudoLipSyncMultiplier;
			_beforeLevel = num2;
			float mouthOpening2 = ApplyPseudoLipSyncPolicy(LipSyncPolicySourceType.TimedPseudo, num2 * pseudoLipSyncMultiplier);
			CubismMouthController targetRef2 = _targetRef;
			_mouthOpening = mouthOpening2;
			targetRef2.MouthOpening = mouthOpening2;
		}

		private void UpdateHoldOpenPseudoLipSync(bool isStop = false)
		{
			if (IsLipSyncEnabled)
			{
				float target;
				if (isStop)
				{
					target = 0f;
				}
				else
				{
					float manualLevel = _manualLevel;
					target = ((manualLevel < 0f) ? 0f : ((!(manualLevel > 1f)) ? manualLevel : 1f));
				}
				PseudoLipSyncParams pseudoLipSyncParams = _pseudoLipSyncParams;
				float openScale = pseudoLipSyncParams.OpenScale;
				float speed = pseudoLipSyncParams.Speed;
				float openScale2 = Mathf.SmoothDamp(deltaTime: Time.deltaTime, current: openScale, target: target, currentVelocity: ref pseudoLipSyncParams.DampVelocity, smoothTime: ((!isStop) ? 0.025f : 0.04f) / speed, maxSpeed: float.PositiveInfinity);
				PseudoLipSyncParams pseudoLipSyncParams2 = _pseudoLipSyncParams;
				pseudoLipSyncParams.OpenScale = openScale2;
				PseudoLipSyncParams pseudoLipSyncParams3;
				float num;
				if (isStop)
				{
					pseudoLipSyncParams2.IsOpen = true;
					pseudoLipSyncParams3 = pseudoLipSyncParams2;
					num = pseudoLipSyncParams2.OpenScale;
				}
				else
				{
					float timer = pseudoLipSyncParams2.Timer;
					float systemDeltaTime = AppTimeManager.GetSystemDeltaTime();
					pseudoLipSyncParams3 = _pseudoLipSyncParams;
					pseudoLipSyncParams2.Timer = timer - systemDeltaTime * pseudoLipSyncParams3.Speed;
					if (pseudoLipSyncParams3.Timer <= 0f)
					{
						pseudoLipSyncParams3.IsOpen = true;
						pseudoLipSyncParams3.Timer = UnityEngine.Random.Range(0.05f, 0.15f);
						pseudoLipSyncParams3 = _pseudoLipSyncParams;
					}
					num = ((!pseudoLipSyncParams3.IsOpen) ? 0f : pseudoLipSyncParams3.OpenScale);
				}
				CubismMouthController targetRef = _targetRef;
				_currentLevel = num;
				float mouthOpening = targetRef.MouthOpening;
				float speed2 = pseudoLipSyncParams3.Speed;
				float mouthOpening2 = ApplyPseudoLipSyncPolicy(LipSyncPolicySourceType.HoldOpenTimedPseudo, _beforeLevel = Mathf.SmoothDamp(_beforeLevel, deltaTime: Time.deltaTime, target: num, currentVelocity: ref pseudoLipSyncParams3.DampVelocity, smoothTime: ((num > mouthOpening) ? 0.025f : 0.04f) / speed2, maxSpeed: float.PositiveInfinity));
				CubismMouthController targetRef2 = _targetRef;
				_mouthOpening = mouthOpening2;
				targetRef2.MouthOpening = mouthOpening2;
			}
			else
			{
				ResetLip();
			}
		}

		private float ApplyPseudoLipSyncPolicy(LipSyncPolicySourceType sourceType, float rawOpening)
		{
			AdvLipSyncPolicy presentationPolicy = _presentationPolicy;
			float systemDeltaTime = AppTimeManager.GetSystemDeltaTime();
			if (presentationPolicy == null)
			{
				throw new NullReferenceException();
			}
			AdvLipSyncFinalOutput advLipSyncFinalOutput = presentationPolicy.Process(sourceType, new AdvLipSyncRawInput
			{
				OpenY = ((((rawOpening < 0f) ? 0f : ((!(rawOpening > 1f)) ? rawOpening : 1f)) < 0f) ? 0f : ((rawOpening < 0f) ? 0f : ((!(rawOpening > 1f)) ? rawOpening : 1f)))
			}, systemDeltaTime);
			float lipSyncScaleRate = _lipSyncScaleRate;
			return (advLipSyncFinalOutput.OpenY * lipSyncScaleRate < 0f) ? 0f : ((!(advLipSyncFinalOutput.OpenY * lipSyncScaleRate > 1f)) ? (advLipSyncFinalOutput.OpenY * lipSyncScaleRate) : 1f);
		}

		private void RefreshMouthControllerEnabledState()
		{
			if (!(_targetRef == null))
			{
				bool flag = IsLipSyncEnabled;
				_targetRef.enabled = !flag || CurrentLipMode != LipMode.MotionSyncVoice || !ShouldUseManagedMotionSyncProcessing();
			}
		}

		private void ResetLip()
		{
			float manualLevel = (_targetRef.MouthOpening = _defaultMouthOpening);
			PseudoLipSyncParams pseudoLipSyncParams = _pseudoLipSyncParams;
			_manualLevel = manualLevel;
			_currentLevel = 0f;
			_beforeLevel = 0f;
			pseudoLipSyncParams.Reset();
		}

		public void Kill()
		{
			if (_motionSyncCriAudioInput != null)
			{
				_motionSyncCriAudioInput.Kill();
			}
			_targetRef = null;
		}
	}
}

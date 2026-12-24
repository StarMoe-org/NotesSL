using System;
using System.Diagnostics;
using System.Threading;
using Cpp2CS;
using Cysharp.Threading.Tasks;
using Fwk.Cam;
using Fwk.Generic;
using Fwk.Local;
using Fwk.Sound;
using Fwk.Video;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Fwk.Config
{
	public class GameConfig : SingletonBehaviour<GameConfig>
	{
		private ISoundVolumeManager _soundVolumeManager;

		private IVideoVolumeManager _videoVolumeManager;

		private bool _isSetupCompleted;

		private Action<DecorationMode> _onDecorationModeChanged;

		private Action<EffectMode> _onEffectModeChanged;

		private int _customResolutionBaseLength;

		[SerializeField]
		private GameConfigDefaultData _gameConfigDefaultData;

		[SerializeField]
		private GameDetailConfigDefaultData _gameDetailConfigDefaultData;

		public DecorationMode DecorationMode { get; private set; }

		public EffectMode EffectMode { get; private set; }

		private ILocalDataWriter LocalDataLoader { get; set; }

		protected ILocalConfig LocalConfig { get; private set; }

		private IGameDetailConfigDataModel GetCurrentDetailConfigDataModel()
		{
			GameDetailConfigDefaultData gameDetailConfigDefaultData = _gameDetailConfigDefaultData;
			return GetBaseQualityMode() switch
			{
				BaseQualityMode.Best => (IGameDetailConfigDataModel)gameDetailConfigDefaultData.GetGameDetailConfigDefaultData(BaseQualityMode.Best), 
				BaseQualityMode.Middle => gameDetailConfigDefaultData.GetGameDetailConfigDefaultData(BaseQualityMode.Middle), 
				BaseQualityMode.Low => gameDetailConfigDefaultData.GetGameDetailConfigDefaultData(BaseQualityMode.Low), 
				BaseQualityMode.Worst => gameDetailConfigDefaultData.GetGameDetailConfigDefaultData(BaseQualityMode.Worst), 
				_ => gameDetailConfigDefaultData.GetGameDetailConfigDefaultData(BaseQualityMode.High), 
			};
		}

		protected virtual BaseQualityMode JudgeQualityModeByDeviceSpec()
		{
			return new GameBaseQualityJudgement().JudgeQualityModeByDeviceSpec();
		}

		protected override void OnDestroySingleton()
		{
			_onEffectModeChanged = null;
			_onDecorationModeChanged = null;
		}

		protected override UniTask OnKillAsync(CancellationToken cancellationToken)
		{
			_onEffectModeChanged = null;
			_onDecorationModeChanged = null;
			LocalDataLoader = null;
			LocalConfig = null;
			_soundVolumeManager = null;
			_videoVolumeManager = null;
			_isSetupCompleted = false;
			return UniTask.CompletedTask;
		}

		public void Boot()
		{
			SingletonBehaviour<ScreenManager>.Instance.Boot();
			FrameRateMode frameRateMode = ((IGameConfigDataModel)_gameConfigDefaultData.DefaultData).FrameRateMode;
			SetFrameRateValue(((uint)frameRateMode >= 4u) ? 60 : ((int)frameRateMode * 30 + 30));
		}

		private static void LogConfigApplied(string phase, BaseQualityMode quality, FrameRateMode frameRate)
		{
			UnityEngine.Debug.Log("<color=green>[GameConfig]</color> " + phase + " applied: " + $"quality={quality} fps={frameRate}");
		}

		private bool IsFirstSetup()
		{
			return !LocalConfig.HasInitialSetupFinishedOfConfig();
		}

		public void Setup(ILocalDataWriter localDataLoader, ILocalConfig config, ISoundVolumeManager soundVolumeManager, IVideoVolumeManager videoVolumeManager, CancellationToken token)
		{
			if (!_isSetupCompleted)
			{
				LocalDataLoader = localDataLoader;
				LocalConfig = config;
				_soundVolumeManager = soundVolumeManager;
				_videoVolumeManager = videoVolumeManager;
				SingletonBehaviour<ScreenManager>.Instance.Setup(token);
				if (IsFirstSetup())
				{
					OnFirstSetup();
					LocalDataLoader.Save();
				}
				else
				{
					BaseQualityMode baseQualityMode = JudgeQualityModeByDeviceSpec();
				}
				UpdateConfig();
				_isSetupCompleted = true;
				LogCurrentSettings();
			}
		}

		private void LogCurrentSettings()
		{
			UnityEngine.Debug.Log("<color=green>[GameConfig]</color> current settings: " + $"quality={LocalConfig.GetBaseQualityMode()} " + $"fps={LocalConfig.GetFrameRateMode()}");
		}

		protected virtual void OnFirstSetup()
		{
			GameConfigDefaultData gameConfigDefaultData = _gameConfigDefaultData;
			LocalConfig.ApplyAllGameConfigData(gameConfigDefaultData.DefaultData);
			BaseQualityMode baseQualityMode = JudgeQualityModeByDeviceSpec();
			LocalConfig.SetBaseQualityMode(baseQualityMode);
			LocalConfig.SetLanguageMode(GetLanguageModeBySystemLanguage());
			LocalConfig.SetInitialSetupFinishedOfConfig();
			LocalConfig.SetFrameRateMode(FrameRateMode.FPS30);
			LogConfigApplied("OnFirstSetup", baseQualityMode, FrameRateMode.FPS30);
		}

		private void UpdateConfig(bool adjustFps = true)
		{
			OnUpdateConfig();
			OnUpdateDetailConfig();
			if (adjustFps && ShouldSwitchToLowFrameRate())
			{
				SetFrameRateValue(30);
			}
		}

		protected virtual void OnUpdateConfig()
		{
			SetBaseQualityModeInternal(LocalConfig.GetBaseQualityMode());
			SetFrameRateMode(LocalConfig.GetFrameRateMode());
			SetAllSoundVolume(LocalConfig.MasterSoundVolume);
			ChangeBgmSoundVolume(LocalConfig.BgmSoundVolume);
			ChangeSeSoundVolume(LocalConfig.SeSoundVolume);
			ChangeVoiceSoundVolume(LocalConfig.VoiceSoundVolume);
			SetMovieSoundVolume(LocalConfig.MovieSoundVolume);
		}

		protected virtual void OnUpdateDetailConfig()
		{
			IGameDetailConfigDataModel currentDetailConfigDataModel = GetCurrentDetailConfigDataModel();
			SetResolutionWithBaseLength(currentDetailConfigDataModel.ResolutionBaseLengthMax);
			CameraAntialiasingMode cameraAntialiasingMode = currentDetailConfigDataModel.CameraAntialiasingMode;
			SetCameraAntialiasingMode(cameraAntialiasingMode);
			DecorationMode decorationMode = currentDetailConfigDataModel.DecorationMode;
			Action<DecorationMode> onDecorationModeChanged = _onDecorationModeChanged;
			DecorationMode = decorationMode;
			onDecorationModeChanged?.Invoke(decorationMode);
			EffectMode effectMode = currentDetailConfigDataModel.EffectMode;
			Action<EffectMode> onEffectModeChanged = _onEffectModeChanged;
			EffectMode = effectMode;
			onEffectModeChanged?.Invoke(effectMode);
		}

		public void OnUpdate()
		{
		}

		public void OnLateUpdate()
		{
			if (_isSetupCompleted && SingletonBehaviour<ScreenManager>.Instance.IsResolutionChanged())
			{
				SetResolutionWithBaseLength(GetCurrentDetailConfigDataModel().ResolutionBaseLengthMax);
			}
		}

		private void SetBaseQualityModeInternal(BaseQualityMode mode)
		{
			if (LocalConfig != null)
			{
				QualitySettings.SetQualityLevel((int)mode);
				LocalConfig.SetBaseQualityMode(mode);
			}
		}

		public BaseQualityMode GetBaseQualityMode()
		{
			return LocalConfig?.GetBaseQualityMode() ?? BaseQualityMode.Best;
		}

		public void RegisterDecorationModeChanged(Action<DecorationMode> action)
		{
			Delegate obj = Delegate.Combine(_onDecorationModeChanged, action);
			if (obj is not null)
			{
				if (!(obj is Action<DecorationMode> onDecorationModeChanged))
				{
					throw new InvalidCastException();
				}
				_onDecorationModeChanged = onDecorationModeChanged;
				if (!(obj is Action<DecorationMode>))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_onDecorationModeChanged = null;
			}
		}

		public void UnregisterDecorationModeChanged(Action<DecorationMode> action)
		{
			Delegate obj = Delegate.Remove(_onDecorationModeChanged, action);
			if (obj is not null)
			{
				if (!(obj is Action<DecorationMode> onDecorationModeChanged))
				{
					throw new InvalidCastException();
				}
				_onDecorationModeChanged = onDecorationModeChanged;
				if (!(obj is Action<DecorationMode>))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_onDecorationModeChanged = null;
			}
		}

		public void RegisterEffectModeChanged(Action<EffectMode> action)
		{
			Delegate obj = Delegate.Combine(_onEffectModeChanged, action);
			if (obj is not null)
			{
				if (!(obj is Action<EffectMode> onEffectModeChanged))
				{
					throw new InvalidCastException();
				}
				_onEffectModeChanged = onEffectModeChanged;
				if (!(obj is Action<EffectMode>))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_onEffectModeChanged = null;
			}
		}

		public void UnregisterEffectModeChanged(Action<EffectMode> action)
		{
			Delegate obj = Delegate.Remove(_onEffectModeChanged, action);
			if (obj is not null)
			{
				if (!(obj is Action<EffectMode> onEffectModeChanged))
				{
					throw new InvalidCastException();
				}
				_onEffectModeChanged = onEffectModeChanged;
				if (!(obj is Action<EffectMode>))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_onEffectModeChanged = null;
			}
		}

		private void SetResolutionWithBaseLength(int resolution)
		{
			int customResolutionBaseLength = _customResolutionBaseLength;
			SingletonBehaviour<ScreenManager>.Instance.ApplyResolutionScaling((customResolutionBaseLength <= 0) ? resolution : customResolutionBaseLength);
		}

		private void SetCameraAntialiasingMode(CameraAntialiasingMode mode)
		{
			switch (mode)
			{
			case CameraAntialiasingMode.Off:
				SingletonBehaviour<CameraManager>.Instance.MainCamera.SetAntialiasingOff();
				break;
			case CameraAntialiasingMode.On:
				SingletonBehaviour<CameraManager>.Instance.MainCamera.SetAntialiasingFxAA();
				break;
			}
		}

		public LanguageMode GetLanguageMode()
		{
			return LocalConfig?.GetLanguageMode() ?? LanguageMode.Japanese;
		}

		public static LanguageMode GetLanguageModeBySystemLanguage()
		{
			SystemLanguage systemLanguage = Application.systemLanguage;
			if (systemLanguage > SystemLanguage.Korean)
			{
				int result;
				switch (systemLanguage)
				{
				case SystemLanguage.ChineseSimplified:
					return LanguageMode.SimplifiedChinese;
				default:
					result = 1;
					break;
				case SystemLanguage.ChineseTraditional:
					result = 2;
					break;
				}
				return (LanguageMode)result;
			}
			int result2;
			switch (systemLanguage)
			{
			case SystemLanguage.English:
				return LanguageMode.English;
			case SystemLanguage.Korean:
				result2 = 4;
				break;
			default:
				result2 = 1;
				break;
			}
			return (LanguageMode)result2;
		}

		public void SetFrameRateValue(int rate)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			// 网页里设了帧率，Unity 就改用定时器，画面一跳一跳；不设才跟着屏幕刷新走。
			rate = -1;
#endif
			Application.targetFrameRate = rate;
		}

		public void SetFrameRateMode(FrameRateMode mode)
		{
			ILocalConfig localConfig = LocalConfig;
			if (localConfig != null)
			{
				localConfig.SetFrameRateMode(mode);
				SetFrameRateValue(((uint)mode >= 4u) ? 60 : ((int)mode * 30 + 30));
			}
		}

		public FrameRateMode GetFrameRateMode()
		{
			return LocalConfig?.GetFrameRateMode() ?? FrameRateMode.FPS60;
		}

		public int GetFrameRateValue()
		{
			FrameRateMode frameRateMode = GetFrameRateMode();
			return ((uint)frameRateMode >= 4u) ? 60 : ((int)frameRateMode * 30 + 30);
		}

		public virtual bool ShouldSwitchToLowFrameRate()
		{
			return (uint)(GetBaseQualityMode() + -5) < 4294967293u;
		}

		public void SetAllSoundVolume(float volume)
		{
			ChangeSoundConfigVolume(SoundCategoryNames.All, volume);
			LocalConfig?.SetMasterSoundVolume(volume);
		}

		public void ChangeBgmSoundVolume(float volume)
		{
			ChangeSoundConfigVolume(SoundCategoryNames.Bgm, volume);
		}

		public void ChangeSeSoundVolume(float volume)
		{
			ChangeSoundConfigVolume(SoundCategoryNames.Se, volume);
		}

		public void ChangeVoiceSoundVolume(float volume)
		{
			ChangeSoundConfigVolume(SoundCategoryNames.Voice, volume);
		}

		public void SetMovieSoundVolume(float volume)
		{
			_videoVolumeManager?.ChangeVolume(volume);
			LocalConfig?.SetMovieSoundVolume(volume);
		}

		protected void ChangeSoundConfigVolume(string category, float volume)
		{
			_soundVolumeManager?.ChangeConfigVolume(category, volume);
		}
	}
}

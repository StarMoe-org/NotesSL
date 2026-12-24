using System;
using Fwk.Config;
using UnityEngine;

namespace Fwk.Local
{
	[Serializable]
	public class LocalDataBase : ILocalConfig, ILocalLanguageMode, ILocalBaseQualityMode, ILocalFrameRateMode, ILocalSoundVolume, ILocalVideoVolume
	{
		[SerializeField]
		private int _isInitialSetupFinishedOfConfig;

		[SerializeField]
		private int _languageMode;

		[SerializeField]
		private int _baseQualityMode;

		[SerializeField]
		private int _frameRateMode;

		[SerializeField]
		private float _masterSoundVolume = 1f;

		[SerializeField]
		private float _bgmSoundVolume = 1f;

		[SerializeField]
		private float _seSoundVolume = 1f;

		[SerializeField]
		private float _voiceSoundVolume = 1f;

		[SerializeField]
		private float _movieSoundVolume = 1f;

		[SerializeField]
		private float _bluetoothBgmSoundVolume = 1f;

		[SerializeField]
		private float _bluetoothSeSoundVolume = 1f;

		[SerializeField]
		private float _bluetoothVoiceSoundVolume = 1f;

		[NonSerialized]
		private Action<int> _onLanguageModeChanged;

		[NonSerialized]
		private Action<int> _onBaseQualityModeChanged;

		[NonSerialized]
		private Action<int> _onFrameRateModeChanged;

		[NonSerialized]
		private Action<float> _onMasterSoundVolumeChanged;

		[NonSerialized]
		private Action<float> _onBgmSoundVolumeChanged;

		[NonSerialized]
		private Action<float> _onSeSoundVolumeChanged;

		[NonSerialized]
		private Action<float> _onVoiceSoundVolumeChanged;

		[NonSerialized]
		private Action<float> _onMovieSoundVolumeChanged;

		[NonSerialized]
		private Action<float> _onBluetoothBgmSoundVolumeChanged;

		[NonSerialized]
		private Action<float> _onBluetoothSeSoundVolumeChanged;

		[NonSerialized]
		private Action<float> _onBluetoothVoiceSoundVolumeChanged;

		public int LanguageMode => _languageMode;

		public float MasterSoundVolume => _masterSoundVolume;

		public float BgmSoundVolume => _bgmSoundVolume;

		public float SeSoundVolume => _seSoundVolume;

		public float VoiceSoundVolume => _voiceSoundVolume;

		public float MovieSoundVolume => _movieSoundVolume;

		public float BluetoothBgmSoundVolume => _bluetoothBgmSoundVolume;

		public float BluetoothSeSoundVolume => _bluetoothSeSoundVolume;

		public float BluetoothVoiceSoundVolume => _bluetoothVoiceSoundVolume;

		public void SetLanguageMode(LanguageMode mode)
		{
			Action<int> onLanguageModeChanged = _onLanguageModeChanged;
			_languageMode = (int)mode;
			onLanguageModeChanged?.Invoke((int)mode);
		}

		public LanguageMode GetLanguageMode()
		{
			bool flag = Enum.IsDefined(typeof(LanguageMode), _languageMode);
			int num = _languageMode;
			if (!flag)
			{
				Debug.LogWarning($"Not found LanguageMode enum type. value={num}");
				Action<int> onLanguageModeChanged = _onLanguageModeChanged;
				_languageMode = 0;
				if (onLanguageModeChanged != null)
				{
					onLanguageModeChanged(0);
					num = _languageMode;
				}
				else
				{
					num = 0;
				}
			}
			return (LanguageMode)num;
		}

		public void ApplyAllGameConfigData(IGameConfigDataModel data)
		{
			FrameRateMode frameRateMode = data.FrameRateMode;
			Action<int> onFrameRateModeChanged = _onFrameRateModeChanged;
			_frameRateMode = (int)frameRateMode;
			onFrameRateModeChanged?.Invoke((int)frameRateMode);
			float masterSoundVolume = data.MasterSoundVolume;
			Action<float> onMasterSoundVolumeChanged = _onMasterSoundVolumeChanged;
			_masterSoundVolume = masterSoundVolume;
			onMasterSoundVolumeChanged?.Invoke(masterSoundVolume);
			float bgmSoundVolume = data.BgmSoundVolume;
			Action<float> onBgmSoundVolumeChanged = _onBgmSoundVolumeChanged;
			_bgmSoundVolume = bgmSoundVolume;
			onBgmSoundVolumeChanged?.Invoke(bgmSoundVolume);
			float seSoundVolume = data.SeSoundVolume;
			Action<float> onSeSoundVolumeChanged = _onSeSoundVolumeChanged;
			_seSoundVolume = seSoundVolume;
			onSeSoundVolumeChanged?.Invoke(seSoundVolume);
			float voiceSoundVolume = data.VoiceSoundVolume;
			Action<float> onVoiceSoundVolumeChanged = _onVoiceSoundVolumeChanged;
			_voiceSoundVolume = voiceSoundVolume;
			onVoiceSoundVolumeChanged?.Invoke(voiceSoundVolume);
			float movieSoundVolume = data.MovieSoundVolume;
			Action<float> onMovieSoundVolumeChanged = _onMovieSoundVolumeChanged;
			_movieSoundVolume = movieSoundVolume;
			onMovieSoundVolumeChanged?.Invoke(movieSoundVolume);
		}

		public void SetInitialSetupFinishedOfConfig()
		{
			_isInitialSetupFinishedOfConfig = 1;
		}

		public bool HasInitialSetupFinishedOfConfig()
		{
			return _isInitialSetupFinishedOfConfig > 0;
		}

		public void SetBaseQualityMode(BaseQualityMode mode)
		{
			Action<int> onBaseQualityModeChanged = _onBaseQualityModeChanged;
			_baseQualityMode = (int)mode;
			onBaseQualityModeChanged?.Invoke((int)mode);
		}

		public BaseQualityMode GetBaseQualityMode()
		{
			bool flag = Enum.IsDefined(typeof(BaseQualityMode), _baseQualityMode);
			int baseQualityMode = _baseQualityMode;
			if (!flag)
			{
				Debug.LogWarning($"Not found BaseQualityMode enum type. value={baseQualityMode}");
				Action<int> onBaseQualityModeChanged = _onBaseQualityModeChanged;
				_baseQualityMode = 4;
				if (onBaseQualityModeChanged == null)
				{
					return Fwk.Config.BaseQualityMode.Best;
				}
				onBaseQualityModeChanged(4);
				baseQualityMode = _baseQualityMode;
			}
			return (BaseQualityMode)baseQualityMode;
		}

		public void SetFrameRateMode(FrameRateMode mode)
		{
			Action<int> onFrameRateModeChanged = _onFrameRateModeChanged;
			_frameRateMode = (int)mode;
			onFrameRateModeChanged?.Invoke((int)mode);
		}

		public FrameRateMode GetFrameRateMode()
		{
			bool flag = Enum.IsDefined(typeof(FrameRateMode), _frameRateMode);
			int frameRateMode = _frameRateMode;
			if (!flag)
			{
				Debug.LogWarning($"Not found FrameRateMode enum type. value={frameRateMode}");
				Action<int> onFrameRateModeChanged = _onFrameRateModeChanged;
				_frameRateMode = 1;
				if (onFrameRateModeChanged == null)
				{
					return Fwk.Config.FrameRateMode.FPS60;
				}
				onFrameRateModeChanged(1);
				frameRateMode = _frameRateMode;
			}
			return (FrameRateMode)frameRateMode;
		}

		public void SetMasterSoundVolume(float val)
		{
			Action<float> onMasterSoundVolumeChanged = _onMasterSoundVolumeChanged;
			_masterSoundVolume = val;
			onMasterSoundVolumeChanged?.Invoke(val);
		}

		public void SetMovieSoundVolume(float val)
		{
			Action<float> onMovieSoundVolumeChanged = _onMovieSoundVolumeChanged;
			_movieSoundVolume = val;
			onMovieSoundVolumeChanged?.Invoke(val);
		}

		public void SetBluetoothBgmSoundVolume(float val)
		{
			Action<float> onBluetoothBgmSoundVolumeChanged = _onBluetoothBgmSoundVolumeChanged;
			_bluetoothBgmSoundVolume = val;
			onBluetoothBgmSoundVolumeChanged?.Invoke(val);
		}

		public void SetBluetoothSeSoundVolume(float val)
		{
			Action<float> onBluetoothSeSoundVolumeChanged = _onBluetoothSeSoundVolumeChanged;
			_bluetoothSeSoundVolume = val;
			onBluetoothSeSoundVolumeChanged?.Invoke(val);
		}

		public void SetBluetoothVoiceSoundVolume(float val)
		{
			Action<float> onBluetoothVoiceSoundVolumeChanged = _onBluetoothVoiceSoundVolumeChanged;
			_bluetoothVoiceSoundVolume = val;
			onBluetoothVoiceSoundVolumeChanged?.Invoke(val);
		}
	}
}

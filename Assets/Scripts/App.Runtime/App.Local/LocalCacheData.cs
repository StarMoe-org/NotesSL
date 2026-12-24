using System;
using System.Collections.Generic;
using System.Linq;
using App.Config;
using App.Live;
using App.LiveBase;
using App.Master;
using App.Options;
using App.Runtime;
using App.Sort;
using App.UI;
using App.UI.Common;
using App.Utility;
using FTLiveSimulator;
using Fwk.Display;
using Fwk.Local;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using ZLinq;

namespace App.Local
{
	[Serializable]
	public sealed class LocalCacheData : LocalDataBase, ILocalAppConfig, ILocalLiveSoundVolume
	{
		[SerializeField]
		private float _liveBgmSoundVolume = 1f;

		[SerializeField]
		private float _liveSeSoundVolume = 1f;

		[SerializeField]
		private float _liveVoiceSoundVolume = 1f;

		[SerializeField]
		private float _liveNotesSeSoundVolume = 1f;

		[SerializeField]
		private float _bluetoothLiveBgmSoundVolume = 1f;

		[SerializeField]
		private float _bluetoothLiveSeSoundVolume = 1f;

		[SerializeField]
		private float _bluetoothLiveVoiceSoundVolume = 1f;

		[SerializeField]
		private float _bluetoothLiveNotesSeSoundVolume = 1f;

		[SerializeField]
		private long _lastSelectedFormationId;

		[SerializeField]
		private bool _isAutoLive;

		[SerializeField]
		private NoteSimulateJudgement _autoJudgement = NoteSimulateJudgement.Perfect;

		[SerializeField]
		private bool _isAutoOverrideJudgementDiffTimeMs;

		[SerializeField]
		private int _autoOverrideJudgementDiffTimeMs;

		[SerializeField]
		private bool _isOverrideJustNoteSeGroupId;

		[SerializeField]
		private int _justNoteSeGroupId = 1;

		[SerializeField]
		private float _flickDistance;

		[SerializeField]
		private LiveJudgementTimingUnit[] _judgementTimingUnits = Array.Empty<LiveJudgementTimingUnit>();

		[SerializeField]
		private SerializeVector2[] _judgementAreaOffsets = Array.Empty<SerializeVector2>();

		[SerializeField]
		private LiveMode _playLiveMode;

		[SerializeField]
		private SoloLiveMode _playSoloLiveMode;

		[SerializeField]
		private bool _isShowComboNote;

		[SerializeField]
		private bool _detailInputLog;

		[SerializeField]
		private bool _useiOSPromotionInputOffset;

		[SerializeField]
		private double _iOSPromotionInputOffsetMs = 4.8;

		[SerializeField]
		private bool _isSoloGekisouLive;

		[SerializeField]
		private int _currentAssistLevel = 5;

		[SerializeField]
		private int _currentAssistPoint;

		[SerializeField]
		private bool _isShowEaseNote;

		[SerializeField]
		private bool _isFixAssistLevel;

		[SerializeField]
		private int _fixedAssistLevel = 5;

		[SerializeField]
		private float _liveBackgroundResolutionScale;

		[SerializeField]
		private int _live2DFPS;

		[SerializeField]
		private int _backgroundCameraFPS;

		[SerializeField]
		private int _comboCameraFPS;

		[SerializeField]
		private float _effectRenderingScale;

		[SerializeField]
		private float _comboCameraRenderingScale;

		[SerializeField]
		private bool _forceEnableJustJudgement;

		[SerializeField]
		private bool _isPlayMusicVideoInMonitor = true;

		[SerializeField]
		private List<long> _favoriteLiveMusicIdsOnGroup1 = new List<long>();

		[SerializeField]
		private List<long> _favoriteLiveMusicIdsOnGroup2 = new List<long>();

		[SerializeField]
		private List<long> _favoriteLiveMusicIdsOnGroup3 = new List<long>();

		[SerializeField]
		private Player _player = new Player();

		[NonSerialized]
		private Action<float> _onLiveBgmSoundVolumeChanged;

		[NonSerialized]
		private Action<float> _onLiveSeSoundVolumeChanged;

		[NonSerialized]
		private Action<float> _onLiveVoiceSoundVolumeChanged;

		[NonSerialized]
		private Action<float> _onLiveNotesSeSoundVolumeChanged;

		[NonSerialized]
		private Action<float> _onBluetoothLiveBgmSoundVolumeChanged;

		[NonSerialized]
		private Action<float> _onBluetoothLiveSeSoundVolumeChanged;

		[NonSerialized]
		private Action<float> _onBluetoothLiveVoiceSoundVolumeChanged;

		[NonSerialized]
		private Action<float> _onBluetoothLiveNotesSeSoundVolumeChanged;

		[NonSerialized]
		private Action<long> _onLastSelectedFormationIdChanged;

		[NonSerialized]
		private Action<bool> _onIsAutoLiveChanged;

		[NonSerialized]
		private Action<NoteSimulateJudgement> _onAutoJudgementChanged;

		[NonSerialized]
		private Action<float> _onFlickDistanceChanged;

		[NonSerialized]
		private Action<LiveJudgementTimingUnit[]> _onJudgementTimingUnitsChanged;

		[NonSerialized]
		private Action<SerializeVector2[]> _onJudgementAreaOffsetsChanged;

		[NonSerialized]
		private Action<LiveMode> _onPlayLiveModeChanged;

		[NonSerialized]
		private Action<SoloLiveMode> _onPlaySoloLiveModeChanged;

		[NonSerialized]
		private Action<float> _onLiveBackgroundResolutionScaleChanged;

		[NonSerialized]
		private Action<int> _onLive2DFPSChanged;

		[NonSerialized]
		private Action<int> _onBackgroundCameraFPSChanged;

		[NonSerialized]
		private Action<int> _onComboCameraFPSChanged;

		[NonSerialized]
		private Action<float> _onEffectRenderingScaleChanged;

		[NonSerialized]
		private Action<float> _onComboCameraRenderingScaleChanged;

		public bool IsGekisouLiveMode => _playLiveMode.IsGekisouLive();

		public float LiveBgmSoundVolume => _liveBgmSoundVolume;

		public float LiveSeSoundVolume => _liveSeSoundVolume;

		public float LiveVoiceSoundVolume => _liveVoiceSoundVolume;

		public float LiveNotesSeSoundVolume => _liveNotesSeSoundVolume;

		public float BluetoothLiveBgmSoundVolume => _bluetoothLiveBgmSoundVolume;

		public float BluetoothLiveSeSoundVolume => _bluetoothLiveSeSoundVolume;

		public float BluetoothLiveVoiceSoundVolume => _bluetoothLiveVoiceSoundVolume;

		public float BluetoothLiveNotesSeSoundVolume => _bluetoothLiveNotesSeSoundVolume;

		public long LastSelectedFormationId => _lastSelectedFormationId;

		public bool IsAutoLive => _isAutoLive;

		public NoteSimulateJudgement AutoJudgement => _autoJudgement;

		public bool IsAutoOverrideJudgementDiffTimeMs => _isAutoOverrideJudgementDiffTimeMs;

		public int AutoOverrideJudgementDiffTimeMs => _autoOverrideJudgementDiffTimeMs;

		public bool IsOverrideJustNoteSeGroupId => _isOverrideJustNoteSeGroupId;

		public int JustNoteSeGroupId => _justNoteSeGroupId;

		public float FlickDistance => _flickDistance;

		public LiveJudgementTimingUnit[] JudgementTimingUnits => _judgementTimingUnits;

		public SerializeVector2[] JudgementAreaOffsets => _judgementAreaOffsets;

		public SoloLiveMode PlaySoloLiveMode => _playSoloLiveMode;

		public bool IsShowComboNote => _isShowComboNote;

		public bool DetailInputLog => _detailInputLog;

		public bool UseiOSPromotionInputOffset => _useiOSPromotionInputOffset;

		public double IOSPromotionInputOffsetMs => _iOSPromotionInputOffsetMs;

		public bool IsSoloGekisouLive => _isSoloGekisouLive;

		public int CurrentAssistLevel => _currentAssistLevel;

		public int CurrentAssistPoint => _currentAssistPoint;

		public bool IsShowEaseNote => _isShowEaseNote;

		public bool IsFixAssistLevel => _isFixAssistLevel;

		public int FixedAssistLevel => _fixedAssistLevel;

		public float LiveBackgroundResolutionScale => _liveBackgroundResolutionScale;

		public int Live2DFPS => _live2DFPS;

		public int BackgroundCameraFPS => _backgroundCameraFPS;

		public int ComboCameraFPS => _comboCameraFPS;

		public float EffectRenderingScale => _effectRenderingScale;

		public float ComboCameraRenderingScale => _comboCameraRenderingScale;

		public bool ForceEnableJustJudgement => _forceEnableJustJudgement;

		public bool IsPlayMusicVideoInMonitor => _isPlayMusicVideoInMonitor;

		public Player Player => _player;

		public void ApplyAllAppConfigData(AppConfigDataModel data)
		{
			SetLiveBgmSoundVolume(data.LiveBgmSoundVolume);
			SetLiveSeSoundVolume(data.LiveSeSoundVolume);
			SetLiveVoiceSoundVolume(data.LiveVoiceSoundVolume);
			SetLiveNotesSeSoundVolume(data.LiveNotesSeSoundVolume);
			SetBluetoothLiveBgmSoundVolume(data.BluetoothLiveBgmSoundVolume);
			SetBluetoothLiveSeSoundVolume(data.BluetoothLiveSeSoundVolume);
			SetBluetoothLiveVoiceSoundVolume(data.BluetoothLiveVoiceSoundVolume);
			SetBluetoothLiveNotesSeSoundVolume(data.BluetoothLiveNotesSeSoundVolume);
		}

		public bool IsFavoriteLiveMusic(long liveMusicId, LiveMusic.FavoriteGroup group)
		{
			return (group switch
			{
				LiveMusic.FavoriteGroup.Group1 => _favoriteLiveMusicIdsOnGroup1, 
				LiveMusic.FavoriteGroup.Group2 => _favoriteLiveMusicIdsOnGroup2, 
				LiveMusic.FavoriteGroup.Group3 => _favoriteLiveMusicIdsOnGroup3, 
				_ => throw new ArgumentOutOfRangeException("group", group, null), 
			}).AsValueEnumerable().Contains(liveMusicId);
		}

		public void SetLiveBgmSoundVolume(float val)
		{
			Action<float> onLiveBgmSoundVolumeChanged = _onLiveBgmSoundVolumeChanged;
			_liveBgmSoundVolume = val;
			onLiveBgmSoundVolumeChanged?.Invoke(val);
		}

		public void SetLiveSeSoundVolume(float val)
		{
			Action<float> onLiveSeSoundVolumeChanged = _onLiveSeSoundVolumeChanged;
			_liveSeSoundVolume = val;
			onLiveSeSoundVolumeChanged?.Invoke(val);
		}

		public void SetLiveVoiceSoundVolume(float val)
		{
			Action<float> onLiveVoiceSoundVolumeChanged = _onLiveVoiceSoundVolumeChanged;
			_liveVoiceSoundVolume = val;
			onLiveVoiceSoundVolumeChanged?.Invoke(val);
		}

		public void SetLiveNotesSeSoundVolume(float val)
		{
			Action<float> onLiveNotesSeSoundVolumeChanged = _onLiveNotesSeSoundVolumeChanged;
			_liveNotesSeSoundVolume = val;
			onLiveNotesSeSoundVolumeChanged?.Invoke(val);
		}

		public void SetBluetoothLiveBgmSoundVolume(float val)
		{
			Action<float> onBluetoothLiveBgmSoundVolumeChanged = _onBluetoothLiveBgmSoundVolumeChanged;
			_bluetoothLiveBgmSoundVolume = val;
			onBluetoothLiveBgmSoundVolumeChanged?.Invoke(val);
		}

		public void SetBluetoothLiveSeSoundVolume(float val)
		{
			Action<float> onBluetoothLiveSeSoundVolumeChanged = _onBluetoothLiveSeSoundVolumeChanged;
			_bluetoothLiveSeSoundVolume = val;
			onBluetoothLiveSeSoundVolumeChanged?.Invoke(val);
		}

		public void SetBluetoothLiveVoiceSoundVolume(float val)
		{
			Action<float> onBluetoothLiveVoiceSoundVolumeChanged = _onBluetoothLiveVoiceSoundVolumeChanged;
			_bluetoothLiveVoiceSoundVolume = val;
			onBluetoothLiveVoiceSoundVolumeChanged?.Invoke(val);
		}

		public void SetBluetoothLiveNotesSeSoundVolume(float val)
		{
			Action<float> onBluetoothLiveNotesSeSoundVolumeChanged = _onBluetoothLiveNotesSeSoundVolumeChanged;
			_bluetoothLiveNotesSeSoundVolume = val;
			onBluetoothLiveNotesSeSoundVolumeChanged?.Invoke(val);
		}

		public void SetLastSelectedFormationId(long val)
		{
			Action<long> onLastSelectedFormationIdChanged = _onLastSelectedFormationIdChanged;
			_lastSelectedFormationId = val;
			onLastSelectedFormationIdChanged?.Invoke(val);
		}

		public void SetIsAutoLive(bool val)
		{
			Action<bool> onIsAutoLiveChanged = _onIsAutoLiveChanged;
			_isAutoLive = val;
			onIsAutoLiveChanged?.Invoke(val);
		}

		public void SetAutoJudgement(NoteSimulateJudgement val)
		{
			Action<NoteSimulateJudgement> onAutoJudgementChanged = _onAutoJudgementChanged;
			_autoJudgement = val;
			onAutoJudgementChanged?.Invoke(val);
		}

		public void SetFlickDistance(float val)
		{
			Action<float> onFlickDistanceChanged = _onFlickDistanceChanged;
			_flickDistance = val;
			onFlickDistanceChanged?.Invoke(val);
		}

		public void SetJudgementTimingUnits(LiveJudgementTimingUnit[] val)
		{
			_judgementTimingUnits = val;
			_onJudgementTimingUnitsChanged?.Invoke(val);
		}

		public void SetJudgementAreaOffsets(SerializeVector2[] val)
		{
			_judgementAreaOffsets = val;
			_onJudgementAreaOffsetsChanged?.Invoke(val);
		}

		public void SetPlayLiveMode(LiveMode val)
		{
			Action<LiveMode> onPlayLiveModeChanged = _onPlayLiveModeChanged;
			_playLiveMode = val;
			onPlayLiveModeChanged?.Invoke(val);
		}

		public void SetPlaySoloLiveMode(SoloLiveMode val)
		{
			Action<SoloLiveMode> onPlaySoloLiveModeChanged = _onPlaySoloLiveModeChanged;
			_playSoloLiveMode = val;
			onPlaySoloLiveModeChanged?.Invoke(val);
		}

		public void SetLiveBackgroundResolutionScale(float val)
		{
			Action<float> onLiveBackgroundResolutionScaleChanged = _onLiveBackgroundResolutionScaleChanged;
			_liveBackgroundResolutionScale = val;
			onLiveBackgroundResolutionScaleChanged?.Invoke(val);
		}

		public void SetLive2DFPS(int val)
		{
			Action<int> onLive2DFPSChanged = _onLive2DFPSChanged;
			_live2DFPS = val;
			onLive2DFPSChanged?.Invoke(val);
		}

		public void SetBackgroundCameraFPS(int val)
		{
			Action<int> onBackgroundCameraFPSChanged = _onBackgroundCameraFPSChanged;
			_backgroundCameraFPS = val;
			onBackgroundCameraFPSChanged?.Invoke(val);
		}

		public void SetComboCameraFPS(int val)
		{
			Action<int> onComboCameraFPSChanged = _onComboCameraFPSChanged;
			_comboCameraFPS = val;
			onComboCameraFPSChanged?.Invoke(val);
		}

		public void SetEffectRenderingScale(float val)
		{
			Action<float> onEffectRenderingScaleChanged = _onEffectRenderingScaleChanged;
			_effectRenderingScale = val;
			onEffectRenderingScaleChanged?.Invoke(val);
		}

		public void SetComboCameraRenderingScale(float val)
		{
			Action<float> onComboCameraRenderingScaleChanged = _onComboCameraRenderingScaleChanged;
			_comboCameraRenderingScale = val;
			onComboCameraRenderingScaleChanged?.Invoke(val);
		}
	}
}

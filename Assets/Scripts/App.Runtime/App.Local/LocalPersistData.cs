using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using App.Live;
using App.LiveBase;
using App.Master;
using App.UI;
using App.Utility;
using Fwk.Generic;
using Fwk.Local;
using UnityEngine;
using ZLinq;

namespace App.Local
{
	[Serializable]
	public sealed class LocalPersistData
	{
		[Serializable]
		public class ArenaSelectedData
		{
			[Serializable]
			internal class Music
			{
				[SerializeField]
				private long _leagueId;

				[SerializeField]
				private long _liveMusicId;

				public long LeagueId => _leagueId;

				public long LiveMusicId
				{
					get
					{
						return _liveMusicId;
					}
					set
					{
						_liveMusicId = value;
					}
				}

				public Music(long leagueId)
				{
					_leagueId = leagueId;
				}
			}

			[SerializeField]
			private List<Music> _musics = new List<Music>();

			[SerializeField]
			private long _leagueRegulationId;

			public long LeagueRegulationId => _leagueRegulationId;

			public long LeagueId => LeagueRegulation.LeagueId;

			public long DeckId => ArenaLiveUtility.GetArenaDeckIdFromLeagueId(LeagueId);

			public MasterArenaLeagueRegulation LeagueRegulation => SingletonBase<MasterLoader>.Instance.GetArenaLeagueRegulation(_leagueRegulationId);

			private Music FindMusic(long leagueId)
			{
				List<Music> musics = _musics;
				long leagueId2 = leagueId;
				return musics.AsValueEnumerable().FirstOrDefault((Music m) => m.LeagueId == leagueId2);
			}

			private Music GetOrCreateMusic(long leagueId)
			{
				Music music = FindMusic(leagueId);
				if (music == null)
				{
					music = new Music(leagueId);
					_musics.Add(music);
				}
				return music;
			}

			public void SelectAny(bool save = true)
			{
				SelectLeague(SingletonBase<MasterLoader>.Instance.Get<MasterArenaLeagueBox>().AsValueEnumerable().First()
					.GetMasterID(), save);
			}

			public void SelectLeague(long leagueId, bool save = true)
			{
				long bandId = ArenaLiveUtility.GetBandIdFromLeagueId(leagueId);
				Music orCreateMusic = GetOrCreateMusic(leagueId);
				IReadOnlyLiveMusic liveMusic = SingletonBase<LocalData>.Instance.Cache.Player.GetLiveMusic(orCreateMusic.LiveMusicId);
				if (liveMusic == null || !liveMusic.Master.BandIDs.Contains(bandId))
				{
					orCreateMusic.LiveMusicId = SingletonBase<LocalData>.Instance.Cache.Player.GetAllLiveMusics().AsValueEnumerable().First((IReadOnlyLiveMusic x) => x.IsUnlocked && !x.IsNotDelivered && x.Master.BandIDs.Contains(bandId))
						.MasterId;
				}
				long masterID = SingletonBase<MasterLoader>.Instance.Get<MasterArenaLeagueRegulationBox>().GetLatest(leagueId).GetMasterID();
				if (masterID != _leagueRegulationId)
				{
					_leagueRegulationId = masterID;
					if (save)
					{
						SingletonBase<LocalData>.Instance.SavePersistData();
					}
				}
			}
		}

		[NonSerialized]
		private Action<long> _onSelectedLiveMusicIDChanged;

		[NonSerialized]
		private Action<LiveDifficulty> _onLiveDifficultyChanged;

		[NonSerialized]
		private Action<LiveScreenMode> _onLatestLiveScreenModeChanged;

		[NonSerialized]
		private Action<byte[]> _onOptionDataBytesChanged;

		[SerializeField]
		[LocalDataManualAccessor]
		private ArenaSelectedData _arenaSelectedData;

		[SerializeField]
		private long _selectedLiveMusicID;

		[SerializeField]
		private LiveDifficulty _liveDifficulty;

		[SerializeField]
		private byte[] _optionDataBytes;

		[SerializeField]
		private int _songTitleLocaleDefaultApplied;

		public long SelectedLiveMusicID => _selectedLiveMusicID;

		public LiveDifficulty LiveDifficulty => _liveDifficulty;

		public LiveScreenMode LatestLiveScreenMode => _latestLiveScreenMode;

		public byte[] OptionDataBytes => _optionDataBytes;

		[SerializeField]
		private LiveScreenMode _latestLiveScreenMode = LiveScreenMode.SimpleLive2D;

		public bool HasSongTitleLocaleDefaultApplied => _songTitleLocaleDefaultApplied != 0;

		public void SetSelectedLiveMusicID(long val)
		{
			Action<long> onSelectedLiveMusicIDChanged = _onSelectedLiveMusicIDChanged;
			_selectedLiveMusicID = val;
			onSelectedLiveMusicIDChanged?.Invoke(val);
		}

		public void SetLiveDifficulty(LiveDifficulty val)
		{
			Action<LiveDifficulty> onLiveDifficultyChanged = _onLiveDifficultyChanged;
			_liveDifficulty = val;
			onLiveDifficultyChanged?.Invoke(val);
		}

		public void SetLatestLiveScreenMode(LiveScreenMode val)
		{
			Action<LiveScreenMode> onLatestLiveScreenModeChanged = _onLatestLiveScreenModeChanged;
			_latestLiveScreenMode = val;
			onLatestLiveScreenModeChanged?.Invoke(val);
		}

		public void SetOptionDataBytes(byte[] val)
		{
			_optionDataBytes = val;
			_onOptionDataBytesChanged?.Invoke(val);
		}

		public ArenaSelectedData GetArenaSelectedData()
		{
			ArenaSelectedData arenaSelectedData = _arenaSelectedData;
			if (arenaSelectedData == null)
			{
				_arenaSelectedData = new ArenaSelectedData();
				arenaSelectedData = _arenaSelectedData;
			}
			if (arenaSelectedData.LeagueRegulationId <= 0L)
			{
				_arenaSelectedData.SelectAny(save: false);
			}
			return _arenaSelectedData;
		}

		public void MarkSongTitleLocaleDefaultApplied()
		{
			_songTitleLocaleDefaultApplied = 1;
		}
	}
}

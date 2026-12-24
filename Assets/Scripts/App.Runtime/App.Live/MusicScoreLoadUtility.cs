using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Score;
using App.Local;
using FTLiveSimulator;
using Fwk.Generic;
using Fwk.Localization;
using UnityEngine;

namespace App.Live
{
	public static class MusicScoreLoadUtility
	{
		public static byte[] LoadMusicScoreBytes(TextAsset textAsset)
		{
			if (textAsset == null)
			{
				return null;
			}
			return textAsset.bytes;
		}

		public static IReadOnlyMusicScore ParseMusicScoreBytes(byte[] musicScoreBytes, int startNoteId, int slideNoteComboRhythmicUnit, bool isMirror)
		{
			IMusicScoreConverter.Result result = MusicScoreLoader.Load(startNoteId, musicScoreBytes, slideNoteComboRhythmicUnit, isMirror);
			if (!result.IsError)
			{
				return result.MusicScore;
			}
			throw new Exception(result.Log);
		}

		public static IReadOnlyLiveMusicScore CreateLiveMusicScore(byte[] musicScoreBytes, App.LiveBase.IReadOnlyLiveMusic music, int masterLiveMusicLevel, LiveDifficulty difficulty, IReadOnlyLiveScoreRankTable scoreRankTable, IReadOnlyNoteSettings noteSettings, IReadOnlyLiveScoreSettings scoreSettings, IReadOnlyList<GekisouMissionType> gekisouMissionTypeList)
		{
			LiveMusicScore liveMusicScore = new LiveMusicScore(ParseMusicScoreBytes(musicScoreBytes, 0, noteSettings.SlideNoteComboRhythmicUnit, noteSettings.IsMirror), difficulty, masterLiveMusicLevel, scoreRankTable, music.SkillTargetMusicType, scoreSettings, gekisouMissionTypeList);
			if (SingletonBehaviour<LocalizeManager>.Instance != null)
			{
				liveMusicScore.SetMusicScoreNames(music.TitleText, music.BandNameText, music.LyricistText, music.ComposerText, music.ArrangerText);
			}
			liveMusicScore.SetHighScore(SingletonBase<LocalData>.Instance.Cache.Player.GetLiveMusicResult(music.MasterId).HighScore);
			return liveMusicScore;
		}
	}
}

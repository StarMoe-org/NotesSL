using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic.Gekisou;
using App.LiveLogic.Score;
using FTLiveSimulator;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic
{
	public class LiveMusicScore : IReadOnlyLiveMusicScore, IReadOnlyMusicScore
	{
		private readonly IReadOnlyMusicScore _musicScore;

		private readonly IReadOnlyList<GekisouMissionType> _gekisouMissionTypeList;

		private IReadOnlyList<IReadOnlyGekisouRange> _gekisouRangeListCache;

		private readonly int _gekisouRangeMaxCount = 3;

		public int LaneCount => _musicScore.LaneCount;

		public IReadOnlyMusicScorePosition LastTimingNotePosition => _musicScore.LastTimingNotePosition;

		public IReadOnlyDictionary<int, INote> NoteDictionary => _musicScore.NoteDictionary;

		public IReadOnlyDictionary<int, INoteLine> NoteLineDictionary => _musicScore.NoteLineDictionary;

		public IReadOnlyList<BPMChangeEvent> BpmChangeEventList => _musicScore.BpmChangeEventList;

		public IReadOnlyList<BarChangeEvent> BarChangeEventList => _musicScore.BarChangeEventList;

		public IReadOnlyList<int> BarLineTimeMsList => _musicScore.BarLineTimeMsList;

		public IReadOnlyList<IFever> FeverList => _musicScore.FeverList;

		public IReadOnlyList<SkillEvent> SkillEventList => _musicScore.SkillEventList;

		public IReadOnlyList<CallChangeEvent> CallChangeEventList => _musicScore.CallChangeEventList;

		public LiveDifficulty LiveDifficulty { get; }

		public IReadOnlyLiveScoreRankTable RankTable { get; }

		public string MusicTitle { get; private set; }

		public string SingerName { get; private set; }

		public string LyricsWriter { get; private set; }

		public string Composer { get; private set; }

		public string Arranger { get; private set; }

		public int MusicLevel { get; }

		public int HighScore { get; private set; }

		public SkillTargetMusicType MusicType { get; }

		public int JudgementNoteTotalCount { get; }

		public int ConvertedNoteCount { get; }

		public LiveMusicScore(IReadOnlyMusicScore musicScore, LiveDifficulty difficulty, int musicLevel, IReadOnlyLiveScoreRankTable scoreRankTable, SkillTargetMusicType musicType, IReadOnlyLiveScoreSettings liveScoreSettings, IReadOnlyList<GekisouMissionType> gekisouMissionTypeList = null)
		{
			_musicScore = musicScore;
			LiveDifficulty = difficulty;
			IReadOnlyMusicScore musicScore2 = _musicScore;
			MusicLevel = musicLevel;
			MusicType = musicType;
			JudgementNoteTotalCount = musicScore2.NoteDictionary.Values.AsValueEnumerable().Count((INote n) => NoteOperateTypeUtility.IsJudgementNote(n.NoteOperateType));
			int convertedNoteCount = GetConvertedNoteCount(musicScore, liveScoreSettings);
			RankTable = scoreRankTable;
			ConvertedNoteCount = convertedNoteCount;
			_gekisouMissionTypeList = ((gekisouMissionTypeList == null) ? new GekisouMissionType[3] : gekisouMissionTypeList);
		}

		public void SetMusicScoreNames(string musicTitle, string singerName, string lyricsWriter, string composer, string arranger)
		{
			MusicTitle = musicTitle;
			SingerName = singerName;
			LyricsWriter = lyricsWriter;
			Composer = composer;
			Arranger = arranger;
		}

		public void SetHighScore(int highScore)
		{
			HighScore = highScore;
		}

		private static int GetConvertedNoteCount(IReadOnlyMusicScore musicScore, IReadOnlyLiveScoreSettings liveScoreSettings)
		{
			IReadOnlyDictionary<NoteOperateType, int> noteFactorPercentDictionary = liveScoreSettings.NoteFactorPercentDictionary;
			ValueEnumerable<FromEnumerable<INote>, INote> valueEnumerable = musicScore.NoteDictionary.Values.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<INote>, INote> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			FromEnumerable<INote> enumerator2 = valueEnumerable.Enumerator;
			int num = 0;
			int num2;
			using (FromEnumerable<INote> fromEnumerable = enumerator2)
			{
				while (true)
				{
					num2 = num;
					if (!fromEnumerable.TryGetNext(out var current))
					{
						break;
					}
					num2 = num;
					num2 = num;
					NoteOperateType noteOperateType = current.NoteOperateType;
					num2 = 0;
					num2 = num;
					if (noteFactorPercentDictionary.TryGetValue(noteOperateType, out var value))
					{
						num = value + num;
					}
				}
				num2 = num;
			}
			int result;
			if ((float)Math.Ceiling((float)num2 / 100f) == float.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				float num3 = (float)Math.Ceiling((float)num2 / 100f);
				result = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			return result;
		}

		public float GetBPM(int timeMs)
		{
			return _musicScore.GetBPM(timeMs);
		}

		public IReadOnlyMusicScorePosition GetMusicScorePositionFromTimeMs(int timeMs)
		{
			return _musicScore.GetMusicScorePositionFromTimeMs(timeMs);
		}

		public IReadOnlyList<INote> GetNoteFromRangeAlloc(int fromTimeMs, int toTimeMs)
		{
			return _musicScore.GetNoteFromRangeAlloc(fromTimeMs, toTimeMs);
		}

		public IReadOnlyList<IReadOnlyGekisouRange> GetGekisouRanges()
		{
			IReadOnlyList<IReadOnlyGekisouRange> readOnlyList = _gekisouRangeListCache;
			if (readOnlyList == null)
			{
				IReadOnlyList<IFever> feverList = FeverList;
				int num = Math.Min(feverList.Count, _gekisouRangeMaxCount);
				IReadOnlyGekisouRange[] array = new IReadOnlyGekisouRange[num];
				if (num >= 1)
				{
					int num2 = 0;
					long num3 = 0L;
					while (true)
					{
						IFever fever = feverList[num2];
						IReadOnlyMusicScorePosition startPosition = fever.StartPosition;
						IReadOnlyMusicScorePosition endPosition = fever.EndPosition;
						GekisouRange gekisouRange = new GekisouRange(num2, startPosition, endPosition, GetNoteFromRangeAlloc(startPosition.TimeMs, endPosition.TimeMs), _gekisouMissionTypeList[num2]);
						if (array == null)
						{
							throw new NullReferenceException();
						}
						if (gekisouRange != null && !(gekisouRange is IReadOnlyGekisouRange))
						{
							throw new ArrayTypeMismatchException();
						}
						array[(nint)num3] = gekisouRange;
						if (num3 + 1L == (uint)num)
						{
							break;
						}
						num2++;
						num3++;
					}
					_gekisouRangeListCache = array;
					readOnlyList = array;
				}
				else
				{
					_gekisouRangeListCache = array;
					readOnlyList = array;
				}
			}
			return readOnlyList;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Skill;
using FTLiveSimulator;
using ZLinq;
using ZLinq.Linq;

namespace App.Live
{
	public class LiveResult : IReadOnlyLiveResult
	{
		private bool _IsFullCombo;

		private bool _IsAllPerfect;

		private bool _IsAssistFullCombo;

		public LiveMode LiveMode { get; }

		public SoloLiveMode SoloLiveMode { get; }

		public int SoloScore { get; }

		public int BattleLiveTotalPlayerScore { get; }

		public int MaxCombo { get; }

		public bool IsAssist { get; }

		public bool IsFullCombo => _IsFullCombo;

		public bool IsAllPerfect => _IsAllPerfect;

		public int Life { get; }

		public IReadOnlyDictionary<NoteSimulateJudgement, int> JudgementCountDictionary { get; }

		public IReadOnlyDictionary<NoteSimulateJudgement, IReadOnlyDictionary<NoteSimulateJudgementTiming, int>> JudgementTimingCountDictionary { get; }

		public IReadOnlyDictionary<NoteSimulateJudgement, int> DirectionFlickMissCountDictionary { get; }

		public IReadOnlyDictionary<NoteSimulateJudgement, int> AssistJudgementCountDictionary { get; }

		public int AssistFlickCount { get; }

		public IReadOnlyList<SkillExecuteCounter.Result> SkillExecuteCounterResultList { get; private set; }

		public int DeckTotalPower { get; private set; }

		public IReadOnlyList<BattleLiveGekisouResult> GekisouResults { get; private set; } = Array.Empty<BattleLiveGekisouResult>();

		public (int miss, int bad, int good, int great, int perfect, int just) JudgementCountTuple { get; private set; }

		private LiveResult(LiveMode liveMode, int soloScore, int battleLiveTotalPlayerScore, int maxCombo, bool isFullCombo, bool isAllPerfect, int life, IReadOnlyDictionary<int, INoteSimulateResult> noteSimulateResultDictionary, IReadOnlyDictionary<int, LiveNoteParameter> noteParameterDictionary, bool isAssist, IReadOnlyList<SkillExecuteCounter.Result> skillExecuteCounterResultList, int deckTotalPower, SoloLiveMode soloLiveMode = SoloLiveMode.None)
		{
			LiveMode = liveMode;
			SoloLiveMode = soloLiveMode;
			IsAssist = isAssist;
			SoloScore = soloScore;
			BattleLiveTotalPlayerScore = battleLiveTotalPlayerScore;
			_IsFullCombo = !isAssist && isFullCombo;
			MaxCombo = maxCombo;
			_IsAllPerfect = !isAssist && isAllPerfect;
			_IsAssistFullCombo = isFullCombo && isAssist;
			Life = life;
			Dictionary<NoteSimulateJudgement, int> dictionary = new Dictionary<NoteSimulateJudgement, int>();
			Dictionary<NoteSimulateJudgement, Dictionary<NoteSimulateJudgementTiming, int>> dictionary2 = new Dictionary<NoteSimulateJudgement, Dictionary<NoteSimulateJudgementTiming, int>>();
			Dictionary<NoteSimulateJudgement, int> dictionary3 = new Dictionary<NoteSimulateJudgement, int>();
			Dictionary<NoteSimulateJudgement, int> dictionary4 = new Dictionary<NoteSimulateJudgement, int>();
			AssistFlickCount = 0;
			foreach (KeyValuePair<int, INoteSimulateResult> item in noteSimulateResultDictionary)
			{
				INoteSimulateJudgementResult judgementResult = item.Value.JudgementResult;
				NoteSimulateJudgement judgement = judgementResult.Judgement;
				if (!dictionary.TryAdd(judgement, 1))
				{
					dictionary[judgement] += 1;
				}
				NoteSimulateJudgementTiming timing = judgementResult.Timing;
				Dictionary<NoteSimulateJudgementTiming, int> dictionary5 = ((!dictionary2.TryGetValue(judgement, out var value)) ? (dictionary2[judgement] = new Dictionary<NoteSimulateJudgementTiming, int>()) : value);
				if (!dictionary5.TryAdd(timing, 1))
				{
					dictionary5[timing] += 1;
				}
				if (judgementResult.DirectionMissMatch && !dictionary3.TryAdd(judgement, 1))
				{
					dictionary3[judgement] += 1;
				}
				if (judgementResult.IsEasyFlickJudgement)
				{
					AssistFlickCount++;
					LiveTrackingLogger.AddAssistFlickConvertCount();
				}
				NoteSimulateJudgement judgement2 = judgementResult.Judgement;
				LiveTrackingLogger.AddJustSeparatedJudgementCount(judgement2);
				LiveTrackingLogger.AddJudgementCountByNoteType(judgementResult.JudgementType, judgement2);
				LiveTrackingLogger.AddJudgementDiffMsBinCount(judgementResult.JudgementDiffTimeMs);
				if (noteParameterDictionary != null && noteParameterDictionary.TryGetValue(item.Key, out var value2) && (value2.IsAssistJudgement || judgementResult.IsEasyFlickJudgement))
				{
					if (!dictionary4.TryAdd(judgement, 1))
					{
						dictionary4[judgement] += 1;
					}
					if (value2.IsAssistJudgement)
					{
						LiveTrackingLogger.AddAssistJudgementConvertCount(judgementResult.OriginJudgement, judgement2);
					}
				}
			}
			JudgementCountDictionary = dictionary;
			int valueOrDefault = dictionary.GetValueOrDefault(NoteSimulateJudgement.Miss);
			int valueOrDefault2 = dictionary.GetValueOrDefault(NoteSimulateJudgement.Bad);
			int valueOrDefault3 = dictionary.GetValueOrDefault(NoteSimulateJudgement.Good);
			int valueOrDefault4 = dictionary.GetValueOrDefault(NoteSimulateJudgement.Great);
			int valueOrDefault5 = dictionary.GetValueOrDefault(NoteSimulateJudgement.Perfect);
			int valueOrDefault6 = dictionary.GetValueOrDefault(NoteSimulateJudgement.Just);
			(int, int, int, int, int, int) tuple = default;
			JudgementCountTuple = (miss: valueOrDefault, bad: valueOrDefault2, good: valueOrDefault3, great: valueOrDefault4, perfect: valueOrDefault5, just: valueOrDefault6);
			ValueEnumerable<FromDictionary<NoteSimulateJudgement, Dictionary<NoteSimulateJudgementTiming, int>>, KeyValuePair<NoteSimulateJudgement, Dictionary<NoteSimulateJudgementTiming, int>>> source = dictionary2.AsValueEnumerable();
			Func<KeyValuePair<NoteSimulateJudgement, Dictionary<NoteSimulateJudgementTiming, int>>, NoteSimulateJudgement> keySelector = (KeyValuePair<NoteSimulateJudgement, Dictionary<NoteSimulateJudgementTiming, int>> d) => d.Key;
			JudgementTimingCountDictionary = source.ToDictionary(keySelector, (KeyValuePair<NoteSimulateJudgement, Dictionary<NoteSimulateJudgementTiming, int>> d) => (global::System.Collections.Generic.IReadOnlyDictionary<global::FTLiveSimulator.NoteSimulateJudgementTiming, int>)d.Value);
			DirectionFlickMissCountDictionary = dictionary3;
			AssistJudgementCountDictionary = dictionary4;
			SkillExecuteCounterResultList = skillExecuteCounterResultList;
			DeckTotalPower = deckTotalPower;
		}

		public static IReadOnlyLiveResult CreateSoloLiveResult(int score, int maxCombo, bool isFullCombo, bool isAllPerfect, int life, IReadOnlyDictionary<int, INoteSimulateResult> noteSimulateResultDictionary, IReadOnlyDictionary<int, LiveNoteParameter> noteParameterDictionary, bool isAssist, IReadOnlyList<SkillExecuteCounter.Result> skillExecuteCounterResultList, int deckTotalPower, SoloLiveMode soloLiveMode, IReadOnlyList<BattleLiveGekisouResult> gekisouResults = null)
		{
			LiveResult liveResult = new LiveResult(LiveMode.Solo, score, -1, maxCombo, isFullCombo, isAllPerfect, life, noteSimulateResultDictionary, noteParameterDictionary, isAssist, skillExecuteCounterResultList, deckTotalPower, soloLiveMode);
			liveResult.GekisouResults = ((gekisouResults == null) ? Array.Empty<BattleLiveGekisouResult>() : gekisouResults);
			return liveResult;
		}
	}
}

using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Score;
using App.LiveLogic.Skill;
using FTLiveSimulator;
using Fwk.Generic;
using Fwk.Master;

namespace App.Live
{
	public class SoloLiveCompleteStateNode : LiveCompleteStateNodeBase
	{
		public SoloLiveCompleteStateNode(LiveStateProperty property, Action<IReadOnlyLiveResult> onComplete)
			: base(property, onComplete)
		{
		}

		protected override IReadOnlyLiveResult CreateLiveResult()
		{
			LiveEntryPoint.SoloLiveJudged?.Invoke(_property.LiveExecutor.SimulatorStatus.NoteSimulateResultDictionary);
			int finalScore = ((IReadOnlyExecutorStatus)(ExecutorStatus)_property.LiveExecutor.Status).ScoreParameter.FinalScore;
			int maxCombo = ((IReadOnlyExecutorStatus)(ExecutorStatus)_property.LiveExecutor.Status).ComboParameter.MaxCombo;
			bool isFullCombo = ((IReadOnlyExecutorStatus)(ExecutorStatus)_property.LiveExecutor.Status).ComboParameter.IsFullCombo;
			bool isAllPerfect = ((IReadOnlyExecutorStatus)(ExecutorStatus)_property.LiveExecutor.Status).ComboParameter.IsAllPerfect;
			int currentLife = ((IReadOnlyExecutorStatus)(ExecutorStatus)_property.LiveExecutor.Status).LifeParameter.CurrentLife;
			bool isEnableAssistLive = _property.BootData.Gameplay.AssistLiveSettings.IsEnableAssistLive;
			IReadOnlyList<SkillExecuteCounter.Result> skillExecuteCounterResultList = _property.GetSkillExecuteCounterResultList();
			int selfDeckTotalPower = _property.LiveDataContainer.MemberDataContainer.SelfDeckTotalPower;
			SoloLiveMode soloLiveMode = _property.BootData.Gameplay.LivePlaySettings.SoloLiveMode;
			LiveStateProperty property = _property;
			LiveResultCache liveResultCache = property.LiveResultCache;
			LiveExecutor liveExecutor = property.LiveExecutor;
			IReadOnlyList<BattleLiveGekisouResult> gekisouResults = liveResultCache.GekisouResults;
			IReadOnlyDictionary<int, INoteSimulateResult> noteSimulateResultDictionary = liveExecutor.SimulatorStatus.NoteSimulateResultDictionary;
			return LiveResult.CreateSoloLiveResult(score: finalScore, maxCombo: maxCombo, isFullCombo: isFullCombo, isAllPerfect: isAllPerfect, life: currentLife, noteSimulateResultDictionary: _property.LiveExecutor.SimulatorStatus.NoteSimulateResultDictionary, noteParameterDictionary: (Dictionary<int, LiveNoteParameter>)_property.LiveExecutor.NoteParameterDictionary, isAssist: isEnableAssistLive, skillExecuteCounterResultList: skillExecuteCounterResultList, deckTotalPower: selfDeckTotalPower, soloLiveMode: soloLiveMode, gekisouResults: gekisouResults);
		}
	}
}

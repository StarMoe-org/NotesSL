using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using App.LiveBase;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Fwk.Master;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.Master
{
	public sealed class MasterLoader : MasterLoaderBase<MasterLoader>
	{
		private MasterArenaLeagueBox _allMasterArenaLeague;

		private MasterArenaLeagueRegulationBox _allMasterArenaLeagueRegulation;

		private MasterBandBox _allMasterBand;

		private MasterCharacterBox _allMasterCharacter;

		private MasterCharacterCostumeBox _allMasterCharacterCostume;

		private MasterCharacterCostumeGroupBox _allMasterCharacterCostumeGroup;

		private MasterCharacterRankBox _allMasterCharacterRank;

		private MasterCharacterTotalRankBox _allMasterCharacterTotalRank;

		private MasterCharacterVoiceBox _allMasterCharacterVoice;

		private MasterGekisouSkillBox _allMasterGekisouSkill;

		private MasterGekisouSkillEffectBox _allMasterGekisouSkillEffect;

		private MasterGekisouSupportSkillBox _allMasterGekisouSupportSkill;

		private MasterGekisouSupportSkillEffectBox _allMasterGekisouSupportSkillEffect;

		private MasterLeaderSkillBox _allMasterLeaderSkill;

		private MasterLeaderSkillEffectBox _allMasterLeaderSkillEffect;

		private MasterLiveCharacterBox _allMasterLiveCharacter;

		private MasterLiveCharacterOptionBox _allMasterLiveCharacterOption;

		private MasterLiveComboScoreBonusBox _allMasterLiveComboScoreBonus;

		private MasterLiveDialogueCommonBox _allMasterLiveDialogueCommon;

		private MasterLiveDialogueFixedPairBox _allMasterLiveDialogueFixedPair;

		private MasterLiveGekisouLuckBasePointBox _allMasterLiveGekisouLuckBasePoint;

		private MasterLiveGekisouLuckBonusLotBox _allMasterLiveGekisouLuckBonusLot;

		private MasterLiveGekisouRankingScoreBonusBox _allMasterLiveGekisouRankingScoreBonus;

		private MasterLiveGekisouVoiceBox _allMasterLiveGekisouVoice;

		private MasterLiveHapticBox _allMasterLiveHaptic;

		private MasterLiveHapticRecipeBox _allMasterLiveHapticRecipe;

		private MasterLiveJudgementAreaOffsetBox _allMasterLiveJudgementAreaOffset;

		private MasterLiveJudgementParameterBox _allMasterLiveJudgementParameter;

		private MasterLiveJudgementTimingBox _allMasterLiveJudgementTiming;

		private MasterLiveLaneSkinBox _allMasterLiveLaneSkin;

		private MasterLiveMusicBox _allMasterLiveMusic;

		private MasterLiveMusicLightColorBox _allMasterLiveMusicLightColor;

		private MasterLiveMusicPenLightColorBox _allMasterLiveMusicPenLightColor;

		private MasterLiveMusicScoreBox _allMasterLiveMusicScore;

		private MasterLiveNoteEffectSkinBox _allMasterLiveNoteEffectSkin;

		private MasterLiveNoteParameterBox _allMasterLiveNoteParameter;

		private MasterLiveNoteSeBox _allMasterLiveNoteSe;

		private MasterLiveNoteSeGroupBox _allMasterLiveNoteSeGroup;

		private MasterLiveNoteSkinBox _allMasterLiveNoteSkin;

		private MasterLiveQualitySettingsBox _allMasterLiveQualitySettings;

		private MasterLiveScoreRankBox _allMasterLiveScoreRank;

		private MasterLiveSeBox _allMasterLiveSe;

		private MasterLiveSettingsBox _allMasterLiveSettings;

		private MasterLiveSkillBox _allMasterLiveSkill;

		private MasterLiveSkillEffectBox _allMasterLiveSkillEffect;

		private MasterLiveStageVideoBox _allMasterLiveStageVideo;

		private MasterLiveStartCharacterVoiceBox _allMasterLiveStartCharacterVoice;

		private MasterLoadingComicsBox _allMasterLoadingComics;

		private MasterLoadingTipsBox _allMasterLoadingTips;

		private MasterMemberCardBox _allMasterMemberCard;

		private MasterMemberCardAwakeBox _allMasterMemberCardAwake;

		private MasterMemberCardLevelBox _allMasterMemberCardLevel;

		private MasterMemberCardLevelLimitBox _allMasterMemberCardLevelLimit;

		private MasterMemberCardRankBox _allMasterMemberCardRank;

		private MasterOptionDefaultBox _allMasterOptionDefault;

		private MasterOptionPresetDefaultBox _allMasterOptionPresetDefault;

		private MasterOptionRangeBox _allMasterOptionRange;

		private MasterParameterBox _allMasterParameter;

		private MasterSkillConditionBox _allMasterSkillCondition;

		private MasterSkillConditionSetBox _allMasterSkillConditionSet;

		private MasterSkillCumulativeConditionBox _allMasterSkillCumulativeCondition;

		private MasterSkillEffectSettingBox _allMasterSkillEffectSetting;

		private MasterSkillTargetBox _allMasterSkillTarget;

		private MasterSupportCardBox _allMasterSupportCard;

		private MasterSupportCardLevelBox _allMasterSupportCardLevel;

		private MasterSupportCardRankBox _allMasterSupportCardRank;

		private MasterSupportSkillBox _allMasterSupportSkill;

		private MasterSupportSkillEffectBox _allMasterSupportSkillEffect;

		private MasterTagBox _allMasterTag;

		private ComboScoreBonusMasterTable _comboScoreBonusMasterTable;

		private MasterLiveComboScoreBonusBox _comboScoreBonusMasterTableSourceBox;

		protected override List<UniTask> FirstLoadTasks
		{
			get
			{
				List<UniTask> list = new List<UniTask>();
				return list;
			}
		}

		protected override List<UniTask> SecondLoadTasks => new List<UniTask>();

		protected override List<UniTask> ThirdLoadTasks => new List<UniTask>();

		protected override List<UniTask> FourthLoadTasks
		{
			get
			{
				List<UniTask> list = new List<UniTask>();
				list.Add(LoadAsyncArenaLeague());
				list.Add(LoadAsyncArenaLeagueRegulation());
				list.Add(LoadAsyncBand());
				list.Add(LoadAsyncCharacter());
				list.Add(LoadAsyncCharacterCostume());
				list.Add(LoadAsyncCharacterCostumeGroup());
				list.Add(LoadAsyncCharacterRank());
				list.Add(LoadAsyncCharacterTotalRank());
				list.Add(LoadAsyncCharacterVoice());
				list.Add(LoadAsyncGekisouSkill());
				list.Add(LoadAsyncGekisouSkillEffect());
				list.Add(LoadAsyncGekisouSupportSkill());
				list.Add(LoadAsyncGekisouSupportSkillEffect());
				list.Add(LoadAsyncLeaderSkill());
				list.Add(LoadAsyncLeaderSkillEffect());
				list.Add(LoadAsyncLiveCharacter());
				list.Add(LoadAsyncLiveCharacterOption());
				list.Add(LoadAsyncLiveComboScoreBonus());
				list.Add(LoadAsyncLiveDialogueCommon());
				list.Add(LoadAsyncLiveDialogueFixedPair());
				list.Add(LoadAsyncLiveGekisouLuckBasePoint());
				list.Add(LoadAsyncLiveGekisouLuckBonusLot());
				list.Add(LoadAsyncLiveGekisouRankingScoreBonus());
				list.Add(LoadAsyncLiveGekisouVoice());
				list.Add(LoadAsyncLiveHaptic());
				list.Add(LoadAsyncLiveHapticRecipe());
				list.Add(LoadAsyncLiveJudgementAreaOffset());
				list.Add(LoadAsyncLiveJudgementParameter());
				list.Add(LoadAsyncLiveJudgementTiming());
				list.Add(LoadAsyncLiveLaneSkin());
				list.Add(LoadAsyncLiveMusic());
				list.Add(LoadAsyncLiveMusicLightColor());
				list.Add(LoadAsyncLiveMusicPenLightColor());
				list.Add(LoadAsyncLiveMusicScore());
				list.Add(LoadAsyncLiveNoteEffectSkin());
				list.Add(LoadAsyncLiveNoteParameter());
				list.Add(LoadAsyncLiveNoteSe());
				list.Add(LoadAsyncLiveNoteSeGroup());
				list.Add(LoadAsyncLiveNoteSkin());
				list.Add(LoadAsyncLiveQualitySettings());
				list.Add(LoadAsyncLiveScoreRank());
				list.Add(LoadAsyncLiveSe());
				list.Add(LoadAsyncLiveSettings());
				list.Add(LoadAsyncLiveSkill());
				list.Add(LoadAsyncLiveSkillEffect());
				list.Add(LoadAsyncLiveStageVideo());
				list.Add(LoadAsyncLiveStartCharacterVoice());
				list.Add(LoadAsyncLoadingComics());
				list.Add(LoadAsyncLoadingTips());
				list.Add(LoadAsyncMemberCard());
				list.Add(LoadAsyncMemberCardAwake());
				list.Add(LoadAsyncMemberCardLevel());
				list.Add(LoadAsyncMemberCardLevelLimit());
				list.Add(LoadAsyncMemberCardRank());
				list.Add(LoadAsyncOptionDefault());
				list.Add(LoadAsyncOptionPresetDefault());
				list.Add(LoadAsyncOptionRange());
				list.Add(LoadAsyncParameter());
				list.Add(LoadAsyncSkillCondition());
				list.Add(LoadAsyncSkillConditionSet());
				list.Add(LoadAsyncSkillCumulativeCondition());
				list.Add(LoadAsyncSkillEffectSetting());
				list.Add(LoadAsyncSkillTarget());
				list.Add(LoadAsyncSupportCard());
				list.Add(LoadAsyncSupportCardLevel());
				list.Add(LoadAsyncSupportCardRank());
				list.Add(LoadAsyncSupportSkill());
				list.Add(LoadAsyncSupportSkillEffect());
				list.Add(LoadAsyncTag());
				return list;
			}
		}

		public MasterArenaLeague GetArenaLeague(long id)
		{
			MasterArenaLeagueBox allMasterArenaLeague = _allMasterArenaLeague;
			if (allMasterArenaLeague != null)
			{
				if (allMasterArenaLeague.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterArenaLeague : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterArenaLeague : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncArenaLeague()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncArenaLeagueInternal, true, default(CancellationToken));
			Boxes[typeof(MasterArenaLeagueBox)] = _allMasterArenaLeague;
		}

		private void LoadSyncArenaLeagueInternal()
		{
			_allMasterArenaLeague = MasterArenaLeagueBox.Load();
		}

		private void LoadSyncArenaLeague()
		{
			_allMasterArenaLeague = MasterArenaLeagueBox.Load();
			Boxes[typeof(MasterArenaLeagueBox)] = _allMasterArenaLeague;
		}

		private void UnloadArenaLeague()
		{
			_allMasterArenaLeague?.Unload();
			_allMasterArenaLeague = null;
			if (Boxes.ContainsKey(typeof(MasterArenaLeagueBox)))
			{
				Boxes.Remove(typeof(MasterArenaLeagueBox));
			}
		}

		public MasterArenaLeagueRegulation GetArenaLeagueRegulation(long id)
		{
			MasterArenaLeagueRegulationBox allMasterArenaLeagueRegulation = _allMasterArenaLeagueRegulation;
			if (allMasterArenaLeagueRegulation != null)
			{
				if (allMasterArenaLeagueRegulation.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterArenaLeagueRegulation : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterArenaLeagueRegulation : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncArenaLeagueRegulation()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncArenaLeagueRegulationInternal, true, default(CancellationToken));
			Boxes[typeof(MasterArenaLeagueRegulationBox)] = _allMasterArenaLeagueRegulation;
		}

		private void LoadSyncArenaLeagueRegulationInternal()
		{
			_allMasterArenaLeagueRegulation = MasterArenaLeagueRegulationBox.Load();
		}

		private void LoadSyncArenaLeagueRegulation()
		{
			_allMasterArenaLeagueRegulation = MasterArenaLeagueRegulationBox.Load();
			Boxes[typeof(MasterArenaLeagueRegulationBox)] = _allMasterArenaLeagueRegulation;
		}

		private void UnloadArenaLeagueRegulation()
		{
			_allMasterArenaLeagueRegulation?.Unload();
			_allMasterArenaLeagueRegulation = null;
			if (Boxes.ContainsKey(typeof(MasterArenaLeagueRegulationBox)))
			{
				Boxes.Remove(typeof(MasterArenaLeagueRegulationBox));
			}
		}

		public MasterBand GetBand(long id)
		{
			MasterBandBox allMasterBand = _allMasterBand;
			if (allMasterBand != null)
			{
				if (allMasterBand.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterBand : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterBand : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncBand()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncBandInternal, true, default(CancellationToken));
			Boxes[typeof(MasterBandBox)] = _allMasterBand;
		}

		private void LoadSyncBandInternal()
		{
			_allMasterBand = MasterBandBox.Load();
		}

		private void LoadSyncBand()
		{
			_allMasterBand = MasterBandBox.Load();
			Boxes[typeof(MasterBandBox)] = _allMasterBand;
		}

		private void UnloadBand()
		{
			_allMasterBand?.Unload();
			_allMasterBand = null;
			if (Boxes.ContainsKey(typeof(MasterBandBox)))
			{
				Boxes.Remove(typeof(MasterBandBox));
			}
		}

		public override void Unload()
		{
			UnloadArenaLeague();
			UnloadArenaLeagueRegulation();
			UnloadBand();
			UnloadCharacter();
			UnloadCharacterCostume();
			UnloadCharacterCostumeGroup();
			UnloadCharacterRank();
			UnloadCharacterTotalRank();
			UnloadCharacterVoice();
			UnloadGekisouSkill();
			UnloadGekisouSkillEffect();
			UnloadGekisouSupportSkill();
			UnloadGekisouSupportSkillEffect();
			UnloadLeaderSkill();
			UnloadLeaderSkillEffect();
			UnloadLiveCharacter();
			UnloadLiveCharacterOption();
			UnloadLiveComboScoreBonus();
			UnloadLiveDialogueCommon();
			UnloadLiveDialogueFixedPair();
			UnloadLiveGekisouLuckBasePoint();
			UnloadLiveGekisouLuckBonusLot();
			UnloadLiveGekisouRankingScoreBonus();
			UnloadLiveGekisouVoice();
			UnloadLiveHaptic();
			UnloadLiveHapticRecipe();
			UnloadLiveJudgementAreaOffset();
			UnloadLiveJudgementParameter();
			UnloadLiveJudgementTiming();
			UnloadLiveLaneSkin();
			UnloadLiveMusic();
			UnloadLiveMusicLightColor();
			UnloadLiveMusicPenLightColor();
			UnloadLiveMusicScore();
			UnloadLiveNoteEffectSkin();
			UnloadLiveNoteParameter();
			UnloadLiveNoteSe();
			UnloadLiveNoteSeGroup();
			UnloadLiveNoteSkin();
			UnloadLiveQualitySettings();
			UnloadLiveScoreRank();
			UnloadLiveSe();
			UnloadLiveSettings();
			UnloadLiveSkill();
			UnloadLiveSkillEffect();
			UnloadLiveStageVideo();
			UnloadLiveStartCharacterVoice();
			UnloadLoadingComics();
			UnloadLoadingTips();
			UnloadMemberCard();
			UnloadMemberCardAwake();
			UnloadMemberCardLevel();
			UnloadMemberCardLevelLimit();
			UnloadMemberCardRank();
			UnloadOptionDefault();
			UnloadOptionPresetDefault();
			UnloadOptionRange();
			UnloadParameter();
			UnloadSkillCondition();
			UnloadSkillConditionSet();
			UnloadSkillCumulativeCondition();
			UnloadSkillEffectSetting();
			UnloadSkillTarget();
			UnloadSupportCard();
			UnloadSupportCardLevel();
			UnloadSupportCardRank();
			UnloadSupportSkill();
			UnloadSupportSkillEffect();
			UnloadTag();
		}

		public MasterCharacter GetCharacter(long id)
		{
			MasterCharacterBox allMasterCharacter = _allMasterCharacter;
			if (allMasterCharacter != null)
			{
				if (allMasterCharacter.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterCharacter : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterCharacter : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncCharacter()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncCharacterInternal, true, default(CancellationToken));
			Boxes[typeof(MasterCharacterBox)] = _allMasterCharacter;
		}

		private void LoadSyncCharacterInternal()
		{
			_allMasterCharacter = MasterCharacterBox.Load();
		}

		private void LoadSyncCharacter()
		{
			LoadSyncCharacterInternal();
			Boxes[typeof(MasterCharacterBox)] = _allMasterCharacter;
		}

		private void UnloadCharacter()
		{
			_allMasterCharacter?.Unload();
			_allMasterCharacter = null;
			if (Boxes.ContainsKey(typeof(MasterCharacterBox)))
			{
				Boxes.Remove(typeof(MasterCharacterBox));
			}
		}

		public MasterCharacterCostume GetCharacterCostume(long id)
		{
			MasterCharacterCostumeBox allMasterCharacterCostume = _allMasterCharacterCostume;
			if (allMasterCharacterCostume != null)
			{
				if (allMasterCharacterCostume.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterCharacterCostume : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterCharacterCostume : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncCharacterCostume()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncCharacterCostumeInternal, true, default(CancellationToken));
			Boxes[typeof(MasterCharacterCostumeBox)] = _allMasterCharacterCostume;
		}

		private void LoadSyncCharacterCostumeInternal()
		{
			_allMasterCharacterCostume = MasterCharacterCostumeBox.Load();
		}

		private void LoadSyncCharacterCostume()
		{
			_allMasterCharacterCostume = MasterCharacterCostumeBox.Load();
			Boxes[typeof(MasterCharacterCostumeBox)] = _allMasterCharacterCostume;
		}

		private void UnloadCharacterCostume()
		{
			_allMasterCharacterCostume?.Unload();
			_allMasterCharacterCostume = null;
			if (Boxes.ContainsKey(typeof(MasterCharacterCostumeBox)))
			{
				Boxes.Remove(typeof(MasterCharacterCostumeBox));
			}
		}

		private async UniTask LoadAsyncCharacterCostumeGroup()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncCharacterCostumeGroupInternal, true, default(CancellationToken));
			Boxes[typeof(MasterCharacterCostumeGroupBox)] = _allMasterCharacterCostumeGroup;
		}

		private void LoadSyncCharacterCostumeGroupInternal()
		{
			_allMasterCharacterCostumeGroup = MasterCharacterCostumeGroupBox.Load();
		}

		private void LoadSyncCharacterCostumeGroup()
		{
			_allMasterCharacterCostumeGroup = MasterCharacterCostumeGroupBox.Load();
			Boxes[typeof(MasterCharacterCostumeGroupBox)] = _allMasterCharacterCostumeGroup;
		}

		private void UnloadCharacterCostumeGroup()
		{
			_allMasterCharacterCostumeGroup?.Unload();
			_allMasterCharacterCostumeGroup = null;
			if (Boxes.ContainsKey(typeof(MasterCharacterCostumeGroupBox)))
			{
				Boxes.Remove(typeof(MasterCharacterCostumeGroupBox));
			}
		}

		private async UniTask LoadAsyncCharacterRank()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncCharacterRankInternal, true, default(CancellationToken));
			Boxes[typeof(MasterCharacterRankBox)] = _allMasterCharacterRank;
		}

		private void LoadSyncCharacterRankInternal()
		{
			_allMasterCharacterRank = MasterCharacterRankBox.Load();
		}

		private void LoadSyncCharacterRank()
		{
			_allMasterCharacterRank = MasterCharacterRankBox.Load();
			Boxes[typeof(MasterCharacterRankBox)] = _allMasterCharacterRank;
		}

		private void UnloadCharacterRank()
		{
			_allMasterCharacterRank?.Unload();
			_allMasterCharacterRank = null;
			if (Boxes.ContainsKey(typeof(MasterCharacterRankBox)))
			{
				Boxes.Remove(typeof(MasterCharacterRankBox));
			}
		}

		private async UniTask LoadAsyncCharacterTotalRank()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncCharacterTotalRankInternal, true, default(CancellationToken));
			Boxes[typeof(MasterCharacterTotalRankBox)] = _allMasterCharacterTotalRank;
		}

		private void LoadSyncCharacterTotalRankInternal()
		{
			_allMasterCharacterTotalRank = MasterCharacterTotalRankBox.Load();
		}

		private void LoadSyncCharacterTotalRank()
		{
			_allMasterCharacterTotalRank = MasterCharacterTotalRankBox.Load();
			Boxes[typeof(MasterCharacterTotalRankBox)] = _allMasterCharacterTotalRank;
		}

		private void UnloadCharacterTotalRank()
		{
			_allMasterCharacterTotalRank?.Unload();
			_allMasterCharacterTotalRank = null;
			if (Boxes.ContainsKey(typeof(MasterCharacterTotalRankBox)))
			{
				Boxes.Remove(typeof(MasterCharacterTotalRankBox));
			}
		}

		public MasterCharacterVoice GetCharacterVoice(long id)
		{
			MasterCharacterVoiceBox allMasterCharacterVoice = _allMasterCharacterVoice;
			if (allMasterCharacterVoice != null)
			{
				if (allMasterCharacterVoice.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterCharacterVoice : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterCharacterVoice : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllCharacterVoiceIDs()
		{
			MasterCharacterVoiceBox allMasterCharacterVoice = _allMasterCharacterVoice;
			if (allMasterCharacterVoice != null)
			{
				return allMasterCharacterVoice.GetAllIDs();
			}
			Debug.LogError("MasterCharacterVoice : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncCharacterVoice()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncCharacterVoiceInternal, true, default(CancellationToken));
			Boxes[typeof(MasterCharacterVoiceBox)] = _allMasterCharacterVoice;
		}

		private void LoadSyncCharacterVoiceInternal()
		{
			_allMasterCharacterVoice = MasterCharacterVoiceBox.Load();
		}

		private void LoadSyncCharacterVoice()
		{
			_allMasterCharacterVoice = MasterCharacterVoiceBox.Load();
			Boxes[typeof(MasterCharacterVoiceBox)] = _allMasterCharacterVoice;
		}

		private void UnloadCharacterVoice()
		{
			_allMasterCharacterVoice?.Unload();
			_allMasterCharacterVoice = null;
			if (Boxes.ContainsKey(typeof(MasterCharacterVoiceBox)))
			{
				Boxes.Remove(typeof(MasterCharacterVoiceBox));
			}
		}

		public MasterGekisouSkill GetGekisouSkill(long id)
		{
			MasterGekisouSkillBox allMasterGekisouSkill = _allMasterGekisouSkill;
			if (allMasterGekisouSkill != null)
			{
				if (allMasterGekisouSkill.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterGekisouSkill : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterGekisouSkill : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncGekisouSkill()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncGekisouSkillInternal, true, default(CancellationToken));
			Boxes[typeof(MasterGekisouSkillBox)] = _allMasterGekisouSkill;
		}

		private void LoadSyncGekisouSkillInternal()
		{
			_allMasterGekisouSkill = MasterGekisouSkillBox.Load();
		}

		private void LoadSyncGekisouSkill()
		{
			_allMasterGekisouSkill = MasterGekisouSkillBox.Load();
			Boxes[typeof(MasterGekisouSkillBox)] = _allMasterGekisouSkill;
		}

		private void UnloadGekisouSkill()
		{
			_allMasterGekisouSkill?.Unload();
			_allMasterGekisouSkill = null;
			if (Boxes.ContainsKey(typeof(MasterGekisouSkillBox)))
			{
				Boxes.Remove(typeof(MasterGekisouSkillBox));
			}
		}

		private async UniTask LoadAsyncGekisouSkillEffect()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncGekisouSkillEffectInternal, true, default(CancellationToken));
			Boxes[typeof(MasterGekisouSkillEffectBox)] = _allMasterGekisouSkillEffect;
		}

		private void LoadSyncGekisouSkillEffectInternal()
		{
			_allMasterGekisouSkillEffect = MasterGekisouSkillEffectBox.Load();
		}

		private void LoadSyncGekisouSkillEffect()
		{
			_allMasterGekisouSkillEffect = MasterGekisouSkillEffectBox.Load();
			Boxes[typeof(MasterGekisouSkillEffectBox)] = _allMasterGekisouSkillEffect;
		}

		private void UnloadGekisouSkillEffect()
		{
			_allMasterGekisouSkillEffect?.Unload();
			_allMasterGekisouSkillEffect = null;
			if (Boxes.ContainsKey(typeof(MasterGekisouSkillEffectBox)))
			{
				Boxes.Remove(typeof(MasterGekisouSkillEffectBox));
			}
		}

		public MasterGekisouSupportSkill GetGekisouSupportSkill(long id)
		{
			MasterGekisouSupportSkillBox allMasterGekisouSupportSkill = _allMasterGekisouSupportSkill;
			if (allMasterGekisouSupportSkill != null)
			{
				if (allMasterGekisouSupportSkill.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterGekisouSupportSkill : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterGekisouSupportSkill : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncGekisouSupportSkill()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncGekisouSupportSkillInternal, true, default(CancellationToken));
			Boxes[typeof(MasterGekisouSupportSkillBox)] = _allMasterGekisouSupportSkill;
		}

		private void LoadSyncGekisouSupportSkillInternal()
		{
			_allMasterGekisouSupportSkill = MasterGekisouSupportSkillBox.Load();
		}

		private void LoadSyncGekisouSupportSkill()
		{
			_allMasterGekisouSupportSkill = MasterGekisouSupportSkillBox.Load();
			Boxes[typeof(MasterGekisouSupportSkillBox)] = _allMasterGekisouSupportSkill;
		}

		private void UnloadGekisouSupportSkill()
		{
			_allMasterGekisouSupportSkill?.Unload();
			_allMasterGekisouSupportSkill = null;
			if (Boxes.ContainsKey(typeof(MasterGekisouSupportSkillBox)))
			{
				Boxes.Remove(typeof(MasterGekisouSupportSkillBox));
			}
		}

		private async UniTask LoadAsyncGekisouSupportSkillEffect()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncGekisouSupportSkillEffectInternal, true, default(CancellationToken));
			Boxes[typeof(MasterGekisouSupportSkillEffectBox)] = _allMasterGekisouSupportSkillEffect;
		}

		private void LoadSyncGekisouSupportSkillEffectInternal()
		{
			_allMasterGekisouSupportSkillEffect = MasterGekisouSupportSkillEffectBox.Load();
		}

		private void LoadSyncGekisouSupportSkillEffect()
		{
			_allMasterGekisouSupportSkillEffect = MasterGekisouSupportSkillEffectBox.Load();
			Boxes[typeof(MasterGekisouSupportSkillEffectBox)] = _allMasterGekisouSupportSkillEffect;
		}

		private void UnloadGekisouSupportSkillEffect()
		{
			_allMasterGekisouSupportSkillEffect?.Unload();
			_allMasterGekisouSupportSkillEffect = null;
			if (Boxes.ContainsKey(typeof(MasterGekisouSupportSkillEffectBox)))
			{
				Boxes.Remove(typeof(MasterGekisouSupportSkillEffectBox));
			}
		}

		public MasterLeaderSkill GetLeaderSkill(long id)
		{
			MasterLeaderSkillBox allMasterLeaderSkill = _allMasterLeaderSkill;
			if (allMasterLeaderSkill != null)
			{
				if (allMasterLeaderSkill.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLeaderSkill : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLeaderSkill : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLeaderSkill()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLeaderSkillInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLeaderSkillBox)] = _allMasterLeaderSkill;
		}

		private void LoadSyncLeaderSkillInternal()
		{
			_allMasterLeaderSkill = MasterLeaderSkillBox.Load();
		}

		private void LoadSyncLeaderSkill()
		{
			_allMasterLeaderSkill = MasterLeaderSkillBox.Load();
			Boxes[typeof(MasterLeaderSkillBox)] = _allMasterLeaderSkill;
		}

		private void UnloadLeaderSkill()
		{
			_allMasterLeaderSkill?.Unload();
			_allMasterLeaderSkill = null;
			if (Boxes.ContainsKey(typeof(MasterLeaderSkillBox)))
			{
				Boxes.Remove(typeof(MasterLeaderSkillBox));
			}
		}

		private async UniTask LoadAsyncLeaderSkillEffect()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLeaderSkillEffectInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLeaderSkillEffectBox)] = _allMasterLeaderSkillEffect;
		}

		private void LoadSyncLeaderSkillEffectInternal()
		{
			_allMasterLeaderSkillEffect = MasterLeaderSkillEffectBox.Load();
		}

		private void LoadSyncLeaderSkillEffect()
		{
			_allMasterLeaderSkillEffect = MasterLeaderSkillEffectBox.Load();
			Boxes[typeof(MasterLeaderSkillEffectBox)] = _allMasterLeaderSkillEffect;
		}

		private void UnloadLeaderSkillEffect()
		{
			_allMasterLeaderSkillEffect?.Unload();
			_allMasterLeaderSkillEffect = null;
			if (Boxes.ContainsKey(typeof(MasterLeaderSkillEffectBox)))
			{
				Boxes.Remove(typeof(MasterLeaderSkillEffectBox));
			}
		}

		public MasterLiveCharacter GetLiveCharacter(long id)
		{
			MasterLiveCharacterBox allMasterLiveCharacter = _allMasterLiveCharacter;
			if (allMasterLiveCharacter != null)
			{
				if (allMasterLiveCharacter.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveCharacter : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveCharacter : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllLiveCharacterIDs()
		{
			MasterLiveCharacterBox allMasterLiveCharacter = _allMasterLiveCharacter;
			if (allMasterLiveCharacter != null)
			{
				return allMasterLiveCharacter.GetAllIDs();
			}
			Debug.LogError("MasterLiveCharacter : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveCharacter()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveCharacterInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveCharacterBox)] = _allMasterLiveCharacter;
		}

		private void LoadSyncLiveCharacterInternal()
		{
			_allMasterLiveCharacter = MasterLiveCharacterBox.Load();
		}

		private void LoadSyncLiveCharacter()
		{
			_allMasterLiveCharacter = MasterLiveCharacterBox.Load();
			Boxes[typeof(MasterLiveCharacterBox)] = _allMasterLiveCharacter;
		}

		private void UnloadLiveCharacter()
		{
			_allMasterLiveCharacter?.Unload();
			_allMasterLiveCharacter = null;
			if (Boxes.ContainsKey(typeof(MasterLiveCharacterBox)))
			{
				Boxes.Remove(typeof(MasterLiveCharacterBox));
			}
		}

		public MasterLiveCharacterOption GetLiveCharacterOption(long id)
		{
			MasterLiveCharacterOptionBox allMasterLiveCharacterOption = _allMasterLiveCharacterOption;
			if (allMasterLiveCharacterOption != null)
			{
				if (allMasterLiveCharacterOption.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveCharacterOption : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveCharacterOption : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveCharacterOption()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveCharacterOptionInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveCharacterOptionBox)] = _allMasterLiveCharacterOption;
		}

		private void LoadSyncLiveCharacterOptionInternal()
		{
			_allMasterLiveCharacterOption = MasterLiveCharacterOptionBox.Load();
		}

		private void LoadSyncLiveCharacterOption()
		{
			_allMasterLiveCharacterOption = MasterLiveCharacterOptionBox.Load();
			Boxes[typeof(MasterLiveCharacterOptionBox)] = _allMasterLiveCharacterOption;
		}

		private void UnloadLiveCharacterOption()
		{
			_allMasterLiveCharacterOption?.Unload();
			_allMasterLiveCharacterOption = null;
			if (Boxes.ContainsKey(typeof(MasterLiveCharacterOptionBox)))
			{
				Boxes.Remove(typeof(MasterLiveCharacterOptionBox));
			}
		}

		private async UniTask LoadAsyncLiveComboScoreBonus()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveComboScoreBonusInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveComboScoreBonusBox)] = _allMasterLiveComboScoreBonus;
		}

		private void LoadSyncLiveComboScoreBonusInternal()
		{
			_allMasterLiveComboScoreBonus = MasterLiveComboScoreBonusBox.Load();
		}

		private void LoadSyncLiveComboScoreBonus()
		{
			_allMasterLiveComboScoreBonus = MasterLiveComboScoreBonusBox.Load();
			Boxes[typeof(MasterLiveComboScoreBonusBox)] = _allMasterLiveComboScoreBonus;
		}

		private void UnloadLiveComboScoreBonus()
		{
			_allMasterLiveComboScoreBonus?.Unload();
			_allMasterLiveComboScoreBonus = null;
			if (Boxes.ContainsKey(typeof(MasterLiveComboScoreBonusBox)))
			{
				Boxes.Remove(typeof(MasterLiveComboScoreBonusBox));
			}
		}

		public MasterLiveDialogueCommon GetLiveDialogueCommon(long id)
		{
			MasterLiveDialogueCommonBox allMasterLiveDialogueCommon = _allMasterLiveDialogueCommon;
			if (allMasterLiveDialogueCommon != null)
			{
				if (allMasterLiveDialogueCommon.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveDialogueCommon : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveDialogueCommon : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllLiveDialogueCommonIDs()
		{
			MasterLiveDialogueCommonBox allMasterLiveDialogueCommon = _allMasterLiveDialogueCommon;
			if (allMasterLiveDialogueCommon != null)
			{
				return allMasterLiveDialogueCommon.GetAllIDs();
			}
			Debug.LogError("MasterLiveDialogueCommon : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveDialogueCommon()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveDialogueCommonInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveDialogueCommonBox)] = _allMasterLiveDialogueCommon;
		}

		private void LoadSyncLiveDialogueCommonInternal()
		{
			_allMasterLiveDialogueCommon = MasterLiveDialogueCommonBox.Load();
		}

		private void LoadSyncLiveDialogueCommon()
		{
			_allMasterLiveDialogueCommon = MasterLiveDialogueCommonBox.Load();
			Boxes[typeof(MasterLiveDialogueCommonBox)] = _allMasterLiveDialogueCommon;
		}

		private void UnloadLiveDialogueCommon()
		{
			_allMasterLiveDialogueCommon?.Unload();
			_allMasterLiveDialogueCommon = null;
			if (Boxes.ContainsKey(typeof(MasterLiveDialogueCommonBox)))
			{
				Boxes.Remove(typeof(MasterLiveDialogueCommonBox));
			}
		}

		public MasterLiveDialogueFixedPair GetLiveDialogueFixedPair(long id)
		{
			MasterLiveDialogueFixedPairBox allMasterLiveDialogueFixedPair = _allMasterLiveDialogueFixedPair;
			if (allMasterLiveDialogueFixedPair != null)
			{
				if (allMasterLiveDialogueFixedPair.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveDialogueFixedPair : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveDialogueFixedPair : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllLiveDialogueFixedPairIDs()
		{
			MasterLiveDialogueFixedPairBox allMasterLiveDialogueFixedPair = _allMasterLiveDialogueFixedPair;
			if (allMasterLiveDialogueFixedPair != null)
			{
				return allMasterLiveDialogueFixedPair.GetAllIDs();
			}
			Debug.LogError("MasterLiveDialogueFixedPair : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveDialogueFixedPair()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveDialogueFixedPairInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveDialogueFixedPairBox)] = _allMasterLiveDialogueFixedPair;
		}

		private void LoadSyncLiveDialogueFixedPairInternal()
		{
			_allMasterLiveDialogueFixedPair = MasterLiveDialogueFixedPairBox.Load();
		}

		private void LoadSyncLiveDialogueFixedPair()
		{
			_allMasterLiveDialogueFixedPair = MasterLiveDialogueFixedPairBox.Load();
			Boxes[typeof(MasterLiveDialogueFixedPairBox)] = _allMasterLiveDialogueFixedPair;
		}

		private void UnloadLiveDialogueFixedPair()
		{
			_allMasterLiveDialogueFixedPair?.Unload();
			_allMasterLiveDialogueFixedPair = null;
			if (Boxes.ContainsKey(typeof(MasterLiveDialogueFixedPairBox)))
			{
				Boxes.Remove(typeof(MasterLiveDialogueFixedPairBox));
			}
		}

		private async UniTask LoadAsyncLiveGekisouLuckBasePoint()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveGekisouLuckBasePointInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveGekisouLuckBasePointBox)] = _allMasterLiveGekisouLuckBasePoint;
		}

		private void LoadSyncLiveGekisouLuckBasePointInternal()
		{
			_allMasterLiveGekisouLuckBasePoint = MasterLiveGekisouLuckBasePointBox.Load();
		}

		private void LoadSyncLiveGekisouLuckBasePoint()
		{
			_allMasterLiveGekisouLuckBasePoint = MasterLiveGekisouLuckBasePointBox.Load();
			Boxes[typeof(MasterLiveGekisouLuckBasePointBox)] = _allMasterLiveGekisouLuckBasePoint;
		}

		private void UnloadLiveGekisouLuckBasePoint()
		{
			_allMasterLiveGekisouLuckBasePoint?.Unload();
			_allMasterLiveGekisouLuckBasePoint = null;
			if (Boxes.ContainsKey(typeof(MasterLiveGekisouLuckBasePointBox)))
			{
				Boxes.Remove(typeof(MasterLiveGekisouLuckBasePointBox));
			}
		}

		private async UniTask LoadAsyncLiveGekisouLuckBonusLot()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveGekisouLuckBonusLotInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveGekisouLuckBonusLotBox)] = _allMasterLiveGekisouLuckBonusLot;
		}

		private void LoadSyncLiveGekisouLuckBonusLotInternal()
		{
			_allMasterLiveGekisouLuckBonusLot = MasterLiveGekisouLuckBonusLotBox.Load();
		}

		private void LoadSyncLiveGekisouLuckBonusLot()
		{
			_allMasterLiveGekisouLuckBonusLot = MasterLiveGekisouLuckBonusLotBox.Load();
			Boxes[typeof(MasterLiveGekisouLuckBonusLotBox)] = _allMasterLiveGekisouLuckBonusLot;
		}

		private void UnloadLiveGekisouLuckBonusLot()
		{
			_allMasterLiveGekisouLuckBonusLot?.Unload();
			_allMasterLiveGekisouLuckBonusLot = null;
			if (Boxes.ContainsKey(typeof(MasterLiveGekisouLuckBonusLotBox)))
			{
				Boxes.Remove(typeof(MasterLiveGekisouLuckBonusLotBox));
			}
		}

		private async UniTask LoadAsyncLiveGekisouRankingScoreBonus()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveGekisouRankingScoreBonusInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveGekisouRankingScoreBonusBox)] = _allMasterLiveGekisouRankingScoreBonus;
		}

		private void LoadSyncLiveGekisouRankingScoreBonusInternal()
		{
			_allMasterLiveGekisouRankingScoreBonus = MasterLiveGekisouRankingScoreBonusBox.Load();
		}

		private void LoadSyncLiveGekisouRankingScoreBonus()
		{
			_allMasterLiveGekisouRankingScoreBonus = MasterLiveGekisouRankingScoreBonusBox.Load();
			Boxes[typeof(MasterLiveGekisouRankingScoreBonusBox)] = _allMasterLiveGekisouRankingScoreBonus;
		}

		private void UnloadLiveGekisouRankingScoreBonus()
		{
			_allMasterLiveGekisouRankingScoreBonus?.Unload();
			_allMasterLiveGekisouRankingScoreBonus = null;
			if (Boxes.ContainsKey(typeof(MasterLiveGekisouRankingScoreBonusBox)))
			{
				Boxes.Remove(typeof(MasterLiveGekisouRankingScoreBonusBox));
			}
		}

		private async UniTask LoadAsyncLiveGekisouVoice()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveGekisouVoiceInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveGekisouVoiceBox)] = _allMasterLiveGekisouVoice;
		}

		private void LoadSyncLiveGekisouVoiceInternal()
		{
			_allMasterLiveGekisouVoice = MasterLiveGekisouVoiceBox.Load();
		}

		private void LoadSyncLiveGekisouVoice()
		{
			LoadSyncLiveGekisouVoiceInternal();
			Boxes[typeof(MasterLiveGekisouVoiceBox)] = _allMasterLiveGekisouVoice;
		}

		private void UnloadLiveGekisouVoice()
		{
			_allMasterLiveGekisouVoice?.Unload();
			_allMasterLiveGekisouVoice = null;
			if (Boxes.ContainsKey(typeof(MasterLiveGekisouVoiceBox)))
			{
				Boxes.Remove(typeof(MasterLiveGekisouVoiceBox));
			}
		}

		public MasterLiveHaptic GetLiveHaptic(long id)
		{
			MasterLiveHapticBox allMasterLiveHaptic = _allMasterLiveHaptic;
			if (allMasterLiveHaptic != null)
			{
				if (allMasterLiveHaptic.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveHaptic : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveHaptic : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllLiveHapticIDs()
		{
			MasterLiveHapticBox allMasterLiveHaptic = _allMasterLiveHaptic;
			if (allMasterLiveHaptic != null)
			{
				return allMasterLiveHaptic.GetAllIDs();
			}
			Debug.LogError("MasterLiveHaptic : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveHaptic()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveHapticInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveHapticBox)] = _allMasterLiveHaptic;
		}

		private void LoadSyncLiveHapticInternal()
		{
			_allMasterLiveHaptic = MasterLiveHapticBox.Load();
		}

		private void LoadSyncLiveHaptic()
		{
			_allMasterLiveHaptic = MasterLiveHapticBox.Load();
			Boxes[typeof(MasterLiveHapticBox)] = _allMasterLiveHaptic;
		}

		private void UnloadLiveHaptic()
		{
			_allMasterLiveHaptic?.Unload();
			_allMasterLiveHaptic = null;
			if (Boxes.ContainsKey(typeof(MasterLiveHapticBox)))
			{
				Boxes.Remove(typeof(MasterLiveHapticBox));
			}
		}

		public MasterLiveHapticRecipe GetLiveHapticRecipe(long id)
		{
			MasterLiveHapticRecipeBox allMasterLiveHapticRecipe = _allMasterLiveHapticRecipe;
			if (allMasterLiveHapticRecipe != null)
			{
				if (allMasterLiveHapticRecipe.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveHapticRecipe : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveHapticRecipe : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveHapticRecipe()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveHapticRecipeInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveHapticRecipeBox)] = _allMasterLiveHapticRecipe;
		}

		private void LoadSyncLiveHapticRecipeInternal()
		{
			_allMasterLiveHapticRecipe = MasterLiveHapticRecipeBox.Load();
		}

		private void LoadSyncLiveHapticRecipe()
		{
			_allMasterLiveHapticRecipe = MasterLiveHapticRecipeBox.Load();
			Boxes[typeof(MasterLiveHapticRecipeBox)] = _allMasterLiveHapticRecipe;
		}

		private void UnloadLiveHapticRecipe()
		{
			_allMasterLiveHapticRecipe?.Unload();
			_allMasterLiveHapticRecipe = null;
			if (Boxes.ContainsKey(typeof(MasterLiveHapticRecipeBox)))
			{
				Boxes.Remove(typeof(MasterLiveHapticRecipeBox));
			}
		}

		public MasterLiveJudgementAreaOffset GetLiveJudgementAreaOffset(long id)
		{
			MasterLiveJudgementAreaOffsetBox allMasterLiveJudgementAreaOffset = _allMasterLiveJudgementAreaOffset;
			if (allMasterLiveJudgementAreaOffset != null)
			{
				if (allMasterLiveJudgementAreaOffset.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveJudgementAreaOffset : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveJudgementAreaOffset : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllLiveJudgementAreaOffsetIDs()
		{
			MasterLiveJudgementAreaOffsetBox allMasterLiveJudgementAreaOffset = _allMasterLiveJudgementAreaOffset;
			if (allMasterLiveJudgementAreaOffset != null)
			{
				return allMasterLiveJudgementAreaOffset.GetAllIDs();
			}
			Debug.LogError("MasterLiveJudgementAreaOffset : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveJudgementAreaOffset()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveJudgementAreaOffsetInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveJudgementAreaOffsetBox)] = _allMasterLiveJudgementAreaOffset;
		}

		private void LoadSyncLiveJudgementAreaOffsetInternal()
		{
			_allMasterLiveJudgementAreaOffset = MasterLiveJudgementAreaOffsetBox.Load();
		}

		private void LoadSyncLiveJudgementAreaOffset()
		{
			_allMasterLiveJudgementAreaOffset = MasterLiveJudgementAreaOffsetBox.Load();
			Boxes[typeof(MasterLiveJudgementAreaOffsetBox)] = _allMasterLiveJudgementAreaOffset;
		}

		private void UnloadLiveJudgementAreaOffset()
		{
			_allMasterLiveJudgementAreaOffset?.Unload();
			_allMasterLiveJudgementAreaOffset = null;
			if (Boxes.ContainsKey(typeof(MasterLiveJudgementAreaOffsetBox)))
			{
				Boxes.Remove(typeof(MasterLiveJudgementAreaOffsetBox));
			}
		}

		public MasterLiveJudgementParameter GetLiveJudgementParameter(long id)
		{
			MasterLiveJudgementParameterBox allMasterLiveJudgementParameter = _allMasterLiveJudgementParameter;
			if (allMasterLiveJudgementParameter != null)
			{
				if (allMasterLiveJudgementParameter.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveJudgementParameter : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveJudgementParameter : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllLiveJudgementParameterIDs()
		{
			MasterLiveJudgementParameterBox allMasterLiveJudgementParameter = _allMasterLiveJudgementParameter;
			if (allMasterLiveJudgementParameter != null)
			{
				return allMasterLiveJudgementParameter.GetAllIDs();
			}
			Debug.LogError("MasterLiveJudgementParameter : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveJudgementParameter()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveJudgementParameterInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveJudgementParameterBox)] = _allMasterLiveJudgementParameter;
		}

		private void LoadSyncLiveJudgementParameterInternal()
		{
			_allMasterLiveJudgementParameter = MasterLiveJudgementParameterBox.Load();
		}

		private void LoadSyncLiveJudgementParameter()
		{
			_allMasterLiveJudgementParameter = MasterLiveJudgementParameterBox.Load();
			Boxes[typeof(MasterLiveJudgementParameterBox)] = _allMasterLiveJudgementParameter;
		}

		private void UnloadLiveJudgementParameter()
		{
			_allMasterLiveJudgementParameter?.Unload();
			_allMasterLiveJudgementParameter = null;
			if (Boxes.ContainsKey(typeof(MasterLiveJudgementParameterBox)))
			{
				Boxes.Remove(typeof(MasterLiveJudgementParameterBox));
			}
		}

		public MasterLiveJudgementTiming GetLiveJudgementTiming(long id)
		{
			MasterLiveJudgementTimingBox allMasterLiveJudgementTiming = _allMasterLiveJudgementTiming;
			if (allMasterLiveJudgementTiming != null)
			{
				if (allMasterLiveJudgementTiming.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveJudgementTiming : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveJudgementTiming : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllLiveJudgementTimingIDs()
		{
			MasterLiveJudgementTimingBox allMasterLiveJudgementTiming = _allMasterLiveJudgementTiming;
			if (allMasterLiveJudgementTiming != null)
			{
				return allMasterLiveJudgementTiming.GetAllIDs();
			}
			Debug.LogError("MasterLiveJudgementTiming : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveJudgementTiming()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveJudgementTimingInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveJudgementTimingBox)] = _allMasterLiveJudgementTiming;
		}

		private void LoadSyncLiveJudgementTimingInternal()
		{
			_allMasterLiveJudgementTiming = MasterLiveJudgementTimingBox.Load();
		}

		private void LoadSyncLiveJudgementTiming()
		{
			_allMasterLiveJudgementTiming = MasterLiveJudgementTimingBox.Load();
			Boxes[typeof(MasterLiveJudgementTimingBox)] = _allMasterLiveJudgementTiming;
		}

		private void UnloadLiveJudgementTiming()
		{
			_allMasterLiveJudgementTiming?.Unload();
			_allMasterLiveJudgementTiming = null;
			if (Boxes.ContainsKey(typeof(MasterLiveJudgementTimingBox)))
			{
				Boxes.Remove(typeof(MasterLiveJudgementTimingBox));
			}
		}

		public MasterLiveLaneSkin GetLiveLaneSkin(long id)
		{
			MasterLiveLaneSkinBox allMasterLiveLaneSkin = _allMasterLiveLaneSkin;
			if (allMasterLiveLaneSkin != null)
			{
				if (allMasterLiveLaneSkin.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveLaneSkin : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveLaneSkin : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllLiveLaneSkinIDs()
		{
			MasterLiveLaneSkinBox allMasterLiveLaneSkin = _allMasterLiveLaneSkin;
			if (allMasterLiveLaneSkin != null)
			{
				return allMasterLiveLaneSkin.GetAllIDs();
			}
			Debug.LogError("MasterLiveLaneSkin : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveLaneSkin()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveLaneSkinInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveLaneSkinBox)] = _allMasterLiveLaneSkin;
		}

		private void LoadSyncLiveLaneSkinInternal()
		{
			_allMasterLiveLaneSkin = MasterLiveLaneSkinBox.Load();
		}

		private void LoadSyncLiveLaneSkin()
		{
			_allMasterLiveLaneSkin = MasterLiveLaneSkinBox.Load();
			Boxes[typeof(MasterLiveLaneSkinBox)] = _allMasterLiveLaneSkin;
		}

		private void UnloadLiveLaneSkin()
		{
			_allMasterLiveLaneSkin?.Unload();
			_allMasterLiveLaneSkin = null;
			if (Boxes.ContainsKey(typeof(MasterLiveLaneSkinBox)))
			{
				Boxes.Remove(typeof(MasterLiveLaneSkinBox));
			}
		}

		public MasterLiveMusic GetLiveMusic(long id)
		{
			MasterLiveMusicBox allMasterLiveMusic = _allMasterLiveMusic;
			if (allMasterLiveMusic != null)
			{
				if (allMasterLiveMusic.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveMusic : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveMusic : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveMusic()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveMusicInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveMusicBox)] = _allMasterLiveMusic;
		}

		private void LoadSyncLiveMusicInternal()
		{
			_allMasterLiveMusic = MasterLiveMusicBox.Load();
		}

		private void LoadSyncLiveMusic()
		{
			_allMasterLiveMusic = MasterLiveMusicBox.Load();
			Boxes[typeof(MasterLiveMusicBox)] = _allMasterLiveMusic;
		}

		private void UnloadLiveMusic()
		{
			_allMasterLiveMusic?.Unload();
			_allMasterLiveMusic = null;
			if (Boxes.ContainsKey(typeof(MasterLiveMusicBox)))
			{
				Boxes.Remove(typeof(MasterLiveMusicBox));
			}
		}

		public MasterLiveMusicLightColor GetLiveMusicLightColor(long id)
		{
			MasterLiveMusicLightColorBox allMasterLiveMusicLightColor = _allMasterLiveMusicLightColor;
			if (allMasterLiveMusicLightColor != null)
			{
				if (allMasterLiveMusicLightColor.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveMusicLightColor : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveMusicLightColor : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveMusicLightColor()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveMusicLightColorInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveMusicLightColorBox)] = _allMasterLiveMusicLightColor;
		}

		private void LoadSyncLiveMusicLightColorInternal()
		{
			_allMasterLiveMusicLightColor = MasterLiveMusicLightColorBox.Load();
		}

		private void LoadSyncLiveMusicLightColor()
		{
			_allMasterLiveMusicLightColor = MasterLiveMusicLightColorBox.Load();
			Boxes[typeof(MasterLiveMusicLightColorBox)] = _allMasterLiveMusicLightColor;
		}

		private void UnloadLiveMusicLightColor()
		{
			_allMasterLiveMusicLightColor?.Unload();
			_allMasterLiveMusicLightColor = null;
			if (Boxes.ContainsKey(typeof(MasterLiveMusicLightColorBox)))
			{
				Boxes.Remove(typeof(MasterLiveMusicLightColorBox));
			}
		}

		public MasterLiveMusicPenLightColor GetLiveMusicPenLightColor(long id)
		{
			MasterLiveMusicPenLightColorBox allMasterLiveMusicPenLightColor = _allMasterLiveMusicPenLightColor;
			if (allMasterLiveMusicPenLightColor != null)
			{
				if (allMasterLiveMusicPenLightColor.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveMusicPenLightColor : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveMusicPenLightColor : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllLiveMusicPenLightColorIDs()
		{
			MasterLiveMusicPenLightColorBox allMasterLiveMusicPenLightColor = _allMasterLiveMusicPenLightColor;
			if (allMasterLiveMusicPenLightColor != null)
			{
				return allMasterLiveMusicPenLightColor.GetAllIDs();
			}
			Debug.LogError("MasterLiveMusicPenLightColor : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveMusicPenLightColor()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveMusicPenLightColorInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveMusicPenLightColorBox)] = _allMasterLiveMusicPenLightColor;
		}

		private void LoadSyncLiveMusicPenLightColorInternal()
		{
			_allMasterLiveMusicPenLightColor = MasterLiveMusicPenLightColorBox.Load();
		}

		private void LoadSyncLiveMusicPenLightColor()
		{
			_allMasterLiveMusicPenLightColor = MasterLiveMusicPenLightColorBox.Load();
			Boxes[typeof(MasterLiveMusicPenLightColorBox)] = _allMasterLiveMusicPenLightColor;
		}

		private void UnloadLiveMusicPenLightColor()
		{
			_allMasterLiveMusicPenLightColor?.Unload();
			_allMasterLiveMusicPenLightColor = null;
			if (Boxes.ContainsKey(typeof(MasterLiveMusicPenLightColorBox)))
			{
				Boxes.Remove(typeof(MasterLiveMusicPenLightColorBox));
			}
		}

		public MasterLiveMusicScore GetLiveMusicScore(long id)
		{
			MasterLiveMusicScoreBox allMasterLiveMusicScore = _allMasterLiveMusicScore;
			if (allMasterLiveMusicScore != null)
			{
				if (allMasterLiveMusicScore.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveMusicScore : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveMusicScore : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveMusicScore()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveMusicScoreInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveMusicScoreBox)] = _allMasterLiveMusicScore;
		}

		private void LoadSyncLiveMusicScoreInternal()
		{
			_allMasterLiveMusicScore = MasterLiveMusicScoreBox.Load();
		}

		private void LoadSyncLiveMusicScore()
		{
			_allMasterLiveMusicScore = MasterLiveMusicScoreBox.Load();
			Boxes[typeof(MasterLiveMusicScoreBox)] = _allMasterLiveMusicScore;
		}

		private void UnloadLiveMusicScore()
		{
			_allMasterLiveMusicScore?.Unload();
			_allMasterLiveMusicScore = null;
			if (Boxes.ContainsKey(typeof(MasterLiveMusicScoreBox)))
			{
				Boxes.Remove(typeof(MasterLiveMusicScoreBox));
			}
		}

		public MasterLiveNoteEffectSkin GetLiveNoteEffectSkin(long id)
		{
			MasterLiveNoteEffectSkinBox allMasterLiveNoteEffectSkin = _allMasterLiveNoteEffectSkin;
			if (allMasterLiveNoteEffectSkin != null)
			{
				if (allMasterLiveNoteEffectSkin.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveNoteEffectSkin : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveNoteEffectSkin : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllLiveNoteEffectSkinIDs()
		{
			MasterLiveNoteEffectSkinBox allMasterLiveNoteEffectSkin = _allMasterLiveNoteEffectSkin;
			if (allMasterLiveNoteEffectSkin != null)
			{
				return allMasterLiveNoteEffectSkin.GetAllIDs();
			}
			Debug.LogError("MasterLiveNoteEffectSkin : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveNoteEffectSkin()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveNoteEffectSkinInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveNoteEffectSkinBox)] = _allMasterLiveNoteEffectSkin;
		}

		private void LoadSyncLiveNoteEffectSkinInternal()
		{
			_allMasterLiveNoteEffectSkin = MasterLiveNoteEffectSkinBox.Load();
		}

		private void LoadSyncLiveNoteEffectSkin()
		{
			_allMasterLiveNoteEffectSkin = MasterLiveNoteEffectSkinBox.Load();
			Boxes[typeof(MasterLiveNoteEffectSkinBox)] = _allMasterLiveNoteEffectSkin;
		}

		private void UnloadLiveNoteEffectSkin()
		{
			_allMasterLiveNoteEffectSkin?.Unload();
			_allMasterLiveNoteEffectSkin = null;
			if (Boxes.ContainsKey(typeof(MasterLiveNoteEffectSkinBox)))
			{
				Boxes.Remove(typeof(MasterLiveNoteEffectSkinBox));
			}
		}

		public MasterLiveNoteParameter GetLiveNoteParameter(long id)
		{
			MasterLiveNoteParameterBox allMasterLiveNoteParameter = _allMasterLiveNoteParameter;
			if (allMasterLiveNoteParameter != null)
			{
				if (allMasterLiveNoteParameter.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveNoteParameter : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveNoteParameter : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllLiveNoteParameterIDs()
		{
			MasterLiveNoteParameterBox allMasterLiveNoteParameter = _allMasterLiveNoteParameter;
			if (allMasterLiveNoteParameter != null)
			{
				return allMasterLiveNoteParameter.GetAllIDs();
			}
			Debug.LogError("MasterLiveNoteParameter : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveNoteParameter()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveNoteParameterInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveNoteParameterBox)] = _allMasterLiveNoteParameter;
		}

		private void LoadSyncLiveNoteParameterInternal()
		{
			_allMasterLiveNoteParameter = MasterLiveNoteParameterBox.Load();
		}

		private void LoadSyncLiveNoteParameter()
		{
			_allMasterLiveNoteParameter = MasterLiveNoteParameterBox.Load();
			Boxes[typeof(MasterLiveNoteParameterBox)] = _allMasterLiveNoteParameter;
		}

		private void UnloadLiveNoteParameter()
		{
			_allMasterLiveNoteParameter?.Unload();
			_allMasterLiveNoteParameter = null;
			if (Boxes.ContainsKey(typeof(MasterLiveNoteParameterBox)))
			{
				Boxes.Remove(typeof(MasterLiveNoteParameterBox));
			}
		}

		public MasterLiveNoteSe GetLiveNoteSe(long id)
		{
			MasterLiveNoteSeBox allMasterLiveNoteSe = _allMasterLiveNoteSe;
			if (allMasterLiveNoteSe != null)
			{
				if (allMasterLiveNoteSe.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveNoteSe : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveNoteSe : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllLiveNoteSeIDs()
		{
			MasterLiveNoteSeBox allMasterLiveNoteSe = _allMasterLiveNoteSe;
			if (allMasterLiveNoteSe != null)
			{
				return allMasterLiveNoteSe.GetAllIDs();
			}
			Debug.LogError("MasterLiveNoteSe : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveNoteSe()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveNoteSeInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveNoteSeBox)] = _allMasterLiveNoteSe;
		}

		private void LoadSyncLiveNoteSeInternal()
		{
			_allMasterLiveNoteSe = MasterLiveNoteSeBox.Load();
		}

		private void LoadSyncLiveNoteSe()
		{
			_allMasterLiveNoteSe = MasterLiveNoteSeBox.Load();
			Boxes[typeof(MasterLiveNoteSeBox)] = _allMasterLiveNoteSe;
		}

		private void UnloadLiveNoteSe()
		{
			_allMasterLiveNoteSe?.Unload();
			_allMasterLiveNoteSe = null;
			if (Boxes.ContainsKey(typeof(MasterLiveNoteSeBox)))
			{
				Boxes.Remove(typeof(MasterLiveNoteSeBox));
			}
		}

		public MasterLiveNoteSeGroup GetLiveNoteSeGroup(long id)
		{
			MasterLiveNoteSeGroupBox allMasterLiveNoteSeGroup = _allMasterLiveNoteSeGroup;
			if (allMasterLiveNoteSeGroup != null)
			{
				if (allMasterLiveNoteSeGroup.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveNoteSeGroup : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveNoteSeGroup : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllLiveNoteSeGroupIDs()
		{
			MasterLiveNoteSeGroupBox allMasterLiveNoteSeGroup = _allMasterLiveNoteSeGroup;
			if (allMasterLiveNoteSeGroup != null)
			{
				return allMasterLiveNoteSeGroup.GetAllIDs();
			}
			Debug.LogError("MasterLiveNoteSeGroup : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveNoteSeGroup()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveNoteSeGroupInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveNoteSeGroupBox)] = _allMasterLiveNoteSeGroup;
		}

		private void LoadSyncLiveNoteSeGroupInternal()
		{
			_allMasterLiveNoteSeGroup = MasterLiveNoteSeGroupBox.Load();
		}

		private void LoadSyncLiveNoteSeGroup()
		{
			_allMasterLiveNoteSeGroup = MasterLiveNoteSeGroupBox.Load();
			Boxes[typeof(MasterLiveNoteSeGroupBox)] = _allMasterLiveNoteSeGroup;
		}

		private void UnloadLiveNoteSeGroup()
		{
			_allMasterLiveNoteSeGroup?.Unload();
			_allMasterLiveNoteSeGroup = null;
			if (Boxes.ContainsKey(typeof(MasterLiveNoteSeGroupBox)))
			{
				Boxes.Remove(typeof(MasterLiveNoteSeGroupBox));
			}
		}

		public MasterLiveNoteSkin GetLiveNoteSkin(long id)
		{
			MasterLiveNoteSkinBox allMasterLiveNoteSkin = _allMasterLiveNoteSkin;
			if (allMasterLiveNoteSkin != null)
			{
				if (allMasterLiveNoteSkin.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveNoteSkin : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveNoteSkin : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllLiveNoteSkinIDs()
		{
			MasterLiveNoteSkinBox allMasterLiveNoteSkin = _allMasterLiveNoteSkin;
			if (allMasterLiveNoteSkin != null)
			{
				return allMasterLiveNoteSkin.GetAllIDs();
			}
			Debug.LogError("MasterLiveNoteSkin : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveNoteSkin()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveNoteSkinInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveNoteSkinBox)] = _allMasterLiveNoteSkin;
		}

		private void LoadSyncLiveNoteSkinInternal()
		{
			_allMasterLiveNoteSkin = MasterLiveNoteSkinBox.Load();
		}

		private void LoadSyncLiveNoteSkin()
		{
			_allMasterLiveNoteSkin = MasterLiveNoteSkinBox.Load();
			Boxes[typeof(MasterLiveNoteSkinBox)] = _allMasterLiveNoteSkin;
		}

		private void UnloadLiveNoteSkin()
		{
			_allMasterLiveNoteSkin?.Unload();
			_allMasterLiveNoteSkin = null;
			if (Boxes.ContainsKey(typeof(MasterLiveNoteSkinBox)))
			{
				Boxes.Remove(typeof(MasterLiveNoteSkinBox));
			}
		}

		public MasterLiveQualitySettings GetLiveQualitySettings(long id)
		{
			MasterLiveQualitySettingsBox allMasterLiveQualitySettings = _allMasterLiveQualitySettings;
			if (allMasterLiveQualitySettings != null)
			{
				if (allMasterLiveQualitySettings.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveQualitySettings : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveQualitySettings : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllLiveQualitySettingsIDs()
		{
			MasterLiveQualitySettingsBox allMasterLiveQualitySettings = _allMasterLiveQualitySettings;
			if (allMasterLiveQualitySettings != null)
			{
				return allMasterLiveQualitySettings.GetAllIDs();
			}
			Debug.LogError("MasterLiveQualitySettings : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveQualitySettings()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveQualitySettingsInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveQualitySettingsBox)] = _allMasterLiveQualitySettings;
		}

		private void LoadSyncLiveQualitySettingsInternal()
		{
			_allMasterLiveQualitySettings = MasterLiveQualitySettingsBox.Load();
		}

		private void LoadSyncLiveQualitySettings()
		{
			_allMasterLiveQualitySettings = MasterLiveQualitySettingsBox.Load();
			Boxes[typeof(MasterLiveQualitySettingsBox)] = _allMasterLiveQualitySettings;
		}

		private void UnloadLiveQualitySettings()
		{
			_allMasterLiveQualitySettings?.Unload();
			_allMasterLiveQualitySettings = null;
			if (Boxes.ContainsKey(typeof(MasterLiveQualitySettingsBox)))
			{
				Boxes.Remove(typeof(MasterLiveQualitySettingsBox));
			}
		}

		private async UniTask LoadAsyncLiveScoreRank()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveScoreRankInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveScoreRankBox)] = _allMasterLiveScoreRank;
		}

		private void LoadSyncLiveScoreRankInternal()
		{
			_allMasterLiveScoreRank = MasterLiveScoreRankBox.Load();
		}

		private void LoadSyncLiveScoreRank()
		{
			_allMasterLiveScoreRank = MasterLiveScoreRankBox.Load();
			Boxes[typeof(MasterLiveScoreRankBox)] = _allMasterLiveScoreRank;
		}

		private void UnloadLiveScoreRank()
		{
			_allMasterLiveScoreRank?.Unload();
			_allMasterLiveScoreRank = null;
			if (Boxes.ContainsKey(typeof(MasterLiveScoreRankBox)))
			{
				Boxes.Remove(typeof(MasterLiveScoreRankBox));
			}
		}

		public MasterLiveSe GetLiveSe(long id)
		{
			MasterLiveSeBox allMasterLiveSe = _allMasterLiveSe;
			if (allMasterLiveSe != null)
			{
				if (allMasterLiveSe.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveSe : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveSe : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllLiveSeIDs()
		{
			MasterLiveSeBox allMasterLiveSe = _allMasterLiveSe;
			if (allMasterLiveSe != null)
			{
				return allMasterLiveSe.GetAllIDs();
			}
			Debug.LogError("MasterLiveSe : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveSe()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveSeInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveSeBox)] = _allMasterLiveSe;
		}

		private void LoadSyncLiveSeInternal()
		{
			_allMasterLiveSe = MasterLiveSeBox.Load();
		}

		private void LoadSyncLiveSe()
		{
			_allMasterLiveSe = MasterLiveSeBox.Load();
			Boxes[typeof(MasterLiveSeBox)] = _allMasterLiveSe;
		}

		private void UnloadLiveSe()
		{
			_allMasterLiveSe?.Unload();
			_allMasterLiveSe = null;
			if (Boxes.ContainsKey(typeof(MasterLiveSeBox)))
			{
				Boxes.Remove(typeof(MasterLiveSeBox));
			}
		}

		private async UniTask LoadAsyncLiveSettings()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveSettingsInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveSettingsBox)] = _allMasterLiveSettings;
		}

		private void LoadSyncLiveSettingsInternal()
		{
			_allMasterLiveSettings = MasterLiveSettingsBox.Load();
		}

		private void LoadSyncLiveSettings()
		{
			_allMasterLiveSettings = MasterLiveSettingsBox.Load();
			Boxes[typeof(MasterLiveSettingsBox)] = _allMasterLiveSettings;
		}

		private void UnloadLiveSettings()
		{
			_allMasterLiveSettings?.Unload();
			_allMasterLiveSettings = null;
			if (Boxes.ContainsKey(typeof(MasterLiveSettingsBox)))
			{
				Boxes.Remove(typeof(MasterLiveSettingsBox));
			}
		}

		public MasterLiveSkill GetLiveSkill(long id)
		{
			MasterLiveSkillBox allMasterLiveSkill = _allMasterLiveSkill;
			if (allMasterLiveSkill != null)
			{
				if (allMasterLiveSkill.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveSkill : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveSkill : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveSkill()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveSkillInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveSkillBox)] = _allMasterLiveSkill;
		}

		private void LoadSyncLiveSkillInternal()
		{
			_allMasterLiveSkill = MasterLiveSkillBox.Load();
		}

		private void LoadSyncLiveSkill()
		{
			_allMasterLiveSkill = MasterLiveSkillBox.Load();
			Boxes[typeof(MasterLiveSkillBox)] = _allMasterLiveSkill;
		}

		private void UnloadLiveSkill()
		{
			_allMasterLiveSkill?.Unload();
			_allMasterLiveSkill = null;
			if (Boxes.ContainsKey(typeof(MasterLiveSkillBox)))
			{
				Boxes.Remove(typeof(MasterLiveSkillBox));
			}
		}

		private async UniTask LoadAsyncLiveSkillEffect()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveSkillEffectInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveSkillEffectBox)] = _allMasterLiveSkillEffect;
		}

		private void LoadSyncLiveSkillEffectInternal()
		{
			_allMasterLiveSkillEffect = MasterLiveSkillEffectBox.Load();
		}

		private void LoadSyncLiveSkillEffect()
		{
			_allMasterLiveSkillEffect = MasterLiveSkillEffectBox.Load();
			Boxes[typeof(MasterLiveSkillEffectBox)] = _allMasterLiveSkillEffect;
		}

		private void UnloadLiveSkillEffect()
		{
			_allMasterLiveSkillEffect?.Unload();
			_allMasterLiveSkillEffect = null;
			if (Boxes.ContainsKey(typeof(MasterLiveSkillEffectBox)))
			{
				Boxes.Remove(typeof(MasterLiveSkillEffectBox));
			}
		}

		private async UniTask LoadAsyncLiveStageVideo()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveStageVideoInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveStageVideoBox)] = _allMasterLiveStageVideo;
		}

		private void LoadSyncLiveStageVideoInternal()
		{
			_allMasterLiveStageVideo = MasterLiveStageVideoBox.Load();
		}

		private void LoadSyncLiveStageVideo()
		{
			_allMasterLiveStageVideo = MasterLiveStageVideoBox.Load();
			Boxes[typeof(MasterLiveStageVideoBox)] = _allMasterLiveStageVideo;
		}

		private void UnloadLiveStageVideo()
		{
			_allMasterLiveStageVideo?.Unload();
			_allMasterLiveStageVideo = null;
			if (Boxes.ContainsKey(typeof(MasterLiveStageVideoBox)))
			{
				Boxes.Remove(typeof(MasterLiveStageVideoBox));
			}
		}

		public MasterLiveStartCharacterVoice GetLiveStartCharacterVoice(long id)
		{
			MasterLiveStartCharacterVoiceBox allMasterLiveStartCharacterVoice = _allMasterLiveStartCharacterVoice;
			if (allMasterLiveStartCharacterVoice != null)
			{
				if (allMasterLiveStartCharacterVoice.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterLiveStartCharacterVoice : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterLiveStartCharacterVoice : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllLiveStartCharacterVoiceIDs()
		{
			MasterLiveStartCharacterVoiceBox allMasterLiveStartCharacterVoice = _allMasterLiveStartCharacterVoice;
			if (allMasterLiveStartCharacterVoice != null)
			{
				return allMasterLiveStartCharacterVoice.GetAllIDs();
			}
			Debug.LogError("MasterLiveStartCharacterVoice : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncLiveStartCharacterVoice()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLiveStartCharacterVoiceInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLiveStartCharacterVoiceBox)] = _allMasterLiveStartCharacterVoice;
		}

		private void LoadSyncLiveStartCharacterVoiceInternal()
		{
			_allMasterLiveStartCharacterVoice = MasterLiveStartCharacterVoiceBox.Load();
		}

		private void LoadSyncLiveStartCharacterVoice()
		{
			_allMasterLiveStartCharacterVoice = MasterLiveStartCharacterVoiceBox.Load();
			Boxes[typeof(MasterLiveStartCharacterVoiceBox)] = _allMasterLiveStartCharacterVoice;
		}

		private void UnloadLiveStartCharacterVoice()
		{
			_allMasterLiveStartCharacterVoice?.Unload();
			_allMasterLiveStartCharacterVoice = null;
			if (Boxes.ContainsKey(typeof(MasterLiveStartCharacterVoiceBox)))
			{
				Boxes.Remove(typeof(MasterLiveStartCharacterVoiceBox));
			}
		}

		private async UniTask LoadAsyncLoadingComics()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLoadingComicsInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLoadingComicsBox)] = _allMasterLoadingComics;
		}

		private void LoadSyncLoadingComicsInternal()
		{
			_allMasterLoadingComics = MasterLoadingComicsBox.Load();
		}

		private void LoadSyncLoadingComics()
		{
			_allMasterLoadingComics = MasterLoadingComicsBox.Load();
			Boxes[typeof(MasterLoadingComicsBox)] = _allMasterLoadingComics;
		}

		private void UnloadLoadingComics()
		{
			_allMasterLoadingComics?.Unload();
			_allMasterLoadingComics = null;
			if (Boxes.ContainsKey(typeof(MasterLoadingComicsBox)))
			{
				Boxes.Remove(typeof(MasterLoadingComicsBox));
			}
		}

		private async UniTask LoadAsyncLoadingTips()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncLoadingTipsInternal, true, default(CancellationToken));
			Boxes[typeof(MasterLoadingTipsBox)] = _allMasterLoadingTips;
		}

		private void LoadSyncLoadingTipsInternal()
		{
			_allMasterLoadingTips = MasterLoadingTipsBox.Load();
		}

		private void LoadSyncLoadingTips()
		{
			_allMasterLoadingTips = MasterLoadingTipsBox.Load();
			Boxes[typeof(MasterLoadingTipsBox)] = _allMasterLoadingTips;
		}

		private void UnloadLoadingTips()
		{
			_allMasterLoadingTips?.Unload();
			_allMasterLoadingTips = null;
			if (Boxes.ContainsKey(typeof(MasterLoadingTipsBox)))
			{
				Boxes.Remove(typeof(MasterLoadingTipsBox));
			}
		}

		public MasterMemberCard GetMemberCard(long id)
		{
			MasterMemberCardBox allMasterMemberCard = _allMasterMemberCard;
			if (allMasterMemberCard != null)
			{
				if (allMasterMemberCard.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterMemberCard : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterMemberCard : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncMemberCard()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncMemberCardInternal, true, default(CancellationToken));
			Boxes[typeof(MasterMemberCardBox)] = _allMasterMemberCard;
		}

		private void LoadSyncMemberCardInternal()
		{
			_allMasterMemberCard = MasterMemberCardBox.Load();
		}

		private void LoadSyncMemberCard()
		{
			LoadSyncMemberCardInternal();
			Boxes[typeof(MasterMemberCardBox)] = _allMasterMemberCard;
		}

		private void UnloadMemberCard()
		{
			_allMasterMemberCard?.Unload();
			_allMasterMemberCard = null;
			if (Boxes.ContainsKey(typeof(MasterMemberCardBox)))
			{
				Boxes.Remove(typeof(MasterMemberCardBox));
			}
		}

		private async UniTask LoadAsyncMemberCardAwake()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncMemberCardAwakeInternal, true, default(CancellationToken));
			Boxes[typeof(MasterMemberCardAwakeBox)] = _allMasterMemberCardAwake;
		}

		private void LoadSyncMemberCardAwakeInternal()
		{
			_allMasterMemberCardAwake = MasterMemberCardAwakeBox.Load();
		}

		private void LoadSyncMemberCardAwake()
		{
			_allMasterMemberCardAwake = MasterMemberCardAwakeBox.Load();
			Boxes[typeof(MasterMemberCardAwakeBox)] = _allMasterMemberCardAwake;
		}

		private void UnloadMemberCardAwake()
		{
			_allMasterMemberCardAwake?.Unload();
			_allMasterMemberCardAwake = null;
			if (Boxes.ContainsKey(typeof(MasterMemberCardAwakeBox)))
			{
				Boxes.Remove(typeof(MasterMemberCardAwakeBox));
			}
		}

		private async UniTask LoadAsyncMemberCardLevel()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncMemberCardLevelInternal, true, default(CancellationToken));
			Boxes[typeof(MasterMemberCardLevelBox)] = _allMasterMemberCardLevel;
		}

		private void LoadSyncMemberCardLevelInternal()
		{
			_allMasterMemberCardLevel = MasterMemberCardLevelBox.Load();
		}

		private void LoadSyncMemberCardLevel()
		{
			_allMasterMemberCardLevel = MasterMemberCardLevelBox.Load();
			Boxes[typeof(MasterMemberCardLevelBox)] = _allMasterMemberCardLevel;
		}

		private void UnloadMemberCardLevel()
		{
			_allMasterMemberCardLevel?.Unload();
			_allMasterMemberCardLevel = null;
			if (Boxes.ContainsKey(typeof(MasterMemberCardLevelBox)))
			{
				Boxes.Remove(typeof(MasterMemberCardLevelBox));
			}
		}

		private async UniTask LoadAsyncMemberCardLevelLimit()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncMemberCardLevelLimitInternal, true, default(CancellationToken));
			Boxes[typeof(MasterMemberCardLevelLimitBox)] = _allMasterMemberCardLevelLimit;
		}

		private void LoadSyncMemberCardLevelLimitInternal()
		{
			_allMasterMemberCardLevelLimit = MasterMemberCardLevelLimitBox.Load();
		}

		private void LoadSyncMemberCardLevelLimit()
		{
			_allMasterMemberCardLevelLimit = MasterMemberCardLevelLimitBox.Load();
			Boxes[typeof(MasterMemberCardLevelLimitBox)] = _allMasterMemberCardLevelLimit;
		}

		private void UnloadMemberCardLevelLimit()
		{
			_allMasterMemberCardLevelLimit?.Unload();
			_allMasterMemberCardLevelLimit = null;
			if (Boxes.ContainsKey(typeof(MasterMemberCardLevelLimitBox)))
			{
				Boxes.Remove(typeof(MasterMemberCardLevelLimitBox));
			}
		}

		public MasterMemberCardRank GetMemberCardRank(long id)
		{
			MasterMemberCardRankBox allMasterMemberCardRank = _allMasterMemberCardRank;
			if (allMasterMemberCardRank != null)
			{
				if (allMasterMemberCardRank.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterMemberCardRank : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterMemberCardRank : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllMemberCardRankIDs()
		{
			MasterMemberCardRankBox allMasterMemberCardRank = _allMasterMemberCardRank;
			if (allMasterMemberCardRank != null)
			{
				return allMasterMemberCardRank.GetAllIDs();
			}
			Debug.LogError("MasterMemberCardRank : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncMemberCardRank()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncMemberCardRankInternal, true, default(CancellationToken));
			Boxes[typeof(MasterMemberCardRankBox)] = _allMasterMemberCardRank;
		}

		private void LoadSyncMemberCardRankInternal()
		{
			_allMasterMemberCardRank = MasterMemberCardRankBox.Load();
		}

		private void LoadSyncMemberCardRank()
		{
			_allMasterMemberCardRank = MasterMemberCardRankBox.Load();
			Boxes[typeof(MasterMemberCardRankBox)] = _allMasterMemberCardRank;
		}

		private void UnloadMemberCardRank()
		{
			_allMasterMemberCardRank?.Unload();
			_allMasterMemberCardRank = null;
			if (Boxes.ContainsKey(typeof(MasterMemberCardRankBox)))
			{
				Boxes.Remove(typeof(MasterMemberCardRankBox));
			}
		}

		public MasterOptionDefault GetOptionDefault(long id)
		{
			MasterOptionDefaultBox allMasterOptionDefault = _allMasterOptionDefault;
			if (allMasterOptionDefault != null)
			{
				if (allMasterOptionDefault.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterOptionDefault : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterOptionDefault : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllOptionDefaultIDs()
		{
			MasterOptionDefaultBox allMasterOptionDefault = _allMasterOptionDefault;
			if (allMasterOptionDefault != null)
			{
				return allMasterOptionDefault.GetAllIDs();
			}
			Debug.LogError("MasterOptionDefault : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncOptionDefault()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncOptionDefaultInternal, true, default(CancellationToken));
			Boxes[typeof(MasterOptionDefaultBox)] = _allMasterOptionDefault;
		}

		private void LoadSyncOptionDefaultInternal()
		{
			_allMasterOptionDefault = MasterOptionDefaultBox.Load();
		}

		private void LoadSyncOptionDefault()
		{
			_allMasterOptionDefault = MasterOptionDefaultBox.Load();
			Boxes[typeof(MasterOptionDefaultBox)] = _allMasterOptionDefault;
		}

		private void UnloadOptionDefault()
		{
			_allMasterOptionDefault?.Unload();
			_allMasterOptionDefault = null;
			if (Boxes.ContainsKey(typeof(MasterOptionDefaultBox)))
			{
				Boxes.Remove(typeof(MasterOptionDefaultBox));
			}
		}

		public MasterOptionPresetDefault GetOptionPresetDefault(long id)
		{
			MasterOptionPresetDefaultBox allMasterOptionPresetDefault = _allMasterOptionPresetDefault;
			if (allMasterOptionPresetDefault != null)
			{
				if (allMasterOptionPresetDefault.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterOptionPresetDefault : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterOptionPresetDefault : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllOptionPresetDefaultIDs()
		{
			MasterOptionPresetDefaultBox allMasterOptionPresetDefault = _allMasterOptionPresetDefault;
			if (allMasterOptionPresetDefault != null)
			{
				return allMasterOptionPresetDefault.GetAllIDs();
			}
			Debug.LogError("MasterOptionPresetDefault : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncOptionPresetDefault()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncOptionPresetDefaultInternal, true, default(CancellationToken));
			Boxes[typeof(MasterOptionPresetDefaultBox)] = _allMasterOptionPresetDefault;
		}

		private void LoadSyncOptionPresetDefaultInternal()
		{
			_allMasterOptionPresetDefault = MasterOptionPresetDefaultBox.Load();
		}

		private void LoadSyncOptionPresetDefault()
		{
			_allMasterOptionPresetDefault = MasterOptionPresetDefaultBox.Load();
			Boxes[typeof(MasterOptionPresetDefaultBox)] = _allMasterOptionPresetDefault;
		}

		private void UnloadOptionPresetDefault()
		{
			_allMasterOptionPresetDefault?.Unload();
			_allMasterOptionPresetDefault = null;
			if (Boxes.ContainsKey(typeof(MasterOptionPresetDefaultBox)))
			{
				Boxes.Remove(typeof(MasterOptionPresetDefaultBox));
			}
		}

		private async UniTask LoadAsyncOptionRange()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncOptionRangeInternal, true, default(CancellationToken));
			Boxes[typeof(MasterOptionRangeBox)] = _allMasterOptionRange;
		}

		private void LoadSyncOptionRangeInternal()
		{
			_allMasterOptionRange = MasterOptionRangeBox.Load();
		}

		private void LoadSyncOptionRange()
		{
			_allMasterOptionRange = MasterOptionRangeBox.Load();
			Boxes[typeof(MasterOptionRangeBox)] = _allMasterOptionRange;
		}

		private void UnloadOptionRange()
		{
			_allMasterOptionRange?.Unload();
			_allMasterOptionRange = null;
			if (Boxes.ContainsKey(typeof(MasterOptionRangeBox)))
			{
				Boxes.Remove(typeof(MasterOptionRangeBox));
			}
		}

		public MasterParameter GetParameter(string id)
		{
			MasterParameterBox allMasterParameter = _allMasterParameter;
			if (allMasterParameter != null)
			{
				if (allMasterParameter.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError("MasterParameter : Not found id. : " + id);
				return null;
			}
			Debug.LogError("MasterParameter : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncParameter()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncParameterInternal, true, default(CancellationToken));
			Boxes[typeof(MasterParameterBox)] = _allMasterParameter;
		}

		private void LoadSyncParameterInternal()
		{
			_allMasterParameter = MasterParameterBox.Load();
		}

		private void LoadSyncParameter()
		{
			_allMasterParameter = MasterParameterBox.Load();
			Boxes[typeof(MasterParameterBox)] = _allMasterParameter;
		}

		private void UnloadParameter()
		{
			_allMasterParameter?.Unload();
			_allMasterParameter = null;
			if (Boxes.ContainsKey(typeof(MasterParameterBox)))
			{
				Boxes.Remove(typeof(MasterParameterBox));
			}
		}

		public static MasterSkillCondition LoadSkillCondition(long id)
		{
			return SingletonBase<MasterLoader>.Instance.GetSkillCondition(id);
		}

		public MasterSkillCondition GetSkillCondition(long id)
		{
			MasterSkillConditionBox allMasterSkillCondition = _allMasterSkillCondition;
			if (allMasterSkillCondition != null)
			{
				if (allMasterSkillCondition.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterSkillCondition : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterSkillCondition : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncSkillCondition()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncSkillConditionInternal, true, default(CancellationToken));
			Boxes[typeof(MasterSkillConditionBox)] = _allMasterSkillCondition;
		}

		private void LoadSyncSkillConditionInternal()
		{
			_allMasterSkillCondition = MasterSkillConditionBox.Load();
		}

		private void LoadSyncSkillCondition()
		{
			_allMasterSkillCondition = MasterSkillConditionBox.Load();
			Boxes[typeof(MasterSkillConditionBox)] = _allMasterSkillCondition;
		}

		private void UnloadSkillCondition()
		{
			_allMasterSkillCondition?.Unload();
			_allMasterSkillCondition = null;
			if (Boxes.ContainsKey(typeof(MasterSkillConditionBox)))
			{
				Boxes.Remove(typeof(MasterSkillConditionBox));
			}
		}

		private async UniTask LoadAsyncSkillConditionSet()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncSkillConditionSetInternal, true, default(CancellationToken));
			Boxes[typeof(MasterSkillConditionSetBox)] = _allMasterSkillConditionSet;
		}

		private void LoadSyncSkillConditionSetInternal()
		{
			_allMasterSkillConditionSet = MasterSkillConditionSetBox.Load();
		}

		private void LoadSyncSkillConditionSet()
		{
			_allMasterSkillConditionSet = MasterSkillConditionSetBox.Load();
			Boxes[typeof(MasterSkillConditionSetBox)] = _allMasterSkillConditionSet;
		}

		private void UnloadSkillConditionSet()
		{
			_allMasterSkillConditionSet?.Unload();
			_allMasterSkillConditionSet = null;
			if (Boxes.ContainsKey(typeof(MasterSkillConditionSetBox)))
			{
				Boxes.Remove(typeof(MasterSkillConditionSetBox));
			}
		}

		public MasterSkillCumulativeCondition GetSkillCumulativeCondition(long id)
		{
			MasterSkillCumulativeConditionBox allMasterSkillCumulativeCondition = _allMasterSkillCumulativeCondition;
			if (allMasterSkillCumulativeCondition != null)
			{
				if (allMasterSkillCumulativeCondition.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterSkillCumulativeCondition : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterSkillCumulativeCondition : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncSkillCumulativeCondition()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncSkillCumulativeConditionInternal, true, default(CancellationToken));
			Boxes[typeof(MasterSkillCumulativeConditionBox)] = _allMasterSkillCumulativeCondition;
		}

		private void LoadSyncSkillCumulativeConditionInternal()
		{
			_allMasterSkillCumulativeCondition = MasterSkillCumulativeConditionBox.Load();
		}

		private void LoadSyncSkillCumulativeCondition()
		{
			_allMasterSkillCumulativeCondition = MasterSkillCumulativeConditionBox.Load();
			Boxes[typeof(MasterSkillCumulativeConditionBox)] = _allMasterSkillCumulativeCondition;
		}

		private void UnloadSkillCumulativeCondition()
		{
			_allMasterSkillCumulativeCondition?.Unload();
			_allMasterSkillCumulativeCondition = null;
			if (Boxes.ContainsKey(typeof(MasterSkillCumulativeConditionBox)))
			{
				Boxes.Remove(typeof(MasterSkillCumulativeConditionBox));
			}
		}

		public MasterSkillEffectSetting GetSkillEffectSetting(long id)
		{
			MasterSkillEffectSettingBox allMasterSkillEffectSetting = _allMasterSkillEffectSetting;
			if (allMasterSkillEffectSetting != null)
			{
				if (allMasterSkillEffectSetting.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterSkillEffectSetting : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterSkillEffectSetting : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllSkillEffectSettingIDs()
		{
			MasterSkillEffectSettingBox allMasterSkillEffectSetting = _allMasterSkillEffectSetting;
			if (allMasterSkillEffectSetting != null)
			{
				return allMasterSkillEffectSetting.GetAllIDs();
			}
			Debug.LogError("MasterSkillEffectSetting : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncSkillEffectSetting()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncSkillEffectSettingInternal, true, default(CancellationToken));
			Boxes[typeof(MasterSkillEffectSettingBox)] = _allMasterSkillEffectSetting;
		}

		private void LoadSyncSkillEffectSettingInternal()
		{
			_allMasterSkillEffectSetting = MasterSkillEffectSettingBox.Load();
		}

		private void LoadSyncSkillEffectSetting()
		{
			_allMasterSkillEffectSetting = MasterSkillEffectSettingBox.Load();
			Boxes[typeof(MasterSkillEffectSettingBox)] = _allMasterSkillEffectSetting;
		}

		private void UnloadSkillEffectSetting()
		{
			_allMasterSkillEffectSetting?.Unload();
			_allMasterSkillEffectSetting = null;
			if (Boxes.ContainsKey(typeof(MasterSkillEffectSettingBox)))
			{
				Boxes.Remove(typeof(MasterSkillEffectSettingBox));
			}
		}

		public MasterSkillTarget GetSkillTarget(long id)
		{
			MasterSkillTargetBox allMasterSkillTarget = _allMasterSkillTarget;
			if (allMasterSkillTarget != null)
			{
				if (allMasterSkillTarget.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterSkillTarget : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterSkillTarget : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncSkillTarget()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncSkillTargetInternal, true, default(CancellationToken));
			Boxes[typeof(MasterSkillTargetBox)] = _allMasterSkillTarget;
		}

		private void LoadSyncSkillTargetInternal()
		{
			_allMasterSkillTarget = MasterSkillTargetBox.Load();
		}

		private void LoadSyncSkillTarget()
		{
			_allMasterSkillTarget = MasterSkillTargetBox.Load();
			Boxes[typeof(MasterSkillTargetBox)] = _allMasterSkillTarget;
		}

		private void UnloadSkillTarget()
		{
			_allMasterSkillTarget?.Unload();
			_allMasterSkillTarget = null;
			if (Boxes.ContainsKey(typeof(MasterSkillTargetBox)))
			{
				Boxes.Remove(typeof(MasterSkillTargetBox));
			}
		}

		public MasterSupportCard GetSupportCard(long id)
		{
			MasterSupportCardBox allMasterSupportCard = _allMasterSupportCard;
			if (allMasterSupportCard != null)
			{
				if (allMasterSupportCard.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterSupportCard : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterSupportCard : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncSupportCard()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncSupportCardInternal, true, default(CancellationToken));
			Boxes[typeof(MasterSupportCardBox)] = _allMasterSupportCard;
		}

		private void LoadSyncSupportCardInternal()
		{
			_allMasterSupportCard = MasterSupportCardBox.Load();
		}

		private void LoadSyncSupportCard()
		{
			LoadSyncSupportCardInternal();
			Boxes[typeof(MasterSupportCardBox)] = _allMasterSupportCard;
		}

		private void UnloadSupportCard()
		{
			_allMasterSupportCard?.Unload();
			_allMasterSupportCard = null;
			if (Boxes.ContainsKey(typeof(MasterSupportCardBox)))
			{
				Boxes.Remove(typeof(MasterSupportCardBox));
			}
		}

		private async UniTask LoadAsyncSupportCardLevel()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncSupportCardLevelInternal, true, default(CancellationToken));
			Boxes[typeof(MasterSupportCardLevelBox)] = _allMasterSupportCardLevel;
		}

		private void LoadSyncSupportCardLevelInternal()
		{
			_allMasterSupportCardLevel = MasterSupportCardLevelBox.Load();
		}

		private void LoadSyncSupportCardLevel()
		{
			_allMasterSupportCardLevel = MasterSupportCardLevelBox.Load();
			Boxes[typeof(MasterSupportCardLevelBox)] = _allMasterSupportCardLevel;
		}

		private void UnloadSupportCardLevel()
		{
			_allMasterSupportCardLevel?.Unload();
			_allMasterSupportCardLevel = null;
			if (Boxes.ContainsKey(typeof(MasterSupportCardLevelBox)))
			{
				Boxes.Remove(typeof(MasterSupportCardLevelBox));
			}
		}

		public MasterSupportCardRank GetSupportCardRank(long id)
		{
			MasterSupportCardRankBox allMasterSupportCardRank = _allMasterSupportCardRank;
			if (allMasterSupportCardRank != null)
			{
				if (allMasterSupportCardRank.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterSupportCardRank : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterSupportCardRank : Not loaded.");
			return null;
		}

		public IEnumerable<long> GetAllSupportCardRankIDs()
		{
			MasterSupportCardRankBox allMasterSupportCardRank = _allMasterSupportCardRank;
			if (allMasterSupportCardRank != null)
			{
				return allMasterSupportCardRank.GetAllIDs();
			}
			Debug.LogError("MasterSupportCardRank : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncSupportCardRank()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncSupportCardRankInternal, true, default(CancellationToken));
			Boxes[typeof(MasterSupportCardRankBox)] = _allMasterSupportCardRank;
		}

		private void LoadSyncSupportCardRankInternal()
		{
			_allMasterSupportCardRank = MasterSupportCardRankBox.Load();
		}

		private void LoadSyncSupportCardRank()
		{
			_allMasterSupportCardRank = MasterSupportCardRankBox.Load();
			Boxes[typeof(MasterSupportCardRankBox)] = _allMasterSupportCardRank;
		}

		private void UnloadSupportCardRank()
		{
			_allMasterSupportCardRank?.Unload();
			_allMasterSupportCardRank = null;
			if (Boxes.ContainsKey(typeof(MasterSupportCardRankBox)))
			{
				Boxes.Remove(typeof(MasterSupportCardRankBox));
			}
		}

		public MasterSupportSkill GetSupportSkill(long id)
		{
			MasterSupportSkillBox allMasterSupportSkill = _allMasterSupportSkill;
			if (allMasterSupportSkill != null)
			{
				if (allMasterSupportSkill.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterSupportSkill : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterSupportSkill : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncSupportSkill()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncSupportSkillInternal, true, default(CancellationToken));
			Boxes[typeof(MasterSupportSkillBox)] = _allMasterSupportSkill;
		}

		private void LoadSyncSupportSkillInternal()
		{
			_allMasterSupportSkill = MasterSupportSkillBox.Load();
		}

		private void LoadSyncSupportSkill()
		{
			_allMasterSupportSkill = MasterSupportSkillBox.Load();
			Boxes[typeof(MasterSupportSkillBox)] = _allMasterSupportSkill;
		}

		private void UnloadSupportSkill()
		{
			_allMasterSupportSkill?.Unload();
			_allMasterSupportSkill = null;
			if (Boxes.ContainsKey(typeof(MasterSupportSkillBox)))
			{
				Boxes.Remove(typeof(MasterSupportSkillBox));
			}
		}

		private async UniTask LoadAsyncSupportSkillEffect()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncSupportSkillEffectInternal, true, default(CancellationToken));
			Boxes[typeof(MasterSupportSkillEffectBox)] = _allMasterSupportSkillEffect;
		}

		private void LoadSyncSupportSkillEffectInternal()
		{
			_allMasterSupportSkillEffect = MasterSupportSkillEffectBox.Load();
		}

		private void LoadSyncSupportSkillEffect()
		{
			_allMasterSupportSkillEffect = MasterSupportSkillEffectBox.Load();
			Boxes[typeof(MasterSupportSkillEffectBox)] = _allMasterSupportSkillEffect;
		}

		private void UnloadSupportSkillEffect()
		{
			_allMasterSupportSkillEffect?.Unload();
			_allMasterSupportSkillEffect = null;
			if (Boxes.ContainsKey(typeof(MasterSupportSkillEffectBox)))
			{
				Boxes.Remove(typeof(MasterSupportSkillEffectBox));
			}
		}

		public MasterTag GetTag(long id)
		{
			MasterTagBox allMasterTag = _allMasterTag;
			if (allMasterTag != null)
			{
				if (allMasterTag.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterTag : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterTag : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncTag()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncTagInternal, true, default(CancellationToken));
			Boxes[typeof(MasterTagBox)] = _allMasterTag;
		}

		private void LoadSyncTagInternal()
		{
			_allMasterTag = MasterTagBox.Load();
		}

		private void LoadSyncTag()
		{
			_allMasterTag = MasterTagBox.Load();
			Boxes[typeof(MasterTagBox)] = _allMasterTag;
		}

		private void UnloadTag()
		{
			_allMasterTag?.Unload();
			_allMasterTag = null;
			if (Boxes.ContainsKey(typeof(MasterTagBox)))
			{
				Boxes.Remove(typeof(MasterTagBox));
			}
		}

		public IComboScoreBonusMasterTable GetComboScoreBonusMasterTable()
		{
			ComboScoreBonusMasterTable comboScoreBonusMasterTable = _comboScoreBonusMasterTable;
			MasterLiveComboScoreBonusBox allMasterLiveComboScoreBonus;
			if (comboScoreBonusMasterTable != null)
			{
				MasterLiveComboScoreBonusBox comboScoreBonusMasterTableSourceBox = _comboScoreBonusMasterTableSourceBox;
				allMasterLiveComboScoreBonus = _allMasterLiveComboScoreBonus;
				if (comboScoreBonusMasterTableSourceBox == allMasterLiveComboScoreBonus)
				{
					return comboScoreBonusMasterTable;
				}
			}
			else
			{
				allMasterLiveComboScoreBonus = _allMasterLiveComboScoreBonus;
			}
			_comboScoreBonusMasterTable = ComboScoreBonusMasterTable.Build(allMasterLiveComboScoreBonus);
			_comboScoreBonusMasterTableSourceBox = _allMasterLiveComboScoreBonus;
			comboScoreBonusMasterTable = _comboScoreBonusMasterTable;
			return comboScoreBonusMasterTable;
		}

		public long ResolveLiveLaneSkinIdOrFirst(long liveSkinId)
		{
			MasterLiveLaneSkinBox allMasterLiveLaneSkin = _allMasterLiveLaneSkin;
			long num;
			if (allMasterLiveLaneSkin != null)
			{
				if (allMasterLiveLaneSkin.ContainsKey(liveSkinId))
				{
					num = liveSkinId;
				}
				else
				{
					num = _allMasterLiveLaneSkin.GetAllIDs().AsValueEnumerable().FirstOrDefault();
					Debug.LogError($"MasterLiveLaneSkin : Not found id. Fallback to first. : {liveSkinId} -> {num}");
				}
			}
			else
			{
				Debug.LogError("MasterLiveLaneSkin : Not loaded.");
				num = liveSkinId;
			}
			return num;
		}

		private string GetLiveSettingsValue(LiveSettingType settingType)
		{
			ValueEnumerable<FromEnumerable<long>, long> valueEnumerable = _allMasterLiveSettings.GetAllIDs().AsValueEnumerable();
			ValueEnumerator<FromEnumerable<long>, long> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using FromEnumerable<long> fromEnumerable = valueEnumerable.Enumerator;
			long current;
			MasterLiveSettings data;
			do
			{
				if (!fromEnumerable.TryGetNext(out current))
				{
					return null;
				}
			}
			while (!_allMasterLiveSettings.TryGet(current, out data) || !(data.Key == settingType.ToString()));
			return data.Value;
		}

		public int GetLiveSettingsValueInt(LiveSettingType settingType)
		{
			string liveSettingsValue = GetLiveSettingsValue(settingType);
			if (liveSettingsValue != null)
			{
				return int.Parse(liveSettingsValue, CultureInfo.InvariantCulture);
			}
			throw new ArgumentException($"LiveSettingType '{settingType}' がマスターデータに存在しません");
		}

		public float GetLiveSettingsValueFloat(LiveSettingType settingType)
		{
			string liveSettingsValue = GetLiveSettingsValue(settingType);
			if (liveSettingsValue != null)
			{
				return float.Parse(liveSettingsValue, CultureInfo.InvariantCulture);
			}
			throw new ArgumentException($"LiveSettingType '{settingType}' がマスターデータに存在しません");
		}

		public int GetParameterMusicFavoriteSlots()
		{
			return GetParameter("music_favorite_slots").GetValue<int>();
		}
	}
}

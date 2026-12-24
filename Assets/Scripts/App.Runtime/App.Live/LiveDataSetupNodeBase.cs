using System;
using App.LiveLogic;
using App.LiveLogic.Skill;
using App.Local;
using App.Master;
using Fwk;
using Fwk.Generic;
using ZLinq;
using ZLinq.Linq;

namespace App.Live
{
	public abstract class LiveDataSetupNodeBase : LiveStateNodeBase
	{
		private readonly LiveDataContainer _liveDataContainer;

		protected abstract Type NextStateType { get; }

		public LiveDataSetupNodeBase(LiveStateProperty property, LiveDataContainer liveDataContainer)
			: base(property)
		{
			_liveDataContainer = liveDataContainer;
		}

		public override void Enter(IFiniteStateMachine finiteStateMachine, IStateTransitionParam param)
		{
			IMemberDataContainer memberDataContainer = CreateMemberCardDataContainer();
			PopulateLiveDataContainer(skillDataContainer: CreateSkillDataContainer(memberDataContainer), liveDataContainer: _liveDataContainer, memberCardDataContainer: memberDataContainer);
			finiteStateMachine.ChangeState(NextStateType);
		}

		public static void PopulateLiveDataContainer(LiveDataContainer liveDataContainer, IMemberDataContainer memberCardDataContainer, ISkillDataContainer skillDataContainer)
		{
			MasterLoader instance = SingletonBase<MasterLoader>.Instance;
			LocalPersistData persistData = SingletonBase<LocalData>.Instance.PersistData;
			MasterLiveMusicScore liveMusicScore = instance.GetLiveMusicScore(instance.GetLiveMusic(persistData.SelectedLiveMusicID).GetMusicScoreIdFromDifficulty(persistData.LiveDifficulty));
			long[] targetsCharacterIds = (from m in memberCardDataContainer.SelfMemberList.AsValueEnumerable()
				select m.CharacterID).ToArray();
			MasterLiveStartCharacterVoice confirmStartCharacterVoice = LiveCharacterVoiceLotteryMachine.LotteryStartVoice(targetsCharacterIds);
			LiveCharacterVoiceLotteryMachine.LotteryFinishVoice(targetsCharacterIds, out var clearVoice, out var fullComboVoice, out var allPerfectVoice);
			liveDataContainer.MusicScoreData = liveMusicScore;
			liveDataContainer.MemberDataContainer = memberCardDataContainer;
			liveDataContainer.SkillDataContainer = skillDataContainer;
			liveDataContainer.LiveCharacterDictionary = LiveDataCreator.CreateLiveCharacterDictionary();
			liveDataContainer.ConfirmStartCharacterVoice = confirmStartCharacterVoice;
			liveDataContainer.ConfirmClearCharacterVoice = clearVoice;
			liveDataContainer.ConfirmFullComboCharacterVoice = fullComboVoice;
			liveDataContainer.ConfirmAllPerfectCharacterVoice = allPerfectVoice;
			ValueEnumerable<FromEnumerable<MasterLiveDialogueCommon>, MasterLiveDialogueCommon> source = LiveDialogueDataCreator.CreateCommonVoices(memberCardDataContainer.SelfMemberList).AsValueEnumerable();
			ValueEnumerable<FromEnumerable<MasterLiveDialogueFixedPair>, MasterLiveDialogueFixedPair> source2 = LiveDialogueDataCreator.CreateFixedVoices(memberCardDataContainer.SelfMemberList).AsValueEnumerable();
			liveDataContainer.ComboCommonVoices = source.Where((MasterLiveDialogueCommon x) => x.DialogueType == LiveDialogueType.Combo).ToArray();
			liveDataContainer.ComboFixedVoices = source2.Where((MasterLiveDialogueFixedPair x) => x.DialogueType == LiveDialogueType.Combo).ToArray();
			liveDataContainer.LiveSkillCommonVoices = source.Where((MasterLiveDialogueCommon x) => x.DialogueType == LiveDialogueType.LiveSkill).ToArray();
			liveDataContainer.LiveSkillFixedVoices = source2.Where((MasterLiveDialogueFixedPair x) => x.DialogueType == LiveDialogueType.LiveSkill).ToArray();
		}

		protected abstract IMemberDataContainer CreateMemberCardDataContainer();

		protected abstract ISkillDataContainer CreateSkillDataContainer(IMemberDataContainer mcdc);
	}
}

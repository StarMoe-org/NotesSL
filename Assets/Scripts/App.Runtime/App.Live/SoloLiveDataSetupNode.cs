using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Skill;
using App.Local;
using Fwk;
using Fwk.Generic;

namespace App.Live
{
	public class SoloLiveDataSetupNode : LiveDataSetupNodeBase
	{
		protected override Type NextStateType => typeof(SoloLiveResourceLoadStateNode);

		public SoloLiveDataSetupNode(LiveStateProperty property, LiveDataContainer liveDataContainer)
			: base(property, liveDataContainer)
		{
		}

		public override void Enter(IFiniteStateMachine finiteStateMachine, IStateTransitionParam param)
		{
			LiveStateProperty property = _property;
			if (!property.InitialChallengeAssistMode.HasValue)
			{
				IReadOnlyLivePlaySettings livePlaySettings = property.BootData.Gameplay.LivePlaySettings;
				ChallengeAssistMode challengeAssistMode = ((livePlaySettings.LiveMode == LiveMode.Solo) ? (livePlaySettings.SoloLiveMode.AllowsChallengeAssist() ? livePlaySettings.ChallengeAssistMode : ChallengeAssistMode.None) : ChallengeAssistMode.None);
				LiveStateProperty property2 = _property;
				ChallengeAssistMode? challengeAssistMode2 = null;
				property2.InitialChallengeAssistMode = challengeAssistMode;
				_property.ChallengeAssistMode = challengeAssistMode;
			}
			base.Enter(finiteStateMachine, param);
		}

		protected override IMemberDataContainer CreateMemberCardDataContainer()
		{
			return CreateMemberDataContainerStatic(_property.BootData);
		}

		protected override ISkillDataContainer CreateSkillDataContainer(IMemberDataContainer mcdc)
		{
			return CreateSkillDataContainerStatic(mcdc);
		}

		public static IMemberDataContainer CreateMemberDataContainerStatic(IReadOnlyLiveBootData bootData)
		{
			IReadOnlyDeck currentDeckByLiveMode = SingletonBase<LocalData>.Instance.Cache.Player.GetCurrentDeckByLiveMode(bootData.Gameplay.LivePlaySettings.LiveMode);
			return LiveDataCreator.CreateMemberDataContainer(liveMusicId: bootData.Music.UseMusic.MasterId, overrideMusicData: bootData.Music.OverrideMusicData, myPlayerIndex: 0, useDeck: currentDeckByLiveMode, playerMemberCardIdsArray: new IReadOnlyList<int>[1] { currentDeckByLiveMode.MemberCardIDs });
		}

		public static ISkillDataContainer CreateSkillDataContainerStatic(IMemberDataContainer mcdc)
		{
			return LiveDataCreator.CreateSkillDataContainer(2, mcdc);
		}
	}
}

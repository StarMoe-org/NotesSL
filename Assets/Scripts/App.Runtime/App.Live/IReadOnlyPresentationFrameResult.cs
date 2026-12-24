using System;
using System.Collections.Generic;
using App.Live.Background;
using App.Live.Presenter;
using App.LiveLogic;
using App.Master;
using FTLiveSimulator;
using UnityEngine;

namespace App.Live
{
	public interface IReadOnlyPresentationFrameResult
	{
		MasterLiveDialogueFixedPair? LiveDialogueFixedPair { get; }

		IReadOnlyList<MasterLiveDialogueCommon> LiveComboCommonVoices { get; }

		MasterLiveDialogueFixedPair? LiveSkillFixedVoice { get; }

		IReadOnlyList<MasterLiveDialogueCommon> LiveSkillCommonVoices { get; }

		IMemberData GekisouSkillExecutorMember { get; }

		int GekisouSkillExecutorMemberIndex { get; }

		bool IsGekisouSkillExecutorExists { get; }

		bool IsBarChanged { get; }

		float PlaySpeedAtCurrentBPM { get; }

		Color? CurrentBackgroundColor { get; }

		LivePhaseType LivePhaseType { get; }

		Stack<LiveBackgroundMotionCommand> MotionCommands { get; }

		float UOPenlightRate { get; }

		ReadOnlySpan<LaneResultState> CurrentLaneResultStates { get; }

		VocalSectionChangeState VocalSectionChangeState { get; }
	}
}

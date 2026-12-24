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
	public class LivePresentationFrameResult : IReadOnlyPresentationFrameResult
	{
		private readonly List<MasterLiveDialogueCommon> _commonVoices = new List<MasterLiveDialogueCommon>(2);

		private readonly List<MasterLiveDialogueCommon> _commonLiveSkillVoices = new List<MasterLiveDialogueCommon>(2);

		private Color? _currentBackgroundColors;

		public MasterLiveDialogueFixedPair? LiveDialogueFixedPair { get; set; }

		public IReadOnlyList<MasterLiveDialogueCommon> LiveComboCommonVoices => _commonVoices;

		public MasterLiveDialogueFixedPair? LiveSkillFixedVoice { get; set; }

		public IReadOnlyList<MasterLiveDialogueCommon> LiveSkillCommonVoices => _commonLiveSkillVoices;

		public IMemberData GekisouSkillExecutorMember { get; set; }

		public int GekisouSkillExecutorMemberIndex { get; set; } = -1;

		private readonly Stack<LiveBackgroundMotionCommand> _motionCommands = new Stack<LiveBackgroundMotionCommand>();

		public bool IsGekisouSkillExecutorExists { get; set; }

		public bool IsBarChanged { get; set; }

		public LivePhaseType LivePhaseType { get; set; }

		public Stack<LiveBackgroundMotionCommand> MotionCommands => _motionCommands;

		public float UOPenlightRate { get; set; }

		public ReadOnlySpan<LaneResultState> CurrentLaneResultStates
		{
			get
			{
				LaneResultState[] array = CurrentLaneResultStateArray;
				return (array == null) ? default(Span<LaneResultState>) : new Span<LaneResultState>(array, 0, array.Length);
			}
		}

		public bool ShouldPlayRhythmAction { get; set; }

		public float PlaySpeedAtCurrentBPM { get; set; }

		public Color? CurrentBackgroundColor => _currentBackgroundColors;

		public bool IsLiveSkillPresentationSuppressed { get; set; }

		public VocalSectionChangeState VocalSectionChangeState { get; set; }

		public LaneResultState[] CurrentLaneResultStateArray { get; set; }

		public void AddCommonComboVoice(MasterLiveDialogueCommon voice)
		{
			_commonVoices.Add(voice);
		}

		public void AddCommonLiveSkillVoice(MasterLiveDialogueCommon voice)
		{
			_commonLiveSkillVoices.Add(voice);
		}

		public void AddMotionCommands(LiveBackgroundMotionCommand command)
		{
			_motionCommands.Push(command);
		}

		public void ClearLaneResultStates()
		{
			LaneResultState[] array = CurrentLaneResultStateArray;
			Array.Clear(array, 0, array.Length);
		}

		public void SetCurrentBackgroundColor(Color? color)
		{
			_currentBackgroundColors = color;
		}

		public void Clear()
		{
			LiveDialogueFixedPair = null;
			LiveSkillFixedVoice = null;
			_commonVoices.Clear();
			_commonLiveSkillVoices.Clear();
			GekisouSkillExecutorMember = null;
			Stack<LiveBackgroundMotionCommand> motionCommands = _motionCommands;
			IsGekisouSkillExecutorExists = false;
			IsBarChanged = false;
			GekisouSkillExecutorMemberIndex = -1;
			IsLiveSkillPresentationSuppressed = false;
			VocalSectionChangeState = VocalSectionChangeState.None;
			UOPenlightRate = 0f;
			motionCommands.Clear();
		}
	}
}

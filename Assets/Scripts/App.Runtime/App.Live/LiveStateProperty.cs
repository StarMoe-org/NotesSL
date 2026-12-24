using System.Collections.Generic;
using App.Live.Presenter;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Gekisou;
using App.LiveLogic.Skill;
using App.Network;
using FTLiveSimulator;
using ZLinq;
using ZLinq.Linq;

namespace App.Live
{
	public class LiveStateProperty
	{
		public LiveExecutor LiveExecutor { get; }

		public SkillExecuteCounter SkillExecuteCounter { get; }

		public LiveSoundPlayer LiveSoundPlayer { get; }

		public LiveView LiveView => LiveViewPresenter.LiveView;

		public LiveViewPresenter LiveViewPresenter { get; }

		public SsMusicScoreConverter MusicScoreConverter { get; }

		public IReadOnlyLiveBootData BootData { get; private set; }

		public IReadOnlyLiveMusicScore UseMusicScore { get; set; }

		public IReadOnlyMultiPlayNetworkState MultiPlayNetworkState => null;

		public LiveLogRecorderContainer LiveLogRecorderContainer { get; }

		public InputRecorder InputRecorder => LiveLogRecorderContainer.InputRecorder;

		public NoteResultRecorder NoteResultRecorder => LiveLogRecorderContainer.NoteResultRecorder;

		public GekisouLogRecorder GekisouLogRecorder => LiveLogRecorderContainer.GekisouLogRecorder;

		public ILiveDataContainer LiveDataContainer { get; }

		public ILiveResourceContainer LiveResourceContainer { get; set; }

		public ILiveInputProvider LiveInputProvider { get; set; }

		public LiveLaneInputBlockAreaRegistry LaneInputBlockAreaRegistry { get; } = new LiveLaneInputBlockAreaRegistry();

		public GekisouController GekisouController { get; private set; }

		public LiveResultCache LiveResultCache { get; } = new LiveResultCache();

		public LiveConfirmDialog ConfirmDialog { get; } = new LiveConfirmDialog();

		public ChallengeAssistMode ChallengeAssistMode { get; set; }

		public bool IsChallengeAssistActive => ChallengeAssistMode != ChallengeAssistMode.None;

		public ChallengeAssistMode? InitialChallengeAssistMode { get; set; }

		public LiveStateProperty(IReadOnlyLiveBootData bootData, LiveExecutor liveExecutor, LiveSoundPlayer liveSoundPlayer, LiveViewPresenter liveViewPresenter, LiveLogRecorderContainer liveLogRecorderContainer, ILiveDataContainer liveDataContainer)
		{
			BootData = bootData;
			LiveExecutor = liveExecutor;
			SkillExecuteCounter = new SkillExecuteCounter();
			LiveSoundPlayer = liveSoundPlayer;
			LiveViewPresenter = liveViewPresenter;
			LiveLogRecorderContainer = liveLogRecorderContainer;
			LiveDataContainer = liveDataContainer;
			MusicScoreConverter = new SsMusicScoreConverter();
		}

		public static LiveStateProperty CreateSoloLiveStateProperty(IReadOnlyLiveBootData bootData, LiveExecutor liveExecutor, LiveSoundPlayer liveSoundPlayer, LiveViewPresenter liveViewPresenter, LiveLogRecorderContainer liveLogRecorderContainer, ILiveDataContainer liveDataContainer)
		{
			return new LiveStateProperty(bootData, liveExecutor, liveSoundPlayer, liveViewPresenter, liveLogRecorderContainer, liveDataContainer);
		}

		public void SetBootData(IReadOnlyLiveBootData bootData)
		{
			BootData = bootData;
		}

		public void SetLiveInputProvider(ILiveInputProvider liveInputProvider)
		{
			LiveInputProvider = liveInputProvider;
		}

		public void InitializeGekisouController()
		{
			ILiveDataContainer liveDataContainer = LiveDataContainer;
			LiveExecutor.SetSkillOrderIndexList(liveDataContainer.MemberDataContainer.SelfMemberSkillOrderIndexList);
			ILiveDataContainer liveDataContainer2 = LiveDataContainer;
			LiveExecutor.SetUnitPowerBreakdowns(liveDataContainer2.MemberDataContainer.UnitPowerBreakdowns);
			if (!BootData.Gameplay.LivePlaySettings.IsGekisouEnabled)
			{
				return;
			}
			IReadOnlyLiveMusicScore readOnlyLiveMusicScore = UseMusicScore;
			GekisouController gekisouController = (GekisouController = new GekisouController(gekisouRangeList: readOnlyLiveMusicScore.GetGekisouRanges(), config: BootData.Gameplay.MultiLiveSettings.GekisouLiveSettings, allNoteDictionary: readOnlyLiveMusicScore.NoteDictionary, gekisouLogRecorder: GekisouLogRecorder, luckScoreBonusHandle: LiveExecutor, luckRandomProvider: () => LiveRandom.NextInt(LiveRandomType.Luck)));
			LiveExecutor.SetGekisouComboInfoGetter(gekisouController);
			ValueEnumerable<FromEnumerable<IReadOnlyGekisouRange>, IReadOnlyGekisouRange> valueEnumerable = gekisouController.GekisouRangeList.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<IReadOnlyGekisouRange>, IReadOnlyGekisouRange> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using FromEnumerable<IReadOnlyGekisouRange> fromEnumerable = valueEnumerable.Enumerator;
			IReadOnlyGekisouRange current;
			while (fromEnumerable.TryGetNext(out current))
			{
				gekisouController.SetupGekisouNote(current.StartPosition.TimeMs, current.EndPosition.TimeMs);
			}
		}

		public IReadOnlyList<SkillExecuteCounter.Result> GetSkillExecuteCounterResultList()
		{
			IMemberDataContainer memberDataContainer = LiveDataContainer.MemberDataContainer;
			IReadOnlyList<int> selfMemberSkillOrderIndexList = memberDataContainer.SelfMemberSkillOrderIndexList;
			List<long> sortedMemberCardIdList = (from i in selfMemberSkillOrderIndexList.AsValueEnumerable()
				select memberDataContainer.SelfMemberUserDataList[i].MasterMemberCardId).ToList();
			List<long> sortedSupportCardIdList = (from i in selfMemberSkillOrderIndexList.AsValueEnumerable()
				select memberDataContainer.SelfSupportUserDataList[i]?.MasterSupportCardId ?? 0L).ToList();
			IReadOnlyList<ILiveSupportUserData> selfSupportUserDataList = memberDataContainer.SelfSupportUserDataList;
			for (int num = 0; num < selfSupportUserDataList.Count; num++)
			{
				ILiveSupportUserData liveSupportUserData = selfSupportUserDataList[num];
			}
			return SkillExecuteCounter.GetResultList(sortedMemberCardIdList, sortedSupportCardIdList);
		}
	}
}

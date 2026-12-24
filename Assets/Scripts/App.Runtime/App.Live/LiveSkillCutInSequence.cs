using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using App.LiveLogic;
using App.LiveLogic.Skill;
using App.Master;
using Cpp2CS.Layouts;
using Cysharp.Threading.Tasks;

namespace App.Live
{
	public class LiveSkillCutInSequence : ICancelableLiveSequence, ILivePausable
	{
		private readonly UISkillCutInView _skillCutInView;

		private readonly LiveSoundPlayer _soundPlayer;

		private int _playingVoice;

		private readonly List<long> _characterIdList = new List<long>(2);

		private readonly List<long> _skillVoiceList = new List<long>(2);

		private bool _isLiveSkillEffectEnabled = true;

		public LiveSkillCutInSequence(UISkillCutInView skillCutInView, LiveSoundPlayer soundPlayer)
		{
			_skillCutInView = skillCutInView;
			_soundPlayer = soundPlayer;
		}

		public void Initialize(IMemberDataContainer memberDataContainer, ILiveResourceContainer liveResourceContainer, bool isLiveSkillEffectEnabled)
		{
			_skillCutInView.Initialize(memberDataContainer, liveResourceContainer, OnPlayVoice, IsVoicePlaying);
			_isLiveSkillEffectEnabled = isLiveSkillEffectEnabled;
		}

		private bool IsVoicePlaying()
		{
			return _soundPlayer.IsVoicePlaying(_playingVoice);
		}

		public void UpdateLiveSimulateFrame(IReadOnlyLiveFrameResult frameResult)
		{
			int timeMs = frameResult.ExecutorFrameResult.GetSimulatePosition().TimeMs;
			_skillCutInView.ManualUpdate(timeMs);
			if (!_isLiveSkillEffectEnabled)
			{
				return;
			}
			IReadOnlySkillInput skillInput = frameResult.SkillFrameResult.SkillInput;
			IReadOnlyPresentationFrameResult presentationFrameResult = frameResult.PresentationFrameResult;
			if (skillInput.GetCurrentFrameExecuteLiveSkillEventList().Length == 0)
			{
				return;
			}
			MasterLiveDialogueFixedPair liveSkillFixedVoice = presentationFrameResult.LiveSkillFixedVoice;
			IReadOnlyList<MasterLiveDialogueCommon> liveSkillCommonVoices = presentationFrameResult.LiveSkillCommonVoices;
			if (liveSkillFixedVoice == null && liveSkillCommonVoices.Count < 1)
			{
				return;
			}
			List<long> characterIdList = _characterIdList;
			List<long> skillVoiceList = _skillVoiceList;
			characterIdList.Clear();
			int version = Unsafe.As<Cpp2CS.Layouts.System_Collections_Generic_List_1<long>>(skillVoiceList)._version;
			skillVoiceList.Clear();
			long num;
			long num2;
			if (liveSkillFixedVoice != null)
			{
				num = liveSkillFixedVoice.CharacterID01;
				long character01ComboVoiceSoundID = liveSkillFixedVoice.Character01ComboVoiceSoundID;
				num2 = liveSkillFixedVoice.CharacterID02;
				long[] items = Unsafe.As<Cpp2CS.Layouts.System_Collections_Generic_List_1<long>>(skillVoiceList)._items;
				Unsafe.As<Cpp2CS.Layouts.System_Collections_Generic_List_1<long>>(skillVoiceList)._version = version + 2;
				if (skillVoiceList.Capacity != 0)
				{
					items[0] = character01ComboVoiceSoundID;
					Unsafe.As<Cpp2CS.Layouts.System_Collections_Generic_List_1<long>>(skillVoiceList)._size = 1;
				}
				else
				{
					skillVoiceList.Add(character01ComboVoiceSoundID);
					skillVoiceList = _skillVoiceList;
				}
				skillVoiceList.Add(liveSkillFixedVoice.Character02ComboVoiceSoundID);
			}
			else
			{
				num = liveSkillCommonVoices[1].CharacterID;
				num2 = liveSkillCommonVoices[0].CharacterID;
				_skillVoiceList.Add(liveSkillCommonVoices[1].ComboVoiceSoundID);
				_skillVoiceList.Add(liveSkillCommonVoices[0].ComboVoiceSoundID);
			}
			_characterIdList.Add(num);
			_characterIdList.Add(num2);
			_skillCutInView.SetupFromCharacterId(num, num2);
			_skillCutInView.Show(timeMs);
		}

		public UniTask RenderOneFrame(CancellationToken ct)
		{
			return _skillCutInView.RenderOneFrame(ct);
		}

		public bool IsPlayingSequence()
		{
			return _skillCutInView.IsPlaying();
		}

		public void Pause()
		{
			if (IsPlayingSequence())
			{
				_soundPlayer.PauseVoice(_playingVoice);
				_skillCutInView.Pause();
			}
		}

		public void Resume()
		{
			_soundPlayer.ResumeVoice(_playingVoice);
			_skillCutInView.Resume();
		}

		public void CancelSequence()
		{
			_soundPlayer.StopVoice(_playingVoice, fadeOut: true, 0.2f);
			_skillCutInView.Cancel();
		}

		private void OnPlayVoice(int charaIndex)
		{
			if (_isLiveSkillEffectEnabled)
			{
				long voiceId = _skillVoiceList[charaIndex];
				_playingVoice = _soundPlayer.PlayVoiceSound(voiceId);
			}
		}
	}
}

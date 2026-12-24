using System;
using System.Collections.Generic;
using App.Live.GameView;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Gekisou;
using App.Network;
using Cysharp.Threading.Tasks;
using FTLiveSimulator;
using UnityEngine;

namespace App.Live
{
	public interface ILiveDebugService : IDisposable
	{
		void InitializeDebugWindow(Transform parent, IReadOnlyLiveBootData bootData, IReadOnlyLiveMusicScore musicScore);

		void UpdateDebugWindow(IReadOnlyLiveFrameResult frameResult);

		void SetEnableTapDetailLog(bool enable);

		void SetGekisouLogRecorder(GekisouLogRecorder recorder);

		void SetInputRecorder(InputRecorder recorder);

		void SetLiveExecutor(LiveExecutor executor);

		void SetNoteResultRecorder(NoteResultRecorder recorder);

		void SetMusicLength(float musicLengthSeconds);

		void SetActivePlayButtonAndPauseButton(bool isPlaying);

		void RegisterPlayingCallbacks(ILiveInputProvider input, Action onClickPause, Action onClickPlay, Action<int> onClickMoveBar, Action<float> onClickMoveTime, Action<float> onChangeTimeSlider, Action onUpSlider, Action<bool> onClickGuideView, Action<float> onClickSetup, Action<int> onChangeLifeDiff, Action onClickForceClear);

		void UnregisterPlayingCallbacks();

		void RegisterOnChangePlaySpeed(Action<float> onChangePlaySpeed);

		void InitializeNoteDebugViews(Transform parent, IReadOnlyNoteSettings noteSettings, Vector3 spawnPosition, IReadOnlyLiveNoteJudgementRoot judgementRoot, float noteDisplayTimeOffset, float laneTopPositionY, IJudgementAreaOffsetProvider offsetProvider);

		void UpdateNoteDebugViews(IReadOnlyLiveExecutorFrameResult frameResult, Dictionary<int, LiveNoteViewBase> currentSpawnNoteDictionary);

		void InitializeNoteDebugSettings();
	}
}

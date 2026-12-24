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
	public sealed class NullLiveDebugService : ILiveDebugService, IDisposable
	{
		public static readonly NullLiveDebugService Instance = new NullLiveDebugService();

		public void InitializeDebugWindow(Transform parent, IReadOnlyLiveBootData bootData, IReadOnlyLiveMusicScore musicScore)
		{
		}

		public void UpdateDebugWindow(IReadOnlyLiveFrameResult frameResult)
		{
		}

		public void SetEnableTapDetailLog(bool enable)
		{
		}

		public void SetGekisouLogRecorder(GekisouLogRecorder recorder)
		{
		}

		public void SetInputRecorder(InputRecorder recorder)
		{
		}

		public void SetLiveExecutor(LiveExecutor executor)
		{
		}

		public void SetNoteResultRecorder(NoteResultRecorder recorder)
		{
		}

		public void SetMusicLength(float musicLengthSeconds)
		{
		}

		public void SetActivePlayButtonAndPauseButton(bool isPlaying)
		{
		}

		public void RegisterPlayingCallbacks(ILiveInputProvider input, Action onClickPause, Action onClickPlay, Action<int> onClickMoveBar, Action<float> onClickMoveTime, Action<float> onChangeTimeSlider, Action onUpSlider, Action<bool> onClickGuideView, Action<float> onClickSetup, Action<int> onChangeLifeDiff, Action onClickForceClear)
		{
		}

		public void UnregisterPlayingCallbacks()
		{
		}

		public void RegisterOnChangePlaySpeed(Action<float> onChangePlaySpeed)
		{
		}

		public void InitializeNoteDebugViews(Transform parent, IReadOnlyNoteSettings noteSettings, Vector3 spawnPosition, IReadOnlyLiveNoteJudgementRoot judgementRoot, float noteDisplayTimeOffset, float laneTopPositionY, IJudgementAreaOffsetProvider offsetProvider)
		{
		}

		public void UpdateNoteDebugViews(IReadOnlyLiveExecutorFrameResult frameResult, Dictionary<int, LiveNoteViewBase> currentSpawnNoteDictionary)
		{
		}

		public void InitializeNoteDebugSettings()
		{
		}

		public void Dispose()
		{
		}
	}
}

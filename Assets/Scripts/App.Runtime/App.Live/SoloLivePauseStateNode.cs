using System;
using System.Threading;
using App.LiveBase;
using App.UI;
using App.UI.Common;
using Cysharp.Threading.Tasks;
using Fwk;
using Fwk.Generic;
using Fwk.Localization;
using Fwk.UI;
using UnityEngine;

namespace App.Live
{
	public class SoloLivePauseStateNode : LiveStateNodeBase
	{
		public class Param : IStateTransitionParam
		{
			public Type ResumeStateType { get; }

			public Param(Type resumeStateType)
			{
				ResumeStateType = resumeStateType;
			}
		}

		private static readonly ChallengeAssistMode[] ToggleIndexToMode;

		private IFiniteStateMachine _finiteStateMachine;

		private bool _isFinished;

		private UILivePauseDialogWidget _pauseWidget;

		private GameObject _blurBackdrop;

		private Texture2D _blurredTexture;

		private ChallengeAssistMode _selectedChallengeAssistMode;

		private Type _resumeStateType;

		private PauseInterruptionButtonLock _interruptionLock;

		public SoloLivePauseStateNode(LiveStateProperty property)
			: base(property)
		{
		}

		public override void Enter(IFiniteStateMachine finiteStateMachine, IStateTransitionParam param)
		{
			_finiteStateMachine = finiteStateMachine;
			_resumeStateType = ((param == null) ? typeof(SoloLivePlayingStateNode) : ((param is Param) ? (param as Param).ResumeStateType : typeof(SoloLivePlayingStateNode)));
			_property.LiveSoundPlayer.PauseMusic();
			_property.LiveSoundPlayer.StopLongLineSe();
			_property.LiveSoundPlayer.PauseStartCheer();
			_property.LiveSoundPlayer.PauseFinishCheer();
			_property.LiveExecutor.Pause();
			LiveTrackingLogger.AddPauseCount();
			LiveEntryPoint.SoloLivePaused?.Invoke(_property.LiveExecutor.SimulatorStatus.CurrentPosition.TimeMs);
			_property.LiveViewPresenter.Pause();
			ShowPauseDialog().Forget();
		}

		public override void Exit(IFiniteStateMachine finiteStateMachine)
		{
			_interruptionLock?.Dispose();
			_interruptionLock = null;
			_property.ConfirmDialog.CloseAll();
			DestroyPauseDialogImmediate();
			if (!_isFinished)
			{
				_property.LiveViewPresenter.Resume();
				_property.LiveSoundPlayer.ResumeMusic();
				_property.LiveSoundPlayer.ResumeStartCheer();
				_property.LiveSoundPlayer.ResumeFinishCheer();
			}
		}

		public override void Update(IFiniteStateMachine finiteStateMachine, float deltaTime)
		{
			_property.LiveViewPresenter.BackgroundViewPresenter.UpdateOnPause(0f);
		}

		protected override void OnBackKeyTapped()
		{
		}

		private async UniTaskVoid ShowPauseDialog()
		{
			LocalizeManager l = SingletonBehaviour<LocalizeManager>.Instance;
			LiveStateProperty property = _property;
			_selectedChallengeAssistMode = property.ChallengeAssistMode;
			ChallengeAssistMode? initialChallengeAssistMode = property.InitialChallengeAssistMode;
			bool showToggles = !initialChallengeAssistMode.HasValue || (long)(uint)initialChallengeAssistMode.GetValueOrDefault() != 0L;
			(Texture2D, UILivePauseDialogWidget) tuple = await UniTask.WhenAll(LiveDialogBlurBackdrop.CaptureBlurredTextureAsync(), SingletonBehaviour<UIManager>.Instance.CreateUIWidgetAsync<UILivePauseDialogWidget>("EmbUI/Prefab/UILivePauseDialogWidget", CancellationToken.None));
			Texture2D item = tuple.Item1;
			UILivePauseDialogWidget item2 = tuple.Item2;
			_blurredTexture = item;
			if (_blurredTexture != null)
			{
				_blurBackdrop = LiveDialogBlurBackdrop.CreateBackdrop("SoloLivePause_BlurBackdrop", 699, _blurredTexture);
			}
			_pauseWidget = item2;
			UniTaskCompletionSource<DialogButtonType> tcs = new UniTaskCompletionSource<DialogButtonType>();
			bool flag = _property.BootData.Gameplay.LivePlaySettings.SoloLiveMode.AllowsChallengeAssist();
			_pauseWidget.Init((DialogButtonType type) =>
			{
				tcs.TrySetResult(type);
			});
			_pauseWidget.TitleText.SetText(l.GetLocalizedText("ui_live_pause"));
			_pauseWidget.MessageText.SetText(l.GetLocalizedText("ui_live_pause_message"));
			SetupButtonTexts(_pauseWidget, l);
			_pauseWidget.SetupChallengeAssistToggles(flag & showToggles, ModeToToggleIndex(_selectedChallengeAssistMode), (int index, bool isOn) =>
			{
				if (isOn && ToggleIndexToMode.Length > index)
				{
					SoloLivePauseStateNode soloLivePauseStateNode = this;
					ChallengeAssistMode[] toggleIndexToMode = ToggleIndexToMode;
					if ((uint)index >= (uint)toggleIndexToMode.Length)
					{
						throw new IndexOutOfRangeException();
					}
					if (soloLivePauseStateNode == null)
					{
						throw new NullReferenceException();
					}
					soloLivePauseStateNode._selectedChallengeAssistMode = toggleIndexToMode[index];
				}
			});
			_pauseWidget.ChangeButtonActive(DialogButtonType.CloseButton, isActive: false);
			_pauseWidget.DisableBlur();
			_pauseWidget.SetOverlay();
			await _pauseWidget.Open(CancellationToken.None);
			UIButton[] array = new UIButton[2]
			{
				((IDialogButtons)(DialogButtons)_pauseWidget.DialogButtons).OneButton,
				null
			};
			UIButton twoButton = ((IDialogButtons)(DialogButtons)_pauseWidget.DialogButtons).TwoButton;
			if (twoButton is not null && !(twoButton is UIButton))
			{
				throw new ArrayTypeMismatchException();
			}
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = twoButton;
			_interruptionLock = new PauseInterruptionButtonLock(array);
			while (true)
			{
				DialogButtonType dialogButtonType = await tcs.Task;
				if ((uint)dialogButtonType < 2u)
				{
					break;
				}
				bool isRetry = dialogButtonType == DialogButtonType.TwoButton;
				if (dialogButtonType != DialogButtonType.TwoButton)
				{
					if (!(await ShowConfirmOnTop("ui_live_Interruption", "ui_live_Interruption_message")))
					{
						goto IL_0908;
					}
				}
				else if (!(await ShowConfirmOnTop("ui_live_retry", "ui_live_retry_message")))
				{
					goto IL_0908;
				}
				ApplyChallengeAssistMode();
				await ClosePauseDialogAsync();
				if (isRetry)
				{
					OnRetry();
				}
				else
				{
					OnFinish();
				}
				return;
				IL_0908:
				if (_pauseWidget == null)
				{
					return;
				}
				tcs = new UniTaskCompletionSource<DialogButtonType>();
				_pauseWidget.SetOnButtonTapped((DialogButtonType type) =>
				{
					tcs.TrySetResult(type);
				});
			}
			ApplyChallengeAssistMode();
			await ClosePauseDialogAsync();
			await OnContinue();
		}

		private static void SetupButtonTexts(UILivePauseDialogWidget widget, LocalizeManager l)
		{
			widget.SetDialogButton(DialogButtonType.OneButton, "ui_live_continue");
			widget.SetDialogButton(DialogButtonType.TwoButton, "ui_live_retry");
			widget.SetDialogButton(DialogButtonType.ThreeButton, "ui_live_Interruption");
		}

		private async UniTask<bool> ShowConfirmOnTop(string titleKey, string messageKey, Action<UIConfirmDialogWidget> onWidgetCreated = null)
		{
			LiveStateProperty property = _property;
			LocalizeManager instance = SingletonBehaviour<LocalizeManager>.Instance;
			return await property.ConfirmDialog.ShowOnTop(instance.GetLocalizedText(titleKey), instance.GetLocalizedText(messageKey), titleKey, "ui_live_cancel", null, DialogSize.Modal_SS, onWidgetCreated) == UIConfirmDialogConfirmed.Ok;
		}

		private static int ModeToToggleIndex(ChallengeAssistMode mode)
		{
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				if (num < ToggleIndexToMode.Length)
				{
					if (ToggleIndexToMode[(nint)num2] == mode)
					{
						break;
					}
					num2 = (uint)(num + 1);
					num++;
					continue;
				}
				num = ToggleIndexToMode.Length + -1;
				break;
			}
			return num;
		}

		private void ApplyChallengeAssistMode()
		{
			LiveStateProperty property = _property;
			ChallengeAssistMode challengeAssistMode = property.ChallengeAssistMode;
			ChallengeAssistMode selectedChallengeAssistMode = _selectedChallengeAssistMode;
			if (challengeAssistMode != selectedChallengeAssistMode)
			{
				property.ChallengeAssistMode = selectedChallengeAssistMode;
			}
		}

		private async UniTask ClosePauseDialogAsync()
		{
			if (_pauseWidget != null)
			{
				await _pauseWidget.Close(CancellationToken.None);
			}
			DestroyPauseDialogImmediate();
		}

		private void DestroyPauseDialogImmediate()
		{
			if (_pauseWidget != null)
			{
				_pauseWidget.RestoreRenderMode();
				SingletonBehaviour<UIManager>.Instance.DestroyUIWidget(_pauseWidget);
				_pauseWidget = null;
			}
			LiveDialogBlurBackdrop.Destroy(_blurBackdrop, _blurredTexture);
			_blurBackdrop = null;
			_blurredTexture = null;
		}

		private async UniTask OnContinue()
		{
			if (await _property.LiveViewPresenter.UI.PlayCountDownAsync())
			{
				_property.LiveExecutor.Resume();
				_finiteStateMachine.ChangeState(_resumeStateType, new LivePlayingStateNodeBase.ResumeParam());
			}
		}

		private void OnRetry()
		{
			_property.LiveSoundPlayer.ClearCheerCache();
			_property.LiveExecutor.Resume();
			_finiteStateMachine.ChangeState<SoloLiveRetryStateNode>();
		}

		private void OnFinish()
		{
			IFiniteStateMachine finiteStateMachine = _finiteStateMachine;
			_isFinished = true;
			finiteStateMachine.ChangeState<SoloLiveForceFinishStateNode>();
		}

		static SoloLivePauseStateNode()
		{
			ChallengeAssistMode[] array = new ChallengeAssistMode[3];
			int num = array.Length;
			array[1] = ChallengeAssistMode.FullCombo;
			if (num == 2)
			{
				throw new IndexOutOfRangeException();
			}
			ToggleIndexToMode = array;
			array[2] = ChallengeAssistMode.AllPerfect;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Fwk.Generic;
using Fwk.Input;
using UnityEngine;

namespace Fwk.UI
{
	public sealed class CommonDialogManager : SingletonBehaviour<CommonDialogManager>
	{
		[SerializeField]
		private string _masterOkTextId;

		[SerializeField]
		private string _masterCancelTextId;

		[SerializeField]
		private string _masterYesTextId;

		[SerializeField]
		private string _masterNoTextId;

		[SerializeField]
		private long _masterButtonTapSoundId;

		[SerializeField]
		private long _masterButtonTapCancelId;

		private readonly List<UICommonDialogWidget> _dialogs = new List<UICommonDialogWidget>();

		private UICommonDialogWidget _beforeDialogWidget;

		private UICommonDialogWidget _currentDialogWidget;

		private CancellationToken _cancellationToken;

		private Action<DialogButtonType> _onButtonTapped;

		private RenderMode _originalRenderMode;

		private bool _originalUseBlur;

		private bool _isOverlay;

		protected override UniTask OnKillAsync(CancellationToken cancellationToken)
		{
			try
			{
				if (SingletonBehaviour<UIManager>.ExistsInstance())
				{
					if (SingletonUIWidget<UIOverlayWidget>.ExistsInstance())
					{
						try
						{
							SingletonUIWidget<UIOverlayWidget>.Instance.RemoveInstance();
						}
						catch (Exception exception)
						{
							Debug.LogError("[CommonDialogManager] Failed to remove overlay widget. Continue killing dialogs.");
							Debug.LogException(exception);
						}
					}
					foreach (UICommonDialogWidget dialog in _dialogs)
					{
						try
						{
							SingletonBehaviour<UIManager>.Instance.DestroyUIWidget(dialog);
						}
						catch (Exception exception2)
						{
							Debug.LogError("[CommonDialogManager] Failed to destroy dialog widget. Continue killing the rest.");
							Debug.LogException(exception2);
						}
					}
				}
			}
			catch (Exception exception3)
			{
				Debug.LogError("[CommonDialogManager] Error during kill.");
				Debug.LogException(exception3);
			}
			finally
			{
				_dialogs.Clear();
				_currentDialogWidget = null;
				_beforeDialogWidget = null;
				_cancellationToken = CancellationToken.None;
				_onButtonTapped = null;
				_isOverlay = false;
			}
			return UniTask.CompletedTask;
		}

		public async UniTask SetupAsync(CancellationToken token)
		{
			_cancellationToken = token;
			(UIOverlayWidget, UICommonDialogWidget, UICommonDialogWidget) tuple = await UniTask.WhenAll(SingletonUIWidget<UIOverlayWidget>.Create(token), SingletonBehaviour<UIManager>.Instance.CreateRequiredUIWidgetAsync<UICommonDialogWidget>(token), SingletonBehaviour<UIManager>.Instance.CreateRequiredUIWidgetAsync<UICommonDialogWidget>(token));
			UICommonDialogWidget item = tuple.Item2;
			UICommonDialogWidget item2 = tuple.Item3;
			UICommonDialogWidget uICommonDialogWidget = item;
			SingletonUIWidget<UIOverlayWidget>.Instance.Hide();
			uICommonDialogWidget.Hide();
			uICommonDialogWidget.OnInit();
			item2.Hide();
			item2.OnInit();
			_dialogs.Add(uICommonDialogWidget);
			_dialogs.Add(item2);
			_currentDialogWidget = _dialogs[0];
			_beforeDialogWidget = _dialogs[1];
		}

		public void OnUpdate()
		{
			float systemDeltaTime = AppTimeManager.GetSystemDeltaTime();
			if (SingletonUIWidget<UIOverlayWidget>.ExistsInstance())
			{
				SingletonUIWidget<UIOverlayWidget>.Instance.OnUpdate(systemDeltaTime);
			}
			foreach (UICommonDialogWidget dialog in _dialogs)
			{
				dialog.OnUpdate(systemDeltaTime);
			}
		}

		public void SetOverlay()
		{
			if (!_isOverlay)
			{
				List<UICommonDialogWidget> dialogs = _dialogs;
				if (dialogs.Count != 0)
				{
					RenderMode renderMode = dialogs[0].GetRenderMode();
					List<UICommonDialogWidget> dialogs2 = _dialogs;
					_originalRenderMode = renderMode;
					bool useBlur = dialogs2[0].UseBlur;
					_isOverlay = true;
					_originalUseBlur = useBlur;
					ApplyRenderMode(RenderMode.ScreenSpaceOverlay);
					ApplyBlurEnabled(enabled: false);
				}
				else
				{
					Debug.LogWarning($"[CommonDialog] SetOverlay の対象が無い（ダイアログ未生成） f:{Time.frameCount}");
				}
			}
		}

		public void RestoreOverlay()
		{
			if (_isOverlay)
			{
				RenderMode originalRenderMode = _originalRenderMode;
				_isOverlay = false;
				ApplyRenderMode(originalRenderMode);
				ApplyBlurEnabled(_originalUseBlur);
			}
		}

		private void ApplyRenderMode(RenderMode renderMode)
		{
			foreach (UICommonDialogWidget dialog in _dialogs)
			{
				dialog.SetRenderMode(renderMode);
			}
			if (SingletonUIWidget<UIOverlayWidget>.ExistsInstance())
			{
				SingletonUIWidget<UIOverlayWidget>.Instance.SetRenderMode(renderMode);
			}
			else
			{
				Debug.LogWarning($"[CommonDialog] 暗幕の RenderMode を切り替えられず renderMode:{renderMode}" + $" f:{Time.frameCount}");
			}
		}

		private void ApplyBlurEnabled(bool enabled)
		{
			foreach (UICommonDialogWidget dialog in _dialogs)
			{
				dialog.SetBlurEnabled(enabled);
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.Threading;
using App.UI;
using App.UI.Common;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Fwk.UI;
using UnityEngine;

namespace App.Live
{
	public class LiveConfirmDialog
	{
		internal class TopLayer
		{
			public UIConfirmDialogWidget? Widget;

			public GameObject? BlurBackdrop;

			public Texture2D? BlurTexture;
		}

		private UIConfirmDialogWidget? _baseWidget;

		private GameObject? _blurBackdrop;

		private Texture2D? _blurredTexture;

		private readonly List<TopLayer> _topStack = new List<TopLayer>();

		public async UniTask<UIConfirmDialogConfirmed> ShowAndWait(string title, string message, string? okTextId = null, string? cancelTextId = null, string? extraTextId = null, DialogSize size = DialogSize.Modal_SS)
		{
			UIConfirmDialogConfirmed result = await Show(title, message, okTextId, cancelTextId, extraTextId, size);
			Close();
			return result;
		}

		public async UniTask<UIConfirmDialogConfirmed> Show(string title, string message, string? okTextId = null, string? cancelTextId = null, string? extraTextId = null, DialogSize size = DialogSize.Modal_SS, Action<UIConfirmDialogWidget>? onWidgetCreated = null, string? toggleMessage = null)
		{
			await EnsureBlurBackdropAsync();
			UIConfirmDialogWidget uIConfirmDialogWidget = await CreateAndOpen(title, message, okTextId, cancelTextId, extraTextId, size, 0, toggleMessage);
			UIConfirmDialogConfirmed result;
			if (uIConfirmDialogWidget == null)
			{
				if (_baseWidget == null)
				{
					LiveDialogBlurBackdrop.Destroy(_blurBackdrop, _blurredTexture);
					_blurBackdrop = null;
					_blurredTexture = null;
				}
				result = UIConfirmDialogConfirmed.Cancel;
			}
			else
			{
				_baseWidget = uIConfirmDialogWidget;
				onWidgetCreated?.Invoke(uIConfirmDialogWidget);
				result = await WaitForInput(uIConfirmDialogWidget);
			}
			return result;
		}

		public async UniTask<UIConfirmDialogConfirmed> ShowOnTop(string title, string message, string? okTextId = null, string? cancelTextId = null, string? extraTextId = null, DialogSize size = DialogSize.Modal_SS, Action<UIConfirmDialogWidget>? onWidgetCreated = null)
		{
			int depth = _topStack.Count;
			TopLayer layer = new TopLayer();
			_topStack.Add(layer);
			layer.BlurTexture = await LiveDialogBlurBackdrop.CaptureBlurredTextureAsync();
			UIConfirmDialogWidget widget = await CreateAndOpen(title, message, okTextId, cancelTextId, extraTextId, size, ((depth & 0x7FFFFFFF) << 1) + 2);
			UIConfirmDialogConfirmed result;
			if (widget == null)
			{
				_topStack.Remove(layer);
				TopLayer topLayer = layer;
				LiveDialogBlurBackdrop.Destroy(topLayer.BlurBackdrop, topLayer.BlurTexture);
				layer.BlurBackdrop = null;
				layer.BlurTexture = null;
				result = UIConfirmDialogConfirmed.Cancel;
			}
			else
			{
				layer.Widget = widget;
				onWidgetCreated?.Invoke(widget);
				if (layer.BlurTexture != null)
				{
					layer.BlurBackdrop = LiveDialogBlurBackdrop.CreateBackdrop(string.Format("{0}_TopBlurBackdrop_{1}", "LiveConfirmDialog", depth), widget.TrueCanvasSortOrder + -1, layer.BlurTexture);
				}
				result = await WaitForInput(widget);
				_topStack.Remove(layer);
				TopLayer topLayer2 = layer;
				topLayer2.Widget = null;
				GameObject blurBackdrop = topLayer2.BlurBackdrop;
				Texture2D blurTexture = topLayer2.BlurTexture;
				layer.BlurBackdrop = null;
				layer.BlurTexture = null;
				CloseAndDestroyTopLayer(widget, blurBackdrop, blurTexture).Forget();
			}
			return result;
		}

		public void Close()
		{
			if (_baseWidget != null)
			{
				CloseBaseAndDestroy(_baseWidget).Forget();
				_baseWidget = null;
			}
		}

		public void CloseAll()
		{
			List<TopLayer> topStack = _topStack;
			int num = topStack.Count;
			if (num + -1 >= 0)
			{
				while (true)
				{
					TopLayer topLayer = _topStack[num + -1];
					UIConfirmDialogWidget widget = topLayer.Widget;
					GameObject blurBackdrop = topLayer.BlurBackdrop;
					Texture2D blurTexture = topLayer.BlurTexture;
					topLayer.Widget = null;
					topLayer.BlurBackdrop = null;
					topLayer.BlurTexture = null;
					if (widget != null)
					{
						CloseAndDestroyTopLayer(widget, blurBackdrop, blurTexture).Forget();
					}
					else
					{
						LiveDialogBlurBackdrop.Destroy(blurBackdrop, blurTexture);
					}
					if (num + -1 <= 0)
					{
						break;
					}
					num += -1;
				}
				topStack = _topStack;
			}
			topStack.Clear();
			Close();
		}

		private static async UniTask<UIConfirmDialogWidget?> CreateAndOpen(string title, string message, string? okTextId, string? cancelTextId, string? extraTextId, DialogSize size, int additionalSortOrder = 0, string? toggleMessage = null)
		{
			UIConfirmDialogWidget widget = await SingletonBehaviour<UIManager>.Instance.CreateUIWidgetAsync<UIConfirmDialogWidget>(CancellationToken.None);
			UIConfirmDialogWidget result;
			if (!(widget == null))
			{
				widget.Init(((UIConfirmDialogConfirmed confirmed, bool isChecked) _) =>
				{
				}, size);
				widget.SetupView(title, message, toggleMessage, okTextId, cancelTextId, hideTitleArea: false, extraTextId);
				if (string.IsNullOrEmpty(cancelTextId))
				{
					widget.ChangeButtonActive(DialogButtonType.TwoButton, isActive: false);
				}
				widget.DisableBlur();
				widget.SetOverlay();
				await widget.Open(CancellationToken.None);
				if (additionalSortOrder != 0)
				{
					widget.SetAdditionalSortOrder(Math.Max(additionalSortOrder, widget.AdditionalSortOrder + 1));
				}
				result = widget;
			}
			else
			{
				result = null;
			}
			return result;
		}

		private static async UniTask<UIConfirmDialogConfirmed> WaitForInput(UIConfirmDialogWidget widget)
		{
			UniTaskCompletionSource<UIConfirmDialogConfirmed> tcs = new UniTaskCompletionSource<UIConfirmDialogConfirmed>();
			widget.SetOnConfirm(((UIConfirmDialogConfirmed confirmed, bool isChecked) value) =>
			{
				tcs.TrySetResult(value.confirmed);
			});
			return await tcs.Task;
		}

		private static async UniTaskVoid CloseAndDestroyTopLayer(UIConfirmDialogWidget widget, GameObject? blurBackdrop, Texture2D? blurTexture)
		{
			await widget.Close(CancellationToken.None);
			widget.RestoreRenderMode();
			SingletonBehaviour<UIManager>.Instance.DestroyUIWidget(widget);
			LiveDialogBlurBackdrop.Destroy(blurBackdrop, blurTexture);
		}

		private async UniTaskVoid CloseBaseAndDestroy(UIConfirmDialogWidget widget)
		{
			await widget.Close(CancellationToken.None);
			widget.RestoreRenderMode();
			SingletonBehaviour<UIManager>.Instance.DestroyUIWidget(widget);
			LiveDialogBlurBackdrop.Destroy(_blurBackdrop, _blurredTexture);
			_blurBackdrop = null;
			_blurredTexture = null;
		}

		private async UniTask EnsureBlurBackdropAsync()
		{
			if (!(_blurBackdrop != null))
			{
				_blurredTexture = await LiveDialogBlurBackdrop.CaptureBlurredTextureAsync();
				if (_blurredTexture != null)
				{
					_blurBackdrop = LiveDialogBlurBackdrop.CreateBackdrop("LiveConfirmDialog_BlurBackdrop", 699, _blurredTexture);
				}
			}
		}
	}
}

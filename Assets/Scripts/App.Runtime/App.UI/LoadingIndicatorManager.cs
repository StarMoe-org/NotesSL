using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Fwk.UI;
using UnityEngine;

namespace App.UI
{
	public sealed class LoadingIndicatorManager : SingletonBase<LoadingIndicatorManager>
	{
		private UILoadingIndicatorWidget _view;

		private int _playRequestCount;

		private bool _safeAreaAdjusted;

		public void SetRenderMode(RenderMode mode)
		{
			if (_view == null)
			{
				Debug.LogWarning("LoadingIndicatorManager is not initialized yet.");
			}
			else
			{
				_view.SetRenderMode(mode);
			}
		}

		private void ResetState()
		{
			SetRenderMode(RenderMode.ScreenSpaceCamera);
			UILoadingIndicatorWidget view = _view;
			_playRequestCount = 0;
			if (view != null)
			{
				_view.SnapToHidden();
			}
		}

		public void Boot()
		{
		}

		public async UniTask SetupAsync(CancellationToken token)
		{
			_view = await SingletonBehaviour<UIManager>.Instance.CreateRequiredUIWidgetAsync<UILoadingIndicatorWidget>(token);
			await _view.Open(token);
			ResetState();
		}

		public void Play()
		{
			if (!_safeAreaAdjusted)
			{
				_view?.AdjustSafeArea();
				_safeAreaAdjusted = true;
			}
			int playRequestCount = _playRequestCount;
			_playRequestCount = playRequestCount + 1;
			if (playRequestCount == 0)
			{
				_view.SetVisible(visible: true);
			}
		}

		public void Stop()
		{
			int playRequestCount = _playRequestCount;
			if (playRequestCount != 0)
			{
				_playRequestCount = playRequestCount + -1;
				if (playRequestCount == 1)
				{
					_view.SetVisible(visible: false);
				}
			}
		}
	}
}

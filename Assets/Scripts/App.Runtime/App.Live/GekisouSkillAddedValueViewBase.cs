using System;
using SiriusAsset;
using UnityEngine;

namespace App.Live
{
	public abstract class GekisouSkillAddedValueViewBase : MonoBehaviour
	{
		[SerializeField]
		private int _displayDurationMs = 1000;

		private bool _isShown;

		private int _shownTimeMs;

		private Action _onHideCompleted;

		public abstract void SetSpriteAssets(GekisouNumberSpriteAsset numberSpriteAsset);

		public void Initialize()
		{
			if (_onHideCompleted == null)
			{
				_onHideCompleted = () =>
				{
					SetVisible(isVisible: false);
				};
			}
			OnInitialize();
			_isShown = false;
			SetVisible(isVisible: false);
		}

		public void Show(int addedValue, int simulateTimeMs)
		{
			_isShown = true;
			_shownTimeMs = simulateTimeMs;
			PlayIn(addedValue);
		}

		public void ManualUpdate(int simulateTimeMs)
		{
			if (_isShown && IsExpired(simulateTimeMs - _shownTimeMs, _displayDurationMs))
			{
				Action onHideCompleted = _onHideCompleted;
				_isShown = false;
				PlayOut(onHideCompleted);
			}
		}

		internal static bool IsExpired(int elapsedMs, int durationMs)
		{
			return elapsedMs < 0 || durationMs < elapsedMs;
		}

		protected abstract void OnInitialize();

		protected abstract void PlayIn(int addedValue);

		protected abstract void PlayOut(Action onComplete);

		protected abstract void SetVisible(bool isVisible);
	}
}

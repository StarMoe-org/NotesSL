using System;
using JetBrains.Annotations;
using LiveLogger;
using SiriusAsset.Live;

namespace App.Live.Presenter
{
	public sealed class UILiveRankIconPresenter
	{
		public enum Rank
		{
			D,
			C,
			B,
			A,
			S,
			SS
		}

		private readonly UILiveRankIconView _view;

		private Rank _currentRank;

		private bool _hasPlayed;

		public bool Pause
		{
			set
			{
				_view.SetSpeed((int)_currentRank, (!value) ? 1f : 0f);
			}
		}

		private UILiveRankIconPresenter(UILiveRankIconView view)
		{
			_view = view;
		}

		[CanBeNull]
		public static UILiveRankIconPresenter TryCreate(UILiveRankIconView view)
		{
			int length = Enum.GetValues(typeof(Rank)).Length;
			if (view.AnimatorCount == length)
			{
				return new UILiveRankIconPresenter(view);
			}
			LiveLog.LogError(string.Format("[{0}] View の Animator 数 {1} がランク数 {2} と異なるため表示しません", "UILiveRankIconPresenter", view.AnimatorCount, length), LiveCategory.View, throwException: false);
			return null;
		}

		public void Initialize()
		{
			if (_hasPlayed)
			{
				_view.PlayOut((int)_currentRank, immediately: true);
			}
			_view.ResetSpeed();
			_view.DeactivateAll();
			UILiveRankIconView view = _view;
			_currentRank = Rank.D;
			view.Activate(0);
			_view.PlayIn((int)_currentRank, immediately: true);
			_hasPlayed = true;
		}

		public void UpdateRank(Rank rank)
		{
			Rank currentRank = _currentRank;
			if (currentRank != rank)
			{
				_view.PlayOut((int)currentRank);
				UILiveRankIconView view = _view;
				_currentRank = rank;
				view.Activate((int)rank);
				_view.PlayIn((int)_currentRank);
			}
		}
	}
}

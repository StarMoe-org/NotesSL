using DG.Tweening;
using Fwk.UI;
using UnityEngine;

namespace App.Live
{
	public class UIGekisouBonusScoreView : UIPart
	{
		[SerializeField]
		private UISpriteNumberView _scoreText;

		[SerializeField]
		private Gradient _first;

		[SerializeField]
		private Gradient _second;

		[SerializeField]
		private Gradient _third;

		[SerializeField]
		private Gradient _other;

		[SerializeField]
		private UIGradientImage _base;

		[SerializeField]
		private AnimationPlayer _animationPlayer;

		[SerializeField]
		private float _animDuration = 0.24f;

		private int _prevScore;

		private Tween _updateTween;

		protected override void OnKilled()
		{
			_updateTween?.Kill();
		}

		public void Initialize()
		{
			_scoreText.Initialize();
		}

		public void StateInitialize()
		{
			_updateTween?.Kill();
			_prevScore = 0;
		}

		public void ManualUpdate(float deltaTime)
		{
			if (!_animationPlayer.IsDone)
			{
				_animationPlayer.ManualUpdate(deltaTime);
			}
		}

		public void Play(IReadOnlyLiveFrameResult liveFrameResult)
		{
			IReadOnlyGekisouRankingFrameResult gekisouRankingFrameResult = liveFrameResult.GekisouRankingFrameResult;
			if (gekisouRankingFrameResult != null && gekisouRankingFrameResult.CurrentFrameConfirm)
			{
				int myPlayerRanking = gekisouRankingFrameResult.MyPlayerRanking;
				int getScore = liveFrameResult.GekisouRankingFrameResult?.ScoreBonusGetPoint ?? 0;
				_animationPlayer.Play();
				SetGradient(myPlayerRanking);
				ShowGetScore(getScore);
			}
		}

		public void ShowGetScore(int getScore)
		{
			ShowGetScore(getScore, _animDuration);
		}

		private void ShowGetScore(int score, float duration)
		{
			_scoreText.UpdateView(score);
			_updateTween?.Kill();
			_updateTween = DOTween.To(TweenGetter, OnUpdateTween, score, duration).SetTarget(this);
		}

		private int TweenGetter()
		{
			return _prevScore;
		}

		private void OnUpdateTween(int score)
		{
			_scoreText.UpdateView(score);
		}

		private void SetGradient(int rank)
		{
			_base.SetGradient(rank switch
			{
				1 => _first, 
				2 => _second, 
				3 => _third, 
				_ => _other, 
			});
		}
	}
}

using System;
using App.Live.Presenter;
using App.LiveBase;
using DG.Tweening;
using Fwk.UI;
using JetBrains.Annotations;
using LiveLogger;
using SiriusAsset.Live;
using UnityEngine;

namespace App.Live
{
	public class UIFreeLiveHeaderView : UIPart
	{
		[SerializeField]
		private LiveScoreView _scoreView;

		[SerializeField]
		private RectTransform _gauge;

		[SerializeField]
		private RectTransform _rankIconParent;

		[SerializeField]
		private RectTransform _rankCRectT;

		[SerializeField]
		private RectTransform _rankBRectT;

		[SerializeField]
		private RectTransform _rankARectT;

		[SerializeField]
		private RectTransform _rankSRectT;

		[SerializeField]
		private RectTransform _rankSSRectT;

		[SerializeField]
		private RectTransform _maxScoreRectT;

		[SerializeField]
		private float _maxScoreRate = 1.2f;

		private int _currentScore = -1;

		private int _cScore;

		private int _bScore;

		private int _aScore;

		private int _sScore;

		private int _ssScore;

		private int _maxScore;

		private float _rankCPosX;

		private float _rankBPosX;

		private float _rankAPosX;

		private float _rankSPosX;

		private float _rankSSPosX;

		private float _maxScorePosX;

		private float _width;

		private float _height;

		[CanBeNull]
		private UILiveRankIconPresenter _rankIconPresenter;

		private bool _isInitialized;

		[CanBeNull]
		private Tweener _updateTweener;

		public bool Pause
		{
			get
			{
				Tweener updateTweener = _updateTweener;
				if (updateTweener != null)
				{
					return !updateTweener.IsPlaying();
				}
				return false;
			}
			set
			{
				Tweener updateTweener = _updateTweener;
				if (value)
				{
					if (updateTweener != null)
					{
						Tweener tweener = updateTweener.Pause();
					}
				}
				else if (updateTweener != null)
				{
					Tweener tweener2 = updateTweener.Play();
				}
				UILiveRankIconPresenter rankIconPresenter = _rankIconPresenter;
				if (rankIconPresenter != null)
				{
					rankIconPresenter.Pause = value;
				}
				_scoreView.Pause = value;
			}
		}

		private void Awake()
		{
			Vector2 anchoredPosition = _rankCRectT.anchoredPosition;
			RectTransform rankBRectT = _rankBRectT;
			_rankCPosX = anchoredPosition.x;
			Vector2 anchoredPosition2 = rankBRectT.anchoredPosition;
			RectTransform rankARectT = _rankARectT;
			_rankBPosX = anchoredPosition2.x;
			Vector2 anchoredPosition3 = rankARectT.anchoredPosition;
			RectTransform rankSRectT = _rankSRectT;
			_rankAPosX = anchoredPosition3.x;
			Vector2 anchoredPosition4 = rankSRectT.anchoredPosition;
			RectTransform rankSSRectT = _rankSSRectT;
			_rankSPosX = anchoredPosition4.x;
			Vector2 anchoredPosition5 = rankSSRectT.anchoredPosition;
			RectTransform maxScoreRectT = _maxScoreRectT;
			_rankSSPosX = anchoredPosition5.x;
			Vector2 anchoredPosition6 = maxScoreRectT.anchoredPosition;
			RectTransform gauge = _gauge;
			_maxScorePosX = anchoredPosition6.x;
			Vector2 sizeDelta = gauge.sizeDelta;
			RectTransform gauge2 = _gauge;
			_height = sizeDelta.y;
			_width = gauge2.sizeDelta.x;
		}

		protected override void OnKilled()
		{
			_updateTweener?.Kill();
			_updateTweener = null;
			_rankIconPresenter = null;
		}

		public void Initialize(IReadOnlyLiveScoreRankTable scoreRankTable)
		{
			_cScore = scoreRankTable.GetScoreThreshold(LiveScoreRank.C);
			_bScore = scoreRankTable.GetScoreThreshold(LiveScoreRank.B);
			_aScore = scoreRankTable.GetScoreThreshold(LiveScoreRank.A);
			_sScore = scoreRankTable.GetScoreThreshold(LiveScoreRank.S);
			int scoreThreshold = scoreRankTable.GetScoreThreshold(LiveScoreRank.SS);
			float num = _maxScoreRate * (float)scoreThreshold;
			_ssScore = scoreThreshold;
			double num5;
			if (!(num >= 0f))
			{
				double num2 = Math.Truncate(num);
				if ((((double)num != num2) ? ((double)num - num2) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num3 = num2 + -1.0;
					double num4 = num2;
					num5 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? num3 : num2);
				}
				else
				{
					num5 = Math.Ceiling((double)num + -0.5);
				}
			}
			else
			{
				double num6 = Math.Truncate(num);
				if ((((double)num != num6) ? ((double)num - num6) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num7 = num6 + 1.0;
					double num8 = num6;
					num5 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? num7 : num6);
				}
				else
				{
					num5 = Math.Floor((double)num + 0.5);
				}
			}
			LiveScoreView scoreView = _scoreView;
			_currentScore = -1;
			int maxScore;
			if (num5 == double.PositiveInfinity)
			{
				maxScore = int.MinValue;
			}
			else
			{
				double num9 = num5;
				maxScore = ((num9 == num9) ? ((!(num9 < 2147483648.0)) ? int.MaxValue : ((num9 > -2147483648.0) ? ((int)num9) : int.MinValue)) : 0);
			}
			_maxScore = maxScore;
			_isInitialized = true;
			scoreView.Initialize();
			_rankIconPresenter?.Initialize();
			SetGauge(0f);
		}

		public void UpdateScore(int score, bool immediately = false)
		{
			if (_currentScore == score)
			{
				return;
			}
			LiveScoreView scoreView = _scoreView;
			_currentScore = score;
			scoreView.UpdateScore(score);
			int cScore = _cScore;
			UILiveRankIconPresenter.Rank rank;
			if (cScore < score)
			{
				int bScore = _bScore;
				if (bScore > score)
				{
					int currentScore = _currentScore;
					float rankCPosX = _rankCPosX;
					float rankBPosX = _rankBPosX;
					float maxScorePosX = _maxScorePosX;
					SetGauge((rankCPosX + (rankBPosX - rankCPosX) * ((float)(currentScore - cScore) / (float)(bScore - cScore))) / (maxScorePosX + 0.0001f));
					rank = UILiveRankIconPresenter.Rank.C;
				}
				else
				{
					int aScore = _aScore;
					if (aScore > score)
					{
						int currentScore2 = _currentScore;
						float rankBPosX2 = _rankBPosX;
						float rankAPosX = _rankAPosX;
						float maxScorePosX2 = _maxScorePosX;
						SetGauge((rankBPosX2 + (rankAPosX - rankBPosX2) * ((float)(currentScore2 - bScore) / (float)(aScore - bScore))) / (maxScorePosX2 + 0.0001f));
						rank = UILiveRankIconPresenter.Rank.B;
					}
					else
					{
						int sScore = _sScore;
						if (sScore > score)
						{
							int currentScore3 = _currentScore;
							float rankAPosX2 = _rankAPosX;
							float rankSPosX = _rankSPosX;
							float maxScorePosX3 = _maxScorePosX;
							SetGauge((rankAPosX2 + (rankSPosX - rankAPosX2) * ((float)(currentScore3 - aScore) / (float)(sScore - aScore))) / (maxScorePosX3 + 0.0001f));
							rank = UILiveRankIconPresenter.Rank.A;
						}
						else
						{
							int ssScore = _ssScore;
							if (ssScore > score)
							{
								int currentScore4 = _currentScore;
								float rankSPosX2 = _rankSPosX;
								float rankSSPosX = _rankSSPosX;
								float maxScorePosX4 = _maxScorePosX;
								SetGauge((rankSPosX2 + (rankSSPosX - rankSPosX2) * ((float)(currentScore4 - sScore) / (float)(ssScore - sScore))) / (maxScorePosX4 + 0.0001f));
								rank = UILiveRankIconPresenter.Rank.S;
							}
							else
							{
								int maxScore = _maxScore;
								int currentScore5 = _currentScore;
								float rankSSPosX2 = _rankSSPosX;
								float maxScorePosX5 = _maxScorePosX;
								float num = (rankSSPosX2 + (maxScorePosX5 - rankSSPosX2) * ((float)(currentScore5 - ssScore) / (float)(maxScore - ssScore))) / (maxScorePosX5 + 0.0001f);
								SetGauge((num < 0f) ? 0f : ((!(num > 1f)) ? num : 1f));
								rank = UILiveRankIconPresenter.Rank.SS;
							}
						}
					}
				}
			}
			else
			{
				int currentScore6 = _currentScore;
				float maxScorePosX6 = _maxScorePosX;
				SetGauge(_rankCPosX * ((float)currentScore6 / ((float)cScore + 0.0001f)) / (maxScorePosX6 + 0.0001f));
				rank = UILiveRankIconPresenter.Rank.D;
			}
			UpdateRankIcon(rank);
		}

		public void AttachRankIcon([CanBeNull] GameObject rankIconInstance)
		{
			_rankIconPresenter = null;
			string message;
			if (rankIconInstance == null)
			{
				message = "[UIFreeLiveHeaderView] ランクアイコンが注入されなかったため表示しません";
			}
			else
			{
				UILiveRankIconView component = rankIconInstance.GetComponent<UILiveRankIconView>();
				if (!(component == null))
				{
					UILiveRankIconPresenter uILiveRankIconPresenter = UILiveRankIconPresenter.TryCreate(component);
					if (uILiveRankIconPresenter != null)
					{
						rankIconInstance.transform.SetParent(_rankIconParent, worldPositionStays: false);
						rankIconInstance.transform.SetAsFirstSibling();
						rankIconInstance.SetActiveFast(active: true);
						_rankIconPresenter = uILiveRankIconPresenter;
						if (_isInitialized)
						{
							_rankIconPresenter.Initialize();
						}
					}
					return;
				}
				message = "[UIFreeLiveHeaderView] UILiveRankIconView を持たないインスタンスが渡されました";
			}
			LiveLog.LogError(message, LiveCategory.View, throwException: false);
		}

		private void UpdateRankIcon(UILiveRankIconPresenter.Rank rank)
		{
			_rankIconPresenter?.UpdateRank(rank);
		}

		private void SetGauge(float normalizedValue)
		{
			RectTransform gauge = _gauge;
			float width = _width;
			float height = _height;
			gauge.sizeDelta = new Vector2
			{
				x = width * normalizedValue,
				y = height
			};
		}
	}
}

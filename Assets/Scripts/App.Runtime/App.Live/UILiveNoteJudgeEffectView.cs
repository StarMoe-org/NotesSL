using System;
using System.Collections.Generic;
using DG.Tweening;
using FTLiveSimulator;
using Fwk.Generic;
using Fwk.Localization;
using Fwk.UI;
using SiriusAsset;
using UnityEngine;
using UnityEngine.UI;

namespace App.Live
{
	public class UILiveNoteJudgeEffectView : UIPart
	{
		[SerializeField]
		private Image[] _judgementImages;

		[SerializeField]
		private CanvasGroup[] _judgementImageCanvasGroups;

		[SerializeField]
		private CanvasGroup _fastCanvasGroup;

		[SerializeField]
		private CanvasGroup _lateCanvasGroup;

		[SerializeField]
		private CanvasGroup _assistCanvasGroup;

		[SerializeField]
		private UIText _fastOffsetText;

		[SerializeField]
		private UIText _lateOffsetText;

		[SerializeField]
		private UIText _noneOffsetText;

		[SerializeField]
		private Image _fastOffsetImage;

		[SerializeField]
		private Image _lateOffsetImage;

		[SerializeField]
		private CanvasGroup _noneCanvasGroup;

		[SerializeField]
		private UIGekisouJudgementView _gekisouJudgementView;

		private Dictionary<NoteSimulateJudgement, Tween> _mainTweens;

		private Tween _gekisouTween;

		private Tween _subFastTween;

		private Tween _subLateTween;

		private Tween _subNoneTween;

		private Tween _subAssistTween;

		private Tween _currentMainTween;

		private float _showDuration;

		private bool _isJudgeOffsetMsDisplay;

		private string _offsetMsFormat;

		public int LaneCenterIndex { get; private set; }

		public bool IsActive { get; private set; }

		public void Initialize(IReadOnlyDictionary<NoteSimulateJudgement, Sprite> judgementSprites, LiveJudgementSpriteAsset judgementSpriteAsset, GekisouJudgeSpriteAsset gekisouJudgeSpriteAsset, float showDuration, bool isJudgeOffsetMsDisplay)
		{
			_showDuration = showDuration;
			_isJudgeOffsetMsDisplay = isJudgeOffsetMsDisplay;
			_offsetMsFormat = SingletonBehaviour<LocalizeManager>.Instance.GetLocalizedText("ui_live_judgement_offset_ms_formart");
			if (judgementSpriteAsset != null)
			{
				_fastOffsetImage.sprite = judgementSpriteAsset.FastSprite;
				_lateOffsetImage.sprite = judgementSpriteAsset.LateSprite;
			}
			NoteSimulateJudgement[] array = new NoteSimulateJudgement[6]
			{
				NoteSimulateJudgement.Perfect,
				NoteSimulateJudgement.Great,
				NoteSimulateJudgement.Good,
				NoteSimulateJudgement.Bad,
				NoteSimulateJudgement.Miss,
				NoteSimulateJudgement.Just
			};
			_mainTweens = new Dictionary<NoteSimulateJudgement, Tween>(array.Length);
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new IndexOutOfRangeException();
					}
					Image[] judgementImages = _judgementImages;
					if ((uint)num2 >= (uint)judgementImages.Length)
					{
						throw new IndexOutOfRangeException();
					}
					if (judgementSprites == null)
					{
						throw new NullReferenceException();
					}
					NoteSimulateJudgement key = array[(nint)num2];
					judgementImages[(nint)num2].sprite = judgementSprites[key];
					_judgementImages[(nint)num2].SetNativeSize();
					_judgementImageCanvasGroups[(nint)num2].alpha = 0f;
					Tween tween = CreateTween(_judgementImageCanvasGroups[(nint)num2]);
					Tween tween2 = tween.OnComplete(() =>
					{
						IsActive = false;
					});
					_mainTweens[key] = tween;
					num = array.Length;
					if (num3 + 1 >= num)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
			_fastCanvasGroup.alpha = 0f;
			_lateCanvasGroup.alpha = 0f;
			_assistCanvasGroup.alpha = 0f;
			if (_noneCanvasGroup != null)
			{
				_noneCanvasGroup.alpha = 0f;
			}
			_subFastTween = CreateTween(_fastCanvasGroup);
			_subLateTween = CreateTween(_lateCanvasGroup);
			if (_noneCanvasGroup != null)
			{
				_subNoneTween = CreateTween(_noneCanvasGroup);
			}
			_subAssistTween = CreateTween(_assistCanvasGroup);
			_fastOffsetText.gameObject.SetActiveFast(active: false);
			_lateOffsetText.gameObject.SetActiveFast(active: false);
			if (_noneOffsetText != null)
			{
				_noneOffsetText.gameObject.SetActiveFast(active: false);
			}
			_fastOffsetImage.gameObject.SetActiveFast(active: false);
			_lateOffsetImage.gameObject.SetActiveFast(active: false);
			_gekisouJudgementView.Initialize(gekisouJudgeSpriteAsset);
			_gekisouJudgementView.SetActive(isActive: false);
			_gekisouTween = CreateTween(_gekisouJudgementView.CanvasGroup);
			_gekisouTween.OnComplete(() =>
			{
				IsActive = false;
			});
		}

		public void Show(int laneCenterIndex, Vector2 laneAnchoredPos, NoteSimulateJudgement judgement)
		{
			_currentMainTween?.Complete();
			LaneCenterIndex = laneCenterIndex;
			IsActive = true;
			((RectTransform)transform).anchoredPosition = laneAnchoredPos;
			_currentMainTween = _mainTweens[judgement];
			_currentMainTween.Restart();
		}

		public void ShowGekisou(int laneCenterIndex, Vector2 laneAnchoredPos, NoteSimulateJudgement judgement, int accuracyPercent)
		{
			_currentMainTween?.Complete();
			LaneCenterIndex = laneCenterIndex;
			IsActive = true;
			((RectTransform)transform).anchoredPosition = laneAnchoredPos;
			_gekisouJudgementView.SetPercent(judgement, accuracyPercent);
			_currentMainTween = _gekisouTween;
			_currentMainTween.Restart();
		}

		public void ShowSubTiming(NoteSimulateJudgementTiming timing, int judgeOffsetMs)
		{
			Tween t;
			switch (timing)
			{
			default:
				return;
			case NoteSimulateJudgementTiming.Fast:
				_fastOffsetText.gameObject.SetActiveFast(_isJudgeOffsetMsDisplay);
				_fastOffsetImage.gameObject.SetActiveFast(!_isJudgeOffsetMsDisplay);
				if (_isJudgeOffsetMsDisplay)
				{
					SetOffsetMsText(_fastOffsetText, judgeOffsetMs);
				}
				t = _subFastTween;
				break;
			case NoteSimulateJudgementTiming.Late:
				_lateOffsetText.gameObject.SetActiveFast(_isJudgeOffsetMsDisplay);
				_lateOffsetImage.gameObject.SetActiveFast(!_isJudgeOffsetMsDisplay);
				if (_isJudgeOffsetMsDisplay)
				{
					SetOffsetMsText(_lateOffsetText, judgeOffsetMs);
				}
				t = _subLateTween;
				break;
			case NoteSimulateJudgementTiming.None:
				if (!_isJudgeOffsetMsDisplay || !(_noneCanvasGroup != null) || !(_noneOffsetText != null) || Mathf.Abs(judgeOffsetMs) > 1)
				{
					return;
				}
				_noneOffsetText.gameObject.SetActiveFast(active: true);
				SetOffsetMsText(_noneOffsetText, judgeOffsetMs);
				t = _subNoneTween;
				break;
			}
			t.Restart();
		}

		public void ShowSubAssist()
		{
			_subAssistTween.Restart();
		}

		public void KillTweens()
		{
			foreach (Tween value in _mainTweens.Values)
			{
				value.Kill();
			}
			_gekisouTween?.Kill();
			_subFastTween?.Kill();
			_subLateTween?.Kill();
			_subNoneTween?.Kill();
			_subAssistTween?.Kill();
		}

		private Tween CreateTween(CanvasGroup canvasGroup)
		{
			Sequence s = DOTween.Sequence().Append(canvasGroup.DOFade(1f, 0f));
			Transform target = canvasGroup.transform;
			float showDuration = _showDuration;
			float x = Vector3.one.x;
			float y = Vector3.one.y;
			float z = Vector3.one.z;
			return s.Join(target.DOPunchScale(new Vector3
			{
				x = x * 0.2f,
				y = y * 0.2f,
				z = z * 0.2f
			}, showDuration * 0.5f, 1).SetEase(Ease.OutBack)).AppendInterval(_showDuration * 0.5f).Append(canvasGroup.DOFade(0f, 0f))
				.SetAutoKill(autoKillOnCompletion: false)
				.SetLink(gameObject)
				.Pause();
		}

		private void SetOffsetMsText(UIText target, int offsetMs)
		{
			target.SetText(_offsetMsFormat, (offsetMs < 0) ? (-offsetMs) : offsetMs);
		}
	}
}

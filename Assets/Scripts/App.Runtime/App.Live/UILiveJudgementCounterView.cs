using System;
using App.LiveLogic;
using FTLiveSimulator;
using Fwk.UI;
using ManualLayout;
using UnityEngine;

namespace App.Live
{
	public class UILiveJudgementCounterView : UIPart
	{
		[SerializeField]
		private UIText _missCountText;

		[SerializeField]
		private UIText _badCountText;

		[SerializeField]
		private UIText _goodCountText;

		[SerializeField]
		private UIText _greatCountText;

		[SerializeField]
		private UIText _perfectCountText;

		[SerializeField]
		private UIText _justCountText;

		[SerializeField]
		private ManualVerticalLayoutGroup _manualVerticalLayoutGroup;

		[SerializeField]
		private GameObject _justCellObject;

		[SerializeField]
		private float _fillZeroAlpha = 0.16f;

		private int _missCount;

		private int _badCount;

		private int _goodCount;

		private int _greatCount;

		private int _perfectCount;

		private int _justCount;

		private bool _isEnabled;

		public void Initialize(IReadOnlyLiveViewSettings viewSettings, bool showJust)
		{
			_isEnabled = viewSettings.IsShowJudgementDetail;
			gameObject.SetActiveFast(_isEnabled);
			if (_isEnabled)
			{
				_justCellObject.SetActiveFast(showJust);
				_manualVerticalLayoutGroup.SetLayout();
				_goodCount = 0;
				_greatCount = 0;
				_missCount = 0;
				_badCount = 0;
				_perfectCount = 0;
				_justCount = 0;
				RefreshAllTexts();
			}
		}

		public void StateInitialize()
		{
			if (_isEnabled)
			{
				_goodCount = 0;
				_greatCount = 0;
				_missCount = 0;
				_badCount = 0;
				_perfectCount = 0;
				_justCount = 0;
				RefreshAllTexts();
			}
		}

		public void AddJudgement(IReadOnlyLiveExecutorFrameResult frameResult)
		{
			if (!_isEnabled)
			{
				return;
			}
			ReadOnlySpan<int> currentFrameJudgementNoteIdList = frameResult.GetCurrentFrameJudgementNoteIdList();
			if (currentFrameJudgementNoteIdList.Length < 1)
			{
				return;
			}
			float? num = null;
			long num2 = 0L;
			while (true)
			{
				switch (frameResult.GetNoteState(currentFrameJudgementNoteIdList[(int)num2]).JudgementResult.Judgement)
				{
				case NoteSimulateJudgement.Good:
				{
					int goodCount = _goodCount;
					UIText goodCountText = _goodCountText;
					float fillZeroAlpha6 = _fillZeroAlpha;
					_goodCount = goodCount + 1;
					goodCountText.SetZeroFillNumber(goodCount + 1, 4, null, fillZeroAlpha6, "<mspace=0.57em>");
					break;
				}
				case NoteSimulateJudgement.Bad:
				{
					int badCount = _badCount;
					UIText badCountText = _badCountText;
					float fillZeroAlpha5 = _fillZeroAlpha;
					_badCount = badCount + 1;
					badCountText.SetZeroFillNumber(badCount + 1, 4, null, fillZeroAlpha5, "<mspace=0.57em>");
					break;
				}
				case NoteSimulateJudgement.Miss:
				{
					int missCount = _missCount;
					UIText missCountText = _missCountText;
					float fillZeroAlpha4 = _fillZeroAlpha;
					_missCount = missCount + 1;
					missCountText.SetZeroFillNumber(missCount + 1, 4, null, fillZeroAlpha4, "<mspace=0.57em>");
					break;
				}
				case NoteSimulateJudgement.Just:
				{
					int justCount = _justCount;
					UIText justCountText = _justCountText;
					float fillZeroAlpha3 = _fillZeroAlpha;
					_justCount = justCount + 1;
					justCountText.SetZeroFillNumber(justCount + 1, 4, null, fillZeroAlpha3, "<mspace=0.57em>");
					break;
				}
				case NoteSimulateJudgement.Perfect:
				{
					int perfectCount = _perfectCount;
					UIText perfectCountText = _perfectCountText;
					float fillZeroAlpha2 = _fillZeroAlpha;
					_perfectCount = perfectCount + 1;
					perfectCountText.SetZeroFillNumber(perfectCount + 1, 4, null, fillZeroAlpha2, "<mspace=0.57em>");
					break;
				}
				case NoteSimulateJudgement.Great:
				{
					int greatCount = _greatCount;
					UIText greatCountText = _greatCountText;
					float fillZeroAlpha = _fillZeroAlpha;
					_greatCount = greatCount + 1;
					greatCountText.SetZeroFillNumber(greatCount + 1, 4, null, fillZeroAlpha, "<mspace=0.57em>");
					break;
				}
				}
				if (num2 + 1L == (uint)currentFrameJudgementNoteIdList.Length)
				{
					break;
				}
				num2++;
			}
		}

		private void RefreshAllTexts()
		{
			float fillZeroAlpha = _fillZeroAlpha;
			UIText missCountText = _missCountText;
			int missCount = _missCount;
			float? num = null;
			missCountText.SetZeroFillNumber(missCount, 4, null, fillZeroAlpha, "<mspace=0.57em>");
			UITextExtensions.SetZeroFillNumber(_badCountText, _badCount, 4, null, _fillZeroAlpha, "<mspace=0.57em>");
			UITextExtensions.SetZeroFillNumber(_goodCountText, _goodCount, 4, null, _fillZeroAlpha, "<mspace=0.57em>");
			UITextExtensions.SetZeroFillNumber(_greatCountText, _greatCount, 4, null, _fillZeroAlpha, "<mspace=0.57em>");
			UITextExtensions.SetZeroFillNumber(_perfectCountText, _perfectCount, 4, null, _fillZeroAlpha, "<mspace=0.57em>");
			UITextExtensions.SetZeroFillNumber(_justCountText, _justCount, 4, null, _fillZeroAlpha, "<mspace=0.57em>");
		}
	}
}

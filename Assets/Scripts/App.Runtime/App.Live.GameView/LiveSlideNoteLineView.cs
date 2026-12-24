using System.Collections.Generic;
using FTLiveSimulator;
using UnityEngine;

namespace App.Live.GameView
{
	public class LiveSlideNoteLineView : LiveNoteLineViewBase
	{
		[SerializeField]
		private LiveSlideNoteLineOffsetView _offsetViewPrefab;

		private LiveSlideNoteLineOffsetView _offsetViewInstance;

		private bool _showOffset;

		public override LiveNoteLineViewType LineType => LiveNoteLineViewType.Slide;

		protected override void OnInitialize(Vector3 spawnPosition, IReadOnlyLiveNoteJudgementRoot judgmentRoot, IReadOnlyJudgementAreaOffsetSettings judgementAreaOffsetSettings, float noteDisplayTimeOffset, float laneTopPositionY, float noteSpeed)
		{
			if (_showOffset = LiveDebugServiceLocator.Config.IsNoteOffsetDebugEnabled())
			{
				_offsetViewInstance = Object.Instantiate(_offsetViewPrefab, transform);
				_offsetViewInstance.Initialize(spawnPosition, judgmentRoot, judgementAreaOffsetSettings, noteDisplayTimeOffset, laneTopPositionY, noteSpeed);
			}
		}

		protected override void OnApplyNoteLine(IReadOnlyList<LiveNoteLineViewUnitParam> unitParamList)
		{
			if (_showOffset)
			{
				_offsetViewInstance.ApplyNoteLine(unitParamList);
			}
		}

		protected override void OnUpdateView(int timeMs)
		{
			if (_showOffset)
			{
				_offsetViewInstance.UpdateView(timeMs);
			}
		}
	}
}

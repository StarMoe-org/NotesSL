using FTLiveSimulator;
using UnityEngine;

namespace App.Live.GameView
{
	public class LiveSlideNoteLineOffsetView : LiveNoteLineViewBase
	{
		public override LiveNoteLineViewType LineType => LiveNoteLineViewType.Undefined;

		protected override float ConvertWidth(float width)
		{
			Vector2 judgementAreaOffset = _judgementAreaOffsetSettings.GetJudgementAreaOffset(JudgementAreaOffsetType.Slide, width);
			return judgementAreaOffset.x + judgementAreaOffset.x + width;
		}
	}
}

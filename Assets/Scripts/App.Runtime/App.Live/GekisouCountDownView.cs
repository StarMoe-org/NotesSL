using UnityEngine;

namespace App.Live
{
	public class GekisouCountDownView : GekisouCountDownViewBase
	{
		[SerializeField]
		private SpriteRenderer _nextGekisouMissionTextRenderer;

		protected override void SetMissionSprite(Sprite sprite)
		{
			_nextGekisouMissionTextRenderer.sprite = sprite;
		}
	}
}

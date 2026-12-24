using UnityEngine;
using UnityEngine.UI;

namespace App.Live
{
	public class UIGekisouCountDownView : GekisouCountDownViewBase
	{
		[SerializeField]
		private Image _nextGekisouMissionTextImage;

		protected override void SetMissionSprite(Sprite sprite)
		{
			_nextGekisouMissionTextImage.sprite = sprite;
		}
	}
}

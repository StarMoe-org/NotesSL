using UnityEngine;

namespace App.Live
{
	public class WorldSpriteNumberUnit : WorldLayoutGroupElement
	{
		[SerializeField]
		private SpriteRenderer _renderer;

		public void SetActive(bool isActive)
		{
			gameObject.SetActive(isActive);
		}

		public void SetSprite(Sprite sprite)
		{
			_renderer.sprite = sprite;
		}
	}
}

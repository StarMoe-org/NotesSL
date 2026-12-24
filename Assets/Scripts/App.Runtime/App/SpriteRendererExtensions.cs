using UnityEngine;

namespace App
{
	public static class SpriteRendererExtensions
	{
		public static void SetSpritePreservingSize(this SpriteRenderer renderer, Sprite? sprite)
		{
			Vector2 size = renderer.size;
			renderer.sprite = sprite;
			renderer.size = size;
		}
	}
}

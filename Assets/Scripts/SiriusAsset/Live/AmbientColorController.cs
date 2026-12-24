using UnityEngine;

namespace Live
{
	[RequireComponent(typeof(Animator))]
	public sealed class AmbientColorController : MonoBehaviour
	{
		[SerializeField]
		private Color _ambientStageColor = new Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[SerializeField]
		private Color _ambientCharacterColor = new Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		public Color AmbientStageColor => _ambientStageColor;

		public Color AmbientCharacterColor => _ambientCharacterColor;
	}
}

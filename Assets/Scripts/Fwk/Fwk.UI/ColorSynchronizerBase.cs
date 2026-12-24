using UnityEngine;

namespace Fwk.UI
{
	public abstract class ColorSynchronizerBase : SynchronizerBase<Color>
	{
		[SerializeField]
		private ColorIdentifier _identifier = new ColorIdentifier();

		public override IdentifierBase Identifier => _identifier;

		public void SetIdentifier(ColorIdentifier identifier)
		{
			_identifier = identifier;
			SyncColor();
		}

		protected internal override bool TryGetValue(out Color value)
		{
			Color color;
			bool result;
			if (ColorDefinition.Instance != null)
			{
				if (ColorDefinition.Instance.TryGetColor(Identifier.Value, out var value2))
				{
					color = value2.Color;
					result = true;
				}
				else
				{
					Color color2 = new Color
					{
						r = 1f,
						g = 1f,
						b = 1f,
						a = 1f
					};
					result = false;
					color = color2;
				}
			}
			else
			{
				Color color3 = new Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				};
				result = false;
				color = color3;
			}
			value = color;
			return result;
		}
	}
}

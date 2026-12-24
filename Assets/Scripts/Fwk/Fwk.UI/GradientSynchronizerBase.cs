using UnityEngine;

namespace Fwk.UI
{
	public abstract class GradientSynchronizerBase : SynchronizerBase<Gradient>
	{
		[SerializeField]
		private GradientIdentifier _identifier = new GradientIdentifier();

		public override IdentifierBase Identifier => _identifier;

		protected internal override bool TryGetValue(out Gradient value)
		{
			Gradient gradient;
			bool result;
			if (ColorDefinition.Instance != null)
			{
				if (!ColorDefinition.Instance.TryGetGradient(Identifier.Value, out var value2))
				{
					gradient = new Gradient();
					result = false;
				}
				else
				{
					gradient = value2.Gradient;
					result = true;
				}
			}
			else
			{
				gradient = new Gradient();
				result = false;
			}
			value = gradient;
			return result;
		}
	}
}

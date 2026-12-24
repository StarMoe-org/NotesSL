using Fwk.Generic;
using UnityEngine;

namespace Fwk.UI
{
	public class ColorDefinitionProvider : SingletonBehaviour<ColorDefinitionProvider>
	{
		[SerializeField]
		private ColorDefinition _colorDefinition;

		internal ColorDefinition Definition => _colorDefinition;
	}
}

using System;
using System.Collections.Generic;
using Fwk.Generic;
using UnityEngine;

namespace Fwk.UI
{
	[Serializable]
	public class ColorDefinition : ScriptableObject
	{
		private static ColorDefinition s_instance;

		[SerializeField]
		private List<ColorEntity> _colors = new List<ColorEntity>();

		[SerializeField]
		private List<GradientEntity> _gradients = new List<GradientEntity>();

		public static ColorDefinition Instance
		{
			get
			{
				if (s_instance == null)
				{
					if (SingletonBehaviour<ColorDefinitionProvider>.ExistsInstance())
					{
						s_instance = SingletonBehaviour<ColorDefinitionProvider>.Instance.Definition;
					}
					else
					{
						Debug.LogWarning("ColorDefinition is not loaded.");
					}
				}
				return s_instance;
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ReloadDomain()
		{
			s_instance = null;
		}

		public bool TryGetColor(string id, out ColorEntity value)
		{
			value = _colors.Find((ColorEntity x) => x.Id == id);
			return value != null;
		}

		public bool TryGetGradient(string id, out GradientEntity value)
		{
			value = _gradients.Find((GradientEntity x) => x.Id == id);
			return value != null;
		}
	}
}

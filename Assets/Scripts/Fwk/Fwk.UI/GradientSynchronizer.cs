using UnityEngine;

namespace Fwk.UI
{
	public abstract class GradientSynchronizer<T> : GradientSynchronizerBase where T : Component
	{
		[SerializeField]
		[HideInInspector]
		private T _component;

		protected T Component
		{
			get
			{
				if (_component == null)
				{
					_component = GetComponent<T>();
				}
				return _component;
			}
		}
	}
}

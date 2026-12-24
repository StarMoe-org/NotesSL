using System;
using UnityEngine;

namespace Fwk.UI
{
	public class ColorSynchronizer<T> : ColorSynchronizerBase where T : Component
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

		public override bool SyncColor()
		{
			throw new NotImplementedException();
		}
	}
}

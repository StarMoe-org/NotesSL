using System;
using UnityEngine;

namespace Fwk.UI
{
	[Serializable]
	public abstract class IdentifierBase
	{
		[SerializeField]
		private string _value;

		public string Value
		{
			get
			{
				return _value;
			}
			set
			{
				_value = value;
			}
		}
	}
}

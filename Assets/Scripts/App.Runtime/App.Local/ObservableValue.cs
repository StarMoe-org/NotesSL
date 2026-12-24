using System;
using UnityEngine;

namespace App.Local
{
	[Serializable]
	public class ObservableValue<T>
	{
		[SerializeField]
		private T _value;

		public T Value => _value;

		public ObservableValue(T value)
		{
			_value = value;
		}
	}
}

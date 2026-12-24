using System;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public class MasterParameter : MasterDataModel<string>
	{
		[SerializeField]
		private string _type;

		[SerializeField]
		private string _value;

		public string Value => _value;

		public T GetValue<T>()
		{
			if (TryGetValue<T>(out var value))
			{
				return value;
			}
			throw new ArgumentException("Unsupported type " + typeof(T));
		}

		public bool TryGetValue<T>(out T value)
		{
			object obj;
			if (typeof(T) == typeof(int) && _type == "Int32" && int.TryParse(_value, out var result))
			{
				obj = result;
			}
			else if (typeof(T) == typeof(string) && _type == "String")
			{
				obj = _value;
			}
			else
			{
				if (!(typeof(T) == typeof(long)))
				{
					value = default;
					return false;
				}
				if (!(_type == "Int64"))
				{
					value = default;
					return false;
				}
				if (!long.TryParse(_value, out var result2))
				{
					value = default;
					return false;
				}
				obj = result2;
			}
			T val;
			if (obj != null)
			{
				val = (T)((obj is T) ? obj : null);
				if (val == null)
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				val = default;
			}
			value = val;
			if (obj != null && (T)((obj is T) ? obj : null) == null)
			{
				throw new InvalidCastException();
			}
			return true;
		}
	}
}

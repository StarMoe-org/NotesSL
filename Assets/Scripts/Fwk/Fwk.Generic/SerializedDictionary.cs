using System;
using System.Collections.Generic;
using UnityEngine;

namespace Fwk.Generic
{
	[Serializable]
	public class SerializedDictionary<TK, TV> : Dictionary<TK, TV>, ISerializationCallbackReceiver
	{
		[Serializable]
		internal class KeyValue
		{
			public TK Key;

			public TV Value;

			public KeyValue(TK key, TV value)
			{
				Key = key;
				Value = value;
			}
		}

		[SerializeField]
		private List<KeyValue> _list;

		public virtual TK DefaultKey => default;

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			Clear();
			foreach (KeyValue item in _list)
			{
				this[(!ContainsKey(item.Key)) ? item.Key : DefaultKey] = item.Value;
			}
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
			_list = new List<KeyValue>(Count);
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				KeyValuePair<TK, TV> current = enumerator.Current;
				_list.Add(new KeyValue(current.Key, current.Value));
			}
		}
	}
}

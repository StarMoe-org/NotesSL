using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Mingle
{
	public abstract class SerializableDictionary
	{
	}
	[Serializable]
	public class SerializableDictionary<TKey, TValue> : SerializableDictionary, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, ISerializationCallbackReceiver
	{
		[Serializable]
		private struct Entry
		{
			public TKey Key;

			public TValue Value;
		}

		[SerializeField]
		private Entry[] _items;

		[NonSerialized]
		private List<(Entry, int)> _duplicatesAndNulls;

		[NonSerialized]
		private Dictionary<TKey, TValue> _dictionary;

		private ICollection<KeyValuePair<TKey, TValue>> DictionaryAsCollection
		{
			get
			{
				Dictionary<TKey, TValue> dictionary = _dictionary;
				if (dictionary == null)
				{
					_dictionary = CreateDictionary();
					dictionary = _dictionary;
				}
				return dictionary;
			}
		}

		public TValue this[TKey key]
		{
			get
			{
				Dictionary<TKey, TValue> dictionary = _dictionary;
				if (dictionary == null)
				{
					_dictionary = CreateDictionary();
					dictionary = _dictionary;
				}
				return dictionary[key];
			}
			set
			{
				Dictionary<TKey, TValue> dictionary = _dictionary;
				if (dictionary == null)
				{
					_dictionary = CreateDictionary();
					dictionary = _dictionary;
				}
				dictionary[key] = value;
			}
		}

		public int Count
		{
			get
			{
				Dictionary<TKey, TValue> dictionary = _dictionary;
				if (dictionary == null)
				{
					_dictionary = CreateDictionary();
					dictionary = _dictionary;
				}
				return dictionary.Count;
			}
		}

		public bool IsReadOnly => false;

		public Dictionary<TKey, TValue>.ValueCollection Values
		{
			get
			{
				Dictionary<TKey, TValue> dictionary = _dictionary;
				if (dictionary == null)
				{
					_dictionary = CreateDictionary();
					dictionary = _dictionary;
				}
				return dictionary.Values;
			}
		}

		ICollection<TKey> IDictionary<TKey, TValue>.Keys
		{
			get
			{
				Dictionary<TKey, TValue> dictionary = _dictionary;
				if (dictionary == null)
				{
					_dictionary = CreateDictionary();
					dictionary = _dictionary;
				}
				return dictionary.Keys;
			}
		}

		ICollection<TValue> IDictionary<TKey, TValue>.Values
		{
			get
			{
				Dictionary<TKey, TValue> dictionary = _dictionary;
				if (dictionary == null)
				{
					_dictionary = CreateDictionary();
					dictionary = _dictionary;
				}
				return dictionary.Values;
			}
		}

		public void Add(TKey key, TValue value)
		{
			Dictionary<TKey, TValue> dictionary = _dictionary;
			if (dictionary == null)
			{
				_dictionary = CreateDictionary();
				dictionary = _dictionary;
			}
			dictionary.Add(key, value);
		}

		public virtual void Clear()
		{
			_duplicatesAndNulls?.Clear();
			Dictionary<TKey, TValue> dictionary = _dictionary;
			if (dictionary == null)
			{
				_dictionary = CreateDictionary();
				dictionary = _dictionary;
			}
			dictionary.Clear();
		}

		public bool ContainsKey(TKey key)
		{
			Dictionary<TKey, TValue> dictionary = _dictionary;
			if (dictionary == null)
			{
				_dictionary = CreateDictionary();
				dictionary = _dictionary;
			}
			return dictionary.ContainsKey(key);
		}

		public bool Remove(TKey key)
		{
			Dictionary<TKey, TValue> dictionary = _dictionary;
			if (dictionary == null)
			{
				_dictionary = CreateDictionary();
				dictionary = _dictionary;
			}
			return dictionary.Remove(key);
		}

		public bool TryGetValue(TKey key, out TValue value)
		{
			Dictionary<TKey, TValue> dictionary = _dictionary;
			if (dictionary == null)
			{
				_dictionary = CreateDictionary();
				dictionary = _dictionary;
			}
			return dictionary.TryGetValue(key, out value);
		}

		public Dictionary<TKey, TValue>.Enumerator GetEnumerator()
		{
			Dictionary<TKey, TValue> dictionary = _dictionary;
			if (dictionary == null)
			{
				_dictionary = CreateDictionary();
				dictionary = _dictionary;
			}
			return dictionary.GetEnumerator();
		}

		IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
		{
			Dictionary<TKey, TValue> dictionary = _dictionary;
			if (dictionary == null)
			{
				_dictionary = CreateDictionary();
				dictionary = _dictionary;
			}
			return dictionary.GetEnumerator();
		}

		void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> item)
		{
			DictionaryAsCollection.Add(item);
		}

		bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> item)
		{
			return DictionaryAsCollection.Contains(item);
		}

		void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
		{
			DictionaryAsCollection.CopyTo(array, arrayIndex);
		}

		bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> item)
		{
			return DictionaryAsCollection.Remove(item);
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			Dictionary<TKey, TValue> dictionary = _dictionary;
			if (dictionary == null)
			{
				_dictionary = CreateDictionary();
				dictionary = _dictionary;
			}
			return dictionary.GetEnumerator();
		}

		private Dictionary<TKey, TValue> CreateDictionary()
		{
			_duplicatesAndNulls?.Clear();
			Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>();
			bool isValueType = typeof(TKey).IsValueType;
			Entry[] items = _items;
			if (items != null)
			{
				long num = 0L;
				int num2 = 0;
				while (num < items.Length)
				{
					TKey key = items[(nint)num].Key;
					Entry item = items[(nint)num];
					TValue value = item.Value;
					if ((!isValueType && dictionary.Comparer.Equals(key, default)) || dictionary.ContainsKey(key))
					{
						List<(Entry, int)> duplicatesAndNulls = _duplicatesAndNulls;
						if (duplicatesAndNulls == null)
						{
							_duplicatesAndNulls = new List<(Entry, int)>();
							duplicatesAndNulls = _duplicatesAndNulls;
						}
						(Entry, int) tuple = default;
						tuple = (item, num2);
						int count = duplicatesAndNulls.Count;
						duplicatesAndNulls.Add(tuple);
					}
					else
					{
						dictionary.Add(key, value);
					}
					items = _items;
					num++;
					num2++;
				}
				return dictionary;
			}
			return dictionary;
		}

		public void Store()
		{
			int count = Count;
			int num = _duplicatesAndNulls?.Count ?? 0;
			Entry[] items = _items;
			if (items != null)
			{
				if (num + count != items.Length)
				{
					Array.Resize(ref _items, num + count);
				}
			}
			else
			{
				Array.Resize(ref _items, num + count);
			}
			Dictionary<TKey, TValue>.Enumerator enumerator = GetEnumerator();
			int num2 = -2;
			try
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<TKey, TValue> current = enumerator.Current;
					_items[num2 + 2] = new Entry
					{
						Key = current.Key,
						Value = current.Value
					};
					num2++;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			List<(Entry, int)> duplicatesAndNulls = _duplicatesAndNulls;
			if (duplicatesAndNulls == null)
			{
				return;
			}
			List<(Entry, int)>.Enumerator enumerator2 = duplicatesAndNulls.GetEnumerator();
			int num3 = num2 + 1;
			try
			{
				while (enumerator2.MoveNext())
				{
					(Entry, int) current2 = enumerator2.Current;
					long num4 = 0L;
					int num5 = 0;
					Entry[] items2;
					while (true)
					{
						items2 = _items;
						if (num3 + num4 <= current2.Item2)
						{
							break;
						}
						int num6 = items2.Length;
						if ((uint)(num2 + num5) >= (uint)num6)
						{
							throw new IndexOutOfRangeException();
						}
						if ((uint)(num3 + num5) >= (uint)num6)
						{
							throw new IndexOutOfRangeException();
						}
						items2[(nint)(num3 + (num4 & 0xFFFFFFFFFFFFFFFL))] = items2[(nint)(num3 + (num4 & 0xFFFFFFFFFFFFFFFL) + -1L)];
						num4 += -1L;
						num5 += -1;
					}
					items2[current2.Item2] = current2.Item1;
					num3++;
					num2++;
				}
			}
			finally
			{
				enumerator2.Dispose();
			}
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			_dictionary = null;
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
			Store();
		}
	}
}

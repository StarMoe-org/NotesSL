using System.Collections.Generic;

namespace Fwk.Resource.Cache
{
	public class SimpleLruCache<T> : IResourceCache<T> where T : ICachedResource
	{
		private readonly Dictionary<string, LinkedListNode<T>> _cache = new Dictionary<string, LinkedListNode<T>>();

		private readonly LinkedList<T> _history = new LinkedList<T>();

		private readonly int _capacity;

		public SimpleLruCache(int capacity)
		{
			_capacity = capacity;
		}

		public void Push(T resource)
		{
			string key = resource.Key;
			if (_cache.TryGetValue(key, out var value))
			{
				if ((object)value.Value != (object)resource)
				{
					resource.Dispose();
					return;
				}
				_history.Remove(value);
				_history.AddLast(value);
				return;
			}
			LinkedListNode<T> value2 = _history.AddLast(resource);
			_cache[key] = value2;
			if (_cache.Count > _capacity)
			{
				LinkedListNode<T> first = _history.First;
				if (first != null)
				{
					string key2 = first.Value.Key;
					_history.RemoveFirst();
					bool flag = _cache.Remove(key2);
					first.Value.Dispose();
				}
			}
		}

		public bool TryPop(string filePath, out T resource)
		{
			bool flag = _cache.Remove(filePath, out var value);
			if (flag)
			{
				_history.Remove(value);
				resource = value.Value;
			}
			else
			{
				resource = default;
			}
			return flag;
		}

		public void Clear()
		{
			foreach (LinkedListNode<T> value in _cache.Values)
			{
				value.Value.Dispose();
			}
			_cache.Clear();
			_history.Clear();
		}
	}
}

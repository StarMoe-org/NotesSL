namespace Fwk.Resource.Cache
{
	public interface IResourceCache<T>
	{
		void Push(T resource);

		bool TryPop(string key, out T resource);

		void Clear();
	}
}

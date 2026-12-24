namespace Fwk.Resource.Cache
{
	public interface ICachedResource
	{
		string Key { get; }

		void Dispose();
	}
}

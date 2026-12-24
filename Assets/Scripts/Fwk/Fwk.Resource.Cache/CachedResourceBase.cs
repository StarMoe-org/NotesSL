namespace Fwk.Resource.Cache
{
	public abstract class CachedResourceBase : ICachedResource
	{
		string ICachedResource.Key => GetKey();

		protected abstract string GetKey();

		public abstract void Dispose();
	}
}

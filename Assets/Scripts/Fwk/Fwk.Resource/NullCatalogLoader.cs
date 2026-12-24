using System.Threading;
using Cysharp.Threading.Tasks;

namespace Fwk.Resource
{
	public class NullCatalogLoader : ICatalogLoader
	{
		public UniTask LoadAsync(CancellationToken token)
		{
			return UniTask.CompletedTask;
		}

		public void Unload()
		{
		}
	}
}

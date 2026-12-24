using System.Threading;
using Cysharp.Threading.Tasks;

namespace Fwk.Resource
{
	public interface ICatalogLoader
	{
		UniTask LoadAsync(CancellationToken token);

		void Unload();
	}
}

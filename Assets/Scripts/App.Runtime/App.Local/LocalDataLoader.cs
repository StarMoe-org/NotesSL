using Cysharp.Threading.Tasks;
using Fwk.Local;

namespace App.Local
{
	public sealed class LocalDataLoader : LocalDataLoaderBase<LocalDataLoader, LocalCacheData>, ILocalAppDataLoader, ILocalDataLoader
	{
		protected override string SaveFileName { get; } = "cache";

		public override void OnUpdate()
		{
			base.OnUpdate();
		}
	}
}

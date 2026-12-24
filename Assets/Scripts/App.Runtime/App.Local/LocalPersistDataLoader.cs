using Fwk.Local;

namespace App.Local
{
	public class LocalPersistDataLoader : LocalDataLoaderBase<LocalPersistDataLoader, LocalPersistData>
	{
		protected override string SaveFileName { get; } = "local_important";
	}
}

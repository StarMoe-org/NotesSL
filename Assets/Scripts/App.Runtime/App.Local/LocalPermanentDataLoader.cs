using Fwk.Local;

namespace App.Local
{
	public class LocalPermanentDataLoader : LocalDataLoaderBase<LocalPermanentDataLoader, LocalPermanentData>
	{
		protected override string SaveFileName { get; } = "local_permanent";
	}
}

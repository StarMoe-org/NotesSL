namespace CriWare.Assets
{
	public interface ICriFileAssetImpl : ICriAssetImpl
	{
		string Path { get; }

		CriFsBinder Binder { get; }
	}
}

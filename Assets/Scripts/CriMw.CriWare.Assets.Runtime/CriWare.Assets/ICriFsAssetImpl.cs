namespace CriWare.Assets
{
	public interface ICriFsAssetImpl : ICriAssetImpl
	{
		CriFsBinder Binder { get; }

		int ContentId { get; }
	}
}

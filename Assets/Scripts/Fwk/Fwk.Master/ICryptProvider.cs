namespace Fwk.Master
{
	public interface ICryptProvider
	{
		byte[] Decrypt(byte[] data);

		byte[] Encrypt(byte[] data);
	}
}

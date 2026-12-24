using Fwk.Master;
using Fwk.UnityCipher;

namespace Fwk.Crypt
{
	public abstract class CryptProviderBase : ICryptProvider
	{
		protected abstract byte[] Salt { get; }

		protected abstract byte[] Key { get; }

		protected abstract byte[] IV { get; }

		public byte[] Decrypt(byte[] data)
		{
			return RijndaelEncryption.FixedDecrypt(data, Key, IV);
		}

		public byte[] Encrypt(byte[] data)
		{
			return RijndaelEncryption.FixedEncrypt(data, Salt, Key, IV);
		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Fwk.UnityCipher
{
	public static class RijndaelEncryption
	{
		private static int s_bufferKeySize = 32;

		private static int s_blockSize = 256;

		private static int s_keySize = 256;

		private static RijndaelManaged SetupRijndaelManaged
		{
			get
			{
				RijndaelManaged rijndaelManaged = new RijndaelManaged();
				rijndaelManaged.BlockSize = s_blockSize;
				rijndaelManaged.KeySize = s_keySize;
				rijndaelManaged.Mode = CipherMode.CBC;
				rijndaelManaged.Padding = PaddingMode.PKCS7;
				return rijndaelManaged;
			}
		}

		public static byte[] FixedEncrypt(byte[] src, byte[] fixedSalt, byte[] fixedKey, byte[] fixedIv)
		{
			RijndaelManaged setupRijndaelManaged = SetupRijndaelManaged;
			setupRijndaelManaged.Key = fixedKey;
			setupRijndaelManaged.IV = fixedIv;
			using ICryptoTransform cryptoTransform = setupRijndaelManaged.CreateEncryptor(setupRijndaelManaged.Key, setupRijndaelManaged.IV);
			byte[] collection = cryptoTransform.TransformFinalBlock(src, 0, src.Length);
			List<byte> list = new List<byte>(fixedSalt);
			list.AddRange(setupRijndaelManaged.IV);
			list.AddRange(collection);
			return list.ToArray();
		}

		public static byte[] FixedDecrypt(byte[] src, byte[] fixedKey, byte[] fixedIv)
		{
			RijndaelManaged setupRijndaelManaged = SetupRijndaelManaged;
			setupRijndaelManaged.Key = fixedKey;
			setupRijndaelManaged.IV = fixedIv;
			int num = s_bufferKeySize;
			int num2 = (num & 0x7FFFFFFF) << 1;
			int num3 = src.Length;
			if (num3 - num2 > 0)
			{
				using (ICryptoTransform cryptoTransform = setupRijndaelManaged.CreateDecryptor(setupRijndaelManaged.Key, setupRijndaelManaged.IV))
				{
					int num4 = (num & 0x7FFFFFFF) << 1;
					return cryptoTransform.TransformFinalBlock(src, num4, num3 - num4);
				}
			}
			throw new ArgumentException($"Encrypted data is too short. length={src.Length}, expected > {num2}");
		}
	}
}

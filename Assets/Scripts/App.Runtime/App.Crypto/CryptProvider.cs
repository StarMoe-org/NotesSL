using Fwk.Crypt;

namespace App.Crypto
{
	public class CryptProvider : CryptProviderBase
	{
		protected override byte[] Salt { get; } = new byte[32]
		{
			181, 11, 35, 165, 253, 98, 140, 61, 195, 134,
			247, 72, 143, 129, 214, 176, 69, 11, 140, 137,
			103, 21, 116, 245, 90, 58, 216, 21, 241, 11,
			142, 48
		};

		protected override byte[] Key { get; } = new byte[32]
		{
			5, 50, 121, 28, 81, 10, 8, 235, 126, 222,
			107, 70, 198, 186, 113, 234, 154, 162, 163, 207,
			182, 120, 165, 149, 248, 157, 103, 200, 165, 228,
			147, 182
		};

		protected override byte[] IV { get; } = new byte[32]
		{
			155, 148, 201, 30, 36, 42, 86, 46, 151, 252,
			213, 5, 183, 90, 81, 41, 178, 184, 6, 50,
			162, 105, 3, 76, 249, 66, 236, 114, 147, 212,
			137, 161
		};
	}
}

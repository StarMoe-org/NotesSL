using System;
using System.Security.Cryptography;

public static class UuidV7Generator
{
	private static readonly RandomNumberGenerator Rng = RandomNumberGenerator.Create();

	public static Guid NewUuidV7()
	{
		byte[] bytes = new byte[16];
		Rng.GetBytes(bytes);

		long unixMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		// Microsoft Guid constructor expects Data1/Data2/Data3 little-endian in byte[16]
		// Populate standard RFC 9562 layout via Guid(int, short, short, byte[])
		int a = (int)((unixMs >> 16) & 0xFFFFFFFF);
		short b = (short)(unixMs & 0xFFFF);
		short c = (short)(0x7000 | ((bytes[6] & 0x0F) << 8) | bytes[7]);
		byte d = (byte)(0x80 | (bytes[8] & 0x3F));
		return new Guid(a, b, c, d, bytes[9], bytes[10], bytes[11], bytes[12], bytes[13], bytes[14], bytes[15]);
	}
}

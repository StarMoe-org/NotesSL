using System;
using System.IO;
using System.Security.Cryptography;

namespace Fwk.Crypt
{
	public class AssetBundleCryptStream : Stream
	{
		private readonly Stream? _baseStream;

		private readonly bool _leaveOpen;

		private readonly Aes? _aes;

		private readonly ICryptoTransform? _encryptor;

		private readonly byte[] _nonce;

		private readonly long _encryptedBoundary;

		private readonly byte[] _counterBlock = new byte[16];

		private readonly byte[] _keystream = new byte[16];

		public override bool CanRead => true;

		public override bool CanSeek => true;

		public override bool CanWrite => false;

		public override long Length => _baseStream.Length;

		public override long Position
		{
			get
			{
				return _baseStream.Position;
			}
			set
			{
				_baseStream.Position = value;
			}
		}

		public AssetBundleCryptStream(Stream baseStream, byte[] key, byte[] nonce, long encryptedBoundary = long.MaxValue, bool leaveOpen = false)
		{
			ArgumentException ex;
			if (baseStream != null)
			{
				if (key != null)
				{
					if (key.Length == 16)
					{
						if (nonce != null)
						{
							if (nonce.Length == 8)
							{
								if (baseStream.CanSeek)
								{
									if (baseStream.CanRead)
									{
										if ((ulong)encryptedBoundary >> 63 << 63 == 0L)
										{
											_baseStream = baseStream;
											_leaveOpen = leaveOpen;
											object obj = nonce.Clone();
											if (obj != null)
											{
												if (!(obj is byte[] nonce2))
												{
													throw new InvalidCastException();
												}
												_nonce = nonce2;
												if (!(obj is byte[]))
												{
													throw new InvalidCastException();
												}
											}
											else
											{
												_nonce = null;
											}
											_encryptedBoundary = encryptedBoundary;
											_aes = Aes.Create();
											_aes.Mode = CipherMode.ECB;
											_aes.Padding = PaddingMode.None;
											_aes.KeySize = 128;
											_aes.Key = key;
											_encryptor = _aes.CreateEncryptor();
											return;
										}
										ex = new ArgumentException("Boundary must be non-negative.", "encryptedBoundary");
									}
									else
									{
										ex = new ArgumentException("Base stream must be readable.", "baseStream");
									}
								}
								else
								{
									ex = new ArgumentException("Base stream must be seekable.", "baseStream");
								}
							}
							else
							{
								ex = new ArgumentException("Nonce must be 8 bytes.", "nonce");
							}
						}
						else
						{
							ex = new ArgumentNullException("nonce");
						}
					}
					else
					{
						ex = new ArgumentException("Key must be 16 bytes (AES-128).", "key");
					}
				}
				else
				{
					ex = new ArgumentNullException("key");
				}
			}
			else
			{
				ex = new ArgumentNullException("baseStream");
			}
			throw ex;
		}

		public override void Flush()
		{
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			ArgumentException ex;
			if (buffer != null)
			{
				if (!((uint)count >> 31 != 0 || (uint)offset >> 31 != 0))
				{
					if (count + offset <= buffer.Length)
					{
						long position = _baseStream.Position;
						int num = _baseStream.Read(buffer, offset, count);
						if (num >= 1)
						{
							ApplyKeystream(buffer, offset, num, position);
						}
						return num;
					}
					ex = new ArgumentOutOfRangeException();
				}
				else
				{
					ex = new ArgumentOutOfRangeException();
				}
			}
			else
			{
				ex = new ArgumentNullException("buffer");
			}
			throw ex;
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			return _baseStream.Seek(offset, origin);
		}

		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		private void ApplyKeystream(byte[] buffer, int bufferOffset, int count, long streamStartPos)
		{
			long encryptedBoundary = _encryptedBoundary;
			if (encryptedBoundary <= streamStartPos)
			{
				return;
			}
			long num = Math.Min(streamStartPos + count, encryptedBoundary);
			if ((int)(num & 0xFFFFFFFFL) - (int)(streamStartPos & 0xFFFFFFFFL) < 1)
			{
				return;
			}
			long num2 = (long)((ulong)((streamStartPos >= 0L) ? streamStartPos : (streamStartPos + 15L)) >> 4);
			long num3 = num2 << 4 >> 4;
			uint num4 = (uint)((int)(streamStartPos & 0xFFFFFFFFL) - ((int)(num2 & 0xFFFFFFFL) << 4));
			uint num5 = (uint)((int)(num & 0xFFFFFFFFL) - (int)(streamStartPos & 0xFFFFFFFFL));
			int num6 = bufferOffset;
			while (true)
			{
				GenerateKeystreamBlock(num3);
				int num7 = Math.Min((int)(16 - num4), (int)num5);
				if (num7 >= 1)
				{
					long num8 = (uint)num6;
					long num9 = num4;
					int num10 = num6;
					long num11 = (uint)num7;
					while (true)
					{
						if ((uint)num8 >= (uint)buffer.Length)
						{
							throw new IndexOutOfRangeException();
						}
						byte[] keystream = _keystream;
						if ((uint)num9 >= (uint)keystream.Length)
						{
							throw new IndexOutOfRangeException();
						}
						byte b = buffer[num10];
						buffer[num10] = (byte)(keystream[num4] ^ b);
						if (num11 == 1L)
						{
							break;
						}
						num8++;
						num9++;
						num10++;
						num4++;
						num11 += -1L;
					}
				}
				if ((int)num5 - num7 <= 0)
				{
					break;
				}
				num3++;
				num4 = 0u;
				num5 -= (uint)num7;
				num6 = num7 + num6;
			}
		}

		private void GenerateKeystreamBlock(long blockIndex)
		{
			Buffer.BlockCopy(_nonce, 0, _counterBlock, 0, 8);
			long num = 47L;
			int num2 = 15;
			long num3 = blockIndex;
			while (true)
			{
				byte[] counterBlock = _counterBlock;
				if ((uint)(num + -32L) >= (uint)counterBlock.Length)
				{
					throw new IndexOutOfRangeException();
				}
				counterBlock[num2] = (byte)(num3 & 0xFFL);
				if (num + -1L == 39L)
				{
					break;
				}
				num += -1L;
				num2 += -1;
				num3 = (long)((ulong)num3 >> 8);
			}
			_encryptor.TransformBlock(_counterBlock, 0, 16, _keystream, 0);
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				_encryptor?.Dispose();
				_aes?.Dispose();
				if (_leaveOpen)
				{
					base.Dispose(disposing: false);
					return;
				}
				Stream baseStream = _baseStream;
				if (baseStream == null)
				{
					base.Dispose(disposing: false);
					return;
				}
				baseStream.Dispose();
			}
			base.Dispose(disposing: false);
		}
	}
}

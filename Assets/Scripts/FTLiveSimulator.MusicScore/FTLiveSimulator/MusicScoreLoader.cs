using System;
using System.IO;
using System.IO.Compression;

namespace FTLiveSimulator
{
	public static class MusicScoreLoader
	{
		public static IMusicScoreConverter.Result Load(int startNoteId, byte[] musicScoreBytes, int slideNoteComboRhythmicUnit, bool isMirror = false)
		{
			if (musicScoreBytes != null)
			{
				int num = musicScoreBytes.Length;
				if (num == 0)
				{
					return new IMusicScoreConverter.Result(null, "譜面バイナリが空です", isError: true);
				}
				byte[] jsonBytes;
				if (num < 2)
				{
					jsonBytes = musicScoreBytes;
				}
				else
				{
					if (musicScoreBytes[0] != 31)
					{
						return new SsMusicScoreConverter().Load(startNoteId, musicScoreBytes, slideNoteComboRhythmicUnit, isMirror);
					}
					if (musicScoreBytes[1] != 139)
					{
						return new SsMusicScoreConverter().Load(startNoteId, musicScoreBytes, slideNoteComboRhythmicUnit, isMirror);
					}
					jsonBytes = Decompress(musicScoreBytes);
				}
				return new SsMusicScoreConverter().Load(startNoteId, jsonBytes, slideNoteComboRhythmicUnit, isMirror);
			}
			return new IMusicScoreConverter.Result(null, "譜面バイナリが空です", isError: true);
		}

		private static byte[] Decompress(byte[] compressed)
		{
			using MemoryStream stream = new MemoryStream(compressed);
			GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress);
			byte[] result = default;
			Exception ex3;
			try
			{
				result = null;
				MemoryStream memoryStream = new MemoryStream();
				result = null;
				Exception ex2;
				try
				{
					gZipStream.CopyTo(memoryStream);
					result = memoryStream.ToArray();
				}
				catch (Exception ex)
				{
					ex2 = ex;
					result = null;
					goto IL_007e;
				}
				ex2 = null;
				IL_007e:
				((IDisposable)memoryStream)?.Dispose();
				if (ex2 != null)
				{
					throw ex2;
				}
				ex3 = null;
			}
			catch (Exception ex4)
			{
				ex3 = ex4;
			}
			((IDisposable)gZipStream)?.Dispose();
			if (ex3 != null)
			{
				throw ex3;
			}
			return result;
		}
	}
}

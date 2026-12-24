using CriWare.Assets;
using Fwk.Resource;
using UnityEngine;

namespace App.Video
{
	internal sealed class MemberCardVideoPartEntry
	{
		private readonly ResourceHandle<CriManaUsmAsset> _handle;

		public MemberCardVideoPart Part { get; }

		public CriManaUsmAsset Asset { get; }

		public bool IsValid { get; }

		public uint MaxChunkSize { get; }

		public double DurationSeconds { get; }

		public Vector2 DisplaySize { get; }

		public MemberCardVideoPartEntry(MemberCardVideoPart part, ResourceHandle<CriManaUsmAsset> handle)
		{
			_handle = handle;
			Part = part;
			Asset = handle?.GetAsset();
			CriManaUsmAsset.ManaMovieInfo manaMovieInfo = ((Asset != null) ? Asset.MovieInfo : null);
			IsValid = (manaMovieInfo != null) & (Asset != null);
			double num;
			if (manaMovieInfo != null)
			{
				uint maxChunkSize = manaMovieInfo.maxChunkSize;
				uint framerateN = manaMovieInfo.framerateN;
				MaxChunkSize = maxChunkSize;
				if (framerateN != 0)
				{
					uint framerateD = manaMovieInfo.framerateD;
					num = (double)manaMovieInfo.totalFrames * (double)framerateD / (double)framerateN;
				}
				else
				{
					num = 0.0;
				}
			}
			else
			{
				MaxChunkSize = 0u;
				num = 0.0;
			}
			CriManaUsmAsset usmAsset = Asset;
			DurationSeconds = num;
			if (!usmAsset.TryGetDisplaySize(out var displaySize))
			{
				DisplaySize = Vector2.zero;
			}
			else
			{
				DisplaySize = displaySize;
			}
		}

		public void Dispose()
		{
			_handle?.Dispose();
		}
	}
}

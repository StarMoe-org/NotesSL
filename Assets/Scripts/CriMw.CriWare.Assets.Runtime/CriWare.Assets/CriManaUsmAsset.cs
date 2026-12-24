using System;
using CriWare.CriMana;
using UnityEngine;

namespace CriWare.Assets
{
	public class CriManaUsmAsset : CriAssetBase
	{
		[Serializable]
		public class ManaMovieInfo : MovieInfo
		{
		}

		[Serializable]
		public class MovieAssetInfo
		{
			[SerializeField]
			public bool loop;

			[SerializeField]
			public bool audioBaseConcatenation = true;

			[SerializeField]
			public bool additive;

			[SerializeField]
			public bool ambisonics;
		}

		[SerializeField]
		internal ManaMovieInfo movieInfo;

		[SerializeField]
		internal MovieAssetInfo assetInfo;

		public virtual ManaMovieInfo MovieInfo => movieInfo;

		public virtual MovieAssetInfo AssetInfo => assetInfo;
	}
}

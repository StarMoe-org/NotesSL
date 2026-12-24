using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Crypt;
using UnityEngine;

namespace Fwk.Resource
{
	public static class AssetDownloadHelper
	{
		public static UniTask<long> GetDownloadSize(string address, CancellationToken cancellationToken)
		{
			return AssetBundleCryptDownloadSize.GetAsync(AddressableConsts.ResolveAddress(address), cancellationToken);
		}
	}
}

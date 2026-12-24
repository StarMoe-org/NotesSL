using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;

namespace Fwk.Resource
{
	public static class AddressableConsts
	{
		public static string ResolveAddress(string address)
		{
			if (TryResolveAddressInternal(address, preferLocal: false, out var resolved))
			{
				return resolved;
			}
			UnityEngine.Debug.LogWarning("[Addressable] カタログにアドレスが見つかりません: " + address);
			return address;
		}

		public static bool TryResolveAddress(string address, out string resolved)
		{
			return TryResolveAddressInternal(address, preferLocal: false, out resolved);
		}

		public static string ResolveAddressForLoad(string address)
		{
			if (TryResolveAddressInternal(address, preferLocal: false, out var resolved))
			{
				return resolved;
			}
			UnityEngine.Debug.LogWarning("[Addressable] カタログにアドレスが見つかりません: " + address);
			return address;
		}

		private static bool TryResolveAddressInternal(string address, bool preferLocal, out string resolved)
		{
			string text;
			bool result;
			if (preferLocal || !LocateInternal(address))
			{
				text = "Emb" + address;
				if (LocateInternal(text))
				{
					result = true;
				}
				else if (preferLocal)
				{
					if (LocateInternal(address))
					{
						text = address;
						result = true;
					}
					else
					{
						text = address;
						result = false;
					}
				}
				else
				{
					text = address;
					result = false;
				}
			}
			else
			{
				text = address;
				result = true;
			}
			resolved = text;
			return result;
		}

		private static bool LocateInternal(string address)
		{
			sbyte b;
			sbyte b2;
			using (IEnumerator<IResourceLocator> enumerator = Addressables.ResourceLocators.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						b = 0;
						b2 = 0;
						break;
					}
					if (!enumerator.Current.Locate(address, typeof(object), out var locations))
					{
						continue;
					}
					if (locations == null)
					{
						b2 = 0;
						b = 1;
					}
					else
					{
						byte b3 = (byte)(((locations.Count > 0) ? 1u : 0u) & 1u);
						b = 1;
						b2 = (sbyte)b3;
					}
					break;
				}
			}
			return (byte)(sbyte)((byte)b & (byte)b2) != 0;
		}
	}
}

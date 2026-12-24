using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Fwk.Utility;
using UnityEngine;

namespace Fwk.Crypt
{
	internal static class AssetBundleCryptCacheIndex
	{
		private static readonly HashSet<string> Entries = new HashSet<string>(StringComparer.Ordinal);

		private static readonly HashSet<string> RemovedBeforeBuild = new HashSet<string>(StringComparer.Ordinal);

		private static readonly object Gate = new object();

		private static bool _built;

		internal static Func<IEnumerable<string>> InventoryLoader { get; set; } = EnumerateCacheDirectory;

		internal static bool Contains(string cacheFileName)
		{
			object gate = Gate;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				Monitor.Enter(gate, ref lockTaken);
				EnsureBuilt();
				return Entries.Contains(cacheFileName);
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(gate);
				}
			}
		}

		internal static void Add(string cacheFileName)
		{
			object gate = Gate;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				Monitor.Enter(gate, ref lockTaken);
				bool flag = Entries.Add(cacheFileName);
				if (!_built)
				{
					bool flag2 = RemovedBeforeBuild.Remove(cacheFileName);
				}
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(gate);
				}
			}
		}

		internal static void Remove(string cacheFileName)
		{
			object gate = Gate;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				Monitor.Enter(gate, ref lockTaken);
				bool flag = Entries.Remove(cacheFileName);
				if (!_built)
				{
					bool flag2 = RemovedBeforeBuild.Add(cacheFileName);
				}
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(gate);
				}
			}
		}

		internal static void Invalidate()
		{
			object gate = Gate;
			bool lockTaken = default;
			Exception ex2;
			try
			{
				lockTaken = false;
				Monitor.Enter(gate, ref lockTaken);
				Entries.Clear();
				RemovedBeforeBuild.Clear();
			}
			catch (Exception ex)
			{
				ex2 = ex;
				goto IL_006e;
			}
			_built = false;
			ex2 = null;
			IL_006e:
			if (lockTaken)
			{
				Monitor.Exit(gate);
			}
			if (ex2 == null)
			{
				return;
			}
			throw ex2;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetOnPlayStart()
		{
			Invalidate();
		}

		private static void EnsureBuilt()
		{
			if (!_built)
			{
				Materialize(InventoryLoader());
			}
		}

		private static void Materialize(IEnumerable<string> cacheFileNames)
		{
			Entries.UnionWith(cacheFileNames);
			Entries.ExceptWith(RemovedBeforeBuild);
			RemovedBeforeBuild.Clear();
			_built = true;
		}

		private static IEnumerable<string> EnumerateCacheDirectory()
		{
			string path = LongPathUtility.ToExtendedPathIfNeeded(AssetBundleCryptResource.GetEncryptedCacheDir());
			if (Directory.Exists(path))
			{
				return CollectInventory(Directory.GetFiles(path));
			}
			return Array.Empty<string>();
		}

		internal static List<string> CollectInventory(IReadOnlyCollection<string> paths)
		{
			List<string> list = new List<string>(paths.Count);
			foreach (string path in paths)
			{
				if (TryGetCacheFileName(path, out string fileName) && !fileName.EndsWith(".partial", StringComparison.Ordinal))
				{
					list.Add(fileName);
				}
			}
			return list;
		}

		internal static bool TryGetCacheFileName(string path, out string fileName)
		{
			RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
			try
			{
				fileName = Path.GetFileName(path);
			}
			catch (Exception ex)
			{
				if (ex is ArgumentException)
				{
					Debug.LogError("[AssetBundleCryptCache] ファイル名を取り出せない項目を飛ばす: " + EscapeControlChars(path) + " (" + ex.Message + ")");
					fileName = null;
					return false;
				}
				throw ex;
			}
			return true;
		}

		private static string EscapeControlChars(string value)
		{
			StringBuilder stringBuilder = new StringBuilder(value.Length);
			if (value.Length >= 1)
			{
				int num = 0;
				while (true)
				{
					char c = value[num];
					if (char.IsControl(c))
					{
						StringBuilder stringBuilder2 = stringBuilder.Append("\\u").Append(((int)c).ToString("X4"));
					}
					else
					{
						StringBuilder stringBuilder3 = stringBuilder.Append(c);
					}
					if (num + 1 >= value.Length)
					{
						break;
					}
					num++;
				}
			}
			return stringBuilder.ToString();
		}
	}
}

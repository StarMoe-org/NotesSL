using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

namespace CriWare
{
	public class Common
	{
		private static GameObject _managerObject;

		public static string streamingAssetsPath
		{
			get
			{
				if (Application.platform == RuntimePlatform.Android)
				{
					return "";
				}
				return Application.streamingAssetsPath;
			}
		}

		public static GameObject managerObject
		{
			get
			{
				if (_managerObject == null)
				{
					_managerObject = GameObject.Find("/CRIWARE");
					if (_managerObject == null)
					{
						_managerObject = new GameObject("CRIWARE");
					}
					Object.DontDestroyOnLoad(_managerObject);
				}
				return _managerObject;
			}
		}

		public static bool IsStreamingAssetsPath(string path)
		{
			if (Path.IsPathRooted(path))
			{
				return false;
			}
			return (uint)path.IndexOf(':') >> 31 != 0;
		}

		public static bool CheckBinaryVersionCompatibility()
		{
			int num = CRIWARE7CD14A65();
			if (num != 38147840)
			{
				Debug.LogError("CRI runtime library is not compatible. Confirm the version number.");
			}
			return num == 38147840;
		}

		public static uint GetFsMemoryUsage()
		{
			return CriFsPlugin.CRIWARE2A04260D();
		}

		public static uint GetAtomMemoryUsage()
		{
			return CriAtomPlugin.CRIWARE3638AB60();
		}

		public static uint GetManaMemoryUsage()
		{
			return CriManaPlugin.CRIWARE45BE1C3D();
		}

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE7CD14A65)]
		public static extern int CRIWARE7CD14A65();

		[DllImport("cri_ware_unity")]
		public static extern void criWareUnity_SetRenderingEventOffsetForMana(int offset);
	}
}

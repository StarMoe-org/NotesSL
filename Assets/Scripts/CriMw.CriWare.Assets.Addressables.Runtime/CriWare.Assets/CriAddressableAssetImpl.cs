using System;
using System.IO;
using UnityEngine;

namespace CriWare.Assets
{
	[Serializable]
	public class CriAddressableAssetImpl : ICriFileAssetImpl, ICriAssetImpl
	{
		[SerializeField]
		private string fileName;

		[SerializeField]
		internal CriAddressablesAnchor anchor;

		[SerializeField]
		private string _originalId;

		[SerializeField]
		internal string _bundleName;

		private string CachePath
		{
			get
			{
				string bundleName = _bundleName;
				if (bundleName == null)
				{
					bundleName = fileName;
				}
				string text = CriAddressables.Filename2CachePath(bundleName);
				if (!string.IsNullOrEmpty(text))
				{
#if !UNITY_STANDALONE
					if (text.Contains(Application.streamingAssetsPath))
					{
						text = text.Replace(Application.streamingAssetsPath, string.Empty);
						while (text[0] == '/')
						{
							text = text.Remove(0, 1);
						}
						return text;
					}
#endif
					return text;
				}
				string bundleName2 = _bundleName;
				if (bundleName2 == null)
				{
					bundleName2 = fileName;
				}
				throw new Exception("[CRIWARE] cache path not found. This resource may have to rebuild. (" + bundleName2 + ")");
			}
		}

		public string Path
		{
			get
			{
				if (anchor == null)
				{
					return CachePath;
				}
				throw new Exception("[CRIWARE] CRI Addressables is being referenced from built-in resources. (" + fileName + ")\nPlease access it using Addressables API.");
			}
		}

		public CriFsBinder Binder => CriAddressables.Filename2Binder(_bundleName);

		public void OnEnable()
		{
		}

		public void OnDisable()
		{
		}
	}
}

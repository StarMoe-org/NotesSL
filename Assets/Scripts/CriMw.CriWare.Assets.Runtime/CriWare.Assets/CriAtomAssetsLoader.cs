using System;
using System.Collections.Generic;

namespace CriWare.Assets
{
	public class CriAtomAssetsLoader
	{
		public class CueSheet
		{
			public string Name { get; private set; }

			public CriAtomAcbAsset AcbAsset { get; private set; }

			public int ReferenceCount { get; internal set; }

			public CueSheet(string name, CriAtomAcbAsset asset)
			{
				Name = name;
				AcbAsset = asset;
				ReferenceCount = 0;
			}
		}

		private static CriAtomAssetsLoader _instance;

		private List<CueSheet> _cueSheets = new List<CueSheet>();

		public static CriAtomAssetsLoader Instance
		{
			get
			{
				CriAtomAssetsLoader criAtomAssetsLoader = _instance;
				if (criAtomAssetsLoader == null)
				{
					criAtomAssetsLoader = (_instance = new CriAtomAssetsLoader());
				}
				return criAtomAssetsLoader;
			}
		}

		public IEnumerable<CueSheet> CueSheets => _cueSheets;

		public CueSheet GetCueSheet(CriAtomAcbAsset asset)
		{
			CueSheet cueSheet;
			using (IEnumerator<CueSheet> enumerator = ((IEnumerable<CueSheet>)_cueSheets).GetEnumerator())
			{
				do
				{
					if (!enumerator.MoveNext())
					{
						cueSheet = null;
						break;
					}
					cueSheet = enumerator.Current;
				}
				while (!(cueSheet.AcbAsset == asset));
			}
			return cueSheet;
		}

		public CueSheet GetCueSheet(string name)
		{
			CueSheet cueSheet;
			using (IEnumerator<CueSheet> enumerator = ((IEnumerable<CueSheet>)_cueSheets).GetEnumerator())
			{
				do
				{
					if (!enumerator.MoveNext())
					{
						cueSheet = null;
						break;
					}
					cueSheet = enumerator.Current;
				}
				while (!(cueSheet.Name == name));
			}
			return cueSheet;
		}

		public void AddCueSheet(CriAtomAcbAsset acbAsset, string name)
		{
			CueSheet cueSheet = GetCueSheet(acbAsset);
			if (cueSheet == null)
			{
				cueSheet = new CueSheet(name, acbAsset);
				_cueSheets.Add(cueSheet);
				acbAsset.LoadAsync();
			}
			cueSheet.ReferenceCount += 1;
		}

		public static void AddCueSheet(CriAtomAcbAsset acbAsset)
		{
			Instance.AddCueSheet(acbAsset, acbAsset.name);
		}

		public static void ReleaseCueSheet(CriAtomAcbAsset acbAsset, bool unloadImmediate = true)
		{
			CriAtomAssetsLoader instance = Instance;
			CueSheet cueSheet = Instance.GetCueSheet(acbAsset);
			if (instance == null)
			{
				throw new NullReferenceException();
			}
			if (cueSheet != null)
			{
				cueSheet.ReferenceCount += -1;
				if (unloadImmediate)
				{
					instance.UnloadUnusedCueSheetsInternal();
				}
			}
		}

		public static void ReleaseCueSheet(string name, bool unloadImmediate = true)
		{
			CriAtomAssetsLoader instance = Instance;
			CueSheet cueSheet = Instance.GetCueSheet(name);
			if (instance == null)
			{
				throw new NullReferenceException();
			}
			if (cueSheet != null)
			{
				cueSheet.ReferenceCount += -1;
				if (unloadImmediate)
				{
					instance.UnloadUnusedCueSheetsInternal();
				}
			}
		}

		public void ReleaseCueSheet(CueSheet cueSheet, bool unloadImmediate)
		{
			if (cueSheet != null)
			{
				cueSheet.ReferenceCount += -1;
				if (unloadImmediate)
				{
					UnloadUnusedCueSheetsInternal();
				}
			}
		}

		internal void UnloadUnusedCueSheetsInternal()
		{
			int num = _cueSheets.Count;
			if (num + -1 < 0)
			{
				return;
			}
			while (true)
			{
				if (_cueSheets[num + -1].ReferenceCount <= 0)
				{
					_cueSheets[num + -1].AcbAsset.Unload();
					_cueSheets.RemoveAt(num + -1);
				}
				if (num + -1 <= 0)
				{
					break;
				}
				num += -1;
			}
		}

		public static void UnloadUnusedCueSheets()
		{
			Instance.UnloadUnusedCueSheetsInternal();
		}
	}
}

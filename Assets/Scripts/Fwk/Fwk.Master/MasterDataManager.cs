using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Fwk.Download;
using Fwk.GameLoop;
using Fwk.Generic;
using Fwk.UI;
using Fwk.Utility;
using UnityEngine;
using UnityEngine.Networking;
using ZLinq;

namespace Fwk.Master
{
	public class MasterDataManager : SingletonBase<MasterDataManager>
	{
		public static readonly UTF8Encoding EncodeSetting = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true, throwOnInvalidBytes: true);

		private readonly List<IMasterLoader> _masterLoaders = new List<IMasterLoader>();

		private IDownloadErrorHandler _errorHandler;

		private string _localStorageDirPath;

		private string _persistentPath;

		private string _streamingAssetsPath;

		/// <summary>ReNotes：主数据改从别处来时，按表名给出整张表的 JSON；返回 null 则读游戏自己的 .bin。会在工作线程上调用。</summary>
		public static Func<string, string> TableText;

		public ICryptProvider CryptProvider { get; private set; }

		public MasterLoadPhase StatusLoaded { get; private set; }

		public bool IsReadingEmbedded { get; private set; }

		private string PersistentPath
		{
			get
			{
				string text = _persistentPath;
				if (text == null)
				{
					text = (_persistentPath = Application.persistentDataPath);
				}
				return text;
			}
		}

		public void Boot(ICryptProvider cryptProvider, IDownloadErrorHandler errorHandler = null)
		{
			StatusLoaded = MasterLoadPhase.None;
			CryptProvider = cryptProvider;
			_errorHandler = errorHandler;
			_persistentPath = Application.persistentDataPath;
			_streamingAssetsPath = Application.streamingAssetsPath;
			_localStorageDirPath = GetLocalStorageDirPath();
		}

		public void RegisterLoader(IMasterLoader loader)
		{
			if (!_masterLoaders.Contains(loader))
			{
				_masterLoaders.Add(loader);
			}
		}

		private string GetLocalStorageDirPath()
		{
			return string.Concat(PersistentPath + "/", "Master");
		}

		public string GetLocalStorageBinFilePath(string fileName)
		{
			return _localStorageDirPath + "/" + fileName + ".bin";
		}

		public string GetLoadBinFilePath(string fileName)
		{
			if (IsReadingEmbedded)
			{
				return GetEmbeddedCopyDirPath() + "/" + fileName + ".bin";
			}
			return GetLocalStorageBinFilePath(fileName);
		}

		private string GetEmbeddedCopyDirPath()
		{
			return _localStorageDirPath + "/Embedded";
		}
	}
}

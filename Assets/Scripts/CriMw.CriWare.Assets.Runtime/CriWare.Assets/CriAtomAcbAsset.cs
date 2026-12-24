using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace CriWare.Assets
{
	public class CriAtomAcbAsset : CriAssetBase
	{
		[SerializeField]
		internal CriAtomAwbAsset awb;

		[SerializeField]
		internal CriAtomAwbAsset[] additionalAwbs;

		internal CriAtomExAcb _handle;

		internal CriAtomExAcbLoader asyncLoader;

		public virtual CriAtomAwbAsset Awb => awb;

		public CriAtomExAcb Handle
		{
			get
			{
				if (!CriAtomPlugin.IsLibraryInitialized())
				{
					return null;
				}
				if (_handle == null)
				{
					CriAtomExAcbLoader criAtomExAcbLoader = asyncLoader;
					if (criAtomExAcbLoader == null)
					{
						return _handle;
					}
					if (criAtomExAcbLoader.GetStatus() != CriAtomExAcbLoader.Status.Complete)
					{
						return _handle;
					}
					_handle = asyncLoader.MoveAcb();
					asyncLoader.Dispose();
					asyncLoader = null;
					return _handle;
				}
				return _handle;
			}
		}

		[field: NonSerialized]
		public bool LoadRequested { get; private set; }

		public bool Loaded => (((int?)asyncLoader?.GetStatus()) ?? ((((_handle != null) ? 1 : 0) & 1) << 1)) == 2;

		public CriAtomExAcbLoader.Status Status => (CriAtomExAcbLoader.Status)(((int?)asyncLoader?.GetStatus()) ?? ((((_handle != null) ? 1 : 0) & 1) << 1));

		public event Action<CriAtomAcbAsset> OnLoaded;

		public void LoadAsync()
		{
			if (!LoadRequested)
			{
				if (InternalLoadAsync())
				{
					LoadRequested = true;
					return;
				}
				throw new Exception("[CRIWARE] Load Acb Failed");
			}
			throw new InvalidOperationException("[CRIWARE] " + name + " (CriAtomAcfAsset) is already loaded.");
		}

		public void Unload()
		{
			if (LoadRequested)
			{
				LoadRequested = false;
				InternalUnload();
			}
		}

		private bool InternalLoadAsync()
		{
			if (CriAtomPlugin.IsLibraryInitialized())
			{
				bool flag = string.IsNullOrEmpty(FilePath);
				Coroutine coroutine;
				if (flag)
				{
					if (Data == null)
					{
						return false;
					}
				}
				else
				{
					ICriAssetImpl criAssetImpl = Implementation;
					if (!(criAssetImpl is ICriFileAssetImpl))
					{
						throw new NullReferenceException();
					}
					CriFsBinder binder = (criAssetImpl as ICriFileAssetImpl).Binder;
					string filePath = FilePath;
					asyncLoader = ((!(Awb?.Implementation is ICriFileAssetImpl { Path: var path })) ? CriAtomExAcbLoader.LoadAcbFileAsync(binder, filePath, null) : CriAtomExAcbLoader.LoadAcbFileAsync(binder, filePath, path));
					if (Data == null)
					{
						if (!flag)
						{
							coroutine = CriAtomServer.instance.StartCoroutine(UpdateRoutine());
							return true;
						}
						return false;
					}
				}
				asyncLoader = CriAtomExAcbLoader.LoadAcbDataAsync(Data, (!(Awb?.Implementation is ICriFileAssetImpl criFileAssetImpl3)) ? null : criFileAssetImpl3.Binder, (!(Awb?.Implementation is ICriFileAssetImpl criFileAssetImpl4)) ? null : criFileAssetImpl4.Path);
				coroutine = CriAtomServer.instance.StartCoroutine(UpdateRoutine());
				return true;
			}
			return false;
		}

		private void InternalUnload()
		{
			CriAtomExAcbLoader criAtomExAcbLoader = asyncLoader;
			LoadRequested = false;
			criAtomExAcbLoader?.Dispose();
			asyncLoader = null;
			Handle?.Dispose();
			_handle = null;
		}

		private IEnumerator UpdateRoutine()
		{
			while (true)
			{
				CriAtomExAcbLoader criAtomExAcbLoader = asyncLoader;
				if (criAtomExAcbLoader != null)
				{
					if (criAtomExAcbLoader.GetStatus() == CriAtomExAcbLoader.Status.Complete)
					{
						break;
					}
					yield return null;
				}
				else
				{
					if (_handle != null)
					{
						break;
					}
					yield return null;
				}
			}
			CriAtomAwbAsset[] array = additionalAwbs;
			if (array == null)
			{
				array = Array.Empty<CriAtomAwbAsset>();
			}
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					AttachAwb(array[(nint)num]);
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
			}
			this.OnLoaded?.Invoke(this);
			this.OnLoaded = null;
		}

		private void OnDisable()
		{
			if (LoadRequested)
			{
				LoadRequested = false;
				InternalUnload();
			}
		}

		private void OnDestroy()
		{
			if (LoadRequested)
			{
				LoadRequested = false;
				InternalUnload();
			}
		}

		~CriAtomAcbAsset()
		{
			if (LoadRequested)
			{
				LoadRequested = false;
				try
				{
					InternalUnload();
					return;
				}
				finally
				{
				}
			}
		}

		public void AttachAwb(CriAtomAwbAsset awbAsset)
		{
			Handle?.AttachAwbFile(null, awbAsset.FilePath, awbAsset.name);
		}
	}
}

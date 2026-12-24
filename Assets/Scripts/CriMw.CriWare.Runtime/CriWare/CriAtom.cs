using System;
using System.Collections;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using AOT;
using UnityEngine;

namespace CriWare
{
	[AddComponentMenu("CRIWARE/CRI Atom")]
	public class CriAtom : CriMonoBehaviour
	{
		public enum SpeakerMapping
		{
			Auto,
			Monaural,
			Stereo,
			Ch5_1,
			Ch7_1,
			Ch5_1_2,
			Ch7_1_2,
			Ch7_1_4,
			Ch7_1_4_4,
			Ambisonics1p,
			Ambisonics2p,
			Ambisonics3p,
			Object,
			Custom
		}

		public string acfFile = "";

		public CriAtomCueSheet[] cueSheets = new CriAtomCueSheet[0];

		public string dspBusSetting = "";

		public bool dontDestroyOnLoad;

		private static CriAtomExSequencer.EventCallback eventUserCallback;

		private GCHandle acfRegisterGCHandle;

		public bool dontRemoveExistsCueSheet;

		internal static bool HasUserCallback => eventUserCallback != null;

		internal static bool HasBeatSyncCallback => CriAtom.beatsyncUserCbFunc != null;

		internal static bool HasCueLinkCallback => CriAtom.cueLinkUserCbFunc != null;

		private static CriAtom instance { get; set; }

		internal static event CriAtomExSequencer.EventCallback OnEventSequencerCallback
		{
			add
			{
				RegisterEventCallbackChain(value);
			}
			remove
			{
				UnregisterEventCallbackChain(value);
			}
		}

		private static event CriAtomExBeatSync.CbFunc beatsyncUserCbFunc;

		internal static event CriAtomExBeatSync.CbFunc OnBeatSyncCallback
		{
			add
			{
				RegisterBeatSyncCallbackChain(value);
			}
			remove
			{
				UnregisterBeatSyncCallbackChain(value);
			}
		}

		private static event CriAtomEx.CueLinkCbFunc cueLinkUserCbFunc;

		public static void AttachDspBusSetting(string settingName)
		{
			instance.dspBusSetting = settingName;
			if (string.IsNullOrEmpty(settingName))
			{
				CriAtomEx.DetachDspBusSetting();
			}
			else
			{
				CriAtomEx.AttachDspBusSetting(settingName);
			}
		}

		public static CriAtomCueSheet AddCueSheet(string name, string acbFile, string awbFile, CriFsBinder binder = null)
		{
			CriAtomCueSheet criAtomCueSheet = instance.AddCueSheetInternal(name, acbFile, awbFile, null);
			if (Application.isPlaying)
			{
				criAtomCueSheet.acb = instance.LoadAcbFile(binder, acbFile, awbFile);
			}
			return criAtomCueSheet;
		}

		public static void RemoveCueSheet(string name)
		{
			if (!(instance == null))
			{
				instance.RemoveCueSheetInternal(name);
			}
		}

		public void Setup()
		{
			if (instance != null && instance != this)
			{
				GameObject obj = instance.gameObject;
				instance.Shutdown();
				CriAtomEx.UnregisterAcf();
				UnityEngine.Object.Destroy(obj);
			}
			instance = this;
			CriAtomPlugin.InitializeLibrary();
			if (!string.IsNullOrEmpty(acfFile))
			{
				bool flag = CriAtomEx.RegisterAcf(null, Path.Combine(Common.streamingAssetsPath, acfFile));
			}
			if (!string.IsNullOrEmpty(dspBusSetting))
			{
				AttachDspBusSetting(dspBusSetting);
			}
			CriAtomCueSheet[] array = cueSheets;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					CriAtomCueSheet criAtomCueSheet = array[(nint)num];
					criAtomCueSheet.acb = LoadAcbFile(null, criAtomCueSheet.acbFile, criAtomCueSheet.awbFile);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			if (dontDestroyOnLoad)
			{
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
		}

		public void Shutdown()
		{
			CriAtomCueSheet[] array = cueSheets;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					CriAtomCueSheet criAtomCueSheet = array[(nint)num];
					CriAtomExAcb acb = criAtomCueSheet.acb;
					if (acb != null)
					{
						acb.Dispose();
						criAtomCueSheet.acb = null;
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			CriAtomPlugin.FinalizeLibrary();
			if (instance == this)
			{
				instance = null;
			}
		}

		private void Awake()
		{
			if (!(instance != null) || !(instance != this))
			{
				return;
			}
			GameObject obj;
			if (instance.acfFile != acfFile)
			{
				obj = instance.gameObject;
				instance.Shutdown();
				CriAtomEx.UnregisterAcf();
			}
			else
			{
				if (instance.dspBusSetting != dspBusSetting)
				{
					AttachDspBusSetting(dspBusSetting);
				}
				instance.MargeCueSheet(cueSheets, dontRemoveExistsCueSheet);
				obj = gameObject;
			}
			UnityEngine.Object.Destroy(obj);
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			if (!(instance != null))
			{
				Setup();
			}
		}

		private void OnDestroy()
		{
			if (!(this != instance))
			{
				if (CriAtom.beatsyncUserCbFunc != null)
				{
					CriAtom.beatsyncUserCbFunc = null;
					CriAtomPlugin.CRIWAREBB897EE9((nint)0);
				}
				if ((ulong)(nuint)(nint)(IntPtr)acfRegisterGCHandle != 0u)
				{
					CriAtomEx.UnregisterAcf();
					acfRegisterGCHandle.Free();
				}
				Shutdown();
			}
		}

		public override void CriInternalUpdate()
		{
		}

		public override void CriInternalLateUpdate()
		{
		}

		public CriAtomCueSheet GetCueSheetInternal(string name)
		{
			CriAtomCueSheet[] array = cueSheets;
			int num = 0;
			long num2 = 0L;
			CriAtomCueSheet criAtomCueSheet;
			while (true)
			{
				if (num < array.Length)
				{
					criAtomCueSheet = array[(nint)num2];
					if (criAtomCueSheet.name == name)
					{
						break;
					}
					array = cueSheets;
					num++;
					num2++;
					continue;
				}
				criAtomCueSheet = null;
				break;
			}
			return criAtomCueSheet;
		}

		public CriAtomCueSheet AddCueSheetInternal(string name, string acbFile, string awbFile, CriFsBinder binder)
		{
			CriAtomCueSheet[] array = new CriAtomCueSheet[cueSheets.Length + 1];
			cueSheets.CopyTo(array, 0);
			cueSheets = array;
			CriAtomCueSheet criAtomCueSheet = new CriAtomCueSheet();
			CriAtomCueSheet[] array2 = cueSheets;
			if (array2 == null)
			{
				throw new NullReferenceException();
			}
			if (criAtomCueSheet != null)
			{
				object obj = criAtomCueSheet;
				if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					throw new ArrayTypeMismatchException();
				}
			}
			int num = array2.Length;
			if ((long)(uint)num == 0L)
			{
				throw new IndexOutOfRangeException();
			}
			array2[num + -1] = criAtomCueSheet;
			if (string.IsNullOrEmpty(name))
			{
				criAtomCueSheet.name = Path.GetFileNameWithoutExtension(acbFile);
			}
			else
			{
				criAtomCueSheet.name = name;
			}
			criAtomCueSheet.acbFile = acbFile;
			criAtomCueSheet.awbFile = awbFile;
			return criAtomCueSheet;
		}

		public void RemoveCueSheetInternal(string name)
		{
			CriAtomCueSheet[] array = cueSheets;
			int num = 0;
			long num2 = 0L;
			bool flag = true;
			long num3 = 4294967295L;
			int num4 = -1;
			while (num < array.Length)
			{
				bool flag2 = name == array[(nint)num2].name;
				array = cueSheets;
				if (array == null)
				{
					throw new NullReferenceException();
				}
				int num5 = num + 1;
				long num6 = num2 + 1L;
				bool flag3 = (uint)((!flag2) ? num4 : num) >> 31 != 0;
				ulong num7 = (uint)((!flag2) ? num4 : num);
				num4 = ((!flag2) ? num4 : num);
				num3 = (long)num7;
				flag = flag3;
				num2 = num6;
				num = num5;
			}
			if (!flag)
			{
				CriAtomCueSheet criAtomCueSheet = array[(nint)num3];
				CriAtomExAcb acb = criAtomCueSheet.acb;
				if (acb != null)
				{
					acb.Dispose();
					criAtomCueSheet.acb = null;
					array = cueSheets;
				}
				CriAtomCueSheet[] destinationArray = new CriAtomCueSheet[array.Length + -1];
				Array.Copy(cueSheets, 0, destinationArray, 0, num4);
				CriAtomCueSheet[] array2 = cueSheets;
				Array.Copy(array2, num4 + 1, destinationArray, num4, array2.Length + ~num4);
				cueSheets = destinationArray;
			}
		}

		private void MargeCueSheet(CriAtomCueSheet[] newCueSheets, bool newDontRemoveExistsCueSheet)
		{
			if (!newDontRemoveExistsCueSheet)
			{
				CriAtomCueSheet[] array = cueSheets;
				int i = 0;
				while (i < array.Length)
				{
					if ((uint)Array.FindIndex(newCueSheets, (CriAtomCueSheet sheet) =>
					{
						if (sheet == null)
						{
							throw new NullReferenceException();
						}
						CriAtomCueSheet criAtomCueSheet3 = cueSheets[i];
						return sheet.name == criAtomCueSheet3.name;
					}) >> 31 << 31 == 0)
					{
						i++;
					}
					else
					{
						RemoveCueSheet(cueSheets[i].name);
					}
					array = cueSheets;
				}
			}
			if (newCueSheets.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				CriAtomCueSheet criAtomCueSheet = newCueSheets[(nint)num];
				if (GetCueSheetInternal(criAtomCueSheet.name) == null)
				{
					CriAtomCueSheet criAtomCueSheet2 = AddCueSheet(null, criAtomCueSheet.acbFile, criAtomCueSheet.awbFile);
				}
				if (num2 + 1 >= newCueSheets.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private CriAtomExAcb LoadAcbFile(CriFsBinder binder, string acbFile, string awbFile)
		{
			if (string.IsNullOrEmpty(acbFile))
			{
				return null;
			}
			string acbPath;
			string awbPath;
			if (binder != null)
			{
				bool flag = string.IsNullOrEmpty(awbFile);
				acbPath = acbFile;
				awbPath = awbFile;
			}
			else
			{
				acbPath = (Common.IsStreamingAssetsPath(acbFile) ? Path.Combine(Common.streamingAssetsPath, acbFile) : acbFile);
				if (string.IsNullOrEmpty(awbFile))
				{
					awbPath = awbFile;
				}
				else
				{
					if (!Common.IsStreamingAssetsPath(awbFile))
					{
						return CriAtomExAcb.LoadAcbFile(binder, acbPath, awbFile);
					}
					awbPath = Path.Combine(Common.streamingAssetsPath, awbFile);
				}
			}
			return CriAtomExAcb.LoadAcbFile(binder, acbPath, awbPath);
		}

		[MonoPInvokeCallback(typeof(CriAtomExSequencer.EventCallback))]
		private static void SequenceCallbackFromNative(ref CriAtomExSequencer.CriAtomExSequenceEventInfo criAtomExSequenceInfo)
		{
			eventUserCallback?.Invoke(ref criAtomExSequenceInfo);
		}

		[MonoPInvokeCallback(typeof(CriAtomExBeatSync.CbFunc))]
		public static void BeatSyncCallbackFromNative(ref CriAtomExBeatSync.Info info)
		{
			CriAtom.beatsyncUserCbFunc?.Invoke(ref info);
		}

		private static void RegisterEventCallbackChain(CriAtomExSequencer.EventCallback func)
		{
			CriAtomExSequencer.EventCallback eventCallback = eventUserCallback;
			if (eventCallback == null)
			{
				CriAtomPlugin.CRIWARE2B411B8D(Marshal.GetFunctionPointerForDelegate<CriAtomExSequencer.EventCallback>(SequenceCallbackFromNative));
				eventCallback = eventUserCallback;
			}
			Delegate obj = Delegate.Combine(eventCallback, func);
			if (obj is not null)
			{
				if (!(obj is CriAtomExSequencer.EventCallback))
				{
					throw new InvalidCastException();
				}
				eventUserCallback = obj as CriAtomExSequencer.EventCallback;
				if (!(obj is CriAtomExSequencer.EventCallback))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				eventUserCallback = null;
			}
		}

		private static void UnregisterEventCallbackChain(CriAtomExSequencer.EventCallback func)
		{
			Delegate obj = Delegate.Remove(eventUserCallback, func);
			if (obj is not null)
			{
				if (!(obj is CriAtomExSequencer.EventCallback))
				{
					throw new InvalidCastException();
				}
				eventUserCallback = obj as CriAtomExSequencer.EventCallback;
				if (!(obj is CriAtomExSequencer.EventCallback))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				eventUserCallback = null;
			}
			if (eventUserCallback == null)
			{
				CriAtomPlugin.CRIWARE2B411B8D((nint)0);
			}
		}

		private static void RegisterBeatSyncCallbackChain(CriAtomExBeatSync.CbFunc func)
		{
			if (CriAtom.beatsyncUserCbFunc == null)
			{
				CriAtomPlugin.CRIWAREBB897EE9(Marshal.GetFunctionPointerForDelegate<CriAtomExBeatSync.CbFunc>(BeatSyncCallbackFromNative));
			}
			beatsyncUserCbFunc += func;
		}

		private static void UnregisterBeatSyncCallbackChain(CriAtomExBeatSync.CbFunc func)
		{
			beatsyncUserCbFunc -= func;
			if (CriAtom.beatsyncUserCbFunc == null)
			{
				CriAtomPlugin.CRIWAREBB897EE9((nint)0);
			}
		}
	}
}

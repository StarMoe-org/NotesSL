using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace CriWare
{
	public class CriLipsAtomAnalyzer : CriDisposable, ICriLipsAnalyzeModule
	{
		public CriLipsMouth mouth;

		private IntPtr handle = (nint)0;

		private CriAtomExPlayer attachedPlayer;

		public IntPtr nativeHandle => handle;

		public bool isAvailable => (ulong)(nuint)(nint)handle != 0u;

		public override void Dispose()
		{
			bool flag = CriDisposableObjectManager.Unregister(this);
			IntPtr intPtr = handle;
			if ((ulong)(nuint)(nint)intPtr != 0u)
			{
				bool flag2 = criLipsAtomAnalyzer_DetachFromDspBus(intPtr);
				if (CriLipsAtomPlugin.IsAnalyzerAttachedToPlayer(this))
				{
					bool flag3 = DetachFromAtomExPlayer();
				}
				criLipsAtomAnalyzer_Destroy(handle);
				mouth.Dispose();
			}
			mouth = null;
			handle = (nint)0;
			GC.SuppressFinalize(this);
		}

		public bool DetachFromAtomExPlayer()
		{
			CriAtomExPlayer criAtomExPlayer = attachedPlayer;
			if (criAtomExPlayer != null && criAtomExPlayer.isAvailable)
			{
				CriLipsAtomPlugin.DetachAnalyzerFromPlayer(attachedPlayer, this);
				attachedPlayer = null;
				return true;
			}
			attachedPlayer = null;
			if ((ulong)(nuint)(nint)handle == 0u)
			{
				return true;
			}
			CriLipsAtomPlugin.DetachAnalyzerFromInvalidPlayer(this);
			return true;
		}

		public void GetOpenInfo(out CriLipsMouth.OpenInfo openInfo)
		{
			openInfo = default;
			criLipsAtomAnalyzer_GetOpenInfo(handle, ref openInfo);
		}

		~CriLipsAtomAnalyzer()
		{
			Dispose();
		}

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport("cri_lips_unity")]
		private static extern void criLipsAtomAnalyzer_Destroy(IntPtr analyzer);
#else
		private static void criLipsAtomAnalyzer_Destroy(IntPtr analyzer){ }
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport("cri_lips_unity")]
		private static extern bool criLipsAtomAnalyzer_DetachFromDspBus(IntPtr analyzer);
#else
		private static bool criLipsAtomAnalyzer_DetachFromDspBus(IntPtr analyzer){ return default; }
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport("cri_lips_unity")]
		private static extern void criLipsAtomAnalyzer_GetOpenInfo(IntPtr analyzer, ref CriLipsMouth.OpenInfo openInfo);
#else
		private static void criLipsAtomAnalyzer_GetOpenInfo(IntPtr analyzer, ref CriLipsMouth.OpenInfo openInfo){ }
#endif
	}
}

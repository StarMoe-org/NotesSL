using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public class CriLipsMouth : CriDisposable, ICriLipsAnalyzeModule
	{
		public struct OpenInfo
		{
			public float openY;
		}

		private bool hasExistingNativeHandle;

		internal IntPtr handle = (nint)0;

		public override void Dispose()
		{
			bool flag = CriDisposableObjectManager.Unregister(this);
			if (!hasExistingNativeHandle)
			{
				IntPtr intPtr = handle;
				if ((ulong)(nuint)(nint)intPtr == 0u)
				{
					handle = (nint)0;
					GC.SuppressFinalize(this);
					return;
				}
				criwareLLipsMouth_Destroy(intPtr);
			}
			handle = (nint)0;
			GC.SuppressFinalize(this);
		}

		~CriLipsMouth()
		{
			Dispose();
		}

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport("cri_lips_unity")]
		private static extern void criwareLLipsMouth_Destroy(IntPtr mouth);
#else
		private static void criwareLLipsMouth_Destroy(IntPtr mouth){ }
#endif
	}
}

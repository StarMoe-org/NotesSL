using System.Runtime.InteropServices;

namespace Cpp2CS
{
	public static class NativeImports
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		// The browser has no C library to call.
		public static float cosf(float value) => System.MathF.Cos(value);
#else
#if UNITY_ANDROID && !UNITY_EDITOR
		private const string Libm = "libm.so";
#else
		private const string Libm = "ucrtbase";
#endif

		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float cosf(float value);
#endif
	}
}

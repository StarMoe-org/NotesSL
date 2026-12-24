using System.Runtime.InteropServices;

namespace Cpp2CS
{
	public static class NativeImports
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		// The browser has no C library to call.
		public static float fmodf(float value, float divisor) => value % divisor;

		public static double asin(double value) => System.Math.Asin(value);

		public static double sin(double value) => System.Math.Sin(value);

		public static double cos(double value) => System.Math.Cos(value);
#else
#if UNITY_ANDROID && !UNITY_EDITOR
		private const string Libm = "libm.so";
#else
		private const string Libm = "ucrtbase";
#endif

		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float fmodf(float value, float divisor);

		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double asin(double value);

		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double sin(double value);

		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double cos(double value);
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern void sincosf(float value, ref float sine, ref float cosine);
#else
		public static void sincosf(float value, ref float sine, ref float cosine)
		{
			sine = (float)System.Math.Sin(value);
			cosine = (float)System.Math.Cos(value);
		}
#endif
	}
}

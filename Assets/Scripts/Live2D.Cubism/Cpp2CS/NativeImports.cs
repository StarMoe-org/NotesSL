using System.Runtime.InteropServices;

namespace Cpp2CS
{
	public static class NativeImports
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		// The browser has no C library to call.
		public static float fmodf(float value, float divisor) => value % divisor;

		public static float atan2f(float y, float x) => System.MathF.Atan2(y, x);

		public static float sinf(float value) => System.MathF.Sin(value);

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
		public static extern float atan2f(float y, float x);

		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float sinf(float value);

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

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float exp2f(float value);
#else
		public static float exp2f(float value)
		{
			return (float)System.Math.Pow(2.0, value);
		}
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float ldexpf(float value, int exponent);
#else
		public static float ldexpf(float value, int exponent)
		{
			return (float)(value * System.Math.Pow(2.0, exponent));
		}
#endif
	}
}

using System.Runtime.InteropServices;

namespace Cpp2CS
{
	public static class NativeImports
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		// The browser has no C library to call.
		public static float expf(float value) => System.MathF.Exp(value);

		public static float powf(float value, float power) => System.MathF.Pow(value, power);

		public static float fmodf(float value, float divisor) => value % divisor;
#else
#if UNITY_ANDROID && !UNITY_EDITOR
		private const string Libm = "libm.so";
#else
		private const string Libm = "ucrtbase";
#endif

		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float expf(float value);

		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float powf(float value, float power);

		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float fmodf(float value, float divisor);
#endif
	}
}

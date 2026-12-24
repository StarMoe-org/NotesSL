using System.Runtime.InteropServices;

namespace Cpp2CS
{
	public static class NativeImports
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		// The browser has no C library to call.
		public static float tanf(float value) => System.MathF.Tan(value);

		public static float powf(float value, float power) => System.MathF.Pow(value, power);

		public static float atanf(float value) => System.MathF.Atan(value);

		public static float fmodf(float value, float divisor) => value % divisor;

		public static float cosf(float value) => System.MathF.Cos(value);

		public static double cos(double value) => System.Math.Cos(value);

		public static double sin(double value) => System.Math.Sin(value);

		public static double atan(double value) => System.Math.Atan(value);
#else
#if UNITY_ANDROID && !UNITY_EDITOR
		private const string Libm = "libm.so";
#else
		private const string Libm = "ucrtbase";
#endif

		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float tanf(float value);

		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float powf(float value, float power);

		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float atanf(float value);

		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float fmodf(float value, float divisor);

		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float cosf(float value);

		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double cos(double value);

		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double sin(double value);

		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double atan(double value);
#endif
	}
}

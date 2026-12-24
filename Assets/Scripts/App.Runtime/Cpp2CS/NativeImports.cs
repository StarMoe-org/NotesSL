using System.Runtime.InteropServices;

namespace Cpp2CS
{
	public static class NativeImports
	{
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
	}
}

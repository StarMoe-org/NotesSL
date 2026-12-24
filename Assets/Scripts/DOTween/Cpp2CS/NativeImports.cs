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
		public static extern float fmodf(float value, float divisor);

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

		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double asin(double value);

		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double sin(double value);

		[DllImport(Libm, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double cos(double value);
	}
}

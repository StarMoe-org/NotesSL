using System.Runtime.InteropServices;

namespace Cpp2CS
{
	public static class NativeImports
	{
#if UNITY_ANDROID && !UNITY_EDITOR
		private const string Libm = "libm.so";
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

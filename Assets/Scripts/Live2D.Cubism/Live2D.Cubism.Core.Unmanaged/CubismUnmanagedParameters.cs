using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Live2D.Cubism.Core.Unmanaged
{
	public sealed class CubismUnmanagedParameters
	{
		public int Count { get; private set; }

		public string[] Ids { get; private set; }

		public CubismUnmanagedFloatArrayView MinimumValues { get; private set; }

		public CubismUnmanagedIntArrayView Types { get; private set; }

		public CubismUnmanagedFloatArrayView MaximumValues { get; private set; }

		public CubismUnmanagedFloatArrayView DefaultValues { get; private set; }

		public CubismUnmanagedFloatArrayView Values { get; private set; }

		public CubismUnmanagedIntArrayView Repeats { get; private set; }

		public CubismUnmanagedIntArrayView KeyCounts { get; private set; }

		public CubismUnmanagedFloatArrayView[] KeyValues { get; private set; }

		internal unsafe CubismUnmanagedParameters(IntPtr modelPtr)
		{
			Count = CubismCoreDll.GetParameterCount(modelPtr);
			int parameterCount = CubismCoreDll.GetParameterCount(modelPtr);
			Ids = new string[parameterCount];
			char** parameterIds = CubismCoreDll.GetParameterIds(modelPtr);
			if (parameterCount >= 1)
			{
				long num = 0L;
				while (true)
				{
					Ids[(nint)num] = Marshal.PtrToStringAnsi(*(IntPtr*)((byte*)parameterIds + num * 8L));
					if ((uint)parameterCount == num + 1L)
					{
						break;
					}
					num++;
				}
			}
			MinimumValues = new CubismUnmanagedFloatArrayView(length: CubismCoreDll.GetParameterCount(modelPtr), address: CubismCoreDll.GetParameterMinimumValues(modelPtr));
			Types = new CubismUnmanagedIntArrayView(length: CubismCoreDll.GetParameterCount(modelPtr), address: CubismCoreDll.GetParameterTypes(modelPtr));
			MaximumValues = new CubismUnmanagedFloatArrayView(length: CubismCoreDll.GetParameterCount(modelPtr), address: CubismCoreDll.GetParameterMaximumValues(modelPtr));
			DefaultValues = new CubismUnmanagedFloatArrayView(length: CubismCoreDll.GetParameterCount(modelPtr), address: CubismCoreDll.GetParameterDefaultValues(modelPtr));
			Values = new CubismUnmanagedFloatArrayView(length: CubismCoreDll.GetParameterCount(modelPtr), address: CubismCoreDll.GetParameterValues(modelPtr));
			Repeats = new CubismUnmanagedIntArrayView(length: CubismCoreDll.GetParameterCount(modelPtr), address: GetRepeatsOrNull(modelPtr));
			KeyCounts = new CubismUnmanagedIntArrayView(length: CubismCoreDll.GetParameterCount(modelPtr), address: CubismCoreDll.GetParameterKeyCounts(modelPtr));
			int parameterCount2 = CubismCoreDll.GetParameterCount(modelPtr);
			CubismUnmanagedIntArrayView cubismUnmanagedIntArrayView = new CubismUnmanagedIntArrayView(CubismCoreDll.GetParameterKeyCounts(modelPtr), parameterCount2);
			KeyValues = new CubismUnmanagedFloatArrayView[parameterCount2];
			float** parameterKeyValues = CubismCoreDll.GetParameterKeyValues(modelPtr);
			if (parameterCount2 < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				int* ptr = (int*)Unsafe.AsPointer(ref cubismUnmanagedIntArrayView.GetPinnableReference());
				KeyValues[(nint)num2] = new CubismUnmanagedFloatArrayView(*(float**)((byte*)parameterKeyValues + (num2 & 0x1FFFFFFFFFFFFFFFL) * 8L), *(int*)((byte*)ptr + (num2 & 0x3FFFFFFFFFFFFFFFL) * 4L));
				if (num2 + 1L == (uint)parameterCount2)
				{
					break;
				}
				num2++;
			}
		}

		// 桌面用的 Cubism Core 替代库没有 csmGetParameterRepeats；取不到时视为没有循环参数。
		private unsafe static int* GetRepeatsOrNull(IntPtr modelPtr)
		{
			try
			{
				return CubismCoreDll.GetParameterRepeats(modelPtr);
			}
			catch (EntryPointNotFoundException)
			{
				return null;
			}
		}
	}
}

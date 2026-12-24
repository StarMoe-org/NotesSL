using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Live2D.Cubism.Core.Unmanaged
{
	public static class CubismUnmanagedMemory
	{
		private struct AllocationItem
		{
			public IntPtr UnalignedAddress;

			public IntPtr AlignedAddress;
		}

		private static List<AllocationItem> Allocations { get; set; }

		private static bool ContainsAllocations
		{
			get
			{
				List<AllocationItem> list = Allocations;
				if (list != null)
				{
					return list.Count > 0;
				}
				return false;
			}
		}

		public static IntPtr Allocate(int size, int align)
		{
			if (Allocations == null)
			{
				Allocations = new List<AllocationItem>();
			}
			IntPtr intPtr = Marshal.AllocHGlobal(align + -1 + size);
			long num = intPtr.ToInt64();
			nint num3;
			if ((num & (align + -1)) != 0L)
			{
				long num2 = intPtr.ToInt64();
				num3 = 0;
				num3 = new IntPtr(num2 - (num & (align + -1)) + align);
			}
			else
			{
				num3 = intPtr;
			}
			Allocations.Add(new AllocationItem
			{
				UnalignedAddress = intPtr,
				AlignedAddress = num3
			});
			return num3;
		}

		public static void Deallocate(IntPtr allocation)
		{
			if (!ContainsAllocations)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				List<AllocationItem> list = Allocations;
				if (num >= list.Count)
				{
					return;
				}
				if ((ulong)(nuint)(nint)list[num].AlignedAddress == (nuint)(nint)allocation)
				{
					break;
				}
				num++;
			}
			Marshal.FreeHGlobal(Allocations[num].UnalignedAddress);
			Allocations.RemoveAt(num);
		}

		public static void Write(byte[] source, IntPtr destination)
		{
			Marshal.Copy(source, 0, destination, source.Length);
		}
	}
}

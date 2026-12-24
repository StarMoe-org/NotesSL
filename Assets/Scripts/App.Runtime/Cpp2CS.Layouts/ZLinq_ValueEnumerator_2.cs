using System.Runtime.InteropServices;
using ZLinq;

namespace Cpp2CS.Layouts
{
	[StructLayout(LayoutKind.Auto)]
	internal struct ZLinq_ValueEnumerator_2<TEnumerator, T> where TEnumerator : struct, IValueEnumerator<T>
	{
		public TEnumerator enumerator;

		public T current;
	}
}

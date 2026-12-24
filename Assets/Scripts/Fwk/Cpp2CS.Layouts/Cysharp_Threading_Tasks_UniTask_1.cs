using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;

namespace Cpp2CS.Layouts
{
	[StructLayout(LayoutKind.Auto)]
	internal struct Cysharp_Threading_Tasks_UniTask_1<T>
	{
		public IUniTaskSource<T> source;

		public T result;

		public short token;
	}
}

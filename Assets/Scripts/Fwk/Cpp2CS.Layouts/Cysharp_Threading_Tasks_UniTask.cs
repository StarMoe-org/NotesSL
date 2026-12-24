using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;

namespace Cpp2CS.Layouts
{
	[StructLayout(LayoutKind.Auto)]
	internal struct Cysharp_Threading_Tasks_UniTask
	{
		public IUniTaskSource source;

		public short token;
	}
}

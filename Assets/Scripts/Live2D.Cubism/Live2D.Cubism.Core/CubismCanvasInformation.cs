using Live2D.Cubism.Core.Unmanaged;
using Live2D.Cubism.Framework;

namespace Live2D.Cubism.Core
{
	[CubismDontMoveOnReimport]
	public sealed class CubismCanvasInformation
	{
		private CubismUnmanagedCanvasInformation UnmanagedCanvasInformation { get; set; }

		public CubismCanvasInformation(CubismUnmanagedModel unmanagedModel)
		{
			UnmanagedCanvasInformation = unmanagedModel.CanvasInformation;
		}
	}
}

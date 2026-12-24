using Live2D.Cubism.Core;
using Live2D.Cubism.Rendering;
using UnityEngine;

namespace Live2DAnimation
{
	public sealed class DirectCaptureDrawOrderHandler : MonoBehaviour, ICubismDrawOrderHandler
	{
		private DirectCaptureRenderer _captureRenderer;

		public void SetCaptureRenderer(DirectCaptureRenderer captureRenderer)
		{
			_captureRenderer = captureRenderer;
		}

		void ICubismDrawOrderHandler.OnDrawOrderDidChange(CubismRenderController controller, CubismDrawable drawable, int newDrawOrder)
		{
		}

		private void OnDestroy()
		{
			_captureRenderer?.Dispose();
			_captureRenderer = null;
		}
	}
}

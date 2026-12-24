using UnityEngine.Rendering;

namespace Live2D.Cubism.Rendering.Masking
{
	public interface ICubismMaskCommandSource
	{
		int CountOfCommandBuffers { get; }

		void AddToCommandBuffer(CommandBuffer buffer, bool isUsingMultipleBuffer, int bufferIndex);
	}
}

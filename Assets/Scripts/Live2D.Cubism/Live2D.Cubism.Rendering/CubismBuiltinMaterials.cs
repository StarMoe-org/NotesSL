using UnityEngine;

namespace Live2D.Cubism.Rendering
{
	public static class CubismBuiltinMaterials
	{
		public static Material Mask => LoadMaskMaterial();

		public static Material MaskCulling => LoadMaskCullingMaterial();

		private static Material LoadMaskMaterial()
		{
			return Resources.Load<Material>("Live2D/Cubism/Materials/Mask");
		}

		private static Material LoadMaskCullingMaterial()
		{
			return Resources.Load<Material>("Live2D/Cubism/Materials/MaskCulling");
		}
	}
}

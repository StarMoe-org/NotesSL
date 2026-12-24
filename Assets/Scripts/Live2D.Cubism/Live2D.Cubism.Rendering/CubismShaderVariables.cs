using UnityEngine;

namespace Live2D.Cubism.Rendering
{
	internal static class CubismShaderVariables
	{
		public static readonly int MainTexture = Shader.PropertyToID("_MainTex");

		public static readonly int NormalMap = Shader.PropertyToID("_BumpMap");

		public static readonly int ModelOpacity = Shader.PropertyToID("cubism_ModelOpacity");

		public static readonly int MultiplyColor = Shader.PropertyToID("cubism_MultiplyColor");

		public static readonly int ScreenColor = Shader.PropertyToID("cubism_ScreenColor");

		public static readonly int MaskTexture = Shader.PropertyToID("cubism_MaskTexture");

		public static readonly int MaskTile = Shader.PropertyToID("cubism_MaskTile");

		public static readonly int MaskTransform = Shader.PropertyToID("cubism_MaskTransform");
	}
}

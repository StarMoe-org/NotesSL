using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Rendering;

namespace App.Live.Background
{
	public class LiveMonitorCharacterMesh : MonoBehaviour
	{
		[SerializeField]
		private MeshRenderer _meshRenderer;

		[SerializeField]
		private Vector2 _size;

		[SerializeField]
		private int _stencil;

		[SerializeField]
		private CompareFunction _compareFunction;

		public static readonly int MainTexST = Shader.PropertyToID("_BaseMap_ST");

		public MeshRenderer MeshRenderer => _meshRenderer;

		public float MeshAspectRatio => _size.x / _size.y;

		public float ScreenAspectRatio { get; set; }

		public int Stencil => _stencil;

		public CompareFunction CompareFunction => _compareFunction;

		public void SetRect(Rect rect)
		{
			float num = ScreenAspectRatio;
			float meshAspectRatio = MeshAspectRatio;
			float w;
			float z;
			float y;
			float x2;
			if (meshAspectRatio / (rect.width / rect.height * num) > 1f)
			{
				float width = rect.width;
				float num2 = rect.height / (meshAspectRatio / (rect.width / rect.height * num));
				float x = rect.x;
				w = rect.y + (rect.height - rect.height / (meshAspectRatio / (rect.width / rect.height * num))) * 0.5f;
				z = x;
				y = num2;
				x2 = width;
			}
			else
			{
				float num3 = rect.width * (meshAspectRatio / (rect.width / rect.height * num));
				float height = rect.height;
				float num4 = rect.x + (rect.width - rect.width * (meshAspectRatio / (rect.width / rect.height * num))) * 0.5f;
				w = rect.y;
				z = num4;
				y = height;
				x2 = num3;
			}
			_meshRenderer.sharedMaterial.SetVector(MainTexST, new Vector4
			{
				x = x2,
				y = y,
				z = z,
				w = w
			});
		}
	}
}

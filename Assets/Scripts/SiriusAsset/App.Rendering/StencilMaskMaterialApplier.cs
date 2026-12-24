using UnityEngine;
using UnityEngine.Rendering;

namespace App.Rendering
{
	public class StencilMaskMaterialApplier : MonoBehaviour
	{
		private static readonly int RefShaderPropertyId = Shader.PropertyToID("_Ref");

		private static readonly int CompareFunctionShaderPropertyId = Shader.PropertyToID("_CompareFunction");

		private static readonly int StencilOpShaderPropertyId = Shader.PropertyToID("_StencilOp");

		[SerializeField]
		private Renderer _renderer;

		[SerializeField]
		private Shader _stencilMaskShader;

		[SerializeField]
		public int _stencilRef;

		[SerializeField]
		public CompareFunction _stencilComp;

		[SerializeField]
		public StencilOp _stencilOp;

		[SerializeField]
		public int _renderQueue = 2000;

		private Material? _material;

		private void Awake()
		{
			InitializeMaterial();
		}

		private void OnDestroy()
		{
			if (!(_material == null))
			{
				Object.Destroy(_material);
				_material = null;
			}
		}

		private void Start()
		{
			UpdateMaterialProperties();
		}

		private void InitializeMaterial()
		{
			if (!_material || !(_material.shader.name == "Sirius/StencilMask"))
			{
				if (_material != null)
				{
					Object.Destroy(_material);
				}
				if (_stencilMaskShader == null)
				{
					_stencilMaskShader = Shader.Find("Sirius/StencilMask");
				}
				_material = new Material(_stencilMaskShader);
				_renderer.material = _material;
			}
		}

		private void UpdateMaterialProperties()
		{
			if ((bool)_material)
			{
				_material.SetInt(RefShaderPropertyId, _stencilRef);
				_material.SetInt(CompareFunctionShaderPropertyId, (int)_stencilComp);
				_material.SetInt(StencilOpShaderPropertyId, (int)_stencilOp);
				_material.renderQueue = _renderQueue;
			}
		}
	}
}

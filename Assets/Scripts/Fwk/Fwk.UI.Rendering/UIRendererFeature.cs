using Fwk.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Fwk.UI.Rendering
{
	public class UIRendererFeature : ScriptableRendererFeature
	{
		[SerializeField]
		private LayerMask _layerMask;

		[Header("DualKawaseBlur 設定")]
		[Tooltip("ダウンサンプル / アップサンプルの段数。多いほど広くぼける。")]
		[SerializeField]
		[Range(1f, 8f)]
		private int _blurIterations = 3;

		[Tooltip("Kawase サンプルのオフセット。大きいほどブラー半径が広がる。")]
		[SerializeField]
		[Range(0f, 4f)]
		private float _blurOffset = 1f;

		[Tooltip("最初のブラー解像度。0 は等倍、1 は 1/2、2 は 1/4。")]
		[SerializeField]
		[Range(0f, 4f)]
		private int _blurDownsample = 1;

		[Tooltip("合成率が 1 に到達する blur rate。rate が 0→この値 を横切る間に合成率が 0→1 になる。")]
		[SerializeField]
		[Range(0.01f, 1f)]
		private float _blurBlendRateMax = 0.3f;

		[SerializeField]
		private Shader _dualKawaseBlurShader;

		private UIRenderPass _uiRenderPass;

		private Material _dualKawaseBlurMaterial;

		private bool _dualKawaseWarmedUp;

		private readonly UIRendererFeatureParameter _parameter = new UIRendererFeatureParameter();

		public static UIRendererFeature Instance { get; private set; }

		public static bool ExistsInstance()
		{
			return Instance != null;
		}

		public override void Create()
		{
			_uiRenderPass = null;
			DestroyMaterials();
			if (_dualKawaseBlurShader == null)
			{
				_dualKawaseBlurShader = Shader.Find("Hidden/UI/DualKawaseBlur");
			}
			_dualKawaseBlurMaterial = ((_dualKawaseBlurShader != null) ? CoreUtils.CreateEngineMaterial(_dualKawaseBlurShader) : null);
			if (_dualKawaseBlurMaterial == null)
			{
				Debug.LogError("UIRendererFeature: blur shader 'Hidden/UI/DualKawaseBlur' not found. UI is rendered without blur.");
			}
			_uiRenderPass = new UIRenderPass(_dualKawaseBlurMaterial, _layerMask);
			_dualKawaseWarmedUp = false;
			Instance = this;
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			if (_uiRenderPass == null)
			{
				return;
			}
			Camera camera = renderingData.cameraData.camera;
			if (camera == null)
			{
				return;
			}
			int cullingMask = camera.cullingMask;
			if ((_layerMask.value & cullingMask) != 0)
			{
				ApplyParameters();
				if (!_dualKawaseWarmedUp)
				{
					_dualKawaseWarmedUp = true;
					DualKawaseBlurChain.WarmupImmediate(renderingData.cameraData.cameraTargetDescriptor, _dualKawaseBlurMaterial);
				}
				renderer.EnqueuePass(_uiRenderPass);
			}
		}

		private void ApplyParameters()
		{
			UIRenderPass uiRenderPass = _uiRenderPass;
			if (uiRenderPass != null)
			{
				UIRendererFeatureParameter parameter = _parameter;
				float blurRate = parameter.BlurRate;
				int blurIterations = _blurIterations;
				float blurOffset = _blurOffset;
				int blurDownsample = _blurDownsample;
				bool execBlur = parameter.ExecBlur;
				float blurBlendRateMax = _blurBlendRateMax;
				uiRenderPass.Setup(execBlur, parameter.ExecGlassMorphism, new UIRenderPass.BlurSettings
				{
					Weight = blurRate,
					Iterations = blurIterations,
					Offset = blurOffset,
					Downsample = blurDownsample,
					BlendRateMax = blurBlendRateMax
				});
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				UIRendererFeatureParameter parameter = _parameter;
				parameter.ExecBlur = false;
				parameter.ExecGlassMorphism = false;
				parameter.BlurRate = 0f;
				DestroyMaterials();
				Instance = null;
			}
		}

		private void DestroyMaterials()
		{
			CoreUtils.Destroy(_dualKawaseBlurMaterial);
			_dualKawaseBlurMaterial = null;
		}

		public bool IsExecBlur()
		{
			return _parameter.ExecBlur;
		}

		public void ExecBlur(float rate = 1f)
		{
			UIRendererFeatureParameter parameter = _parameter;
			parameter.BlurRate = rate;
			parameter.ExecBlur = true;
		}

		public void StopBlur(float rate = 0f)
		{
			UIRendererFeatureParameter parameter = _parameter;
			parameter.ExecBlur = false;
			parameter.BlurRate = rate;
		}

		public bool IsExecGlassMorphism()
		{
			return _parameter.ExecGlassMorphism;
		}

		public void ExecGlassMorphism(float rate = 1f)
		{
			UIRendererFeatureParameter parameter = _parameter;
			parameter.BlurRate = rate;
			parameter.ExecGlassMorphism = true;
		}

		public void StopGlassMorphism(float rate = 0f)
		{
			UIRendererFeatureParameter parameter = _parameter;
			parameter.ExecGlassMorphism = false;
			parameter.BlurRate = rate;
		}

		public void ChangeBlurRate(float rate)
		{
			_parameter.BlurRate = rate;
		}

		public float GetBlurRate()
		{
			return _parameter.BlurRate;
		}
	}
}

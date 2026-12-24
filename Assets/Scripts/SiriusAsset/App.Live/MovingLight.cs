using System;
using UnityEngine;

namespace App.Live
{
	[ExecuteInEditMode]
	public class MovingLight : MonoBehaviour
	{
		public enum MoveType
		{
			None,
			PanAndTilt,
			Follow
		}

		private static readonly int COLOR_PROPERTY_ID = Shader.PropertyToID("_Color");

		private static readonly int INTENSITY_PROPERTY_ID = Shader.PropertyToID("_Intensity");

		private static readonly int CONE_WIDTH_PROPERTY_ID = Shader.PropertyToID("_ConeWidth");

		private static readonly int CONE_LENGTH_PROPERTY_ID = Shader.PropertyToID("_ConeLength");

		private static readonly int RIM_POWER_PROPERTY_ID = Shader.PropertyToID("_RimPower");

		private static readonly int DIVIDE_PROPERTY_ID = Shader.PropertyToID("_Divide");

		private static readonly int DIVIDE_SCROLL_PROPERTY_ID = Shader.PropertyToID("_DivideScroll");

		private static readonly int DIVIDE_POWER_PROPERTY_ID = Shader.PropertyToID("_DividePower");

		[SerializeField]
		private MoveType _moveType = MoveType.PanAndTilt;

		[Header("Follow Property")]
		[SerializeField]
		private Transform? _followTarget;

		[Header("Moving Property")]
		[SerializeField]
		private float _panAngle;

		[SerializeField]
		private float _tiltAngle;

		[Header("Light Property")]
		[SerializeField]
		private float _coneWidth = -0.015f;

		[SerializeField]
		private float _coneLength = 1.53f;

		[SerializeField]
		private Color _lightColor;

		[SerializeField]
		private float _lightIntensity;

		[SerializeField]
		private float _edgeSoft;

		[SerializeField]
		private float _divide;

		[SerializeField]
		private float _divideScroll;

		[SerializeField]
		private float _dividePower;

		[Space]
		[SerializeField]
		private Transform _arm;

		[SerializeField]
		private Transform _light;

		[SerializeField]
		private Renderer _renderer;

		private MaterialPropertyBlock? _materialPropertyBlock;

		private MaterialPropertyBlock MaterialPropertyBlock
		{
			get
			{
				MaterialPropertyBlock materialPropertyBlock = _materialPropertyBlock;
				if (materialPropertyBlock == null)
				{
					materialPropertyBlock = (_materialPropertyBlock = new MaterialPropertyBlock());
				}
				return materialPropertyBlock;
			}
		}

		private void Update()
		{
			if (!enabled)
			{
				return;
			}
			switch (_moveType)
			{
			case MoveType.PanAndTilt:
			{
				float tiltAngle = _tiltAngle;
				_light.localRotation = Quaternion.Euler((ILSpyHelper_AsRefReadOnly(new Vector3
				{
					x = tiltAngle * (MathF.PI / 180f)
				})) * 57.29578f);
				float panAngle = _panAngle;
				_arm.localRotation = Quaternion.Euler((ILSpyHelper_AsRefReadOnly(new Vector3
				{
					y = panAngle * (MathF.PI / 180f)
				})) * 57.29578f);
				break;
			}
			case MoveType.Follow:
				if (_followTarget != null)
				{
					_arm.LookAt(_followTarget);
					Vector3 eulerAngles = _arm.eulerAngles;
					Transform arm = _arm;
					Vector3 eulerAngles2 = arm.eulerAngles;
					arm.rotation = Quaternion.Euler((ILSpyHelper_AsRefReadOnly(new Vector3
					{
						y = eulerAngles2.y * (MathF.PI / 180f)
					})) * 57.29578f);
					_light.localRotation = Quaternion.Euler((ILSpyHelper_AsRefReadOnly(new Vector3
					{
						x = eulerAngles.x * (MathF.PI / 180f)
					})) * 57.29578f);
				}
				break;
			}
			_renderer.GetPropertyBlock(MaterialPropertyBlock);
			_materialPropertyBlock.SetColor(COLOR_PROPERTY_ID, _lightColor);
			_materialPropertyBlock.SetFloat(INTENSITY_PROPERTY_ID, _lightIntensity);
			_materialPropertyBlock.SetFloat(CONE_WIDTH_PROPERTY_ID, _coneWidth);
			_materialPropertyBlock.SetFloat(CONE_LENGTH_PROPERTY_ID, _coneLength);
			_materialPropertyBlock.SetFloat(RIM_POWER_PROPERTY_ID, _edgeSoft);
			_materialPropertyBlock.SetFloat(DIVIDE_PROPERTY_ID, _divide);
			_materialPropertyBlock.SetFloat(DIVIDE_SCROLL_PROPERTY_ID, _divideScroll);
			_materialPropertyBlock.SetFloat(DIVIDE_POWER_PROPERTY_ID, _dividePower);
			_renderer.SetPropertyBlock(MaterialPropertyBlock);
			static T ILSpyHelper_AsRefReadOnly<T>(T temp) => temp;
		}

		public void ForceUpdate()
		{
			Update();
		}

		public void UpdateMoveType(MoveType moveType)
		{
			_moveType = moveType;
		}

		public void UpdateFollowProperty(Transform? followTarget)
		{
			_followTarget = followTarget;
		}

		public void UpdateMovingProperty(float tiltAngle, float panAngle)
		{
			_panAngle = panAngle;
			_tiltAngle = tiltAngle;
		}

		public void UpdateColor(Color color)
		{
			_lightColor = color;
		}

		public void UpdateLightProperty(float coneWidth, float coneLength, Color lightColor, float lightIntensity, float edgeSoft, float divide, float divideScroll, float dividePower)
		{
			_coneWidth = coneWidth;
			_coneLength = coneLength;
			_lightColor = lightColor;
			_lightIntensity = lightIntensity;
			_edgeSoft = edgeSoft;
			_divide = divide;
			_divideScroll = divideScroll;
			_dividePower = dividePower;
		}
	}
}

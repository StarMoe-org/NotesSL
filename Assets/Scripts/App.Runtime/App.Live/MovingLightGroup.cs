using UnityEngine;

namespace App.Live
{
	[ExecuteInEditMode]
	public class MovingLightGroup : MonoBehaviour
	{
		[SerializeField]
		private bool _enable = true;

		[SerializeReference]
		private MovingLight[] _lights;

		[SerializeField]
		private MovingLight.MoveType _moveType = MovingLight.MoveType.PanAndTilt;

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
		private bool _enableLightProperty;

		[SerializeField]
		private float _width = -0.015f;

		[SerializeField]
		private float _length = 1.53f;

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

		private void Update()
		{
			if (!_enable)
			{
				return;
			}
			MovingLight[] lights = _lights;
			if (lights.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MovingLight movingLight = lights[(nint)num];
				MovingLight.MoveType moveType = _moveType;
				movingLight.UpdateMoveType(moveType);
				switch (moveType)
				{
				case MovingLight.MoveType.Follow:
					movingLight.UpdateFollowProperty(_followTarget);
					break;
				case MovingLight.MoveType.PanAndTilt:
					movingLight.UpdateMovingProperty(_panAngle, _tiltAngle);
					break;
				}
				if (_enableLightProperty)
				{
					movingLight.UpdateLightProperty(_width, _length, _lightColor, _lightIntensity, _edgeSoft, _divide, _divideScroll, _dividePower);
				}
				if (num2 + 1 >= lights.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}

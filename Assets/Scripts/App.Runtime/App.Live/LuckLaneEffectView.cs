using System;
using UnityEngine;

namespace App.Live
{
	public sealed class LuckLaneEffectView : MonoBehaviour
	{
		[SerializeField]
		private GameObject _effectRoot;

		[SerializeField]
		private Transform[] _positionScaleTargets;

		[Min(0f)]
		[SerializeField]
		private float _delay = 0.25f;

		[Min(0f)]
		[SerializeField]
		private float _duration = 0.75f;

		private Vector3[] _basePositions;

		private bool _isPlaying;

		private float _delayTime;

		private float _remainingTime;

		public void Initialize()
		{
			if (_basePositions == null)
			{
				_basePositions = new Vector3[_positionScaleTargets.Length];
				Transform[] positionScaleTargets = _positionScaleTargets;
				int num = 0;
				long num2 = 0L;
				while (num < positionScaleTargets.Length)
				{
					Transform transform = positionScaleTargets[(nint)num2];
					_basePositions[(nint)num2] = transform.localPosition;
					positionScaleTargets = _positionScaleTargets;
					num++;
					num2++;
				}
				ResetView();
			}
			else
			{
				ResetView();
			}
		}

		public void SetScale(float scale)
		{
			Transform[] positionScaleTargets = _positionScaleTargets;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				int num3 = positionScaleTargets.Length;
				if (num >= num3)
				{
					return;
				}
				if ((uint)num >= (uint)num3)
				{
					throw new IndexOutOfRangeException();
				}
				Vector3[] basePositions = _basePositions;
				if ((uint)num >= (uint)basePositions.Length)
				{
					throw new IndexOutOfRangeException();
				}
				Transform transform = positionScaleTargets[(nint)num2];
				if (transform is null)
				{
					break;
				}
				float y = basePositions[(nint)num2].y;
				float z = basePositions[(nint)num2].z;
				float x = basePositions[(nint)num2].x;
				transform.localPosition = new Vector3
				{
					x = x * scale,
					y = y * scale,
					z = z * scale
				};
				positionScaleTargets = _positionScaleTargets;
				num++;
				num2++;
			}
			throw new NullReferenceException();
		}

		public void Play()
		{
			_effectRoot.SetActiveFast(active: false);
			float delay = _delay;
			float duration = _duration;
			_isPlaying = true;
			_delayTime = delay;
			_remainingTime = duration;
		}

		public void ManualUpdate(float deltaTime)
		{
			if (!_isPlaying)
			{
				return;
			}
			float delayTime = _delayTime;
			if (delayTime > 0f)
			{
				_delayTime = delayTime - deltaTime;
				if (!(delayTime - deltaTime > 0f))
				{
					_effectRoot.SetActiveFast(active: true);
					float delayTime2 = _delayTime;
					float remainingTime = _remainingTime;
					_delayTime = 0f;
					_remainingTime = remainingTime + delayTime2;
				}
			}
			else
			{
				float remainingTime2 = _remainingTime;
				_remainingTime = remainingTime2 - deltaTime;
				if (!(remainingTime2 - deltaTime > 0f))
				{
					ResetView();
				}
			}
		}

		public void ResetView()
		{
			GameObject effectRoot = _effectRoot;
			_isPlaying = false;
			_delayTime = 0f;
			_remainingTime = 0f;
			effectRoot.SetActiveFast(active: false);
		}
	}
}

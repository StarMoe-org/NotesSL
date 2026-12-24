using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using Fwk.Generic;
using UnityEngine;

namespace Fwk.Cam
{
	public class CameraShakeController
	{
		public enum CameraShakeState
		{
			Idle,
			Playing,
			Stopping
		}

		private CameraShakeState _cameraShakeState;

		private CancellationTokenSource _cameraShakeTokenSource;

		private float _shakeDuration;

		private Vector3 _shakeStrength;

		private int _shakeVibrato;

		private float _shakeRandomness;

		private float _shakeEnableStartTime;

		private float _shakeFadeDuration;

		private Transform _cameraTransform;

		private Vector3 _originalPosition;

		public void ResetCameraShake()
		{
			ClearCameraShakeCancellationToken();
			_cameraShakeState = CameraShakeState.Idle;
			_shakeDuration = 0f;
			Transform cameraTransform = _cameraTransform;
			Vector3 zero = Vector3.zero;
			_shakeEnableStartTime = 0f;
			_shakeVibrato = 0;
			_shakeRandomness = 0f;
			_shakeStrength = zero;
			_shakeFadeDuration = 0f;
			cameraTransform.localPosition = _originalPosition;
		}

		public void Boot(Transform root)
		{
			_cameraTransform = root;
			_originalPosition = root.localPosition;
		}

		private void ClearCameraShakeCancellationToken()
		{
			CancellationTokenSource cameraShakeTokenSource = _cameraShakeTokenSource;
			if (cameraShakeTokenSource != null)
			{
				cameraShakeTokenSource.Cancel();
				CancellationTokenSource cameraShakeTokenSource2 = _cameraShakeTokenSource;
				if (cameraShakeTokenSource2 == null)
				{
					_cameraShakeTokenSource = null;
					return;
				}
				cameraShakeTokenSource2.Dispose();
			}
			_cameraShakeTokenSource = null;
		}
	}
}

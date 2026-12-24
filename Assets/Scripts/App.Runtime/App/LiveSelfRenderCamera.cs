using System;
using UnityEngine;

namespace App
{
	public class LiveSelfRenderCamera : MonoBehaviour
	{
		[SerializeField]
		private Camera _camera;

		[SerializeField]
		private int _baseFrame = 60;

		[SerializeField]
		private int _renderFrame = 30;

		[SerializeField]
		private int _frameOffset;

		[SerializeField]
		private bool _isActive = true;

		[SerializeField]
		private bool _enableLog;

		[SerializeField]
		private int _logEveryNFrames = 120;

		private static double _virtualFrame;

		private static bool _initialized;

		private static float _smoothedDelta = 1f / 60f;

		private double _lastRenderIndex;

		private bool _synced;

		private bool _deferredLastFrame;

		private RenderGate _gate;

		private const RenderGate.BlockReason SkipUpdateReasons = RenderGate.BlockReason.Inactive | RenderGate.BlockReason.Presentation | RenderGate.BlockReason.OffScreen;

		public Camera Camera => _camera;

		public bool IsRenderingThisFrame => ((RenderGate)_gate).BlockedBy == RenderGate.BlockReason.None;

		public static void UpdateGlobalFrame(float deltaTime, float targetFps = 60f)
		{
			if (!_initialized)
			{
				_virtualFrame = 0.0;
				_initialized = true;
			}
			float smoothedDelta = _smoothedDelta;
			double virtualFrame = _virtualFrame;
			_smoothedDelta = smoothedDelta + (deltaTime - smoothedDelta) * 0.1f;
			_virtualFrame = virtualFrame + (double)(deltaTime * targetFps);
		}

		private void Awake()
		{
			bool isActive = _isActive;
			RenderGate gate = _gate;
			Camera camera = _camera;
			_gate._blocked = (RenderGate.BlockReason)((int)(((((uint)gate.BlockedBy >> 1) & 1) << 1) | ((uint)gate.BlockedBy >> 3 << 3)) | ((isActive ? 1 : 0) ^ 5));
			if (camera != null)
			{
				_camera.enabled = false;
			}
		}

		private void OnEnable()
		{
			_synced = false;
		}

		public void ManualUpdate(bool deferRender = false)
		{
			if (_gate.IsBlocked(SkipUpdateReasons) || _camera == null || !_initialized)
			{
				return;
			}
			if (!_synced)
			{
				_lastRenderIndex = -1.0;
				_synced = true;
				_deferredLastFrame = false;
			}
			bool blocked;
			if (deferRender && !_deferredLastFrame)
			{
				_deferredLastFrame = true;
				blocked = true;
			}
			else
			{
				_deferredLastFrame = false;
				blocked = !ShouldRenderThisFrame();
			}
			SetBlocked(RenderGate.BlockReason.FrameThrottle, blocked);
		}

		private bool ShouldRenderThisFrame()
		{
			float smoothedDelta = _smoothedDelta;
			int baseFrame = _baseFrame;
			float num = 1f / smoothedDelta / (float)baseFrame;
			float num2 = ((num < 0f) ? 0f : ((!(num > 1f)) ? num : 1f));
			int num3 = _renderFrame;
			if (num2 < 1f)
			{
				float num4 = num2 * (float)num3;
				double num8;
				if (!(num4 >= 0f))
				{
					double num5 = Math.Truncate(num4);
					if ((((double)num4 != num5) ? ((double)num4 - num5) : (((double)num4 == 0.0) ? ((double)num4) : ((!((double)num4 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num6 = num5 + -1.0;
						double num7 = num5;
						num8 = (((((num7 != num7) ? 0L : ((!(num7 < 9.223372036854776E+18)) ? long.MaxValue : ((num7 > -9.223372036854776E+18) ? ((long)num7) : long.MinValue))) & 1L) != 0L) ? num6 : num5);
					}
					else
					{
						num8 = Math.Ceiling((double)num4 + -0.5);
					}
				}
				else
				{
					double num9 = Math.Truncate(num4);
					if ((((double)num4 != num9) ? ((double)num4 - num9) : (((double)num4 == 0.0) ? ((double)num4) : ((!((double)num4 < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num10 = num9 + 1.0;
						double num11 = num9;
						num8 = (((((num11 != num11) ? 0L : ((!(num11 < 9.223372036854776E+18)) ? long.MaxValue : ((num11 > -9.223372036854776E+18) ? ((long)num11) : long.MinValue))) & 1L) != 0L) ? num10 : num9);
					}
					else
					{
						num8 = Math.Floor((double)num4 + 0.5);
					}
				}
				baseFrame = _baseFrame;
				int num14;
				if (num8 != double.PositiveInfinity)
				{
					double num12 = num8;
					if (((num12 == num12) ? ((!(num12 < 2147483648.0)) ? int.MaxValue : ((num12 > -2147483648.0) ? ((int)num12) : int.MinValue)) : 0) > 1)
					{
						double num13 = num8;
						num14 = ((num13 == num13) ? ((!(num13 < 2147483648.0)) ? int.MaxValue : ((num13 > -2147483648.0) ? ((int)num13) : int.MinValue)) : 0);
					}
					else
					{
						num14 = 1;
					}
				}
				else
				{
					num14 = 1;
				}
				num3 = num14;
			}
			int frameOffset = _frameOffset;
			double num15 = Math.Floor((_virtualFrame + (double)frameOffset) / ((double)baseFrame / (double)num3));
			if (num15 != _lastRenderIndex)
			{
				_lastRenderIndex = num15;
				return true;
			}
			return false;
		}

		public void SetActive(bool isActive)
		{
			_isActive = isActive;
			SetBlockedWithThrottleGuard(RenderGate.BlockReason.Inactive, !isActive);
		}

		public void StopRender(bool isStopRender)
		{
			SetBlockedWithThrottleGuard(RenderGate.BlockReason.Presentation, isStopRender);
		}

		public void SetCulled(bool isCulled)
		{
			SetBlockedWithThrottleGuard(RenderGate.BlockReason.OffScreen, isCulled);
		}

		private void SetBlockedWithThrottleGuard(RenderGate.BlockReason reason, bool blocked)
		{
			SetBlocked(reason, blocked);
			if (blocked)
			{
				SetBlocked(RenderGate.BlockReason.FrameThrottle, blocked: true);
			}
		}

		private void SetBlocked(RenderGate.BlockReason reason, bool blocked)
		{
			RenderGate gate = _gate;
			_gate._blocked = ((!blocked) ? (gate.BlockedBy & ~reason) : (gate.BlockedBy | reason));
			if (gate.BlockedBy != ((!blocked) ? (gate.BlockedBy & ~reason) : (gate.BlockedBy | reason)) && _camera != null)
			{
				_camera.enabled = ((RenderGate)_gate).BlockedBy == RenderGate.BlockReason.None;
			}
		}

		public void SetRenderFrame(int renderFrame)
		{
			_renderFrame = renderFrame;
		}

		public void SetFrameOffset(int offset)
		{
			_frameOffset = offset;
		}
	}
}

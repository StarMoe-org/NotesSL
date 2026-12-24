using System;
using System.Collections.Generic;
using System.Threading;
using CriWare;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Live2D.Cubism.Rendering;
using Live2D.Cubism.Rendering.Masking;
using UnityEngine;
using UnityEngine.Rendering;

namespace Live2DAnimation
{
	public class Live2DCharacterController
	{
		private Live2DCharacter _character;

		private Live2DCharacterControllerProfiler _profiler = new Live2DCharacterControllerProfiler();

		public static int SortingOrderRate = 1000;

		private bool _hasAppliedExpression;

		private bool? _NextMotionLoop;

		public Live2DCharacter Character => _character;

		public bool IsInitialized { get; private set; }

		public string DefaultMotionName => _character.DefaultMotionName;

		public string CurrentMotionName { get; private set; }

		public string CurrentExpressionName { get; private set; }

		public string NextMotionName { get; private set; }

		public bool LoopMotion { get; private set; }

		public float CurrentMotionFadeInTime { get; private set; }

		public float CurrentExpressionFadeInTime { get; private set; }

		public float NextMotionFadeInTime { get; private set; }

		public bool IsIgnoringAllUpdate => _character.IsIgnoringAllUpdate;

		public CubismRenderController GetRenderController => _character.GetRenderController;

		public async UniTask Init(Live2DCharacter character, CancellationToken token)
		{
			if (!IsInitialized)
			{
				_character = character;
				Live2DCharacter character2 = _character;
				bool hasAppliedExpression;
				if (character2.IsInitialized)
				{
					hasAppliedExpression = false;
				}
				else
				{
					character2.Init();
					await Warmup(standby: true, token);
					character2 = _character;
					hasAppliedExpression = true;
				}
				CurrentMotionName = character2.DefaultMotionName;
				CurrentExpressionName = _character.DefaultExpressionName;
				_hasAppliedExpression = hasAppliedExpression;
				IsInitialized = true;
			}
		}

		public async UniTask Warmup(bool standby, CancellationToken token)
		{
			if (!(_character == null))
			{
				await _character.Warmup(standby, token);
			}
		}

		public void Show(string motionName = "", string expressionName = "", float fadeInTime = -1f)
		{
			_character.Show();
			if (string.IsNullOrEmpty(motionName))
			{
				PlayDefaultMotion(fadeInTime);
			}
			else
			{
				PlayMotion(motionName, fadeInTime);
			}
			if (string.IsNullOrEmpty(expressionName))
			{
				PlayDefaultExpression(fadeInTime);
			}
			else
			{
				PlayExpression(expressionName, fadeInTime);
			}
		}

		public bool IsShowing()
		{
			Live2DCharacter character = _character;
			if (character is not null)
			{
				return character.IsShowing();
			}
			return false;
		}

		public void SetIgnoreAllUpdate(bool ignore)
		{
			_character.SetIgnoreAllUpdate(ignore);
		}

		public void SetDistributedUpdate(ILive2DUpdateScheduler scheduler)
		{
			_character.SetDistributedUpdate(scheduler);
		}

		public void OnUpdate()
		{
			IDisposable disposable = _profiler.BeginSample(Live2DCharacterControllerProfiler.Type.UpdateCheck);
			int num;
			if (IsInitialized)
			{
				Live2DCharacter character = _character;
				try
				{
					num = ((!(character == null)) ? (_character.IsShowing() ? 6 : 3) : 3);
				}
				finally
				{
					disposable?.Dispose();
				}
			}
			else
			{
				Exception ex = null;
				num = 3;
				disposable?.Dispose();
				if (ex != null)
				{
					throw ex;
				}
			}
			if (num != 6 && num != 0)
			{
				return;
			}
			int num2;
			using (_profiler.BeginSample(Live2DCharacterControllerProfiler.Type.CharacterUpdate))
			{
				num2 = ((!_character.OnUpdate()) ? 3 : 8);
			}
			if ((num2 | 8) != 8 || _character.MotionController.IsAnyPlayingAnimation())
			{
				return;
			}
			using (_profiler.BeginSample(Live2DCharacterControllerProfiler.Type.HandlingLoopMotion))
			{
				HandlingLoopMotion();
			}
		}

		private void HandlingLoopMotion()
		{
			IDisposable disposable = _profiler.BeginSample(Live2DCharacterControllerProfiler.Type.PlayNextMotion);
			string value = NextMotionName;
			try
			{
				if (!string.IsNullOrEmpty(value))
				{
					PlayMotion(NextMotionName, NextMotionFadeInTime);
					bool? nextMotionLoop = _NextMotionLoop;
					if (nextMotionLoop.HasValue)
					{
						LoopMotion = nextMotionLoop.Value;
					}
					NextMotionName = string.Empty;
					NextMotionFadeInTime = -1f;
					_NextMotionLoop = null;
					return;
				}
			}
			finally
			{
				disposable?.Dispose();
			}
			IDisposable disposable2 = _profiler.BeginSample(Live2DCharacterControllerProfiler.Type.PlayIdleMotion);
			string motionName = CurrentMotionName;
			try
			{
				if (IsDefaultMotion(motionName))
				{
					_character.Idle(0f);
					return;
				}
			}
			finally
			{
				disposable2?.Dispose();
			}
			if (!LoopMotion)
			{
				return;
			}
			IDisposable disposable3 = _profiler.BeginSample(Live2DCharacterControllerProfiler.Type.PlayLoopMotion);
			string motionName2 = CurrentMotionName;
			float fadeInTime = CurrentMotionFadeInTime;
			try
			{
				PlayMotion(motionName2, fadeInTime);
			}
			finally
			{
				disposable3?.Dispose();
			}
		}

		public void OnLateUpdate()
		{
			if (IsInitialized && _character != null)
			{
				_character.OnLateUpdate();
			}
		}

		public void ApplyCurrentStateImmediately()
		{
			_character?.ApplyCurrentStateImmediately();
		}

		public void SetParent(Transform parent, bool worldPositionStays = false)
		{
			_character.SetParent(parent, worldPositionStays);
		}

		public void SetLayer(int layer)
		{
			_character.SetLayer(layer);
		}

		public void SetLayer(string layerName)
		{
			_character.SetLayer(layerName);
		}

		public void SetSortingOrder(int sortingOrder)
		{
			_character.GetRenderController.SortingOrder = SortingOrderRate * sortingOrder;
		}

		public void Pause()
		{
			_character.Pause();
		}

		public void Resume()
		{
			_character.Resume();
		}

		public void SetMotionSpeed(float speed)
		{
			_character.SetMotionSpeed(speed);
		}

		public bool HasMotion(string motionName)
		{
			return _character.HasMotion(motionName);
		}

		public void PlayMotion(string motionName, float fadeInTime = -1f)
		{
			if (!string.IsNullOrEmpty(motionName))
			{
				CurrentMotionName = motionName;
				Live2DCharacter character = _character;
				CurrentMotionFadeInTime = fadeInTime;
				character.PlayMotion(motionName, fadeInTime);
			}
		}

		public void PlayMotionWithoutFade(string motionName)
		{
			float num = CurrentMotionFadeInTime;
			PlayMotion(motionName, 0f);
			CurrentMotionFadeInTime = num;
		}

		public void PlayDefaultMotionWithoutFade()
		{
			string defaultMotionName = _character.DefaultMotionName;
			float num = CurrentMotionFadeInTime;
			PlayMotion(defaultMotionName, 0f);
			CurrentMotionFadeInTime = num;
		}

		public void SetNextMotion(string motionName, float fadeInTime = -1f, bool? loop = null)
		{
			if (!string.IsNullOrEmpty(motionName))
			{
				NextMotionName = motionName;
				NextMotionFadeInTime = fadeInTime;
				_NextMotionLoop = loop;
			}
		}

		public void ClearNextMotion()
		{
			NextMotionName = string.Empty;
			_NextMotionLoop = null;
			NextMotionFadeInTime = -1f;
		}

		public void PlayDefaultMotion(float fadeInTime = -1f)
		{
			PlayMotion(_character.DefaultMotionName, fadeInTime);
		}

		public bool IsPlayingMotion()
		{
			return _character.MotionController.IsAnyPlayingAnimation();
		}

		public void PlayExpression(string expressionName, float fadeInTime = -1f)
		{
			if (!string.IsNullOrEmpty(expressionName))
			{
				if (_hasAppliedExpression && string.Equals(CurrentExpressionName, expressionName, StringComparison.Ordinal))
				{
					CurrentExpressionFadeInTime = fadeInTime;
					return;
				}
				CurrentExpressionName = expressionName;
				Live2DCharacter character = _character;
				CurrentExpressionFadeInTime = fadeInTime;
				character.PlayExpression(expressionName, fadeInTime);
				_hasAppliedExpression = _character.IsShowing();
			}
		}

		public void PlayDefaultExpression(float fadeInTime = -1f)
		{
			CurrentExpressionName = _character.DefaultExpressionName;
			Live2DCharacter character = _character;
			CurrentExpressionFadeInTime = fadeInTime;
			character.PlayExpression(CurrentExpressionName, fadeInTime);
			_hasAppliedExpression = _character.IsShowing();
		}

		public void SetLocalScale(float scale)
		{
			_character.SetLocalScale(scale);
		}

		public void SetLocalPosition(Vector3 position)
		{
			_character.SetLocalPosition(position);
		}

		public Transform GetHeadAnchor()
		{
			return _character.GetHeadAnchor();
		}

		public Transform GetStomachAnchor()
		{
			return _character.GetStomachAnchor();
		}

		public void SetLightingEnabled(bool flag)
		{
			_character.SetLightingEnabled(flag);
		}

		public void SetLoopMotion(bool flag)
		{
			LoopMotion = flag;
		}

		public void SetPhysicsEnabled(bool flag)
		{
			_character.SetPhysicsEnabled(flag);
		}

		public bool IsDefaultMotion(string motionName)
		{
			return _character.DefaultMotionName == motionName;
		}

		public bool IsScheduled()
		{
			return _character.IsScheduledForUpdate();
		}

		public void SetMaskTexture(CubismMaskTexture maskTexture)
		{
			_character.SetMaskTexture(maskTexture);
		}

		public void ForceUpdateNow()
		{
			_character.ForceUpdateNow();
		}

		public void UpdateMask(CommandBuffer commandBuffer)
		{
			_character.UpdateMask(commandBuffer);
		}

		public void EnsureMouthParameter()
		{
			_character.EnsureMouthParameter();
		}

		public void EnableMouthOpening(bool enable)
		{
			_character.EnableMouthOpening(enable);
		}
	}
}

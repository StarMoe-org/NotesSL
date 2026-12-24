using System;
using App.LiveBase;
using UnityEngine;

namespace App.Live
{
	public class LaneLuckSymbolView : MonoBehaviour, ILuckSymbolView
	{
		[SerializeField]
		private GameObject _rootObject;

		[SerializeField]
		private LuckAnimatorHandler _animatorHandler;

		[SerializeField]
		private Animator _normal;

		[SerializeField]
		private Animator _rainbow;

		[SerializeField]
		private LuckGauge _gauge;

		[SerializeField]
		private Transform _scaleTarget;

		[SerializeField]
		private ParticleSystem[] _scaleEffectTarget;

		[SerializeField]
		private SpriteRenderer _normalLabel;

		[SerializeField]
		private SpriteRenderer _scoreUpLabel;

		[SerializeField]
		private float[] _scaleUpFactor = new float[4] { 1f, 1.1f, 1.2f, 1.3f };

		private static readonly int _inClipName = Animator.StringToHash("gekisou_luck_hatena_in");

		private static readonly int _outClipName = Animator.StringToHash("gekisou_luck_hatena_out");

		private static readonly int _inRainbowClipName = Animator.StringToHash("gekisou_luck_hatena_rainbow_in");

		private static readonly int _outRainbowClipName = Animator.StringToHash("gekisou_luck_hatena_rainbow_out");

		private static readonly int _hideClipName = Animator.StringToHash("gekisou_luck_hatena_hide");

		private bool _isLoop;

		private Vector3 _rushScale;

		private float _effectScale;

		private Animator _currentAnimator;

		public void Initialize()
		{
			_animatorHandler.Initialize();
			Vector3 localScale = _scaleTarget.localScale;
			ParticleSystem[] scaleEffectTarget = _scaleEffectTarget;
			_rushScale = localScale;
			float startSizeYMultiplier = scaleEffectTarget[0].main.startSizeYMultiplier;
			SpriteRenderer normalLabel = _normalLabel;
			_effectScale = startSizeYMultiplier;
			normalLabel.gameObject.SetActiveFast(active: true);
			_scoreUpLabel.gameObject.SetActiveFast(active: false);
		}

		public void ManualUpdate(float deltaTime)
		{
			if (!_isLoop)
			{
				if (!_animatorHandler.IsDone)
				{
					_animatorHandler.ManualUpdate(deltaTime);
					return;
				}
				PlayInClip();
				_isLoop = true;
			}
			_animatorHandler.ManualUpdate(deltaTime);
		}

		public void ResetView()
		{
			_gauge.Initialize();
			ResetSymbol();
		}

		public void SetActive(bool isActive)
		{
			gameObject.SetActiveFast(isActive);
			if (isActive)
			{
				ResetSymbol();
			}
		}

		public void SetGauge(float value, ChanceNoteLotResult next, bool isRush)
		{
			ApplyGaugeValue(value, next, isRush);
		}

		private void ResetSymbol()
		{
			_currentAnimator = _normal;
			SetRushLabel(isRush: false);
			_gauge.SetRushMode(isOn: false);
			_animatorHandler.Play(0);
			if (gameObject.activeInHierarchy)
			{
				_normal.Play(_inClipName);
				_rainbow.Play(_hideClipName);
			}
			else
			{
				_isLoop = false;
			}
		}

		public void SetLotResult(ChanceNoteLotResult result, int rushCombo)
		{
			PlayLotResult(result, rushCombo);
		}

		private void ApplyGaugeValue(float value, ChanceNoteLotResult next, bool isRush)
		{
			_gauge.SetGauge(value, isRush);
			_animatorHandler.ChangeSpeed(_isLoop ? value : 1f);
		}

		private void PlayLotResult(ChanceNoteLotResult result, int rushCombo)
		{
			if ((uint)result < 4u)
			{
				SetScale(rushCombo);
				_gauge.SetRushMode(rushCombo > 0);
				SetRushLabel(rushCombo > 0);
				PlayOutClip();
				_animatorHandler.Play((int)(result + 2));
				_currentAnimator = ((rushCombo <= 0) ? _normal : _rainbow);
				_isLoop = false;
				return;
			}
			throw new ArgumentOutOfRangeException("result", result, null);
		}

		private void SetScale(int rushCombo)
		{
			int num = rushCombo + -1;
			float[] scaleUpFactor = _scaleUpFactor;
			int num2 = scaleUpFactor.Length;
			int num3 = ((num >= 0) ? ((num >= num2 + -1) ? (num2 + -1) : num) : 0);
			if ((uint)num3 >= (uint)num2)
			{
				throw new IndexOutOfRangeException();
			}
			Transform scaleTarget = _scaleTarget;
			if (scaleTarget is null)
			{
				throw new NullReferenceException();
			}
			float y = _rushScale.y;
			float z = _rushScale.z;
			float x = _rushScale.x;
			float num4 = scaleUpFactor[num3];
			scaleTarget.localScale = new Vector3
			{
				x = num4 * x,
				y = num4 * y,
				z = num4 * z
			};
			ParticleSystem[] scaleEffectTarget = _scaleEffectTarget;
			int num5 = 0;
			long num6 = 0L;
			while (num5 < scaleEffectTarget.Length)
			{
				ParticleSystem.MainModule main = scaleEffectTarget[(nint)num6].main;
				main.startSizeYMultiplier = num4 * _effectScale;
				scaleEffectTarget = _scaleEffectTarget;
				num5++;
				num6++;
			}
		}

		public void SetRootScale(Vector3 scale)
		{
			_rootObject.transform.localScale = scale;
		}

		private void SetRushLabel(bool isRush)
		{
			_normalLabel.gameObject.SetActiveFast(!isRush);
			_scoreUpLabel.gameObject.SetActiveFast(isRush);
		}

		private void PlayOutClip()
		{
			bool flag = _currentAnimator == _rainbow;
			_currentAnimator.Play((!flag) ? _outClipName : _outRainbowClipName, 0);
		}

		private void PlayInClip()
		{
			bool flag = _currentAnimator == _rainbow;
			Animator currentAnimator = _currentAnimator;
			Animator animator;
			if (flag)
			{
				currentAnimator.Play(_inRainbowClipName, 0);
				animator = _normal;
			}
			else
			{
				currentAnimator.Play(_inClipName, 0);
				animator = _rainbow;
			}
			animator.Play(_hideClipName);
		}
	}
}

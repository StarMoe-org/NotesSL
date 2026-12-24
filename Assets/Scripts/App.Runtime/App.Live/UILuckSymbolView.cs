using System;
using App.LiveBase;
using UnityEngine;
using UnityEngine.UI;

namespace App.Live
{
	public class UILuckSymbolView : MonoBehaviour, ILuckSymbolView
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
		private UILuckGauge _gauge;

		[SerializeField]
		private RectTransform _scaleTarget;

		[SerializeField]
		private Image _normalLabel;

		[SerializeField]
		private Image _scoreUpLabel;

		[SerializeField]
		private float[] _scaleUpFactor = new float[4] { 1f, 1.1f, 1.2f, 1.3f };

		private static readonly int _inClipName = Animator.StringToHash("gekisou_luck_hatena_in");

		private static readonly int _outClipName = Animator.StringToHash("gekisou_luck_hatena_out");

		private static readonly int _inRainbowClipName = Animator.StringToHash("gekisou_luck_hatena_rainbow_in");

		private static readonly int _outRainbowClipName = Animator.StringToHash("gekisou_luck_hatena_rainbow_out");

		private static readonly int _hideClipName = Animator.StringToHash("gekisou_luck_hatena_hide");

		private bool _isLoop;

		private Vector3 _rushScale = Vector3.one;

		private Animator _currentAnimator;

		public void Initialize()
		{
			_animatorHandler.Initialize();
			Vector3 localScale = _scaleTarget.localScale;
			Image normalLabel = _normalLabel;
			_rushScale = localScale;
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
		}

		public void SetGauge(float value, ChanceNoteLotResult next, bool isRush)
		{
			ApplyGaugeValue(value, next, isRush);
		}

		public void SetLotResult(ChanceNoteLotResult result, int rushCombo)
		{
			PlayLotResult(result, rushCombo);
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

		private void ApplyGaugeValue(float value, ChanceNoteLotResult next, bool isRush)
		{
			_gauge.SetGauge(value, isRush);
			if (_animatorHandler.IsDone)
			{
				PlayShake(next);
			}
			_animatorHandler.ChangeSpeed(_isLoop ? value : 1f);
		}

		private void PlayShake(ChanceNoteLotResult lot)
		{
			int num = UnityEngine.Random.Range(0, 100);
			ChanceNoteLotResult chanceNoteLotResult = (ChanceNoteLotResult)(((num > 29) ? ((int)lot) : ((0 - num >= 0) ? (-((0 - (num & 3)) & 3)) : (num & 3))) + -1);
			_animatorHandler.PlayShake((chanceNoteLotResult != ChanceNoteLotResult.SuperHit) ? (((chanceNoteLotResult == ChanceNoteLotResult.Hit) ? 1 : 0) & 1) : ((int)chanceNoteLotResult));
			_isLoop = true;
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
			RectTransform scaleTarget = _scaleTarget;
			if (scaleTarget is null)
			{
				throw new NullReferenceException();
			}
			float x = _rushScale.x;
			float y = _rushScale.y;
			float z = _rushScale.z;
			float num4 = scaleUpFactor[num3];
			scaleTarget.localScale = new Vector3
			{
				x = num4 * x,
				y = num4 * y,
				z = z * num4
			};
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

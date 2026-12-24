using System;
using System.Collections.Generic;
using Cysharp.Text;
using DG.Tweening;
using Fwk.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ZLinq;

namespace App.Live
{
	public class LiveLifeGaugeView : UIPart
	{
		internal enum Type
		{
			Normal,
			Danger,
			OverHeal
		}

		[Serializable]
		internal class TypeSetting
		{
			public Type type;

			public Color baseColor;

			public Color textColor;

			public Material textMaterial;

			public Sprite heartSprite;
		}

		private int _viewMaxLife;

		[SerializeField]
		private TypeSetting[] _typeSettings;

		[SerializeField]
		private TextMeshProUGUI _lifeText;

		[SerializeField]
		private RectTransform _gauge;

		[SerializeField]
		private RectTransform _overHealGauge;

		[SerializeField]
		private CanvasGroup _overHealGaugeCanvasGroup;

		[SerializeField]
		private Image _fillImage;

		[SerializeField]
		private Image _heartImage;

		private Dictionary<Type, TypeSetting> _typeSettingMap;

		private int _currentLife;

		private int _prevLife;

		private int _lastShownLife = int.MinValue;

		private int _dangerThresholdLife;

		private Tweener _updateTweener;

		private Tweener _setWithAnim;

		private bool _isInitialized;

		private float _initGaugeWidth;

		public bool Pause
		{
			get
			{
				Tweener updateTweener = _updateTweener;
				if (updateTweener != null)
				{
					return !updateTweener.IsPlaying();
				}
				return false;
			}
			set
			{
				Tweener updateTweener = _updateTweener;
				if (value)
				{
					updateTweener?.Pause();
				}
				else
				{
					updateTweener?.Play();
				}
			}
		}

		public void Initialize(int maxLife, int dangerLife)
		{
			if (!_isInitialized)
			{
				Vector2 sizeDelta = _gauge.sizeDelta;
				TypeSetting[] typeSettings = _typeSettings;
				_initGaugeWidth = sizeDelta.x;
				_typeSettingMap = typeSettings.AsValueEnumerable().ToDictionary((TypeSetting it) => it.type, (TypeSetting it) => it);
				_isInitialized = true;
			}
			_viewMaxLife = maxLife;
			_dangerThresholdLife = dangerLife;
			_updateTweener = null;
			_setWithAnim?.Kill();
			int num = maxLife & ~((int)((uint)maxLife >> 31 << 31) >> 31);
			_setWithAnim = DOTween.To(DoGetter, DoSetter, 1f, 0.24f).SetAutoKill(autoKillOnCompletion: false).Pause();
			_prevLife = num;
			_lastShownLife = int.MinValue;
			_currentLife = num;
			UpdateLife(num);
		}

		protected override void OnKilled()
		{
			_updateTweener = null;
			_setWithAnim?.Kill();
			_setWithAnim = null;
		}

		public void UpdateView(int currentLife)
		{
			if (_currentLife != currentLife)
			{
				_updateTweener = _setWithAnim;
				int lastShownLife = _lastShownLife;
				_currentLife = currentLife & ~((int)((uint)currentLife >> 31 << 31) >> 31);
				_prevLife = lastShownLife;
				_updateTweener?.Restart();
			}
		}

		private float DoGetter()
		{
			return 0f;
		}

		private void DoSetter(float value)
		{
			int currentLife = _currentLife;
			int prevLife = _prevLife;
			float num = ((value < 0f) ? 0f : ((!(value > 1f)) ? value : 1f)) * ((float)currentLife - (float)prevLife) + (float)prevLife;
			int life;
			if (num == float.PositiveInfinity)
			{
				life = int.MinValue;
			}
			else
			{
				float num2 = num;
				life = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			UpdateLife(life);
		}

		private void UpdateLife(int life)
		{
			if (_lastShownLife != life)
			{
				RectTransform gauge = _gauge;
				_lastShownLife = life;
				int viewMaxLife = _viewMaxLife;
				float initGaugeWidth = _initGaugeWidth;
				Vector2 sizeDelta = gauge.sizeDelta;
				gauge.sizeDelta = new Vector2
				{
					x = (((float)life / (float)viewMaxLife < 0f) ? 0f : ((!((float)life / (float)viewMaxLife > 1f)) ? ((float)life / (float)viewMaxLife) : 1f)) * initGaugeWidth,
					y = sizeDelta.y
				};
				_overHealGaugeCanvasGroup.alpha = ((!((float)(life - viewMaxLife) / (float)viewMaxLife > 0f)) ? 0f : 1f);
				RectTransform overHealGauge = _overHealGauge;
				float initGaugeWidth2 = _initGaugeWidth;
				Vector2 sizeDelta2 = overHealGauge.sizeDelta;
				overHealGauge.sizeDelta = new Vector2
				{
					x = (((float)(life - viewMaxLife) / (float)viewMaxLife < 0f) ? 0f : ((!((float)(life - viewMaxLife) / (float)viewMaxLife > 1f)) ? ((float)(life - viewMaxLife) / (float)viewMaxLife) : 1f)) * initGaugeWidth2,
					y = sizeDelta2.y
				};
				_lifeText.SetTextFormat("{0}", life);
				Type targetType = GetTargetType(life);
				TypeSetting typeSetting = _typeSettingMap[targetType];
				_fillImage.color = typeSetting.baseColor;
				_heartImage.sprite = typeSetting.heartSprite;
				_lifeText.fontSharedMaterial = typeSetting.textMaterial;
				_lifeText.color = typeSetting.textColor;
			}
		}

		private Type GetTargetType(int life)
		{
			if (_viewMaxLife < life)
			{
				return Type.OverHeal;
			}
			return (Type)(((_dangerThresholdLife >= life) ? 1 : 0) & 1);
		}
	}
}

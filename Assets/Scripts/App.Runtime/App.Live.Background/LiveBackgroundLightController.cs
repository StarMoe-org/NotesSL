using App.Live.Data;
using App.Master;
using UnityEngine;

namespace App.Live.Background
{
	[ExecuteInEditMode]
	public class LiveBackgroundLightController : MonoBehaviour
	{
		[SerializeField]
		private BlinkLightView _blinkLightView;

		[SerializeField]
		private LiveBackgroundMovingLightController _movingLightController;

		[SerializeField]
		private float _fadeDuration = 0.2f;

		private ColorChangeStatus _colorChangeStatus;

		private LiveStageLightSetting _lightSetting;

		private bool _isMovingLightEnabled = true;

		public void SetBlinkLightView(BlinkLightView blinkLightView)
		{
			_blinkLightView = blinkLightView;
		}

		public void Initialize(LiveStageLightSetting lightSetting, bool isShowStageEffect = true)
		{
			_lightSetting = lightSetting;
			if (_blinkLightView == null)
			{
				Debug.LogError("[LiveBackgroundLightController] BlinkLightView が未設定です（StageBlinkLight のロード失敗の可能性）");
			}
			if (_blinkLightView != null)
			{
				_blinkLightView.Initialize(lightSetting.NormalStageLightMoveType);
				Color[] normalLightColors = lightSetting.NormalLightColors;
				_blinkLightView.SetAllColors(normalLightColors);
			}
			_colorChangeStatus = new ColorChangeStatus(_lightSetting, _fadeDuration);
			_movingLightController.Initialize();
			_movingLightController.TurnOff();
			if (_blinkLightView != null)
			{
				_blinkLightView.TurnOff();
			}
			_isMovingLightEnabled = isShowStageEffect;
		}

		public void OnMusicStart()
		{
			_colorChangeStatus.SetAlpha(0f);
			if (_blinkLightView != null)
			{
				_blinkLightView.PlayOnStart();
			}
			if (_isMovingLightEnabled)
			{
				LiveStageLightSetting lightSetting = _lightSetting;
				_movingLightController.PlayOnStart(lightSetting.NormalLazerLightMoveType);
				ColorChangeStatus colorChangeStatus = _colorChangeStatus;
				_movingLightController.SetBottomColors(colorChangeStatus.GetCurrentColors(StageLightSpotType.MainFloorBackSpot));
				ColorChangeStatus colorChangeStatus2 = _colorChangeStatus;
				_movingLightController.SetUpperColors(colorChangeStatus2.GetCurrentColors(StageLightSpotType.MainTrussMidSpot));
				ColorChangeStatus colorChangeStatus3 = _colorChangeStatus;
				_movingLightController.SetSideColors(colorChangeStatus3.GetCurrentColors(StageLightSpotType.MainPillarHighSpot));
				_movingLightController.ForceUpdate();
			}
		}

		public void SetFrameResult(IReadOnlyPresentationFrameResult frameResult)
		{
			if (frameResult != null)
			{
				SetOverrideColor(frameResult.CurrentBackgroundColor);
			}
		}

		public void ChangeStageLightType(StageLightColorStatusType lightType)
		{
			LiveBackgroundMovingLightController movingLightController;
			LiveMusicLightMoveType moveType;
			switch (lightType)
			{
			default:
				return;
			case StageLightColorStatusType.Normal:
			{
				SetNormalColors();
				if (_blinkLightView != null)
				{
					LiveStageLightSetting lightSetting3 = _lightSetting;
					_blinkLightView.ChangeSpeed(lightSetting3.NormalStageLightMoveType);
				}
				if (!_isMovingLightEnabled)
				{
					return;
				}
				LiveStageLightSetting lightSetting4 = _lightSetting;
				movingLightController = _movingLightController;
				moveType = lightSetting4.NormalLazerLightMoveType;
				break;
			}
			case StageLightColorStatusType.Chorus:
			{
				SetChorusColors();
				if (_blinkLightView != null)
				{
					LiveStageLightSetting lightSetting = _lightSetting;
					_blinkLightView.ChangeSpeed(lightSetting.ChorusStageLightMoveType);
				}
				if (!_isMovingLightEnabled)
				{
					return;
				}
				LiveStageLightSetting lightSetting2 = _lightSetting;
				movingLightController = _movingLightController;
				moveType = lightSetting2.ChorusLazerLightMoveType;
				break;
			}
			}
			movingLightController.ChangeMode(moveType);
		}

		private void SetOverrideColor(Color? color)
		{
			ColorChangeStatus colorChangeStatus = _colorChangeStatus;
			bool hasValue = ((Color?)colorChangeStatus.OverrideColor).HasValue;
			if (hasValue == color.HasValue)
			{
				if (!hasValue)
				{
					return;
				}
				float r = ((Color?)colorChangeStatus.OverrideColor).GetValueOrDefault().r;
				float g = ((Color?)colorChangeStatus.OverrideColor).GetValueOrDefault().g;
				float b = ((Color?)colorChangeStatus.OverrideColor).GetValueOrDefault().b;
				float a = ((Color?)colorChangeStatus.OverrideColor).GetValueOrDefault().a;
				if ((a - color.GetValueOrDefault().a) * (a - color.GetValueOrDefault().a) + ((b - color.GetValueOrDefault().b) * (b - color.GetValueOrDefault().b) + ((r - color.GetValueOrDefault().r) * (r - color.GetValueOrDefault().r) + (g - color.GetValueOrDefault().g) * (g - color.GetValueOrDefault().g))) < 9.9999994E-11f)
				{
					return;
				}
			}
			colorChangeStatus.SetOverrideColor(color);
			_colorChangeStatus.FadeStart(_fadeDuration);
		}

		private void SetChorusColors()
		{
			_colorChangeStatus.SetChangeColorMode(StageLightColorStatusType.Chorus);
			_colorChangeStatus.FadeStart(_fadeDuration);
		}

		private void SetNormalColors()
		{
			_colorChangeStatus.SetChangeColorMode(StageLightColorStatusType.Normal);
			_colorChangeStatus.FadeStart(_fadeDuration);
		}

		public void TurnOff()
		{
			if (_blinkLightView != null)
			{
				_blinkLightView.TurnOff();
			}
			if (_isMovingLightEnabled)
			{
				_movingLightController.TurnOff();
			}
		}

		public void ManualUpdate(float deltaTime)
		{
			ColorChangeStatus colorChangeStatus = _colorChangeStatus;
			if (colorChangeStatus.IsFading)
			{
				colorChangeStatus.Update(deltaTime);
				if (_blinkLightView != null)
				{
					Color[] currentColors = _colorChangeStatus.CurrentColors;
					_blinkLightView.SetAllColors(currentColors);
				}
				if (_isMovingLightEnabled)
				{
					ColorChangeStatus colorChangeStatus2 = _colorChangeStatus;
					_movingLightController.SetBottomColors(colorChangeStatus2.GetCurrentColors(StageLightSpotType.MainFloorBackSpot));
					ColorChangeStatus colorChangeStatus3 = _colorChangeStatus;
					_movingLightController.SetUpperColors(colorChangeStatus3.GetCurrentColors(StageLightSpotType.MainTrussMidSpot));
					ColorChangeStatus colorChangeStatus4 = _colorChangeStatus;
					_movingLightController.SetSideColors(colorChangeStatus4.GetCurrentColors(StageLightSpotType.MainPillarHighSpot));
				}
			}
			if (_blinkLightView != null)
			{
				_blinkLightView.ManualUpdate(deltaTime);
			}
			if (_isMovingLightEnabled)
			{
				_movingLightController.ManualUpdate(deltaTime);
			}
		}
	}
}

using System;
using Fwk.Generic;
using NaughtyAttributes;
using UnityEngine;

namespace Fwk.UI
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(RectTransform))]
	[ExecuteInEditMode]
	public sealed class UISafeArea : UIPart
	{
		[Space]
		[Header("Required margin")]
		[SerializeField]
		private bool _useRequiredMargin = true;

		[Header("Required margin : X:左, Y:上, Z:右, W:下")]
		[SerializeField]
		private Vector4 _requiredMargin = new Vector4
		{
			x = 40f,
			y = 40f,
			z = 40f,
			w = 40f
		};

		[Space]
		[Header("Flexible margin")]
		[SerializeField]
		private bool _useFlexibleMargin;

		[Header("Flexible margin : X:左, Y:上, Z:右, W:下")]
		[SerializeField]
		private Vector4 _flexibleMargin = new Vector4
		{
			x = 20f,
			y = 20f,
			z = 20f,
			w = 40f
		};

		[SerializeField]
		private GameObject? _flexibleMarginContent;

		private Rect _adjustedSafeArea = new Rect(-1f, -1f, -1f, -1f);

		private float _adjustedScreenWidth = -1f;

		private float _adjustedScreenHeight = -1f;

		private Vector2 _adjustedCanvasSize = new Vector2
		{
			x = -1f,
			y = -1f
		};

		private bool _hasRegisteredResolutionChangedCallback;

		public RectTransform TargetRectTransform
		{
			get
			{
				if (_useFlexibleMargin)
				{
					GameObject flexibleMarginContent = _flexibleMarginContent;
					if (flexibleMarginContent is null)
					{
						return RectTransform;
					}
					Transform transform = flexibleMarginContent.transform;
					if (transform is null)
					{
						return RectTransform;
					}
					if (!(transform is RectTransform))
					{
						return RectTransform;
					}
					return transform as RectTransform;
				}
				return RectTransform;
			}
		}

		protected override void OnKilled()
		{
			SingletonBehaviour<ScreenManager>.Instance?.UnregisterResolutionChangedCallback(OnResolutionChanged);
			SingletonBehaviour<ScreenManager>.Instance?.UnregisterResolutionChangedCallback(AdjustToSafeAreaWithRequiredMargin);
			SingletonBehaviour<ScreenManager>.Instance?.UnregisterResolutionChangedCallback(AdjustToSafeAreaWithFlexibleMargin);
			SingletonBehaviour<ScreenManager>.Instance?.UnregisterResolutionChangedCallback(DoLayoutEdgeAnchor);
		}

		[Button(null, EButtonEnableMode.Always)]
		public void ForceUpdate()
		{
			_adjustedSafeArea = new Rect(-1f, -1f, -1f, -1f);
			_adjustedScreenWidth = -1f;
			_adjustedScreenHeight = -1f;
			_adjustedCanvasSize = new Vector2
			{
				x = -1f,
				y = -1f
			};
			OnResolutionChanged();
			AdjustToSafeAreaWithRequiredMargin();
			AdjustToSafeAreaWithFlexibleMargin();
			UISafeAreaLayoutUtility.DoLayoutEdgeAnchors(TargetRectTransform);
		}

		private void Start()
		{
			if (!_hasRegisteredResolutionChangedCallback)
			{
				RegisterScreenResolutionChangedFunction();
			}
		}

		private void RegisterScreenResolutionChangedFunction()
		{
			if (!_hasRegisteredResolutionChangedCallback && SingletonBehaviour<ScreenManager>.ExistsInstance())
			{
				SingletonBehaviour<ScreenManager>.Instance.RegisterResolutionChangedCallback(OnResolutionChanged);
				SingletonBehaviour<ScreenManager>.Instance.RegisterResolutionChangedCallback(AdjustToSafeAreaWithRequiredMargin);
				SingletonBehaviour<ScreenManager>.Instance.RegisterResolutionChangedCallback(AdjustToSafeAreaWithFlexibleMargin);
				SingletonBehaviour<ScreenManager>.Instance.RegisterResolutionChangedCallback(DoLayoutEdgeAnchor);
				OnResolutionChanged();
				AdjustToSafeAreaWithRequiredMargin();
				AdjustToSafeAreaWithFlexibleMargin();
				UISafeAreaLayoutUtility.DoLayoutEdgeAnchors(TargetRectTransform);
				_hasRegisteredResolutionChangedCallback = true;
			}
		}

		private void OnResolutionChanged()
		{
			if (_useFlexibleMargin || _useRequiredMargin || !enabled)
			{
				return;
			}
			Rect screenSafeArea = ScreenManager.ScreenSafeArea;
			int screenHeight = ScreenManager.ScreenHeight;
			if (screenSafeArea.height == (float)screenHeight)
			{
				Rect screenSafeArea2 = ScreenManager.ScreenSafeArea;
				int screenWidth = ScreenManager.ScreenWidth;
				if (screenSafeArea2.width == (float)screenWidth)
				{
					return;
				}
			}
			enabled = false;
			int screenWidth2 = ScreenManager.ScreenWidth;
			int screenHeight2 = ScreenManager.ScreenHeight;
			UISafeAreaLayoutUtility.ApplyLegacySafeAreaWithoutRequiredMargin(safeArea: ScreenManager.ScreenSafeArea, rectTransform: RectTransform, screenWidth: screenWidth2, screenHeight: screenHeight2);
		}

		private void AdjustToSafeAreaWithRequiredMargin()
		{
			if (_useFlexibleMargin || !_useRequiredMargin)
			{
				return;
			}
			Vector2 sizeDelta = (RectTransform.GetComponentInParent<Canvas>(includeInactive: true).transform as RectTransform).sizeDelta;
			Rect screenSafeArea = ScreenManager.ScreenSafeArea;
			float x = ((Rect)_adjustedSafeArea).x;
			float y = ((Rect)_adjustedSafeArea).y;
			float width = ((Rect)_adjustedSafeArea).width;
			float height = ((Rect)_adjustedSafeArea).height;
			if (x == screenSafeArea.x && y == screenSafeArea.y && width == screenSafeArea.width && height == screenSafeArea.height)
			{
				float adjustedScreenWidth = _adjustedScreenWidth;
				int width2 = Screen.width;
				float num = ((!(Math.Abs(adjustedScreenWidth) > Math.Abs((float)width2))) ? Math.Abs((float)width2) : Math.Abs(adjustedScreenWidth)) * 1E-06f;
				float epsilon = Mathf.Epsilon;
				if (Math.Abs((float)width2 - adjustedScreenWidth) < ((!(num > epsilon * 8f)) ? (epsilon * 8f) : num))
				{
					float adjustedScreenHeight = _adjustedScreenHeight;
					int height2 = Screen.height;
					float num2 = ((!(Math.Abs(adjustedScreenHeight) > Math.Abs((float)height2))) ? Math.Abs((float)height2) : Math.Abs(adjustedScreenHeight)) * 1E-06f;
					float epsilon2 = Mathf.Epsilon;
					if (Math.Abs((float)height2 - adjustedScreenHeight) < ((!(num2 > epsilon2 * 8f)) ? (epsilon2 * 8f) : num2))
					{
						float x2 = _adjustedCanvasSize.x;
						float y2 = _adjustedCanvasSize.y;
						if ((x2 - sizeDelta.x) * (x2 - sizeDelta.x) + (y2 - sizeDelta.y) * (y2 - sizeDelta.y) < 9.9999994E-11f)
						{
							return;
						}
					}
				}
			}
			_flexibleMarginContent?.SetActiveFast(active: false);
			UISafeAreaLayoutUtility.ResetRectTransform(RectTransform);
			int width3 = Screen.width;
			int height3 = Screen.height;
			int width4 = Screen.width;
			int height4 = Screen.height;
			float x3 = _requiredMargin.x;
			float y3 = _requiredMargin.y;
			float z = _requiredMargin.z;
			float w = _requiredMargin.w;
			UISafeAreaLayoutUtility.ApplyAspectFitArea(RectTransform, new Rect((!(screenSafeArea.x * (sizeDelta.x / (float)width3) < x3)) ? (screenSafeArea.x * (sizeDelta.x / (float)width3)) : x3, (!(screenSafeArea.y * (sizeDelta.y / (float)height3) < w)) ? (screenSafeArea.y * (sizeDelta.y / (float)height3)) : w, screenSafeArea.width * (sizeDelta.x / (float)width3) + ((!(screenSafeArea.x * (sizeDelta.x / (float)width3) < x3)) ? -0f : (screenSafeArea.x * (sizeDelta.x / (float)width3) - x3)) + ((!(sizeDelta.x / (float)width3 * ((float)width4 - (screenSafeArea.x + screenSafeArea.width)) < z)) ? -0f : (sizeDelta.x / (float)width3 * ((float)width4 - (screenSafeArea.x + screenSafeArea.width)) - z)), screenSafeArea.height * (sizeDelta.y / (float)height3) + ((!(screenSafeArea.y * (sizeDelta.y / (float)height3) < w)) ? -0f : (screenSafeArea.y * (sizeDelta.y / (float)height3) - w)) + ((!(sizeDelta.y / (float)height3 * ((float)height4 - (screenSafeArea.y + screenSafeArea.height)) < y3)) ? -0f : (sizeDelta.y / (float)height3 * ((float)height4 - (screenSafeArea.y + screenSafeArea.height)) - y3))), new Rect(0f, 0f, sizeDelta.x, sizeDelta.y));
			_adjustedSafeArea = screenSafeArea;
			_adjustedScreenWidth = Screen.width;
			int height5 = Screen.height;
			_adjustedCanvasSize = sizeDelta;
			_adjustedScreenHeight = height5;
		}

		private void AdjustToSafeAreaWithFlexibleMargin()
		{
			if (!_useFlexibleMargin)
			{
				return;
			}
			_useRequiredMargin = false;
			Vector2 sizeDelta = (RectTransform.GetComponentInParent<Canvas>(includeInactive: true).transform as RectTransform).sizeDelta;
			Rect screenSafeArea = ScreenManager.ScreenSafeArea;
			if (Application.isPlaying)
			{
				float x = ((Rect)_adjustedSafeArea).x;
				float y = ((Rect)_adjustedSafeArea).y;
				float width = ((Rect)_adjustedSafeArea).width;
				float height = ((Rect)_adjustedSafeArea).height;
				if (x == screenSafeArea.x && y == screenSafeArea.y && width == screenSafeArea.width && height == screenSafeArea.height)
				{
					float adjustedScreenWidth = _adjustedScreenWidth;
					int width2 = Screen.width;
					float num = ((!(Math.Abs(adjustedScreenWidth) > Math.Abs((float)width2))) ? Math.Abs((float)width2) : Math.Abs(adjustedScreenWidth)) * 1E-06f;
					float epsilon = Mathf.Epsilon;
					if (Math.Abs((float)width2 - adjustedScreenWidth) < ((!(num > epsilon * 8f)) ? (epsilon * 8f) : num))
					{
						float adjustedScreenHeight = _adjustedScreenHeight;
						int height2 = Screen.height;
						float num2 = ((!(Math.Abs(adjustedScreenHeight) > Math.Abs((float)height2))) ? Math.Abs((float)height2) : Math.Abs(adjustedScreenHeight)) * 1E-06f;
						float epsilon2 = Mathf.Epsilon;
						if (Math.Abs((float)height2 - adjustedScreenHeight) < ((!(num2 > epsilon2 * 8f)) ? (epsilon2 * 8f) : num2))
						{
							float x2 = _adjustedCanvasSize.x;
							float y2 = _adjustedCanvasSize.y;
							if ((x2 - sizeDelta.x) * (x2 - sizeDelta.x) + (y2 - sizeDelta.y) * (y2 - sizeDelta.y) < 9.9999994E-11f)
							{
								return;
							}
						}
					}
				}
			}
			GameObject flexibleMarginContent = _flexibleMarginContent;
			GameObject gameObject;
			if (flexibleMarginContent is not null)
			{
				flexibleMarginContent.SetActiveFast(active: true);
				gameObject = _flexibleMarginContent;
			}
			else
			{
				gameObject = null;
			}
			if (gameObject == null)
			{
				return;
			}
			Vector4? vector = UISafeAreaGlobalSettings.Instance.RetrieveOverrideFlexibleMarginIfExists();
			float y3;
			float num3;
			float num4;
			float num5;
			if (vector.HasValue)
			{
				float x3 = vector.GetValueOrDefault().x;
				float z = vector.GetValueOrDefault().z;
				float w = vector.GetValueOrDefault().w;
				y3 = vector.GetValueOrDefault().y;
				num3 = w;
				num4 = z;
				num5 = x3;
			}
			else
			{
				num5 = _flexibleMargin.x;
				y3 = _flexibleMargin.y;
				num4 = _flexibleMargin.z;
				num3 = _flexibleMargin.w;
			}
			Transform transform = _flexibleMarginContent.transform;
			UISafeAreaLayoutUtility.ResetRectTransform(RectTransform);
			RectTransform rectTransform = ((transform is not null) ? (transform as RectTransform) : null);
			UISafeAreaLayoutUtility.ResetRectTransform(rectTransform);
			int width3 = Screen.width;
			int height3 = Screen.height;
			int width4 = Screen.width;
			int height4 = Screen.height;
			float num6 = ((screenSafeArea.width * (sizeDelta.x / (float)width3) - (((!(screenSafeArea.x * (sizeDelta.x / (float)width3) < num5)) ? 0f : (num5 - screenSafeArea.x * (sizeDelta.x / (float)width3) + 0f)) + ((!(sizeDelta.x / (float)width3 * ((float)width4 - (screenSafeArea.x + screenSafeArea.width)) < num4)) ? -0f : (num4 - sizeDelta.x / (float)width3 * ((float)width4 - (screenSafeArea.x + screenSafeArea.width))))) < 1920f - (num4 + num5)) ? ((screenSafeArea.width * (sizeDelta.x / (float)width3) - (((!(screenSafeArea.x * (sizeDelta.x / (float)width3) < num5)) ? 0f : (num5 - screenSafeArea.x * (sizeDelta.x / (float)width3) + 0f)) + ((!(sizeDelta.x / (float)width3 * ((float)width4 - (screenSafeArea.x + screenSafeArea.width)) < num4)) ? -0f : (num4 - sizeDelta.x / (float)width3 * ((float)width4 - (screenSafeArea.x + screenSafeArea.width)))))) / (1920f - (num4 + num5))) : 1f);
			float num7 = ((screenSafeArea.height * (sizeDelta.y / (float)height3) - (((!(screenSafeArea.y * (sizeDelta.y / (float)height3) < num3)) ? 0f : (num3 - screenSafeArea.y * (sizeDelta.y / (float)height3) + 0f)) + ((!(sizeDelta.y / (float)height3 * ((float)height4 - (screenSafeArea.y + screenSafeArea.height)) < y3)) ? -0f : (y3 - sizeDelta.y / (float)height3 * ((float)height4 - (screenSafeArea.y + screenSafeArea.height))))) < 1080f - (num3 + y3)) ? ((screenSafeArea.height * (sizeDelta.y / (float)height3) - (((!(screenSafeArea.y * (sizeDelta.y / (float)height3) < num3)) ? 0f : (num3 - screenSafeArea.y * (sizeDelta.y / (float)height3) + 0f)) + ((!(sizeDelta.y / (float)height3 * ((float)height4 - (screenSafeArea.y + screenSafeArea.height)) < y3)) ? -0f : (y3 - sizeDelta.y / (float)height3 * ((float)height4 - (screenSafeArea.y + screenSafeArea.height)))))) / (1080f - (num3 + y3))) : 1f);
			float num8;
			float num9;
			if (((!(num6 < num7)) ? num7 : num6) > 0f)
			{
				if (!(((!(num6 < num7)) ? num7 : num6) < 1f))
				{
					num8 = 0f;
					num9 = 0f;
				}
				else
				{
					float num10 = 1f / ((!(num6 < num7)) ? num7 : num6) + -1f;
					float num11 = (screenSafeArea.width * (sizeDelta.x / (float)width3) - (((!(screenSafeArea.x * (sizeDelta.x / (float)width3) < num5)) ? 0f : (num5 - screenSafeArea.x * (sizeDelta.x / (float)width3) + 0f)) + ((!(sizeDelta.x / (float)width3 * ((float)width4 - (screenSafeArea.x + screenSafeArea.width)) < num4)) ? -0f : (num4 - sizeDelta.x / (float)width3 * ((float)width4 - (screenSafeArea.x + screenSafeArea.width)))))) * num10 * 0.5f;
					num9 = (screenSafeArea.height * (sizeDelta.y / (float)height3) - (((!(screenSafeArea.y * (sizeDelta.y / (float)height3) < num3)) ? 0f : (num3 - screenSafeArea.y * (sizeDelta.y / (float)height3) + 0f)) + ((!(sizeDelta.y / (float)height3 * ((float)height4 - (screenSafeArea.y + screenSafeArea.height)) < y3)) ? -0f : (y3 - sizeDelta.y / (float)height3 * ((float)height4 - (screenSafeArea.y + screenSafeArea.height)))))) * num10 * 0.5f;
					num8 = num11;
				}
			}
			else
			{
				num8 = 0f;
				num9 = 0f;
			}
			rectTransform.localScale = new Vector3
			{
				x = ((!(num6 < num7)) ? num7 : num6),
				y = ((!(num6 < num7)) ? num7 : num6),
				z = 1f
			};
			rectTransform.offsetMin = new Vector2
			{
				x = ((!(screenSafeArea.x * (sizeDelta.x / (float)width3) < num5)) ? (screenSafeArea.x * (sizeDelta.x / (float)width3)) : num5) - num8,
				y = ((!(screenSafeArea.y * (sizeDelta.y / (float)height3) < num3)) ? (screenSafeArea.y * (sizeDelta.y / (float)height3)) : num3) - num9
			};
			rectTransform.offsetMax = new Vector2
			{
				x = -(((!(sizeDelta.x / (float)width3 * ((float)width4 - (screenSafeArea.x + screenSafeArea.width)) < num4)) ? (sizeDelta.x / (float)width3 * ((float)width4 - (screenSafeArea.x + screenSafeArea.width))) : num4) - num8),
				y = -(((!(sizeDelta.y / (float)height3 * ((float)height4 - (screenSafeArea.y + screenSafeArea.height)) < y3)) ? (sizeDelta.y / (float)height3 * ((float)height4 - (screenSafeArea.y + screenSafeArea.height))) : y3) - num9)
			};
			_adjustedSafeArea = screenSafeArea;
			_adjustedScreenWidth = Screen.width;
			_adjustedScreenHeight = Screen.height;
			_adjustedCanvasSize = sizeDelta;
		}

		private void DoLayoutEdgeAnchor()
		{
			UISafeAreaLayoutUtility.DoLayoutEdgeAnchors(TargetRectTransform);
		}
	}
}

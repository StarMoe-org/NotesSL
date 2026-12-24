using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Utility;
using UnityEngine;

namespace Fwk.Generic
{
	public sealed class ScreenManager : SingletonBehaviour<ScreenManager>
	{
		[SerializeField]
		private int _initialBaseLength = 1920;

		[SerializeField]
		private bool _isHorizontalScreen;

		private static int s_nativeWidth;

		private static int s_nativeHeight;

		private static bool s_hasWarnedNativeResolutionUnavailable;

		private static Rect s_pinnedSafeArea;

		private static int s_pinnedScreenWidth;

		private static int s_pinnedScreenHeight;

		private static ScreenOrientation s_pinnedOrientation;

		private static bool s_isSafeAreaPinned;

		private static readonly ReferenceCounter s_pinSafeAreaReferenceCounter = new ReferenceCounter();

		private int _cachedScreenWidth;

		private int _cachedScreenHeight;

		private Action _resolutionChangedCallback;

		private ScreenOrientation _currentOrientation;

		private CancellationToken _appCancellationToken;

		private readonly ReferenceCounter _disableSleepReferenceCounter = new ReferenceCounter();

		public int Width { get; private set; }

		public int Height { get; private set; }

		public static int ScreenWidth => Screen.width;

		public static int ScreenHeight => Screen.height;

		public static Rect ScreenSafeArea
		{
			get
			{
				if (s_isSafeAreaPinned)
				{
					return PinnedSafeArea;
				}
				return Screen.safeArea;
			}
		}

		private static Rect PinnedSafeArea
		{
			get
			{
				if (Screen.width == s_pinnedScreenWidth && Screen.height == s_pinnedScreenHeight)
				{
					float x = ((Rect)s_pinnedSafeArea).x;
					float y = ((Rect)s_pinnedSafeArea).y;
					float width = ((Rect)s_pinnedSafeArea).width;
					float height = ((Rect)s_pinnedSafeArea).height;
					return s_pinnedSafeArea;
				}
				int width2 = Screen.width;
				int num = s_pinnedScreenWidth;
				int height2 = Screen.height;
				int num2 = s_pinnedScreenHeight;
				float x2 = ((Rect)s_pinnedSafeArea).x;
				float y2 = ((Rect)s_pinnedSafeArea).y;
				float width3 = ((Rect)s_pinnedSafeArea).width;
				float height3 = ((Rect)s_pinnedSafeArea).height;
				return new Rect((float)width2 / (float)num * x2, (float)height2 / (float)num2 * y2, (float)width2 / (float)num * width3, (float)height2 / (float)num2 * height3);
			}
		}

		protected override void OnCreateSingleton()
		{
		}

		protected override void OnDestroySingleton()
		{
			Screen.sleepTimeout = -2;
		}

		protected override UniTask OnKillAsync(CancellationToken cancellationToken)
		{
			_resolutionChangedCallback = null;
			return UniTask.CompletedTask;
		}

		public void Boot()
		{
			CaptureNativeResolutionIfNeeded();
			Width = s_nativeWidth;
			Height = s_nativeHeight;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ClearNativeResolution()
		{
			s_hasWarnedNativeResolutionUnavailable = false;
			s_nativeWidth = 0;
			s_nativeHeight = 0;
		}

		private void LateUpdate()
		{
			UpdatePinnedSafeArea();
#if (UNITY_STANDALONE || UNITY_WEBGL) && !UNITY_EDITOR
			// 桌面窗口可以随时拖动大小，照手机改分辨率时那样通知界面重新排。
			if (Width > 0 && (_cachedScreenWidth != Screen.width || _cachedScreenHeight != Screen.height))
			{
				FollowWindow();
				InvokeResolutionChangedCallback();
			}
#endif
		}

		private void FollowWindow()
		{
			_currentOrientation = Screen.orientation;
			_cachedScreenWidth = Width = Screen.width;
			_cachedScreenHeight = Height = Screen.height;
		}

		private static void UpdatePinnedSafeArea()
		{
			if (!s_isSafeAreaPinned)
			{
				return;
			}
			if (Screen.orientation != s_pinnedOrientation)
			{
				if ((uint)(s_pinnedOrientation + -3) > 1u)
				{
					s_isSafeAreaPinned = false;
					return;
				}
				if ((uint)(Screen.orientation + -3) >= 2u)
				{
					s_isSafeAreaPinned = false;
					return;
				}
				s_pinnedSafeArea.x = (float)s_pinnedScreenWidth - ((Rect)s_pinnedSafeArea).x - ((Rect)s_pinnedSafeArea).width;
				s_pinnedOrientation = Screen.orientation;
			}
			if (s_pinSafeAreaReferenceCounter.Count <= 0 && IsApproximatelySameRect(Screen.safeArea, PinnedSafeArea))
			{
				s_isSafeAreaPinned = false;
			}
		}

		private static bool IsApproximatelySameRect(Rect a, Rect b)
		{
			if (Math.Abs(a.x - b.x) < 1f && Math.Abs(a.y - b.y) < 1f && Math.Abs(a.width - b.width) < 1f)
			{
				return Math.Abs(a.height - b.height) < 1f;
			}
			return false;
		}

		private void CaptureNativeResolutionIfNeeded()
		{
			int x = s_nativeWidth;
			int y = s_nativeHeight;
			Vector2Int vector2Int = RetainNativeResolution(rawWidth: UnityEngine.Display.main.systemWidth, rawHeight: UnityEngine.Display.main.systemHeight, isHorizontalScreen: _isHorizontalScreen, retained: new Vector2Int(x, y));
			s_nativeWidth = vector2Int.x;
			s_nativeHeight = vector2Int.y;
		}

		internal static Vector2Int RetainNativeResolution(Vector2Int retained, int rawWidth, int rawHeight, bool isHorizontalScreen)
		{
			if (retained.x >= 1 && retained.y > 0)
			{
				return retained;
			}
			if (rawWidth >= 1 && rawHeight > 0)
			{
				return new Vector2Int(isHorizontalScreen ? ((rawWidth <= rawHeight) ? rawHeight : rawWidth) : ((rawWidth >= rawHeight) ? rawHeight : rawWidth), isHorizontalScreen ? ((rawWidth >= rawHeight) ? rawHeight : rawWidth) : ((rawWidth <= rawHeight) ? rawHeight : rawWidth));
			}
			return Vector2Int.zero;
		}

		internal static Vector2Int CalculateTargetResolution(Vector2Int native, int refLength, float scale, bool isHorizontalScreen)
		{
			float epsilon = Mathf.Epsilon;
			float num = Math.Abs(1f - scale);
			float num2 = Math.Abs(scale);
			float num3 = 1f;
			float num4 = num2;
			uint num5 = (uint)BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)BitConverter.SingleToInt32Bits(num3);
			float num12;
			if (((num4 == num3) ? BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))) * 1E-06f > epsilon * 8f)
			{
				float num7 = Math.Abs(scale);
				float num8 = 1f;
				float num9 = num7;
				uint num10 = (uint)BitConverter.SingleToInt32Bits(num9);
				uint num11 = (uint)BitConverter.SingleToInt32Bits(num8);
				num12 = ((num9 == num8) ? BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9)))))) * 1E-06f;
			}
			else
			{
				num12 = epsilon * 8f;
			}
			if (num < num12)
			{
				float num13 = native.x;
				float num14 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
				float num15 = 1f;
				float num16 = num14;
				uint num17 = (uint)BitConverter.SingleToInt32Bits(num16);
				uint num18 = (uint)BitConverter.SingleToInt32Bits(num15);
				float num19 = num13 * ((num16 == num15) ? BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? (((num18 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num18)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? (((num17 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num17)) : ((!(num16 < num15)) ? num15 : num16))))));
				uint num20 = ((num19 == num19) ? ((!(num19 < 2.1474836E+09f)) ? 2147483647u : ((num19 > -2.1474836E+09f) ? ((uint)(int)num19) : 2147483648u)) : 0u);
				float num21 = native.x;
				float num22 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
				float num23 = 1f;
				float num24 = num22;
				uint num25 = (uint)BitConverter.SingleToInt32Bits(num24);
				uint num26 = (uint)BitConverter.SingleToInt32Bits(num23);
				float num27 = num21 * ((num24 == num23) ? BitConverter.Int32BitsToSingle((int)(num25 | num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? (((num26 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num26)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? (((num25 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num25)) : ((!(num24 < num23)) ? num23 : num24))))));
				int num28 = ((num27 == num27) ? ((!(num27 < 2.1474836E+09f)) ? int.MaxValue : ((num27 > -2.1474836E+09f) ? ((int)num27) : int.MinValue)) : 0) ^ int.MinValue;
				float num29 = native.x;
				float num30 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
				float num31 = 1f;
				float num32 = num30;
				uint num33 = (uint)BitConverter.SingleToInt32Bits(num32);
				uint num34 = (uint)BitConverter.SingleToInt32Bits(num31);
				int x = (int)num20 ^ (num28 & ((num29 * ((num32 == num31) ? BitConverter.Int32BitsToSingle((int)(num33 | num34)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? (((num34 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num34)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? (((num33 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num33)) : ((!(num32 < num31)) ? num31 : num32)))))) == float.PositiveInfinity) ? (-1) : 0));
				float num35 = native.y;
				float num36 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
				float num37 = 1f;
				float num38 = num36;
				uint num39 = (uint)BitConverter.SingleToInt32Bits(num38);
				uint num40 = (uint)BitConverter.SingleToInt32Bits(num37);
				float num41 = num35 * ((num38 == num37) ? BitConverter.Int32BitsToSingle((int)(num39 | num40)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040 && (num40 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? (((num40 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num40)) : (((num40 & 0x7FFFFFFF) > 2139095040) ? (((num39 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num39)) : ((!(num38 < num37)) ? num37 : num38))))));
				uint num42 = ((num41 == num41) ? ((!(num41 < 2.1474836E+09f)) ? 2147483647u : ((num41 > -2.1474836E+09f) ? ((uint)(int)num41) : 2147483648u)) : 0u);
				float num43 = native.y;
				float num44 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
				float num45 = 1f;
				float num46 = num44;
				uint num47 = (uint)BitConverter.SingleToInt32Bits(num46);
				uint num48 = (uint)BitConverter.SingleToInt32Bits(num45);
				float num49 = num43 * ((num46 == num45) ? BitConverter.Int32BitsToSingle((int)(num47 | num48)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040 && (num48 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? (((num48 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num48)) : (((num48 & 0x7FFFFFFF) > 2139095040) ? (((num47 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num47)) : ((!(num46 < num45)) ? num45 : num46))))));
				int num50 = ((num49 == num49) ? ((!(num49 < 2.1474836E+09f)) ? int.MaxValue : ((num49 > -2.1474836E+09f) ? ((int)num49) : int.MinValue)) : 0) ^ int.MinValue;
				float num51 = native.y;
				float num52 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
				float num53 = 1f;
				float num54 = num52;
				uint num55 = (uint)BitConverter.SingleToInt32Bits(num54);
				uint num56 = (uint)BitConverter.SingleToInt32Bits(num53);
				return new Vector2Int(x, (int)num42 ^ (num50 & ((num51 * ((num54 == num53) ? BitConverter.Int32BitsToSingle((int)(num55 | num56)) : (((num55 & 0x7FFFFFFF) > 2139095040 && (num55 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : (((num56 & 0x7FFFFFFF) > 2139095040 && (num56 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num55 & 0x7FFFFFFF) > 2139095040) ? (((num56 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num56)) : (((num56 & 0x7FFFFFFF) > 2139095040) ? (((num55 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num55)) : ((!(num54 < num53)) ? num53 : num54)))))) == float.PositiveInfinity) ? (-1) : 0)));
			}
			float num57 = native.x;
			float num58 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
			float num59 = 1f;
			float num60 = num58;
			uint num61 = (uint)BitConverter.SingleToInt32Bits(num60);
			uint num62 = (uint)BitConverter.SingleToInt32Bits(num59);
			float num63 = num57 * ((num60 == num59) ? BitConverter.Int32BitsToSingle((int)(num61 | num62)) : (((num61 & 0x7FFFFFFF) > 2139095040 && (num61 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040) ? (((num62 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num62)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? (((num61 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num61)) : ((!(num60 < num59)) ? num59 : num60))))));
			uint num64 = ((num63 == num63) ? ((!(num63 < 2.1474836E+09f)) ? 2147483647u : ((num63 > -2.1474836E+09f) ? ((uint)(int)num63) : 2147483648u)) : 0u);
			float num65 = native.x;
			float num66 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
			float num67 = 1f;
			float num68 = num66;
			uint num69 = (uint)BitConverter.SingleToInt32Bits(num68);
			uint num70 = (uint)BitConverter.SingleToInt32Bits(num67);
			float num71 = num65 * ((num68 == num67) ? BitConverter.Int32BitsToSingle((int)(num69 | num70)) : (((num69 & 0x7FFFFFFF) > 2139095040 && (num69 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : (((num70 & 0x7FFFFFFF) > 2139095040 && (num70 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : (((num69 & 0x7FFFFFFF) > 2139095040) ? (((num70 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num70)) : (((num70 & 0x7FFFFFFF) > 2139095040) ? (((num69 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num69)) : ((!(num68 < num67)) ? num67 : num68))))));
			int num72 = ((num71 == num71) ? ((!(num71 < 2.1474836E+09f)) ? int.MaxValue : ((num71 > -2.1474836E+09f) ? ((int)num71) : int.MinValue)) : 0) ^ int.MinValue;
			float num73 = native.x;
			float num74 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
			float num75 = 1f;
			float num76 = num74;
			uint num77 = (uint)BitConverter.SingleToInt32Bits(num76);
			uint num78 = (uint)BitConverter.SingleToInt32Bits(num75);
			float num79 = (float)((int)num64 ^ (num72 & ((num73 * ((num76 == num75) ? BitConverter.Int32BitsToSingle((int)(num77 | num78)) : (((num77 & 0x7FFFFFFF) > 2139095040 && (num77 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : (((num78 & 0x7FFFFFFF) > 2139095040 && (num78 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : (((num77 & 0x7FFFFFFF) > 2139095040) ? (((num78 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num78)) : (((num78 & 0x7FFFFFFF) > 2139095040) ? (((num77 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num77)) : ((!(num76 < num75)) ? num75 : num76)))))) == float.PositiveInfinity) ? (-1) : 0))) * scale;
			uint num80 = ((num79 == num79) ? ((!(num79 < 2.1474836E+09f)) ? 2147483647u : ((num79 > -2.1474836E+09f) ? ((uint)(int)num79) : 2147483648u)) : 0u);
			float num81 = native.x;
			float num82 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
			float num83 = 1f;
			float num84 = num82;
			uint num85 = (uint)BitConverter.SingleToInt32Bits(num84);
			uint num86 = (uint)BitConverter.SingleToInt32Bits(num83);
			float num87 = num81 * ((num84 == num83) ? BitConverter.Int32BitsToSingle((int)(num85 | num86)) : (((num85 & 0x7FFFFFFF) > 2139095040 && (num85 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num85 | 0x400000)) : (((num86 & 0x7FFFFFFF) > 2139095040 && (num86 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num86 | 0x400000)) : (((num85 & 0x7FFFFFFF) > 2139095040) ? (((num86 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num85 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num86)) : (((num86 & 0x7FFFFFFF) > 2139095040) ? (((num85 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num86 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num85)) : ((!(num84 < num83)) ? num83 : num84))))));
			uint num88 = ((num87 == num87) ? ((!(num87 < 2.1474836E+09f)) ? 2147483647u : ((num87 > -2.1474836E+09f) ? ((uint)(int)num87) : 2147483648u)) : 0u);
			float num89 = native.x;
			float num90 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
			float num91 = 1f;
			float num92 = num90;
			uint num93 = (uint)BitConverter.SingleToInt32Bits(num92);
			uint num94 = (uint)BitConverter.SingleToInt32Bits(num91);
			float num95 = num89 * ((num92 == num91) ? BitConverter.Int32BitsToSingle((int)(num93 | num94)) : (((num93 & 0x7FFFFFFF) > 2139095040 && (num93 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num93 | 0x400000)) : (((num94 & 0x7FFFFFFF) > 2139095040 && (num94 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num94 | 0x400000)) : (((num93 & 0x7FFFFFFF) > 2139095040) ? (((num94 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num93 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num94)) : (((num94 & 0x7FFFFFFF) > 2139095040) ? (((num93 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num94 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num93)) : ((!(num92 < num91)) ? num91 : num92))))));
			int num96 = ((num95 == num95) ? ((!(num95 < 2.1474836E+09f)) ? int.MaxValue : ((num95 > -2.1474836E+09f) ? ((int)num95) : int.MinValue)) : 0) ^ int.MinValue;
			float num97 = native.x;
			float num98 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
			float num99 = 1f;
			float num100 = num98;
			uint num101 = (uint)BitConverter.SingleToInt32Bits(num100);
			uint num102 = (uint)BitConverter.SingleToInt32Bits(num99);
			float num103 = (float)((int)num88 ^ (num96 & ((num97 * ((num100 == num99) ? BitConverter.Int32BitsToSingle((int)(num101 | num102)) : (((num101 & 0x7FFFFFFF) > 2139095040 && (num101 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num101 | 0x400000)) : (((num102 & 0x7FFFFFFF) > 2139095040 && (num102 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num102 | 0x400000)) : (((num101 & 0x7FFFFFFF) > 2139095040) ? (((num102 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num101 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num102)) : (((num102 & 0x7FFFFFFF) > 2139095040) ? (((num101 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num102 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num101)) : ((!(num100 < num99)) ? num99 : num100)))))) == float.PositiveInfinity) ? (-1) : 0))) * scale;
			int num104 = ((num103 == num103) ? ((!(num103 < 2.1474836E+09f)) ? int.MaxValue : ((num103 > -2.1474836E+09f) ? ((int)num103) : int.MinValue)) : 0) ^ int.MinValue;
			float num105 = native.x;
			float num106 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
			float num107 = 1f;
			float num108 = num106;
			uint num109 = (uint)BitConverter.SingleToInt32Bits(num108);
			uint num110 = (uint)BitConverter.SingleToInt32Bits(num107);
			float num111 = num105 * ((num108 == num107) ? BitConverter.Int32BitsToSingle((int)(num109 | num110)) : (((num109 & 0x7FFFFFFF) > 2139095040 && (num109 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num109 | 0x400000)) : (((num110 & 0x7FFFFFFF) > 2139095040 && (num110 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num110 | 0x400000)) : (((num109 & 0x7FFFFFFF) > 2139095040) ? (((num110 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num109 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num110)) : (((num110 & 0x7FFFFFFF) > 2139095040) ? (((num109 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num110 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num109)) : ((!(num108 < num107)) ? num107 : num108))))));
			uint num112 = ((num111 == num111) ? ((!(num111 < 2.1474836E+09f)) ? 2147483647u : ((num111 > -2.1474836E+09f) ? ((uint)(int)num111) : 2147483648u)) : 0u);
			float num113 = native.x;
			float num114 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
			float num115 = 1f;
			float num116 = num114;
			uint num117 = (uint)BitConverter.SingleToInt32Bits(num116);
			uint num118 = (uint)BitConverter.SingleToInt32Bits(num115);
			float num119 = num113 * ((num116 == num115) ? BitConverter.Int32BitsToSingle((int)(num117 | num118)) : (((num117 & 0x7FFFFFFF) > 2139095040 && (num117 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num117 | 0x400000)) : (((num118 & 0x7FFFFFFF) > 2139095040 && (num118 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num118 | 0x400000)) : (((num117 & 0x7FFFFFFF) > 2139095040) ? (((num118 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num117 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num118)) : (((num118 & 0x7FFFFFFF) > 2139095040) ? (((num117 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num118 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num117)) : ((!(num116 < num115)) ? num115 : num116))))));
			int num120 = ((num119 == num119) ? ((!(num119 < 2.1474836E+09f)) ? int.MaxValue : ((num119 > -2.1474836E+09f) ? ((int)num119) : int.MinValue)) : 0) ^ int.MinValue;
			float num121 = native.x;
			float num122 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
			float num123 = 1f;
			float num124 = num122;
			uint num125 = (uint)BitConverter.SingleToInt32Bits(num124);
			uint num126 = (uint)BitConverter.SingleToInt32Bits(num123);
			int x2 = (int)num80 ^ (num104 & (((float)((int)num112 ^ (num120 & ((num121 * ((num124 == num123) ? BitConverter.Int32BitsToSingle((int)(num125 | num126)) : (((num125 & 0x7FFFFFFF) > 2139095040 && (num125 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : (((num126 & 0x7FFFFFFF) > 2139095040 && (num126 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : (((num125 & 0x7FFFFFFF) > 2139095040) ? (((num126 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num126)) : (((num126 & 0x7FFFFFFF) > 2139095040) ? (((num125 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num125)) : ((!(num124 < num123)) ? num123 : num124)))))) == float.PositiveInfinity) ? (-1) : 0))) * scale == float.PositiveInfinity) ? (-1) : 0));
			float num127 = native.y;
			float num128 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
			float num129 = 1f;
			float num130 = num128;
			uint num131 = (uint)BitConverter.SingleToInt32Bits(num130);
			uint num132 = (uint)BitConverter.SingleToInt32Bits(num129);
			float num133 = num127 * ((num130 == num129) ? BitConverter.Int32BitsToSingle((int)(num131 | num132)) : (((num131 & 0x7FFFFFFF) > 2139095040 && (num131 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num131 | 0x400000)) : (((num132 & 0x7FFFFFFF) > 2139095040 && (num132 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num132 | 0x400000)) : (((num131 & 0x7FFFFFFF) > 2139095040) ? (((num132 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num131 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num132)) : (((num132 & 0x7FFFFFFF) > 2139095040) ? (((num131 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num132 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num131)) : ((!(num130 < num129)) ? num129 : num130))))));
			uint num134 = ((num133 == num133) ? ((!(num133 < 2.1474836E+09f)) ? 2147483647u : ((num133 > -2.1474836E+09f) ? ((uint)(int)num133) : 2147483648u)) : 0u);
			float num135 = native.y;
			float num136 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
			float num137 = 1f;
			float num138 = num136;
			uint num139 = (uint)BitConverter.SingleToInt32Bits(num138);
			uint num140 = (uint)BitConverter.SingleToInt32Bits(num137);
			float num141 = num135 * ((num138 == num137) ? BitConverter.Int32BitsToSingle((int)(num139 | num140)) : (((num139 & 0x7FFFFFFF) > 2139095040 && (num139 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num139 | 0x400000)) : (((num140 & 0x7FFFFFFF) > 2139095040 && (num140 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num140 | 0x400000)) : (((num139 & 0x7FFFFFFF) > 2139095040) ? (((num140 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num139 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num140)) : (((num140 & 0x7FFFFFFF) > 2139095040) ? (((num139 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num140 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num139)) : ((!(num138 < num137)) ? num137 : num138))))));
			int num142 = ((num141 == num141) ? ((!(num141 < 2.1474836E+09f)) ? int.MaxValue : ((num141 > -2.1474836E+09f) ? ((int)num141) : int.MinValue)) : 0) ^ int.MinValue;
			float num143 = native.y;
			float num144 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
			float num145 = 1f;
			float num146 = num144;
			uint num147 = (uint)BitConverter.SingleToInt32Bits(num146);
			uint num148 = (uint)BitConverter.SingleToInt32Bits(num145);
			float num149 = (float)((int)num134 ^ (num142 & ((num143 * ((num146 == num145) ? BitConverter.Int32BitsToSingle((int)(num147 | num148)) : (((num147 & 0x7FFFFFFF) > 2139095040 && (num147 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num147 | 0x400000)) : (((num148 & 0x7FFFFFFF) > 2139095040 && (num148 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num148 | 0x400000)) : (((num147 & 0x7FFFFFFF) > 2139095040) ? (((num148 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num147 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num148)) : (((num148 & 0x7FFFFFFF) > 2139095040) ? (((num147 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num148 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num147)) : ((!(num146 < num145)) ? num145 : num146)))))) == float.PositiveInfinity) ? (-1) : 0))) * scale;
			uint num150 = ((num149 == num149) ? ((!(num149 < 2.1474836E+09f)) ? 2147483647u : ((num149 > -2.1474836E+09f) ? ((uint)(int)num149) : 2147483648u)) : 0u);
			float num151 = native.y;
			float num152 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
			float num153 = 1f;
			float num154 = num152;
			uint num155 = (uint)BitConverter.SingleToInt32Bits(num154);
			uint num156 = (uint)BitConverter.SingleToInt32Bits(num153);
			float num157 = num151 * ((num154 == num153) ? BitConverter.Int32BitsToSingle((int)(num155 | num156)) : (((num155 & 0x7FFFFFFF) > 2139095040 && (num155 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num155 | 0x400000)) : (((num156 & 0x7FFFFFFF) > 2139095040 && (num156 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num156 | 0x400000)) : (((num155 & 0x7FFFFFFF) > 2139095040) ? (((num156 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num155 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num156)) : (((num156 & 0x7FFFFFFF) > 2139095040) ? (((num155 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num156 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num155)) : ((!(num154 < num153)) ? num153 : num154))))));
			uint num158 = ((num157 == num157) ? ((!(num157 < 2.1474836E+09f)) ? 2147483647u : ((num157 > -2.1474836E+09f) ? ((uint)(int)num157) : 2147483648u)) : 0u);
			float num159 = native.y;
			float num160 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
			float num161 = 1f;
			float num162 = num160;
			uint num163 = (uint)BitConverter.SingleToInt32Bits(num162);
			uint num164 = (uint)BitConverter.SingleToInt32Bits(num161);
			float num165 = num159 * ((num162 == num161) ? BitConverter.Int32BitsToSingle((int)(num163 | num164)) : (((num163 & 0x7FFFFFFF) > 2139095040 && (num163 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num163 | 0x400000)) : (((num164 & 0x7FFFFFFF) > 2139095040 && (num164 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num164 | 0x400000)) : (((num163 & 0x7FFFFFFF) > 2139095040) ? (((num164 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num163 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num164)) : (((num164 & 0x7FFFFFFF) > 2139095040) ? (((num163 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num164 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num163)) : ((!(num162 < num161)) ? num161 : num162))))));
			int num166 = ((num165 == num165) ? ((!(num165 < 2.1474836E+09f)) ? int.MaxValue : ((num165 > -2.1474836E+09f) ? ((int)num165) : int.MinValue)) : 0) ^ int.MinValue;
			float num167 = native.y;
			float num168 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
			float num169 = 1f;
			float num170 = num168;
			uint num171 = (uint)BitConverter.SingleToInt32Bits(num170);
			uint num172 = (uint)BitConverter.SingleToInt32Bits(num169);
			float num173 = (float)((int)num158 ^ (num166 & ((num167 * ((num170 == num169) ? BitConverter.Int32BitsToSingle((int)(num171 | num172)) : (((num171 & 0x7FFFFFFF) > 2139095040 && (num171 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num171 | 0x400000)) : (((num172 & 0x7FFFFFFF) > 2139095040 && (num172 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num172 | 0x400000)) : (((num171 & 0x7FFFFFFF) > 2139095040) ? (((num172 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num171 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num172)) : (((num172 & 0x7FFFFFFF) > 2139095040) ? (((num171 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num172 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num171)) : ((!(num170 < num169)) ? num169 : num170)))))) == float.PositiveInfinity) ? (-1) : 0))) * scale;
			int num174 = ((num173 == num173) ? ((!(num173 < 2.1474836E+09f)) ? int.MaxValue : ((num173 > -2.1474836E+09f) ? ((int)num173) : int.MinValue)) : 0) ^ int.MinValue;
			float num175 = native.y;
			float num176 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
			float num177 = 1f;
			float num178 = num176;
			uint num179 = (uint)BitConverter.SingleToInt32Bits(num178);
			uint num180 = (uint)BitConverter.SingleToInt32Bits(num177);
			float num181 = num175 * ((num178 == num177) ? BitConverter.Int32BitsToSingle((int)(num179 | num180)) : (((num179 & 0x7FFFFFFF) > 2139095040 && (num179 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num179 | 0x400000)) : (((num180 & 0x7FFFFFFF) > 2139095040 && (num180 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num180 | 0x400000)) : (((num179 & 0x7FFFFFFF) > 2139095040) ? (((num180 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num179 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num180)) : (((num180 & 0x7FFFFFFF) > 2139095040) ? (((num179 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num180 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num179)) : ((!(num178 < num177)) ? num177 : num178))))));
			uint num182 = ((num181 == num181) ? ((!(num181 < 2.1474836E+09f)) ? 2147483647u : ((num181 > -2.1474836E+09f) ? ((uint)(int)num181) : 2147483648u)) : 0u);
			float num183 = native.y;
			float num184 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
			float num185 = 1f;
			float num186 = num184;
			uint num187 = (uint)BitConverter.SingleToInt32Bits(num186);
			uint num188 = (uint)BitConverter.SingleToInt32Bits(num185);
			float num189 = num183 * ((num186 == num185) ? BitConverter.Int32BitsToSingle((int)(num187 | num188)) : (((num187 & 0x7FFFFFFF) > 2139095040 && (num187 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num187 | 0x400000)) : (((num188 & 0x7FFFFFFF) > 2139095040 && (num188 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num188 | 0x400000)) : (((num187 & 0x7FFFFFFF) > 2139095040) ? (((num188 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num187 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num188)) : (((num188 & 0x7FFFFFFF) > 2139095040) ? (((num187 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num188 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num187)) : ((!(num186 < num185)) ? num185 : num186))))));
			int num190 = ((num189 == num189) ? ((!(num189 < 2.1474836E+09f)) ? int.MaxValue : ((num189 > -2.1474836E+09f) ? ((int)num189) : int.MinValue)) : 0) ^ int.MinValue;
			float num191 = native.y;
			float num192 = (float)refLength / (float)((!isHorizontalScreen) ? native.y : native.x);
			float num193 = 1f;
			float num194 = num192;
			uint num195 = (uint)BitConverter.SingleToInt32Bits(num194);
			uint num196 = (uint)BitConverter.SingleToInt32Bits(num193);
			return new Vector2Int(x2, (int)num150 ^ (num174 & (((float)((int)num182 ^ (num190 & ((num191 * ((num194 == num193) ? BitConverter.Int32BitsToSingle((int)(num195 | num196)) : (((num195 & 0x7FFFFFFF) > 2139095040 && (num195 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num195 | 0x400000)) : (((num196 & 0x7FFFFFFF) > 2139095040 && (num196 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num196 | 0x400000)) : (((num195 & 0x7FFFFFFF) > 2139095040) ? (((num196 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num195 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num196)) : (((num196 & 0x7FFFFFFF) > 2139095040) ? (((num195 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num196 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num195)) : ((!(num194 < num193)) ? num193 : num194)))))) == float.PositiveInfinity) ? (-1) : 0))) * scale == float.PositiveInfinity) ? (-1) : 0)));
		}

		public void Setup(CancellationToken token)
		{
			_appCancellationToken = token;
		}

		public void ApplyResolutionScaling(int baseLength, float scale = 1f)
		{
#if (UNITY_STANDALONE || UNITY_WEBGL) && !UNITY_EDITOR
			// 原版按手机屏幕强制全屏并改分辨率；桌面上窗口大小归用户管，网页里归外面的页面管。
			FollowWindow();
			InvokeResolutionChangedCallback();
#else
			SetResolution(baseLength, scale).Forget();
#endif
		}

		private async UniTask SetResolution(int baseLength, float scale = 1f)
		{
			CaptureNativeResolutionIfNeeded();
			if (s_nativeWidth >= 1 && s_nativeHeight > 0)
			{
				_currentOrientation = Screen.orientation;
				int x = s_nativeWidth;
				Vector2Int vector2Int = CalculateTargetResolution(new Vector2Int(x, s_nativeHeight), baseLength, scale, _isHorizontalScreen);
				Width = vector2Int.x;
				Height = vector2Int.y;
				_cachedScreenWidth = Screen.width;
				int height = Screen.height;
				int width = Width;
				int height2 = Height;
				_cachedScreenHeight = height;
				Screen.SetResolution(width, height2, fullscreen: true);
				int i = 0;
				int num = 0;
				while (num < 30)
				{
					await UniTask.NextFrame(_appCancellationToken);
					if (Screen.width == Width && Screen.height == Height)
					{
						break;
					}
					int num2 = i;
					i = num2 + 1;
					num = num2 + 1;
				}
				await UniTask.NextFrame(_appCancellationToken);
				InvokeResolutionChangedCallback();
			}
			else if (!s_hasWarnedNativeResolutionUnavailable)
			{
				s_hasWarnedNativeResolutionUnavailable = true;
				Debug.LogWarning("ScreenManager: ネイティブ解像度が取得できないため解像度変更を見送る");
			}
		}

		private void InvokeResolutionChangedCallback()
		{
			DelegateSubscriptionUtility.Broadcast(invoke: (Action callback) =>
			{
				callback();
			}, broadcaster: ref _resolutionChangedCallback, label: "Resolution changed");
		}

		public void RegisterResolutionChangedCallback(Action func)
		{
			Delegate obj = Delegate.Combine(_resolutionChangedCallback, func);
			if (obj is not null)
			{
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
				_resolutionChangedCallback = obj as Action;
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_resolutionChangedCallback = null;
			}
		}

		public void UnregisterResolutionChangedCallback(Action func)
		{
			Delegate obj = Delegate.Remove(_resolutionChangedCallback, func);
			if (obj is not null)
			{
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
				_resolutionChangedCallback = obj as Action;
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_resolutionChangedCallback = null;
			}
		}

		public bool IsResolutionChanged()
		{
			if (_cachedScreenWidth == Screen.width)
			{
				if (_cachedScreenHeight != Screen.height)
				{
					return true;
				}
				return Screen.orientation != _currentOrientation;
			}
			return true;
		}

		private void SwitchSleepTimeoutToNever()
		{
			ReferenceCounter disableSleepReferenceCounter = _disableSleepReferenceCounter;
			if (disableSleepReferenceCounter.Count <= 0)
			{
				Screen.sleepTimeout = -1;
				disableSleepReferenceCounter = _disableSleepReferenceCounter;
			}
			Interlocked.Increment(ref disableSleepReferenceCounter._count);
		}

		private void SwitchSleepTimeoutToSystemSetting()
		{
			if (Interlocked.Decrement(ref _disableSleepReferenceCounter._count) == 0)
			{
				Screen.sleepTimeout = -2;
			}
		}

		public IDisposable DisableSleepTimeout()
		{
			SwitchSleepTimeoutToNever();
			return new DisposableAction(() =>
			{
				SwitchSleepTimeoutToSystemSetting();
			});
		}
	}
}

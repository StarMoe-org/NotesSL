using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic;
using FTLiveSimulator;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem.Utilities;
using ZLinq;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace App.Live
{
	public class ScreenTouchInputProvider : ILiveInputProvider
	{
		/// <summary>ReNotes：正在用的触摸输入，和它的 24 条判定线在屏幕上的位置（键盘操作按它落点）。</summary>
		public static ScreenTouchInputProvider Active { get; private set; }

		public IReadOnlyList<Vector2> JudgementScreenPositions => _judgementScreenPositions;

		/// <summary>ReNotes：现在演奏到歌曲的哪一毫秒（判定用的时间）。</summary>
		public int MusicTimeMs => _input.CurrentMusicTimeMs;

		private readonly int _laneCount;

		private readonly float _flickThresholdPx;

		private readonly IReadOnlyList<Vector2> _judgementScreenPositions;

		private readonly LiveSimulateInput _input;

		private readonly IReadOnlyJudgementAreaOffsetSettings _judgementAreaOffsetSettings;

		private readonly Vector2 _judgementMaxOffset = new Vector2
		{
			x = 0.5f,
			y = 0.5f
		};

		private readonly Vector2[] _touchPrevPositions;

		private readonly bool[] _isUiBlockedByFinger;

		private readonly int[] _judgedTouchIds;

		private readonly DefaultLiveSimulateAutoInput _autoInput;

		private readonly double _inputOffsetMs;

		private readonly ILiveLaneInputBlocker _laneInputBlocker;

		public ScreenTouchInputProvider(int laneCount, float flickDistance, IReadOnlyList<Vector3> judgementPositions, IReadOnlyJudgementAreaOffsetSettings judgementAreaOffsetSettings, IReadOnlyLiveAutoSettings liveAutoSettings, ILiveLaneInputBlocker laneInputBlocker, bool isEasyFlick = false, double inputOffsetMs = 0.0)
		{
			Active = this;
			_laneInputBlocker = laneInputBlocker;
			_laneCount = laneCount;
			_autoInput = new DefaultLiveSimulateAutoInput(liveAutoSettings.IsAutoPlay, liveAutoSettings.AutoPlayJudgement, liveAutoSettings.IsAutoOverrideJudgementDiffTimeMs, liveAutoSettings.AutoOverrideJudgementDiffTimeMs);
			DefaultLiveSimulateAutoInput autoInput = _autoInput;
			autoInput.IsEasyFlick = isEasyFlick;
			_input = new LiveSimulateInput(laneCount, autoInput);
			_flickThresholdPx = GetFlickThresholdPx(flickDistance);
			_judgementScreenPositions = (from p in judgementPositions.AsValueEnumerable()
				select ConvertJudgementPosToScreen(p, 100)).ToArray();
			_judgementAreaOffsetSettings = judgementAreaOffsetSettings;
			float num = _judgementAreaOffsetSettings.JudgementAreaOffsetDictionary.Values.AsValueEnumerable().Max((Vector2 offset) => offset.x);
			float num2 = _judgementAreaOffsetSettings.JudgementAreaOffsetDictionary.Values.AsValueEnumerable().Max((Vector2 offset) => offset.y);
			_judgementMaxOffset = new Vector2
			{
				x = num * 100f,
				y = num2 * 100f
			};
			_touchPrevPositions = new Vector2[5];
			_isUiBlockedByFinger = new bool[5];
			_judgedTouchIds = new int[5];
			int[] judgedTouchIds = _judgedTouchIds;
			int num3 = judgedTouchIds.Length;
			long num4 = 0L;
			int num5 = 0;
			while (true)
			{
				if ((ulong)(uint)num3 << 2 == (ulong)num4)
				{
					throw new IndexOutOfRangeException();
				}
				judgedTouchIds[num5] = -1;
				if (num4 + 4L == 20L)
				{
					break;
				}
				num4 += 4L;
				num5++;
			}
			_inputOffsetMs = inputOffsetMs;
		}

		internal static bool ShouldJudgeUiBlock(bool isTouchBegan, int judgedTouchId, int touchId)
		{
			return judgedTouchId != touchId || isTouchBegan;
		}

		private static Vector2 ConvertJudgementPosToScreen(Vector3 judgementPos, int pixelPerUnit)
		{
			Vector2 vector = ScreenFovConverter.ConvertScreenPosition(newWidth: Screen.width, newHeight: Screen.height, originalPos: new Vector2
			{
				x = judgementPos.x * (float)pixelPerUnit,
				y = judgementPos.y * (float)pixelPerUnit
			}, origFov: 54f, origWidth: 1920, origHeight: 1080, newFov: 54f);
			int width = Screen.width;
			int height = Screen.height;
			return new Vector2
			{
				x = vector.x + (float)width * 0.5f,
				y = vector.y + (float)height * 0.5f
			};
		}

		ILiveSimulateInput ILiveInputProvider.Update(int currentTimeMs, float deltaTime)
		{
			ReadOnlyArray<Touch>.Enumerator enumerator = default;
			_input.Clear();
			_input.CurrentMusicTimeMs = currentTimeMs;
			double realtimeSinceStartupAsDouble = Time.realtimeSinceStartupAsDouble;
			double num = Math.Floor(realtimeSinceStartupAsDouble * 1000.0);
			int currentFrameRealtimeSinceStartupMs;
			if (num == double.PositiveInfinity)
			{
				currentFrameRealtimeSinceStartupMs = int.MinValue;
			}
			else
			{
				double num2 = num;
				currentFrameRealtimeSinceStartupMs = ((num2 == num2) ? ((!(num2 < 2147483648.0)) ? int.MaxValue : ((num2 > -2147483648.0) ? ((int)num2) : int.MinValue)) : 0);
			}
			_input.CurrentFrameRealtimeSinceStartupMs = currentFrameRealtimeSinceStartupMs;
			enumerator = Touch.activeTouches.GetEnumerator();
			int num3 = 0;
			long num4 = 0L;
			try
			{
				while (enumerator.MoveNext())
				{
					UnityEngine.InputSystem.EnhancedTouch.Touch current = enumerator.Current;
					int index = current.finger.index;
					if (index > 4)
					{
						continue;
					}
					if (num3 >= _input.InputStateArray.Length)
					{
						break;
					}
					Vector2 screenPosition = current.screenPosition;
					if (ShouldJudgeUiBlock(current.phase == TouchPhase.Began, _judgedTouchIds[index], current.touchId))
					{
						_judgedTouchIds[index] = current.touchId;
						ILiveLaneInputBlocker laneInputBlocker = _laneInputBlocker;
						_isUiBlockedByFinger[index] = laneInputBlocker.IsBlocked(screenPosition);
					}
					if (_isUiBlockedByFinger[index])
					{
						Vector2[] touchPrevPositions = _touchPrevPositions;
						int num5 = touchPrevPositions.Length;
						touchPrevPositions[index] = screenPosition;
						continue;
					}
					float lane = GetJudgmentLane(laneCount: _laneCount, judgementPositions: _judgementScreenPositions, touchPosition: new Vector3
					{
						x = screenPosition.x,
						y = screenPosition.y
					});
					LiveSimulateInputUnit liveSimulateInputUnit = _input.InputStateArray[(nint)num4];
					liveSimulateInputUnit.ScreenPosition = screenPosition;
					liveSimulateInputUnit.Lane = lane;
					liveSimulateInputUnit.InputState = ConvertInputState(current.phase);
					double time = current.time;
					double inputOffsetMs = _inputOffsetMs;
					double num6 = Math.Floor(time * 1000.0) + inputOffsetMs;
					int inputTimeMs;
					if (num6 == double.PositiveInfinity)
					{
						inputTimeMs = int.MinValue;
					}
					else
					{
						double num7 = num6;
						inputTimeMs = ((num7 == num7) ? ((!(num7 < 2147483648.0)) ? int.MaxValue : ((num7 > -2147483648.0) ? ((int)num7) : int.MinValue)) : 0);
					}
					liveSimulateInputUnit.InputTimeMs = inputTimeMs;
					liveSimulateInputUnit.FingerIndex = index;
					if (current.phase == TouchPhase.Stationary)
					{
						double num8 = Math.Floor(realtimeSinceStartupAsDouble * 1000.0);
						int num9;
						if (num8 == double.PositiveInfinity)
						{
							num9 = int.MinValue;
						}
						else
						{
							double num10 = num8;
							num9 = ((num10 == num10) ? ((!(num10 < 2147483648.0)) ? int.MaxValue : ((num10 > -2147483648.0) ? ((int)num10) : int.MinValue)) : 0);
						}
						int num11 = num9;
						double inputOffsetMs2 = _inputOffsetMs;
						int num12;
						if (inputOffsetMs2 == double.PositiveInfinity)
						{
							num12 = int.MinValue;
						}
						else
						{
							double num13 = inputOffsetMs2;
							num12 = ((num13 == num13) ? ((!(num13 < 2147483648.0)) ? int.MaxValue : ((num13 > -2147483648.0) ? ((int)num13) : int.MinValue)) : 0);
						}
						liveSimulateInputUnit.InputTimeMs = num12 + num11;
					}
					if ((uint)current.phase >> 1 << 1 == 2)
					{
						(bool, Vector2) tuple = GetFlickState(current, deltaTime, _flickThresholdPx);
						if (tuple.Item1)
						{
							LiveSimulateFlickInputUnit[] currentFrameFlickStateArray = _input.CurrentFrameFlickStateArray;
							Vector2[] touchPrevPositions2 = _touchPrevPositions;
							LiveSimulateFlickInputUnit liveSimulateFlickInputUnit = currentFrameFlickStateArray[(nint)num4];
							int index2 = current.finger.index;
							int laneCount = _laneCount;
							IReadOnlyList<Vector2> judgementScreenPositions = _judgementScreenPositions;
							float x = touchPrevPositions2[index2].x;
							float y = touchPrevPositions2[index2].y;
							liveSimulateFlickInputUnit.BeginLane = GetJudgmentLane(new Vector3
							{
								x = x,
								y = y
							}, laneCount, judgementScreenPositions);
							liveSimulateFlickInputUnit.FingerIndex = index;
							liveSimulateFlickInputUnit.MoveVector = tuple.Item2;
							liveSimulateFlickInputUnit.IsFlickedCurrentFrame = true;
						}
					}
					Vector2[] touchPrevPositions3 = _touchPrevPositions;
					int index3 = current.finger.index;
					Vector2 screenPosition2 = current.screenPosition;
					int num14 = touchPrevPositions3.Length;
					touchPrevPositions3[index3] = screenPosition2;
					num4 = (uint)(num3 + 1);
					num3++;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			return _input;
		}

		private InputState ConvertInputState(UnityEngine.InputSystem.TouchPhase touchPhase)
		{
			if ((uint)(touchPhase + -1) <= 4u)
			{
				return (touchPhase + -1 == TouchPhase.None) ? InputState.PressEnter : ((touchPhase + -1 == TouchPhase.Began) ? InputState.Press : ((touchPhase + -1 == TouchPhase.Moved) ? InputState.PressExit : ((touchPhase + -1 != TouchPhase.Ended) ? InputState.Press : InputState.PressExit)));
			}
			return InputState.None;
		}

		private float GetJudgmentLane(Vector3 touchPosition, int laneCount, IReadOnlyList<Vector2> judgementPositions)
		{
			float x = _judgementMaxOffset.x;
			float y = _judgementMaxOffset.y;
			Vector2 vector = judgementPositions[0];
			if (y < Math.Abs(touchPosition.y - vector.y))
			{
				return -1f;
			}
			if (x < judgementPositions[0].x - touchPosition.x)
			{
				return -1f;
			}
			Vector2 vector2 = judgementPositions[laneCount + -1];
			if (x < touchPosition.x - vector2.x)
			{
				return -1f;
			}
			if (laneCount >= 1)
			{
				int num = 0;
				while (true)
				{
					Vector2 vector3 = judgementPositions[num];
					if (touchPosition.x - vector3.x <= 0f)
					{
						break;
					}
					if (num + 1 != laneCount)
					{
						num++;
						continue;
					}
					return laneCount + -1;
				}
				if (num != 0)
				{
					Vector2 vector4 = judgementPositions[num + -1];
					Vector2 vector5 = judgementPositions[num];
					Vector2 vector6 = judgementPositions[num + -1];
					return (touchPosition.x - vector4.x) / (vector5.x - vector6.x) + (float)(num + -1);
				}
				return 0f;
			}
			return laneCount + -1;
		}

		private (bool isFlick, Vector2 moveVector) GetFlickState(UnityEngine.InputSystem.EnhancedTouch.Touch touch, float deltaTime, float thresholdPx)
		{
			UnityEngine.InputSystem.EnhancedTouch.Touch touch2 = touch;
			Vector2 screenPosition = touch2.screenPosition;
			Vector2[] touchPrevPositions = _touchPrevPositions;
			int index = touch2.finger.index;
			float x = touchPrevPositions[index].x;
			float y = touchPrevPositions[index].y;
			float y2;
			float x2;
			bool item;
			if ((screenPosition.x - x) / ((!(deltaTime / (1f / 60f) > 0f)) ? 1f : (deltaTime / (1f / 60f))) * ((screenPosition.x - x) / ((!(deltaTime / (1f / 60f) > 0f)) ? 1f : (deltaTime / (1f / 60f)))) + (screenPosition.y - y) / ((!(deltaTime / (1f / 60f) > 0f)) ? 1f : (deltaTime / (1f / 60f))) * ((screenPosition.y - y) / ((!(deltaTime / (1f / 60f) > 0f)) ? 1f : (deltaTime / (1f / 60f)))) > thresholdPx * thresholdPx)
			{
				float num = screenPosition.x - x;
				y2 = screenPosition.y - y;
				x2 = num;
				item = true;
			}
			else
			{
				item = false;
				x2 = 0f;
				y2 = 0f;
			}
			(bool, Vector2) result = default;
			result = (item, new Vector2
			{
				x = x2,
				y = y2
			});
			return result;
		}

		private static float GetFlickThresholdPx(float distance)
		{
			int width = Screen.width;
			int height = Screen.height;
			int systemWidth = UnityEngine.Display.main.systemWidth;
			int systemHeight = UnityEngine.Display.main.systemHeight;
			float dpi = Screen.dpi;
			return ((((systemWidth <= systemHeight) ? systemHeight : systemWidth) >= 1) ? ((float)((width <= height) ? height : width) / (float)((systemWidth <= systemHeight) ? systemHeight : systemWidth)) : 1f) * (dpi / 2.54f * distance);
		}
	}
}

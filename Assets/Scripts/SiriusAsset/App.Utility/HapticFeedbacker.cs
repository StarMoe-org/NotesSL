using System;
using System.Collections.Concurrent;
using System.Threading;
using UnityEngine;

namespace App.Utility
{
	public static class HapticFeedbacker
	{
		public enum AndroidFeedbackType
		{
			None,
			LongPress,
			KeyboardTap,
			VirtualKey,
			ClockTick,
			ContextClick,
			KeyboardPress,
			KeyboardRelease,
			VirtualKeyRelease,
			TextHandleMove,
			EffectClick,
			EffectDoubleClick,
			EffectTick,
			EffectHeavyClick,
			Confirm,
			Reject
		}

		public enum IosFeedbackType
		{
			None,
			LightImpact,
			MediumImpact,
			HeavyImpact,
			Selection,
			SuccessNotification,
			WarningNotification,
			ErrorNotification,
			SoftImpact,
			RigidImpact
		}

		private struct HapticRequest
		{
			public enum Kind
			{
				Generate,
				GenerateAdvanced,
				CustomOneShot,
				Primitive,
				Release
			}

			public Kind Command;

			public int Arg0;

			public int Arg1;

			public float Scale;
		}

		private static readonly float CONTINUOUS_INTERVAL = 0.033f;

		private static float _generatedLastTime;

		private static readonly AndroidJavaClass HAPTIC_FEEDBACKER = Application.platform == RuntimePlatform.Android ? new AndroidJavaClass("jp.fromtyo.HapticFeedbacker") : null;

		private static readonly ConcurrentQueue<HapticRequest> REQUEST_QUEUE = new ConcurrentQueue<HapticRequest>();

		private static readonly AutoResetEvent REQUEST_SIGNAL = new AutoResetEvent(initialState: false);

		private static int _pendingRequestCount;

		private static readonly int MAX_PENDING_REQUEST = 4;

		private static Thread _worker;

		private static bool _isInvokeErrorLogged;

		public static bool Disable { get; set; }

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ReloadDomain()
		{
			Disable = false;
			_generatedLastTime = 0f;
		}

		private static void Enqueue(in HapticRequest request)
		{
#if !UNITY_ANDROID || UNITY_EDITOR
			return;
#else
			EnsureWorker();
			if (request.Command != HapticRequest.Kind.Release)
			{
				int pendingRequestCount = _pendingRequestCount;
				Thread.MemoryBarrier();
				if (pendingRequestCount >= MAX_PENDING_REQUEST)
				{
					return;
				}
			}
			int num = Interlocked.Increment(ref _pendingRequestCount);
			ConcurrentQueue<HapticRequest> rEQUEST_QUEUE = REQUEST_QUEUE;
			if (rEQUEST_QUEUE == null)
			{
				throw new NullReferenceException();
			}
			rEQUEST_QUEUE.Enqueue(request);
			REQUEST_SIGNAL.Set();
#endif
		}

		private static void EnsureWorker()
		{
			if (_worker == null)
			{
				Thread thread = new Thread(WorkerLoop);
				thread.IsBackground = true;
				thread.Name = "HapticFeedbacker";
				_worker = thread;
				_worker.Start();
			}
		}

		private static void WorkerLoop()
		{
			int num = AndroidJNI.AttachCurrentThread();
			while (true)
			{
				bool flag = REQUEST_SIGNAL.WaitOne();
				HapticRequest result;
				while (REQUEST_QUEUE.TryDequeue(out result))
				{
					Invoke((HapticRequest)result);
					int num2 = Interlocked.Decrement(ref _pendingRequestCount);
				}
			}
		}

		private static void Invoke(in HapticRequest request)
		{
			try
			{
				switch (request.Command)
				{
				case HapticRequest.Kind.Release:
					HAPTIC_FEEDBACKER.CallStatic("release");
					break;
				case HapticRequest.Kind.Primitive:
				{
					AndroidJavaClass hAPTIC_FEEDBACKER3 = HAPTIC_FEEDBACKER;
					object[] array3 = new object[2] { request.Arg0, null };
					object obj3 = request.Scale;
					if (obj3 != null && !(obj3 is object))
					{
						throw new ArrayTypeMismatchException();
					}
					if ((uint)array3.Length >> 1 << 1 == 0)
					{
						throw new IndexOutOfRangeException();
					}
					array3[1] = obj3;
					hAPTIC_FEEDBACKER3.CallStatic("generatePrimitive", array3);
					break;
				}
				case HapticRequest.Kind.CustomOneShot:
				{
					AndroidJavaClass hAPTIC_FEEDBACKER2 = HAPTIC_FEEDBACKER;
					object[] array2 = new object[2] { request.Arg0, null };
					object obj2 = request.Arg1;
					if (obj2 != null && !(obj2 is object))
					{
						throw new ArrayTypeMismatchException();
					}
					if ((uint)array2.Length >> 1 << 1 == 0)
					{
						throw new IndexOutOfRangeException();
					}
					array2[1] = obj2;
					hAPTIC_FEEDBACKER2.CallStatic("generateCustomOneShot", array2);
					break;
				}
				case HapticRequest.Kind.GenerateAdvanced:
				{
					AndroidJavaClass hAPTIC_FEEDBACKER4 = HAPTIC_FEEDBACKER;
					object[] array4 = new object[2] { request.Arg0, null };
					object obj4 = request.Arg1;
					if (obj4 != null && !(obj4 is object))
					{
						throw new ArrayTypeMismatchException();
					}
					if ((uint)array4.Length >> 1 << 1 == 0)
					{
						throw new IndexOutOfRangeException();
					}
					array4[1] = obj4;
					hAPTIC_FEEDBACKER4.CallStatic("generateAdvanced", array4);
					break;
				}
				case HapticRequest.Kind.Generate:
				{
					AndroidJavaClass hAPTIC_FEEDBACKER = HAPTIC_FEEDBACKER;
					object[] array = new object[1];
					object obj = request.Arg0;
					if (obj != null)
					{
						array[0] = obj;
						hAPTIC_FEEDBACKER.CallStatic("generate", array);
					}
					else
					{
						array[0] = obj;
						hAPTIC_FEEDBACKER.CallStatic("generate", array);
					}
					break;
				}
				}
			}
			catch (Exception ex)
			{
				if (!_isInvokeErrorLogged)
				{
					_isInvokeErrorLogged = true;
					UnityEngine.Debug.LogWarning($"[HapticFeedbacker] native call failed: {request.Command} / {ex.Message}");
				}
			}
		}

		public static void Generate(AndroidFeedbackType androidType, IosFeedbackType iosType, float intensity)
		{
			GenerateImpl(androidType, iosType, intensity, CONTINUOUS_INTERVAL);
		}

		public static void GenerateManual((AndroidFeedbackType androidType, IosFeedbackType iosType) feedBack, float duration, float intensity = 1f)
		{
			GenerateImpl(feedBack.androidType, IosFeedbackType.None, intensity, duration);
		}

		private static void GenerateImpl(AndroidFeedbackType androidType, IosFeedbackType iosType, float intensity, float duration)
		{
			if (Disable || Time.time <= _generatedLastTime + duration)
			{
				return;
			}
			if (androidType != AndroidFeedbackType.None)
			{
				HapticRequest request;
				if (androidType < AndroidFeedbackType.EffectClick)
				{
					request = new HapticRequest
					{
						Arg0 = (int)androidType
					};
				}
				else
				{
					HapticRequest hapticRequest = new HapticRequest
					{
						Command = HapticRequest.Kind.GenerateAdvanced,
						Arg0 = (int)androidType
					};
					int arg;
					if (intensity * 255f != float.PositiveInfinity)
					{
						float num = intensity * 255f;
						int num3;
						if (((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0) < 255)
						{
							float num2 = intensity * 255f;
							num3 = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
						}
						else
						{
							num3 = 255;
						}
						if (num3 > 1)
						{
							float num4 = intensity * 255f;
							if (((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0) < 255)
							{
								float num5 = intensity * 255f;
								arg = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
							}
							else
							{
								arg = 255;
							}
						}
						else
						{
							arg = 1;
						}
					}
					else
					{
						arg = 1;
					}
					hapticRequest.Arg1 = arg;
					request = hapticRequest;
				}
				Enqueue(in request);
			}
			_generatedLastTime = Time.time;
		}

		public static void PlayCustomOneShot(int durationMs, float amplitude)
		{
			HapticRequest hapticRequest = new HapticRequest
			{
				Command = HapticRequest.Kind.CustomOneShot,
				Arg0 = durationMs
			};
			int arg;
			if (amplitude * 255f != float.PositiveInfinity)
			{
				float num = amplitude * 255f;
				int num3;
				if (((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0) < 255)
				{
					float num2 = amplitude * 255f;
					num3 = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				else
				{
					num3 = 255;
				}
				if (num3 > 1)
				{
					float num4 = amplitude * 255f;
					if (((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0) < 255)
					{
						float num5 = amplitude * 255f;
						arg = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
					}
					else
					{
						arg = 255;
					}
				}
				else
				{
					arg = 1;
				}
			}
			else
			{
				arg = 1;
			}
			hapticRequest.Arg1 = arg;
			Enqueue((HapticRequest)hapticRequest);
		}

		public static void PlayPrimitive(int primitiveId, float scale)
		{
			Enqueue(new HapticRequest
			{
				Command = HapticRequest.Kind.Primitive,
				Arg0 = primitiveId,
				Scale = scale
			});
		}

		public static void Release()
		{
			Enqueue(new HapticRequest
			{
				Command = HapticRequest.Kind.Release
			});
		}
	}
}

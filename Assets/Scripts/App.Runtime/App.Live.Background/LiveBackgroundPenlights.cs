using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using App.Live.Presenter;
using Cpp2CS.Layouts;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.Live.Background
{
	public class LiveBackgroundPenlights : MonoBehaviour, ILivePausable
	{
		[SerializeField]
		private Mesh _mesh;

		[SerializeField]
		private Material _material;

		[SerializeField]
		private PenlightConfig _penlightConfig;

		[SerializeField]
		private PenlightMotionConfigShake _shakeConfig;

		[SerializeField]
		private PenlightMotionConfigCommon _vertConfig;

		[SerializeField]
		private PenlightMotionConfigCommon _vertChorusConfig;

		[SerializeField]
		private Transform _penlightRoot;

		[SerializeField]
		private float _penLightScale;

		[SerializeField]
		private int _seatColCount;

		[SerializeField]
		private int _seatRowCount;

		[SerializeField]
		private float _seatColDistance = 0.1f;

		[SerializeField]
		private float _seatRowDistance = 0.1f;

		[SerializeField]
		private Color _uoColor;

		[SerializeField]
		private int _uoInterval = 10;

		private int _penLightCount;

		private int _initializedSeatColCount;

		private int _initializedSeatRowCount;

		private NativeArray<Matrix4x4> _matrices;

		private NativeArray<Color> _initColors;

		private NativeArray<Color> _colors;

		private Color? _overrideColor;

		private GraphicsBuffer _colorsBuffer;

		private RenderParams _renderParams;

		private bool _initialized;

		private bool _isPaused;

		private float _time;

		private JobHandle _jobHandle;

		[SerializeField]
		private float _targetFrequency;

		private LivePhaseType _phaseType;

		private float _swingAmplitudeFrom;

		private float _swingAmplitudeTo;

		private float _swingFadeElapsed;

		private float _swingFadeDuration;

		[SerializeField]
		private float _swingFadeStartDelayMax;

		[SerializeField]
		private float _introEnterFadeOutDuration;

		[SerializeField]
		private float _introEnterFadeInDuration;

		private LivePhaseType? _pendingPhaseChange;

		public void Initialize(IEnumerable<(Color PenColor, int QuantityRatio)> penlightColorPairs)
		{
			int seatColCount = _seatColCount;
			int num = (_initializedSeatRowCount = _seatRowCount);
			_initializedSeatColCount = seatColCount;
			_penLightCount = num * seatColCount;
			NativeArray<Matrix4x4> nativeArray = default;
			nativeArray = new NativeArray<Matrix4x4>(num * seatColCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			int penLightCount = _penLightCount;
			_matrices = nativeArray;
			NativeArray<Color> nativeArray2 = default;
			nativeArray2 = new NativeArray<Color>(penLightCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			int penLightCount2 = _penLightCount;
			_initColors = nativeArray2;
			NativeArray<Color> nativeArray3 = default;
			nativeArray3 = new NativeArray<Color>(penLightCount2, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			int penLightCount3 = _penLightCount;
			_colors = nativeArray3;
			_colorsBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, penLightCount3, Marshal.SizeOf<Color>());
			SetInitColors(penlightColorPairs);
			NativeArray<Color> initColors = _initColors;
			_colors.CopyFrom(initColors);
			_colorsBuffer.SetData(_colors);
			_material.SetBuffer("_InstanceColorBuffer", _colorsBuffer);
			Material material = _material;
			RenderParams renderParams = default;
			_renderParams = new RenderParams(material);
			_renderParams.layer = 24;
			LivePhaseType phaseType = _phaseType;
			_initialized = true;
			_jobHandle = ScheduleMatrixJob(phaseType);
		}

		private void OnDestroy()
		{
			_jobHandle.Complete();
			_matrices.Dispose();
			_initColors.Dispose();
			_colors.Dispose();
			_colorsBuffer?.Dispose();
		}

		public void Pause()
		{
			_isPaused = true;
		}

		public void Resume()
		{
			_isPaused = false;
		}

		public void StateInitialize()
		{
			if (_initialized)
			{
				_jobHandle.Complete();
				_isPaused = false;
				_time = 0f;
				_phaseType = LivePhaseType.None;
				_pendingPhaseChange = null;
				_swingAmplitudeFrom = 1f;
				_swingAmplitudeTo = 1f;
				_swingFadeElapsed = 0f;
				_swingFadeDuration = 0f;
				_overrideColor = null;
				_initColors.AsSpan().CopyTo(_colors);
				_colorsBuffer.SetData(_colors);
			}
		}

		public void SetFrequency(float frequency)
		{
			_targetFrequency = frequency;
		}

		public void SetMotionType(LivePhaseType livePhaseType)
		{
			if (IsShakePhase(_phaseType))
			{
				if (IsShakePhase(livePhaseType))
				{
					_pendingPhaseChange = null;
					ApplyPhaseChange(livePhaseType);
					return;
				}
				float introEnterFadeOutDuration = _introEnterFadeOutDuration;
				if (!(introEnterFadeOutDuration > Mathf.Epsilon))
				{
					_pendingPhaseChange = null;
					ApplyPhaseChange(livePhaseType);
					return;
				}
				if (!((LivePhaseType?)_pendingPhaseChange).HasValue)
				{
					FadeSwingAmplitude(0f, introEnterFadeOutDuration);
				}
				LivePhaseType? livePhaseType2 = null;
				_pendingPhaseChange = livePhaseType;
			}
			else
			{
				_pendingPhaseChange = null;
				ApplyPhaseChange(livePhaseType);
			}
		}

		private static bool IsShakePhase(LivePhaseType phaseType)
		{
			return ((((uint)phaseType <= 9u) ? ((899u >> (int)phaseType) & 1) : 0) & 0xFF) != 0;
		}

		private void ApplyPhaseChange(LivePhaseType livePhaseType)
		{
			_phaseType = livePhaseType;
			_jobHandle.Complete();
			switch (livePhaseType)
			{
			default:
				return;
			case LivePhaseType.ChorusStart:
			{
				NativeArray<Color> initColors2 = _initColors;
				_colors.CopyFrom(initColors2);
				ToColorsContainUO(_colors, _uoColor, _uoInterval);
				break;
			}
			case LivePhaseType.ChorusEnd:
			{
				NativeArray<Color> initColors = _initColors;
				_colors.CopyFrom(initColors);
				break;
			}
			}
			_colorsBuffer.SetData(_colors);
		}

		public void SetUORate(float rate)
		{
			int uoInterval;
			if (Mathf.Epsilon > rate)
			{
				uoInterval = int.MaxValue;
			}
			else
			{
				int num;
				if (1f / rate == float.PositiveInfinity)
				{
					num = int.MinValue;
				}
				else
				{
					float num2 = 1f / rate;
					num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				uoInterval = num;
			}
			_uoInterval = uoInterval;
		}

		public void ManualUpdate(float deltaTime)
		{
			if (!_initialized)
			{
				return;
			}
			_jobHandle.Complete();
			if (!_isPaused)
			{
				float time = _time;
				float swingFadeDuration = _swingFadeDuration;
				float epsilon = Mathf.Epsilon;
				_time = time + deltaTime;
				if (swingFadeDuration > epsilon)
				{
					_swingFadeElapsed += deltaTime;
				}
				if (((LivePhaseType?)_pendingPhaseChange).HasValue && _swingAmplitudeTo <= 0f)
				{
					float swingFadeStartDelayMax = _swingFadeStartDelayMax;
					if (_swingFadeElapsed >= swingFadeDuration + swingFadeStartDelayMax)
					{
						LivePhaseType value = _pendingPhaseChange.Value;
						_pendingPhaseChange = null;
						ApplyPhaseChange(value);
						FadeSwingAmplitude(1f, _introEnterFadeInDuration);
					}
				}
			}
			Graphics.RenderMeshInstanced(_renderParams, mesh: _mesh, submeshIndex: 0, instanceData: _matrices);
			if (!_isPaused)
			{
				_jobHandle = ScheduleMatrixJob(_phaseType);
			}
		}

		public void FadeSwingAmplitude(float target, float duration)
		{
			_pendingPhaseChange = null;
			if (!(Mathf.Epsilon >= duration))
			{
				float swingAmplitudeFrom = SampleGlobalScale();
				_swingAmplitudeTo = ((target < 0f) ? 0f : ((!(target > 1f)) ? target : 1f));
				_swingAmplitudeFrom = swingAmplitudeFrom;
				_swingFadeElapsed = 0f;
				_swingFadeDuration = duration;
			}
			else
			{
				_swingAmplitudeFrom = ((target < 0f) ? 0f : ((!(target > 1f)) ? target : 1f));
				_swingAmplitudeTo = ((target < 0f) ? 0f : ((!(target > 1f)) ? target : 1f));
				_swingFadeElapsed = 0f;
				_swingFadeDuration = 0f;
			}
		}

		private float SampleGlobalScale()
		{
			float swingFadeDuration = _swingFadeDuration;
			if (!(swingFadeDuration <= Mathf.Epsilon))
			{
				float num = _swingFadeElapsed / swingFadeDuration;
				float num2 = ((num < 0f) ? 0f : ((!(num > 1f)) ? num : 1f));
				float swingAmplitudeTo = _swingAmplitudeTo;
				float swingAmplitudeFrom = _swingAmplitudeFrom;
				return swingAmplitudeFrom + (swingAmplitudeTo - swingAmplitudeFrom) * ((!(num2 < 0f)) ? num2 : 0f);
			}
			return _swingAmplitudeTo;
		}

		private JobHandle Schedule<T>(T swingFunc) where T : struct, IPenlightSwingFunc
		{
			Matrix4x4 localToWorldMatrix = _penlightRoot.localToWorldMatrix;
			float time = _time;
			float swingAmplitudeTo = _swingAmplitudeTo;
			float swingFadeElapsed = _swingFadeElapsed;
			float swingFadeDuration = _swingFadeDuration;
			float swingFadeStartDelayMax = _swingFadeStartDelayMax;
			float swingAmplitudeFrom = _swingAmplitudeFrom;
			NativeSlice<Matrix4x4> matrices = _matrices;
			float penLightScale = _penLightScale;
			int penLightCount = _penLightCount;
			float seatColDistance = _seatColDistance;
			float seatRowDistance = _seatRowDistance;
			int initializedSeatColCount = _initializedSeatColCount;
			int initializedSeatRowCount = _initializedSeatRowCount;
			return new PenlightSwingJob<T>
			{
				SwingFunc = swingFunc,
				XForm = localToWorldMatrix,
				Time = time,
				SwingAmplitudeFrom = swingAmplitudeFrom,
				SwingAmplitudeTo = swingAmplitudeTo,
				SwingFadeElapsed = swingFadeElapsed,
				SwingFadeDuration = swingFadeDuration,
				SwingFadeStartDelayMax = swingFadeStartDelayMax,
				Matrices = matrices,
				PenLightScale = penLightScale,
				SeatColCount = initializedSeatColCount,
				SeatRowCount = initializedSeatRowCount,
				SeatColDistance = seatColDistance,
				SeatRowDistance = seatRowDistance
			}.Schedule(penLightCount, 64);
		}

		public void SetOverrideColor(Color? overrideColor)
		{
			bool hasValue = ((Color?)_overrideColor).HasValue;
			if (hasValue == overrideColor.HasValue)
			{
				if (!hasValue)
				{
					return;
				}
				float r = ((Color?)_overrideColor).GetValueOrDefault().r;
				float g = ((Color?)_overrideColor).GetValueOrDefault().g;
				float b = ((Color?)_overrideColor).GetValueOrDefault().b;
				float a = ((Color?)_overrideColor).GetValueOrDefault().a;
				if ((a - overrideColor.GetValueOrDefault().a) * (a - overrideColor.GetValueOrDefault().a) + ((b - overrideColor.GetValueOrDefault().b) * (b - overrideColor.GetValueOrDefault().b) + ((r - overrideColor.GetValueOrDefault().r) * (r - overrideColor.GetValueOrDefault().r) + (g - overrideColor.GetValueOrDefault().g) * (g - overrideColor.GetValueOrDefault().g))) < 9.9999994E-11f)
				{
					return;
				}
			}
			if (_phaseType != LivePhaseType.ChorusPlaying)
			{
				_jobHandle.Complete();
				_overrideColor = overrideColor;
				if (overrideColor.HasValue)
				{
					Color value = ((Color?)overrideColor).Value;
					_colors.AsSpan().Fill(value);
				}
				else
				{
					_initColors.AsSpan().CopyTo(_colors);
				}
				_colorsBuffer.SetData(_colors);
			}
		}

		private void SetInitColors(IEnumerable<(Color PenColor, int QuantityRatio)> penlightColorPairs)
		{
			ValueEnumerable<FromEnumerable<(Color, int)>, (Color, int)> source = penlightColorPairs.AsValueEnumerable();
			int num = source.Sum(((Color PenColor, int QuantityRatio) x) => x.QuantityRatio);
			if (_penLightCount < 1)
			{
				return;
			}
			int num2 = -142183500;
			long num3 = 0L;
			long num4 = 4152783796L;
			while (true)
			{
				if (source.Count() >= 1)
				{
					int num5 = 0;
					int num6 = 0;
					while (true)
					{
						(Color, int) tuple = source.ElementAt(num5);
						if (tuple.Item2 + num6 <= (int)((ulong)((long)(uint)num * (long)(uint)num2) >> 32))
						{
							if (num5 + 1 >= source.Count())
							{
								break;
							}
							int num7 = num5 + 1;
							num6 = tuple.Item2 + num6;
							num5 = num7;
							continue;
						}
						_initColors[(int)num3] = tuple.Item1;
						break;
					}
				}
				int num8 = ((int)(((ulong)num4 >> 17) & 0x7FFFL) ^ (int)(((ulong)num4 >> 4) & 0x7FFFL)) & 0x7FFF;
				int num9 = num2 ^ ((int)(num4 & 0x7FFFFL) << 13) ^ num8 ^ ((((((int)(num4 & 0x7FFFFFFL) ^ ((int)(num4 & 0x3FFFL) << 13)) & 0x7FFFFFF) ^ num8) & 0x7FFFFFF) << 5);
				if (num3 + 1L >= _penLightCount)
				{
					break;
				}
				num2 = num9;
				num3++;
				num4 = (uint)num9;
			}
		}

		private JobHandle ScheduleMatrixJob(LivePhaseType livePhaseType)
		{
			if ((uint)livePhaseType <= 9u)
			{
				if ((((1 << (int)livePhaseType) & 3) | (int)((((uint)(1 << (int)livePhaseType) >> 7) & 7) << 7)) != 0)
				{
					return Schedule(_shakeConfig);
				}
				float y;
				float z;
				float angleMax;
				float angleMin;
				float swingFrequency2;
				float swingFrequencyRandomRange;
				float swingOffset;
				float x;
				float axisRandom;
				float axisCircRate;
				PenlightWaveType waveA;
				PenlightWaveType waveB;
				if ((((uint)(1 << (int)livePhaseType) >> 4) & 7) << 4 != 0)
				{
					float swingFrequency = _vertChorusConfig.swingFrequency;
					float targetFrequency = _targetFrequency;
					y = _vertChorusConfig.axisDirection.y;
					z = _vertChorusConfig.axisDirection.z;
					angleMax = _vertChorusConfig.angleMax;
					angleMin = _vertChorusConfig.angleMin;
					_vertChorusConfig.swingFrequency = swingFrequency + (targetFrequency - swingFrequency) * 0.9f;
					swingFrequency2 = _vertChorusConfig.swingFrequency;
					swingFrequencyRandomRange = _vertChorusConfig.swingFrequencyRandomRange;
					swingOffset = _vertChorusConfig.swingOffset;
					x = _vertChorusConfig.axisDirection.x;
					axisRandom = _vertChorusConfig.axisRandom;
					axisCircRate = _vertChorusConfig.axisCircRate;
					waveA = _vertChorusConfig.waveA;
					waveB = _vertChorusConfig.waveB;
				}
				else
				{
					float swingFrequency3 = _vertConfig.swingFrequency;
					float targetFrequency2 = _targetFrequency;
					y = _vertConfig.axisDirection.y;
					z = _vertConfig.axisDirection.z;
					angleMax = _vertConfig.angleMax;
					angleMin = _vertConfig.angleMin;
					_vertConfig.swingFrequency = swingFrequency3 + (targetFrequency2 - swingFrequency3) * 0.9f;
					swingFrequency2 = _vertConfig.swingFrequency;
					swingFrequencyRandomRange = _vertConfig.swingFrequencyRandomRange;
					swingOffset = _vertConfig.swingOffset;
					x = _vertConfig.axisDirection.x;
					axisRandom = _vertConfig.axisRandom;
					axisCircRate = _vertConfig.axisCircRate;
					waveA = _vertConfig.waveA;
					waveB = _vertConfig.waveB;
				}
				return Schedule(new PenlightMotionConfigCommon
				{
					swingFrequency = swingFrequency2,
					swingFrequencyRandomRange = swingFrequencyRandomRange,
					swingOffset = swingOffset,
					axisDirection = 
					{
						x = x,
						y = y,
						z = z
					},
					angleMax = angleMax,
					angleMin = angleMin,
					axisRandom = axisRandom,
					axisCircRate = axisCircRate,
					waveA = waveA,
					waveB = waveB
				});
			}
			return default;
		}

		private static void ToColorsContainUO(NativeArray<Color> colors, Color uoColor, int uoInterval)
		{
			Span<Color> span = ((NativeArray<Color>)colors).AsSpan();
			if (span.Length < 1)
			{
				return;
			}
			int num = 0;
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				int num4 = num + 1;
				int num5 = num + 1;
				int num6 = uoInterval;
				int num7 = num5;
				if (num4 - num6 switch
				{
					0 => 0, 
					-1 => -num7, 
					_ => num7 / num6, 
				} * uoInterval == 0)
				{
					span[num2] = uoColor;
				}
				if ((uint)span.Length == num3 + 1L)
				{
					break;
				}
				num++;
				num2++;
				num3++;
			}
		}
	}
}

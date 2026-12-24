using System;
using UnityEngine;
using UnityEngine.UI;

namespace App.Live
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(RawImage))]
	public sealed class UISpriteSheetAnimator : MonoBehaviour
	{
		public enum LoopMode
		{
			Loop,
			Once,
			PingPong
		}

		[SerializeField]
		private Vector2Int _tileCount = new Vector2Int(4, 4);

		[Min(0f)]
		[SerializeField]
		private int _frameCount;

		[Min(0f)]
		[SerializeField]
		private int _startFrame;

		[SerializeField]
		[Min(0f)]
		private float _fps = 30f;

		[SerializeField]
		private LoopMode _loopMode;

		[SerializeField]
		[Min(0f)]
		private int _cycles;

		[SerializeField]
		private bool _playOnEnable = true;

		[SerializeField]
		private bool _autoUpdate = true;

		[SerializeField]
		private bool _useUnscaledTime;

		[SerializeField]
		private bool _flipRowOrder = true;

		private static readonly int _tileSizeId = Shader.PropertyToID("_TileSize");

		private static readonly int _tileOffsetId = Shader.PropertyToID("_TileOffset");

		private RawImage _rawImage;

		private Material _materialInstance;

		private float _elapsed;

		private bool _isPlaying;

		private int _currentFrame = -1;

		public int EffectiveFrameCount
		{
			get
			{
				int num = _frameCount;
				if (num <= 0)
				{
					int x = ((Vector2Int)_tileCount).x;
					int y = ((Vector2Int)_tileCount).y;
					num = ((y * x <= 1) ? 1 : (y * x));
				}
				return num;
			}
		}

		private void Awake()
		{
			_rawImage = GetComponent<RawImage>();
			EnsureMaterialInstance();
		}

		private void OnEnable()
		{
			if (_playOnEnable)
			{
				Play();
			}
		}

		private void OnDestroy()
		{
			if (_materialInstance != null)
			{
				UnityEngine.Object.Destroy(_materialInstance);
				_materialInstance = null;
			}
		}

		private void Update()
		{
			if (_autoUpdate)
			{
				Tick((!_useUnscaledTime) ? Time.deltaTime : Time.unscaledDeltaTime);
			}
		}

		public void Play()
		{
			_elapsed = 0f;
			_isPlaying = true;
			_currentFrame = -1;
			UpdateFrameByElapsed();
		}

		private void Tick(float deltaTime)
		{
			if (_isPlaying)
			{
				_elapsed += deltaTime;
				UpdateFrameByElapsed();
			}
		}

		private void UpdateFrameByElapsed()
		{
			float elapsed = _elapsed;
			float fps = _fps;
			int effectiveFrameCount = EffectiveFrameCount;
			int rawFrame;
			if ((float)Math.Floor(elapsed * fps) == float.PositiveInfinity)
			{
				rawFrame = int.MinValue;
			}
			else
			{
				float num = (float)Math.Floor(elapsed * fps);
				rawFrame = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			ApplyFrame(ResolveFrame(rawFrame, effectiveFrameCount));
		}

		private int ResolveFrame(int rawFrame, int total)
		{
			if (total < 2)
			{
				return 0;
			}
			int num2;
			int num6;
			switch (_loopMode)
			{
			case LoopMode.Once:
				if (total + -1 > rawFrame)
				{
					num2 = _startFrame + rawFrame;
					int num52 = num2;
					int num53 = total;
					int num54 = num52;
					num6 = num53 switch
					{
						0 => 0, 
						-1 => -num54, 
						_ => num54 / num53, 
					};
				}
				else
				{
					num2 = _startFrame + (total + -1);
					_isPlaying = false;
					int num55 = num2;
					int num56 = total;
					int num57 = num55;
					num6 = num56 switch
					{
						0 => 0, 
						-1 => -num57, 
						_ => num57 / num56, 
					};
				}
				break;
			default:
			{
				int cycles2 = _cycles;
				if (cycles2 >= 1 && cycles2 * total <= rawFrame)
				{
					num2 = total + _startFrame + -1;
					_isPlaying = false;
					int num58 = num2;
					int num59 = total;
					int num60 = num58;
					num6 = num59 switch
					{
						0 => 0, 
						-1 => -num60, 
						_ => num60 / num59, 
					};
				}
				else
				{
					int startFrame2 = _startFrame;
					int num61 = startFrame2 + rawFrame;
					int num62 = startFrame2 + rawFrame;
					int num63 = total;
					int num64 = num62;
					num2 = num61 - num63 switch
					{
						0 => 0, 
						-1 => -num64, 
						_ => num64 / num63, 
					} * total + total;
					int num65 = num2;
					int num66 = total;
					int num67 = num65;
					num6 = num66 switch
					{
						0 => 0, 
						-1 => -num67, 
						_ => num67 / num66, 
					};
				}
				break;
			}
			case LoopMode.PingPong:
			{
				int num = ((total & 0x7FFFFFFF) << 1) + -2;
				if (num > 0)
				{
					int cycles = _cycles;
					if (cycles >= 1 && cycles * num <= rawFrame)
					{
						num2 = _startFrame;
						_isPlaying = false;
						int num3 = num2;
						int num4 = total;
						int num5 = num3;
						num6 = num4 switch
						{
							0 => 0, 
							-1 => -num5, 
							_ => num5 / num4, 
						};
						break;
					}
					int num7 = ((total & 0x7FFFFFFF) << 1) + -2;
					int startFrame = _startFrame;
					int num8 = rawFrame;
					int num9 = rawFrame;
					int num10 = num7;
					int num11 = num9;
					int num12 = num8 - num10 switch
					{
						0 => 0, 
						-1 => -num11, 
						_ => num11 / num10, 
					} * num7 + num7;
					int num13 = rawFrame;
					int num14 = rawFrame;
					int num15 = num7;
					int num16 = num14;
					int num17 = num13 - num15 switch
					{
						0 => 0, 
						-1 => -num16, 
						_ => num16 / num15, 
					} * num7 + num7;
					int num18 = num7;
					int num19 = num17;
					int num32;
					if (num12 - num18 switch
					{
						0 => 0, 
						-1 => -num19, 
						_ => num19 / num18, 
					} * num7 < total)
					{
						int num20 = rawFrame;
						int num21 = rawFrame;
						int num22 = num7;
						int num23 = num21;
						int num24 = num20 - num22 switch
						{
							0 => 0, 
							-1 => -num23, 
							_ => num23 / num22, 
						} * num7 + num7;
						int num25 = rawFrame;
						int num26 = rawFrame;
						int num27 = num7;
						int num28 = num26;
						int num29 = num25 - num27 switch
						{
							0 => 0, 
							-1 => -num28, 
							_ => num28 / num27, 
						} * num7 + num7;
						int num30 = num7;
						int num31 = num29;
						num32 = num24 - num30 switch
						{
							0 => 0, 
							-1 => -num31, 
							_ => num31 / num30, 
						} * num7;
					}
					else
					{
						int num33 = num7;
						int num34 = rawFrame;
						int num35 = rawFrame;
						int num36 = num7;
						int num37 = num35;
						int num38 = num34 - num36 switch
						{
							0 => 0, 
							-1 => -num37, 
							_ => num37 / num36, 
						} * num7 + num7;
						int num39 = rawFrame;
						int num40 = rawFrame;
						int num41 = num7;
						int num42 = num40;
						int num43 = num39 - num41 switch
						{
							0 => 0, 
							-1 => -num42, 
							_ => num42 / num41, 
						} * num7 + num7;
						int num44 = num7;
						int num45 = num43;
						num32 = num33 - (num38 - num44 switch
						{
							0 => 0, 
							-1 => -num45, 
							_ => num45 / num44, 
						} * num7);
					}
					num2 = num32 + startFrame;
					int num46 = num2;
					int num47 = total;
					int num48 = num46;
					num6 = num47 switch
					{
						0 => 0, 
						-1 => -num48, 
						_ => num48 / num47, 
					};
				}
				else
				{
					num2 = _startFrame;
					int num49 = num2;
					int num50 = total;
					int num51 = num49;
					num6 = num50 switch
					{
						0 => 0, 
						-1 => -num51, 
						_ => num51 / num50, 
					};
				}
				break;
			}
			}
			return num2 - num6 * total;
		}

		private void ApplyFrame(int frameIndex)
		{
			if (_currentFrame == frameIndex)
			{
				return;
			}
			_currentFrame = frameIndex;
			EnsureMaterialInstance();
			if (!(_materialInstance == null))
			{
				int x = ((Vector2Int)_tileCount).x;
				int y = ((Vector2Int)_tileCount).y;
				bool flipRowOrder = _flipRowOrder;
				_materialInstance.SetVector(_tileSizeId, new Vector4
				{
					x = 1f / (float)x,
					y = 1f / (float)y
				});
				Material materialInstance = _materialInstance;
				if (materialInstance is null)
				{
					throw new NullReferenceException();
				}
				int tileOffsetId = _tileOffsetId;
				Vector4 value = default;
				float num = 1f / (float)x;
				int num2 = frameIndex;
				int num3 = frameIndex;
				int num4 = x;
				int num5 = num3;
				value.x = num * (float)(num2 - num4 switch
				{
					0 => 0, 
					-1 => -num5, 
					_ => num5 / num4, 
				} * x);
				float num6 = 1f / (float)y;
				int num10;
				if (!flipRowOrder)
				{
					int num7 = frameIndex;
					int num8 = x;
					int num9 = num7;
					num10 = num8 switch
					{
						0 => 0, 
						-1 => -num9, 
						_ => num9 / num8, 
					};
				}
				else
				{
					int num11 = y;
					int num12 = frameIndex;
					int num13 = x;
					int num14 = num12;
					int num15 = num11 + ~(num13 switch
					{
						0 => 0, 
						-1 => -num14, 
						_ => num14 / num13, 
					});
					int num16 = y;
					int num17 = frameIndex;
					int num18 = x;
					int num19 = num17;
					num10 = num15 & ~((int)((uint)(num16 + ~(num18 switch
					{
						0 => 0, 
						-1 => -num19, 
						_ => num19 / num18, 
					})) >> 31 << 31) >> 31);
				}
				value.y = num6 * (float)num10;
				materialInstance.SetVector(tileOffsetId, value);
			}
		}

		private void EnsureMaterialInstance()
		{
			if (!(_materialInstance != null))
			{
				if (_rawImage == null)
				{
					_rawImage = GetComponent<RawImage>();
				}
				Material material = _rawImage.material;
				if (!(material == null))
				{
					_materialInstance = new Material(material);
					_rawImage.material = _materialInstance;
				}
			}
		}
	}
}

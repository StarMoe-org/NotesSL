using System;
using System.Runtime.InteropServices;
using CriWare.Assets;
using CriWare.CriMana;
using Fwk.Sound;
using UnityEngine;

namespace Fwk.Video
{
	public class VideoSource
	{
		internal Player _player;

		private CriManaUsmAsset _overrideAssetCache;

		private IUserPlaybackClock _userPlaybackClock;

		private VideoCuePointCallback _userCuePointCallback;

		public Material Material { get; private set; }

		public bool HasEverRenderedFrame { get; private set; }

		public bool IsOverrideAssetRendered { get; private set; } = true;

		public void Kill()
		{
			_userCuePointCallback = null;
			DestroyMaterial();
			_player.Dispose();
			_player = null;
		}

		private void CreateMaterial(Shader shader)
		{
			Material = new Material(shader);
#if UNITY_STANDALONE
			// 贴图默认是全白，按 YUV 换算出来是粉色。桌面的 CRI 库解不了 VP9，那些影像一直没有画面，先放黑色。
			SetPlane("_TextureY", 16);
			SetPlane("_TextureU", 128);
			SetPlane("_TextureV", 128);
#endif
		}

#if UNITY_STANDALONE
		private static readonly System.Collections.Generic.Dictionary<byte, Texture2D> s_planes = new System.Collections.Generic.Dictionary<byte, Texture2D>();

		private void SetPlane(string property, byte value)
		{
			if (!Material.HasProperty(property))
			{
				return;
			}
			if (!s_planes.TryGetValue(value, out var plane) || plane == null)
			{
				plane = new Texture2D(1, 1, TextureFormat.Alpha8, mipChain: false) { name = "Video " + value, hideFlags = HideFlags.HideAndDontSave };
				plane.SetPixelData(new[] { value }, 0);
				plane.Apply();
				s_planes[value] = plane;
			}
			Material.SetTexture(property, plane);
		}
#endif

		private void DestroyMaterial()
		{
			if (Material != null)
			{
				UnityEngine.Object.Destroy(Material);
				Material = null;
			}
		}

		public static VideoSource CreateVideoSource(CriManaUsmAsset usmAsset, float volume, bool uiRenderMode, string shaderName = null, bool advancedAudioMode = false, Player.TimerType timerType = Player.TimerType.Audio, uint maxPictureDataSize = 0u, int maxFrameDrop = 0)
		{
			Shader shader = Shader.Find("CriMana/SofdecPrimeYuv");
			if (!string.IsNullOrEmpty(shaderName))
			{
				Shader shader2 = Shader.Find(shaderName);
				shader = ((shader2 is not null) ? shader2 : shader);
			}
			VideoSource videoSource = new VideoSource();
			videoSource.Init(shader, usmAsset, volume, uiRenderMode, advancedAudioMode, timerType, maxPictureDataSize, maxFrameDrop);
			return videoSource;
		}

		private void Init(Shader shader, CriManaUsmAsset usmAsset, float volume, bool uiRenderMode, bool advancedAudioMode = false, Player.TimerType timerType = Player.TimerType.Audio, uint maxPictureDataSize = 0u, int maxFrameDrop = 0)
		{
			CreateMaterial(shader);
			_player = ((!advancedAudioMode) ? new Player() : new Player(advanced_audio_mode: true, ambisonics_mode: false, 1024u));
			if (maxPictureDataSize != 0)
			{
				_player.SetMaxPictureDataSize(maxPictureDataSize);
			}
			_player.SetMasterTimerType(timerType);
			Player player = _player;
			if (maxFrameDrop != 0)
			{
				player.maxFrameDrop = maxFrameDrop;
			}
			bool flag = player.SetAsset(usmAsset);
			_player.SetAudioBaseConcatenation(enabled: true);
			if (shader.name != "CriMana/SofdecPrimeYuv")
			{
				_player.SetShaderDispatchCallback(DispatchShader);
			}
			_player.SetVolume(volume);
			Player player2 = _player;
			if (player2 != null)
			{
				player2.applyTargetAlpha = true;
				player2.uiRenderMode = uiRenderMode;
			}
			player2.cuePointCallback = delegate(ref EventPoint eventPoint)
			{
				if (_userCuePointCallback != null)
				{
					string cueName = Marshal.PtrToStringAnsi(eventPoint.cueName, (int)eventPoint.cueNameSize)?.Trim('\0');
					_userCuePointCallback(cueName, eventPoint.type);
				}
			};
		}

		private Shader DispatchShader(MovieInfo movieInfo, bool additiveMode)
		{
			return Material.shader;
		}

		public void Prepare()
		{
			_player?.PrepareForRendering();
		}

		public void Play()
		{
			_player?.Start();
		}

		public void Stop()
		{
			_player?.Stop();
		}

		public void Pause()
		{
			_player?.Pause(sw: true);
		}

		public void Resume()
		{
			_player?.Pause(sw: false);
		}

		public bool IsStop()
		{
			Player player = _player;
			if (player == null)
			{
				return false;
			}
			if (player.status != Player.Status.Stop)
			{
				Player player2 = _player;
				if (player2 == null)
				{
					return false;
				}
				return player2.status == Player.Status.StopProcessing;
			}
			return true;
		}

		public bool IsStopComplete()
		{
			Player player = _player;
			if (player == null)
			{
				return false;
			}
			return player.status == Player.Status.Stop;
		}

		public bool IsPrep()
		{
			Player player = _player;
			if (player == null)
			{
				return false;
			}
			return player.status == Player.Status.Prep;
		}

		public bool IsReady()
		{
			Player player = _player;
			if (player == null)
			{
				return false;
			}
			if (player.status == Player.Status.Ready)
			{
				return true;
			}
			Player player2 = _player;
			if (player2 == null)
			{
				return false;
			}
			return player2.status == Player.Status.ReadyForRendering;
		}

		public bool IsPlaying()
		{
			Player player = _player;
			if (player == null)
			{
				return false;
			}
			return player.status == Player.Status.Playing;
		}

		public bool IsPlayFinished()
		{
			Player player = _player;
			if (player == null)
			{
				return false;
			}
			return player.status == Player.Status.PlayEnd;
		}

		public bool IsPaused()
		{
			return _player?.IsPaused() ?? false;
		}

		public bool IsError()
		{
			Player player = _player;
			if (player != null)
			{
				return player.status == Player.Status.Error;
			}
			return true;
		}

		public void SetVolume(float volume)
		{
			_player?.SetVolume(volume);
		}

		public Vector2 GetDisplaySize()
		{
			Player player = _player;
			float x;
			float y;
			if (player != null)
			{
				MovieInfo movieInfo = player.movieInfo;
				if (movieInfo == null)
				{
					x = Vector2.zero.x;
					y = Vector2.zero.y;
				}
				else
				{
					uint dispWidth = movieInfo.dispWidth;
					if (dispWidth != 0)
					{
						uint dispHeight = movieInfo.dispHeight;
						if (dispHeight != 0)
						{
							x = dispWidth;
							y = dispHeight;
							return new Vector2
							{
								x = x,
								y = y
							};
						}
					}
					dispWidth = movieInfo.width;
					if (dispWidth == 0)
					{
						x = Vector2.zero.x;
						y = Vector2.zero.y;
					}
					else
					{
						uint dispHeight = movieInfo.height;
						if (dispHeight != 0)
						{
							x = dispWidth;
							y = dispHeight;
						}
						else
						{
							x = Vector2.zero.x;
							y = Vector2.zero.y;
						}
					}
				}
			}
			else
			{
				x = Vector2.zero.x;
				y = Vector2.zero.y;
			}
			return new Vector2
			{
				x = x,
				y = y
			};
		}

		public void SetCuePointCallback(VideoCuePointCallback callback)
		{
			_userCuePointCallback = callback;
		}

		public void OnUpdate()
		{
			if (_player == null)
			{
				return;
			}
			if (_overrideAssetCache != null && _player.status == Player.Status.Stop)
			{
				bool flag = _player.SetAsset(_overrideAssetCache);
				CriManaUsmAsset overrideAssetCache = _overrideAssetCache;
				_player.Loop(overrideAssetCache.AssetInfo.loop);
				_player.Start();
				_overrideAssetCache = null;
			}
			Player player = _player;
			if (player.timerType == Player.TimerType.User)
			{
				double num;
				if (_userPlaybackClock != null)
				{
					bool flag2 = IsStop();
					player = _player;
					if (flag2)
					{
						num = 0.0;
					}
					else
					{
						num = _userPlaybackClock.TickMs(player.status == Player.Status.Playing, (double)Time.unscaledDeltaTime * 1000.0);
						player = _player;
					}
				}
				else
				{
					num = 0.0;
				}
				Player player2 = player;
				long timeCount;
				if (num < 0.0)
				{
					double num2 = num;
					timeCount = ((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue)));
				}
				else
				{
					double num3 = num;
					timeCount = ((num3 != num3) ? 0L : ((!(num3 < 1.8446744073709552E+19)) ? (-1L) : ((long)((num3 > 0.0) ? ((ulong)num3) : 0L))));
				}
				player2.UpdateWithUserTime((ulong)timeCount, 1000uL);
			}
			else
			{
				player.Update();
			}
			_player.OnWillRenderObject(null);
			if (!_player.UpdateMaterial(Material))
			{
				return;
			}
			CriManaUsmAsset overrideAssetCache2 = _overrideAssetCache;
			HasEverRenderedFrame = true;
			if (overrideAssetCache2 == null)
			{
				Player player3 = _player;
				if (player3 != null && player3.status == Player.Status.Playing)
				{
					IsOverrideAssetRendered = true;
				}
			}
		}

		public void OverrideAsset(CriManaUsmAsset asset)
		{
			Player player = _player;
			if (player != null)
			{
				player.StopForSeek();
				_overrideAssetCache = asset;
				IsOverrideAssetRendered = false;
			}
		}

		public void AppendAsset(CriManaUsmAsset asset, Player.SetMode setMode)
		{
			_player?.SetAsset(asset, setMode);
		}

		public void SetLoop(bool loop)
		{
			_player?.Loop(loop);
		}

		public void SetAudioBaseConcatenation(bool enabled)
		{
			_player?.SetAudioBaseConcatenation(enabled);
		}

		public FrameInfo GetFrameInfo()
		{
			return _player?.frameInfo;
		}

		public void SetSoundInfo(ISoundInfo soundInfo, double offsetSeconds = 0.0)
		{
			SoundSyncedPlaybackClock userPlaybackClock = new SoundSyncedPlaybackClock(soundInfo, offsetSeconds);
			if (_player != null)
			{
				_userPlaybackClock = userPlaybackClock;
			}
		}

		public void SetUserPlaybackClock(IUserPlaybackClock clock)
		{
			if (_player != null)
			{
				_userPlaybackClock = clock;
			}
		}
	}
}

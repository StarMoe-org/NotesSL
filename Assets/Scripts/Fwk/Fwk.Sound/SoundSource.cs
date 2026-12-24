using System;
using System.IO;
using Common.Master;
using CriWare;
using CriWare.Assets;
using UnityEngine;

namespace Fwk.Sound
{
	[Serializable]
	public class SoundSource : ISoundSource
	{
		private CriAtomExAcb _acb;

		[SerializeField]
		private string _cueName;

		private string _filePath;

		private CriAtomExPlayer _player;

		private CriAtomExPlayback _Playback;

		private bool _hasPlayBeenCalled;

		private CriAtomExStandardVoicePool _playbackSpeedVoicePool;

		private uint _voicePoolIdentifier;

		public float Volume { get; private set; } = 1f;

		public bool IsLoop { get; private set; }

		public CriAtomExPlayback Playback
		{
			get
			{
				return _Playback;
			}
			private set
			{
				_Playback = value;
			}
		}

		public SoundCacheType CacheType { get; private set; }

		public CriLipsAtomAnalyzer CriLipsAtomAnalyzer { get; private set; }

		public void Kill()
		{
			_acb = null;
			_playbackSpeedVoicePool?.Dispose();
			_playbackSpeedVoicePool = null;
			CriAtomExPlayer player = _player;
			_voicePoolIdentifier = 0u;
			if (player != null)
			{
				player.Dispose();
				_player = null;
			}
			else
			{
				Debug.LogError("[SoundSource]Empty sound source has killed.");
			}
			_Playback = default;
			_filePath = null;
			_hasPlayBeenCalled = false;
			ClearCriLipsAtomAnalyzer();
		}

		private void ClearCriLipsAtomAnalyzer()
		{
			CriLipsAtomAnalyzer criLipsAtomAnalyzer = CriLipsAtomAnalyzer;
			if (criLipsAtomAnalyzer != null)
			{
				criLipsAtomAnalyzer.Dispose();
				CriLipsAtomAnalyzer = null;
			}
		}

		public void Init(CriAtomExAcb acb, string cueName, SoundCacheType cacheType, bool loop, bool audioSyncedTimerEnabled, int voicePriority = 0)
		{
			CacheType = cacheType;
			_player = new CriAtomExPlayer(audioSyncedTimerEnabled);
			CriAtomExPlayer player = _player;
			Volume = 1f;
			IsLoop = loop;
			player.Loop(loop);
			_cueName = cueName;
			_acb = acb;
			_player.SetCue(_acb, _cueName);
			_player.SetVoicePriority(voicePriority);
		}

		public void Init(string cueSheetName, string cueName, SoundCacheType cacheType, bool loop, bool audioSyncedTimerEnabled, int voicePriority = 0)
		{
			CriAtomAssetsLoader.CueSheet cueSheet = CriAtomAssetsLoader.Instance.GetCueSheet(cueSheetName);
			if (cueSheet != null)
			{
				Init(cueSheet.AcbAsset.Handle, cueName, cacheType, loop, audioSyncedTimerEnabled, voicePriority);
				return;
			}
			throw new Exception("[SoundSource]CueSheet not found:" + cueSheetName + ".cueName:" + cueName);
		}

		public void Init(string filePath, bool loop, bool audioSyncedTimerEnabled)
		{
			_player = new CriAtomExPlayer(256, 1, audioSyncedTimerEnabled);
			_filePath = filePath;
			Volume = 1f;
			CriAtomExPlayer player = _player;
			IsLoop = loop;
			player.Loop(loop);
			_player.SetFile(null, filePath);
			_player.SetFormat(CriAtomEx.Format.WAVE);
			_player.SetNumChannels(2);
			_player.SetSamplingRate(44100);
		}

		private void EnsurePlaybackSpeedVoicePoolCreated()
		{
			CriAtomExPlayer player = _player;
			if (player == null)
			{
				return;
			}
			CriAtomExStandardVoicePool playbackSpeedVoicePool = _playbackSpeedVoicePool;
			if (playbackSpeedVoicePool == null)
			{
				_playbackSpeedVoicePool = new CriAtomExStandardVoicePool(1, 2, 96000, streamingFlag: true, 1000u);
				_playbackSpeedVoicePool.AttachDspTimeStretch();
				playbackSpeedVoicePool = _playbackSpeedVoicePool;
				if (playbackSpeedVoicePool == null)
				{
					throw new NullReferenceException();
				}
				player = _player;
				if (player == null)
				{
					return;
				}
			}
			uint identifier = playbackSpeedVoicePool.identifier;
			if (_voicePoolIdentifier != identifier)
			{
				player.SetVoicePoolIdentifier(identifier);
				_voicePoolIdentifier = identifier;
			}
		}

		private void ApplyPlaybackSpeedVoicePool(float playbackSpeed)
		{
			CriAtomExPlayer player = _player;
			if (playbackSpeed > 3f || playbackSpeed < 0.25f || player == null)
			{
				return;
			}
			float epsilon = Mathf.Epsilon;
			float num = Math.Abs(1f - playbackSpeed);
			float num2 = Math.Abs(playbackSpeed);
			float num3 = 1f;
			float num4 = num2;
			uint num5 = (uint)BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)BitConverter.SingleToInt32Bits(num3);
			float num12;
			if (((num4 == num3) ? BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))) * 1E-06f > epsilon * 8f)
			{
				float num7 = Math.Abs(playbackSpeed);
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
				CriAtomExPlayer player2 = _player;
				if (player2 != null && _voicePoolIdentifier != 0)
				{
					player2.SetVoicePoolIdentifier(0u);
					_voicePoolIdentifier = 0u;
				}
			}
			else
			{
				EnsurePlaybackSpeedVoicePoolCreated();
				SetPlaybackSpeed(playbackSpeed);
			}
		}

		public void Play(float startTimeSec = 0f, float playbackSpeed = -1f)
		{
			CriAtomExPlayer player = _player;
			_hasPlayBeenCalled = true;
			if (player != null)
			{
				ApplyPlaybackSpeedVoicePool(playbackSpeed);
				CriAtomExPlayer player2 = _player;
				long startTime;
				if (startTimeSec * 1000f == float.PositiveInfinity)
				{
					startTime = -2147483648L;
				}
				else
				{
					float num = startTimeSec * 1000f;
					startTime = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				player2.SetStartTime(startTime);
				_Playback = _player.Start();
			}
		}

		public void Stop()
		{
			ClearCriLipsAtomAnalyzer();
			if (_player != null)
			{
				((CriAtomExPlayback)_Playback).Stop(ignoresReleaseTime: true);
				_player.Stop();
			}
		}

		public void Pause()
		{
			_player?.Pause(sw: true);
		}

		public void Resume()
		{
			_player?.Resume(CriAtomEx.ResumeMode.AllPlayback);
		}

		public void SetPlaybackSpeed(float speed)
		{
			if (_player == null)
			{
				return;
			}
			float epsilon = Mathf.Epsilon;
			float num = Math.Abs(1f - speed);
			float num2 = Math.Abs(speed);
			float num3 = 1f;
			float num4 = num2;
			uint num5 = (uint)BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)BitConverter.SingleToInt32Bits(num3);
			float num12;
			if (((num4 == num3) ? BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))) * 1E-06f > epsilon * 8f)
			{
				float num7 = Math.Abs(speed);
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
				CriAtomExPlayer player = _player;
				if (player != null && _voicePoolIdentifier != 0)
				{
					player.SetVoicePoolIdentifier(0u);
					_voicePoolIdentifier = 0u;
				}
			}
			else
			{
				EnsurePlaybackSpeedVoicePoolCreated();
				CriAtomExPlayer player2 = _player;
				float num13 = 3f;
				uint num14 = (uint)BitConverter.SingleToInt32Bits(speed);
				uint num15 = (uint)BitConverter.SingleToInt32Bits(num13);
				player2.SetDspTimeStretchRatio(1f / ((speed == num13) ? BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? (((num15 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num15)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? (((num14 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num14)) : ((!(speed < num13)) ? num13 : speed)))))));
				_player.UpdateAll();
			}
		}

		public bool IsPlaying()
		{
			CriAtomExPlayer player = _player;
			if (player == null)
			{
				return false;
			}
			return player.GetStatus() == CriAtomExPlayer.Status.Playing;
		}

		public bool IsPaused()
		{
			return _player?.IsPaused() ?? false;
		}

		public bool IsPlayFinished()
		{
			if (IsLoop)
			{
				return false;
			}
			CriAtomExPlayer player = _player;
			CriAtomExPlayer.Status status;
			if (player != null)
			{
				status = player.GetStatus();
				if (!_hasPlayBeenCalled)
				{
					return (uint)(status + -3) < 2u;
				}
				if (status == CriAtomExPlayer.Status.Stop)
				{
					return true;
				}
			}
			else
			{
				if (!_hasPlayBeenCalled)
				{
					return 1u < 2u;
				}
				status = CriAtomExPlayer.Status.Error;
			}
			if (!CriAtomPlugin.IsLibraryInitialized())
			{
				return (uint)(status + -3) < 2u;
			}
			if (((CriAtomExPlayback)_Playback).GetStatus() == CriAtomExPlayback.Status.Removed)
			{
				return true;
			}
			return (uint)(status + -3) < 2u;
		}

		public bool IsUsingAcb(CriAtomExAcb acb)
		{
			CriAtomExAcb acb2 = _acb;
			return acb2 != null && acb2 == acb;
		}

		public bool IsUsingDisposedAcb()
		{
			CriAtomExAcb acb = _acb;
			if (acb != null)
			{
				return !acb.isAvailable;
			}
			return false;
		}

		public long GetSourceLength()
		{
			if (_acb != null)
			{
				return GetAcbSourceLength();
			}
			if (_filePath != null)
			{
				return GetWaveSourceLength();
			}
			return 0L;
		}

		private long GetAcbSourceLength()
		{
			CriAtomEx.CueInfo info;
			return (!_acb.GetCueInfo(_cueName, out info)) ? 0L : info.length;
		}

		private long GetWaveSourceLength()
		{
			using (FileStream fileStream = File.OpenRead(_filePath))
			{
				long num = 0L;
				BinaryReader binaryReader = new BinaryReader(fileStream);
				num = 0L;
				uint num4;
				uint num7;
				ulong value3;
				uint value4;
				Exception ex2;
				try
				{
					if (IdIs(binaryReader.ReadBytes(4), "RIFF"))
					{
						uint num2 = binaryReader.ReadUInt32();
						if (IdIs(binaryReader.ReadBytes(4), "WAVE"))
						{
							uint? num3 = null;
							num4 = 0u;
							ushort num5 = 0;
							uint? num6 = null;
							num7 = 0u;
							while (true)
							{
								ulong? num12;
								if (fileStream.Position + 8L <= fileStream.Length)
								{
									byte[] id = binaryReader.ReadBytes(4);
									uint num8 = binaryReader.ReadUInt32();
									long position = fileStream.Position;
									if (IdIs(id, "fmt "))
									{
										ushort num9 = binaryReader.ReadUInt16();
										ushort num10 = binaryReader.ReadUInt16();
										num4 = binaryReader.ReadUInt32();
										uint value = binaryReader.ReadUInt32();
										num3 = null;
										num3 = value;
										num5 = binaryReader.ReadUInt16();
										ushort num11 = binaryReader.ReadUInt16();
									}
									else
									{
										bool flag = IdIs(id, "fact");
										if (num8 > 3 && flag)
										{
											uint value2 = binaryReader.ReadUInt32();
											num6 = null;
											num6 = value2;
										}
										else
										{
											num7 = ((!IdIs(id, "data")) ? num7 : num8);
										}
									}
									if ((num8 & 1) + (num8 + position) <= fileStream.Length)
									{
										fileStream.Position = (num8 & 1) + (num8 + position);
										if (num7 == 0)
										{
											continue;
										}
										if (!num6.HasValue)
										{
											if (num5 != 0 && num4 != 0)
											{
												num12 = null;
												uint num13 = num7;
												uint num14 = num5;
												uint num15 = num13;
												num12 = ((num14 != 0) ? (num15 / num14) : 0u);
												goto IL_05b3;
											}
											if (!num3.HasValue || num3.Value == 0)
											{
												continue;
											}
										}
										goto IL_0449;
									}
								}
								if (num7 != 0)
								{
									goto IL_0449;
								}
								throw new FormatException("Data chunk not found.");
								IL_05b3:
								if (num12.HasValue)
								{
									value3 = num12.Value;
									break;
								}
								IL_064f:
								if (!num3.HasValue)
								{
									throw new FormatException("Could not determine duration.");
								}
								if (num3.Value == 0)
								{
									throw new FormatException("Could not determine duration.");
								}
								value4 = num3.Value;
								goto end_IL_004a;
								IL_0449:
								if (num4 != 0)
								{
									if (num6.HasValue)
									{
										uint value5 = num6.Value;
										num12 = null;
										num12 = value5;
									}
									else if (num5 != 0)
									{
										num12 = null;
										uint num16 = num7;
										uint num17 = num5;
										uint num18 = num16;
										num12 = ((num17 != 0) ? (num18 / num17) : 0u);
									}
									else
									{
										num12 = null;
									}
									goto IL_05b3;
								}
								if (num3.HasValue)
								{
									if (num3.Value != 0)
									{
										goto IL_064f;
									}
									throw new FormatException("Invalid fmt chunk values.");
								}
								throw new FormatException("Invalid fmt chunk values.");
							}
							goto IL_073d;
						}
						throw new FormatException("This is not a valid WAV file (WAVE missing).");
					}
					throw new FormatException("This is not a valid WAV file (RIFF missing).");
					end_IL_004a:;
				}
				catch (Exception ex)
				{
					ex2 = ex;
					num = 0L;
					goto IL_0d2f;
				}
				double num19 = (double)num7 * 1000.0 / (double)value4;
				double num21;
				double num20;
				if (!(num19 >= 0.0))
				{
					num20 = Math.Truncate(num19);
					num21 = ((num19 != num20) ? (num19 - num20) : ((num19 == 0.0) ? num19 : ((!(num19 < 0.0)) ? 0.0 : -0.0)));
					goto IL_094a;
				}
				num20 = Math.Truncate(num19);
				double num22 = ((num19 != num20) ? (num19 - num20) : ((num19 == 0.0) ? num19 : ((!(num19 < 0.0)) ? 0.0 : -0.0)));
				IL_0a21:
				double num25;
				if (num22 == 0.5)
				{
					double num23 = 1.0;
					double num24 = num20;
					num25 = (((((num24 != num24) ? 0L : ((!(num24 < 9.223372036854776E+18)) ? long.MaxValue : ((num24 > -9.223372036854776E+18) ? ((long)num24) : long.MinValue))) & 1L) != 0L) ? (num20 + num23) : num20);
				}
				else
				{
					num25 = Math.Floor(num19 + 0.5);
				}
				goto IL_0be1;
				IL_0d2f:
				((IDisposable)binaryReader)?.Dispose();
				if (ex2 != null)
				{
					throw ex2;
				}
				return num;
				IL_073d:
				num19 = (double)value3 * 1000.0 / (double)num4;
				if (!(num19 >= 0.0))
				{
					num20 = Math.Truncate(num19);
					num21 = ((num19 != num20) ? (num19 - num20) : ((num19 == 0.0) ? num19 : ((!(num19 < 0.0)) ? 0.0 : -0.0)));
				}
				else
				{
					num20 = Math.Truncate(num19);
					num22 = ((num19 != num20) ? (num19 - num20) : ((num19 == 0.0) ? num19 : ((!(num19 < 0.0)) ? 0.0 : -0.0)));
					goto IL_0a21;
				}
				IL_094a:
				if (num21 == -0.5)
				{
					double num23 = -1.0;
					double num26 = num20;
					num25 = (((((num26 != num26) ? 0L : ((!(num26 < 9.223372036854776E+18)) ? long.MaxValue : ((num26 > -9.223372036854776E+18) ? ((long)num26) : long.MinValue))) & 1L) != 0L) ? (num20 + num23) : num20);
				}
				else
				{
					num25 = Math.Ceiling(num19 + -0.5);
				}
				IL_0be1:
				long num27;
				if (num25 == double.PositiveInfinity)
				{
					num27 = 0L;
				}
				else
				{
					double num28 = num25;
					ulong num29 = ((num28 != num28) ? 0uL : ((!(num28 < 9.223372036854776E+18)) ? 9223372036854775807uL : ((num28 > -9.223372036854776E+18) ? ((ulong)(long)num28) : 9223372036854775808uL)));
					double num30 = num25;
					num27 = (long)num29 & ~((long)((ulong)((num30 != num30) ? 0L : ((!(num30 < 9.223372036854776E+18)) ? long.MaxValue : ((num30 > -9.223372036854776E+18) ? ((long)num30) : long.MinValue))) >> 63 << 63) >> 63);
				}
				num = num27;
				ex2 = null;
				goto IL_0d2f;
			}
			static bool IdIs(byte[] array, string ascii)
			{
				if (array.Length == 4)
				{
					if (ascii.Length != 4)
					{
						return false;
					}
					if (array[0] != ascii[0])
					{
						return false;
					}
					if ((uint)array.Length >> 1 << 1 == 0)
					{
						throw new IndexOutOfRangeException();
					}
					if (array[1] != ascii[1])
					{
						return false;
					}
					if (array[2] != ascii[2])
					{
						return false;
					}
					if ((uint)array.Length >> 2 << 2 == 0)
					{
						throw new IndexOutOfRangeException();
					}
					return array[3] == ascii[3];
				}
				return false;
			}
		}

		public void SetVolume(float volume)
		{
			CriAtomExPlayer player = _player;
			if (player != null)
			{
				player.SetVolume(volume);
				CriAtomExPlayer player2 = _player;
				Volume = volume;
				player2.UpdateAll();
			}
		}

		public void SetPitch(float pitch)
		{
			CriAtomExPlayer player = _player;
			if (player != null)
			{
				player.SetPitch(pitch);
				_player.Update(_Playback);
			}
		}
	}
}

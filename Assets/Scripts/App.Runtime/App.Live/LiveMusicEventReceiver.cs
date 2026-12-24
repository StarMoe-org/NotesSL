using System;
using System.Runtime.CompilerServices;
using App.Live.Background;
using App.Live.Presenter;
using App.Master;
using CriWare;

namespace App.Live
{
	public sealed class LiveMusicEventReceiver : IDisposable
	{
		internal static readonly string RangeStartTag = "Start";

		internal static readonly string RangeEndTag = "End";

		private readonly Func<uint, bool> _isCurrentMusicPlayback;

		public Action<LiveBackgroundMotionCommand> OnMotionChangeEvent { private get; set; }

		public Action<LivePhaseType> OnLivePhaseChangeEvent { private get; set; }

		public Action<bool> OnVocalSectionChangeEvent { private get; set; }

		public LiveMusicEventReceiver(Func<uint, bool> isCurrentMusicPlayback)
		{
			_isCurrentMusicPlayback = isCurrentMusicPlayback;
			CriAtomExSequencer.OnCallback += OnCriSequenceCallback;
		}

		public void Dispose()
		{
			OnMotionChangeEvent = null;
			OnVocalSectionChangeEvent = null;
			CriAtomExSequencer.OnCallback -= OnCriSequenceCallback;
		}

		internal static bool TryParseInstrumentType(ReadOnlySpan<char> span, out LiveCharacterInstrumentType result)
		{
			if (span.SequenceEqual(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("None")), "None".Length)))
			{
				result = LiveCharacterInstrumentType.None;
				return true;
			}
			if (span.SequenceEqual(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("Vocal")), "Vocal".Length)))
			{
				result = LiveCharacterInstrumentType.Vocal;
				return true;
			}
			LiveCharacterInstrumentType liveCharacterInstrumentType;
			if (span.SequenceEqual(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("Melody")), "Melody".Length)))
			{
				liveCharacterInstrumentType = LiveCharacterInstrumentType.Melody;
			}
			else
			{
				if (!span.SequenceEqual(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("Rhythm")), "Rhythm".Length)))
				{
					result = LiveCharacterInstrumentType.None;
					return false;
				}
				liveCharacterInstrumentType = LiveCharacterInstrumentType.Rhythm;
			}
			result = liveCharacterInstrumentType;
			return true;
		}

		internal static bool TryParseRangeLabel(ReadOnlySpan<char> span, out LiveMusicEventType result)
		{
			if (span.SequenceEqual(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("Lip")), "Lip".Length)))
			{
				result = LiveMusicEventType.Lip;
				return true;
			}
			if (span.SequenceEqual(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("Chorus")), "Chorus".Length)))
			{
				result = LiveMusicEventType.Chorus;
				return true;
			}
			result = LiveMusicEventType.Lip;
			return false;
		}

		internal static bool TryParseMotionLabel(ReadOnlySpan<char> span, out LiveBackgroundMotionCommand.MotionLabel result)
		{
			if (span.SequenceEqual(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("Idle")), "Idle".Length)))
			{
				result = LiveBackgroundMotionCommand.MotionLabel.Idle;
				return true;
			}
			if (span.SequenceEqual(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("Low")), "Low".Length)))
			{
				result = LiveBackgroundMotionCommand.MotionLabel.Low;
				return true;
			}
			LiveBackgroundMotionCommand.MotionLabel motionLabel;
			if (span.SequenceEqual(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("Mid")), "Mid".Length)))
			{
				motionLabel = LiveBackgroundMotionCommand.MotionLabel.Mid;
			}
			else if (span.SequenceEqual(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("High")), "High".Length)))
			{
				motionLabel = LiveBackgroundMotionCommand.MotionLabel.High;
			}
			else if (span.SequenceEqual(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("OneShot")), "OneShot".Length)))
			{
				motionLabel = LiveBackgroundMotionCommand.MotionLabel.OneShot;
			}
			else if (span.SequenceEqual("OneShotFillIn".AsSpan()))
			{
				motionLabel = LiveBackgroundMotionCommand.MotionLabel.OneShotFillIn;
			}
			else
			{
				if (!span.SequenceEqual("Fin".AsSpan()))
				{
					result = LiveBackgroundMotionCommand.MotionLabel.Idle;
					return false;
				}
				motionLabel = LiveBackgroundMotionCommand.MotionLabel.Fin;
			}
			result = motionLabel;
			return true;
		}

		private unsafe void OnCriSequenceCallback(ref CriAtomExSequencer.CriAtomExSequenceEventInfo e)
		{
			if (!_isCurrentMusicPlayback(e.playbackId))
			{
				return;
			}
			string tag = e.tag;
			ReadOnlySpan<char> span;
			char referenceHolder = default;
			ref char reference = ref referenceHolder;
			char reference2Holder = default;
			ref char reference2 = ref reference2Holder;
			int num;
			if (tag == null)
			{
				reference = ref *(char*)null;
				span = default;
				reference2 = ref reference;
				num = 0;
			}
			else
			{
				reference2 = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan(tag));
				num = tag.Length;
				span = global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref reference2, num);
			}
			int num2 = span.IndexOf('_');
			if (num2 >= 1 && num2 != num + -1)
			{
				if ((uint)num2 > (uint)num)
				{
					throw new global::System.ArgumentOutOfRangeException();
					return;
				}
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.ArgumentOutOfRangeException();
					return;
				}
				if (TryParseRangeLabel(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref reference2, num2), out var result))
				{
					switch (result)
					{
					case LiveMusicEventType.Chorus:
					{
						long num4 = ((num2 + 1) & 0x7FFFFFFFFFFFFFFFL) << 1;
						if (MemoryExtensions.SequenceEqual(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref Unsafe.AddByteOffset(ref reference2, (nint)num4), num - (num2 + 1)), RangeStartTag.AsSpan()))
						{
							OnLivePhaseChangeEvent?.Invoke(LivePhaseType.ChorusStart);
						}
						else if (MemoryExtensions.SequenceEqual(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref Unsafe.AddByteOffset(ref reference2, (nint)num4), num - (num2 + 1)), RangeEndTag.AsSpan()))
						{
							OnLivePhaseChangeEvent?.Invoke(LivePhaseType.ChorusEnd);
						}
						break;
					}
					case LiveMusicEventType.Lip:
					{
						long num3 = ((num2 + 1) & 0x7FFFFFFFFFFFFFFFL) << 1;
						if (MemoryExtensions.SequenceEqual(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref Unsafe.AddByteOffset(ref reference2, (nint)num3), num - (num2 + 1)), RangeStartTag.AsSpan()))
						{
							OnVocalSectionChangeEvent?.Invoke(obj: true);
						}
						else if (MemoryExtensions.SequenceEqual(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref Unsafe.AddByteOffset(ref reference2, (nint)num3), num - (num2 + 1)), RangeEndTag.AsSpan()))
						{
							OnVocalSectionChangeEvent?.Invoke(obj: false);
						}
						break;
					}
					}
					return;
				}
				string[] array;
				string text;
				if (TryParseInstrumentType(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref reference2, num2), out var result2))
				{
					long num5 = ((num2 + 1) & 0x7FFFFFFFFFFFFFFFL) << 1;
					if (TryParseMotionLabel(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref Unsafe.AddByteOffset(ref reference2, (nint)num5), num - (num2 + 1)), out var result3))
					{
						Action<LiveBackgroundMotionCommand> action = OnMotionChangeEvent;
						LiveBackgroundMotionCommand liveBackgroundMotionCommand = default;
						action(new LiveBackgroundMotionCommand(result2, result3));
						return;
					}
					array = new string[5] { "Invalid motion label: ", null, null, null, null };
					text = global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref Unsafe.AddByteOffset(ref reference2, (nint)num5), num - (num2 + 1)).ToString();
				}
				else
				{
					array = new string[5] { "Invalid instrument type: ", null, null, null, null };
					text = global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref reference2, num2).ToString();
				}
				array[1] = text;
				array[2] = " in tag ";
				array[3] = e.tag;
				array[4] = ".";
				Debug.LogError(string.Concat(array));
			}
			else
			{
				Debug.LogError("Invalid tag format: " + e.tag + ".");
			}
		}
	}
}

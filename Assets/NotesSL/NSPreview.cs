using System;
using System.Threading;
using Common.Master;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Fwk.Sound;
using ReNotes;
using UnityEngine;

namespace NotesSL
{
	/// <summary>
	/// 试听: the picked song's short version in the song list, as the game's song select plays it (its JingleSoundID as
	/// looped BGM). A song's file is downloaded the first time it is heard.
	/// </summary>
	public sealed class NSPreview
	{
		private const string PrefOn = "SL_PREVIEW";

		/// <summary>How long a song stays picked before it plays, so going through the list does not download every song.</summary>
		private const float Delay = 0.35f;

		private const float FadeTime = 0.25f;

		private NSSong wanted;
		private float wantedSince;
		private NSSong playing;
		private NSSong failed;
		private long loadedSheet;
		private bool loading;
		private CancellationTokenSource cts;

		public static bool On
		{
			get => PlayerPrefs.GetInt(PrefOn, 1) != 0;
			set
			{
				PlayerPrefs.SetInt(PrefOn, value ? 1 : 0);
				PlayerPrefs.Save();
			}
		}

		/// <summary>The song heard now, or null.</summary>
		public NSSong Playing => playing;

		/// <summary>Every frame: the song to be heard, or null for silence.</summary>
		public void Tick(NSSong song)
		{
			if (song != wanted)
			{
				wanted = song;
				wantedSince = Time.unscaledTime;
				failed = null;
				cts?.Cancel();
				Stop(true);
			}
			if (wanted == null || loading || playing == wanted || failed == wanted || Time.unscaledTime - wantedSince < Delay) return;
			PlayAsync(wanted).Forget();
		}

		/// <summary>Silence at once and the sound freed, before the game's live takes over.</summary>
		public void Close()
		{
			wanted = null;
			cts?.Cancel();
			Stop(false);
			if (!loading) Unload();
		}

		private void Stop(bool fade)
		{
			if (playing == null) return;
			playing = null;
			if (SingletonBehaviour<SoundManager>.ExistsInstance()) SingletonBehaviour<SoundManager>.Instance.StopAll(SoundCategory.Bgm, fade, FadeTime);
		}

		private void Unload()
		{
			if (loadedSheet == 0L) return;
			if (SingletonBehaviour<SoundManager>.ExistsInstance()) SingletonBehaviour<SoundManager>.Instance.UnloadCueSheet(loadedSheet);
			loadedSheet = 0L;
		}

		private async UniTaskVoid PlayAsync(NSSong song)
		{
			loading = true;
			cts?.Dispose();
			cts = new CancellationTokenSource();
			CancellationToken ct = cts.Token;
			try
			{
				long id = song.Master.JingleSoundID;
				MasterSound sound = id > 0L ? SingletonBase<MasterLoader>.Instance.GetSound(id) : null;
				if (sound == null)
				{
					failed = song;
					return;
				}
				string address = App.Live.LiveSoundCueSheetLoader.GetCueSheetAddressFromSoundId(id);
				if (ReNotesHttp.Offline && ReNotesCdn.Missing(ReNotesCdn.FilesFor(new[] { address })).Count > 0)
				{
					failed = song;
					return;
				}
				await ReNotesCdn.PrepareAsync(new[] { address }, null, ct);
				if (wanted != song) return;
				Unload(); // the song before
				SoundManager sounds = SingletonBehaviour<SoundManager>.Instance;
				if (!await sounds.TryLoadCueSheetAsync(sound.SoundCueSheetID, CancellationToken.None))
				{
					failed = song;
					return;
				}
				loadedSheet = sound.SoundCueSheetID;
				if (wanted != song) return;
				sounds.PlayBgm(id);
				playing = song;
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception ex)
			{
				Debug.LogWarning($"[NotesSL] preview {song.Id}: {ex.Message}");
				failed = song;
			}
			finally
			{
				loading = false;
				if (wanted == null) Unload();
			}
		}
	}
}

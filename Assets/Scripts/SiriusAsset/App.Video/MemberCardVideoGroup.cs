using System;
using System.Collections.Generic;
using System.Threading;
using App.Master;
using CriWare.Assets;
using CriWare.CriMana;
using Cysharp.Threading.Tasks;
using Fwk.Resource;
using Fwk.Video;
using UnityEngine;

namespace App.Video
{
	internal sealed class MemberCardVideoGroup
	{
		private readonly MemberCardVideoPart[] _parts;

		private readonly List<MemberCardVideoPartEntry> _entries = new List<MemberCardVideoPartEntry>();

		private VideoSource _source;

		private bool _playStarted;

		private IUserPlaybackClock _playbackClock;

		public bool LoadSucceeded { get; private set; }

		public MemberCardVideoPart FirstPart => _parts[0];

		public float AspectRatio
		{
			get
			{
				List<MemberCardVideoPartEntry> entries = _entries;
				if (entries.Count >= 1)
				{
					MemberCardVideoPartEntry memberCardVideoPartEntry = entries[0];
					float x = memberCardVideoPartEntry.DisplaySize.x;
					float y = memberCardVideoPartEntry.DisplaySize.y;
					return (!(y > 0f)) ? 0f : (x / y);
				}
				return 0f;
			}
		}

		public Material Material => _source?.Material;

		public uint CntConcatenatedMovie
		{
			get
			{
				VideoSource source = _source;
				if (source == null)
				{
					return 0u;
				}
				return source.GetFrameInfo()?.cntConcatenatedMovie ?? 0;
			}
		}

		public MemberCardVideoGroup(IReadOnlyList<MemberCardVideoPart> parts)
		{
			if (parts != null)
			{
				if (parts.Count == 0)
				{
					throw new ArgumentException("パートが空です", "parts");
				}
				_parts = new MemberCardVideoPart[parts.Count];
				long num = 0L;
				int num2 = 0;
				while (num < parts.Count)
				{
					_parts[(nint)num] = parts[num2];
					num++;
					num2++;
				}
				return;
			}
			throw new ArgumentException("パートが空です", "parts");
		}

		public double GetPartDuration(MemberCardVideoPart part)
		{
			List<MemberCardVideoPartEntry> entries = _entries;
			int num = 0;
			while (num < entries.Count)
			{
				if (entries[num].Part != part)
				{
					entries = _entries;
					num++;
					continue;
				}
				return _entries[num].DurationSeconds;
			}
			return 0.0;
		}

		public Vector2 GetPartDisplaySize(MemberCardVideoPart part)
		{
			List<MemberCardVideoPartEntry> entries = _entries;
			int num = 0;
			float x;
			float y;
			while (true)
			{
				if (num < entries.Count)
				{
					if (entries[num].Part != part)
					{
						entries = _entries;
						num++;
						continue;
					}
					MemberCardVideoPartEntry memberCardVideoPartEntry = _entries[num];
					x = memberCardVideoPartEntry.DisplaySize.x;
					y = memberCardVideoPartEntry.DisplaySize.y;
					break;
				}
				x = Vector2.zero.x;
				y = Vector2.zero.y;
				break;
			}
			return new Vector2
			{
				x = x,
				y = y
			};
		}

		public async UniTask LoadAsync(long memberCardId, CancellationToken cancellationToken)
		{
			LoadSucceeded = false;
			ReleaseEntries();
			UniTask<ResourceHandle<CriManaUsmAsset>>[] array = new UniTask<ResourceHandle<CriManaUsmAsset>>[_parts.Length];
			MemberCardVideoPart[] parts = _parts;
			for (long num = 0L; num < parts.Length; num++)
			{
				UniTask<ResourceHandle<CriManaUsmAsset>> uniTask = ResourceManager.LoadAsync<CriManaUsmAsset>(string.Format(MemberCardAssetPathFormat.MoviePartAddressFormat, memberCardId, _parts[(nint)num].ToFileName()), cancellationToken);
				if ((uint)num >= (uint)array.Length)
				{
					throw new IndexOutOfRangeException();
				}
				array[(nint)num] = uniTask;
				parts = _parts;
			}
			ResourceHandle<CriManaUsmAsset>[] array2 = await UniTask.WhenAll(array);
			cancellationToken.ThrowIfCancellationRequested();
			if (array2.Length >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					MemberCardVideoPart[] parts2 = _parts;
					if ((uint)num2 >= (uint)parts2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					_entries.Add(new MemberCardVideoPartEntry(handle: array2[(nint)num2], part: parts2[(nint)num2]));
					if (num2 + 1L >= array2.Length)
					{
						break;
					}
					num2++;
				}
			}
			List<MemberCardVideoPartEntry> entries = _entries;
			int num3 = 0;
			while (num3 < entries.Count)
			{
				if (entries[num3].IsValid)
				{
					entries = _entries;
					num3++;
					continue;
				}
				Debug.LogError($"[MemberCardVideoGroup] パート {_entries[num3].Part} のアセット/動画情報を取得できませんでした (member={memberCardId})");
				ReleaseEntries();
				return;
			}
			LoadSucceeded = true;
		}

		public async UniTask<bool> PrepareAsync(string overrideShaderName, CancellationToken cancellationToken)
		{
			bool result;
			if (LoadSucceeded)
			{
				List<MemberCardVideoPartEntry> entries = _entries;
				if (entries.Count != 0)
				{
					MemberCardVideoPartEntry memberCardVideoPartEntry = entries[0];
					List<MemberCardVideoPartEntry> entries2 = _entries;
					int num = 0;
					uint num2 = 0u;
					while (num < entries2.Count)
					{
						if (entries2[num].MaxChunkSize > num2)
						{
							num2 = _entries[num].MaxChunkSize;
						}
						entries2 = _entries;
						num++;
					}
					_playStarted = false;
					_source = VideoSource.CreateVideoSource(memberCardVideoPartEntry.Asset, 0f, uiRenderMode: true, overrideShaderName, advancedAudioMode: false, Player.TimerType.User, num2, 10);
					List<MemberCardVideoPartEntry> entries3 = _entries;
					int num3 = 1;
					int count;
					while (true)
					{
						count = entries3.Count;
						if (num3 >= count)
						{
							break;
						}
						MemberCardVideoPart part = entries3[num3].Part;
						List<MemberCardVideoPartEntry> entries4 = _entries;
						_source.AppendAsset(entries4[num3].Asset, (part != MemberCardVideoPart.Live2DLoop) ? Player.SetMode.Append : Player.SetMode.AppendRepeatedly);
						entries3 = _entries;
						num3++;
					}
					_source.SetLoop(count == 1 && memberCardVideoPartEntry.Part == MemberCardVideoPart.Live2DLoop);
					_source.SetAudioBaseConcatenation(enabled: false);
					_source.Prepare();
					await UniTask.WaitUntil(() =>
					{
						VideoSource source2 = _source;
						return source2 == null || source2.IsReady() || _source.IsError();
					}, PlayerLoopTiming.Update, cancellationToken);
					VideoSource source = _source;
					if (source != null)
					{
						result = !source.IsError();
						return result;
					}
				}
			}
			result = false;
			return result;
		}

		public void OnUpdate()
		{
			if (!_playStarted)
			{
				VideoSource source = _source;
				if (source != null && source.IsReady())
				{
					return;
				}
			}
			_source?.OnUpdate();
		}

		public void SetPlaybackClock(IUserPlaybackClock playbackClock)
		{
			_playbackClock = playbackClock;
			_source?.SetUserPlaybackClock(_playbackClock);
		}

		public void Play()
		{
			VideoSource source = _source;
			if (source != null && !_playStarted)
			{
				_playStarted = true;
				source.Play();
			}
		}

		public void SetPaused(bool paused)
		{
			VideoSource source = _source;
			if (paused)
			{
				source?.Pause();
			}
			else
			{
				source?.Resume();
			}
		}

		public bool IsPlayFinished()
		{
			return _source?.IsPlayFinished() ?? false;
		}

		public bool IsError()
		{
			return _source?.IsError() ?? false;
		}

		public void Dispose()
		{
			_playbackClock = null;
			VideoSource source = _source;
			_playStarted = false;
			if (source != null)
			{
				source.Stop();
				_source.Kill();
				_source = null;
			}
			ReleaseEntries();
			LoadSucceeded = false;
		}

		private void ReleaseEntries()
		{
			List<MemberCardVideoPartEntry> entries = _entries;
			for (int num = 0; num < entries.Count; num++)
			{
				entries[num].Dispose();
				entries = _entries;
			}
			entries.Clear();
		}
	}
}

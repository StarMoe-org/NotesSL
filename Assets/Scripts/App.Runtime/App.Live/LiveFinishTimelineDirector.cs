using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using LiveLogger;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using ZLinq;
using ZLinq.Linq;

namespace App.Live
{
	[RequireComponent(typeof(PlayableDirector))]
	public class LiveFinishTimelineDirector : MonoBehaviour
	{
		[SerializeField]
		private PlayableDirector _director;

		private TimelineAsset _timelineAsset;

		private string _assetKey;

		public void Initialize(TimelineAsset timelineAsset, Animator laneEffectAnimator, Animator liveGameViewAnimator, string assetKey)
		{
			_timelineAsset = null;
			_assetKey = assetKey;
			_director.playableAsset = null;
			if (!(timelineAsset == null) && !(laneEffectAnimator == null))
			{
				_director.playableAsset = timelineAsset;
				if (TryBindTimelineTracks(timelineAsset, laneEffectAnimator, liveGameViewAnimator))
				{
					_timelineAsset = timelineAsset;
				}
				else
				{
					_director.playableAsset = null;
				}
			}
		}

		public async UniTask<bool> PlayAsync(CancellationToken ct)
		{
			bool result;
			if (!(_timelineAsset == null))
			{
				double duration = _director.duration;
				if (!(duration <= 0.0))
				{
					_director.time = 0.0;
					_director.Play();
					_director.Evaluate();
					try
					{
						await UniTask.WaitWhile(() => _director.state == PlayState.Playing && _director.time < duration, PlayerLoopTiming.Update, ct);
					}
					catch (Exception ex)
					{
						if (ex is OperationCanceledException)
						{
							StopIfAlive();
							throw;
						}
						throw ex;
					}
					result = _director.time >= duration;
					return result;
				}
			}
			result = true;
			return result;
		}

		public void StopAndReset()
		{
			if (!(_timelineAsset == null))
			{
				StopIfAlive();
			}
		}

		private void StopIfAlive()
		{
			if (!(_director == null))
			{
				_director.Stop();
			}
		}

		private bool TryBindTimelineTracks(TimelineAsset asset, Animator laneEffectAnimator, Animator liveGameViewAnimator)
		{
			ValueEnumerable<FromEnumerable<TrackAsset>, TrackAsset> valueEnumerable = asset.GetOutputTracks().AsValueEnumerable();
			ValueEnumerator<FromEnumerable<TrackAsset>, TrackAsset> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			FromEnumerable<TrackAsset> enumerator2 = valueEnumerable.Enumerator;
			bool flag = false;
			List<string> list = null;
			try
			{
				TrackAsset current;
				while (enumerator2.TryGetNext(out current))
				{
					if (current is null || !(current is AnimationTrack))
					{
						continue;
					}
					AnimationTrack animationTrack = current as AnimationTrack;
					string text = animationTrack.name;
					Animator animator = ((!(text == "LiveGameLaneEffect")) ? ((!(text == "LiveGameViewTrack")) ? null : liveGameViewAnimator) : laneEffectAnimator);
					if (!(animator == null))
					{
						_director.SetGenericBinding(animationTrack, animator);
						flag = true;
						continue;
					}
					if (list == null)
					{
						list = new List<string>();
					}
					list.Add(animationTrack.name);
				}
			}
			finally
			{
				enumerator2.Dispose();
			}
			if (flag)
			{
				return true;
			}
			LiveLog.LogError("終了演出 Timeline にバインドできるトラックがありません: " + _assetKey, LiveCategory.Other, throwException: false);
			return false;
		}
	}
}

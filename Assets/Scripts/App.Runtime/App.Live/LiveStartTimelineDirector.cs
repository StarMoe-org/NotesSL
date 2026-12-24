using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Live;
using LiveLogger;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using ZLinq;
using ZLinq.Linq;

namespace App.Live
{
	public class LiveStartTimelineDirector : MonoBehaviour
	{
		[SerializeField]
		private Animator _uiLiveStartCanvasAnimator;

		[SerializeField]
		private Animator _liveGameViewAnimator;

		[SerializeField]
		private Animator _liveBackgroundViewAnimator;

		[SerializeField]
		private Animator _liveCameras;

		[SerializeField]
		private Animator _movingLightAnimator;

		[SerializeField]
		private Animator _lightWeightBackgroundStageAnimator;

		private PlayableDirector _director;

		private Action _onPlayLiveStartCharacterVoice;

		private LivePlayableTimeline _livePlayableTimeline;

		public Animator LaneInEffectAnimator
		{
			get
			{
				if (!(_livePlayableTimeline != null))
				{
					return null;
				}
				return _livePlayableTimeline.LaneInEffectAnimator;
			}
		}

		public Animator LiveGameViewAnimator => _liveGameViewAnimator;

		public void Initialize(GameObject timelineObject)
		{
			UnsubscribePlayVoice();
			_onPlayLiveStartCharacterVoice = null;
			_livePlayableTimeline = null;
			_director = null;
			if (timelineObject == null)
			{
				return;
			}
			LivePlayableTimeline component = timelineObject.GetComponent<LivePlayableTimeline>();
			string text;
			string text2;
			if (component == null)
			{
				text = timelineObject.name;
				text2 = "LivePlayableTimeline がありません: ";
			}
			else
			{
				PlayableDirector playableDirector = component.PlayableDirector;
				if (!(playableDirector == null))
				{
					PlayableAsset playableAsset = playableDirector.playableAsset;
					if (playableAsset is null)
					{
						text = timelineObject.name;
						text2 = "開始演出 Timeline の構成が不正です: ";
					}
					else
					{
						if (playableAsset is TimelineAsset)
						{
							TimelineAsset asset = playableAsset as TimelineAsset;
							timelineObject.transform.SetParent(transform, worldPositionStays: false);
							timelineObject.SetActiveFast(active: true);
							_livePlayableTimeline = component;
							_livePlayableTimeline.OnPlayVoice += OnPlayLiveStartCharacterVoice;
							_director = playableDirector;
							BindTimelineTrack(asset);
							ApplyInitialFrame();
							return;
						}
						text = timelineObject.name;
						text2 = "開始演出 Timeline の構成が不正です: ";
					}
				}
				else
				{
					text = timelineObject.name;
					text2 = "開始演出 Timeline の構成が不正です: ";
				}
			}
			LiveLog.LogError(text2 + text, LiveCategory.Other, throwException: false);
		}

		public void ApplyInitialFrame()
		{
			if (!(_director == null))
			{
				_director.time = 0.0;
				_director.Evaluate();
			}
		}

		private void BindTimelineTrack(TimelineAsset asset)
		{
			ValueEnumerable<FromEnumerable<TrackAsset>, TrackAsset> valueEnumerable = asset.GetOutputTracks().AsValueEnumerable();
			ValueEnumerator<FromEnumerable<TrackAsset>, TrackAsset> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using FromEnumerable<TrackAsset> fromEnumerable = valueEnumerable.Enumerator;
			TrackAsset current;
			while (fromEnumerable.TryGetNext(out current))
			{
				if (current is null)
				{
					continue;
				}
				if (current is SignalTrack)
				{
					SignalTrack key = current as SignalTrack;
					SignalReceiver signalReceiver = _livePlayableTimeline.SignalReceiver;
					if (signalReceiver == null)
					{
						LiveLog.LogError("SignalReceiver が配線されていません: " + _livePlayableTimeline.name, LiveCategory.Other, throwException: false);
					}
					else
					{
						_director.SetGenericBinding(key, signalReceiver);
					}
					continue;
				}
				if (!(current is AnimationTrack))
				{
					continue;
				}
				AnimationTrack animationTrack = current as AnimationTrack;
				string text = animationTrack.name;
				uint num = _003CPrivateImplementationDetails_003E.ComputeStringHash(text);
				Animator animator;
				if (num < 1309859059)
				{
					if (num != 678933919)
					{
						if (num != 1067295896)
						{
							if (num != 1309859058 || !(text == "LightWeightBackgroundStageTrack"))
							{
								animator = null;
								goto IL_0480;
							}
							animator = _lightWeightBackgroundStageAnimator;
						}
						else
						{
							if (!(text == "MovingLightTrack"))
							{
								animator = null;
								goto IL_0480;
							}
							animator = _movingLightAnimator;
						}
					}
					else
					{
						if (!(text == "LiveGameViewTrack"))
						{
							animator = null;
							goto IL_0480;
						}
						animator = _liveGameViewAnimator;
					}
				}
				else if (num <= 2644037702u)
				{
					if (num != 2455786026u)
					{
						if (num != 2644037702u || !(text == "UILiveStartCanvasTrack"))
						{
							animator = null;
							goto IL_0480;
						}
						animator = _uiLiveStartCanvasAnimator;
					}
					else
					{
						if (!(text == "LiveGameLaneEffect"))
						{
							animator = null;
							goto IL_0480;
						}
						animator = _livePlayableTimeline.LaneInEffectAnimator;
					}
				}
				else if (num != 3662493472u)
				{
					if (num != 3966113173u || !(text == "LiveBackgroundViewTrack"))
					{
						animator = null;
						goto IL_0480;
					}
					animator = _liveBackgroundViewAnimator;
				}
				else
				{
					if (!(text == "LiveCamerasTrack"))
					{
						animator = null;
						goto IL_0480;
					}
					animator = _liveCameras;
				}
				IL_0480:
				if (animator != null)
				{
					_director.SetGenericBinding(animationTrack, animator);
				}
			}
		}

		public async UniTask Play(Action onPlayLiveStartCharacterVoice, CancellationToken ct)
		{
			if (!(_director == null))
			{
				_livePlayableTimeline.gameObject.SetActiveFast(active: true);
				_onPlayLiveStartCharacterVoice = onPlayLiveStartCharacterVoice;
				_director.time = 0.0;
				_director.Play();
				_director.Evaluate();
				while (_director.state == PlayState.Playing && _director.time < _director.duration)
				{
					await UniTask.Yield(ct);
				}
				_director.Stop();
			}
		}

		private void OnPlayLiveStartCharacterVoice()
		{
			_onPlayLiveStartCharacterVoice?.Invoke();
		}

		private void UnsubscribePlayVoice()
		{
			if (_livePlayableTimeline != null)
			{
				_livePlayableTimeline.OnPlayVoice -= OnPlayLiveStartCharacterVoice;
			}
		}

		private void OnDestroy()
		{
			UnsubscribePlayVoice();
		}
	}
}

using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using ZLinq;
using ZLinq.Linq;

namespace App.Live.Background
{
	[RequireComponent(typeof(PlayableDirector))]
	public class LiveBackgroundTimelineDirector : MonoBehaviour, INotificationReceiver
	{
		[SerializeField]
		private PlayableDirector _playableDirector;

		[SerializeField]
		private CharacterCameraBinder[] _characterCameraBinders;

		[SerializeField]
		private List<CinemachineTrack> _cinemachineTracks = new List<CinemachineTrack>();

		[SerializeField]
		private List<CinemachineVirtualCameraBase> _currentTimelineVirtualCameras = new List<CinemachineVirtualCameraBase>();

		[SerializeField]
		private float _weight;

		[SerializeField]
		private bool _isManualUpdate = true;

		private TimelineAsset _currentTimelineAsset;

		private ICameraOverrideStack _blendMixer;

		public void Initialize()
		{
			PlayableAsset playableAsset = _playableDirector.playableAsset;
			_currentTimelineAsset = ((playableAsset is null) ? null : (playableAsset as TimelineAsset));
			if (_isManualUpdate)
			{
				_playableDirector.timeUpdateMode = DirectorUpdateMode.Manual;
			}
			ResetTime();
			CacheTimelineVirtualCameras();
		}

		public void ResetTime()
		{
			_playableDirector.time = 0.0;
		}

		private void CacheTimelineVirtualCameras()
		{
			IEnumerable<TrackAsset> outputTracks = _currentTimelineAsset.GetOutputTracks();
			_currentTimelineVirtualCameras.Clear();
			_cinemachineTracks.Clear();
			ValueEnumerable<FromEnumerable<TrackAsset>, TrackAsset> valueEnumerable = outputTracks.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<TrackAsset>, TrackAsset> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using FromEnumerable<TrackAsset> fromEnumerable = valueEnumerable.Enumerator;
			TrackAsset current;
			while (fromEnumerable.TryGetNext(out current))
			{
				if (current is null || !(current is CinemachineTrack))
				{
					continue;
				}
				CinemachineTrack cinemachineTrack = current as CinemachineTrack;
				_cinemachineTracks.Add(cinemachineTrack);
				ValueEnumerable<FromEnumerable<TimelineClip>, TimelineClip> valueEnumerable2 = cinemachineTrack.GetClips().AsValueEnumerable();
				ValueEnumerator<FromEnumerable<TimelineClip>, TimelineClip> enumerator2 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable2);
				using FromEnumerable<TimelineClip> fromEnumerable2 = valueEnumerable2.Enumerator;
				TimelineClip current2;
				while (fromEnumerable2.TryGetNext(out current2))
				{
					Object asset = current2.asset;
					CinemachineShot cinemachineShot = ((asset is null) ? null : (asset as CinemachineShot));
					if (!(cinemachineShot == null))
					{
						Object referenceValue = _playableDirector.GetReferenceValue(cinemachineShot.VirtualCamera.exposedName, out var idValid);
						CinemachineVirtualCameraBase item = ((referenceValue is null || !(referenceValue is CinemachineVirtualCameraBase)) ? null : (referenceValue as CinemachineVirtualCameraBase));
						if (idValid)
						{
							_currentTimelineVirtualCameras.Add(item);
						}
					}
				}
			}
		}

		public void SetMainCamera(CinemachineBrain cinemaChineBrain)
		{
			foreach (CinemachineTrack cinemachineTrack in _cinemachineTracks)
			{
				_playableDirector.SetGenericBinding(cinemachineTrack, cinemaChineBrain);
			}
			_blendMixer = cinemaChineBrain;
		}

		public void SetCharacterAnchors(int characterIndex, ICharacterCameraAnchors anchors)
		{
			CharacterCameraBinder[] characterCameraBinders = _characterCameraBinders;
			if (characterCameraBinders.Length > characterIndex)
			{
				characterCameraBinders[characterIndex].Bind(anchors);
			}
		}

		public void ManualUpdate(float time)
		{
			_playableDirector.time = time;
			_playableDirector.Evaluate();
		}

		public void OnNotify(Playable origin, INotification notification, object context)
		{
		}
	}
}

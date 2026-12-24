using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Live
{
	public sealed class LivePlayableTimeline : MonoBehaviour
	{
		[SerializeField]
		private PlayableDirector _playableDirector;

		[SerializeField]
		private Animator _laneInEffectAnimator;

		[SerializeField]
		private SignalReceiver _signalReceiver;

		public PlayableDirector PlayableDirector => _playableDirector;

		public Animator LaneInEffectAnimator => _laneInEffectAnimator;

		public SignalReceiver SignalReceiver => _signalReceiver;

		public event Action OnPlayVoice;

		public void NotifyPlayVoice()
		{
			this.OnPlayVoice?.Invoke();
		}
	}
}

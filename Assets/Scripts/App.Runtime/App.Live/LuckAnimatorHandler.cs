using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace App.Live
{
	public sealed class LuckAnimatorHandler : MonoBehaviour
	{
		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private AnimationClip _idleClip;

		[SerializeField]
		private AnimationClip[] _clips;

		[SerializeField]
		private AnimationClip[] _shakeClips;

		private PlayableGraph _playableGraph;

		private readonly float _defaultPlaySpeed = 1f;

		private float _playSpeed = 1f;

		public bool IsDone
		{
			get
			{
				if (_playableGraph.IsValid())
				{
					return _playableGraph.IsDone();
				}
				return false;
			}
		}

		public void OnDestroy()
		{
			ClearPlayableGraph();
		}

		public void ClearPlayableGraph()
		{
			if (_playableGraph.IsValid())
			{
				_playableGraph.Destroy();
				_playableGraph = default;
			}
		}

		[Button(null, EButtonEnableMode.Always)]
		public void Initialize()
		{
			_playableGraph = default;
			Idle();
		}

		public void ManualUpdate(float deltaTime)
		{
			float playSpeed = _playSpeed;
			_playableGraph.Evaluate(playSpeed * deltaTime);
		}

		public void Play(int index)
		{
			ClearPlayableGraph();
			AnimationClip[] clips = _clips;
			Animator animator = _animator;
			AnimationClip animationClip = clips[index];
			AnimationClipPlayable playable = AnimationPlayableUtilities.PlayClip(animator, animationClip, out _playableGraph);
			_playableGraph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
			_playSpeed = _defaultPlaySpeed;
			playable.SetTime(0.0);
			playable.SetDuration(animationClip.length);
			playable.SetDone(value: false);
		}

		public void PlayShake(int index)
		{
			ClearPlayableGraph();
			AnimationClipPlayable playable = AnimationPlayableUtilities.PlayClip(_animator, _shakeClips[index], out _playableGraph);
			_playableGraph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
			_playSpeed = _defaultPlaySpeed;
			playable.SetTime(0.0);
			playable.SetDone(value: false);
		}

		public void ChangeSpeed(float speed)
		{
			_playSpeed = speed;
		}

		public void Idle()
		{
			ClearPlayableGraph();
			AnimationClipPlayable playable = AnimationPlayableUtilities.PlayClip(_animator, _idleClip, out _playableGraph);
			playable.SetTime(0.0);
			playable.SetDone(value: true);
		}
	}
}

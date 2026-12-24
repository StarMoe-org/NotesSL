using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace App
{
	public class AnimationPlayer : MonoBehaviour
	{
		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private AnimationClip[] _clips;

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

		private void Reset()
		{
			_animator = GetComponent<Animator>();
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
			ClearPlayableGraph();
			_playableGraph = default;
		}

		public void ManualUpdate(float deltaTime)
		{
			if (_playableGraph.IsValid())
			{
				float playSpeed = _playSpeed;
				_playableGraph.Evaluate(playSpeed * deltaTime);
			}
		}

		public void Play(int index = 0)
		{
			PlayInternal(index);
		}

		public void PlayLoop(int index = 0, int loopCount = 0)
		{
			PlayInternal(index, loopCount);
		}

		private void PlayInternal(int index, int loopCount = 1)
		{
			ClearPlayableGraph();
			AnimationClip[] clips = _clips;
			Animator animator = _animator;
			AnimationClip animationClip = clips[index];
			AnimationClipPlayable playable = AnimationPlayableUtilities.PlayClip(animator, animationClip, out _playableGraph);
			_playableGraph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
			_playSpeed = _defaultPlaySpeed;
			double value = ((loopCount < 1) ? double.MaxValue : ((double)(animationClip.length * (float)loopCount)));
			playable.SetTime(0.0);
			playable.SetDuration(value);
			playable.SetDone(value: false);
			_playableGraph.Evaluate();
		}
	}
}

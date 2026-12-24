using Fwk.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace App.Live.View
{
	public class LoopAnimationTimeSync : MonoBehaviour, ILivePausable
	{
		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private AnimationClip _loopAnim;

		[SerializeField]
		private bool _isPlayAuto = true;

		private static PlayableGraph _playableGraph;

		private static AnimationClipPlayable _basePlayable;

		private AnimationPlayableOutput _animationPlayableOutput;

		private AnimationClipPlayable _clipPlayable;

		private bool _hasOverriddenResources;

		private static readonly ReferenceCounter _referenceCounter = new ReferenceCounter();

		private static float _playSpeed = 1f;

		public static void SetGlobalPlaySpeed(float speed)
		{
			AnimationClipPlayable basePlayable = _basePlayable;
			_playSpeed = speed;
			if (basePlayable.IsValid())
			{
				_basePlayable.SetSpeed(speed);
			}
		}

		public void OnEnable()
		{
			if (_hasOverriddenResources)
			{
				if (_referenceCounter.Decrement())
				{
					if (!_playableGraph.IsValid())
					{
						_hasOverriddenResources = false;
					}
					else
					{
						_playableGraph.Destroy();
						_hasOverriddenResources = false;
					}
				}
				else
				{
					_hasOverriddenResources = false;
				}
			}
			if (!_playableGraph.IsValid())
			{
				_playableGraph = PlayableGraph.Create("test");
				_playableGraph.SetTimeUpdateMode(DirectorUpdateMode.UnscaledGameTime);
				_playableGraph.Play();
			}
			CleanupPlayableResources();
			_clipPlayable = AnimationClipPlayable.Create(_playableGraph, _loopAnim);
			double value;
			if (_basePlayable.IsValid())
			{
				value = _basePlayable.GetTime();
			}
			else
			{
				_basePlayable = _clipPlayable;
				value = 0.0;
			}
			_clipPlayable.SetTime(value);
			_clipPlayable.SetDuration(3.4028234663852886E+38);
			_clipPlayable.SetSpeed(_playSpeed);
			_clipPlayable.SetDone(value: false);
			_clipPlayable.Play();
			AnimationPlayableOutput animationPlayableOutput = AnimationPlayableOutput.Create(_playableGraph, "Animation", _animator);
			AnimationClipPlayable clipPlayable = _clipPlayable;
			_animationPlayableOutput = animationPlayableOutput;
			animationPlayableOutput.SetSourcePlayable(clipPlayable);
			_animator.runtimeAnimatorController = null;
			_referenceCounter.Increment();
		}

		public void Pause()
		{
			if (_clipPlayable.IsValid())
			{
				_clipPlayable.SetSpeed(0.0);
			}
		}

		public void Resume()
		{
			if (_clipPlayable.IsValid())
			{
				_clipPlayable.SetSpeed(_playSpeed);
			}
		}

		public void OverrideLoopAnimation(AnimationClip clip)
		{
			if (!(clip == null) && !(clip == _loopAnim))
			{
				_loopAnim = clip;
				if (!_playableGraph.IsValid())
				{
					_playableGraph = PlayableGraph.Create("test");
					_playableGraph.SetTimeUpdateMode(DirectorUpdateMode.UnscaledGameTime);
					_playableGraph.Play();
				}
				double value;
				if (!_clipPlayable.IsValid())
				{
					value = 0.0;
				}
				else if (_basePlayable.IsValid())
				{
					value = _basePlayable.GetTime();
					_clipPlayable.Destroy();
				}
				else
				{
					value = _clipPlayable.GetTime();
					_clipPlayable.Destroy();
				}
				(_clipPlayable = AnimationClipPlayable.Create(_playableGraph, _loopAnim)).SetTime(value);
				_clipPlayable.SetDuration(3.4028234663852886E+38);
				PlayableExtensions.SetSpeed(playable: _clipPlayable, value: _playSpeed);
				_clipPlayable.SetDone(value: false);
				_clipPlayable.Play();
				if (!_basePlayable.IsValid())
				{
					_basePlayable = _clipPlayable;
				}
				CleanupOutput();
				AnimationPlayableOutput animationPlayableOutput = AnimationPlayableOutput.Create(_playableGraph, "Animation", _animator);
				AnimationClipPlayable clipPlayable = _clipPlayable;
				_animationPlayableOutput = animationPlayableOutput;
				animationPlayableOutput.SetSourcePlayable(clipPlayable);
				if (!_hasOverriddenResources)
				{
					_referenceCounter.Increment();
					_hasOverriddenResources = true;
				}
			}
		}

		private void CleanupPlayableResources()
		{
			CleanupOutput();
			if (_clipPlayable.IsValid())
			{
				_clipPlayable.Destroy();
			}
		}

		private void CleanupOutput()
		{
			if (_playableGraph.IsValid() && _animationPlayableOutput.IsOutputValid())
			{
				_playableGraph.DestroyOutput(_animationPlayableOutput);
			}
		}

		private void OnDisable()
		{
			CleanupPlayableResources();
			if (_referenceCounter.Decrement() && _playableGraph.IsValid())
			{
				_playableGraph.Destroy();
			}
		}

		private void OnDestroy()
		{
			if (!_hasOverriddenResources)
			{
				return;
			}
			CleanupPlayableResources();
			if (_referenceCounter.Decrement())
			{
				if (!_playableGraph.IsValid())
				{
					_hasOverriddenResources = false;
					return;
				}
				_playableGraph.Destroy();
				_hasOverriddenResources = false;
			}
			else
			{
				_hasOverriddenResources = false;
			}
		}
	}
}

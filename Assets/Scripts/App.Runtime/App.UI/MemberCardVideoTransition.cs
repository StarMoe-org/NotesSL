using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace App.UI
{
	public sealed class MemberCardVideoTransition : IDisposable
	{
		private readonly Animator _animator;

		private readonly float _clipLength;

		private readonly float _leadSeconds;

		private PlayableGraph _graph;

		private AnimationClipPlayable _clipPlayable;

		private double _startSeconds;

		private bool _scheduled;

		public MemberCardVideoTransition(Animator animator, AnimationClip clip)
		{
			_animator = animator;
			_clipLength = clip.length;
			_leadSeconds = GetLeadSeconds(clip);
			BuildGraph(clip);
			Reset();
		}

		public void Schedule(double handoffSeconds)
		{
			float leadSeconds = _leadSeconds;
			_scheduled = true;
			_startSeconds = handoffSeconds - (double)leadSeconds;
		}

		public void Tick(double playbackClockSeconds)
		{
			if (!_scheduled)
			{
				return;
			}
			double startSeconds = _startSeconds;
			if (!(playbackClockSeconds - startSeconds < 0.0))
			{
				if (!(playbackClockSeconds - startSeconds >= (double)_clipLength))
				{
					EvaluateAt(playbackClockSeconds - startSeconds);
				}
				else
				{
					Reset();
				}
			}
		}

		public void Reset()
		{
			_scheduled = false;
			EvaluateAt(0.0);
		}

		public void Dispose()
		{
			if (_graph.IsValid())
			{
				_graph.Destroy();
			}
		}

		private void BuildGraph(AnimationClip clip)
		{
			_animator.runtimeAnimatorController = null;
			_clipPlayable = AnimationPlayableUtilities.PlayClip(_animator, clip, out _graph);
			_graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
			PlayableExtensions.SetDuration(playable: _clipPlayable, value: _clipLength);
			_clipPlayable.SetDone(value: false);
		}

		private float GetLeadSeconds(AnimationClip clip)
		{
			AnimationEvent[] events = clip.events;
			if (events.Length != 0)
			{
				return events[0].time;
			}
			Debug.LogWarning("遷移演出のクリップ(" + clip.name + ")にイベントが無いため、尺の中央を隠し切る瞬間とみなします");
			return _clipLength * 0.5f;
		}

		private void EvaluateAt(double seconds)
		{
			if (_graph.IsValid())
			{
				_clipPlayable.SetTime(seconds);
				_graph.Evaluate();
			}
		}
	}
}

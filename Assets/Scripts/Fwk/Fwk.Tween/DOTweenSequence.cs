using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using UnityEngine;
using UnityEngine.Events;

namespace Fwk.Tween
{
	public class DOTweenSequence : ABSAnimationComponent
	{
		public enum DOTweenCommandType
		{
			TweenAnimation,
			CustomEvent,
			Wait
		}

		[Serializable]
		public class DOTweenCommand
		{
			[SerializeField]
			private DOTweenCommandType _commandType;

			[SerializeField]
			private float _duration;

			[SerializeField]
			private int _tweenIndex;

			[SerializeField]
			private ABSAnimationComponent _tweenAnimation;

			[SerializeField]
			private UnityEvent _tweenEvent;

			private ABSAnimationComponent[] _animations;

			public DOTweenCommandType CommandType => _commandType;

			public float Duration => _duration;

			public UnityEvent TweenEvent => _tweenEvent;

			public ABSAnimationComponent SelectedTweenAnimation
			{
				get
				{
					if (_tweenAnimation == null)
					{
						return null;
					}
					ABSAnimationComponent[] animations = Animations;
					int tweenIndex = _tweenIndex;
					if (tweenIndex < animations.Length)
					{
						return animations[tweenIndex];
					}
					return _tweenAnimation;
				}
			}

			public ABSAnimationComponent[] Animations
			{
				get
				{
					if (_tweenAnimation == null)
					{
						return null;
					}
					ABSAnimationComponent[] animations = _animations;
					if (animations != null)
					{
						return animations;
					}
					_animations = _tweenAnimation.gameObject.GetComponents<ABSAnimationComponent>();
					return _animations;
				}
			}
		}

		[SerializeField]
		private List<DOTweenCommand> _list = new List<DOTweenCommand>();

		[SerializeField]
		private string _id;

		[SerializeField]
		private bool _isAutoPlay;

		[SerializeField]
		private bool _isLoop;

		[SerializeField]
		private bool _killOnDisable = true;

		private Sequence _sequence;

		private float _currentTimeScale = 1f;

		private Action _onCompleted;

		private CancellationTokenSource _cancellationTokenSource;

		private void OnDestroy()
		{
			_onCompleted = null;
			DOKill();
		}

		private void OnEnable()
		{
			if (_isAutoPlay)
			{
				DORestart();
			}
		}

		private void OnDisable()
		{
			if (_killOnDisable)
			{
				DOKill();
			}
		}

		public void SetTimeScale(float timeScale)
		{
			Sequence sequence = _sequence;
			_currentTimeScale = ((timeScale <= 0f) ? 1f : timeScale);
			if (sequence != null)
			{
				sequence.timeScale = ((timeScale <= 0f) ? 1f : timeScale);
			}
		}

		private Sequence CreateSequence()
		{
			Sequence sequence = DOTween.Sequence();
			Sequence sequence2 = sequence.SetAutoKill(autoKillOnCompletion: false);
			List<DOTweenCommand> list = _list;
			int num = 0;
			float num2 = 0f;
			while (num < list.Count)
			{
				if (!(list[num].SelectedTweenAnimation == this))
				{
					DG.Tweening.Tween t;
					DG.Tweening.Tween tween;
					Sequence sequence4;
					switch (_list[num].CommandType)
					{
					case DOTweenCommandType.TweenAnimation:
					{
						ABSAnimationComponent selectedTweenAnimation = _list[num].SelectedTweenAnimation;
						if (selectedTweenAnimation is not null)
						{
							bool flag = selectedTweenAnimation is DOTweenPath;
							if (flag && flag)
							{
								goto IL_02ba;
							}
						}
						ABSAnimationComponent selectedTweenAnimation2 = _list[num].SelectedTweenAnimation;
						if (selectedTweenAnimation2 is not null && selectedTweenAnimation2 is DOTweenSequence)
						{
							DOTweenSequence dOTweenSequence = selectedTweenAnimation2 as DOTweenSequence;
							t = ((DOTweenSequence)_list[num].SelectedTweenAnimation).CreateSequence();
							goto IL_033c;
						}
						((DOTweenAnimation)_list[num].SelectedTweenAnimation).CreateTween();
						goto IL_02ba;
					}
					case DOTweenCommandType.CustomEvent:
						{
							int index = num;
							Sequence sequence3 = sequence.InsertCallback(num2, () =>
							{
								_list[index].TweenEvent?.Invoke();
							});
							break;
						}
						IL_02ba:
						tween = _list[num].SelectedTweenAnimation.tween.SetAutoKill(autoKillOnCompletion: false);
						t = _list[num].SelectedTweenAnimation.tween;
						goto IL_033c;
						IL_033c:
						sequence4 = sequence.Insert(num2, t);
						break;
					}
					if (_list[num].Duration > 0f)
					{
						num2 += _list[num].Duration;
					}
				}
				list = _list;
				num++;
			}
			Sequence sequence5 = sequence.InsertCallback(num2, OnCompleted);
			sequence.timeScale = _currentTimeScale;
			return sequence;
		}

		private void OnCompleted()
		{
			_onCompleted?.Invoke();
			if (_isLoop)
			{
				_sequence.Restart();
			}
		}

		public async UniTask DOPlayAsync(CancellationToken token = default(CancellationToken))
		{
			DOKill();
			_sequence = CreateSequence();
			_sequence.Play();
			_cancellationTokenSource = new CancellationTokenSource();
			CancellationTokenSource linkedTokenSource = CancellationTokenSource.CreateLinkedTokenSource(token, _cancellationTokenSource.Token);
			Sequence sequence = _sequence;
			try
			{
				await UniTask.WaitWhile(sequence.IsPlaying, PlayerLoopTiming.Update, linkedTokenSource.Token);
			}
			finally
			{
				((IDisposable)linkedTokenSource)?.Dispose();
			}
		}

		public override void DORestart()
		{
			DOKill();
			_sequence = CreateSequence();
			_sequence.Restart();
		}

		public override void DORestart(bool fromHere)
		{
			DORestart();
		}

		public override void DOKill()
		{
			_sequence?.Kill();
			_sequence = null;
			foreach (DOTweenCommand item in _list)
			{
				if (item.Animations == null)
				{
					continue;
				}
				ABSAnimationComponent[] animations = item.Animations;
				if (animations.Length < 1)
				{
					continue;
				}
				long num = 0L;
				while (true)
				{
					animations[(nint)num]?.tween?.Kill();
					if (num + 1L >= animations.Length)
					{
						break;
					}
					num++;
				}
			}
			CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				CancellationTokenSource cancellationTokenSource2 = _cancellationTokenSource;
				if (cancellationTokenSource2 == null)
				{
					_cancellationTokenSource = null;
					return;
				}
				cancellationTokenSource2.Dispose();
			}
			_cancellationTokenSource = null;
		}
	}
}

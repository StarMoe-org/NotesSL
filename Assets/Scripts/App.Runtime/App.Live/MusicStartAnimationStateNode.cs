using System;
using System.Threading;
using App.Live.Presenter;
using App.LiveBase;
using Cysharp.Threading.Tasks;
using Fwk;
using UnityEngine;

namespace App.Live
{
	public class MusicStartAnimationStateNode : LiveStateNodeBase
	{
		private CancellationTokenSource _cts;

		public MusicStartAnimationStateNode(LiveStateProperty property)
			: base(property)
		{
		}

		public override void Enter(IFiniteStateMachine finiteStateMachine, IStateTransitionParam param)
		{
			LiveViewPresenter liveViewPresenter = _property.LiveViewPresenter;
			liveViewPresenter.HideUI();
			AsyncOperation asyncOperation = Resources.UnloadUnusedAssets();
			GC.Collect();
			_cts = new CancellationTokenSource();
			ExecMusicStartSequence(finiteStateMachine, _cts.Token).Forget();
			liveViewPresenter.PlayStartTimeline();
			PlayCheers().Forget();
		}

		public override void Update(IFiniteStateMachine finiteStateMachine, float deltaTime)
		{
			UpdateBackgroundOnly(deltaTime);
		}

		public override void LateUpdate(IFiniteStateMachine finiteStateMachine, float deltaTime)
		{
			_property.LiveViewPresenter.ManualLateUpdate(deltaTime);
		}

		public override void Dispose()
		{
			CancellationTokenSource cts = _cts;
			if (cts != null)
			{
				cts.Cancel();
				CancellationTokenSource cts2 = _cts;
				if (cts2 == null)
				{
					_cts = null;
					return;
				}
				cts2.Dispose();
			}
			_cts = null;
		}

		private async UniTask ExecMusicStartSequence(IFiniteStateMachine finiteStateMachine, CancellationToken ct)
		{
			LiveStateProperty property = _property;
			LiveSoundPlayer liveSoundPlayer = property.LiveSoundPlayer;
			await property.LiveViewPresenter.LiveStartSequenceAsync(liveSoundPlayer.PlayLiveStartVoice, ct);
			TransitionNextState(finiteStateMachine);
		}

		private void TransitionNextState(IFiniteStateMachine finiteStateMachine)
		{
			finiteStateMachine.ChangeState(typeof(SoloLiveStartStateNode));
		}

		private async UniTask PlayCheers()
		{
			await UniTask.Delay(TimeSpan.FromSeconds(1.0));
			_property.LiveSoundPlayer.PlayStartCheer();
		}
	}
}

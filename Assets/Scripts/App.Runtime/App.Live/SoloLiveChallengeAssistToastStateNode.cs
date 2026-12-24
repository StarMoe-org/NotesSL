using System;
using System.Threading;
using App.UI;
using Cysharp.Threading.Tasks;
using Fwk;
using Fwk.Generic;
using UnityEngine;

namespace App.Live
{
	public class SoloLiveChallengeAssistToastStateNode : LiveStateNodeBase
	{
		private IFiniteStateMachine _finiteStateMachine;

		private GameObject _blurBackdrop;

		private Texture2D _blurredTexture;

		private CancellationTokenSource _cts;

		private bool _isReady;

		public SoloLiveChallengeAssistToastStateNode(LiveStateProperty property)
			: base(property)
		{
		}

		public override void Enter(IFiniteStateMachine finiteStateMachine, IStateTransitionParam param)
		{
			_finiteStateMachine = finiteStateMachine;
			_isReady = false;
			_cts = new CancellationTokenSource();
			ShowToastAsync(_cts.Token).Forget();
		}

		public override void Exit(IFiniteStateMachine finiteStateMachine)
		{
			CancellationTokenSource cts = _cts;
			if (cts != null)
			{
				cts.Cancel();
				CancellationTokenSource cts2 = _cts;
				if (cts2 == null)
				{
					_cts = null;
					CleanupVisuals();
					return;
				}
				cts2.Dispose();
			}
			_cts = null;
			CleanupVisuals();
		}

		public override void Update(IFiniteStateMachine finiteStateMachine, float deltaTime)
		{
			if (_isReady)
			{
				_finiteStateMachine.ChangeState<SoloLiveStartStateNode>();
			}
		}

		protected override void OnBackKeyTapped()
		{
		}

		private async UniTaskVoid ShowToastAsync(CancellationToken token)
		{
			try
			{
				_blurredTexture = await LiveDialogBlurBackdrop.CaptureBlurredTextureAsync();
				token.ThrowIfCancellationRequested();
				if (_blurredTexture != null)
				{
					_blurBackdrop = LiveDialogBlurBackdrop.CreateBackdrop("ChallengeAssistRetry_BlurBackdrop", 699, _blurredTexture);
				}
				if (SingletonBase<SystemMessageManager>.ExistsInstance())
				{
					await SingletonBase<SystemMessageManager>.Instance.ShowMessageByTextIdAsync("ui_live_challenge_assist_retry_message", 2f);
				}
				token.ThrowIfCancellationRequested();
			}
			catch (Exception ex)
			{
				if (ex is OperationCanceledException)
				{
					CleanupVisuals();
					return;
				}
				throw ex;
			}
			_isReady = true;
		}

		private void CleanupVisuals()
		{
			LiveDialogBlurBackdrop.Destroy(_blurBackdrop, _blurredTexture);
			_blurBackdrop = null;
			_blurredTexture = null;
		}
	}
}

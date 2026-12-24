using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Fwk.Generic;
using UnityEngine;

namespace Fwk.GameLoop
{
	public abstract class GameMain : SingletonBehaviour<GameMain>
	{
		public static bool IsQuit;

		private CancellationTokenSource _cancellationTokenSource;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ReloadDomain()
		{
			IsQuit = false;
		}

		protected abstract UniTask OnStart(CancellationToken token);

		protected abstract void OnPause();

		protected abstract void OnResume();

		protected abstract UniTask OnQuit(CancellationToken token);

		protected override void OnDestroySingleton()
		{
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

		private void Start()
		{
			_cancellationTokenSource = new CancellationTokenSource();
			OnStart(_cancellationTokenSource.Token).Forget();
		}

		private void Quit()
		{
			IsQuit = true;
			int num = DOTween.KillAll();
			CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				CancellationTokenSource cancellationTokenSource2 = _cancellationTokenSource;
				if (cancellationTokenSource2 == null)
				{
					_cancellationTokenSource = new CancellationTokenSource();
					return;
				}
				cancellationTokenSource2.Dispose();
			}
			_cancellationTokenSource = new CancellationTokenSource();
		}

		private void Update()
		{
			if (!IsQuit && !SoftwareReset.IsExecuting)
			{
				OnUpdate();
			}
		}

		private void LateUpdate()
		{
			if (!IsQuit && !SoftwareReset.IsExecuting)
			{
				OnLateUpdate();
			}
		}

		protected virtual void OnUpdate()
		{
		}

		protected virtual void OnLateUpdate()
		{
		}

		private void OnApplicationPause(bool pIsPause)
		{
			if (!pIsPause)
			{
				OnResume();
			}
			else
			{
				OnPause();
			}
		}

		private void OnApplicationQuit()
		{
			if (!IsQuit)
			{
				Quit();
			}
		}
	}
}

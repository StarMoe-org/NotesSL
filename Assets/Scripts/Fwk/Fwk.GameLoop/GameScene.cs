using System.Threading;
using Cysharp.Threading.Tasks;

namespace Fwk.GameLoop
{
	public abstract class GameScene
	{
		public string SceneName { get; protected set; }

		public abstract void Init();

		public abstract void Kill();

		public virtual UniTask OnBeforeEnter(CancellationToken token)
		{
			return UniTask.CompletedTask;
		}

		public virtual UniTask OnEnter(CancellationToken token)
		{
			return UniTask.CompletedTask;
		}

		public virtual void OnUpdate()
		{
		}

		public virtual void OnLateUpdate()
		{
		}

		public virtual UniTask OnExit(CancellationToken token)
		{
			return UniTask.CompletedTask;
		}

		public virtual UniTask OnAfterExit(CancellationToken token)
		{
			return UniTask.CompletedTask;
		}
	}
}

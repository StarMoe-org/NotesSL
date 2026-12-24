using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Utility;
using UnityEngine;

namespace Fwk.Generic
{
	public abstract class SingletonBehaviour<T> : MonoBehaviour, ISingleton where T : MonoBehaviour
	{
		[SerializeField]
		private bool _dontDestroyOnload;

		public static T Instance { get; private set; }

		public static bool ExistsInstance()
		{
			return Instance != null;
		}

		public static T CreateGameObject()
		{
			return new GameObject(typeof(T).Name).AddComponent<T>();
		}

		protected virtual void Awake()
		{
			Create();
		}

		protected virtual void OnDestroy()
		{
			DestroyInternal();
		}

		protected virtual void OnCreateSingleton()
		{
		}

		protected virtual void OnDestroySingleton()
		{
		}

		protected virtual UniTask OnKillAsync(CancellationToken cancellationToken)
		{
			return UniTask.CompletedTask;
		}

		public async UniTask KillAsync(CancellationToken cancellationToken)
		{
			await OnKillAsync(cancellationToken);
			RemoveInstance();
		}

		public void RemoveInstance()
		{
			if (Instance == this)
			{
				SingletonList.Unregister(this);
				OnDestroySingleton();
				Instance = null;
			}
			if (this != null)
			{
				if (!(gameObject != null))
				{
					this.ClearReferenceFields();
					return;
				}
				Object.Destroy(gameObject);
			}
			this.ClearReferenceFields();
		}

		private void Create()
		{
			if (Instance == null && this is T)
			{
				Instance = this as T;
				SingletonList.Register(this);
				OnCreateSingleton();
			}
		}

		private void DestroyInternal()
		{
			if (Instance == this)
			{
				SingletonList.Unregister(this);
				OnDestroySingleton();
				Instance = null;
			}
		}
	}
}

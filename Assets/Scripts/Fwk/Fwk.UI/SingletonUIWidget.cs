using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Fwk.Utility;

namespace Fwk.UI
{
	public abstract class SingletonUIWidget<T> : UIWidget, ISingleton where T : UIWidget
	{
		public static T Instance { get; private set; }

		public static bool ExistsInstance()
		{
			return Instance != null;
		}

		public static async UniTask<T> Create(CancellationToken token)
		{
			if (Instance == null)
			{
				await SingletonBehaviour<UIManager>.Instance.CreateRequiredUIWidgetAsync<T>(token);
			}
			return Instance;
		}

		protected override void Awake()
		{
			if (this is null)
			{
				throw new NullReferenceException();
			}
			base.Awake();
			CreateInternal();
		}

		protected override void OnDestroy()
		{
			if (this is null)
			{
				throw new NullReferenceException();
			}
			base.OnDestroy();
			DestroyInternal();
		}

		protected virtual void OnCreateSingleton()
		{
		}

		protected virtual void OnDestroySingleton()
		{
		}

		public void RemoveInstance()
		{
			if (Instance != null)
			{
				T val = Instance;
				DestroyInternal();
				if (SingletonBehaviour<UIManager>.ExistsInstance())
				{
					SingletonBehaviour<UIManager>.Instance.DestroyUIWidget(val);
				}
				val.ClearReferenceFields();
			}
		}

		private void CreateInternal()
		{
			if (Instance == null)
			{
				if (this is T)
				{
					Instance = this as T;
					SingletonList.Register(this);
					OnCreateSingleton();
				}
			}
			else
			{
				Debug.LogWarning("[SingletonUIWidget] Instance already exists!");
			}
		}

		private void DestroyInternal()
		{
			if (Instance != null)
			{
				SingletonList.Unregister(this);
				OnDestroySingleton();
				Instance = null;
			}
		}
	}
}

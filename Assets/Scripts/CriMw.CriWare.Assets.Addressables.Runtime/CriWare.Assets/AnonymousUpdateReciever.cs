using System;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement;

namespace CriWare.Assets
{
	internal class AnonymousUpdateReciever : IUpdateReceiver, IDisposable
	{
		private Action<float> update;

		public AnonymousUpdateReciever(Action<float> update)
		{
			this.update = update;
			Addressables.ResourceManager.AddUpdateReceiver(this);
		}

		public void Dispose()
		{
			update = null;
			Addressables.ResourceManager.RemoveUpdateReciever(this);
		}

		public void Update(float unscaledDeltaTime)
		{
			update?.Invoke(unscaledDeltaTime);
		}
	}
}

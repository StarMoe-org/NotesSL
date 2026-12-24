using UnityEngine;

namespace Fwk.Resource
{
	public class ResourceAutoUnload : MonoBehaviour
	{
		private ResourceHandle _handle;

		public void Register(ResourceHandle handle)
		{
			_handle = handle;
		}

		private void OnDestroy()
		{
			_handle?.Dispose();
		}
	}
}

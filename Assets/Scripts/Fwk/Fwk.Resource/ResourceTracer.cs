using UnityEngine;

namespace Fwk.Resource
{
	public class ResourceTracer : MonoBehaviour
	{
		public ResourceTrace Trace = new ResourceTrace();

		public bool EnableCallStack;

		public bool EnableDownloadSize;
	}
}

using Live2D.Cubism.Core.Unmanaged;
using UnityEngine;

namespace Live2D.Cubism.Core
{
	public sealed class CubismMoc : ScriptableObject
	{
		[SerializeField]
		[HideInInspector]
		private byte[] _bytes;

		private CubismUnmanagedMoc UnmanagedMoc { get; set; }

		private int ReferenceCount { get; set; }

		public CubismUnmanagedMoc AcquireUnmanagedMoc()
		{
			ReferenceCount++;
			Revive();
			return UnmanagedMoc;
		}

		public void ReleaseUnmanagedMoc()
		{
			int num = ReferenceCount;
			ReferenceCount = num + -1;
			if (num != 1)
			{
				if ((uint)(num + -1) >> 31 << 31 != 0)
				{
					ReferenceCount = 0;
				}
			}
			else
			{
				UnmanagedMoc.Release();
				UnmanagedMoc = null;
			}
		}

		private void Revive()
		{
			if (UnmanagedMoc == null)
			{
				byte[] bytes = _bytes;
				if (bytes != null)
				{
					UnmanagedMoc = CubismUnmanagedMoc.FromBytes(bytes);
				}
			}
		}
	}
}

using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace CriWare
{
	public class CriAtomEx3dListener : CriDisposable
	{
		public struct Config
		{
			public int reserved;
		}

		private IntPtr handle = (nint)0;

		public CriAtomEx3dListener()
		{
			Config config = default;
			handle = criAtomEx3dListener_Create(ref config, (nint)0, 0);
			CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Atom);
		}

		public override void Dispose()
		{
			Dispose(disposing: true);
		}

		private void Dispose(bool disposing)
		{
			bool flag = CriDisposableObjectManager.Unregister(this);
			IntPtr intPtr = handle;
			if ((ulong)(nuint)(nint)intPtr != 0u)
			{
				criAtomEx3dListener_Destroy(intPtr);
				handle = (nint)0;
			}
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
		}

		public void Update()
		{
			IntPtr intPtr = handle;
			if ((ulong)(nuint)(nint)intPtr != 0u)
			{
				criAtomEx3dListener_Update(intPtr);
			}
		}

		public void SetPosition(float x, float y, float z)
		{
			IntPtr intPtr = handle;
			if ((ulong)(nuint)(nint)intPtr != 0u)
			{
				CriAtomEx.NativeVector position = new CriAtomEx.NativeVector
				{
					x = x,
					y = y,
					z = z
				};
				criAtomEx3dListener_SetPosition(intPtr, ref position);
			}
		}

		public void SetVelocity(float x, float y, float z)
		{
			IntPtr intPtr = handle;
			if ((ulong)(nuint)(nint)intPtr != 0u)
			{
				CriAtomEx.NativeVector velocity = new CriAtomEx.NativeVector
				{
					x = x,
					y = y,
					z = z
				};
				criAtomEx3dListener_SetVelocity(intPtr, ref velocity);
			}
		}

		public void SetOrientation(float fx, float fy, float fz, float ux, float uy, float uz)
		{
			IntPtr intPtr = handle;
			if ((ulong)(nuint)(nint)intPtr != 0u)
			{
				CriAtomEx.NativeVector front = new CriAtomEx.NativeVector
				{
					x = fx,
					y = fy,
					z = fz
				};
				CriAtomEx.NativeVector top = new CriAtomEx.NativeVector
				{
					x = ux,
					y = uy,
					z = uz
				};
				criAtomEx3dListener_SetOrientation(intPtr, ref front, ref top);
			}
		}

		~CriAtomEx3dListener()
		{
			Dispose(disposing: false);
		}

		[DllImport("cri_ware_unity")]
		private static extern IntPtr criAtomEx3dListener_Create(ref Config config, IntPtr work, int work_size);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomEx3dListener_Destroy(IntPtr ex_3d_listener);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomEx3dListener_Update(IntPtr ex_3d_listener);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomEx3dListener_SetPosition(IntPtr ex_3d_listener, ref CriAtomEx.NativeVector position);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomEx3dListener_SetVelocity(IntPtr ex_3d_listener, ref CriAtomEx.NativeVector velocity);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomEx3dListener_SetOrientation(IntPtr ex_3d_listener, ref CriAtomEx.NativeVector front, ref CriAtomEx.NativeVector top);
	}
}

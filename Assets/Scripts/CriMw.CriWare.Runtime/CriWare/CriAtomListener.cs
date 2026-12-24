using System;
using System.Collections.Generic;
using UnityEngine;

namespace CriWare
{
	[AddComponentMenu("CRIWARE/CRI Atom Listener")]
	public class CriAtomListener : CriMonoBehaviour
	{
		private static CriAtomEx3dListener dummyNativeListener;

		private Vector3 lastPosition;

		private bool _isActive = true;

		public CriAtomEx3dListener nativeListener { get; protected set; }

		public static void CreateDummyNativeListener()
		{
			if (dummyNativeListener == null)
			{
				dummyNativeListener = new CriAtomEx3dListener();
			}
		}

		public static void DestroyDummyNativeListener()
		{
			if (dummyNativeListener != null)
			{
				dummyNativeListener.Dispose();
				dummyNativeListener = null;
			}
		}

		public override void CriInternalUpdate()
		{
		}

		public override void CriInternalLateUpdate()
		{
			if (_isActive)
			{
				UpdatePosition();
			}
		}

		private void UpdatePosition()
		{
			Vector3 position = transform.position;
			float z = lastPosition.z;
			float x = lastPosition.x;
			float y = lastPosition.y;
			float deltaTime = Time.deltaTime;
			Vector3 forward = transform.forward;
			Vector3 up = transform.up;
			CriAtomEx3dListener criAtomEx3dListener = nativeListener;
			lastPosition = position;
			if (criAtomEx3dListener != null)
			{
				criAtomEx3dListener.SetPosition(position.x, position.y, position.z);
				nativeListener.SetVelocity((position.x - x) / deltaTime, (position.y - y) / deltaTime, (position.z - z) / deltaTime);
				nativeListener.SetOrientation(forward.x, forward.y, forward.z, up.x, up.y, up.z);
				nativeListener.Update();
			}
		}
	}
}

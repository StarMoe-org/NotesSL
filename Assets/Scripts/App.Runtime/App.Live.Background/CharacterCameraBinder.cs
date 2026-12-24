using System;
using Unity.Cinemachine;
using UnityEngine;

namespace App.Live.Background
{
	public class CharacterCameraBinder : MonoBehaviour
	{
		[SerializeField]
		private CinemachineVirtualCameraBase[] _faceCameras;

		[SerializeField]
		private CinemachineVirtualCameraBase[] _bodyCameras;

		public void Bind(ICharacterCameraAnchors anchors)
		{
			if (_faceCameras == null)
			{
				_faceCameras = Array.Empty<CinemachineVirtualCameraBase>();
			}
			if (_bodyCameras == null)
			{
				_bodyCameras = Array.Empty<CinemachineVirtualCameraBase>();
			}
			CinemachineVirtualCameraBase[] faceCameras = _faceCameras;
			int num = faceCameras.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new IndexOutOfRangeException();
					}
					if (anchors == null)
					{
						throw new NullReferenceException();
					}
					faceCameras[(nint)num3].Follow = anchors.FaceAnchor;
					num = faceCameras.Length;
					if (num2 + 1 >= num)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
			}
			CinemachineVirtualCameraBase[] bodyCameras = _bodyCameras;
			int num4 = bodyCameras.Length;
			if (num4 < 1)
			{
				return;
			}
			int num5 = 0;
			long num6 = 0L;
			while (true)
			{
				if ((uint)num5 >= (uint)num4)
				{
					throw new IndexOutOfRangeException();
				}
				if (anchors == null)
				{
					throw new NullReferenceException();
				}
				bodyCameras[(nint)num6].Follow = anchors.BodyAnchor;
				num4 = bodyCameras.Length;
				if (num5 + 1 >= num4)
				{
					break;
				}
				num6 = (uint)(num5 + 1);
				num5++;
			}
		}
	}
}

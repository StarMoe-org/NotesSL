using System;
using System.Runtime.CompilerServices;
using Live2D.Cubism.Core.Unmanaged;
using Live2D.Cubism.Framework;
using UnityEngine;

namespace Live2D.Cubism.Core
{
	[CubismDontMoveOnReimport]
	public sealed class CubismPart : MonoBehaviour
	{
		[SerializeField]
		[HideInInspector]
		private int _unmanagedIndex = -1;

		[SerializeField]
		[HideInInspector]
		public float Opacity;

		private CubismUnmanagedParts UnmanagedParts { get; set; }

		public int UnmanagedIndex
		{
			get
			{
				return _unmanagedIndex;
			}
			private set
			{
				_unmanagedIndex = value;
			}
		}

		public string Id => UnmanagedParts.Ids[_unmanagedIndex];

		public unsafe int UnmanagedParentIndex
		{
			get
			{
				int unmanagedIndex = _unmanagedIndex;
				if (unmanagedIndex >= 1)
				{
					return *(int*)((byte*)Unsafe.AsPointer(ref UnmanagedParts.ParentIndices.GetPinnableReference()) + (long)(uint)unmanagedIndex * 4L);
				}
				return -1;
			}
		}

		internal static GameObject CreateParts(CubismUnmanagedModel unmanagedModel)
		{
			GameObject gameObject = new GameObject("Parts");
			CubismPart[] array = new CubismPart[unmanagedModel.Parts.Count];
			if (array.Length >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					CubismPart cubismPart = new GameObject().AddComponent<CubismPart>();
					if ((uint)num >= (uint)array.Length)
					{
						throw new IndexOutOfRangeException();
					}
					array[(nint)num2] = cubismPart;
					if ((uint)num >= (uint)array.Length)
					{
						throw new IndexOutOfRangeException();
					}
					array[(nint)num2].transform.SetParent(gameObject.transform);
					if ((uint)num >= (uint)array.Length)
					{
						throw new IndexOutOfRangeException();
					}
					array[(nint)num2].Reset(unmanagedModel, num);
					if (num + 1 >= array.Length)
					{
						break;
					}
					num++;
					num2++;
				}
				return gameObject;
			}
			return gameObject;
		}

		internal void Revive(CubismUnmanagedModel unmanagedModel)
		{
			UnmanagedParts = unmanagedModel.Parts;
		}

		private void Reset(CubismUnmanagedModel unmanagedModel, int unmanagedIndex)
		{
			UnmanagedParts = unmanagedModel.Parts;
			_unmanagedIndex = unmanagedIndex;
			name = Id;
			Opacity = UnmanagedParts.Opacities[unmanagedIndex];
		}
	}
}

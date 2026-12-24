using System;
using UnityEngine;

namespace App.UI.Common
{
	[CreateAssetMenu(fileName = "DialogSizeSettings", menuName = "App/UI/DialogSizeSettings")]
	public class DialogSizeSettings : ScriptableObject
	{
		[Serializable]
		public struct Entry
		{
			public DialogSize Size;

			public Vector2 Dimension;
		}

		[SerializeField]
		private Entry[] _entries = Array.Empty<Entry>();

		public bool TryGetSize(DialogSize size, out Vector2 dimension)
		{
			Entry[] entries = _entries;
			int num = entries.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				float x;
				while (true)
				{
					if (num == num2)
					{
						throw new IndexOutOfRangeException();
					}
					DialogSize size2 = entries[(nint)num3].Size;
					x = entries[(nint)num3].Dimension.x;
					if (size2 == size)
					{
						break;
					}
					if ((num & ~((int)((uint)num >> 31 << 31) >> 31)) != num2 + 1)
					{
						num3 = (uint)(num2 + 1);
						num2++;
						continue;
					}
					dimension = default;
					return false;
				}
				float y = entries[(nint)num3].Dimension.y;
				dimension = new Vector2
				{
					x = x,
					y = y
				};
				return true;
			}
			dimension = default;
			return false;
		}
	}
}

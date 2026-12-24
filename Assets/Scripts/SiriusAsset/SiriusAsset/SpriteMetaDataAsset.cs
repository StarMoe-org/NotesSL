using System;
using System.Collections.Generic;
using UnityEngine;

namespace SiriusAsset
{
	public sealed class SpriteMetaDataAsset : ScriptableObject
	{
		[Serializable]
		public sealed class Entry
		{
			[SerializeField]
			private string _name;

			[SerializeField]
			private Rect _rect;

			[SerializeField]
			private Vector2 _normalizedPivot;

			[SerializeField]
			private Vector4 _border;

			public string Name => _name;

			public Vector2 NormalizedPivot => _normalizedPivot;
		}

		[SerializeField]
		private Entry[] _sprites;

		private Dictionary<string, Entry> _spriteMap;

		public Entry GetSprite(string spriteName)
		{
			Dictionary<string, Entry> spriteMap = _spriteMap;
			if (spriteMap == null)
			{
				_spriteMap = new Dictionary<string, Entry>(_sprites.Length);
				Entry[] sprites = _sprites;
				if (sprites.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						Entry entry = sprites[(nint)num];
						_spriteMap[entry.Name] = entry;
						if (num2 + 1 >= sprites.Length)
						{
							break;
						}
						num++;
						num2++;
					}
					spriteMap = _spriteMap;
				}
				else
				{
					spriteMap = _spriteMap;
				}
			}
			return spriteMap.GetValueOrDefault(spriteName);
		}
	}
}

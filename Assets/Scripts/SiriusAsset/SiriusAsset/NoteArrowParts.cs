using System;
using UnityEngine;

namespace SiriusAsset
{
	[Serializable]
	public class NoteArrowParts
	{
		[SerializeField]
		private float _maxWidth;

		[SerializeField]
		private Sprite _sprite;

		public float MaxWidth => _maxWidth;

		public Sprite Sprite => _sprite;
	}
}

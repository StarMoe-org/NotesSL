using System;
using UnityEngine;

namespace Fwk.UI
{
	[Serializable]
	public class ColorEntity
	{
		[SerializeField]
		private string _id;

		[SerializeField]
		private Color _color;

		public string Id => _id;

		public Color Color => _color;
	}
}

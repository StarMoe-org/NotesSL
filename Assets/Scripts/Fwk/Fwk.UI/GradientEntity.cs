using System;
using UnityEngine;

namespace Fwk.UI
{
	[Serializable]
	public class GradientEntity
	{
		[SerializeField]
		private string _id;

		[SerializeField]
		private Gradient _gradient;

		public string Id => _id;

		public Gradient Gradient => _gradient;
	}
}

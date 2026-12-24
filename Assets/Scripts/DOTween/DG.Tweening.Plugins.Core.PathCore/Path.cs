using System;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins.Core.PathCore
{
	[Serializable]
	public class Path
	{
		[SerializeField]
		public Vector3[] wps;

		[SerializeField]
		internal ControlPoint[] controlPoints;
	}
}

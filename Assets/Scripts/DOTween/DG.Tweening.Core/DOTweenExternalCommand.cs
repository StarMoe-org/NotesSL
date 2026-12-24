using System;
using System.Runtime.CompilerServices;
using System.Threading;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Core
{
	public static class DOTweenExternalCommand
	{
		public static event Action<PathOptions, Tween, Quaternion, Transform> SetOrientationOnPath;
	}
}

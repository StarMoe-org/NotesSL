using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.Events;

namespace DG.Tweening
{
	[AddComponentMenu("DOTween/DOTween Path")]
	public class DOTweenPath : ABSAnimationComponent
	{
		public bool relative;

		public bool isLocal;

		public Path path;

		public Vector3 lastSrcPosition;

		public override void DORestart()
		{
			DORestart(fromHere: false);
		}

		public override void DORestart(bool fromHere)
		{
			Tween tween = base.tween;
			if (tween != null)
			{
				if (fromHere)
				{
					if (!relative)
					{
						tween.Restart();
						return;
					}
					if (isLocal)
					{
						tween.Restart();
						return;
					}
					ReEvaluateRelativeTween();
					tween = base.tween;
				}
				tween.Restart();
			}
			else if (Debugger.logPriority >= 2)
			{
				Debugger.LogNullTween(base.tween);
			}
		}

		public override void DOKill()
		{
			tween.Kill();
		}

		private void ReEvaluateRelativeTween()
		{
			Vector3 position = transform.position;
			float x = lastSrcPosition.x;
			float y = lastSrcPosition.y;
			float z = lastSrcPosition.z;
			if ((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y)) < 9.9999994E-11f)
			{
				return;
			}
			Path path = this.path;
			int num = path.wps.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					Vector3[] array = this.path.wps;
					if ((uint)num2 >= (uint)array.Length)
					{
						throw new IndexOutOfRangeException();
					}
					float x2 = array[(nint)num2].x;
					float y2 = array[(nint)num2].y;
					float z2 = array[(nint)num2].z;
					array[(nint)num2] = new Vector3
					{
						x = position.x - x + x2,
						y = position.y - y + y2,
						z = position.z - z + z2
					};
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
				path = this.path;
			}
			int num3 = path.controlPoints.Length;
			if (num3 >= 1)
			{
				long num4 = 0L;
				while (true)
				{
					ControlPoint[] controlPoints = this.path.controlPoints;
					if ((uint)num4 >= (uint)controlPoints.Length)
					{
						throw new IndexOutOfRangeException();
					}
					float x3 = controlPoints[(nint)num4].a.x;
					float y3 = controlPoints[(nint)num4].a.y;
					float z3 = controlPoints[(nint)num4].a.z;
					float x4 = controlPoints[(nint)num4].b.x;
					float y4 = controlPoints[(nint)num4].b.y;
					float z4 = controlPoints[(nint)num4].b.z;
					controlPoints[(nint)num4] = new ControlPoint
					{
						a = 
						{
							x = position.x - x + x3,
							y = position.y - y + y3,
							z = position.z - z + z3
						},
						b = 
						{
							x = position.x - x + x4,
							y = position.y - y + y4,
							z = position.z - z + z4
						}
					};
					if ((uint)num3 == num4 + 1L)
					{
						break;
					}
					num4++;
				}
				lastSrcPosition = position;
			}
			else
			{
				lastSrcPosition = position;
			}
		}
	}
}

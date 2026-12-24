using System;
using System.Collections.Generic;
using Cpp2CS;
using UnityEngine;

namespace Fwk.Utility
{
	public static class MathUtility
	{
		public static readonly Vector3 ZeroVector3 = Vector3.zero;

		public static readonly Vector3 OneVector3 = Vector3.one;

		public static readonly Quaternion IdentityQuaternion = Quaternion.identity;

		public static float EarlyFloatLerp(float a, float b, float t, bool isClamp = true)
		{
			return (b - a) * ((!(t < 0f)) ? ((!isClamp) ? ((!((t < 0f) & isClamp)) ? t : 0f) : ((t > 1f) ? 1f : t)) : ((!((t < 0f) & isClamp)) ? t : 0f)) + a;
		}
	}
}

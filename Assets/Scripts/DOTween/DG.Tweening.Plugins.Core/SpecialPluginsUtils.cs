using System;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins.Core
{
	internal static class SpecialPluginsUtils
	{
		internal static bool SetLookAt(TweenerCore<Quaternion, Vector3, QuaternionOptions> t)
		{
			Transform transform = t.target as Transform;
			float x = t.endValue.x;
			float y = t.endValue.y;
			float z = t.endValue.z;
			Vector3 position = transform.position;
			float z2;
			float y2;
			float x2;
			switch (t.plugOptions.axisConstraint)
			{
			default:
			{
				float num5 = x - position.x;
				float num6 = y - position.y;
				z2 = z - position.z;
				y2 = num6;
				x2 = num5;
				break;
			}
			case AxisConstraint.Z:
			{
				float num3 = x - position.x;
				float num4 = y - position.y;
				z2 = 0f;
				y2 = num4;
				x2 = num3;
				break;
			}
			case AxisConstraint.Y:
			{
				float num2 = x - position.x;
				z2 = z - position.z;
				y2 = 0f;
				x2 = num2;
				break;
			}
			case AxisConstraint.X:
			{
				float num = y - position.y;
				z2 = z - position.z;
				y2 = num;
				x2 = 0f;
				break;
			}
			}
			t.endValue = Quaternion.LookRotation(new Vector3
			{
				x = x2,
				y = y2,
				z = z2
			}, t.plugOptions.up).eulerAngles;
			return true;
		}

		internal static bool SetPunch(TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> t)
		{
			Vector3 vector;
			try
			{
				vector = t.getter();
			}
			catch (Exception ex)
			{
				if (ex is object)
				{
					return false;
				}
				throw ex;
			}
			t.customEase = null;
			t.isSpeedBased = false;
			t.isRelative = false;
			t.easeType = Ease.OutQuad;
			int num = t.endValue.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					Vector3[] endValue = t.endValue;
					if ((uint)num2 >= (uint)endValue.Length)
					{
						throw new IndexOutOfRangeException();
					}
					float x = endValue[(nint)num2].x;
					float y = endValue[(nint)num2].y;
					float z = endValue[(nint)num2].z;
					endValue[(nint)num2] = new Vector3
					{
						x = vector.x + x,
						y = vector.y + y,
						z = vector.z + z
					};
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
				return true;
			}
			return true;
		}

		internal static bool SetShake(TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> t)
		{
			bool flag = SetPunch(t);
			if (flag)
			{
				t.easeType = Ease.Linear;
			}
			return flag;
		}

		internal static bool SetCameraShakePosition(TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> t)
		{
			if (SetShake(t))
			{
				object target = t.target;
				Camera camera = ((target == null) ? null : (target as Camera));
				if (camera == null)
				{
					return false;
				}
				Vector3 vector = t.getter();
				Transform transform = camera.transform;
				int num = t.endValue.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						Vector3[] endValue = t.endValue;
						if ((uint)num2 >= (uint)endValue.Length)
						{
							throw new IndexOutOfRangeException();
						}
						if (transform is null)
						{
							throw new NullReferenceException();
						}
						float y = endValue[(nint)num2].y;
						float z = endValue[(nint)num2].z;
						float x = endValue[(nint)num2].x;
						Vector3 vector2 = transform.localRotation * new Vector3
						{
							x = x - vector.x,
							y = y - vector.y,
							z = z - vector.z
						};
						endValue[(nint)num2] = new Vector3
						{
							x = vector.x + vector2.x,
							y = vector.y + vector2.y,
							z = vector.z + vector2.z
						};
						if ((uint)num == num2 + 1L)
						{
							break;
						}
						num2++;
					}
					return true;
				}
				return true;
			}
			return false;
		}
	}
}

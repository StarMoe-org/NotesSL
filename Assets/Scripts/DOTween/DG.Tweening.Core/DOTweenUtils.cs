using System;
using System.Reflection;
using Cpp2CS;
using UnityEngine;

namespace DG.Tweening.Core
{
	public static class DOTweenUtils
	{
		private static Assembly[] _loadedAssemblies;

		private static readonly string[] _defAssembliesToQuery;

		internal static Vector3 Vector3FromAngle(float degrees, float magnitude)
		{
			float sine = default;
			float cosine = default;
			NativeImports.sincosf(degrees * (MathF.PI / 180f), ref sine, ref cosine);
			return new Vector3
			{
				x = cosine * magnitude,
				y = sine * magnitude
			};
		}

		internal static Type GetLooseScriptType(string typeName)
		{
			long num = 0L;
			Type type;
			while (true)
			{
				if (num < _defAssembliesToQuery.Length)
				{
					type = Type.GetType($"{typeName}, {_defAssembliesToQuery[(nint)num]}");
					if (type is not null)
					{
						break;
					}
					num++;
					continue;
				}
				if (_loadedAssemblies == null)
				{
					_loadedAssemblies = AppDomain.CurrentDomain.GetAssemblies();
				}
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if (num2 < _loadedAssemblies.Length)
					{
						type = Type.GetType($"{typeName}, {_loadedAssemblies[(nint)num3].GetName()}");
						if (type is not null)
						{
							break;
						}
						num3 = (uint)(num2 + 1);
						num2++;
						continue;
					}
					type = null;
					break;
				}
				break;
			}
			return type;
		}

		static DOTweenUtils()
		{
			string[] array = new string[3] { "DOTween.Modules", null, null };
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = "Assembly-CSharp";
			array[2] = "Assembly-CSharp-firstpass";
			_defAssembliesToQuery = array;
		}
	}
}

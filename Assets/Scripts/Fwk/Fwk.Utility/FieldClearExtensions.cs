using System;
using System.Reflection;

namespace Fwk.Utility
{
	public static class FieldClearExtensions
	{
		public static void ClearReferenceFields<T>(this T self) where T : class
		{
			if (self != null)
			{
				clearReferenceFields(self, self.GetType());
			}
		}

		private static void clearReferenceFields(object self, Type type)
		{
			FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			int num = fields.Length;
			Type type2;
			if (num >= 1)
			{
				type2 = type;
				goto IL_0106;
			}
			type2 = type;
			IL_0048:
			do
			{
				if (!(type2.BaseType != null) || !(type2.BaseType != typeof(object)))
				{
					return;
				}
				type2 = type2.BaseType;
				fields = type2.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				num = fields.Length;
			}
			while (num < 1);
			IL_0106:
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new IndexOutOfRangeException();
				}
				FieldInfo fieldInfo = fields[(nint)num3];
				if (!fieldInfo.IsLiteral && !fieldInfo.IsInitOnly && !fieldInfo.FieldType.IsValueType)
				{
					fieldInfo.SetValue(self, null);
				}
				num = fields.Length;
				if (num2 + 1 >= num)
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
			}
			goto IL_0048;
		}
	}
}

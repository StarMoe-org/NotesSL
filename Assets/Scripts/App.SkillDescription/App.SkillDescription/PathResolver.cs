using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

namespace App.SkillDescription
{
	internal static class PathResolver
	{
		private static readonly Dictionary<string, string[]> MemberAliases;

		private static readonly Dictionary<Type, Dictionary<string, MemberInfo>> _memberCache;

		private static Func<object, string, object> _fallbackResolver;

		public static void SetFallbackResolver(Func<object, string, object> resolver)
		{
			_fallbackResolver = resolver;
		}

		public static double ToDouble(object v)
		{
			string text;
			if (v != null)
			{
				if (v is double)
				{
					return (double)v;
				}
				if (v is float)
				{
					return (float)v;
				}
				if (v is int)
				{
					return (int)v;
				}
				if (v is long)
				{
					return (long)v;
				}
				if (v is decimal)
				{
					return (double)(decimal)v;
				}
				if (v is short)
				{
					return (short)v;
				}
				if (v is byte)
				{
					return (byte)v;
				}
				if (v is IConvertible)
				{
					return Convert.ToDouble(v, CultureInfo.InvariantCulture);
				}
				text = v.GetType().Name;
				if (text == null)
				{
					text = "null";
				}
			}
			else
			{
				if (null is IConvertible)
				{
					return Convert.ToDouble(v, CultureInfo.InvariantCulture);
				}
				text = "null";
			}
			throw new InvalidCastException("数値に変換できません: " + text);
		}

		public static bool TryResolvePath(string path, IReadOnlyDictionary<string, object> roots, out object value, out string diagnostic)
		{
			value = null;
			diagnostic = null;
			if (!string.IsNullOrEmpty(path))
			{
				int num = path.IndexOf('.');
				string text;
				string text2;
				if ((uint)num >> 31 << 31 == 0)
				{
					text = path.Substring(0, num);
					text2 = path.Substring(num + 1, path.Length - (num + 1));
				}
				else
				{
					text = path;
					text2 = null;
				}
				string text4;
				if (TryResolveRootOrIndex(text, roots, out value))
				{
					if (text2 == null)
					{
						return true;
					}
					string[] array = text2.Split('.');
					int num2 = array.Length;
					if (num2 < 1)
					{
						return true;
					}
					long num3 = 0L;
					uint num4 = (uint)num2;
					string text3;
					Type parentType;
					string indexDiag;
					while (true)
					{
						if ((uint)num3 >= num4)
						{
							throw new IndexOutOfRangeException();
						}
						object obj = value;
						text3 = array[(nint)num3];
						object obj2;
						if (obj != null)
						{
							parentType = obj.GetType();
							obj2 = value;
						}
						else
						{
							obj2 = null;
							parentType = null;
						}
						if (!TryResolveMemberOrIndex(obj2, text3, out value, out indexDiag))
						{
							break;
						}
						text = text + "." + text3;
						int num5 = array.Length;
						if (num3 + 1L < num5)
						{
							num3++;
							num4 = (uint)num5;
							continue;
						}
						return true;
					}
					if (indexDiag != null)
					{
						string[] array2 = new string[6] { "\"", null, null, null, null, null };
						if ((uint)array2.Length >> 1 << 1 == 0)
						{
							throw new IndexOutOfRangeException();
						}
						array2[1] = text;
						array2[2] = ".";
						if ((uint)array2.Length >> 2 << 2 == 0)
						{
							throw new IndexOutOfRangeException();
						}
						array2[3] = text3;
						array2[4] = "\" でインデクサ失敗 — ";
						array2[5] = indexDiag;
						text4 = string.Concat(array2);
					}
					else
					{
						text4 = BuildDiagnostic(text, text3, parentType);
					}
				}
				else
				{
					string[] array2 = new string[5] { "ルート \"", null, null, null, null };
					if ((uint)array2.Length >> 1 << 1 == 0)
					{
						throw new IndexOutOfRangeException();
					}
					array2[1] = text;
					array2[2] = "\" が見つかりません (登録済み: ";
					string text5 = string.Join(", ", roots.Keys);
					if ((uint)array2.Length >> 2 << 2 == 0)
					{
						throw new IndexOutOfRangeException();
					}
					array2[3] = text5;
					array2[4] = ")";
					text4 = string.Concat(array2);
				}
				diagnostic = text4;
				return false;
			}
			return false;
		}

		private static string BuildDiagnostic(string resolvedSoFar, string failedSegment, Type parentType)
		{
			if (parentType == null)
			{
				string[] array = new string[5] { "\"", null, null, null, null };
				if ((uint)array.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[1] = resolvedSoFar;
				array[2] = "\" が null のため \".";
				if ((uint)array.Length >> 2 << 2 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[3] = failedSegment;
				array[4] = "\" を解決できません";
				return string.Concat(array);
			}
			int num = failedSegment.IndexOf('[');
			string text = (((uint)num >> 31 << 31 == 0) ? failedSegment.Substring(0, num) : failedSegment);
			List<string> list = new List<string>();
			PropertyInfo[] properties = parentType.GetProperties(BindingFlags.Instance | BindingFlags.Public);
			if (properties.Length >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					list.Add(properties[(nint)num2].Name);
					if (num3 + 1 >= properties.Length)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			string[] array2;
			if (MemberAliases.TryGetValue(text, out var value))
			{
				List<string> list2 = new List<string>();
				List<string> list3 = new List<string>();
				if (value.Length >= 1)
				{
					long num4 = 0L;
					while (true)
					{
						string text2 = value[(nint)num4];
						if (!(parentType.GetProperty(text2, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) != null) && !(parentType.GetField(text2, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) != null))
						{
							list3.Add(text2);
						}
						else
						{
							list2.Add(text2);
						}
						if (num4 + 1L >= value.Length)
						{
							break;
						}
						num4++;
					}
				}
				if (list3.Count >= 1)
				{
					array2 = new string[14]
					{
						"\"", null, null, null, null, null, null, null, null, null,
						null, null, null, null
					};
					if ((uint)array2.Length >> 1 << 1 == 0)
					{
						throw new IndexOutOfRangeException();
					}
					array2[1] = resolvedSoFar;
					array2[2] = "\" (";
					string name = parentType.Name;
					if ((uint)array2.Length >> 2 << 2 == 0)
					{
						throw new IndexOutOfRangeException();
					}
					array2[3] = name;
					array2[4] = ") で \".";
					array2[5] = failedSegment;
					array2[6] = "\" を解決できません — エイリアス \"";
					if ((uint)array2.Length >> 3 << 3 == 0)
					{
						throw new IndexOutOfRangeException();
					}
					array2[7] = text;
					array2[8] = "\" → [";
					array2[9] = string.Join(", ", value);
					array2[10] = "] のうち [";
					array2[11] = string.Join(", ", list3);
					array2[12] = "] が型に存在しません\n  利用可能なメンバー: ";
					array2[13] = string.Join(", ", list);
					return string.Concat(array2);
				}
			}
			array2 = new string[8] { "\"", null, null, null, null, null, null, null };
			if ((uint)array2.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array2[1] = resolvedSoFar;
			array2[2] = "\" (";
			string name2 = parentType.Name;
			if ((uint)array2.Length >> 2 << 2 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array2[3] = name2;
			array2[4] = ") に \".";
			array2[5] = failedSegment;
			array2[6] = "\" が見つかりません\n  利用可能なメンバー: ";
			string text3 = string.Join(", ", list);
			if ((uint)array2.Length >> 3 << 3 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array2[7] = text3;
			return string.Concat(array2);
		}

		private static MemberInfo FindMember(Type type, string name)
		{
			Dictionary<string, MemberInfo> dictionary;
			if (_memberCache.TryGetValue(type, out var value))
			{
				dictionary = value;
			}
			else
			{
				dictionary = new Dictionary<string, MemberInfo>();
				_memberCache[type] = dictionary;
			}
			MemberInfo result;
			if (dictionary.TryGetValue(name, out var value2))
			{
				result = value2;
			}
			else
			{
				PropertyInfo property = type.GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				result = (dictionary[name] = (((MemberInfo)property == (MemberInfo)null) ? ((MemberInfo)type.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)) : ((MemberInfo)property)));
			}
			return result;
		}

		private static object GetMemberValue(MemberInfo member, object obj)
		{
			if (member is not null)
			{
				if (member is PropertyInfo)
				{
					return (member as PropertyInfo).GetValue(obj);
				}
				if (!(member is FieldInfo))
				{
					return null;
				}
				return (member as FieldInfo).GetValue(obj);
			}
			return null;
		}

		private static bool TryResolveRootOrIndex(string token, IReadOnlyDictionary<string, object> roots, out object value)
		{
			value = null;
			int num = token.IndexOf('[');
			if (roots.TryGetValue(((uint)num >> 31 << 31 == 0) ? token.Substring(0, num) : token, out value))
			{
				if (value == null)
				{
					return false;
				}
				if ((uint)num >> 31 << 31 == 0)
				{
					string text = token.Substring(num, token.Length - num);
					if (text == null)
					{
						return true;
					}
					if (ApplyIndexers(ref value, text))
					{
						return true;
					}
					return false;
				}
				return true;
			}
			return false;
		}

		private static bool TryResolveMemberOrIndex(object obj, string token, out object value, out string indexDiag)
		{
			value = null;
			indexDiag = null;
			if (obj != null)
			{
				int num = token.IndexOf('[');
				string text = (((uint)num >> 31 << 31 == 0) ? token.Substring(0, num) : token);
				Type type = obj.GetType();
				MemberInfo memberInfo = FindMember(type, text);
				if (memberInfo != null)
				{
					value = GetMemberValue(memberInfo, obj);
				}
				else
				{
					if (MemberAliases.TryGetValue(text, out var value2) && value2.Length >= 1)
					{
						long num2 = 0L;
						while (true)
						{
							MemberInfo memberInfo2 = FindMember(type, value2[(nint)num2]);
							if (!(memberInfo2 != null))
							{
								if (num2 + 1L >= value2.Length)
								{
									break;
								}
								num2++;
								continue;
							}
							value = GetMemberValue(memberInfo2, obj);
							break;
						}
					}
					if (value == null)
					{
						if (_fallbackResolver != null)
						{
							value = _fallbackResolver(obj, text);
						}
						if (value == null)
						{
							return false;
						}
					}
				}
				if ((uint)num >> 31 << 31 == 0)
				{
					string text2 = token.Substring(num, token.Length - num);
					if (text2 == null)
					{
						return true;
					}
					if (ApplyIndexers(ref value, text2, out indexDiag))
					{
						return true;
					}
					return false;
				}
				return true;
			}
			return false;
		}

		private static bool ApplyIndexers(ref object current, string brackets)
		{
			string indexDiag;
			return ApplyIndexers(ref current, brackets, out indexDiag);
		}

		private static bool ApplyIndexers(ref object current, string brackets, out string indexDiag)
		{
			indexDiag = null;
			int length = brackets.Length;
			bool result;
			if (length < 1)
			{
				result = length < 1;
			}
			else
			{
				result = length < 1;
				int num = 0;
				while (true)
				{
					if (brackets[num] != '[')
					{
						return result;
					}
					int num2 = brackets.IndexOf(']', num + 1);
					if ((uint)num2 >> 31 << 31 != 0)
					{
						return result;
					}
					if (!int.TryParse(brackets.Substring(num + 1, num2 - (num + 1)).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
					{
						return result;
					}
					object obj = current;
					object obj2;
					if (obj != null && obj is Array)
					{
						Array array = obj as Array;
						if ((uint)result2 >> 31 << 31 == 0)
						{
							int length2 = array.Length;
							if (result2 < length2)
							{
								obj2 = array.GetValue(result2);
								goto IL_038f;
							}
						}
						indexDiag = $"[{result2}] は範囲外 (配列長={array.Length}, 型={array.GetType().GetElementType()?.Name})";
					}
					else if (obj is IList list)
					{
						if ((uint)result2 >> 31 << 31 == 0)
						{
							int count = list.Count;
							if (result2 < count)
							{
								obj2 = list[result2];
								goto IL_038f;
							}
						}
						indexDiag = $"[{result2}] は範囲外 (リスト件数={list.Count}, 型={current.GetType().Name})";
					}
					else
					{
						object arg = result2;
						string text = current?.GetType().Name;
						indexDiag = string.Format("[{0}] を適用できません (型={1} はインデクサ非対応)", arg, (text != null) ? text : "null");
					}
					break;
					IL_038f:
					current = obj2;
					int length3 = brackets.Length;
					if (num2 + 1 < length3)
					{
						int num3 = num2 + 1;
						result = num2 + 1 >= length3;
						num = num3;
						continue;
					}
					result = num2 + 1 >= length3;
					break;
				}
			}
			return result;
		}

		static PathResolver()
		{
			Dictionary<string, string[]> dictionary = new Dictionary<string, string[]>
			{
				{
					"cCon",
					new string[1] { "SkillCumulativeCondition" }
				},
				{
					"values",
					new string[1] { "ConditionValues" }
				},
				{
					"value",
					new string[1] { "EffectValue" }
				},
				{
					"valueLabel",
					new string[1] { "EffectValueLabel" }
				},
				{
					"time",
					new string[1] { "ActivationTimeSecond" }
				}
			};
			string[] array = new string[2] { "SkillTargets", null };
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = "ConditionTargets";
			dictionary.Add("targets", array);
			dictionary.Add("targets1", new string[1] { "ConditionTargets" });
			dictionary.Add("name", new string[1] { "TargetNameText" });
			dictionary.Add("maxValue", new string[1] { "MaxEffectValue" });
			dictionary.Add("limitCount", new string[1] { "EffectLimitCount" });
			dictionary.Add("maxCount", new string[1] { "MaxCumulativeCount" });
			MemberAliases = dictionary;
			_memberCache = new Dictionary<Type, Dictionary<string, MemberInfo>>();
		}
	}
}

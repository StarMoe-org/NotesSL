using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;

namespace App.SkillDescription
{
	public static class SkillTextFormatter
	{
		private static readonly Regex Placeholder = new Regex("\\{([^{}]+)\\}", RegexOptions.Compiled);

		private static readonly Dictionary<string, object> _effectRoots = new Dictionary<string, object> { { "effects", null } };

		internal static string CurrentContext { get; private set; }

		internal static List<(string Expr, string Reason)> CollectedErrors { get; private set; }

		public static void SetContext(string context)
		{
			CurrentContext = context;
		}

		public static void ClearContext()
		{
			CurrentContext = null;
		}

		public static void SetFallbackResolver(Func<object, string, object> resolver)
		{
			PathResolver.SetFallbackResolver(resolver);
		}

		public static string RenderEffects(string format, object effects)
		{
			_effectRoots["effects"] = effects;
			return Render(format, _effectRoots);
		}

		public static string Render(string template, IReadOnlyDictionary<string, object> roots)
		{
			if (string.IsNullOrEmpty(template))
			{
				return string.Empty;
			}
			string input = template;
			return Placeholder.Replace(input, (Match m) =>
			{
				string text = m.Groups[1].Value.Trim();
				int num = IndexOfTopLevel(text, '|');
				string text2;
				if ((uint)num >> 31 << 31 == 0)
				{
					text2 = text.Substring(num + 1, text.Length - (num + 1)).Trim();
					text = text.Substring(0, num).Trim();
				}
				else
				{
					text2 = null;
				}
				string text3;
				if ((uint)IndexOfTopLevel(text, '?') >> 31 << 31 != 0)
				{
					int num2 = IndexOfTopLevel(text, ':');
					if ((uint)num2 >> 31 << 31 != 0)
					{
						text3 = null;
					}
					else
					{
						text3 = text.Substring(num2 + 1, text.Length - (num2 + 1)).Trim();
						text = text.Substring(0, num2).Trim();
					}
				}
				else
				{
					text3 = null;
				}
				if (TryEvaluateExpression(text, roots, out var result))
				{
					if (string.IsNullOrEmpty(text3))
					{
						return TrimTrailingDecimalZeros(Convert.ToString(result, CultureInfo.InvariantCulture));
					}
					if (text3.Length >= 1)
					{
						if (text3[0] != 'P' && text3[0] != 'p')
						{
							if (text3.Length < 1)
							{
								return string.Format(CultureInfo.InvariantCulture, "{0:" + text3 + "}", result);
							}
							if (text3[0] != 'F')
							{
								if (text3[0] == 'f')
								{
									return TrimTrailingDecimalZeros(string.Format(CultureInfo.InvariantCulture, "{0:" + text3 + "}", result));
								}
								return string.Format(CultureInfo.InvariantCulture, "{0:" + text3 + "}", result);
							}
							return TrimTrailingDecimalZeros(string.Format(CultureInfo.InvariantCulture, "{0:" + text3 + "}", result));
						}
						int num3 = ((text3.Length >= 2) ? (int.TryParse(text3.Substring(1), out var result2) ? result2 : 2) : 2);
						return TrimTrailingDecimalZeros((Convert.ToDouble(result, CultureInfo.InvariantCulture) * 100.0).ToString("F" + num3, CultureInfo.InvariantCulture)) + "%";
					}
					return string.Format(CultureInfo.InvariantCulture, "{0:" + text3 + "}", result);
				}
				if (text2 == null)
				{
					string[] array = new string[6] { "[SkillTextFormatter] 式の評価に失敗し null になりました\n", null, null, null, null, null };
					string text4 = ((CurrentContext == null) ? "" : ("  スキル: " + CurrentContext + "\n"));
					if ((uint)array.Length >> 1 << 1 == 0)
					{
						throw new IndexOutOfRangeException();
					}
					array[1] = text4;
					array[2] = "  式: ";
					if ((uint)array.Length >> 2 << 2 == 0)
					{
						throw new IndexOutOfRangeException();
					}
					array[3] = text;
					array[4] = "\n  テンプレート: ";
					if (5u >= (uint)array.Length)
					{
						throw new IndexOutOfRangeException();
					}
					array[5] = template;
					Debug.LogError(string.Concat(array));
				}
				return (text2 != null) ? text2 : "null";
			});
		}

		private static bool TryEvaluateExpression(string expr, IReadOnlyDictionary<string, object> roots, out object result)
		{
			return new ExprParser(expr, roots).TryEvaluate(out result);
		}

		private static string TrimTrailingDecimalZeros(string s)
		{
			if ((uint)s.IndexOf('.') >> 31 << 31 == 0)
			{
				return s.TrimEnd('0').TrimEnd('.');
			}
			return s;
		}

		private static int IndexOfTopLevel(string s, char target)
		{
			int num;
			if (s.Length >= 1)
			{
				num = 0;
				bool flag = false;
				int num2 = 0;
				while (true)
				{
					char c = s[num];
					if (flag)
					{
						flag = c != '"';
					}
					else if (c != '"')
					{
						if (c != ']')
						{
							if (c == '[')
							{
								flag = false;
								num2++;
							}
							else if (c != target)
							{
								flag = false;
							}
							else
							{
								if (num2 == 0)
								{
									break;
								}
								flag = false;
							}
						}
						else
						{
							num2 = Math.Max(0, num2 + -1);
							flag = false;
						}
					}
					else
					{
						flag = true;
					}
					if (num + 1 < s.Length)
					{
						num++;
						continue;
					}
					num = -1;
					break;
				}
			}
			else
			{
				num = -1;
			}
			return num;
		}
	}
}

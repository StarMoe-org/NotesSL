using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace App.SkillDescription
{
	internal sealed class ExprParser
	{
		private readonly string _expr;

		private readonly ExprLexer _lex;

		private Tok _cur;

		private readonly IReadOnlyDictionary<string, object> _roots;

		public ExprParser(string s, IReadOnlyDictionary<string, object> roots)
		{
			_expr = s;
			_lex = new ExprLexer(s);
			_cur = _lex.Next();
			_roots = roots;
		}

		private void Eat(TokType t)
		{
			if (_cur.T == t)
			{
				_cur = _lex.Next();
				return;
			}
			throw new Exception($"トークン不一致: 期待={t} 実際={_cur.T}");
		}

		public bool TryEvaluate(out object result)
		{
			try
			{
				result = ParseTop();
				if (_cur.T != TokType.EOF)
				{
					throw new Exception("式の末尾に余分なトークンがあります");
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("[SkillTextFormatter] 式の評価エラー: \"" + _expr + "\"\n" + ((SkillTextFormatter.CurrentContext == null) ? "" : ("  スキル: " + SkillTextFormatter.CurrentContext + "\n")) + "  原因: " + ex.Message);
				List<(string, string)> collectedErrors = SkillTextFormatter.CollectedErrors;
				if (collectedErrors != null)
				{
					string expr = _expr;
					string message = ex.Message;
					(string, string) tuple = default;
					collectedErrors.Add((expr, message));
				}
				result = null;
				return false;
			}
			return true;
		}

		private object ParseTop()
		{
			object obj = ParseTernary();
			if (_cur.T == TokType.Tilde)
			{
				string text;
				while (true)
				{
					Eat(TokType.Tilde);
					text = Convert.ToString(obj, CultureInfo.CurrentCulture) + Convert.ToString(ParseTernary(), CultureInfo.CurrentCulture);
					if (_cur.T != TokType.Tilde)
					{
						break;
					}
					obj = text;
				}
				return text;
			}
			return obj;
		}

		private object ParseTernary()
		{
			object obj = ParseCompare();
			if (_cur.T == TokType.Question)
			{
				Eat(TokType.Question);
				object obj2 = ParseTop();
				Eat(TokType.Colon);
				object obj3 = ParseTop();
				obj = ((PathResolver.ToDouble(obj) == 0.0) ? obj3 : obj2);
			}
			return obj;
		}

		private object ParseCompare()
		{
			object obj = ParseExpr();
			TokType t = _cur.T;
			if ((uint)(t + -9) > 5u)
			{
				return obj;
			}
			Eat(t);
			double num = PathResolver.ToDouble(obj);
			double num2 = PathResolver.ToDouble(ParseExpr());
			double num3;
			if (t <= TokType.LtEq)
			{
				if (t != TokType.Lt)
				{
					if (t != TokType.Gt)
					{
						if (t != TokType.LtEq)
						{
							num3 = 0.0;
						}
						else
						{
							if (num <= num2)
							{
								num3 = 1.0;
								obj = num3;
								return obj;
							}
							num3 = 0.0;
						}
					}
					else
					{
						if (num > num2)
						{
							num3 = 1.0;
							obj = num3;
							return obj;
						}
						num3 = 0.0;
					}
				}
				else
				{
					if (num < num2)
					{
						num3 = 1.0;
						obj = num3;
						return obj;
					}
					num3 = 0.0;
				}
			}
			else if (t != TokType.GtEq)
			{
				if (t != TokType.Eq)
				{
					if (t != TokType.NotEq)
					{
						num3 = 0.0;
					}
					else
					{
						if (num != num2)
						{
							num3 = 1.0;
							obj = num3;
							return obj;
						}
						num3 = 0.0;
					}
				}
				else
				{
					if (num == num2)
					{
						num3 = 1.0;
						obj = num3;
						return obj;
					}
					num3 = 0.0;
				}
			}
			else
			{
				if (num >= num2)
				{
					num3 = 1.0;
					obj = num3;
					return obj;
				}
				num3 = 0.0;
			}
			obj = num3;
			return obj;
		}

		private object ParseExpr()
		{
			object obj = ParseTerm();
			TokType t = _cur.T;
			if ((uint)(t + -3) <= 1u)
			{
				do
				{
					Eat(t);
					double num = PathResolver.ToDouble(obj);
					double num2 = PathResolver.ToDouble(ParseTerm());
					obj = num + ((t != TokType.Plus) ? (-num2) : num2);
					t = _cur.T;
				}
				while ((uint)(t + -3) < 2u);
				return obj;
			}
			return obj;
		}

		private object ParseTerm()
		{
			object obj = ParseFactor();
			TokType t = _cur.T;
			if ((uint)(t + -5) <= 1u)
			{
				do
				{
					Eat(t);
					double num = PathResolver.ToDouble(obj);
					double num2 = PathResolver.ToDouble(ParseFactor());
					obj = ((t != TokType.Mul) ? (num / num2) : (num * num2));
					t = _cur.T;
				}
				while ((uint)(t + -5) < 2u);
				return obj;
			}
			return obj;
		}

		private object ParseFactor()
		{
			TokType t = _cur.T;
			string message;
			object result;
			if (t <= TokType.Plus)
			{
				if (t != TokType.Number)
				{
					if (t != TokType.Path)
					{
						if (t != TokType.Plus)
						{
							message = $"不正な因子: {t}";
							throw new Exception(message);
						}
						Eat(TokType.Plus);
						result = PathResolver.ToDouble(ParseFactor());
					}
					else
					{
						string s = _cur.S;
						Eat(TokType.Path);
						if (!PathResolver.TryResolvePath(s, _roots, out var value, out var diagnostic) || value == null)
						{
							message = "パス解決失敗: " + s + ((diagnostic != null) ? ("\n  詳細: " + diagnostic) : "");
							throw new Exception(message);
						}
						result = value;
					}
				}
				else
				{
					string s2 = _cur.S;
					Eat(TokType.Number);
					result = double.Parse(s2, CultureInfo.InvariantCulture);
				}
			}
			else if (t != TokType.Minus)
			{
				if (t != TokType.LParen)
				{
					if (t != TokType.StringLiteral)
					{
						message = $"不正な因子: {t}";
						throw new Exception(message);
					}
					string s3 = _cur.S;
					Eat(TokType.StringLiteral);
					result = s3;
				}
				else
				{
					Eat(TokType.LParen);
					result = ParseTop();
					Eat(TokType.RParen);
				}
			}
			else
			{
				Eat(TokType.Minus);
				result = -PathResolver.ToDouble(ParseFactor());
			}
			return result;
		}
	}
}

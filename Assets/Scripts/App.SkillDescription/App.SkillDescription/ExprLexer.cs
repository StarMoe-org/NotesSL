namespace App.SkillDescription
{
	internal sealed class ExprLexer
	{
		private readonly string _s;

		private int _i;

		public ExprLexer(string s)
		{
			_s = s;
			_i = 0;
		}

		public Tok Next()
		{
			SkipWs();
			string s = _s;
			int i = _i;
			char c;
			string s2;
			TokType t;
			if (i < s.Length)
			{
				c = s[i];
				if ((uint)(c + -33) <= 30u)
				{
					int i2;
					string s3;
					string s8;
					int i8;
					int i9;
					string s9;
					Tok tok2;
					TokType t3;
					string s7;
					int i7;
					switch (c + -33)
					{
					case 30:
						break;
					case 29:
						i2 = _i;
						s3 = _s;
						_i = i2 + 1;
						if (i2 + 1 < s3.Length)
						{
							if (s3[i2 + 1] != '=')
							{
								s2 = ">";
								t = TokType.Gt;
							}
							else
							{
								_i++;
								s2 = ">=";
								t = TokType.GtEq;
							}
						}
						else
						{
							s2 = ">";
							t = TokType.Gt;
						}
						return new Tok
						{
							T = t,
							S = s2
						};
					case 28:
						s8 = _s;
						i8 = _i;
						if (i8 + 1 >= s8.Length || s8[i8 + 1] != '=')
						{
							goto IL_0769;
						}
						_i += 2;
						s2 = "==";
						t = TokType.Eq;
						return new Tok
						{
							T = t,
							S = s2
						};
					case 27:
						i9 = _i;
						s9 = _s;
						_i = i9 + 1;
						if (i9 + 1 < s9.Length)
						{
							if (s9[i9 + 1] != '=')
							{
								s2 = "<";
								t = TokType.Lt;
							}
							else
							{
								_i++;
								s2 = "<=";
								t = TokType.LtEq;
							}
						}
						else
						{
							s2 = "<";
							t = TokType.Lt;
						}
						return new Tok
						{
							T = t,
							S = s2
						};
					case 25:
						_i++;
						s2 = ":";
						t = TokType.Colon;
						return new Tok
						{
							T = t,
							S = s2
						};
					case 14:
						_i++;
						s2 = "/";
						t = TokType.Div;
						return new Tok
						{
							T = t,
							S = s2
						};
					case 12:
						_i++;
						s2 = "-";
						t = TokType.Minus;
						return new Tok
						{
							T = t,
							S = s2
						};
					case 10:
						_i++;
						s2 = "+";
						t = TokType.Plus;
						return new Tok
						{
							T = t,
							S = s2
						};
					case 9:
						_i++;
						s2 = "*";
						t = TokType.Mul;
						return new Tok
						{
							T = t,
							S = s2
						};
					case 8:
						_i++;
						s2 = ")";
						t = TokType.RParen;
						return new Tok
						{
							T = t,
							S = s2
						};
					case 7:
						_i++;
						s2 = "(";
						t = TokType.LParen;
						return new Tok
						{
							T = t,
							S = s2
						};
					case 1:
						tok2 = ReadStringLiteral();
						t3 = tok2.T;
						s2 = tok2.S;
						t = t3;
						return new Tok
						{
							T = t,
							S = s2
						};
					default:
						s7 = _s;
						i7 = _i;
						if (i7 + 1 >= s7.Length || s7[i7 + 1] != '=')
						{
							goto IL_0769;
						}
						_i += 2;
						s2 = "!=";
						t = TokType.NotEq;
						return new Tok
						{
							T = t,
							S = s2
						};
					case 2:
					case 3:
					case 4:
					case 5:
					case 6:
					case 11:
					case 13:
					case 15:
					case 16:
					case 17:
					case 18:
					case 19:
					case 20:
					case 21:
					case 22:
					case 23:
					case 24:
					case 26:
						goto IL_0769;
					}
					_i++;
					s2 = "?";
					t = TokType.Question;
				}
				else
				{
					if (c != '~')
					{
						goto IL_0769;
					}
					_i++;
					s2 = "~";
					t = TokType.Tilde;
				}
			}
			else
			{
				s2 = "";
				t = TokType.EOF;
			}
			return new Tok
			{
				T = t,
				S = s2
			};
			IL_0769:
			bool flag = char.IsDigit(c);
			if (c == '.' || flag)
			{
				string s4 = _s;
				int i3 = _i;
				int num = i3;
				bool flag2 = false;
				while (num < s4.Length)
				{
					bool flag3 = char.IsDigit(s4[num]);
					num = _i;
					s4 = _s;
					if (!flag3)
					{
						break;
					}
					_i = num + 1;
					num++;
					flag2 = true;
				}
				if (num < s4.Length && s4[num] == '.')
				{
					while (true)
					{
						int i4 = _i;
						string s5 = _s;
						_i = i4 + 1;
						if (i4 + 1 >= s5.Length || !char.IsDigit(s5[i4 + 1]))
						{
							break;
						}
						flag2 = true;
					}
				}
				if (flag2)
				{
					s2 = _s.Substring(i3, _i - i3);
					t = TokType.Number;
					return new Tok
					{
						T = t,
						S = s2
					};
				}
			}
			bool flag4 = IsPathStart(c);
			int i5 = _i;
			_i = i5 + 1;
			if (flag4)
			{
				string s6 = _s;
				int num2 = i5 + 1;
				while (num2 < s6.Length)
				{
					bool flag5 = IsPathChar(s6[num2]);
					s6 = _s;
					if (!flag5)
					{
						break;
					}
					int i6 = _i;
					_i = i6 + 1;
					num2 = i6 + 1;
				}
				s2 = s6.Substring(i5, _i - i5);
				t = TokType.Path;
			}
			else
			{
				Tok tok = Next();
				TokType t2 = tok.T;
				s2 = tok.S;
				t = t2;
			}
			return new Tok
			{
				T = t,
				S = s2
			};
		}

		private Tok ReadStringLiteral()
		{
			int i = _i;
			string s = _s;
			_i = i + 1;
			int num = i + 1;
			while (num < s.Length)
			{
				char c = s[num];
				s = _s;
				if (c == '"')
				{
					break;
				}
				int i2 = _i;
				_i = i2 + 1;
				num = i2 + 1;
			}
			string s2 = s.Substring(i + 1, _i - (i + 1));
			string s3 = _s;
			int i3 = _i;
			if (i3 < s3.Length)
			{
				_i = i3 + 1;
			}
			return new Tok
			{
				T = TokType.StringLiteral,
				S = s2
			};
		}

		private void SkipWs()
		{
			string s = _s;
			int num = _i;
			while (num < s.Length && char.IsWhiteSpace(s[num]))
			{
				int i = _i;
				s = _s;
				_i = i + 1;
				num = i + 1;
			}
		}

		private static bool IsPathStart(char c)
		{
			bool flag = char.IsLetter(c);
			return c == '_' || flag;
		}

		private static bool IsPathChar(char c)
		{
			return ((int)(char.IsLetterOrDigit(c) ? 1 : (((uint)(ushort)(c + (ushort)65490) <= 49u) ? ((738871813865473uL >> c + -46) & 1L) : 0)) & 0xFF) != 0;
		}
	}
}

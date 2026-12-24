using System;
using System.Text.RegularExpressions;
using Fwk.Config;
using UnityEngine;

namespace App.Config
{
	public class AppBaseQualityJudgement : GameBaseQualityJudgement
	{
		internal enum GpuFamily
		{
			Unknown,
			Adreno,
			MaliG,
			Immortalis,
			MaliT,
			MaliUtgard,
			Xclipse,
			PowerVR,
			Tegra,
			Vivante,
			Tensor
		}

		private static readonly Regex AdrenoPattern = new Regex("Adreno\\D*?(\\d{3})(?!\\d)", RegexOptions.IgnoreCase);

		private static readonly Regex ImmortalisPattern = new Regex("Immortalis-G\\s?(\\d{3})(?!\\d)", RegexOptions.IgnoreCase);

		private static readonly Regex MaliGPattern = new Regex("Mali-G\\s?(\\d+)", RegexOptions.IgnoreCase);

		private static readonly Regex MaliTPattern = new Regex("Mali-T\\s?(\\d+)", RegexOptions.IgnoreCase);

		private static readonly Regex MaliUtgardPattern = new Regex("Mali-(\\d{3})", RegexOptions.IgnoreCase);

		private static readonly Regex XclipsePattern = new Regex("Xclipse\\D*?(\\d{3})(?!\\d)", RegexOptions.IgnoreCase);

		private static readonly Regex TensorPattern = new Regex("Tensor\\s?G?(\\d+)", RegexOptions.IgnoreCase);

		public override BaseQualityMode JudgeQualityModeByDeviceSpec()
		{
			int score = EvaluateDeviceSpecScore();
			BaseQualityMode baseQualityMode = ScoreToMode(score);
			BaseQualityMode baseQualityMode2 = ClampToMinJudgedMode(baseQualityMode);
			LogJudgeResult(score, baseQualityMode, baseQualityMode2);
			return baseQualityMode2;
		}

		internal static BaseQualityMode ClampToMinJudgedMode(BaseQualityMode mode)
		{
			return (mode <= BaseQualityMode.Middle) ? BaseQualityMode.Middle : mode;
		}

		internal static BaseQualityMode ScoreToMode(int score)
		{
			return (((score != int.MaxValue) ? score : 3200) < 2400) ? ((BaseQualityMode)(((((score != int.MaxValue) ? score : 3200) > 1899) ? 1 : 0) & 1)) : (((uint)((score != int.MaxValue) ? score : 3200) > 3499u) ? BaseQualityMode.Best : (((uint)((score != int.MaxValue) ? score : 3200) >= 3000u) ? BaseQualityMode.High : BaseQualityMode.Middle));
		}

		protected virtual int EvaluateDeviceSpecScore()
		{
			return EvaluateAndroidScore(SystemInfo.graphicsDeviceName, SystemInfo.processorFrequency, SystemInfo.processorCount, SystemInfo.systemMemorySize);
		}

		internal static int EvaluateAndroidScore(string graphicsDeviceName, int processorFrequencyMhz, int processorCount, int systemMemoryMb)
		{
			return CombineScores(EvaluateGpuScore(graphicsDeviceName), EvaluateCpuScore(processorFrequencyMhz, processorCount), EvaluateMemoryScore(systemMemoryMb));
		}

		internal static int EvaluateGpuScore(string graphicsDeviceName)
		{
			(GpuFamily, int) tuple = ParseGpuName(graphicsDeviceName);
			return GetGpuBaseScore(tuple.Item1, tuple.Item2);
		}

		private static int GetGpuBaseScore(GpuFamily family, int gen)
		{
			int num2;
			int num3;
			bool flag4;
			if (family <= GpuFamily.MaliUtgard)
			{
				if (family <= GpuFamily.MaliG)
				{
					int num;
					bool flag2;
					int num4;
					if (family != GpuFamily.Adreno)
					{
						if (family != GpuFamily.MaliG)
						{
							return 3200;
						}
						if (gen < 77)
						{
							if (gen < 72)
							{
								bool flag = gen < 52;
								num = 1900;
								flag2 = flag;
								num4 = 1650;
								return (!flag2) ? num : num4;
							}
							bool flag3 = (uint)gen < 76u;
							num2 = 2150;
							num3 = 2050;
							flag4 = flag3;
						}
						else
						{
							if ((uint)gen < 100u)
							{
								return (gen != 77) ? 2700 : 2500;
							}
							if ((uint)gen < 615u)
							{
								bool flag5 = (uint)gen < 610u;
								num2 = 2500;
								num3 = 2000;
								flag4 = flag5;
							}
							else
							{
								bool flag6 = (uint)gen < 710u;
								num2 = 3300;
								num3 = 2800;
								flag4 = flag6;
							}
						}
					}
					else if (gen < 650)
					{
						if (gen < 630)
						{
							bool flag7 = gen < 612;
							num = 2000;
							flag2 = flag7;
							num4 = 1650;
							return (!flag2) ? num : num4;
						}
						bool flag8 = (uint)gen < 640u;
						num2 = 2450;
						num3 = 2100;
						flag4 = flag8;
					}
					else if ((uint)gen < 730u)
					{
						if ((uint)gen < 710u)
						{
							bool flag9 = (uint)gen < 660u;
							num2 = 2700;
							num3 = 2550;
							flag4 = flag9;
						}
						else
						{
							bool flag10 = (uint)gen < 725u;
							num2 = 2750;
							num3 = 2500;
							flag4 = flag10;
						}
					}
					else
					{
						if ((uint)gen > 829u)
						{
							return 4000;
						}
						bool flag11 = (uint)gen < 740u;
						num2 = 3700;
						num3 = 3300;
						flag4 = flag11;
					}
					return (!flag4) ? num2 : num3;
				}
				if (family == GpuFamily.Immortalis)
				{
					if (gen > 924)
					{
						return 4000;
					}
					bool flag12 = gen < 715;
					int num = 3700;
					int num4 = 3500;
					return (!flag12) ? num : num4;
				}
				switch (family)
				{
				case GpuFamily.MaliUtgard:
					return 1500;
				case GpuFamily.MaliT:
					return 1650;
				}
			}
			else if (family > GpuFamily.PowerVR)
			{
				if (family == GpuFamily.Tegra)
				{
					return 1700;
				}
				if (family == GpuFamily.Vivante)
				{
					return 1550;
				}
				if (family == GpuFamily.Tensor)
				{
					if (gen > 4)
					{
						return 4000;
					}
					bool flag13 = gen < 2;
					int num = 3300;
					int num4 = 2700;
					return (!flag13) ? num : num4;
				}
			}
			else
			{
				if (family == GpuFamily.Xclipse)
				{
					if (gen < 920)
					{
						bool flag14 = gen < 530;
						int num = 2500;
						int num4 = 2000;
						return (!flag14) ? num : num4;
					}
					bool flag15 = (uint)gen < 940u;
					num2 = 3700;
					num3 = 2700;
					flag4 = flag15;
					return (!flag4) ? num2 : num3;
				}
				if (family == GpuFamily.PowerVR)
				{
					return 1850;
				}
			}
			return 3200;
		}

		internal static int EvaluateCpuScore(int mhz, int processorCount)
		{
			if (processorCount < 8)
			{
				return int.MaxValue;
			}
			if ((uint)(mhz + -1200) > 2400u)
			{
				return int.MaxValue;
			}
			if ((uint)mhz <= 2799u)
			{
				if ((uint)mhz <= 2399u)
				{
					return ((uint)mhz >= 2000u) ? 3100 : 3000;
				}
				return 3700;
			}
			return 4000;
		}

		internal static int EvaluateMemoryScore(int systemMemoryMb)
		{
			if (systemMemoryMb >= 1)
			{
				if ((uint)systemMemoryMb >> 3 <= 1374)
				{
					if ((uint)systemMemoryMb >> 3 <= 874)
					{
						if ((uint)systemMemoryMb >> 5 <= 174)
						{
							if ((uint)systemMemoryMb <= 3599u)
							{
								return ((uint)systemMemoryMb >= 2800u) ? 2000 : 1650;
							}
							return 2600;
						}
						return 3100;
					}
					return 3700;
				}
				return 4000;
			}
			return int.MaxValue;
		}

		internal static int CombineScores(int gpuScore, int cpuScore, int memoryScore)
		{
			int num = Math.Min(gpuScore, Math.Min(cpuScore, memoryScore));
			return (num != int.MaxValue) ? num : 3200;
		}

		private static (GpuFamily family, int generation) ParseGpuName(string name)
		{
			GpuFamily item;
			int item2;
			if (!string.IsNullOrEmpty(name))
			{
				int value2;
				int value3;
				int value4;
				int value5;
				int value6;
				int value7;
				if (TryExtractNumber(name, ImmortalisPattern, out var value))
				{
					item = GpuFamily.Immortalis;
					item2 = value;
				}
				else if (TryExtractNumber(name, MaliGPattern, out value2))
				{
					item = GpuFamily.MaliG;
					item2 = value2;
				}
				else if (TryExtractNumber(name, MaliTPattern, out value3))
				{
					item = GpuFamily.MaliT;
					item2 = value3;
				}
				else if (TryExtractNumber(name, MaliUtgardPattern, out value4))
				{
					item = GpuFamily.MaliUtgard;
					item2 = value4;
				}
				else if (TryExtractNumber(name, TensorPattern, out value5))
				{
					item = GpuFamily.Tensor;
					item2 = value5;
				}
				else if (TryExtractNumber(name, AdrenoPattern, out value6))
				{
					item = GpuFamily.Adreno;
					item2 = value6;
				}
				else if (TryExtractNumber(name, XclipsePattern, out value7))
				{
					item = GpuFamily.Xclipse;
					item2 = value7;
				}
				else if ((uint)name.IndexOf("PowerVR", StringComparison.OrdinalIgnoreCase) >> 31 << 31 == 0)
				{
					if ((uint)name.IndexOf("DXT", StringComparison.OrdinalIgnoreCase) >> 31 << 31 != 0)
					{
						if ((uint)name.IndexOf("CXT", StringComparison.OrdinalIgnoreCase) >> 31 << 31 == 0)
						{
							item = GpuFamily.Tensor;
							item2 = 5;
						}
						else
						{
							item = GpuFamily.PowerVR;
							item2 = 0;
						}
					}
					else
					{
						item = GpuFamily.Tensor;
						item2 = 5;
					}
				}
				else if ((uint)name.IndexOf("Tegra", StringComparison.OrdinalIgnoreCase) >> 31 << 31 == 0)
				{
					item = GpuFamily.Tegra;
					item2 = 0;
				}
				else if ((uint)name.IndexOf("Vivante", StringComparison.OrdinalIgnoreCase) >> 31 << 31 != 0)
				{
					item = GpuFamily.Unknown;
					item2 = 0;
				}
				else
				{
					item = GpuFamily.Vivante;
					item2 = 0;
				}
			}
			else
			{
				item = GpuFamily.Unknown;
				item2 = 0;
			}
			(GpuFamily, int) tuple = default;
			return (family: item, generation: item2);
		}

		private static bool TryExtractNumber(string text, Regex pattern, out int value)
		{
			value = 0;
			Match match = pattern.Match(text);
			if (match.Success)
			{
				return int.TryParse(match.Groups[1].Value, out value);
			}
			return false;
		}

		private static string FormatScore(int score)
		{
			if (score == int.MaxValue)
			{
				return "excluded";
			}
			return ((int)score).ToString();
		}

		private static string FormatMode(BaseQualityMode judgedMode, BaseQualityMode appliedMode)
		{
			if (appliedMode == judgedMode)
			{
				return appliedMode.ToString();
			}
			return $"{appliedMode}(clamped from {judgedMode})";
		}

		private static void LogJudgeResult(int score, BaseQualityMode judgedMode, BaseQualityMode appliedMode)
		{
			string arg = FormatMode(judgedMode, appliedMode);
			string graphicsDeviceName = SystemInfo.graphicsDeviceName;
			(GpuFamily, int) tuple = ParseGpuName(graphicsDeviceName);
			int score2 = EvaluateGpuScore(graphicsDeviceName);
			int score3 = EvaluateCpuScore(SystemInfo.processorFrequency, SystemInfo.processorCount);
			int score4 = EvaluateMemoryScore(SystemInfo.systemMemorySize);
			string text = $"<color=cyan>[QualityJudgement] score={score} mode={arg} ";
			object[] array = new object[4]
			{
				FormatScore(score2),
				null,
				null,
				null
			};
			if (graphicsDeviceName != null && !(graphicsDeviceName is object))
			{
				throw new ArrayTypeMismatchException();
			}
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = graphicsDeviceName;
			array[2] = tuple.Item1;
			object obj = tuple.Item2;
			if (obj != null && !(obj is object))
			{
				throw new ArrayTypeMismatchException();
			}
			if ((uint)array.Length >> 2 << 2 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[3] = obj;
			UnityEngine.Debug.Log(text + string.Format("gpu={0}(\"{1}\" {2} gen={3}) ", array) + $"cpu={FormatScore(score3)}({SystemInfo.processorCount}core {SystemInfo.processorFrequency}MHz) " + $"mem={FormatScore(score4)}({SystemInfo.systemMemorySize}MB)</color>");
		}
	}
}

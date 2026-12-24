using System.Text.RegularExpressions;
using UnityEngine;

namespace Fwk.Config
{
	public class GameBaseQualityJudgement
	{
		public virtual BaseQualityMode JudgeQualityModeByDeviceSpec()
		{
			if (IsBestSpecAndroid())
			{
				return BaseQualityMode.Best;
			}
			if (IsHighSpecAndroid())
			{
				return BaseQualityMode.High;
			}
			if (IsMidSpecAndroid())
			{
				return BaseQualityMode.Middle;
			}
			if (IsLowSpecAndroid())
			{
				return BaseQualityMode.Low;
			}
			return (!IsWorstSpecAndroid()) ? BaseQualityMode.Best : BaseQualityMode.Worst;
		}

		protected virtual bool IsWorstSpecAndroid()
		{
			return SystemInfo.processorFrequency < 1850;
		}

		protected virtual bool IsLowSpecAndroid()
		{
			if (SystemInfo.processorFrequency >= 2350)
			{
				if (IsMaliXXX("G71"))
				{
					return true;
				}
				return IsMaliXXX("T880");
			}
			return true;
		}

		protected virtual bool IsMidSpecAndroid()
		{
			return SystemInfo.processorFrequency > 2799;
		}

		protected virtual bool IsHighSpecAndroid()
		{
			if (IsMidSpecAndroid())
			{
				if (!IsAdrenoEqualOrAbove(640))
				{
					if (IsMaliEqualOrAboveG(77))
					{
						return true;
					}
					return IsXclipseEqualOrAbove(920);
				}
				return true;
			}
			return false;
		}

		protected virtual bool IsBestSpecAndroid()
		{
			if (IsMidSpecAndroid())
			{
				if (!IsAdrenoEqualOrAbove(725))
				{
					if (IsMaliEqualOrAboveG(710))
					{
						return true;
					}
					return IsXclipseEqualOrAbove(940);
				}
				return true;
			}
			return false;
		}

		private bool IsAdrenoEqualOrAbove(int num)
		{
			Match match = Regex.Match(SystemInfo.graphicsDeviceName, "Adreno.*\\s(\\d+)");
			if (match.Success)
			{
				if (!int.TryParse(match.Groups[1].Value, out var result))
				{
					return false;
				}
				if (result < num)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		private bool IsMali()
		{
			if (string.IsNullOrEmpty(SystemInfo.graphicsDeviceName))
			{
				return false;
			}
			return SystemInfo.graphicsDeviceName.Contains("Mali-");
		}

		private bool IsMaliXXX(string ver)
		{
			if (IsMali())
			{
				return SystemInfo.graphicsDeviceName.Equals("Mali-" + ver);
			}
			return false;
		}

		private static bool IsMaliEqualOrAboveG(int num)
		{
			Match match = Regex.Match(SystemInfo.graphicsDeviceName, "Mali-G\\s?(\\d+)");
			if (match.Success)
			{
				if (!int.TryParse(match.Groups[1].Value, out var result))
				{
					return false;
				}
				if (result < num)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		private bool IsXclipseEqualOrAbove(int num)
		{
			Match match = Regex.Match(SystemInfo.graphicsDeviceName, "Xclipse\\s?(\\d+)");
			if (match.Success)
			{
				if (!int.TryParse(match.Groups[1].Value, out var result))
				{
					return false;
				}
				if (result < num)
				{
					return false;
				}
				return true;
			}
			return false;
		}
	}
}

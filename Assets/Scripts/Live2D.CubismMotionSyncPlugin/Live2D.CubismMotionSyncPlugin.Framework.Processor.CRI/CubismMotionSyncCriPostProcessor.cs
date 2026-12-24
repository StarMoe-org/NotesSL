using System;
using Live2D.Cubism.Core;

namespace Live2D.CubismMotionSyncPlugin.Framework.Processor.CRI
{
	public class CubismMotionSyncCriPostProcessor
	{
		public float[] LastSmoothedParameterValues { get; private set; }

		public float[] LastDampedParameterValues { get; private set; }

		private float[] Smooths { get; set; }

		private float[] Dampers { get; set; }

		public void Create(CubismMotionSyncData.SerializableSetting setting)
		{
			LastSmoothedParameterValues = new float[setting.CubismParameters.Length];
			LastDampedParameterValues = new float[setting.CubismParameters.Length];
			Smooths = new float[setting.CubismParameters.Length];
			Dampers = new float[setting.CubismParameters.Length];
			for (int i = 0; i < setting.CubismParameters.Length; i++)
			{
				CubismParameter parameter = setting.CubismParameters[i].Parameter;
				if (parameter == null)
				{
					LastSmoothedParameterValues[i] = float.NaN;
					LastDampedParameterValues[i] = float.NaN;
					continue;
				}
				LastSmoothedParameterValues[i] = parameter.Value;
				LastDampedParameterValues[i] = parameter.Value;
				Smooths[i] = setting.CubismParameters[i].Smooth;
				Dampers[i] = setting.CubismParameters[i].Damper;
			}
		}

		public void ResetState(float[] neutralValues = null)
		{
			float[] array = LastSmoothedParameterValues;
			if (array == null)
			{
				return;
			}
			float[] array2 = LastDampedParameterValues;
			if (array2 == null)
			{
				return;
			}
			int num = array.Length;
			int num2 = array2.Length;
			if (((num >= num2) ? num2 : num) < 1)
			{
				return;
			}
			long num3 = 0L;
			while (true)
			{
				float num4 = ((neutralValues != null) ? ((num3 < neutralValues.Length) ? neutralValues[(nint)num3] : 0f) : 0f);
				if ((uint)num == num3)
				{
					throw new IndexOutOfRangeException();
				}
				array[(nint)num3] = num4;
				if ((uint)num2 == num3)
				{
					throw new IndexOutOfRangeException();
				}
				array2[(nint)num3] = num4;
				if ((uint)((num >= num2) ? num2 : num) == num3 + 1L)
				{
					break;
				}
				num3++;
			}
		}

		public void Delete()
		{
			LastSmoothedParameterValues = null;
			LastDampedParameterValues = null;
			Smooths = null;
			Dampers = null;
		}

		public void Process(CubismParameter[] targetModelParameters, CubismMotionSyncCriAnalysisResult analysisResult)
		{
			if (targetModelParameters.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				if (!(targetModelParameters[(nint)num] == null))
				{
					float num2 = analysisResult.Values[(nint)num];
					if ((uint)(BitConverter.SingleToInt32Bits(num2) & 0x7FFFFFFF) <= 2139095040u)
					{
						float[] array = Smooths;
						if ((uint)num >= (uint)array.Length)
						{
							throw new IndexOutOfRangeException();
						}
						float[] array2 = LastSmoothedParameterValues;
						if ((uint)num >= (uint)array2.Length)
						{
							throw new IndexOutOfRangeException();
						}
						float num3 = array[(nint)num];
						float num4 = (num2 * (100f - num3) + num3 * array2[(nint)num]) / 100f;
						float[] array3 = Dampers;
						array2[(nint)num] = num4;
						if ((uint)num >= (uint)array3.Length)
						{
							throw new IndexOutOfRangeException();
						}
						float[] array4 = LastDampedParameterValues;
						float num5 = array4[(nint)num];
						float num6 = array3[(nint)num];
						array4[(nint)num] = ((!(Math.Abs(num4 - num5) < num6)) ? num4 : num5);
					}
				}
				if (num + 1L >= targetModelParameters.Length)
				{
					break;
				}
				num++;
			}
		}
	}
}

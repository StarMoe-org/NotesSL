using System;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework
{
	public class CubismParameterStore : MonoBehaviour, ICubismUpdatable
	{
		private float[] _parameterValues;

		private float[] _partOpacities;

		private CubismParameter[] DestinationParameters { get; set; }

		private CubismPart[] DestinationParts { get; set; }

		[HideInInspector]
		public bool HasUpdateController { get; set; }

		public int ExecutionOrder => CubismUpdateExecutionOrder.CubismParameterStoreSaveParameters;

		public void Refresh()
		{
			if (DestinationParameters == null)
			{
				DestinationParameters = this.FindCubismModel().Parameters;
			}
			if (DestinationParts == null)
			{
				DestinationParts = this.FindCubismModel().Parts;
			}
			HasUpdateController = GetComponent<CubismUpdateController>() != null;
			SaveParameters();
		}

		public void OnLateUpdate()
		{
			if (HasUpdateController)
			{
				SaveParameters();
			}
		}

		public void SaveParameters()
		{
			if (!enabled)
			{
				return;
			}
			CubismParameter[] array = DestinationParameters;
			if (array != null && _parameterValues == null)
			{
				_parameterValues = new float[array.Length];
			}
			float[] parameterValues = _parameterValues;
			if (parameterValues != null)
			{
				int num = parameterValues.Length;
				if (num >= 1)
				{
					CubismParameter[] array2 = DestinationParameters;
					int num2 = array2.Length;
					long num3 = 0L;
					long num4 = 0L;
					while (true)
					{
						if (num2 == 0)
						{
							throw new IndexOutOfRangeException();
						}
						parameterValues[(nint)num4] = array2[(nint)num3].Value;
						if (num == 1)
						{
							break;
						}
						num2 += -1;
						num3++;
						num4++;
						num += -1;
					}
				}
			}
			CubismPart[] array3 = DestinationParts;
			if (array3 != null && _partOpacities == null)
			{
				_partOpacities = new float[array3.Length];
			}
			float[] partOpacities = _partOpacities;
			if (partOpacities == null)
			{
				return;
			}
			int num5 = partOpacities.Length;
			if (num5 < 1)
			{
				return;
			}
			CubismPart[] array4 = DestinationParts;
			int num6 = array4.Length;
			long num7 = 0L;
			long num8 = 0L;
			while (true)
			{
				if (num6 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				partOpacities[(nint)num8] = array4[(nint)num7].Opacity;
				if (num5 == 1)
				{
					break;
				}
				num6 += -1;
				num7++;
				num8++;
				num5 += -1;
			}
		}

		public void RestoreParameters()
		{
			if (!enabled)
			{
				return;
			}
			float[] parameterValues = _parameterValues;
			if (parameterValues != null)
			{
				long num = 0L;
				while (true)
				{
					int num2 = parameterValues.Length;
					if (num >= num2)
					{
						break;
					}
					CubismParameter[] array = DestinationParameters;
					if ((uint)num >= (uint)array.Length)
					{
						throw new IndexOutOfRangeException();
					}
					if ((uint)num >= (uint)num2)
					{
						throw new IndexOutOfRangeException();
					}
					array[(nint)num].OverrideValue(parameterValues[(nint)num]);
					parameterValues = _parameterValues;
					num++;
				}
			}
			float[] partOpacities = _partOpacities;
			if (partOpacities == null)
			{
				return;
			}
			int num3 = partOpacities.Length;
			if (num3 < 1)
			{
				return;
			}
			CubismPart[] array2 = DestinationParts;
			int num4 = array2.Length;
			long num5 = 0L;
			long num6 = 0L;
			while (true)
			{
				if (num4 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				CubismPart cubismPart = array2[(nint)num5];
				if (cubismPart is null)
				{
					throw new NullReferenceException();
				}
				cubismPart.Opacity = partOpacities[(nint)num6];
				if (num3 == 1)
				{
					break;
				}
				num4 += -1;
				num5++;
				num6++;
				num3 += -1;
			}
		}

		private void OnEnable()
		{
			Refresh();
		}
	}
}

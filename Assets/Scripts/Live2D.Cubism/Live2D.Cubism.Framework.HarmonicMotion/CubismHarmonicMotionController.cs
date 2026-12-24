using System;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework.HarmonicMotion
{
	public sealed class CubismHarmonicMotionController : MonoBehaviour, ICubismUpdatable
	{
		[SerializeField]
		public CubismParameterBlendMode BlendMode = CubismParameterBlendMode.Additive;

		[SerializeField]
		public float[] ChannelTimescales;

		private CubismHarmonicMotionParameter[] Sources { get; set; }

		private CubismParameter[] Destinations { get; set; }

		[HideInInspector]
		public bool HasUpdateController { get; set; }

		public int ExecutionOrder => CubismUpdateExecutionOrder.CubismHarmonicMotionController;

		public void Refresh()
		{
			Sources = this.FindCubismModel().Parameters.GetComponentsMany<CubismHarmonicMotionParameter>();
			Destinations = new CubismParameter[Sources.Length];
			CubismHarmonicMotionParameter[] array = Sources;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				int num3 = array.Length;
				if (num >= num3)
				{
					break;
				}
				if ((uint)num >= (uint)num3)
				{
					throw new IndexOutOfRangeException();
				}
				CubismHarmonicMotionParameter cubismHarmonicMotionParameter = array[(nint)num2];
				CubismParameter[] array2 = Destinations;
				CubismParameter component = cubismHarmonicMotionParameter.GetComponent<CubismParameter>();
				if ((uint)num >= (uint)array2.Length)
				{
					throw new IndexOutOfRangeException();
				}
				array2[(nint)num2] = component;
				array = Sources;
				num++;
				num2++;
			}
			HasUpdateController = GetComponent<CubismUpdateController>() != null;
		}

		public void OnLateUpdate()
		{
			if (!enabled)
			{
				return;
			}
			CubismHarmonicMotionParameter[] array = Sources;
			if (array == null)
			{
				return;
			}
			int num = 4;
			long num2 = 4L;
			while (true)
			{
				int num3 = array.Length;
				if (num + -4 >= num3)
				{
					return;
				}
				if ((uint)(num + -4) >= (uint)num3)
				{
					throw new IndexOutOfRangeException();
				}
				array[(nint)(num2 + -4L)].Play(ChannelTimescales);
				CubismParameter[] array2 = Destinations;
				if ((uint)(num + -4) >= (uint)array2.Length)
				{
					throw new IndexOutOfRangeException();
				}
				CubismHarmonicMotionParameter[] array3 = Sources;
				if ((uint)(num + -4) >= (uint)array3.Length)
				{
					throw new IndexOutOfRangeException();
				}
				CubismHarmonicMotionParameter cubismHarmonicMotionParameter = array3[(nint)(num2 + -4L)];
				if (cubismHarmonicMotionParameter is null)
				{
					break;
				}
				array2[(nint)(num2 + -4L)].BlendToValue(BlendMode, cubismHarmonicMotionParameter.Evaluate());
				array = Sources;
				num++;
				num2++;
			}
			throw new NullReferenceException();
		}

		public void Play(int channel)
		{
			ChannelTimescales[channel] = 1f;
		}

		public void Stop(int channel)
		{
			ChannelTimescales[channel] = 0f;
		}

		private void Start()
		{
			Refresh();
		}

		private void Reset()
		{
			ChannelTimescales = new float[1];
			ChannelTimescales[0] = 1f;
		}
	}
}

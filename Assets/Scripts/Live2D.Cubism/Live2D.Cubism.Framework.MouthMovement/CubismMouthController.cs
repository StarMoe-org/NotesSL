using System;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework.MouthMovement
{
	public sealed class CubismMouthController : MonoBehaviour, ICubismUpdatable
	{
		[SerializeField]
		public CubismParameterBlendMode BlendMode = CubismParameterBlendMode.Multiply;

		[SerializeField]
		[Range(0f, 1f)]
		public float MouthOpening;

		private CubismParameter[] Destinations { get; set; }

		[HideInInspector]
		public bool HasUpdateController { get; set; }

		public int ExecutionOrder => CubismUpdateExecutionOrder.CubismMouthController;

		public void Refresh()
		{
			CubismModel cubismModel = this.FindCubismModel();
			if (cubismModel == null)
			{
				return;
			}
			CubismMouthParameter[] componentsMany = cubismModel.Parameters.GetComponentsMany<CubismMouthParameter>();
			Destinations = new CubismParameter[componentsMany.Length];
			int num = componentsMany.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new IndexOutOfRangeException();
					}
					CubismMouthParameter cubismMouthParameter = componentsMany[(nint)num3];
					CubismParameter[] array = Destinations;
					CubismParameter component = cubismMouthParameter.GetComponent<CubismParameter>();
					if ((uint)num2 >= (uint)array.Length)
					{
						throw new IndexOutOfRangeException();
					}
					array[(nint)num3] = component;
					num = componentsMany.Length;
					if (num2 + 1 >= num)
					{
						break;
					}
					num2++;
					num3++;
				}
				HasUpdateController = GetComponent<CubismUpdateController>() != null;
			}
			else
			{
				HasUpdateController = GetComponent<CubismUpdateController>() != null;
			}
		}

		public void OnLateUpdate()
		{
			if (enabled)
			{
				Destinations?.BlendToValue(BlendMode, MouthOpening);
			}
		}

		private void Start()
		{
			Refresh();
		}
	}
}

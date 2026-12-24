using System;
using Live2D.Cubism.Framework;
using UnityEngine;

namespace Live2DAnimation
{
	internal sealed class EyeBlinkStopNeutralizer : MonoBehaviour, ICubismUpdatable
	{
		private Action _neutralizeEyeBlink;

		public int ExecutionOrder => CubismUpdateExecutionOrder.CubismParameterStoreSaveParameters + -1;

		internal void Setup(Action neutralizeEyeBlink)
		{
			_neutralizeEyeBlink = neutralizeEyeBlink;
		}

		public void OnLateUpdate()
		{
			_neutralizeEyeBlink?.Invoke();
		}
	}
}

using System;
using Live2D.Cubism.Framework;
using UnityEngine;

namespace Live2DAnimation
{
	internal sealed class AdvLipSyncLateApplier : MonoBehaviour, ICubismUpdatable
	{
		private Action _applyBeforePhysics;

		public int ExecutionOrder => CubismUpdateExecutionOrder.CubismPhysicsController + -1;

		internal void Setup(Action applyBeforePhysics)
		{
			_applyBeforePhysics = applyBeforePhysics;
		}

		public void OnLateUpdate()
		{
			_applyBeforePhysics?.Invoke();
		}
	}
}

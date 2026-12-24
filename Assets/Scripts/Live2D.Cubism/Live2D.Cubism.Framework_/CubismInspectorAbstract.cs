using UnityEngine;

namespace Live2D.Cubism.Framework
{
	public abstract class CubismInspectorAbstract : MonoBehaviour, ICubismUpdatable
	{
		public abstract int ExecutionOrder { get; }

		public abstract void OnLateUpdate();
	}
}

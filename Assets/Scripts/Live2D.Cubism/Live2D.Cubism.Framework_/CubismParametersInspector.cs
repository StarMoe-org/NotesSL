namespace Live2D.Cubism.Framework
{
	public sealed class CubismParametersInspector : CubismInspectorAbstract
	{
		public override int ExecutionOrder => CubismUpdateExecutionOrder.CubismParametersInspector;

		public override void OnLateUpdate()
		{
		}
	}
}

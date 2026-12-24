namespace Live2D.Cubism.Framework
{
	public sealed class CubismPartsInspector : CubismInspectorAbstract
	{
		public override int ExecutionOrder => CubismUpdateExecutionOrder.CubismPartsInspector;

		public override void OnLateUpdate()
		{
		}
	}
}

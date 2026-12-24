namespace Live2D.Cubism.Framework
{
	public interface ICubismUpdatable
	{
		int ExecutionOrder { get; }

		void OnLateUpdate();
	}
}

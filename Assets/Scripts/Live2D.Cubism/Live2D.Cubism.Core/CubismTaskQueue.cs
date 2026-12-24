namespace Live2D.Cubism.Core
{
	public static class CubismTaskQueue
	{
		public delegate void CubismTaskHandler(ICubismTask task);

		public static CubismTaskHandler OnTask;

		internal static void Enqueue(ICubismTask task)
		{
			CubismTaskHandler onTask = OnTask;
			if (onTask != null)
			{
				onTask(task);
			}
			else
			{
				task.Execute();
			}
		}
	}
}

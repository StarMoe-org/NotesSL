using Live2DAnimation;

namespace App.Live.Presenter
{
	public sealed class DistributeUpdateController
	{
		private float _minFps = 15f;

		private bool _isMeasuring;

		private readonly ILive2DUpdateScheduler _live2DUpdateScheduler;

		public DistributeUpdateController(ILive2DUpdateScheduler live2DUpdateScheduler)
		{
			_live2DUpdateScheduler = live2DUpdateScheduler;
		}

		public void SetUpdateRate(float initialDistributedUpdateRate)
		{
			_live2DUpdateScheduler.ResetDistributedUpdateRate();
			_live2DUpdateScheduler.SetDistributedUpdateRate(initialDistributedUpdateRate);
			_minFps = initialDistributedUpdateRate;
		}

		public void StartMeasure()
		{
			_isMeasuring = true;
		}

		public void StopMeasure()
		{
			_isMeasuring = false;
		}

		public void ManualUpdate(float deltaTime)
		{
		}
	}
}

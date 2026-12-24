namespace DG.Tweening.Core
{
	internal class SequenceCallback : ABSSequentiable
	{
		public SequenceCallback(float sequencedPosition, TweenCallback callback)
		{
			onStart = callback;
			tweenType = TweenType.Callback;
			base.sequencedPosition = sequencedPosition;
		}
	}
}

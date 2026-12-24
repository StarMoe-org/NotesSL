using System.Collections.Generic;

namespace Live2D.Cubism.Framework.MotionFade
{
	public interface ICubismFadeState
	{
		List<CubismFadePlayingMotion> GetPlayingMotions();

		float GetLayerWeight();

		bool GetStateTransitionFinished();

		void StopAnimation(int index);
	}
}

using System.Collections.Generic;
using App.LiveBase;

namespace App.Live
{
	public interface IGekisouCountDownView
	{
		void Initialize(IReadOnlyList<IReadOnlyGekisouRange> ranges);

		void StateInitialize();

		void ManualUpdate(IReadOnlyLiveFrameResult frameResult);

		void SetScale(float scale);
	}
}

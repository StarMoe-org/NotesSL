using FTLiveSimulator;

namespace App.LiveLogic
{
	public interface ILiveInputProvider
	{
		ILiveSimulateInput Update(int currentTimeMs, float deltaTime);
	}
}

using App.Master;
using App.Utility;

namespace FTLiveSimulator
{
	public interface IReadOnlyLiveHapticFeedbackParameter
	{
		bool IsVibrationEnabled { get; }

		ref readonly HapticPlayConfig GetConfig(LiveHapticType type);
	}
}

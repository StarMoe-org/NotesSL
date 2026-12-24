using App.LiveLogic;

namespace App.Live
{
	public interface IComboCutInSequencer : ICancelableLiveSequence, ILivePausable
	{
		void SetMembers(IMemberDataContainer memberDataContainer);

		void ManualUpdate(IReadOnlyLiveFrameResult frameResult);

		void UpdateExitOnly();

		void ResetImmediate();
	}
}

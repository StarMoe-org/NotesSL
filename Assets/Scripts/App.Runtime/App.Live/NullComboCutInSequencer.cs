using App.LiveLogic;

namespace App.Live
{
	public sealed class NullComboCutInSequencer : IComboCutInSequencer, ICancelableLiveSequence, ILivePausable
	{
		public static readonly NullComboCutInSequencer Instance = new NullComboCutInSequencer();

		private NullComboCutInSequencer()
		{
		}

		public void SetMembers(IMemberDataContainer memberDataContainer)
		{
		}

		public void ManualUpdate(IReadOnlyLiveFrameResult frameResult)
		{
		}

		public void UpdateExitOnly()
		{
		}

		public void ResetImmediate()
		{
		}

		public bool IsPlayingSequence()
		{
			return false;
		}

		public void CancelSequence()
		{
		}

		public void Pause()
		{
		}

		public void Resume()
		{
		}
	}
}

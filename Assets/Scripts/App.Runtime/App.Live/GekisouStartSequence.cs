using App.LiveLogic.Gekisou;

namespace App.Live
{
	public class GekisouStartSequence
	{
		private readonly LiveSoundPlayer _player;

		private bool _isVoiceEnabled = true;

		public GekisouStartSequence(ILiveDataContainer container, LiveSoundPlayer soundPlayer)
		{
			_player = soundPlayer;
		}

		public void ManualUpdate(IReadOnlyLiveFrameResult frameResult)
		{
			if (_isVoiceEnabled)
			{
				IReadOnlyGekisouRangeState currentGekisouRangeState = frameResult.GekisouFrameResult.GetCurrentGekisouRangeState();
				if (currentGekisouRangeState.SimulateState == GekisouRangeSimulateState.RangeStartFrame)
				{
					long characterID = frameResult.PresentationFrameResult.GekisouSkillExecutorMember.CharacterID;
					_player.PlayGekisouVoiceSound(characterID, currentGekisouRangeState.GekisouRange.GekisouMissionType);
				}
			}
		}
	}
}

using System;
using App.LiveBase;

namespace App.LiveLogic.Gekisou
{
	public interface IReadOnlyGekisouFrameResult : IGekisouNoteParameterGetter
	{
		int SimulateTimeMs { get; }

		int CurrentPlayingGekisouRangeIndex { get; }

		int CompletedGekisouCount { get; }

		float CurrentComboBonus { get; }

		float CurrentJustCountBonus { get; }

		ReadOnlySpan<int> CurrentFrameStateUpdateRangeIndexList { get; }

		ReadOnlySpan<int> CurrentFrameParameterUpdateRangeIndexList { get; }

		LuckEventFrameResult LuckEvent { get; }

		GekisouComboEventFrameResult ComboEvent { get; }

		GekisouJustCountEventFrameResult JustCountEvent { get; }

		int GetGekisouStartTimeMs(int index);

		int GetGekisouEndTimeMs(int index);

		IReadOnlyGekisouRangeState GetGekisouRangeState(int index);

		GekisouRangeSimulateState GetGekisouSimulateState(int index);

		GekisouMissionType GetGekisouMissionType(int index);
	}
}

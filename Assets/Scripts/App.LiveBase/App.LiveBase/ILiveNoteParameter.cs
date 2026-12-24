namespace App.LiveBase
{
	public interface ILiveNoteParameter
	{
		NoteExType NoteExType { get; }

		bool IsAssistJudgement { get; }
	}
}

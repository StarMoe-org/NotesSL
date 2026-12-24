using App.LiveBase;

namespace App.LiveLogic
{
	public interface INoteParameterGetter
	{
		ILiveNoteParameter GetNoteParameter(int noteId);
	}
}

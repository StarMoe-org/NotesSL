using Cysharp.Text;
using Fwk.Sound;

namespace App.Sound
{
	public static class LiveSoundCategoryNames
	{
		public static readonly string LiveBgm = ZString.Concat("Live", SoundCategory.Bgm.ToString());

		public static readonly string LiveSe = ZString.Concat("Live", SoundCategory.Se.ToString());

		public static readonly string LiveVoice = ZString.Concat("Live", SoundCategory.Voice.ToString());

		public static readonly string LiveNotesSe = ZString.Concat("Live", SoundCategory.NotesSe.ToString());
	}
}

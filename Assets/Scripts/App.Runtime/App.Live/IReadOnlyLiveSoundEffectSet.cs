using System.Collections.Generic;
using App.Master;

namespace App.Live
{
	public interface IReadOnlyLiveSoundEffectSet
	{
		IReadOnlyDictionary<LiveSeType, long> SoundEffectMap { get; }

		IReadOnlyDictionary<LiveNoteSeType, long> NoteSeMap { get; }

		IReadOnlyDictionary<LiveNoteSeType, float> NoteSeVolumeMap { get; }

		IReadOnlyDictionary<LiveNoteSeType, bool> NoteSeMuteMap { get; }

		long GekisouTraceSeId { get; }

		float GekisouTraceVolume { get; }

		bool GekisouTraceMute { get; }

		IReadOnlyLiveCharacterVoiceSet CharacterVoiceSet { get; }
	}
}

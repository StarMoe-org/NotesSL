using System.Collections.Generic;
using App.Live;
using App.Master;

namespace App
{
	public sealed class LiveSESettings : IReadOnlyLiveSoundEffectSet
	{
		public IReadOnlyDictionary<LiveSeType, long> SoundEffectMap { get; }

		public IReadOnlyDictionary<LiveNoteSeType, long> NoteSeMap { get; }

		public IReadOnlyDictionary<LiveNoteSeType, float> NoteSeVolumeMap { get; }

		public IReadOnlyDictionary<LiveNoteSeType, bool> NoteSeMuteMap { get; }

		public long GekisouTraceSeId { get; }

		public float GekisouTraceVolume { get; }

		public bool GekisouTraceMute { get; }

		public IReadOnlyLiveCharacterVoiceSet CharacterVoiceSet { get; }

		public LiveSESettings(IReadOnlyDictionary<LiveSeType, long> soundEffectMap, IReadOnlyDictionary<LiveNoteSeType, long> noteSeMap, IReadOnlyDictionary<LiveNoteSeType, float> noteSeVolumeMap, IReadOnlyDictionary<LiveNoteSeType, bool> noteSeMuteMap, long gekisouTraceSeId, float gekisouTraceVolume, bool gekisouTraceMute, IReadOnlyLiveCharacterVoiceSet characterVoiceSet)
		{
			SoundEffectMap = soundEffectMap;
			NoteSeMap = noteSeMap;
			NoteSeVolumeMap = noteSeVolumeMap;
			NoteSeMuteMap = noteSeMuteMap;
			CharacterVoiceSet = characterVoiceSet;
			GekisouTraceSeId = gekisouTraceSeId;
			GekisouTraceVolume = gekisouTraceVolume;
			GekisouTraceMute = gekisouTraceMute;
		}
	}
}

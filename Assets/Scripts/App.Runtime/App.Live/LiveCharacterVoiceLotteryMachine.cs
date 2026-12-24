using System.Collections.Generic;
using App.CharacterVoice;
using App.Master;
using Fwk.Generic;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.Live
{
	public class LiveCharacterVoiceLotteryMachine
	{
		public static MasterLiveStartCharacterVoice LotteryStartVoice(IReadOnlyList<long> targetsCharacterIds)
		{
			long targetCharacterId = targetsCharacterIds[Random.Range(0, targetsCharacterIds.Count)];
			MasterLoader ml = SingletonBase<MasterLoader>.Instance;
			ValueEnumerable<Where<SelectWhere<FromEnumerable<long>, long, MasterLiveStartCharacterVoice>, MasterLiveStartCharacterVoice>, MasterLiveStartCharacterVoice> source = from id in ml.GetAllLiveStartCharacterVoiceIDs().AsValueEnumerable()
				select ml.GetLiveStartCharacterVoice(id) into voice
				where voice.CharacterId == targetCharacterId
				where !CharacterVoiceUtility.IsLocked(voice)
				select voice;
			return source.ElementAt(Random.Range(0, source.Count()));
		}

		public static void LotteryFinishVoice(IReadOnlyList<long> targetsCharacterIds, out MasterCharacterVoice clearVoice, out MasterCharacterVoice fullComboVoice, out MasterCharacterVoice allPerfectVoice)
		{
			MasterCharacterVoice[] array = (from voice in GetTargetVoicesForCharacter(targetsCharacterIds[Random.Range(0, targetsCharacterIds.Count)]).AsValueEnumerable()
				where voice.Type == CharacterVoiceType.LiveClear
				select voice).ToArray();
			int num = array.Length;
			clearVoice = ((num != 0) ? array[Random.Range(0, num)] : null);
			MasterCharacterVoice[] array2 = (from voice in GetTargetVoicesForCharacter(targetsCharacterIds[Random.Range(0, targetsCharacterIds.Count)]).AsValueEnumerable()
				where voice.Type == CharacterVoiceType.LiveFullCombo
				select voice).ToArray();
			int num2 = array2.Length;
			fullComboVoice = ((num2 != 0) ? array2[Random.Range(0, num2)] : null);
			MasterCharacterVoice[] array3 = (from voice in GetTargetVoicesForCharacter(targetsCharacterIds[Random.Range(0, targetsCharacterIds.Count)]).AsValueEnumerable()
				where voice.Type == CharacterVoiceType.LiveAllPerfect
				select voice).ToArray();
			int num3 = array3.Length;
			allPerfectVoice = ((num3 != 0) ? array3[Random.Range(0, num3)] : null);
		}

		private static IReadOnlyList<MasterCharacterVoice> GetTargetVoicesForCharacter(long characterId)
		{
			MasterLoader ml = SingletonBase<MasterLoader>.Instance;
			return (from id in ml.GetAllCharacterVoiceIDs().AsValueEnumerable()
				select ml.GetCharacterVoice(id) into voice
				where voice.CharacterId == characterId
				select voice).ToArray();
		}
	}
}

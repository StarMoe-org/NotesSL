using Fwk.Generic;
using UnityEngine;

namespace Fwk.UI
{
	[CreateAssetMenu(fileName = "UISoundEffectCatalog", menuName = "ScriptableObjects/UICatalog/UISoundEffectCatalog")]
	public class UISoundEffectCatalog : ScriptableObject
	{
		[SerializeField]
		private SerializedDictionary<UISoundEffectType, long> _soundEffectMap = new SerializedDictionary<UISoundEffectType, long>();

		public long GetSoundId(UISoundEffectType type)
		{
			if (_soundEffectMap.TryGetValue(type, out var value))
			{
				return value;
			}
			Debug.LogWarning($"SoundEffectCatalog: Not found UISoundEffectType! type:{type}");
			return 0L;
		}
	}
}

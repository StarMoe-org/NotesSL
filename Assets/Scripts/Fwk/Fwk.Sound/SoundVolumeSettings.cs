using System.Collections.Generic;
using UnityEngine;

namespace Fwk.Sound
{
	[CreateAssetMenu(fileName = "SoundVolumeSettings", menuName = "Sound/SoundVolumeSettings")]
	public class SoundVolumeSettings : ScriptableObject
	{
		[SerializeField]
		private List<SoundVolumeData> _collection = new List<SoundVolumeData>();

		private readonly Dictionary<string, SoundVolumeData> _soundVolumeDataMap = new Dictionary<string, SoundVolumeData>();

		public List<SoundVolumeData> Collection => _collection;

		private void OnEnable()
		{
			_soundVolumeDataMap.Clear();
			foreach (SoundVolumeData item in _collection)
			{
				bool flag = _soundVolumeDataMap.TryAdd(item.CategoryName, item);
			}
		}

		public SoundVolumeData Get(string category)
		{
			return _soundVolumeDataMap.GetValueOrDefault(category);
		}
	}
}

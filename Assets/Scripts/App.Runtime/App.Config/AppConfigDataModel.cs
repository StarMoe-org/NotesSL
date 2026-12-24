using System;
using UnityEngine;

namespace App.Config
{
	[Serializable]
	public class AppConfigDataModel
	{
		[field: SerializeField]
		public float LiveBgmSoundVolume { get; set; } = 1f;

		[field: SerializeField]
		public float LiveSeSoundVolume { get; set; } = 1f;

		[field: SerializeField]
		public float LiveVoiceSoundVolume { get; set; } = 1f;

		[field: SerializeField]
		public float LiveNotesSeSoundVolume { get; set; } = 1f;

		[field: SerializeField]
		public float BluetoothLiveBgmSoundVolume { get; set; } = 1f;

		[field: SerializeField]
		public float BluetoothLiveSeSoundVolume { get; set; } = 1f;

		[field: SerializeField]
		public float BluetoothLiveVoiceSoundVolume { get; set; } = 1f;

		[field: SerializeField]
		public float BluetoothLiveNotesSeSoundVolume { get; set; } = 1f;
	}
}

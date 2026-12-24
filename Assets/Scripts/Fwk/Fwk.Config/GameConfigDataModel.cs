using System;
using UnityEngine;

namespace Fwk.Config
{
	[Serializable]
	public class GameConfigDataModel : IGameConfigDataModel
	{
		[field: SerializeField]
		public FrameRateMode FrameRateMode { get; set; } = FrameRateMode.FPS60;

		[field: SerializeField]
		public float MasterSoundVolume { get; set; } = 1f;

		[field: SerializeField]
		public float BgmSoundVolume { get; set; } = 1f;

		[field: SerializeField]
		public float SeSoundVolume { get; set; } = 1f;

		[field: SerializeField]
		public float VoiceSoundVolume { get; set; } = 1f;

		[field: SerializeField]
		public float MovieSoundVolume { get; set; } = 1f;
	}
}

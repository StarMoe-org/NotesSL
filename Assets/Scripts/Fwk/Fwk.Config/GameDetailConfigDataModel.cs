using System;
using UnityEngine;

namespace Fwk.Config
{
	[Serializable]
	public sealed class GameDetailConfigDataModel : IGameDetailConfigDataModel
	{
		[field: SerializeField]
		public int ResolutionBaseLengthMax { get; set; } = 1920;

		[field: SerializeField]
		public DecorationMode DecorationMode { get; set; } = DecorationMode.On;

		[field: SerializeField]
		public EffectMode EffectMode { get; set; } = EffectMode.On;

		[field: SerializeField]
		public CameraAntialiasingMode CameraAntialiasingMode { get; set; } = CameraAntialiasingMode.On;
	}
}

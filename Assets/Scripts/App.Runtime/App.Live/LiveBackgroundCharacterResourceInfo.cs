using System.Collections.Generic;
using App.Master;
using Live2DAnimation;

namespace App.Live
{
	public class LiveBackgroundCharacterResourceInfo
	{
		public Live2DCharacterController Controller { get; }

		public List<LiveCharacterInstrumentType> InstrumentTypes { get; }

		public MasterLiveCharacterOption Option { get; }

		public bool IsHighRarity { get; set; }

		public LiveBackgroundCharacterResourceInfo(Live2DCharacterController controller, List<LiveCharacterInstrumentType> instrumentTypes, MasterLiveCharacterOption option = null, bool isHighRarity = false)
		{
			Controller = controller;
			InstrumentTypes = instrumentTypes;
			Option = option;
			IsHighRarity = isHighRarity;
		}
	}
}

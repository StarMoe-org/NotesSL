using System;
using MessagePack;

namespace App.Options
{
	[Serializable]
	[MessagePackObject(false)]
	public class OptionData
	{
		[Key(0)]
		public int CurrentPresetIndex;

		[Key(1)]
		public OptionPresetData Preset1;

		[Key(2)]
		public OptionPresetData Preset2;

		[Key(3)]
		public OptionPresetData Preset3;

		[Key(4)]
		public int OptionVersion;

		[Key(5)]
		public bool IsQualitySettingSynced;

		public static OptionData CreateDefault()
		{
			OptionData optionData = new OptionData();
			optionData.CurrentPresetIndex = 0;
			OptionPresetData optionPresetData = new OptionPresetData();
			optionPresetData.PresetName = "EmptyPreset";
			optionData.Preset1 = optionPresetData;
			OptionPresetData optionPresetData2 = new OptionPresetData();
			optionPresetData2.PresetName = "EmptyPreset";
			optionData.Preset2 = optionPresetData2;
			OptionPresetData optionPresetData3 = new OptionPresetData();
			optionPresetData3.PresetName = "EmptyPreset";
			optionData.Preset3 = optionPresetData3;
			optionData.OptionVersion = 1;
			return optionData;
		}

		public OptionPresetData GetCurrentPreset()
		{
			return CurrentPresetIndex switch
			{
				0 => Preset1, 
				1 => Preset2, 
				2 => Preset3, 
				_ => null, 
			};
		}
	}
}

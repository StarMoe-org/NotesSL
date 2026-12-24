using System.Collections.Generic;
using System.Linq;

namespace App.Options
{
	public static class OptionInitializer
	{
		public static OptionData CreateFromDefaults(IReadOnlyList<IOptionPresetDefault> presetDefaults, IReadOnlyList<IOptionItemDefault> defaults)
		{
			if (defaults != null)
			{
				Dictionary<int, IEnumerable<IOptionItemDefault>> dictionary = (from d in defaults
					group d by d.PresetId).ToDictionary((IGrouping<int, IOptionItemDefault> g) => g.Key, (IGrouping<int, IOptionItemDefault> g) => g.AsEnumerable());
				OptionData optionData = new OptionData();
				optionData.CurrentPresetIndex = 0;
				{
					foreach (IOptionPresetDefault presetDefault in presetDefaults)
					{
						int presetId = presetDefault.PresetId;
						OptionPresetData optionPresetData = CreatePresetFromDefaults(presetDefault.PresetName, (!dictionary.TryGetValue(presetId, out var value)) ? ((IOptionItemDefault[])Enumerable.Empty<IOptionItemDefault>()) : value);
						switch (presetId)
						{
						case 3:
							optionData.Preset3 = optionPresetData;
							break;
						case 2:
							optionData.Preset2 = optionPresetData;
							break;
						case 1:
							optionData.Preset1 = optionPresetData;
							break;
						}
					}
					return optionData;
				}
			}
			return OptionData.CreateDefault();
		}

		private static OptionPresetData CreatePresetFromDefaults(string presetName, IEnumerable<IOptionItemDefault> defaults)
		{
			OptionPresetData optionPresetData = new OptionPresetData();
			optionPresetData.PresetName = presetName;
			foreach (IOptionItemDefault @default in defaults)
			{
				if (@default.OptionItemType != OptionItemType.None)
				{
					optionPresetData.Values[(int)@default.OptionItemType] = @default.ValueString;
				}
			}
			return optionPresetData;
		}
	}
}

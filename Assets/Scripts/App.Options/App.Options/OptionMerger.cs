using System.Collections.Generic;
using System.Linq;

namespace App.Options
{
	public static class OptionMerger
	{
		public static OptionData MergeWithDefaults(OptionData existingData, IReadOnlyList<IOptionPresetDefault> presetDefaults, IReadOnlyList<IOptionItemDefault> defaults, int latestVersion)
		{
			OptionData optionData;
			if (existingData != null)
			{
				if (existingData.OptionVersion < latestVersion)
				{
					optionData = OptionInitializer.CreateFromDefaults(presetDefaults, defaults);
					int currentPresetIndex = existingData.CurrentPresetIndex;
					optionData.OptionVersion = latestVersion;
					bool isQualitySettingSynced = existingData.IsQualitySettingSynced;
					OptionPresetData preset = existingData.Preset1;
					optionData.CurrentPresetIndex = currentPresetIndex;
					optionData.IsQualitySettingSynced = isQualitySettingSynced;
					if (preset != null)
					{
						OptionPresetData preset2 = optionData.Preset1;
						if (preset2 != null)
						{
							MergePreset(preset, preset2, existingData.OptionVersion, defaults, 1);
						}
					}
					OptionPresetData preset3 = existingData.Preset2;
					if (preset3 != null)
					{
						OptionPresetData preset4 = optionData.Preset2;
						if (preset4 != null)
						{
							MergePreset(preset3, preset4, existingData.OptionVersion, defaults, 2);
						}
					}
					OptionPresetData preset5 = existingData.Preset3;
					if (preset5 != null)
					{
						OptionPresetData preset6 = optionData.Preset3;
						if (preset6 != null)
						{
							MergePreset(preset5, preset6, existingData.OptionVersion, defaults, 3);
						}
					}
				}
				else
				{
					EnsureDataIntegrity(existingData, presetDefaults, defaults);
					optionData = existingData;
				}
			}
			else
			{
				optionData = OptionInitializer.CreateFromDefaults(presetDefaults, defaults);
				optionData.OptionVersion = latestVersion;
			}
			return optionData;
		}

		private static void MergePreset(OptionPresetData existingPreset, OptionPresetData newPreset, int existingVersion, IEnumerable<IOptionItemDefault> defaults, int presetId)
		{
			IOptionItemDefault[] array = defaults.Where((IOptionItemDefault d) => d.PresetId == presetId).ToArray();
			newPreset.PresetName = existingPreset.PresetName;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				IOptionItemDefault optionItemDefault = array[(nint)num];
				if (optionItemDefault.AddedOptionVersion <= existingVersion)
				{
					OptionItemType optionItemType = optionItemDefault.OptionItemType;
					if (existingPreset.Values.TryGetValue((int)optionItemType, out var value) && !string.IsNullOrEmpty(value))
					{
						newPreset.Values[(int)optionItemType] = value;
					}
				}
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private static void EnsureDataIntegrity(OptionData data, IReadOnlyList<IOptionPresetDefault> presetDefaults, IReadOnlyList<IOptionItemDefault> defaults)
		{
			OptionData optionData = OptionInitializer.CreateFromDefaults(presetDefaults, defaults);
			EnsurePresetIntegrity(data.Preset1, optionData.Preset1);
			EnsurePresetIntegrity(data.Preset2, optionData.Preset2);
			EnsurePresetIntegrity(data.Preset3, optionData.Preset3);
		}

		private static void EnsurePresetIntegrity(OptionPresetData preset, OptionPresetData reference)
		{
			if (preset == null || reference == null)
			{
				return;
			}
			foreach (KeyValuePair<int, string> value in reference.Values)
			{
				if (!preset.Values.ContainsKey(value.Key))
				{
					preset.Values[value.Key] = value.Value;
				}
			}
		}
	}
}

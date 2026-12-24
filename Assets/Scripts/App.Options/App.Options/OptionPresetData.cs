using System;
using System.Collections.Generic;
using MessagePack;

namespace App.Options
{
	[Serializable]
	[MessagePackObject(false)]
	public class OptionPresetData
	{
		[Key(0)]
		public string PresetName;

		[Key(1)]
		public Dictionary<int, string> Values;

		public OptionPresetData()
		{
			Values = new Dictionary<int, string>();
		}
	}
}

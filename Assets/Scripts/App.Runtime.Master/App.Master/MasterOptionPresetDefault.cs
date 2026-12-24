using System;
using App.Options;
using Fwk.Generic;
using Fwk.Localization;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterOptionPresetDefault : MasterDataModel<long>, IOptionPresetDefault
	{
		[SerializeField]
		private int _presetId;

		[SerializeField]
		private string _defaultNameTextId;

		public int PresetId => _presetId;

		public string PresetName
		{
			get
			{
				string text = SingletonBehaviour<LocalizeManager>.Instance?.GetLocalizedText(_defaultNameTextId);
				if (text == null)
				{
					text = _defaultNameTextId;
				}
				return text;
			}
		}
	}
}

using System;
using App.Options;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterOptionDefault : MasterDataModel<long>, IOptionItemDefault
	{
		[SerializeField]
		private int _presetId;

		[SerializeField]
		private OptionItemType _optionItemType;

		[SerializeField]
		private string _valueString;

		[SerializeField]
		private int _addedOptionVersion;

		public int PresetId => _presetId;

		public OptionItemType OptionItemType => _optionItemType;

		public string ValueString => _valueString;

		public int AddedOptionVersion => _addedOptionVersion;
	}
}

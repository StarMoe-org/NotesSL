using System;
using App.Options;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterOptionRange : MasterDataModel<long>
	{
		[SerializeField]
		private OptionItemType _optionItemType;

		[SerializeField]
		private int _minValue;

		[SerializeField]
		private int _maxValue;

		public OptionItemType OptionItemType => _optionItemType;

		public int MinValue => _minValue;

		public int MaxValue => _maxValue;
	}
}

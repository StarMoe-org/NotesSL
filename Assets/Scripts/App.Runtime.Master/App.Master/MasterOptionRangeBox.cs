using System;
using System.Collections.Generic;
using App.Options;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterOptionRangeBox : MasterDataModelBox<MasterOptionRange, long>
	{
		private readonly Dictionary<OptionItemType, MasterOptionRange?> _rangeByOptionItemType = new Dictionary<OptionItemType, MasterOptionRange>();

		public static MasterOptionRangeBox Load()
		{
			return MasterDataModelBox<MasterOptionRange, long>.Load<MasterOptionRangeBox>("MasterOptionRange");
		}

		protected override void OnChange()
		{
			_rangeByOptionItemType.Clear();
		}

		public MasterOptionRange? GetByOptionItemType(OptionItemType optionItemType)
		{
			Dictionary<OptionItemType, MasterOptionRange> rangeByOptionItemType = _rangeByOptionItemType;
			OptionItemType optionItemType2 = optionItemType;
			MasterOptionRange masterOptionRange;
			if (rangeByOptionItemType.TryGetValue(optionItemType, out var value))
			{
				masterOptionRange = value;
			}
			else
			{
				masterOptionRange = (from x in this.AsValueEnumerable()
					where x.OptionItemType == optionItemType2
					select x).FirstOrDefault();
				_rangeByOptionItemType.Add(optionItemType2, masterOptionRange);
			}
			return masterOptionRange;
		}
	}
}

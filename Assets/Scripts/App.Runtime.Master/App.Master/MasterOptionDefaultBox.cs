using System;
using System.Collections.Generic;
using App.Options;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterOptionDefaultBox : MasterDataModelBox<MasterOptionDefault, long>
	{
		private readonly Dictionary<OptionItemType, MasterOptionDefault?> _firstByOptionItemType = new Dictionary<OptionItemType, MasterOptionDefault>();

		public static MasterOptionDefaultBox Load()
		{
			return MasterDataModelBox<MasterOptionDefault, long>.Load<MasterOptionDefaultBox>("MasterOptionDefault");
		}

		protected override void OnChange()
		{
			_firstByOptionItemType.Clear();
		}

		public MasterOptionDefault? GetFirstByOptionItemType(OptionItemType optionItemType)
		{
			Dictionary<OptionItemType, MasterOptionDefault> firstByOptionItemType = _firstByOptionItemType;
			OptionItemType optionItemType2 = optionItemType;
			MasterOptionDefault masterOptionDefault;
			if (firstByOptionItemType.TryGetValue(optionItemType, out var value))
			{
				masterOptionDefault = value;
			}
			else
			{
				masterOptionDefault = (from x in this.AsValueEnumerable()
					where x.OptionItemType == optionItemType2
					select x).FirstOrDefault();
				_firstByOptionItemType.Add(optionItemType2, masterOptionDefault);
			}
			return masterOptionDefault;
		}
	}
}

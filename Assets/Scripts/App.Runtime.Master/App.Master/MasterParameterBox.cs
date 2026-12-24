using System;
using App.Utility;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterParameterBox : MasterDataModelBox<MasterParameter, string>
	{
		private TimeSpan? _dailyResetTimeOfDay;

		private TimeSpan? _shopResetTimeOfDay;

		private TimeSpan? _nightRangeStart;

		private TimeSpan? _nightRangeEnd;

		public static MasterParameterBox Load()
		{
			return MasterDataModelBox<MasterParameter, string>.Load<MasterParameterBox>("MasterParameter");
		}

		protected override void OnChange()
		{
			_dailyResetTimeOfDay = null;
			_shopResetTimeOfDay = null;
			_nightRangeStart = null;
			_nightRangeEnd = null;
		}
	}
}

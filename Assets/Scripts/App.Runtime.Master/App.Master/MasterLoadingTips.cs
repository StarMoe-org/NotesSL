using System;
using App.Utility;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public class MasterLoadingTips : MasterDataModel<long>, IPeriodMaster
	{
		[SerializeField]
		private string _title;

		[SerializeField]
		private string _description;

		[SerializeField]
		private string _startAt;

		[SerializeField]
		private string _endAt;

		private DateTime? _startAtUtc;

		private DateTime? _endAtUtc;

		public string Title => _title;

		public string Description => _description;

		public bool HasStartAt => !AppTime.IsUnset(_startAt);

		public bool HasEndAt => !AppTime.IsUnset(_endAt);

		public DateTime StartAtUtc
		{
			get
			{
				DateTime dateTime;
				if (((DateTime?)_startAtUtc).HasValue)
				{
					dateTime = ((DateTime?)_startAtUtc).GetValueOrDefault();
				}
				else
				{
					dateTime = ((!HasStartAt) ? DateTime.MinValue : AppTime.ParseMasterDateTimeToUtc(_startAt));
					DateTime? dateTime2 = null;
					_startAtUtc = dateTime;
				}
				return dateTime;
			}
		}

		public DateTime EndAtUtc
		{
			get
			{
				DateTime dateTime;
				if (((DateTime?)_endAtUtc).HasValue)
				{
					dateTime = ((DateTime?)_endAtUtc).GetValueOrDefault();
				}
				else
				{
					dateTime = ((!HasEndAt) ? DateTime.MaxValue : AppTime.ParseMasterDateTimeToUtc(_endAt));
					DateTime? dateTime2 = null;
					_endAtUtc = dateTime;
				}
				return dateTime;
			}
		}

		public bool IsWithinPeriodUtc(DateTime nowUtc)
		{
			return AppTime.IsWithinPeriodUtc(StartAtUtc, EndAtUtc, nowUtc);
		}
	}
}

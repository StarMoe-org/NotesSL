using System;
using App.LiveBase;
using App.Utility;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterArenaLeagueRegulation : MasterDataModel<long>, IPeriodMaster
	{
		[Header("楽曲ID")]
		[SerializeField]
		private long _leagueId;

		[Header("開始日時")]
		[SerializeField]
		private string _startAt;

		private DateTime? _startAtUtc;

		public long LeagueId => _leagueId;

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
					dateTime = AppTime.ParseMasterDateTimeToUtcOrDefault(_startAt, DateTime.MinValue);
					DateTime? dateTime2 = null;
					_startAtUtc = dateTime;
				}
				return dateTime;
			}
		}
	}
}

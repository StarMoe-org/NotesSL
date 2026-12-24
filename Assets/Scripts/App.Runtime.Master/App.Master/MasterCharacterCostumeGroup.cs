using System;
using App.Utility;
using Fwk.Generic;
using Fwk.Localization;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterCharacterCostumeGroup : MasterDataModel<long>, IResource, IResourceKey, IPeriodMaster
	{
		[SerializeField]
		private long _characterID;

		[SerializeField]
		private bool _isInitial;

		[SerializeField]
		private bool _isChangeable;

		[SerializeField]
		private string _startAt;

		private DateTime? _startAtUtc;

		public long CharacterID => _characterID;

		public bool IsInitial => _isInitial;

		public bool IsChangeable => _isChangeable;

		public bool HasStartAt => !AppTime.IsUnset(_startAt);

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

		public bool IsWithinPeriodUtc(DateTime nowUtc)
		{
			return AppTime.IsWithinPeriodUtc(StartAtUtc, DateTime.MaxValue, nowUtc);
		}
	}
}

using System;
using System.Collections.Generic;
using App.Utility;
using Cysharp.Text;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public class MasterLoadingComics : MasterDataModel<long>, IPeriodMaster
	{
		[Header("画像ファイル")]
		[SerializeField]
		private string _imageAsset;

		[Header("配信開始日時")]
		[SerializeField]
		private string _startAt;

		[Header("配信終了日時")]
		[SerializeField]
		private string _endAt;

		[Header("解放ストーリーチャプターID")]
		[SerializeField]
		private long _releaseStoryChapterId;

		private static readonly string s_comicSpriteAssetAddress = "Image/Comic/";

		private DateTime? _startAtUtc;

		private DateTime? _endAtUtc;

		public long ReleaseStoryChapterId => _releaseStoryChapterId;

		public string ComicSpriteAddressableKey => ZString.Concat(arg1: s_comicSpriteAssetAddress, arg2: _imageAsset);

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

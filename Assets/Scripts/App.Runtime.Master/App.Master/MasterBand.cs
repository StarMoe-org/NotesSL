using System;
using Fwk.Generic;
using Fwk.Localization;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterBand : MasterDataModel<long>
	{
		[Header("バンド名")]
		[SerializeField]
		private string _nameTextID;

		[Header("Rメンバーの背景パス")]
		[SerializeField]
		private string _memberRarityRBackgroundAssetPath;

		public static readonly string DefaultLiveStageAssetKey = "Band/0/live_stage/live_stage";

		private string? _logoSpriteAddressableKey;

		private string? _liveStageAssetKey;

		private string? _liveStartTimelineAssetKey;

		private string? _liveFinishTimelineAssetKey;

		public string NameTextID => _nameTextID;

		public string MemberRarityRBackgroundAssetPath => _memberRarityRBackgroundAssetPath;

		public string Name => SingletonBehaviour<LocalizeManager>.Instance.GetLocalizedText(_nameTextID);

		public string LogoSpriteAddressableKey
		{
			get
			{
				string text = _logoSpriteAddressableKey;
				if (text == null)
				{
					text = (_logoSpriteAddressableKey = string.Format(BandAssetPathFormat.LogoSpriteAddressFormat, GetMasterID()));
				}
				return text;
			}
		}

		public string LiveStageAssetKey
		{
			get
			{
				string text = _liveStageAssetKey;
				if (text == null)
				{
					text = (_liveStageAssetKey = string.Format(BandAssetPathFormat.LiveStageAssetKeyFormat, GetMasterID()));
				}
				return text;
			}
		}

		public string LiveStartTimelineAssetKey
		{
			get
			{
				string text = _liveStartTimelineAssetKey;
				if (text == null)
				{
					text = (_liveStartTimelineAssetKey = string.Format(BandAssetPathFormat.LiveStartTimelineAssetKeyFormat, GetMasterID()));
				}
				return text;
			}
		}

		public string LiveFinishTimelineAssetKey
		{
			get
			{
				string text = _liveFinishTimelineAssetKey;
				if (text == null)
				{
					text = (_liveFinishTimelineAssetKey = string.Format(BandAssetPathFormat.LiveFinishTimelineAssetKeyFormat, GetMasterID()));
				}
				return text;
			}
		}
	}
}

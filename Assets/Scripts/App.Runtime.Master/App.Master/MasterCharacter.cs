using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic;
using Fwk.Config;
using Fwk.Generic;
using Fwk.Localization;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterCharacter : MasterDataModel<long>, ICharacterData
	{
		[Header("キャラクター名")]
		[SerializeField]
		private string _nameTextID;

		[Header("短縮キャラクター名")]
		[SerializeField]
		private string _shortNameTextID;

		[Header("バンドID")]
		[SerializeField]
		private long _bandID;

		[Header("メインカラーコード")]
		[SerializeField]
		private string _mainColorCode;

		[Header("楽器演奏タイプ")]
		[SerializeField]
		private List<LiveCharacterInstrumentType> _instrumentTypes;

		[Header("非プレイアブルキャラクターか")]
		[SerializeField]
		private bool _isNonPlayable;

		private Color? _mainColorCache;

		public long BandID => _bandID;

		public List<LiveCharacterInstrumentType> InstrumentTypes => _instrumentTypes;

		public bool IsNonPlayable => _isNonPlayable;

		public string Name => SingletonBehaviour<LocalizeManager>.Instance.GetLocalizedText(_nameTextID);

		public string ShortName => SingletonBehaviour<LocalizeManager>.Instance.GetLocalizedText(_shortNameTextID);

		public MasterBand Band => SingletonBase<MasterLoader>.Instance.GetBand(_bandID);

		public Color MainColor
		{
			get
			{
				float r;
				float g;
				float b;
				float a;
				if (((Color?)_mainColorCache).HasValue)
				{
					r = ((Color?)_mainColorCache).GetValueOrDefault().r;
					g = ((Color?)_mainColorCache).GetValueOrDefault().g;
					b = ((Color?)_mainColorCache).GetValueOrDefault().b;
					a = ((Color?)_mainColorCache).GetValueOrDefault().a;
				}
				else
				{
					if (ColorUtility.TryParseHtmlString(_mainColorCode, out var color))
					{
						float r2 = color.r;
						float g2 = color.g;
						float b2 = color.b;
						a = color.a;
						b = b2;
						g = g2;
						r = r2;
					}
					else
					{
						r = 1f;
						g = 0f;
						b = 1f;
						a = 1f;
					}
					Color? mainColorCache = null;
					mainColorCache = new Color
					{
						r = r,
						g = g,
						b = b,
						a = a
					};
					_mainColorCache = mainColorCache;
				}
				return new Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				};
			}
		}
	}
}

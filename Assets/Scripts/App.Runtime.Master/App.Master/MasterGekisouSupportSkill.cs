using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic.Skill;
using App.SkillDescription;
using Fwk.Config;
using Fwk.Generic;
using Fwk.Localization;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterGekisouSupportSkill : MasterDataModel<long>, IGekisouSupportSkillData, ISkillData, IMasterSkill
	{
		[Header("撃奏スキル名")]
		[SerializeField]
		private string _nameTextID;

		[Header("スキル説明文")]
		[SerializeField]
		private string _descriptionTextFormatID;

		[Header("撃奏種別")]
		[SerializeField]
		private GekisouMissionType _gekisouMissionType;

		private readonly Dictionary<(int, LanguageMode), string> _descriptionsByLevel = new Dictionary<(int, LanguageMode), string>();

		public string NameTextID => _nameTextID;

		public GekisouMissionType GekisouMissionType => _gekisouMissionType;

		public SkillType SkillType => SkillType.GekisouSupport;

		public long Id => GetMasterID();

		public string NameText => SingletonBehaviour<LocalizeManager>.Instance.GetLocalizedText(_nameTextID);

		public string GetEffectDescriptionByLevel(int level)
		{
			LanguageMode currentLocalizeMode = SingletonBehaviour<LocalizeManager>.Instance.CurrentLocalizeMode;
			(int, LanguageMode) tuple = default;
			tuple = (level, currentLocalizeMode);
			string text;
			if (_descriptionsByLevel.TryGetValue(tuple, out var value))
			{
				text = value;
			}
			else
			{
				IEnumerable<MasterGekisouSupportSkillEffect> skillEffectsByLevel = GetSkillEffectsByLevel(level);
				string localizedText = SingletonBehaviour<LocalizeManager>.Instance.GetLocalizedText(_descriptionTextFormatID);
				SkillTextFormatter.SetContext($"GekisouSupportSkill ID={GetMasterID()} Level={level} ({_descriptionTextFormatID})");
				text = SkillTextFormatter.RenderEffects(localizedText, skillEffectsByLevel);
				SkillTextFormatter.ClearContext();
				_descriptionsByLevel[tuple] = text;
			}
			return text;
		}

		public IEnumerable<MasterGekisouSupportSkillEffect> GetSkillEffectsByLevel(int level)
		{
			return SingletonBase<MasterLoader>.Instance.Get<MasterGekisouSupportSkillEffectBox>().GetByGekisouSupportSkillIdAndLevel(GetMasterID(), level);
		}
	}
}

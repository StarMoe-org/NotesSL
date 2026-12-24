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
	public sealed class MasterGekisouSkill : MasterDataModel<long>, IGekisouSkillData, ISkillData, IMasterSkill
	{
		[Header("スキル名")]
		[SerializeField]
		private string _nameTextID;

		[Header("スキル説明文")]
		[SerializeField]
		private string _descriptionTextFormatID;

		[Header("撃奏ミッションタイプ")]
		[SerializeField]
		private GekisouMissionType _gekisouMissionType;

		[Header("スキル分類")]
		[SerializeField]
		private List<SkillCategory> _skillCategories;

		private readonly Dictionary<(int, LanguageMode), string> _descriptionsByLevel = new Dictionary<(int, LanguageMode), string>();

		public string NameTextID => _nameTextID;

		public GekisouMissionType GekisouMissionType => _gekisouMissionType;

		public List<SkillCategory> SkillCategories => _skillCategories;

		public SkillType SkillType => SkillType.Gekisou;

		public long Id => GetMasterID();

		public string NameText => SingletonBehaviour<LocalizeManager>.Instance.GetLocalizedText(_nameTextID);

		public string GetEffectDescriptionByLevel(int level)
		{
			LanguageMode currentLocalizeMode = SingletonBehaviour<LocalizeManager>.Instance.CurrentLocalizeMode;
			(int, LanguageMode) tuple = default;
			tuple = (level, currentLocalizeMode);
			string text;
			if (_descriptionsByLevel.TryGetValue(tuple, out string value))
			{
				text = value;
			}
			else
			{
				IEnumerable<MasterGekisouSkillEffect> skillEffectsByLevel = GetSkillEffectsByLevel(level);
				string localizedText = SingletonBehaviour<LocalizeManager>.Instance.GetLocalizedText(_descriptionTextFormatID);
				SkillTextFormatter.SetContext($"GekisouSkill ID={GetMasterID()} Level={level} ({_descriptionTextFormatID})");
				text = SkillTextFormatter.RenderEffects(localizedText, skillEffectsByLevel);
				SkillTextFormatter.ClearContext();
				_descriptionsByLevel[tuple] = text;
			}
			return text;
		}

		public IEnumerable<MasterGekisouSkillEffect> GetSkillEffectsByLevel(int level)
		{
			return SingletonBase<MasterLoader>.Instance.Get<MasterGekisouSkillEffectBox>().GetByGekisouSkillIdAndLevel(GetMasterID(), level);
		}
	}
}

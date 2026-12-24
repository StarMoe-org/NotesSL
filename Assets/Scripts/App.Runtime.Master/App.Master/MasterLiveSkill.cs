using System;
using System.Collections.Generic;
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
	public sealed class MasterLiveSkill : MasterDataModel<long>, ILiveSkillData, ISkillData, IMasterSkill
	{
		[Header("ライブスキル名")]
		[SerializeField]
		private string _nameTextID;

		[Header("スキル説明文")]
		[SerializeField]
		private string _descriptionTextFormatID;

		[Header("スキル分類")]
		[SerializeField]
		private List<SkillCategory> _skillCategories;

		private readonly Dictionary<(int, LanguageMode), string> _descriptionsByLevel = new Dictionary<(int, LanguageMode), string>();

		public string NameTextID => _nameTextID;

		public string DescriptionTextFormatID => _descriptionTextFormatID;

		public List<SkillCategory> SkillCategories => _skillCategories;

		public SkillType SkillType => SkillType.Live;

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
				IEnumerable<MasterLiveSkillEffect> skillEffectsByLevel = GetSkillEffectsByLevel(level);
				string localizedText = SingletonBehaviour<LocalizeManager>.Instance.GetLocalizedText(_descriptionTextFormatID);
				SkillTextFormatter.SetContext($"LiveSkill ID={GetMasterID()} Level={level} ({_descriptionTextFormatID})");
				text = SkillTextFormatter.RenderEffects(localizedText, skillEffectsByLevel);
				SkillTextFormatter.ClearContext();
				_descriptionsByLevel[tuple] = text;
			}
			return text;
		}

		public IEnumerable<MasterLiveSkillEffect> GetSkillEffectsByLevel(int level)
		{
			return SingletonBase<MasterLoader>.Instance.Get<MasterLiveSkillEffectBox>().GetByLiveSkillIdAndLevel(GetMasterID(), level);
		}
	}
}

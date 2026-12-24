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
	public sealed class MasterSupportSkill : MasterDataModel<long>, ISupportSkillData, ISkillData, IMasterSkill
	{
		[Header("スキル名")]
		[SerializeField]
		private string _nameTextID;

		[Header("スキル説明文")]
		[SerializeField]
		private string _descriptionTextFormatID;

		public string NameTextID => _nameTextID;

		public SkillType SkillType => SkillType.Support;

		public long Id => GetMasterID();

		public int SkillConditionGroupId { get; } = -1;

		private readonly Dictionary<(int, LanguageMode), string> _descriptionsByLevel = new Dictionary<(int, LanguageMode), string>();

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
				IEnumerable<MasterSupportSkillEffect> skillEffectsByLevel = GetSkillEffectsByLevel(level);
				string localizedText = SingletonBehaviour<LocalizeManager>.Instance.GetLocalizedText(_descriptionTextFormatID);
				SkillTextFormatter.SetContext($"SupportSkill ID={GetMasterID()} Level={level} ({_descriptionTextFormatID})");
				text = SkillTextFormatter.RenderEffects(localizedText, skillEffectsByLevel);
				SkillTextFormatter.ClearContext();
				_descriptionsByLevel[tuple] = text;
			}
			return text;
		}

		public IEnumerable<MasterSupportSkillEffect> GetSkillEffectsByLevel(int level)
		{
			return SingletonBase<MasterLoader>.Instance.Get<MasterSupportSkillEffectBox>().GetBySupportSkillIdAndLevel(GetMasterID(), level);
		}
	}
}

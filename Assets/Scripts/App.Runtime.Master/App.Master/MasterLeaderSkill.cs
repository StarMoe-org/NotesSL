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
	public sealed class MasterLeaderSkill : MasterDataModel<long>, ILeaderSkillData, ISkillData, IMasterSkill
	{
		[Header("スキル名")]
		[SerializeField]
		private string _nameTextID;

		[Header("スキル説明")]
		[SerializeField]
		private string _descriptionTextFormatID;

		public static readonly int MaxLevel = 5;

		private readonly Dictionary<(int, LanguageMode), string> _descriptionsByLevel = new Dictionary<(int, LanguageMode), string>();

		public string NameTextID => _nameTextID;

		public string DescriptionTextFormatID => _descriptionTextFormatID;

		public SkillType SkillType => SkillType.Leader;

		public long Id => GetMasterID();

		public string NameText => this.GetName();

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
				IReadOnlyList<MasterLeaderSkillEffect> skillEffectsByLevel = GetSkillEffectsByLevel(level);
				string localizedText = SingletonBehaviour<LocalizeManager>.Instance.GetLocalizedText(_descriptionTextFormatID);
				SkillTextFormatter.SetContext($"LeaderSkill ID={GetMasterID()} Level={level} ({_descriptionTextFormatID})");
				text = SkillTextFormatter.RenderEffects(localizedText, skillEffectsByLevel);
				SkillTextFormatter.ClearContext();
				_descriptionsByLevel[tuple] = text;
			}
			return text;
		}

		public IReadOnlyList<MasterLeaderSkillEffect> GetSkillEffectsByLevel(int level)
		{
			return SingletonBase<MasterLoader>.Instance.Get<MasterLeaderSkillEffectBox>().GetByLeaderSkillIdAndLevel(GetMasterID(), level);
		}
	}
}

using System;
using App.LiveLogic.Skill;
using App.SkillDescription;
using Fwk.Generic;
using UnityEngine;

namespace App.Master
{
	internal static class SkillDescriptionResolver
	{
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Register()
		{
			SkillTextFormatter.SetFallbackResolver(Resolve);
		}

		private static object Resolve(object obj, string name)
		{
			if (obj is IReadOnlySkillEffect readOnlySkillEffect)
			{
				return name switch
				{
					"con" => (object)readOnlySkillEffect.SkillConditions, 
					"rCon" => readOnlySkillEffect.SkillReleaseConditions, 
					"tCon" => readOnlySkillEffect.SkillTriggerConditions, 
					"cCon" => readOnlySkillEffect.SkillCumulativeCondition, 
					"targets" => readOnlySkillEffect.SkillTargets, 
					_ => null, 
				};
			}
			if (!(obj is ISkillEffectData skillEffectData))
			{
				return null;
			}
			MasterSkillConditionSetBox masterSkillConditionSetBox = SingletonBase<MasterLoader>.Instance.Get<MasterSkillConditionSetBox>();
			int skillTriggerConditionGroup;
			switch (name)
			{
			case "con":
				skillTriggerConditionGroup = skillEffectData.SkillConditionGroup;
				goto IL_028a;
			case "rCon":
				skillTriggerConditionGroup = skillEffectData.SkillReleaseConditionGroup;
				goto IL_028a;
			case "tCon":
				skillTriggerConditionGroup = skillEffectData.SkillTriggerConditionGroup;
				if (masterSkillConditionSetBox != null)
				{
					return masterSkillConditionSetBox.GetGroupedSkillConditionsByGroup(skillTriggerConditionGroup);
				}
				throw new NullReferenceException();
			case "targets":
				return MasterSkillTarget.GetTargetsAlloc(skillEffectData.SkillTargetIds);
			default:
				return null;
			case "cCon":
				{
					return SingletonBase<MasterLoader>.Instance.GetSkillCumulativeCondition(skillEffectData.SkillCumulativeConditionID);
				}
				IL_028a:
				return masterSkillConditionSetBox.GetGroupedSkillConditionsByGroup(skillTriggerConditionGroup);
			}
		}
	}
}

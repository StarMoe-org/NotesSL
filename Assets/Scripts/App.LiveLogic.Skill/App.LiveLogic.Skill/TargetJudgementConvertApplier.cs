using System.Collections.Generic;
using App.LiveBase;
using FTLiveSimulator;
using LiveLogger;
using ZLinq;

namespace App.LiveLogic.Skill
{
	public class TargetJudgementConvertApplier : NoteJudgementConvertApplierBase<TargetJudgementConvertContext>
	{
		private readonly IReadOnlyCollection<NoteJudgementType> _noJustJudgementTypes;

		private readonly SkillTargetJudgementCache _targetJudgementsCache = new SkillTargetJudgementCache();

		public TargetJudgementConvertApplier(INoteJudgementConvertHandle judgementConvertHandle, IReadOnlyCollection<NoteJudgementType> noJustJudgementTypes)
			: base(judgementConvertHandle)
		{
			_noJustJudgementTypes = noJustJudgementTypes;
		}

		protected override TargetJudgementConvertContext CreateContext(IReadOnlySkillEffectState skillEffectState)
		{
			IReadOnlySkillEffect skillEffect = skillEffectState.SkillEffect;
			NoteSimulateJudgement[] orCache = _targetJudgementsCache.GetOrCache(skillEffect);
			NoteSimulateJudgement convertTo = ResolveConvertTo(skillEffect);
			return new TargetJudgementConvertContext
			{
				targetJudgements = orCache,
				convertTo = convertTo
			};
		}

		private NoteSimulateJudgement ResolveConvertTo(IReadOnlySkillEffect skillEffect)
		{
			int num;
			if (skillEffect.SkillEffectType == SkillEffectType.NoteJudgementConvertToJust)
			{
				num = 6;
			}
			else
			{
				num = skillEffect.EffectValue;
				if ((uint)(num + -1) >= 6u)
				{
					LiveLog.LogError(string.Format("{0}: EffectValue={1} は変換先判定として不正。", "TargetJudgementConvertApplier", skillEffect.EffectValue) + $" effectType={skillEffect.SkillEffectType}, dataId={skillEffect.DataId} の判定変換をスキップする", LiveCategory.Logic, throwException: false);
					num = -1;
				}
			}
			return (NoteSimulateJudgement)num;
		}

		protected override bool TryConvertCore(in TargetJudgementConvertContext context, INoteSimulateJudgementResult judgementResult, out NoteSimulateJudgement converted)
		{
			NoteSimulateJudgement noteSimulateJudgement = (converted = judgementResult.Judgement);
			if (context.convertTo != NoteSimulateJudgement.None)
			{
				if (!SkillTargetJudgementCache.Contains(noteSimulateJudgement, context.targetJudgements))
				{
					return false;
				}
				NoteSimulateJudgement convertTo = context.convertTo;
				if (noteSimulateJudgement == convertTo)
				{
					return false;
				}
				if (convertTo == NoteSimulateJudgement.Just)
				{
					if (_noJustJudgementTypes.AsValueEnumerable().Contains(judgementResult.JudgementType))
					{
						return false;
					}
					converted = context.convertTo;
					return true;
				}
				converted = convertTo;
				return true;
			}
			return false;
		}

		protected override void OnExecuted(in TargetJudgementConvertContext context, IReadOnlySkillEffectState skillEffectState)
		{
		}

		protected override void OnEnded()
		{
		}

		public override void OnConverted(NoteSimulateJudgement from, NoteSimulateJudgement to, int count, int maxCount, bool limitReached)
		{
		}
	}
}

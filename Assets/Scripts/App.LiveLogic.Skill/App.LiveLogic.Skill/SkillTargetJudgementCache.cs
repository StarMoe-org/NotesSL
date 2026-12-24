using System;
using System.Collections.Generic;
using FTLiveSimulator;

namespace App.LiveLogic.Skill
{
	public sealed class SkillTargetJudgementCache
	{
		private readonly Dictionary<long, NoteSimulateJudgement[]> _cache = new Dictionary<long, NoteSimulateJudgement[]>(3);

		public NoteSimulateJudgement[] GetOrCache(IReadOnlySkillEffect skillEffect)
		{
			long effectId = skillEffect.EffectId;
			NoteSimulateJudgement[] array;
			if (_cache.TryGetValue(effectId, out var value))
			{
				array = value;
			}
			else
			{
				IReadOnlyList<IReadOnlySkillTarget> skillTargets = skillEffect.SkillTargets;
				Dictionary<long, NoteSimulateJudgement[]> cache;
				if (skillTargets != null)
				{
					if (skillTargets.Count == 0)
					{
						cache = _cache;
						array = Array.Empty<NoteSimulateJudgement>();
					}
					else
					{
						array = new NoteSimulateJudgement[skillTargets.Count];
						long num = 0L;
						int num2 = 0;
						while (num < skillTargets.Count)
						{
							array[(nint)num] = skillTargets[num2].Judgement;
							num++;
							num2++;
						}
						cache = _cache;
					}
				}
				else
				{
					cache = _cache;
					array = Array.Empty<NoteSimulateJudgement>();
				}
				cache[effectId] = array;
			}
			return array;
		}

		public static bool Contains(NoteSimulateJudgement judgement, NoteSimulateJudgement[] targets)
		{
			int num = targets.Length;
			int num2;
			if (num >= 1)
			{
				num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if (num == num2)
					{
						throw new IndexOutOfRangeException();
					}
					if (targets[(nint)num3] == judgement)
					{
						break;
					}
					if ((num & ~((int)((uint)num >> 31 << 31) >> 31)) != num2 + 1)
					{
						num3 = (uint)(num2 + 1);
						num2++;
						continue;
					}
					num2++;
					break;
				}
			}
			else
			{
				num2 = 0;
			}
			return num2 < num;
		}
	}
}

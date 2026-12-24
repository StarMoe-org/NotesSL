using System.Collections.Generic;
using App.LiveBase;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public class PlayTargetMusicTypeChecker : SkillConditionMusicTypeCheckerBase
	{
		private bool _flgCache;

		protected override void OnInitialize(SkillTargetMusicType musicType, IReadOnlyList<IReadOnlySkillTarget> targetList, IReadOnlyList<int> conditionValues)
		{
			ValueEnumerable<FromEnumerable<IReadOnlySkillTarget>, IReadOnlySkillTarget> valueEnumerable = targetList.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<IReadOnlySkillTarget>, IReadOnlySkillTarget> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using FromEnumerable<IReadOnlySkillTarget> fromEnumerable = valueEnumerable.Enumerator;
			SkillTargetMusicType targetMusicType;
			do
			{
				if (!fromEnumerable.TryGetNext(out var current))
				{
					return;
				}
				targetMusicType = current.TargetMusicType;
			}
			while (targetMusicType == SkillTargetMusicType.None || (musicType != SkillTargetMusicType.All && targetMusicType != musicType));
			_flgCache = true;
		}

		protected override bool Check(SkillTargetMusicType musicType, IReadOnlyList<IReadOnlySkillTarget> targetList, IReadOnlyList<int> conditionValues)
		{
			return _flgCache;
		}
	}
}

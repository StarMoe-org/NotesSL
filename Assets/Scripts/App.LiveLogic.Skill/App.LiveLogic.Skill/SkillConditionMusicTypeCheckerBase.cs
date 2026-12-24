using System.Collections.Generic;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public abstract class SkillConditionMusicTypeCheckerBase : ISkillConditionChecker
	{
		private SkillTargetMusicType _musicType;

		private IReadOnlyList<IReadOnlySkillTarget> _targetList;

		private IReadOnlyList<int> _conditionValues;

		public void Initialize(SkillTargetMusicType musicType, IReadOnlyList<IReadOnlySkillTarget> targetList, IReadOnlyList<int> conditionValues)
		{
			_musicType = musicType;
			_targetList = targetList;
			_conditionValues = conditionValues;
			OnInitialize(musicType, targetList, conditionValues);
		}

		protected virtual void OnInitialize(SkillTargetMusicType musicType, IReadOnlyList<IReadOnlySkillTarget> targetList, IReadOnlyList<int> conditionValues)
		{
		}

		public bool Check(out int hitCount)
		{
			bool flag = Check(_musicType, _targetList, _conditionValues);
			hitCount = (flag ? 1 : 0);
			return flag;
		}

		public void Reset()
		{
		}

		protected abstract bool Check(SkillTargetMusicType musicType, IReadOnlyList<IReadOnlySkillTarget> targetList, IReadOnlyList<int> conditionValues);
	}
}

using System;
using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public class SkillConditionLifeIncreasedByChecker : SkillConditionLifeCheckerBase, ICountResettableChecker
	{
		private int _increasedCount;

		private int _increasedSpawnCount;

		private int _prevLife;

		protected override void OnInitialize(Func<int> lifeGetter, IReadOnlyList<int> conditionValues)
		{
			_increasedCount = 0;
			_increasedSpawnCount = conditionValues[0];
			_prevLife = lifeGetter();
		}

		protected override bool Check(int currentLife, IReadOnlyList<int> conditionValues, out int hitCount)
		{
			hitCount = 0;
			int prevLife = _prevLife;
			_prevLife = currentLife;
			int num = _increasedCount;
			if (currentLife - prevLife >= 1)
			{
				_increasedCount = num + (currentLife - prevLife);
				num += currentLife - prevLife;
			}
			int increasedSpawnCount = _increasedSpawnCount;
			int num2;
			if (increasedSpawnCount > num)
			{
				num2 = hitCount;
			}
			else
			{
				int num3;
				do
				{
					_increasedCount = num - increasedSpawnCount;
					num3 = hitCount;
					hitCount = num3 + 1;
					num = _increasedCount;
					increasedSpawnCount = _increasedSpawnCount;
				}
				while (increasedSpawnCount <= num);
				num2 = num3 + 1;
			}
			return num2 > 0;
		}

		public override void Reset()
		{
			Func<int> lifeGetter = _lifeGetter;
			_increasedCount = 0;
			_prevLife = lifeGetter();
		}

		public void ResetCount()
		{
			Reset();
		}
	}
}

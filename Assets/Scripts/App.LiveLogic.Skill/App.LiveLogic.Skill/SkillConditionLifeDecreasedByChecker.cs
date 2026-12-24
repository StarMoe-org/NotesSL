using System;
using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public class SkillConditionLifeDecreasedByChecker : SkillConditionLifeCheckerBase, ICountResettableChecker
	{
		private int _decreasedCount;

		private int _decreasedSpawnCount;

		private int _prevLife;

		protected override void OnInitialize(Func<int> lifeGetter, IReadOnlyList<int> conditionValues)
		{
			_decreasedCount = 0;
			_decreasedSpawnCount = conditionValues[0];
			_prevLife = lifeGetter();
		}

		protected override bool Check(int currentLife, IReadOnlyList<int> conditionValues, out int hitCount)
		{
			hitCount = 0;
			int prevLife = _prevLife;
			_prevLife = currentLife;
			int num = _decreasedCount;
			if (prevLife - currentLife >= 1)
			{
				_decreasedCount = num + (prevLife - currentLife);
				num += prevLife - currentLife;
			}
			int decreasedSpawnCount = _decreasedSpawnCount;
			int num2;
			if (decreasedSpawnCount > num)
			{
				num2 = hitCount;
			}
			else
			{
				int num3;
				do
				{
					_decreasedCount = num - decreasedSpawnCount;
					num3 = hitCount;
					hitCount = num3 + 1;
					num = _decreasedCount;
					decreasedSpawnCount = _decreasedSpawnCount;
				}
				while (decreasedSpawnCount <= num);
				num2 = num3 + 1;
			}
			return num2 > 0;
		}

		public override void Reset()
		{
			Func<int> lifeGetter = _lifeGetter;
			_decreasedCount = 0;
			_prevLife = lifeGetter();
		}

		public void ResetCount()
		{
			Reset();
		}
	}
}

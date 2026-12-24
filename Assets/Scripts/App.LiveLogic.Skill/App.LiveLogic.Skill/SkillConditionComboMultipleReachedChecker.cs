using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public class SkillConditionComboMultipleReachedChecker : SkillConditionComboCheckerBase
	{
		private int _reachedSpawnCombo;

		private int _prevCheckCombo;

		protected override void OnInitialize(int combo, IReadOnlyList<int> conditionValues)
		{
			_reachedSpawnCombo = conditionValues[0];
			_prevCheckCombo = combo & ~((int)((uint)combo >> 31 << 31) >> 31);
		}

		protected override bool Check(int combo, IReadOnlyList<int> conditionValues, out int hitCount)
		{
			hitCount = 0;
			if (combo >= 1)
			{
				int reachedSpawnCombo = _reachedSpawnCombo;
				if (reachedSpawnCombo <= 0)
				{
					_prevCheckCombo = 0;
					return false;
				}
				int prevCheckCombo = _prevCheckCombo;
				if (prevCheckCombo != combo)
				{
					if (prevCheckCombo > combo)
					{
						_prevCheckCombo = combo;
						return false;
					}
					_prevCheckCombo = combo;
					int num = combo;
					uint num2 = (uint)reachedSpawnCombo;
					uint num3 = (uint)num;
					uint num4 = ((num2 != 0) ? (num3 / num2) : 0u);
					int num5 = prevCheckCombo;
					int num6 = reachedSpawnCombo;
					int num7 = num5;
					if ((int)num4 - num6 switch
					{
						0 => 0, 
						-1 => -num7, 
						_ => num7 / num6, 
					} < 1)
					{
						return false;
					}
					int num8 = combo;
					uint num9 = (uint)reachedSpawnCombo;
					uint num10 = (uint)num8;
					uint num11 = ((num9 != 0) ? (num10 / num9) : 0u);
					int num12 = prevCheckCombo;
					int num13 = reachedSpawnCombo;
					int num14 = num12;
					hitCount = (int)num11 - num13 switch
					{
						0 => 0, 
						-1 => -num14, 
						_ => num14 / num13, 
					};
					return true;
				}
				return false;
			}
			_prevCheckCombo = 0;
			return false;
		}

		public override void Reset()
		{
			_prevCheckCombo = 0;
		}
	}
}

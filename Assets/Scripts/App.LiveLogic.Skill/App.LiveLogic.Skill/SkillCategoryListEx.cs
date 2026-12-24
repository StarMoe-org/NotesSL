using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public static class SkillCategoryListEx
	{
		public static bool HasAnyMatch(this IReadOnlyList<SkillCategory> self, IReadOnlyList<SkillCategory> other)
		{
			if (self != null)
			{
				int count = self.Count;
				if (other == null)
				{
					return false;
				}
				if (count == 0)
				{
					return false;
				}
				int count2 = other.Count;
				if (count2 == 0)
				{
					return (byte)(count2 & 0xFF) != 0;
				}
				for (int num = 0; num < self.Count; num++)
				{
					SkillCategory skillCategory = self[num];
					if (skillCategory != SkillCategory.None)
					{
						int num2 = 0;
						while (num2 < other.Count)
						{
							if (skillCategory != other[num2])
							{
								num2++;
								continue;
							}
							return true;
						}
					}
				}
				return false;
			}
			return false;
		}
	}
}

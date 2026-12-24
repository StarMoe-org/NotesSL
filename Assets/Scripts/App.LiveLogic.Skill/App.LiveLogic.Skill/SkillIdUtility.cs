namespace App.LiveLogic.Skill
{
	public static class SkillIdUtility
	{
		public static long CreateSkillUniqueId(int memberIndex, int skillIndex, long skillDataId, SkillType skillType)
		{
			return skillDataId * 1000L + memberIndex + ((((long)(((skillIndex & 0x7FFFFFFF) + ((skillIndex & 0x1FFFFFFF) << 2)) & 0x7FFFFFFF) << 33 >> 33) & 0x7FFFFFFFFFFFFFFFL) << 1) + (int)skillType * 100;
		}

		public static int CreateSupportSkillEffectIndex(int memberIndex, int slotIndex)
		{
			return slotIndex + memberIndex * 10;
		}

		public static long CreateSkillStateUniqueId(long skillId, int index)
		{
			return skillId * 10L + index;
		}

		public static long CreateSkillEffectUniqueId(int memberIndex, int slotIndex, SkillType skillType, long effectDataId)
		{
			return ((((long)(((slotIndex & 0x7FFFFFFF) + ((slotIndex & 0x1FFFFFFF) << 2)) & 0x7FFFFFFF) << 33 >> 33) & 0x7FFFFFFFFFFFFFFFL) << 1) + memberIndex + (int)skillType * 100 + effectDataId * 1000L;
		}

		public static long CreateSkillEffectStateUniqueId(long skillEffectId, int stateIndex)
		{
			return skillEffectId * 10L + stateIndex;
		}
	}
}

using System;
using MessagePack;

namespace App.LiveLogic.Score
{
	[Serializable]
	[MessagePackObject(false)]
	public class SkillEffectActivationInfo
	{
		[Key(0)]
		public byte Index;

		[Key(1)]
		public byte SkillType;

		[Key(2)]
		public long SkillEffectId;

		[Key(3)]
		public byte Level;

		[Key(4)]
		public long ParentSkillId;

		[Key(5)]
		public int TimeMs;

		[Key(6)]
		public int EndTimeMs;

		public SkillEffectActivationInfo(byte index, byte skillType, long skillEffectId, byte level, long parentSkillId, int timeMs)
		{
			Index = index;
			SkillType = skillType;
			SkillEffectId = skillEffectId;
			Level = level;
			ParentSkillId = parentSkillId;
			TimeMs = timeMs;
			EndTimeMs = 0;
		}
	}
}

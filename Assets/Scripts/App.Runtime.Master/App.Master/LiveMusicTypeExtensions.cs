using System;
using App.LiveBase;

namespace App.Master
{
	public static class LiveMusicTypeExtensions
	{
		public static SkillTargetMusicType ToSkillTargetType(this LiveMusicType musicType)
		{
			if ((uint)musicType >= 6u && musicType != LiveMusicType.All)
			{
				throw new ArgumentOutOfRangeException("musicType", musicType, null);
			}
			return (SkillTargetMusicType)musicType;
		}
	}
}

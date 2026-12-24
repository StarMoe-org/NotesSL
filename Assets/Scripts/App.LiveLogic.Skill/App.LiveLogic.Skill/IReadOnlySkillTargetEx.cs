using App.LiveBase;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public static class IReadOnlySkillTargetEx
	{
		public static bool IsTargetMember(this IReadOnlySkillTarget target, ISkillMember member)
		{
			long bandID = target.BandID;
			bool result;
			if (bandID < 1L || bandID != member.BandID)
			{
				SkillTargetMemberType targetMemberType = target.TargetMemberType;
				if (targetMemberType != SkillTargetMemberType.None && targetMemberType == member.MemberType)
				{
					result = true;
				}
				else
				{
					long characterID = target.CharacterID;
					if (characterID >= 1L && characterID == member.CharacterID)
					{
						result = true;
					}
					else
					{
						long tagID = target.TagID;
						if (tagID >= 1L)
						{
							ValueEnumerable<FromEnumerable<long>, long> valueEnumerable = member.TagIDs.AsValueEnumerable();
							ValueEnumerator<FromEnumerable<long>, long> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
							using FromEnumerable<long> fromEnumerable = valueEnumerable.Enumerator;
							while (true)
							{
								if (fromEnumerable.TryGetNext(out var current))
								{
									if (current != tagID)
									{
										continue;
									}
									result = true;
									break;
								}
								result = false;
								goto end_IL_018a;
							}
							goto IL_0343;
							end_IL_018a:;
						}
						result = target.LiveSkillCategories.HasAnyMatch(member.LiveSkillCategories) || target.GekisouSkillCategories.HasAnyMatch(member.GekisouSkillCategories) || (target.GekisouMissionType != GekisouMissionType.None && ((target.GekisouMissionType == member.GekisouMissionType) ? true : false));
					}
				}
			}
			else
			{
				result = true;
			}
			IL_0343:
			return result;
		}
	}
}

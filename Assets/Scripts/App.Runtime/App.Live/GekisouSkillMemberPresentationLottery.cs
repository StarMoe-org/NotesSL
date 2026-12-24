using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic;
using App.Utility;
using UnityEngine;

namespace App.Live
{
	public sealed class GekisouSkillMemberPresentationLottery
	{
		private readonly ILiveDataContainer _liveDataContainer;

		private readonly List<IMemberData> _cache = new List<IMemberData>(5);

		private IReadOnlyList<IMemberData> Members => _liveDataContainer.MemberDataContainer.SelfMemberList;

		public GekisouSkillMemberPresentationLottery(ILiveDataContainer liveDataContainer)
		{
			_liveDataContainer = liveDataContainer;
		}

		public IMemberData GetMember(GekisouMissionType gekisouMissionType)
		{
			if (gekisouMissionType != GekisouMissionType.None)
			{
				IReadOnlyList<IMemberData> gekisouSkillExecutors = GetGekisouSkillExecutors(gekisouMissionType);
				if (gekisouSkillExecutors.Count >= 1)
				{
					return gekisouSkillExecutors[Random.Range(0, gekisouSkillExecutors.Count)];
				}
				IReadOnlyList<IMemberData> members = Members;
				return members[Random.Range(0, members.Count)];
			}
			return null;
		}

		public IReadOnlyList<IMemberData> GetGekisouSkillExecutors(GekisouMissionType rangeMissionType)
		{
			_cache.Clear();
			if (rangeMissionType != GekisouMissionType.None)
			{
				foreach (IMemberData member in Members)
				{
					if (member.GekisouMissionType.IsCompatibleWith(rangeMissionType))
					{
						_cache.Add(member);
					}
				}
				return _cache;
			}
			return _cache;
		}
	}
}

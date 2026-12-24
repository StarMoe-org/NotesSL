using System.Collections.Generic;
using App.LiveLogic.Score;
using App.LiveLogic.Skill;

namespace App.LiveLogic
{
	public interface IMemberDataContainer : ISkillMemberHandler
	{
		IReadOnlyDictionary<long, ICharacterData> CharacterDataDictionary { get; }

		IReadOnlyList<IMemberData> SelfMemberList { get; }

		IReadOnlyList<ILiveMemberUserData> SelfMemberUserDataList { get; }

		IReadOnlyList<ISupportData> SelfSupportList { get; }

		IReadOnlyList<ILiveSupportUserData> SelfSupportUserDataList { get; }

		IReadOnlyList<ILiveMemberPowerHandler> SelfMemberPowerHandlers { get; }

		IReadOnlyList<int> SelfMemberSkillOrderIndexList { get; }

		IReadOnlyList<IMemberData> SelfMemberSkillOrderMemberList { get; }

		int SelfDeckTotalPower { get; }

		IReadOnlyList<IMemberData>[] PlayerMembersArray { get; }

		IReadOnlyList<UnitPowerBreakdown> UnitPowerBreakdowns { get; }
	}
}

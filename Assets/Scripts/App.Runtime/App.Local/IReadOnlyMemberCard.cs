using System;
using System.Collections.Generic;
using App.CardParameter;
using App.Master;
using App.Sort;

namespace App.Local
{
	public interface IReadOnlyMemberCard : IMemberCardData, IAcquired, IRelease, ICardRarity, ICardPower, ILevel, ICharacter, IAwake, IRank, IIdentifier
	{
		CardType CardType { get; }

		MasterMemberCard MasterMemberCard { get; }

		MasterCharacter Character { get; }

		MasterLeaderSkill LeaderSkill { get; }

		MasterLiveSkill LiveSkill { get; }

		MasterGekisouSkill GekisouSkill { get; }

		bool HasTag(long tagId);
	}
}

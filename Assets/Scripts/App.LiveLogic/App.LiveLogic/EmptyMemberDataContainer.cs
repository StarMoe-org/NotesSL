using System;
using System.Collections.Generic;
using App.LiveLogic.Score;
using App.LiveLogic.Skill;

namespace App.LiveLogic
{
	public class EmptyMemberDataContainer : IMemberDataContainer, ISkillMemberHandler
	{
		private static readonly EmptyMemberDataContainer _instance = new EmptyMemberDataContainer();

		public IReadOnlyDictionary<long, ICharacterData> CharacterDataDictionary { get; } = new Dictionary<long, ICharacterData>();

		public IReadOnlyList<IMemberData> SelfMemberList { get; } = new List<IMemberData>();

		public IReadOnlyList<ILiveMemberUserData> SelfMemberUserDataList { get; } = new List<ILiveMemberUserData>();

		public IReadOnlyList<ISupportData> SelfSupportList { get; } = new List<ISupportData>();

		public IReadOnlyList<ILiveSupportUserData> SelfSupportUserDataList { get; } = new List<ILiveSupportUserData>();

		public IReadOnlyList<ILiveMemberPowerHandler> SelfMemberPowerHandlers { get; } = new List<ILiveMemberPowerHandler>();

		public IReadOnlyList<int> SelfMemberSkillOrderIndexList { get; } = new List<int>();

		public IReadOnlyList<IMemberData> SelfMemberSkillOrderMemberList { get; } = new List<IMemberData>();

		public int SelfDeckTotalPower { get; }

		public IReadOnlyList<IMemberData>[] PlayerMembersArray { get; } = Array.Empty<IReadOnlyList<IMemberData>>();

		public IReadOnlyList<UnitPowerBreakdown> UnitPowerBreakdowns { get; } = Array.Empty<UnitPowerBreakdown>();

		public static EmptyMemberDataContainer Get()
		{
			return _instance;
		}

		private EmptyMemberDataContainer()
		{
		}
	}
}

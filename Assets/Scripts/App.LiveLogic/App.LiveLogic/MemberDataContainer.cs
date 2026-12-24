using System;
using System.Collections.Generic;
using App.LiveLogic.Score;
using App.LiveLogic.Skill;
using ZLinq;

namespace App.LiveLogic
{
	public class MemberDataContainer : IMemberDataContainer, ISkillMemberHandler
	{
		public IReadOnlyDictionary<long, ICharacterData> CharacterDataDictionary { get; }

		public IReadOnlyList<IMemberData> SelfMemberList { get; }

		public IReadOnlyList<ILiveMemberUserData> SelfMemberUserDataList { get; }

		public IReadOnlyList<ISupportData> SelfSupportList { get; }

		public IReadOnlyList<ILiveSupportUserData> SelfSupportUserDataList { get; }

		public IReadOnlyList<ILiveMemberPowerHandler> SelfMemberPowerHandlers { get; }

		public IReadOnlyList<int> SelfMemberSkillOrderIndexList { get; }

		public IReadOnlyList<IMemberData> SelfMemberSkillOrderMemberList { get; }

		public int SelfDeckTotalPower { get; }

		public IReadOnlyList<IMemberData>[] PlayerMembersArray { get; }

		public IReadOnlyList<UnitPowerBreakdown> UnitPowerBreakdowns { get; }

		public ReportStartCondition ReportStartCondition { get; }

		public MemberDataContainer(IReadOnlyDictionary<long, ICharacterData> characterDataDictionary, IReadOnlyList<IMemberData> selfMemberList, IReadOnlyList<ILiveMemberUserData> selfMemberUserDataList, IReadOnlyList<ISupportData> selfSupportList, IReadOnlyList<ILiveSupportUserData> selfSupportUserDataList, IReadOnlyList<ILiveMemberPowerHandler> selfMemberCardPowerHandlers, int selfDeckTotalPower, IReadOnlyList<IMemberData>[] playerMembersArray, IReadOnlyList<UnitPowerBreakdown> unitPowerBreakdowns = null, ReportStartCondition reportStartCondition = null)
		{
			IReadOnlyList<UnitPowerBreakdown> readOnlyList = ((unitPowerBreakdowns == null) ? Array.Empty<UnitPowerBreakdown>() : unitPowerBreakdowns);
			CharacterDataDictionary = characterDataDictionary;
			SelfMemberList = selfMemberList;
			SelfMemberUserDataList = selfMemberUserDataList;
			SelfSupportList = selfSupportList;
			SelfSupportUserDataList = selfSupportUserDataList;
			SelfMemberPowerHandlers = selfMemberCardPowerHandlers;
			int num = selfMemberList.Count;
			int[] array = new int[num];
			if (num >= 1)
			{
				int num2 = array.Length;
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					if ((uint)num2 == num3)
					{
						throw new IndexOutOfRangeException();
					}
					array[(nint)num3] = num4;
					if ((uint)num == num3 + 1L)
					{
						break;
					}
					num3++;
					num4++;
				}
			}
			if (num + -1 >= 1)
			{
				long num5 = (uint)(num + -1);
				while (true)
				{
					int num6 = LiveRandom.Range(LiveRandomType.MemberShuffle, num);
					int num7 = array.Length;
					if ((uint)num5 >= (uint)num7)
					{
						throw new IndexOutOfRangeException();
					}
					if ((uint)num6 >= (uint)num7)
					{
						throw new IndexOutOfRangeException();
					}
					int num8 = array[(nint)num5];
					array[(nint)num5] = array[num6];
					array[num6] = num8;
					if (num5 <= 1L)
					{
						break;
					}
					num += -1;
					num5 += -1L;
				}
			}
			SelfMemberSkillOrderIndexList = array;
			SelfMemberSkillOrderMemberList = (from i in array.AsValueEnumerable()
				select selfMemberList[i]).ToArray();
			SelfDeckTotalPower = selfDeckTotalPower;
			PlayerMembersArray = playerMembersArray;
			UnitPowerBreakdowns = readOnlyList;
			ReportStartCondition = reportStartCondition;
		}
	}
}

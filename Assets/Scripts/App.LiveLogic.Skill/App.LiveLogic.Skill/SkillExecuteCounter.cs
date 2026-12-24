using System;
using System.Collections.Generic;
using UnityEngine;

namespace App.LiveLogic.Skill
{
	[Serializable]
	public class SkillExecuteCounter
	{
		public class Result
		{
			public long CardId { get; internal set; }

			public long SkillId { get; internal set; }

			public SkillType SkillType { get; internal set; }

			public int Count { get; internal set; }
		}

		[Serializable]
		private class SkillExecuteCount
		{
			public long skillId;

			public SkillType skillType = SkillType.None;

			public int count;
		}

		[SerializeField]
		private SkillExecuteCount[] _skillExecuteCountList;

		private static readonly SkillType[] CountedSkillTypes = new SkillType[5]
		{
			SkillType.Leader,
			SkillType.Live,
			SkillType.Support,
			SkillType.Gekisou,
			SkillType.GekisouSupport
		};

		private static readonly int SkillExecuteCountListSize;

		public SkillExecuteCounter()
		{
			_skillExecuteCountList = new SkillExecuteCount[SkillExecuteCountListSize];
			SkillExecuteCount[] skillExecuteCountList = _skillExecuteCountList;
			long num = 0L;
			while (true)
			{
				if (num >= skillExecuteCountList.Length)
				{
					return;
				}
				SkillExecuteCount skillExecuteCount = new SkillExecuteCount();
				object obj = skillExecuteCount;
				if (((!skillExecuteCountList.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					break;
				}
				skillExecuteCountList[(nint)num] = skillExecuteCount;
				skillExecuteCountList = _skillExecuteCountList;
				num++;
			}
			throw new ArrayTypeMismatchException();
		}

		public void UpdateCount(IReadOnlySkillFrameResult frameResult)
		{
			ReadOnlySpan<IReadOnlySkillState> currentFrameUpdateSkill = frameResult.GetCurrentFrameUpdateSkill();
			if (currentFrameUpdateSkill.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				IReadOnlySkillState readOnlySkillState = currentFrameUpdateSkill[(int)num];
				if (readOnlySkillState.SimulateState == SkillSimulateState.ExecuteFrame)
				{
					SkillExecuteCount skillExecuteCount = GetSkillExecuteCount(readOnlySkillState.Skill);
					skillExecuteCount.count++;
				}
				if (num + 1L == (uint)currentFrameUpdateSkill.Length)
				{
					break;
				}
				num++;
			}
		}

		private SkillExecuteCount GetSkillExecuteCount(IReadOnlySkill skill)
		{
			int index = GetIndex(skill.MemberSkillIndex, skill.SlotIndex, skill.Type);
			SkillExecuteCount skillExecuteCount = _skillExecuteCountList[index];
			if (skillExecuteCount.skillType == SkillType.None)
			{
				skillExecuteCount.skillType = skill.Type;
				skillExecuteCount.skillId = skill.DataId;
			}
			return skillExecuteCount;
		}

		private static int GetIndex(int memberSkillIndex, int slotIndex, SkillType skillType)
		{
			if ((uint)slotIndex < 2u)
			{
				SkillType[] countedSkillTypes = CountedSkillTypes;
				if (countedSkillTypes == null)
				{
					throw new NullReferenceException();
				}
				return slotIndex | ((((GetTypeIndex(skillType) & 0x7FFFFFFF) + (((countedSkillTypes.Length & 0x7FFFFFFF) * (memberSkillIndex & 0x7FFFFFFF)) & 0x7FFFFFFF)) & 0x7FFFFFFF) << 1);
			}
			throw new ArgumentOutOfRangeException("slotIndex", slotIndex, null);
		}

		private static int GetTypeIndex(SkillType skillType)
		{
			int num = 0;
			long num2 = 0L;
			while (num < CountedSkillTypes.Length)
			{
				if (CountedSkillTypes[(nint)num2] != skillType)
				{
					num2 = (uint)(num + 1);
					num++;
					continue;
				}
				return num;
			}
			throw new ArgumentOutOfRangeException("skillType", skillType, null);
		}

		public IReadOnlyList<Result> GetResultList(IReadOnlyList<long> sortedMemberCardIdList, IReadOnlyList<long> sortedSupportCardIdList)
		{
			List<Result> list = new List<Result>();
			SkillExecuteCount[] skillExecuteCountList = _skillExecuteCountList;
			int num = skillExecuteCountList.Length;
			int num4;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if (num == num2)
					{
						throw new IndexOutOfRangeException();
					}
					if (skillExecuteCountList[(nint)num3] == null)
					{
						throw new NullReferenceException();
					}
					if ((num & ~((int)((uint)num >> 31 << 31) >> 31)) == num2 + 1)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
				num4 = 0;
			}
			else
			{
				num4 = 0;
			}
			while (true)
			{
				SkillType[] countedSkillTypes = CountedSkillTypes;
				if (countedSkillTypes.Length >= 1)
				{
					long num5 = 0L;
					while (true)
					{
						SkillType skillType = countedSkillTypes[(nint)num5];
						int num6 = 0;
						while (true)
						{
							int index = GetIndex(num4, num6, skillType);
							SkillExecuteCount skillExecuteCount = _skillExecuteCountList[index];
							if (skillExecuteCount.skillType != SkillType.None)
							{
								int num7;
								int num8;
								if (sortedMemberCardIdList != null)
								{
									num7 = sortedMemberCardIdList.Count;
									if (sortedSupportCardIdList == null)
									{
										num8 = -1;
										goto IL_027c;
									}
								}
								else
								{
									if (sortedSupportCardIdList == null)
									{
										num7 = -1;
										num8 = -1;
										goto IL_027c;
									}
									num7 = -1;
								}
								num8 = sortedSupportCardIdList.Count;
								IL_027c:
								long cardId;
								try
								{
									SkillType skillType2 = skillExecuteCount.skillType;
									cardId = ((skillType2 > (SkillType)2) ? (skillType2 switch
									{
										SkillType.GekisouSupport => sortedSupportCardIdList[num4], 
										SkillType.Gekisou => sortedMemberCardIdList[num4], 
										SkillType.Support => sortedSupportCardIdList[num4], 
										_ => throw new ArgumentOutOfRangeException(), 
									}) : (skillType2 switch
									{
										SkillType.Live => sortedMemberCardIdList[num4], 
										SkillType.Leader => sortedMemberCardIdList[num4], 
										_ => throw new ArgumentOutOfRangeException(), 
									}));
								}
								catch (Exception ex)
								{
									Debug.LogError($"[NRE調査:Mission] GetResultList CardId resolve failed memberSkillIndex={num4} skillType={skillExecuteCount.skillType} memberLen={num7} supportLen={num8} ex={ex.GetType().Name}:{ex.Message}");
									throw;
								}
								Result result = new Result();
								long skillId = skillExecuteCount.skillId;
								SkillType skillType3 = skillExecuteCount.skillType;
								int count = skillExecuteCount.count;
								result.CardId = cardId;
								result.SkillId = skillId;
								result.SkillType = skillType3;
								result.Count = count;
								list.Add(result);
							}
							if (num6 + 1 == 2)
							{
								break;
							}
							num6++;
							continue;
						}
						if (num5 + 1L >= countedSkillTypes.Length)
						{
							break;
						}
						num5++;
					}
				}
				if (num4 + 1 == 5)
				{
					break;
				}
				num4++;
			}
			return list;
		}

		public void Reset()
		{
			SkillExecuteCount[] skillExecuteCountList = _skillExecuteCountList;
			int num = skillExecuteCountList.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if (num == num2)
				{
					throw new IndexOutOfRangeException();
				}
				SkillExecuteCount skillExecuteCount = skillExecuteCountList[(nint)num3];
				skillExecuteCount.skillId = 0L;
				skillExecuteCount.skillType = SkillType.None;
				skillExecuteCount.count = 0;
				if ((num & ~((int)((uint)num >> 31 << 31) >> 31)) == num2 + 1)
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		static SkillExecuteCounter()
		{
			int num = CountedSkillTypes.Length;
			SkillExecuteCountListSize = (((num & 0x7FFFFFFF) + ((num & 0x1FFFFFFF) << 2)) & 0x7FFFFFFF) << 1;
		}
	}
}

using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public class EmptySkillDataContainer : ISkillDataContainer
	{
		private static readonly EmptySkillDataContainer _instance = new EmptySkillDataContainer();

		public IReadOnlyList<ILiveSkillData> LiveSkillOrder { get; } = new List<ILiveSkillData>();

		public IReadOnlyList<IReadOnlyList<ISupportSkillData>> SupportSkillOrder { get; } = new List<IReadOnlyList<ISupportSkillData>>();

		public IReadOnlyList<IGekisouSkillData> GekisouSkillOrder { get; } = new List<IGekisouSkillData>();

		public IReadOnlyList<IReadOnlyList<IGekisouSupportSkillData>> GekisouSupportSkillOrder { get; } = new List<IReadOnlyList<IGekisouSupportSkillData>>();

		public IReadOnlyDictionary<SkillType, IReadOnlyDictionary<long, IReadOnlyDictionary<int, IReadOnlyList<long>>>> SkillEffectIdsDictionary { get; } = new Dictionary<SkillType, IReadOnlyDictionary<long, IReadOnlyDictionary<int, IReadOnlyList<long>>>>
		{
			{
				SkillType.Live,
				new Dictionary<long, IReadOnlyDictionary<int, IReadOnlyList<long>>>()
			},
			{
				SkillType.Support,
				new Dictionary<long, IReadOnlyDictionary<int, IReadOnlyList<long>>>()
			},
			{
				SkillType.Gekisou,
				new Dictionary<long, IReadOnlyDictionary<int, IReadOnlyList<long>>>()
			},
			{
				SkillType.GekisouSupport,
				new Dictionary<long, IReadOnlyDictionary<int, IReadOnlyList<long>>>()
			}
		};

		public IReadOnlyDictionary<SkillType, IReadOnlyDictionary<long, ISkillEffectData>> EffectDictionary { get; } = new Dictionary<SkillType, IReadOnlyDictionary<long, ISkillEffectData>>
		{
			{
				SkillType.Live,
				new Dictionary<long, ISkillEffectData>()
			},
			{
				SkillType.Support,
				new Dictionary<long, ISkillEffectData>()
			},
			{
				SkillType.Gekisou,
				new Dictionary<long, ISkillEffectData>()
			},
			{
				SkillType.GekisouSupport,
				new Dictionary<long, ISkillEffectData>()
			}
		};

		public IReadOnlyDictionary<long, IReadOnlySkillTarget> SkillTargetDictionary { get; } = new Dictionary<long, IReadOnlySkillTarget>();

		public IReadOnlyDictionary<int, IReadOnlyList<IReadOnlyList<long>>> SkillConditionIdsDictionary { get; } = new Dictionary<int, IReadOnlyList<IReadOnlyList<long>>>();

		public IReadOnlyDictionary<long, ISkillConditionData> SkillConditionDictionary { get; } = new Dictionary<long, ISkillConditionData>();

		public IReadOnlyDictionary<long, ISkillCumulativeConditionData> SkillCumulativeConditionDictionary { get; } = new Dictionary<long, ISkillCumulativeConditionData>();

		public static EmptySkillDataContainer Get()
		{
			return _instance;
		}

		private EmptySkillDataContainer()
		{
		}
	}
}

using System;
using System.Collections.Generic;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterMemberCardAwakeBox : MasterDataModelBox<MasterMemberCardAwake, long>
	{
		private readonly Dictionary<(int group, int awakeCount), MasterMemberCardAwake> _cardAwakeByGroupAndAwakeCount = new Dictionary<(int, int), MasterMemberCardAwake>();

		private readonly Dictionary<int, MasterMemberCardAwake> _maxCardAwakeByGroup = new Dictionary<int, MasterMemberCardAwake>();

		public static MasterMemberCardAwakeBox Load()
		{
			return MasterDataModelBox<MasterMemberCardAwake, long>.Load<MasterMemberCardAwakeBox>("MasterMemberCardAwake");
		}

		protected override void OnChange()
		{
			_cardAwakeByGroupAndAwakeCount.Clear();
			_maxCardAwakeByGroup.Clear();
		}

		public MasterMemberCardAwake GetMemberCardAwakeByGroupAndAwakeCount(int group, int awakeCount)
		{
			int group2 = group;
			int awakeCount2 = awakeCount;
			Dictionary<(int, int), MasterMemberCardAwake> cardAwakeByGroupAndAwakeCount = _cardAwakeByGroupAndAwakeCount;
			(int, int) tuple = default;
			MasterMemberCardAwake masterMemberCardAwake;
			if (cardAwakeByGroupAndAwakeCount.TryGetValue((group, awakeCount), out var value))
			{
				masterMemberCardAwake = value;
			}
			else
			{
				masterMemberCardAwake = this.AsValueEnumerable().FirstOrDefault((MasterMemberCardAwake x) => x.Group == group2 && x.AwakeCount == awakeCount2);
				int item = group2;
				int item2 = awakeCount2;
				Dictionary<(int, int), MasterMemberCardAwake> cardAwakeByGroupAndAwakeCount2 = _cardAwakeByGroupAndAwakeCount;
				(int, int) tuple2 = default;
				cardAwakeByGroupAndAwakeCount2.Add((item, item2), masterMemberCardAwake);
			}
			return masterMemberCardAwake;
		}
	}
}

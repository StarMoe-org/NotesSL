using System;
using System.Collections.Generic;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLoadingTipsBox : MasterDataModelBox<MasterLoadingTips, long>
	{
		public static MasterLoadingTipsBox Load()
		{
			return MasterDataModelBox<MasterLoadingTips, long>.Load<MasterLoadingTipsBox>("MasterLoadingTips");
		}

		public bool TryGetRandomDeliveredTip(DateTime nowUtc, out MasterLoadingTips tip)
		{
			List<MasterLoadingTips> list = new List<MasterLoadingTips>();
			using (IEnumerator<MasterLoadingTips> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					MasterLoadingTips current = enumerator.Current;
					if (current.IsWithinPeriodUtc(nowUtc))
					{
						list.Add(current);
					}
				}
			}
			int count = list.Count;
			tip = ((count == 0) ? null : list[new Random().Next(0, list.Count)]);
			return count != 0;
		}

		public int GetDeliveredTipsCount(DateTime nowUtc)
		{
			using IEnumerator<MasterLoadingTips> enumerator = GetEnumerator();
			int num2;
			if (enumerator != null)
			{
				int num = 0;
				while (true)
				{
					num2 = num;
					if (!enumerator.MoveNext())
					{
						break;
					}
					num2 = num;
					num2 = num;
					MasterLoadingTips current = enumerator.Current;
					num2 = num;
					num2 = num;
					bool flag = current.IsWithinPeriodUtc(nowUtc);
					num2 = num + (flag ? 1 : 0);
					num += (flag ? 1 : 0);
				}
				return num;
			}
			num2 = 0;
			throw new NullReferenceException();
		}
	}
}

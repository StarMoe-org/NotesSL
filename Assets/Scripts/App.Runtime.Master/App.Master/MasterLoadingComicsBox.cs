using System;
using System.Collections.Generic;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLoadingComicsBox : MasterDataModelBox<MasterLoadingComics, long>
	{
		public static MasterLoadingComicsBox Load()
		{
			return MasterDataModelBox<MasterLoadingComics, long>.Load<MasterLoadingComicsBox>("MasterLoadingComics");
		}

		public bool TryGetRandomDeliveredComic(Func<MasterLoadingComics, bool> canShow, DateTime nowUtc, out MasterLoadingComics comic)
		{
			List<MasterLoadingComics> list = new List<MasterLoadingComics>();
			using (IEnumerator<MasterLoadingComics> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					MasterLoadingComics current = enumerator.Current;
					if (current.IsWithinPeriodUtc(nowUtc) && canShow(current))
					{
						list.Add(current);
					}
				}
			}
			int count = list.Count;
			comic = ((count == 0) ? null : list[new Random().Next(0, list.Count)]);
			return count != 0;
		}

		public int GetDeliveredComicsCount(Func<MasterLoadingComics, bool> canShow, DateTime nowUtc)
		{
			IEnumerator<MasterLoadingComics> enumerator = GetEnumerator();
			int num = 0;
			try
			{
				while (true)
				{
					int num2 = num;
					num2 = num;
					if (!enumerator.MoveNext())
					{
						break;
					}
					num2 = num;
					num2 = num;
					MasterLoadingComics current = enumerator.Current;
					num2 = num;
					num2 = num;
					if (current.IsWithinPeriodUtc(nowUtc))
					{
						num2 = 0;
						num2 = num;
						num += (canShow(current) ? 1 : 0);
					}
				}
				return num;
			}
			finally
			{
				enumerator?.Dispose();
			}
		}
	}
}

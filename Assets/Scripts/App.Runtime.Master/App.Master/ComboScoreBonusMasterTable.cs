using System;
using System.Collections.Generic;
using App.LiveBase;

namespace App.Master
{
	internal sealed class ComboScoreBonusMasterTable : IComboScoreBonusMasterTable
	{
		private readonly int[][] _thresholdsByType;

		private readonly float[][] _cumulativesByType;

		private ComboScoreBonusMasterTable(int[][] thresholds, float[][] cumulatives)
		{
			_thresholdsByType = thresholds;
			_cumulativesByType = cumulatives;
		}

		public static ComboScoreBonusMasterTable Build(MasterLiveComboScoreBonusBox box)
		{
			int length = Enum.GetValues(typeof(ComboBonusType)).Length;
			int[][] array = new int[length][];
			float[][] array2 = new float[length][];
			if (box != null)
			{
				Dictionary<ComboBonusType, List<MasterLiveComboScoreBonus>> dictionary = new Dictionary<ComboBonusType, List<MasterLiveComboScoreBonus>>();
				foreach (long allID in box.GetAllIDs())
				{
					if (box.TryGet(allID, out var data))
					{
						List<MasterLiveComboScoreBonus> list;
						if (dictionary.TryGetValue(data.ComboBonusType, out var value))
						{
							list = value;
						}
						else
						{
							list = new List<MasterLiveComboScoreBonus>();
							dictionary[data.ComboBonusType] = list;
						}
						list.Add(data);
					}
				}
				foreach (KeyValuePair<ComboBonusType, List<MasterLiveComboScoreBonus>> item in dictionary)
				{
					Comparison<MasterLiveComboScoreBonus> comparison = (MasterLiveComboScoreBonus a, MasterLiveComboScoreBonus b) => a.RequiredComboCount.CompareTo(b.RequiredComboCount);
					item.Value.Sort(comparison);
					int[] array3 = new int[item.Value.Count];
					float[] array4 = new float[item.Value.Count];
					if (item.Value.Count >= 1)
					{
						int num = 0;
						long num2 = 0L;
						float num3 = 0f;
						while (true)
						{
							array3[(nint)num2] = item.Value[num].RequiredComboCount;
							float bonusFactor = item.Value[num].BonusFactor;
							array4[(nint)num2] = num3 + bonusFactor;
							if (num2 + 1L >= item.Value.Count)
							{
								break;
							}
							num++;
							num2++;
							num3 += bonusFactor;
						}
					}
					array[(int)item.Key] = array3;
					array2[(int)item.Key] = array4;
				}
			}
			return new ComboScoreBonusMasterTable(array, array2);
		}

		public float GetCumulativeFactor(ComboBonusType type, int combo)
		{
			if ((uint)type >> 31 << 31 != 0)
			{
				return 0f;
			}
			int[][] thresholdsByType = _thresholdsByType;
			if (thresholdsByType.Length <= (int)type)
			{
				return 0f;
			}
			float[][] cumulativesByType = _cumulativesByType;
			if ((uint)type >= (uint)cumulativesByType.Length)
			{
				throw new IndexOutOfRangeException();
			}
			int[] array = thresholdsByType[(int)type];
			if (array == null)
			{
				return 0f;
			}
			int num = array.Length;
			if (num == 0)
			{
				return 0f;
			}
			if (array[0] > combo)
			{
				return 0f;
			}
			float[] array2 = cumulativesByType[(int)type];
			long num8;
			if (num + -1 >= 1)
			{
				uint num2 = (uint)(num + -1);
				int num3 = 0;
				int num7;
				while (true)
				{
					int num4 = (int)((uint)(((int)num2 + num3 + 1 >= 0) ? ((int)num2 + num3 + 1) : ((int)num2 + num3 + 2)) >> 1 << 1) >> 1;
					int num5 = array[num4];
					int num6 = ((num5 <= combo) ? ((int)num2) : (num4 + -1));
					num7 = ((num5 <= combo) ? num4 : num3);
					if (num7 >= num6)
					{
						break;
					}
					num2 = (uint)num6;
					num3 = num7;
				}
				num8 = (uint)num7;
			}
			else
			{
				num8 = 0L;
			}
			return array2[(nint)num8];
		}
	}
}

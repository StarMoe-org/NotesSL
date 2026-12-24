using System;
using App.LiveBase;
using UnityEngine;

namespace App.LiveLogic
{
	[Serializable]
	public sealed class LuckScore
	{
		[SerializeField]
		private int _totalBonusPoint;

		[SerializeField]
		internal int _gaugeValue;

		[SerializeField]
		internal int _lotCount;

		[SerializeField]
		private int _rushCombo;

		[SerializeField]
		private int _noLuckCount;

		[SerializeField]
		private int _luckyCount;

		[SerializeField]
		private int _superLuckyCount;

		[SerializeField]
		private int _luckyRushCount;

		public int TotalBonusPoint => _totalBonusPoint;

		public float NormalizedGaugeValue => (float)_gaugeValue / (float)_gaugeMaxValue;

		public int GaugeValue => _gaugeValue;

		public int LotCount => _lotCount;

		public int RushCombo => _rushCombo;

		public int NoLuckCount => _noLuckCount;

		public int LuckyCount => _luckyCount;

		public int SuperLuckyCount => _superLuckyCount;

		public int LuckyRushCount => _luckyRushCount;

		public ChanceNoteLotResult Next { get; private set; } = ChanceNoteLotResult.Invalid;

		private int _gaugeMaxValue = 100;

		private int _gaugeMaxValueDefault = 100;

		private int _gaugeMaxValueRushMode = 50;

		public bool IsRush => _rushCombo != 0;

		public int GaugeMaxValue => _gaugeMaxValue;

		public void Initialize(int gaugeMax, int rushGaugeMax)
		{
			if (gaugeMax < 1 || rushGaugeMax < 1)
			{
				return;
			}
			int gaugeMaxValue = _gaugeMaxValue;
			_gaugeMaxValueDefault = gaugeMax;
			_gaugeMaxValueRushMode = rushGaugeMax;
			if (gaugeMaxValue == gaugeMax)
			{
				return;
			}
			int num = _gaugeValue;
			_gaugeMaxValue = gaugeMax;
			if (num > gaugeMax)
			{
				int num2 = _lotCount;
				_gaugeValue = gaugeMax;
				while (num - gaugeMax >= gaugeMax)
				{
					num -= gaugeMax;
					num2++;
				}
				_gaugeValue = num - gaugeMax;
				_lotCount = num2 + 1;
			}
		}

		public void AddBonusPoint(int value)
		{
			_totalBonusPoint += value;
		}

		public void SetNext(ChanceNoteLotResult lotResult)
		{
			Next = lotResult;
		}

		public void AddScore(ChanceNoteLotResult lotResult)
		{
			int totalBonusPoint = _totalBonusPoint;
			_totalBonusPoint = (((uint)(lotResult + -1) <= 2u) ? ((lotResult + -1 != ChanceNoteLotResult.Miss) ? 10 : 5) : 0) + totalBonusPoint;
			CountLotResult(lotResult);
			ChangeChanceType(lotResult);
		}

		private void CountLotResult(ChanceNoteLotResult lotResult)
		{
			switch (lotResult)
			{
			case ChanceNoteLotResult.Hit:
				_luckyCount++;
				break;
			case ChanceNoteLotResult.Miss:
				_noLuckCount++;
				break;
			case ChanceNoteLotResult.Critical:
				_luckyRushCount++;
				break;
			case ChanceNoteLotResult.SuperHit:
				_superLuckyCount++;
				break;
			}
		}

		private void ChangeChanceType(ChanceNoteLotResult lotResult)
		{
			if ((uint)lotResult >= 3u)
			{
				if (lotResult != ChanceNoteLotResult.Critical)
				{
					return;
				}
				int rushCombo = _rushCombo;
				int gaugeMaxValueRushMode = _gaugeMaxValueRushMode;
				_rushCombo = rushCombo + 1;
				if (gaugeMaxValueRushMode < 1 || _gaugeMaxValue == gaugeMaxValueRushMode)
				{
					return;
				}
				int num = _gaugeValue;
				_gaugeMaxValue = gaugeMaxValueRushMode;
				if (num > gaugeMaxValueRushMode)
				{
					int num2 = _lotCount;
					_gaugeValue = gaugeMaxValueRushMode;
					while (num - gaugeMaxValueRushMode >= gaugeMaxValueRushMode)
					{
						num -= gaugeMaxValueRushMode;
						num2++;
					}
					int gaugeValue = num - gaugeMaxValueRushMode;
					int lotCount = num2 + 1;
					_gaugeValue = gaugeValue;
					_lotCount = lotCount;
				}
				return;
			}
			int gaugeMaxValueDefault = _gaugeMaxValueDefault;
			_rushCombo = 0;
			if (gaugeMaxValueDefault < 1 || _gaugeMaxValue == gaugeMaxValueDefault)
			{
				return;
			}
			int num3 = _gaugeValue;
			_gaugeMaxValue = gaugeMaxValueDefault;
			if (num3 > gaugeMaxValueDefault)
			{
				int num4 = _lotCount;
				_gaugeValue = gaugeMaxValueDefault;
				while (num3 - gaugeMaxValueDefault >= gaugeMaxValueDefault)
				{
					num3 -= gaugeMaxValueDefault;
					num4++;
				}
				int gaugeValue = num3 - gaugeMaxValueDefault;
				int lotCount = num4 + 1;
				_gaugeValue = gaugeValue;
				_lotCount = lotCount;
			}
		}
	}
}

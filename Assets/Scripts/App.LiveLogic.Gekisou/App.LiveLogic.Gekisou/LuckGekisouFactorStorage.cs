using System;
using System.Collections.Generic;
using App.LiveBase;
using UnityEngine;

namespace App.LiveLogic.Gekisou
{
	[Serializable]
	public sealed class LuckGekisouFactorStorage : ILuckGekisouFactorHandle
	{
		private struct FactorCommand
		{
			public int TimeMs;

			public float Delta;
		}

		private readonly List<FactorCommand> _lotProbabilityUpCommands = new List<FactorCommand>(8);

		private readonly List<FactorCommand> _gaugeUpCommands = new List<FactorCommand>(8);

		private readonly Dictionary<int, float> _lotProbabilityUpDict = new Dictionary<int, float>();

		private readonly Dictionary<int, float> _gaugeUpDict = new Dictionary<int, float>();

		private int _currentId;

		[SerializeField]
		private float _lotProbabilityUpFactor;

		[SerializeField]
		private float _gaugeUpFactor;

		public float GetGaugeUpFactorAt(int timeMs)
		{
			List<FactorCommand>.Enumerator enumerator = _gaugeUpCommands.GetEnumerator();
			float num = 0f;
			try
			{
				while (enumerator.MoveNext())
				{
					FactorCommand current = enumerator.Current;
					if (current.TimeMs <= timeMs)
					{
						num += current.Delta;
					}
				}
				return num;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		public float GetLotProbabilityUpFactorAt(int timeMs)
		{
			List<FactorCommand>.Enumerator enumerator = _lotProbabilityUpCommands.GetEnumerator();
			float num = 0f;
			try
			{
				while (enumerator.MoveNext())
				{
					FactorCommand current = enumerator.Current;
					if (current.TimeMs <= timeMs)
					{
						num += current.Delta;
					}
				}
				return num;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		public int AddLuckLotProbabilityUp(int timeMs, float factor)
		{
			int currentId = _currentId;
			Dictionary<int, float> lotProbabilityUpDict = _lotProbabilityUpDict;
			_currentId = currentId + 1;
			lotProbabilityUpDict[currentId + 1] = factor;
			_lotProbabilityUpCommands.Add(new FactorCommand
			{
				TimeMs = timeMs,
				Delta = factor
			});
			float lotProbabilityUpFactor = _lotProbabilityUpFactor;
			int currentId2 = _currentId;
			_lotProbabilityUpFactor = lotProbabilityUpFactor + factor;
			return currentId2;
		}

		public void SubtractLuckLotProbabilityUp(int timeMs, int factorId)
		{
			if (_lotProbabilityUpDict.TryGetValue(factorId, out var value))
			{
				bool flag = _lotProbabilityUpDict.Remove(factorId);
				_lotProbabilityUpCommands.Add(new FactorCommand
				{
					TimeMs = timeMs,
					Delta = BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(value) ^ int.MinValue)
				});
				_lotProbabilityUpFactor -= value;
				return;
			}
			throw new KeyNotFoundException($"Factor ID {factorId} not found.");
		}

		public int AddLuckGaugeUp(int timeMs, float factor)
		{
			int currentId = _currentId;
			Dictionary<int, float> gaugeUpDict = _gaugeUpDict;
			_currentId = currentId + 1;
			gaugeUpDict[currentId + 1] = factor;
			_gaugeUpCommands.Add(new FactorCommand
			{
				TimeMs = timeMs,
				Delta = factor
			});
			float gaugeUpFactor = _gaugeUpFactor;
			int currentId2 = _currentId;
			_gaugeUpFactor = gaugeUpFactor + factor;
			return currentId2;
		}

		public void SubtractLuckGaugeUp(int timeMs, int factorId)
		{
			if (_gaugeUpDict.TryGetValue(factorId, out var value))
			{
				bool flag = _gaugeUpDict.Remove(factorId);
				_gaugeUpCommands.Add(new FactorCommand
				{
					TimeMs = timeMs,
					Delta = BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(value) ^ int.MinValue)
				});
				_gaugeUpFactor -= value;
				return;
			}
			throw new KeyNotFoundException($"Factor ID {factorId} not found.");
		}
	}
}

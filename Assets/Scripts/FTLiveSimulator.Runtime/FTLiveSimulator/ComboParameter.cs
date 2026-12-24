using System;
using UnityEngine;

namespace FTLiveSimulator
{
	[Serializable]
	public class ComboParameter : IReadOnlyComboParameter
	{
		[SerializeField]
		private int _currentCombo;

		[SerializeField]
		private int _maxCombo;

		[SerializeField]
		private bool _isAllPerfect;

		[SerializeField]
		private bool _isFullCombo;

		public int CurrentCombo => _currentCombo;

		public int MaxCombo => _maxCombo;

		public bool IsAllPerfect => _isAllPerfect;

		public bool IsFullCombo => _isFullCombo;

		public ComboParameter()
		{
			_currentCombo = 0;
			_maxCombo = 0;
			_isAllPerfect = true;
			_isFullCombo = true;
		}

		public void UpdateFromCounter(ComboCounter counter, int timeMs)
		{
			_currentCombo = counter.GetTimingCombo(timeMs);
			_maxCombo = counter.GetTimingMaxCombo(timeMs);
			_isAllPerfect = counter.GetTimingIsAllPerfect(timeMs);
			_isFullCombo = counter.GetTimingIsFullCombo(timeMs);
		}
	}
}

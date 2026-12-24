using System;
using UnityEngine;

namespace App.LiveLogic
{
	[Serializable]
	public class LifeParameter : IReadOnlyLifeParameter
	{
		[SerializeField]
		private int _currentLife;

		[SerializeField]
		private int _internalMaxLife;

		public int CurrentLife => _currentLife;

		public int MaxLife => _internalMaxLife;

		public int InitialLife { get; private set; }

		public int BaseMaxLife { get; private set; }

		public void SetCurrentLife(int life)
		{
			_currentLife = life;
		}

		public void SetInternalMaxLife(int maxLife)
		{
			_internalMaxLife = maxLife;
		}

		public LifeParameter(int initLife, int maxLife)
		{
			_currentLife = initLife;
			_internalMaxLife = maxLife;
			InitialLife = initLife;
			BaseMaxLife = maxLife;
		}
	}
}

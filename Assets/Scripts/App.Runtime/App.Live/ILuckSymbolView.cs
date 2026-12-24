using App.LiveBase;
using UnityEngine;

namespace App.Live
{
	public interface ILuckSymbolView
	{
		void Initialize();

		void ManualUpdate(float deltaTime);

		void ResetView();

		void SetGauge(float value, ChanceNoteLotResult next, bool isRush);

		void SetLotResult(ChanceNoteLotResult result, int rushCombo);

		void SetRootScale(Vector3 scale);
	}
}

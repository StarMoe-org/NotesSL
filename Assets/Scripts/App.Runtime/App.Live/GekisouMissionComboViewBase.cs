using System;
using App.LiveBase;
using App.LiveLogic.Gekisou;
using SiriusAsset;
using UnityEngine;

namespace App.Live
{
	public abstract class GekisouMissionComboViewBase : MonoBehaviour, IGekisouMissionComboView
	{
		private bool _isKeptAfterRangeEnd;

		public abstract void SetSpriteAssets(GekisouNumberSpriteAsset numberSpriteAsset);

		protected abstract void UpdateComboCount(int count);

		protected abstract void UpdateComboBonus(float factor);

		protected abstract void InitializeNumberViews();

		protected abstract void ShowAddedCombo(int addedCombo, int simulateTimeMs);

		protected abstract void UpdateAddedComboLifetime(int simulateTimeMs);

		public void SetKeptAfterRangeEnd(bool isKept)
		{
			_isKeptAfterRangeEnd = isKept;
		}

		public void SetScale(float scale)
		{
			Transform transform = base.transform;
			float x = Vector3.one.x;
			float y = Vector3.one.y;
			float z = Vector3.one.z;
			transform.localScale = new Vector3
			{
				x = x * scale,
				y = y * scale,
				z = z * scale
			};
		}

		public void Initialize()
		{
			gameObject.SetActive(value: false);
			InitializeNumberViews();
		}

		public void ManualUpdate(IReadOnlyLiveFrameResult frameResult)
		{
			IReadOnlyGekisouFrameResult gekisouFrameResult = frameResult.GekisouFrameResult;
			if (gekisouFrameResult == null)
			{
				return;
			}
			UpdateAddedComboLifetime(gekisouFrameResult.SimulateTimeMs);
			ReadOnlySpan<int> currentFrameStateUpdateRangeIndexList = gekisouFrameResult.CurrentFrameStateUpdateRangeIndexList;
			if (currentFrameStateUpdateRangeIndexList.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					IReadOnlyGekisouRangeState gekisouRangeState = gekisouFrameResult.GetGekisouRangeState(currentFrameStateUpdateRangeIndexList[(int)num]);
					GameObjectExtension.SetActiveFast(active: gekisouRangeState.GekisouRange.GekisouMissionType == GekisouMissionType.Combo && IsCountVisibleState(gekisouRangeState.SimulateState), self: gameObject);
					UpdateComboBonus(gekisouFrameResult.CurrentComboBonus);
					UpdateComboCount(gekisouRangeState.Combo);
					TryShowAddedCombo(gekisouFrameResult);
					if (num + 1L == (uint)currentFrameStateUpdateRangeIndexList.Length)
					{
						break;
					}
					num++;
				}
			}
			ReadOnlySpan<int> currentFrameParameterUpdateRangeIndexList = gekisouFrameResult.CurrentFrameParameterUpdateRangeIndexList;
			if (currentFrameParameterUpdateRangeIndexList.Length < 1)
			{
				return;
			}
			long num2 = 0L;
			IReadOnlyGekisouRangeState gekisouRangeState2;
			while (true)
			{
				gekisouRangeState2 = gekisouFrameResult.GetGekisouRangeState(currentFrameParameterUpdateRangeIndexList[(int)num2]);
				if (IsCountVisibleState(gekisouRangeState2.SimulateState))
				{
					break;
				}
				if (num2 + 1L == (uint)currentFrameParameterUpdateRangeIndexList.Length)
				{
					return;
				}
				num2++;
			}
			UpdateComboBonus(gekisouFrameResult.CurrentComboBonus);
			UpdateComboCount(gekisouRangeState2.Combo);
			TryShowAddedCombo(gekisouFrameResult);
		}

		private bool IsCountVisibleState(GekisouRangeSimulateState simulateState)
		{
			if ((uint)(simulateState + -3) < 2u)
			{
				return true;
			}
			if (_isKeptAfterRangeEnd)
			{
				return (uint)(simulateState + -5) < 2u;
			}
			return false;
		}

		private void TryShowAddedCombo(IReadOnlyGekisouFrameResult gekisouFrameResult)
		{
			int addedComboBySkill = gekisouFrameResult.ComboEvent.AddedComboBySkill;
			if (addedComboBySkill >= 1 && gameObject.activeSelf)
			{
				ShowAddedCombo(addedComboBySkill, gekisouFrameResult.SimulateTimeMs);
			}
		}
	}
}

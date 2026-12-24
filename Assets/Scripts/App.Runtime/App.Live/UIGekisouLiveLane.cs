using UnityEngine;

namespace App.Live
{
	public class UIGekisouLiveLane : GekisouLiveLaneBase
	{
		[SerializeField]
		private UIGekisouCountDownView _gekisouCountDownView;

		[SerializeField]
		private UIGekisouMissionJustCountView _gekisouMissionJustCountView;

		[SerializeField]
		private UIGekisouMissionComboView _gekisouMissionComboView;

		[SerializeField]
		private UIGekisouResultView _gekisouResultView;

		protected override IGekisouCountDownView CountDownView => _gekisouCountDownView;

		protected override IGekisouMissionJustCountView MissionJustCountView => _gekisouMissionJustCountView;

		protected override IGekisouMissionComboView MissionComboView => _gekisouMissionComboView;

		protected override IGekisouResultView ResultView => _gekisouResultView;
	}
}

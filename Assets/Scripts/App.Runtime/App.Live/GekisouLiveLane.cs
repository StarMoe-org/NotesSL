using UnityEngine;

namespace App.Live
{
	public class GekisouLiveLane : GekisouLiveLaneBase
	{
		[SerializeField]
		private GekisouCountDownView _gekisouCountDownView;

		[SerializeField]
		private GekisouMissionJustCountView _gekisouMissionJustCountView;

		[SerializeField]
		private GekisouMissionComboView _gekisouMissionComboView;

		[SerializeField]
		private GekisouResultView _gekisouResultView;

		[SerializeField]
		private GekisouResultView _gekisouResultViewLight;

		private bool _usesLightResultView;

		protected override IGekisouCountDownView CountDownView => _gekisouCountDownView;

		protected override IGekisouMissionJustCountView MissionJustCountView => _gekisouMissionJustCountView;

		protected override IGekisouMissionComboView MissionComboView => _gekisouMissionComboView;

		protected override IGekisouResultView ResultView
		{
			get
			{
				if (_usesLightResultView)
				{
					return _gekisouResultViewLight;
				}
				return _gekisouResultView;
			}
		}

		protected override void ApplyEffectMode(GekisouEffectMode effectMode)
		{
			GekisouResultView gekisouResultView = _gekisouResultView;
			_usesLightResultView = effectMode != GekisouEffectMode.Standard;
			gekisouResultView.gameObject.SetActiveFast(!_usesLightResultView);
			_gekisouResultViewLight.gameObject.SetActiveFast(_usesLightResultView);
		}
	}
}

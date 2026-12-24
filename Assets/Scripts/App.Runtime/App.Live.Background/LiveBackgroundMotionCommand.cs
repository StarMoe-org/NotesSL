using App.Master;

namespace App.Live.Background
{
	public struct LiveBackgroundMotionCommand
	{
		public enum MotionLabel
		{
			Idle,
			Low,
			Mid,
			High,
			OneShot,
			OneShotFillIn,
			Fin
		}

		private LiveCharacterInstrumentType _InstrumentType;

		private MotionLabel _MotionLabelKey;

		public readonly LiveCharacterInstrumentType InstrumentType => _InstrumentType;

		public readonly MotionLabel MotionLabelKey => _MotionLabelKey;

		public LiveBackgroundMotionCommand(LiveCharacterInstrumentType instrumentType, MotionLabel motionLabel)
		{
			this._InstrumentType = instrumentType;
			this._MotionLabelKey = motionLabel;
		}
	}
}

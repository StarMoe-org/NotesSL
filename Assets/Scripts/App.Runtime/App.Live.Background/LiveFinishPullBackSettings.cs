using UnityEngine;

namespace App.Live.Background
{
	public struct LiveFinishPullBackSettings
	{
		private float _Distance;

		private float _Height;

		private float _FieldOfViewOffset;

		private float _Duration;

		private AnimationCurve _Curve;

		public float Distance => _Distance;

		public float Height => _Height;

		public float FieldOfViewOffset => _FieldOfViewOffset;

		public float Duration => _Duration;

		public AnimationCurve Curve => _Curve;

		public LiveFinishPullBackSettings(float distance, float height, float fieldOfViewOffset, float duration, AnimationCurve curve)
		{
			this._Distance = distance;
			this._Height = height;
			this._FieldOfViewOffset = fieldOfViewOffset;
			this._Duration = duration;
			this._Curve = curve;
		}
	}
}

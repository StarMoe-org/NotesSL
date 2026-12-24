namespace App.LiveBase
{
	public interface ILiveQualitySetting
	{
		LiveQuality Quality { get; }

		float LiveBackgroundResolutionScale { get; }

		int Live2DFPS { get; }

		bool Live2DPhysics { get; }

		int BackgroundCameraFPS { get; }

		int ComboCameraFPS { get; }

		float EffectRenderingScale { get; }

		float ComboCameraRenderingScale { get; }
	}
}

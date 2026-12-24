using SiriusAsset;

namespace App.Live
{
	public interface IGekisouMissionComboView
	{
		void SetSpriteAssets(GekisouNumberSpriteAsset numberSpriteAsset);

		void Initialize();

		void ManualUpdate(IReadOnlyLiveFrameResult frameResult);

		void SetScale(float scale);

		void SetKeptAfterRangeEnd(bool isKept);
	}
}

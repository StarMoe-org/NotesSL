using App.LiveBase;
using SiriusAsset;

namespace App.Live
{
	public interface IGekisouResultView
	{
		void SetSpriteAssets(GekisouNumberSpriteAsset numberSpriteAsset, GekisouRankNumberSpriteAsset rankNumberSpriteAsset);

		void Initialize();

		void SetParam(GekisouMissionType missionType, int rank, int scoreFactor);

		void SetLuckPoint(int point);

		void PlayRankAndBonusAnim();

		void PlayBonusAnim();

		void PlayLuckBonusAnim();

		void SetScale(float scale);
	}
}

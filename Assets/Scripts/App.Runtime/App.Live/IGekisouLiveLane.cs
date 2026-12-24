using System.Collections.Generic;
using App.LiveBase;
using SiriusAsset;

namespace App.Live
{
	public interface IGekisouLiveLane
	{
		void Initialize(IReadOnlyList<IReadOnlyGekisouRange> ranges, GekisouNumberSpriteAsset numberSpriteAsset, GekisouRankNumberSpriteAsset rankNumberSpriteAsset, GekisouEffectMode effectMode);

		void SetScale(float scale);

		void SetCountDownEnabled(bool isEnabled);

		void SetMissionCountKeptAfterRangeEnd(bool isKept);

		void StateInitialize();

		void ManualUpdate(float deltaTime, IReadOnlyLiveFrameResult frameResult);
	}
}

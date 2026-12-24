using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Score;
using FTLiveSimulator;

namespace App.Live
{
	public interface IReadOnlyLiveBootGameplayData
	{
		IReadOnlyLivePlaySettings LivePlaySettings { get; }

		IReadOnlyLiveSettings LiveSettings { get; }

		IReadOnlyLiveScoreSettings LiveScoreSettings { get; }

		IReadOnlyAssistLiveSettings AssistLiveSettings { get; }

		IReadOnlyMultiLiveSettings MultiLiveSettings { get; }
	}
}

using App.LiveLogic;
using App.LiveLogic.Gekisou;
using App.LiveLogic.Skill;

namespace App.Live
{
	public interface IReadOnlyLiveFrameResult
	{
		IReadOnlyLiveExecutorFrameResult ExecutorFrameResult { get; }

		IReadOnlySkillFrameResult SkillFrameResult { get; }

		IReadOnlyGekisouFrameResult? GekisouFrameResult { get; }

		IReadOnlyGekisouRankingFrameResult? GekisouRankingFrameResult { get; }

		IReadOnlyPresentationFrameResult PresentationFrameResult { get; }
	}
}

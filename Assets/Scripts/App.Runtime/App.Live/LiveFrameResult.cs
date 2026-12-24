using App.LiveLogic;
using App.LiveLogic.Gekisou;
using App.LiveLogic.Skill;

namespace App.Live
{
	public class LiveFrameResult : IReadOnlyLiveFrameResult
	{
		public IReadOnlyLiveExecutorFrameResult ExecutorFrameResult { get; private set; }

		public IReadOnlySkillFrameResult SkillFrameResult { get; private set; }

		public IReadOnlyGekisouFrameResult GekisouFrameResult { get; private set; }

		public IReadOnlyGekisouRankingFrameResult GekisouRankingFrameResult { get; private set; }

		public IReadOnlyPresentationFrameResult PresentationFrameResult { get; private set; }

		public void SetExecutorFrameResult(IReadOnlyLiveExecutorFrameResult executorFrameResult)
		{
			ExecutorFrameResult = executorFrameResult;
		}

		public void SetSkillFrameResult(IReadOnlySkillFrameResult skillFrameResult)
		{
			SkillFrameResult = skillFrameResult;
		}

		public void SetGekisouFrameResult(IReadOnlyGekisouFrameResult gekisouFrameResult)
		{
			GekisouFrameResult = gekisouFrameResult;
		}

		public void SetGekisouRankingFrameResult(IReadOnlyGekisouRankingFrameResult gekisouRankingFrameResult)
		{
			GekisouRankingFrameResult = gekisouRankingFrameResult;
		}

		public void SetPresentationFrameResult(IReadOnlyPresentationFrameResult presentationFrameResult)
		{
			PresentationFrameResult = presentationFrameResult;
		}

		public void Clear()
		{
		}
	}
}

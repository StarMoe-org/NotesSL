using System;

namespace FTLiveSimulator
{
	public class SkillEventUpdater : IUpdaterElement
	{
		private readonly IReadOnlyLiveSkillEvent _skillEvent;

		private readonly Action<int, int> _onExecuteSkill;

		private bool _executed;

		public int UpdatePriority { get; } = 1;

		public SkillEventUpdater(IReadOnlyLiveSkillEvent skillEvent, Action<int, int> onExecuteSkill)
		{
			_skillEvent = skillEvent;
			_onExecuteSkill = onExecuteSkill;
			_executed = false;
		}

		public void Update(IReadOnlyMusicScorePosition currentFrameMusicScorePosition, ILiveSimulateInput input)
		{
			IReadOnlyMusicScorePosition musicScorePosition = _skillEvent.MusicScorePosition;
			if (currentFrameMusicScorePosition.TimeMs >= musicScorePosition.TimeMs && !_executed)
			{
				_onExecuteSkill?.Invoke(_skillEvent.Index, musicScorePosition.TimeMs);
				_executed = true;
			}
		}
	}
}

namespace FTLiveSimulator
{
	public struct SkillExecuteEvent
	{
		private int _Index;

		private int _TimeMs;

		public int Index => _Index;

		public int TimeMs => _TimeMs;

		public SkillExecuteEvent(int index, int timeMs)
		{
			this._Index = index;
			this._TimeMs = timeMs;
		}
	}
}

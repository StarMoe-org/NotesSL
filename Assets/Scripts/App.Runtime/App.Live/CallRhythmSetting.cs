using System.Collections.Generic;
using FTLiveSimulator;

namespace App.Live
{
	public class CallRhythmSetting : IRhythmSetting
	{
		public IReadOnlyList<CallChangeEvent> CallChangeEvents { get; }

		public CallRhythmSetting(IReadOnlyList<CallChangeEvent> callChangeEvents)
		{
			CallChangeEvents = ((callChangeEvents != null) ? ((callChangeEvents.Count == 0) ? new List<CallChangeEvent>
			{
				new DefaultCallChangeEvent()
			} : callChangeEvents) : null);
		}
	}
}

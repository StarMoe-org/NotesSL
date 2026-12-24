using System.Collections.Generic;
using FTLiveSimulator;

namespace App.Live
{
	public interface IRhythmSetting
	{
		IReadOnlyList<CallChangeEvent> CallChangeEvents { get; }
	}
}

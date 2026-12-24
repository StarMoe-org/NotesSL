using System.Collections.Generic;
using FTLiveSimulator;
using UnityEngine;

namespace App.LiveLogic
{
	public interface IReadOnlyAssistLiveSettings
	{
		bool IsEnableAssistLive { get; }

		int AssistScorePercent { get; }
	}
}

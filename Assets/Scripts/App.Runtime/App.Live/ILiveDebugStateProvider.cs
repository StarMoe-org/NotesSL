using System;
using App.LiveBase;
using Fwk;

namespace App.Live
{
	public interface ILiveDebugStateProvider
	{
		Type BootDebugStateNodeType { get; }

		IStateNode CreateBootDebugStateNode(LiveStateProperty property, Action<LiveMode> onError);
	}
}

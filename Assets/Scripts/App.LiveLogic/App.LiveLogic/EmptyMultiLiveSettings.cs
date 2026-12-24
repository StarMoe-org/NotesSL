using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic.Gekisou;
using FTLiveSimulator;

namespace App.LiveLogic
{
	public class EmptyMultiLiveSettings : IReadOnlyMultiLiveSettings
	{
		public IReadOnlyGekisouLiveSettings GekisouLiveSettings { get; } = new EmptyGekisouLiveSettings();
	}
}

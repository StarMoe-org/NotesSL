using System;
using System.Collections.Generic;
using App.LiveBase;
using App.Master;

namespace App.Local
{
	public interface IReadOnlyLiveMusic
	{
		long MasterId { get; }

		MasterLiveMusic Master { get; }

		bool IsUnlocked { get; }

		bool IsNotDelivered { get; }
	}
}

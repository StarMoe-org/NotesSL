using System.Collections.Generic;
using App.CardParameter;
using App.Master;
using App.Sort;

namespace App.Local
{
	public interface IReadOnlyMemoryMusicGroup : IMemoryMusicGroupFilterTarget, IIdentifier, IOrderNum, ICardPower, IProgress
	{
		MasterMemoryMusicGroup Master { get; }

		MasterMemoryMusicBonus? CurrentBonus { get; }
	}
}

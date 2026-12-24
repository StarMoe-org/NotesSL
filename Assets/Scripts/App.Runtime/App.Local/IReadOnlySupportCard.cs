using System;
using System.Collections.Generic;
using App.CardParameter;
using App.LiveLogic;
using App.Master;
using App.Sort;

namespace App.Local
{
	public interface IReadOnlySupportCard : ISupportData, ISupportCardData, ILiveSupportUserData, IAcquired, IRelease, ICardRarity, ICardPower, ILevel, IRank, IIdentifier
	{
	}
}

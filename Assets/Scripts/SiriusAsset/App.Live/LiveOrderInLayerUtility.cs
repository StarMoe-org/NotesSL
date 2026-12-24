using System;

namespace App.Live
{
	public static class LiveOrderInLayerUtility
	{
		public static int GetOrderInLayer(LiveOrderInLayer orderInLayer)
		{
			if (orderInLayer > LiveOrderInLayer.LiveNoteEnd)
			{
				if ((uint)orderInLayer > 200u)
				{
					if ((uint)orderInLayer > 9100u)
					{
						switch (orderInLayer)
						{
						case LiveOrderInLayer.Max:
							return 32000;
						case LiveOrderInLayer.LiveDebugNoteTimingEnd:
							return 4699;
						}
					}
					else if (orderInLayer > LiveOrderInLayer.BattleLiveChanceSkillButton)
					{
						switch (orderInLayer)
						{
						case LiveOrderInLayer.LiveVideoBackground:
							return 2600;
						case LiveOrderInLayer.BattleLiveGekisouLaneBack:
							return 4050;
						case LiveOrderInLayer.LiveDebugNoteTimingStart:
							return 4600;
						}
					}
					else
					{
						if (orderInLayer == LiveOrderInLayer.BattleLiveDamage)
						{
							return 75000;
						}
						if (orderInLayer == LiveOrderInLayer.BattleLiveChanceSkillButton)
						{
							return 10000;
						}
					}
				}
				else if ((uint)orderInLayer > 100u)
				{
					if ((orderInLayer & (LiveOrderInLayer)0xFF) == LiveOrderInLayer.TestLiveSkillCharacter)
					{
						return 4002;
					}
					if ((orderInLayer & (LiveOrderInLayer)0xFF) == LiveOrderInLayer.UILiveStartCanvas)
					{
						return 10002;
					}
				}
				else
				{
					if (orderInLayer == LiveOrderInLayer.LiveEffect)
					{
						return 6000;
					}
					if (orderInLayer == LiveOrderInLayer.UIFront)
					{
						return 10000;
					}
				}
			}
			else if (orderInLayer > LiveOrderInLayer.BattleLiveMonitor)
			{
				if ((uint)orderInLayer > 30u)
				{
					if ((uint)(orderInLayer + -40) < 16u && ((33823u >> (int)(orderInLayer + -40)) & 1) != 0)
					{
						return (orderInLayer + -40 == 0) ? 4000 : ((orderInLayer + -40 == (LiveOrderInLayer)1) ? 4100 : ((orderInLayer + -40 == (LiveOrderInLayer)2) ? 4200 : ((orderInLayer + -40 == (LiveOrderInLayer)3) ? 4300 : ((orderInLayer + -40 == (LiveOrderInLayer)4) ? 4400 : ((orderInLayer + -40 == (LiveOrderInLayer)5) ? 4000 : ((orderInLayer + -40 == (LiveOrderInLayer)6) ? 4000 : ((orderInLayer + -40 == (LiveOrderInLayer)7) ? 4000 : ((orderInLayer + -40 == (LiveOrderInLayer)8) ? 4000 : ((orderInLayer + -40 == (LiveOrderInLayer)9) ? 4000 : ((orderInLayer + -40 == LiveOrderInLayer.Background) ? 5000 : ((orderInLayer + -40 == (LiveOrderInLayer)11) ? 4000 : ((orderInLayer + -40 == (LiveOrderInLayer)12) ? 4000 : ((orderInLayer + -40 == (LiveOrderInLayer)13) ? 4000 : ((orderInLayer + -40 != (LiveOrderInLayer)14) ? 5500 : 4000))))))))))))));
					}
				}
				else
				{
					switch (orderInLayer)
					{
					case LiveOrderInLayer.LiveSkill:
						return 3000;
					case LiveOrderInLayer.BattleLiveAttackEffect:
						return 5700;
					}
				}
			}
			else
			{
				switch (orderInLayer)
				{
				case LiveOrderInLayer.BattleLiveMonitor:
					return 2500;
				case LiveOrderInLayer.Background:
					return 1000;
				case LiveOrderInLayer.Min:
					return -32000;
				}
			}
			throw new ArgumentOutOfRangeException("orderInLayer", orderInLayer, null);
		}
	}
}

namespace App.CardParameter
{
	public interface ISupportCardData
	{
		int RankGroup { get; }

		int Rank { get; }

		CardPower PowerBonusPercent { get; }

		ParamCardType ParamCardType { get; }
	}
}

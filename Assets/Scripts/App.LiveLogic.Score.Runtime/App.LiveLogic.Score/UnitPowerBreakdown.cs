namespace App.LiveLogic.Score
{
	public struct UnitPowerBreakdown
	{
		public int UnitTotalPower;

		public int MemberParameterTotal;

		public int SnapParameterBonus;

		public UnitPowerBreakdown(int unitTotalPower, int memberParameterTotal, int snapParameterBonus)
		{
			this.UnitTotalPower = unitTotalPower;
			this.MemberParameterTotal = memberParameterTotal;
			this.SnapParameterBonus = snapParameterBonus;
		}
	}
}

namespace App.Live
{
	public static class ComboCutInTypeResolver
	{
		public static ComboCutInType Resolve(bool isShowComboEffect, bool isLightweightMode)
		{
			return isShowComboEffect ? ((!isLightweightMode) ? ComboCutInType.Live2D : ComboCutInType.Card) : ComboCutInType.None;
		}
	}
}

namespace App.LiveBase
{
	public static class LiveModeExtensions
	{
		public static bool IsMultiLive(this LiveMode mode)
		{
			return ((int)(mode & LiveMode.BattleLive) | (int)((uint)mode >> 2 << 2)) == 1;
		}

		public static bool IsVersusLive(this LiveMode mode)
		{
			return ((int)(mode & LiveMode.BattleLive) | (int)((uint)mode >> 2 << 2)) == 1;
		}

		public static bool IsGekisouLive(this LiveMode mode)
		{
			return ((int)(mode & LiveMode.BattleLive) | (int)((uint)mode >> 2 << 2)) == 1;
		}
	}
}

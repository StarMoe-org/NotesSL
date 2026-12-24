namespace App.LiveLogic.Gekisou
{
	public static class GekisouExtension
	{
		public static IReadOnlyGekisouRangeState GetCurrentGekisouRangeState(this IReadOnlyGekisouFrameResult gekisouFrameResult)
		{
			if (gekisouFrameResult != null)
			{
				int currentPlayingGekisouRangeIndex = gekisouFrameResult.CurrentPlayingGekisouRangeIndex;
				if (currentPlayingGekisouRangeIndex == -1)
				{
					return null;
				}
				return gekisouFrameResult.GetGekisouRangeState(currentPlayingGekisouRangeIndex);
			}
			return null;
		}
	}
}

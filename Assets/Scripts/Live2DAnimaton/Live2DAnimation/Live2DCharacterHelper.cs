namespace Live2DAnimation
{
	public static class Live2DCharacterHelper
	{
		internal static string Live2DCharacterAssetNameToAssetAddress(string assetName)
		{
			return "Character/Live2D/" + assetName;
		}

		public static string GetLive2DCharacterAssetAddress(string assetName)
		{
			if (string.IsNullOrWhiteSpace(assetName))
			{
				return null;
			}
			return Live2DCharacterAssetNameToAssetAddress(assetName);
		}
	}
}

namespace App.Live
{
	public sealed class NullLiveDebugConfig : ILiveDebugConfig
	{
		public static readonly NullLiveDebugConfig Instance = new NullLiveDebugConfig();

		public bool IsVisibleLiveEdit()
		{
			return false;
		}

		public bool ShouldUseWavFromGoogleDrive()
		{
			return false;
		}

		public bool IsNoteOffsetDebugEnabled()
		{
			return false;
		}
	}
}

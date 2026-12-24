namespace App.LiveBase
{
	public static class SoloLiveModeExtensions
	{
		public static bool AllowsChallengeAssist(this SoloLiveMode soloLiveMode)
		{
			return (byte)(sbyte)((byte)((((uint)soloLiveMode < 4u) ? 1 : 0) & 1) & (byte)((11u >> (int)(soloLiveMode & (SoloLiveMode)0xF)) & 0xFF)) != 0;
		}
	}
}

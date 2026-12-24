namespace Fwk.Sound
{
	public static class SoundCategoryExtensions
	{
		public static int GetVoicePriority(this SoundCategory category)
		{
			return category switch
			{
				SoundCategory.Bgm => 100, 
				SoundCategory.Voice => 50, 
				_ => 0, 
			};
		}
	}
}

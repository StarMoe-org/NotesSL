namespace App.Utility
{
	public static class LetterboxAspectCalculator
	{
		public static LetterboxAspect Calculate(int screenWidth, int screenHeight, float maxLongShortAspect)
		{
			bool isActive;
			bool isPortrait;
			float visibleLongRatio;
			float bandRatio;
			if (screenWidth >= 1 && screenHeight >= 1)
			{
				if (maxLongShortAspect <= 0f)
				{
					isActive = false;
					isPortrait = false;
					visibleLongRatio = 1f;
					bandRatio = 0f;
				}
				else
				{
					float num = (float)(((uint)screenHeight <= (uint)screenWidth) ? screenWidth : screenHeight) / (float)(((uint)screenHeight >= (uint)screenWidth) ? screenWidth : screenHeight);
					if (!(num <= maxLongShortAspect))
					{
						float num2 = maxLongShortAspect / num;
						bool flag = (uint)screenHeight >= (uint)screenWidth;
						bandRatio = (1f - num2) * 0.5f;
						visibleLongRatio = num2;
						isPortrait = flag;
						isActive = true;
					}
					else
					{
						isActive = false;
						isPortrait = false;
						visibleLongRatio = 1f;
						bandRatio = 0f;
					}
				}
			}
			else
			{
				isActive = false;
				isPortrait = false;
				visibleLongRatio = 1f;
				bandRatio = 0f;
			}
			return new LetterboxAspect
			{
				IsActive = isActive,
				IsPortrait = isPortrait,
				VisibleLongRatio = visibleLongRatio,
				BandRatio = bandRatio
			};
		}
	}
}

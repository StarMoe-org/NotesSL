namespace App.Live
{
	public static class JudgeDisplayPositionPatternConverter
	{
		public static JudgeDisplayPositionPattern FromInt(int value)
		{
			if (value != 0)
			{
				return (JudgeDisplayPositionPattern)(((value == 1) ? 1 : 0) & 1);
			}
			return JudgeDisplayPositionPattern.Pattern1;
		}
	}
}

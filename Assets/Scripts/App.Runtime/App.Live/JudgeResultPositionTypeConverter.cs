namespace App.Live
{
	public static class JudgeResultPositionTypeConverter
	{
		public static JudgeResultPositionType FromInt(int value)
		{
			return (JudgeResultPositionType)((value != 2) ? (((value == 1) ? 1 : 0) & 1) : value);
		}
	}
}

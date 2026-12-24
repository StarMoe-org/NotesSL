namespace App.LiveBase
{
	public static class PauseActionTypeConverter
	{
		public static PauseActionType FromInt(int value)
		{
			return (PauseActionType)((value != 2) ? (((value == 1) ? 1 : 0) & 1) : value);
		}
	}
}

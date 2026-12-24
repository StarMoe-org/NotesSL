namespace App.Live
{
	public static class GekisouEffectModeConverter
	{
		public static GekisouEffectMode FromInt(int value)
		{
			return ((uint)value >= 2u) ? GekisouEffectMode.Standard : ((GekisouEffectMode)value);
		}
	}
}

namespace App.LiveLogic
{
	public sealed class IntCache
	{
		public int PrevValue { get; set; }

		public int CurrentValue { get; set; }

		public bool IsChanged => PrevValue != CurrentValue;

		public IntCache(int initialValue = 0)
		{
			PrevValue = initialValue;
			CurrentValue = initialValue;
		}

		public void Update(int value)
		{
			PrevValue = CurrentValue;
			CurrentValue = value;
		}
	}
}

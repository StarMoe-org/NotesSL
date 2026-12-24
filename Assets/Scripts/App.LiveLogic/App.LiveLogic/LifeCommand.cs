namespace App.LiveLogic
{
	public struct LifeCommand
	{
		public int TimeMs;

		public LifeCommandType Type;

		public int Value;

		public bool Safety;

		public bool AllowOverHeal;
	}
}

namespace App.LiveLogic
{
	public interface ILiveSupportUserData
	{
		long MasterSupportCardId { get; }

		int SupportSkill01Level { get; }

		int SupportSkill02Level { get; }

		int GekisouSupportSkill01Level { get; }

		int GekisouSupportSkill02Level { get; }
	}
}

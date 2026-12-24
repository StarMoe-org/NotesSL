namespace App.LiveLogic
{
	public interface ILiveMemberUserData
	{
		long MasterMemberCardId { get; }

		int LeaderSkillLevel { get; }

		int LiveSkillLevel { get; }

		int GekisouSkillLevel { get; }
	}
}

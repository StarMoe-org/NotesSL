using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public interface IGekisouSupportSkillData : ISkillData
	{
		GekisouMissionType GekisouMissionType { get; }
	}
}

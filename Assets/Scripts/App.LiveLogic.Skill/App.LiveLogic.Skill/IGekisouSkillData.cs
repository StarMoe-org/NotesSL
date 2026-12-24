using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public interface IGekisouSkillData : ISkillData
	{
		GekisouMissionType GekisouMissionType { get; }
	}
}

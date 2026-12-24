namespace App.LiveLogic.Skill
{
	public class SkillUpdaterInput : IReadOnlySkillUpdaterInput
	{
		public IReadOnlySkillInput SkillInput { get; set; }

		public int Phase { get; set; }
	}
}

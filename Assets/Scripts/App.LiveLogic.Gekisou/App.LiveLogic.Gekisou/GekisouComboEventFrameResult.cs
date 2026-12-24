namespace App.LiveLogic.Gekisou
{
	public class GekisouComboEventFrameResult
	{
		private int _addedComboBySkill;

		public int AddedComboBySkill => _addedComboBySkill;

		public void AddComboBySkill(int addCount)
		{
			_addedComboBySkill += addCount;
		}

		public void Clear()
		{
			_addedComboBySkill = 0;
		}
	}
}

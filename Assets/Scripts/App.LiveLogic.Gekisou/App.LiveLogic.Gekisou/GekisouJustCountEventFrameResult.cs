namespace App.LiveLogic.Gekisou
{
	public class GekisouJustCountEventFrameResult
	{
		private int _addedJustCountBySkill;

		public int AddedJustCountBySkill => _addedJustCountBySkill;

		public void AddJustCountBySkill(int addCount)
		{
			_addedJustCountBySkill += addCount;
		}

		public void Clear()
		{
			_addedJustCountBySkill = 0;
		}
	}
}

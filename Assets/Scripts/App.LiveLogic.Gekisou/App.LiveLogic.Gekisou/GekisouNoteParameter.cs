namespace App.LiveLogic.Gekisou
{
	public class GekisouNoteParameter : IGekisouNoteParameter
	{
		public bool IsGekisou { get; private set; }

		public void SetGekisou(bool isGekisou)
		{
			IsGekisou = isGekisou;
		}
	}
}

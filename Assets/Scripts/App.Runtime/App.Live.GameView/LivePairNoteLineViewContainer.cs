namespace App.Live.GameView
{
	public class LivePairNoteLineViewContainer : LiveViewElementContainerBase<LivePairNoteLineView>
	{
		protected override void NotEnoughStacksLog(int currentStackCount, int addStackCount)
		{
			Debug.LogError($"ノーツペアラインのキャパシティが不足しそうなので初期キャパシティを増やしてください {currentStackCount}->{addStackCount + currentStackCount}");
		}
	}
}

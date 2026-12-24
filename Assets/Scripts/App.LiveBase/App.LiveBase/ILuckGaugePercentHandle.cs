namespace App.LiveBase
{
	public interface ILuckGaugePercentHandle
	{
		void AddLuckGaugePercent(int musicTimeMillSeconds, int gaugePoint);

		int GetCurrentGaugeMax();
	}
}

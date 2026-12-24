namespace FTLiveSimulator
{
	public class LiveUseSimulateInputUnitPair
	{
		public LiveSimulateInputUnit InputUnit { get; private set; }

		public LiveSimulateFlickInputUnit FlickInputUnit { get; private set; }

		public void Set(LiveSimulateInputUnit inputUnit, LiveSimulateFlickInputUnit flickInputUnit)
		{
			InputUnit = inputUnit;
			FlickInputUnit = flickInputUnit;
		}

		public void Clear()
		{
			InputUnit = null;
			FlickInputUnit = null;
		}
	}
}

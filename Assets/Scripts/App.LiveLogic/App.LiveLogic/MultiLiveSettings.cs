using App.LiveLogic.Gekisou;

namespace App.LiveLogic
{
	public class MultiLiveSettings : IReadOnlyMultiLiveSettings
	{
		public IReadOnlyGekisouLiveSettings GekisouLiveSettings { get; }

		public MultiLiveSettings(IReadOnlyGekisouLiveSettings gekisouLiveSettings)
		{
			GekisouLiveSettings = gekisouLiveSettings;
		}
	}
}

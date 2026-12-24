using App.LiveLogic.Gekisou;

namespace App.LiveLogic
{
	public interface IReadOnlyMultiLiveSettings
	{
		IReadOnlyGekisouLiveSettings GekisouLiveSettings { get; }
	}
}

using Fwk.Config;

namespace Fwk.Local
{
	public interface ILocalFrameRateMode
	{
		void SetFrameRateMode(FrameRateMode mode);

		FrameRateMode GetFrameRateMode();
	}
}

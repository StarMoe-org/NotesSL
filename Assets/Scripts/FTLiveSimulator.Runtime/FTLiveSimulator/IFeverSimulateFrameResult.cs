using System;

namespace FTLiveSimulator
{
	public interface IFeverSimulateFrameResult
	{
		int CurrentTimeMs { get; }

		ReadOnlySpan<int> CurrentFrameUpdateFeverIndexList { get; }

		IFeverSimulateResult GetFeverSimulateResult(int feverIndex);
	}
}

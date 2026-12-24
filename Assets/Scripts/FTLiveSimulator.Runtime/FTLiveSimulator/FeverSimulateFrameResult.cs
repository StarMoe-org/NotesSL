using System;
using System.Runtime.CompilerServices;

namespace FTLiveSimulator
{
	public class FeverSimulateFrameResult : IFeverSimulateFrameResult
	{
		private readonly IReadOnlySimulatorStatus _status;

		private readonly SpanList _currentFrameUpdateFeverIndexList;

		public int CurrentTimeMs { get; set; }

		public ReadOnlySpan<int> CurrentFrameUpdateFeverIndexList => _currentFrameUpdateFeverIndexList.AsSpan();

		public void AddCurrentFrameUpdateFever(int feverIndex)
		{
			_currentFrameUpdateFeverIndexList.Add(feverIndex);
		}

		public IFeverSimulateResult GetFeverSimulateResult(int feverIndex)
		{
			return _status.FeverSimulateResultList[feverIndex];
		}

		public FeverSimulateFrameResult(IReadOnlySimulatorStatus status)
		{
			_status = status;
			_currentFrameUpdateFeverIndexList = new SpanList(4);
		}

		public void Clear()
		{
			_currentFrameUpdateFeverIndexList.Clear();
		}
	}
}

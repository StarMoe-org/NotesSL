using System;

namespace FTLiveSimulator
{
	public class FeverEventUpdater
	{
		private readonly IFever _fever;

		private readonly Action<IFever> _onExecuteFeverEvent;

		private readonly FeverSimulateResult _feverSimulateResult;

		public FeverEventUpdater(IFever fever, FeverSimulateResult feverSimulateResult, Action<IFever> onExecuteFeverEvent)
		{
			_fever = fever;
			_onExecuteFeverEvent = onExecuteFeverEvent;
			_feverSimulateResult = feverSimulateResult;
		}

		public void Update(int timeMs)
		{
			FeverSimulateResult feverSimulateResult;
			FeverState feverState;
			switch (_feverSimulateResult.FeverState)
			{
			case FeverState.End:
				return;
			case FeverState.Wait:
				if (_fever.StartPosition.TimeMs > timeMs)
				{
					return;
				}
				feverSimulateResult = _feverSimulateResult;
				feverState = FeverState.Fever;
				break;
			default:
				throw new ArgumentOutOfRangeException();
			case FeverState.Fever:
				if (_fever.EndPosition.TimeMs > timeMs)
				{
					return;
				}
				feverSimulateResult = _feverSimulateResult;
				feverState = FeverState.End;
				break;
			}
			Action<IFever> onExecuteFeverEvent = _onExecuteFeverEvent;
			feverSimulateResult.FeverState = feverState;
			onExecuteFeverEvent?.Invoke(_fever);
		}
	}
}

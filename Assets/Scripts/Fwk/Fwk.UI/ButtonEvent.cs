using System;

namespace Fwk.UI
{
	public class ButtonEvent
	{
		private Action<TapEventData> _onTapping;

		private Action<TapEventData> _onLongTapping;

		private Action<TapEventData> _onTapped;

		private Action<TapEventData> _onLongTapped;

		private Action<bool> _onEventDataOwned;

		private readonly TapEventData _tapEventData = new TapEventData();

		public int Index
		{
			get
			{
				return _tapEventData.Index;
			}
			set
			{
				_tapEventData.Index = value;
			}
		}

		public void Kill()
		{
			UnregisterButtonFunctions();
		}

		public void SoftReset()
		{
			UnregisterButtonFunctions();
		}

		public void RegisterTappedFunction(Action<TapEventData> onTapped)
		{
			_onTapped = onTapped;
		}

		public void RegisterLongTappedFunction(Action<TapEventData> onLongTapped)
		{
			_onLongTapped = onLongTapped;
		}

		public void UnregisterTappedFunction()
		{
			_onTapped = null;
		}

		public void UnregisterLongTappedFunction()
		{
			_onLongTapped = null;
		}

		public void UnregisterButtonFunctions()
		{
			_onTapping = null;
			_onTapped = null;
			_onLongTapping = null;
			_onLongTapped = null;
			_onEventDataOwned = null;
		}

		public void LongTapping()
		{
			_onLongTapping?.Invoke(_tapEventData);
		}

		public void LongTapped()
		{
			_onLongTapped?.Invoke(_tapEventData);
		}

		public void Tapping()
		{
			_onTapping?.Invoke(_tapEventData);
		}

		public void Tapped()
		{
			_onTapped?.Invoke(_tapEventData);
		}

		public void OwnedEventData(bool owned)
		{
			_onEventDataOwned?.Invoke(owned);
		}
	}
}

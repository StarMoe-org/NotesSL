using UnityEngine.EventSystems;

namespace Fwk.UI
{
	public interface IButtonTapHandler : IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler, IPointerMoveHandler
	{
		void LongTapping();

		void LongTapped();

		void Tapping();

		void Tapped();

		void OwnedEventData(bool owned);

		void OnRepeatTapCanceled();
	}
}

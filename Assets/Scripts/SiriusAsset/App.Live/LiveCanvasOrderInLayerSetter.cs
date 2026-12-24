using UnityEngine;

namespace App.Live
{
	[RequireComponent(typeof(Canvas))]
	public class LiveCanvasOrderInLayerSetter : MonoBehaviour
	{
		[SerializeField]
		private Canvas _canvas;

		[SerializeField]
		private LiveOrderInLayer _orderInLayer;

		[SerializeField]
		private int _offset;

		private void Awake()
		{
			UpdateOrderInLayer();
		}

		public void UpdateOrderInLayer()
		{
			Canvas canvas = _canvas;
			int orderInLayer = LiveOrderInLayerUtility.GetOrderInLayer(_orderInLayer);
			canvas.sortingOrder = _offset + orderInLayer;
		}
	}
}

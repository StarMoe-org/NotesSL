using UnityEngine;

namespace App.Live
{
	[RequireComponent(typeof(Renderer))]
	public class LiveRendererOrderInLayerSetter : MonoBehaviour
	{
		[SerializeField]
		private Renderer _renderer;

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
			Renderer renderer = _renderer;
			int orderInLayer = LiveOrderInLayerUtility.GetOrderInLayer(_orderInLayer);
			renderer.sortingOrder = _offset + orderInLayer;
		}
	}
}

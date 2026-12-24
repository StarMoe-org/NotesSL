using UnityEngine;

namespace App.Live
{
	[RequireComponent(typeof(ParticleSystemRenderer))]
	public class LiveParticleOrderInLayerSetter : MonoBehaviour
	{
		[SerializeField]
		private ParticleSystemRenderer _particleSystemRenderer;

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
			ParticleSystemRenderer particleSystemRenderer = _particleSystemRenderer;
			int orderInLayer = LiveOrderInLayerUtility.GetOrderInLayer(_orderInLayer);
			particleSystemRenderer.sortingOrder = _offset + orderInLayer;
		}
	}
}

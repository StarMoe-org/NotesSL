using UnityEngine;

namespace App.Live.Background
{
	public class BlinkLightParameterAnimationInterface : MonoBehaviour
	{
		[SerializeField]
		private float _alpha = 1f;

		[SerializeField]
		private BlinkLightView _view;

		public void ManualUpdate(float deltaTime)
		{
			_view.SetAllAlpha(_alpha);
		}
	}
}

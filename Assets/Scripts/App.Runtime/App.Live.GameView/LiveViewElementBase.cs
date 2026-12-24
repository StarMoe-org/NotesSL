using UnityEngine;

namespace App.Live.GameView
{
	public class LiveViewElementBase : MonoBehaviour
	{
		public void SetActive(bool isActive)
		{
			gameObject.SetActive(isActive);
		}
	}
}

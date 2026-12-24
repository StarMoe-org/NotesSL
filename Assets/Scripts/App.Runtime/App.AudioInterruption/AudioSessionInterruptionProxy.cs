using UnityEngine;

namespace App.AudioInterruption
{
	public class AudioSessionInterruptionProxy : MonoBehaviour
	{
		private void OnApplicationPause(bool pauseStatus)
		{
			if (!pauseStatus)
			{
				AudioSessionInterruptionDetector.NotifyApplicationResumed();
			}
		}
	}
}

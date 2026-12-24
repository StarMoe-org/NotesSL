using System;
using UnityEngine;

namespace App.Live.GameView
{
	public class LiveGameParticleCallback : MonoBehaviour
	{
		private ParticleSystem _particleSystem;

		private Action<ParticleSystem> _completeCallback;

		private void Awake()
		{
			_particleSystem = GetComponent<ParticleSystem>();
			if (_particleSystem == null)
			{
				Debug.LogError("ParticleSystem component is missing on the GameObject.");
			}
		}

		private void OnDestroy()
		{
			_completeCallback = null;
		}

		public void RegisterStopCallback(Action<ParticleSystem> completeCallback)
		{
			_completeCallback = completeCallback;
		}

		private void OnParticleSystemStopped()
		{
			_completeCallback?.Invoke(_particleSystem);
		}
	}
}

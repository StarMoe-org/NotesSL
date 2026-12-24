using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Fwk.Generic
{
	public class AppTimeManager : SingletonBehaviour<AppTimeManager>
	{
		[SerializeField]
		private float _gameSpeed = 1f;

		[SerializeField]
		private bool _isGamePlaying;

		[SerializeField]
		private bool _isGamePausing;

		[SerializeField]
		private bool _isGameUncontrollable;

		public static float GetTime()
		{
			return Time.time;
		}

		public static int GetFrameCount()
		{
			return Time.frameCount;
		}

		public static float GetSystemDeltaTime()
		{
			return Time.deltaTime;
		}

		public static float GetGameDeltaTime()
		{
			if (SingletonBehaviour<AppTimeManager>.ExistsInstance())
			{
				if (!SingletonBehaviour<AppTimeManager>.Instance._isGamePlaying)
				{
					return 0f;
				}
				if (SingletonBehaviour<AppTimeManager>.Instance._isGameUncontrollable)
				{
					return 0f;
				}
				if (SingletonBehaviour<AppTimeManager>.Instance._isGamePausing)
				{
					return 0f;
				}
				return Time.deltaTime * SingletonBehaviour<AppTimeManager>.Instance._gameSpeed;
			}
			return Time.deltaTime;
		}

		protected override UniTask OnKillAsync(CancellationToken cancellationToken)
		{
			Time.timeScale = 1f;
			_isGamePlaying = false;
			_isGamePausing = false;
			_gameSpeed = 1f;
			_isGameUncontrollable = false;
			return UniTask.CompletedTask;
		}

		public void PlayGame()
		{
			_isGameUncontrollable = false;
			_isGamePlaying = true;
			_isGamePausing = false;
		}
	}
}

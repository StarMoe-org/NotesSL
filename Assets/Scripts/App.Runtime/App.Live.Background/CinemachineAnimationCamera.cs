using Unity.Cinemachine;
using UnityEngine;

namespace App.Live.Background
{
	public class CinemachineAnimationCamera : MonoBehaviour
	{
		[SerializeField]
		private CinemachineCamera _camera;

		[SerializeField]
		private AnimationPlayer _animationPlayer;

		public CinemachineCamera Camera => _camera;

		public AnimationPlayer AnimationPlayer => _animationPlayer;

		public void SetActive(bool isActive)
		{
			AnimationPlayer animationPlayer = _animationPlayer;
			if (isActive)
			{
				animationPlayer.Play();
			}
			else
			{
				animationPlayer.ClearPlayableGraph();
			}
		}

		public void ManualUpdate(float deltaTime)
		{
			_animationPlayer.ManualUpdate(deltaTime);
		}
	}
}

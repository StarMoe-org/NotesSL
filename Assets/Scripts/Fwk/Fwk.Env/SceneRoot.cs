using System.Collections.Generic;
using Fwk.Cam;
using Fwk.Config;
using Fwk.Generic;
using UnityEngine;

namespace Fwk.Env
{
	public abstract class SceneRoot : MonoBehaviour
	{
		[SerializeField]
		private Camera _sceneCamera;

		[SerializeField]
		private Camera _sceneSubCamera;

		[SerializeField]
		private List<GameObject> _additionalEffects = new List<GameObject>();

		[SerializeField]
		private List<GameObject> _additionalDecorations = new List<GameObject>();

		[SerializeField]
		private List<Light> _lights = new List<Light>();

		private void Awake()
		{
			if (_sceneCamera != null)
			{
				_sceneCamera.gameObject.SetActiveFast(active: false);
			}
			if (_sceneSubCamera != null)
			{
				_sceneSubCamera.gameObject.SetActiveFast(active: false);
			}
		}

		public void Boot()
		{
			OnCameraSetup();
		}

		public virtual void Setup()
		{
		}

		public void Shutdown()
		{
			OnShutdown();
		}

		public void ChangeEffectsVisible(EffectMode mode)
		{
			switch (mode)
			{
			case EffectMode.On:
			{
				foreach (GameObject additionalEffect in _additionalEffects)
				{
					additionalEffect.gameObject.SetActiveFast(active: true);
				}
				break;
			}
			case EffectMode.Off:
			{
				foreach (GameObject additionalEffect2 in _additionalEffects)
				{
					additionalEffect2.gameObject.SetActiveFast(active: false);
				}
				break;
			}
			}
		}

		public void ChangeDecorationsVisible(DecorationMode mode)
		{
			foreach (GameObject additionalDecoration in _additionalDecorations)
			{
				additionalDecoration.gameObject.SetActiveFast(mode == DecorationMode.On);
			}
		}

		protected virtual void OnCameraSetup()
		{
			if (_sceneCamera != null)
			{
				SingletonBehaviour<CameraManager>.Instance.MainCamera.SetCameraInfo(in _sceneCamera);
				_sceneCamera.gameObject.SetActiveFast(active: false);
			}
			if (_sceneSubCamera != null)
			{
				SingletonBehaviour<CameraManager>.Instance.SubCamera.SetCameraInfo(in _sceneCamera);
				_sceneCamera.gameObject.SetActiveFast(active: false);
			}
		}

		protected virtual void OnShutdown()
		{
		}
	}
}

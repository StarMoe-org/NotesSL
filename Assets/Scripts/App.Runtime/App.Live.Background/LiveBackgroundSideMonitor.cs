using System;
using UnityEngine;

namespace App.Live.Background
{
	public sealed class LiveBackgroundSideMonitor : MonoBehaviour
	{
		[SerializeField]
		private float _aspectRatio = 1.7777778f;

		[SerializeField]
		private MeshRenderer[] _meshRenderers;

		[SerializeField]
		private SpriteRenderer _logoRenderer;

		[SerializeField]
		private float _fadeDuration = 0.5f;

		private int _index;

		private float _elapsedTime;

		private Material _cachedLive2DMaterial;

		public MeshRenderer Live2DRenderer
		{
			get
			{
				MeshRenderer[] meshRenderers = _meshRenderers;
				if ((uint)meshRenderers.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				return meshRenderers[1];
			}
		}

		public float AspectRatio => _aspectRatio;

		private bool IsLive2DRendererActive => _index == 1;

		public void ShowLive2D()
		{
			SetIndex(1);
		}

		public void ManualUpdate(float deltaTime)
		{
			Material cachedLive2DMaterial = _cachedLive2DMaterial;
			_elapsedTime += deltaTime;
			if (cachedLive2DMaterial == null)
			{
				_cachedLive2DMaterial = Live2DRenderer.material;
			}
			Color color = _cachedLive2DMaterial.color;
			bool isLive2DRendererActive = IsLive2DRendererActive;
			float num = Math.Min(1f, _elapsedTime / _fadeDuration);
			_cachedLive2DMaterial.color = new Color
			{
				r = color.r,
				g = color.g,
				b = color.b,
				a = color.a + (((!isLive2DRendererActive) ? 0f : 1f) - color.a) * ((num < 0f) ? 0f : ((!(num > 1f)) ? num : 1f))
			};
		}

		private void OnDestroy()
		{
			if (_cachedLive2DMaterial != null)
			{
				UnityEngine.Object.Destroy(_cachedLive2DMaterial);
				_cachedLive2DMaterial = null;
			}
		}

		public void SetActive(bool isActive)
		{
			gameObject.SetActive(isActive);
		}

		public bool IsLive2DVisible(Plane[] frustumPlanes)
		{
			MeshRenderer live2DRenderer = Live2DRenderer;
			if (!(live2DRenderer == null))
			{
				if (!live2DRenderer.gameObject.activeInHierarchy)
				{
					return false;
				}
				Bounds bounds = live2DRenderer.bounds;
				return GeometryUtility.TestPlanesAABB(frustumPlanes, bounds);
			}
			return false;
		}

		public void SetSideScreenMaterial(Material material)
		{
			Live2DRenderer.material = material;
		}

		public void SetLogoSprite(Sprite sprite)
		{
			_logoRenderer.sprite = sprite;
			_logoRenderer.gameObject.SetActive(value: true);
			MeshRenderer[] meshRenderers = _meshRenderers;
			int num = 0;
			long num2 = 0L;
			while (num < meshRenderers.Length)
			{
				meshRenderers[(nint)num2].gameObject.SetActive(value: false);
				meshRenderers = _meshRenderers;
				num++;
				num2++;
			}
		}

		public void HideLogoSprite()
		{
			_logoRenderer.gameObject.SetActive(value: false);
			MeshRenderer[] meshRenderers = _meshRenderers;
			int num = 0;
			long num2 = 0L;
			while (num < meshRenderers.Length)
			{
				meshRenderers[(nint)num2].gameObject.SetActive(value: true);
				meshRenderers = _meshRenderers;
				num++;
				num2++;
			}
		}

		private void SetIndex(int index)
		{
			_index = index;
			_elapsedTime = 0f;
		}
	}
}

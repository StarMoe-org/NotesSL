using System;
using System.Collections.Generic;
using Live2DAnimation;
using NaughtyAttributes;
using UnityEngine;

namespace App.Live.Background
{
	public sealed class LiveBackgroundMonitorCutIn : MonoBehaviour
	{
		[SerializeField]
		private Material _material;

		[SerializeField]
		private LiveMonitorCharacterMesh[] _meshes;

		private static readonly int MainTex = Shader.PropertyToID("_BaseMap");

		private static readonly int StencilRef = Shader.PropertyToID("_Ref");

		private static readonly int StencilComp = Shader.PropertyToID("_CompareFunction");

		private readonly Dictionary<Live2DCharacterController, MeshRenderer> _characters = new Dictionary<Live2DCharacterController, MeshRenderer>(5);

		private readonly List<Material> _materialCopy = new List<Material>(5);

		private readonly Rect[] _pendingRects = new Rect[5];

		private bool _hasPendingRects;

		private Camera _camera;

		private LiveBackgroundCharacterScreenChecker _screenChecker;

		private void OnDestroy()
		{
			Release();
		}

		public void Initialize(Camera stageCamera, LiveBackgroundCharacterScreenChecker screenChecker)
		{
			Release();
			int num = 4;
			long num2 = 4L;
			while (true)
			{
				Material material = new Material(_material);
				LiveMonitorCharacterMesh[] meshes = _meshes;
				if ((uint)(num + -4) >= (uint)meshes.Length)
				{
					throw new IndexOutOfRangeException();
				}
				meshes[(nint)(num2 + -4L)].MeshRenderer.material = material;
				LiveMonitorCharacterMesh[] meshes2 = _meshes;
				if ((uint)(num + -4) >= (uint)meshes2.Length)
				{
					throw new IndexOutOfRangeException();
				}
				material.SetInt(StencilRef, meshes2[(nint)(num2 + -4L)].Stencil);
				LiveMonitorCharacterMesh[] meshes3 = _meshes;
				if ((uint)(num + -4) >= (uint)meshes3.Length)
				{
					throw new IndexOutOfRangeException();
				}
				material.SetInt(StencilComp, (int)meshes3[(nint)(num2 + -4L)].CompareFunction);
				_materialCopy.Add(material);
				if (num == 8)
				{
					break;
				}
				num++;
				num2++;
			}
			_screenChecker = screenChecker;
			_camera = stageCamera;
			SetTexture();
		}

		public void SetActive(bool isActive)
		{
			float renderTextureAspectRatio = GetRenderTextureAspectRatio();
			LiveMonitorCharacterMesh[] meshes = _meshes;
			if (meshes.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				LiveMonitorCharacterMesh liveMonitorCharacterMesh = meshes[(nint)num];
				liveMonitorCharacterMesh.MeshRenderer.enabled = isActive;
				int num3 = meshes.Length;
				liveMonitorCharacterMesh.ScreenAspectRatio = renderTextureAspectRatio;
				if (num2 + 1 >= num3)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private float GetRenderTextureAspectRatio()
		{
			RenderTexture targetTexture = _camera.targetTexture;
			if (targetTexture != null)
			{
				if (targetTexture.height < 1)
				{
					return _camera.aspect;
				}
				return (float)targetTexture.width / (float)targetTexture.height;
			}
			return _camera.aspect;
		}

		public void Release()
		{
			_characters.Clear();
			List<Material> materialCopy = _materialCopy;
			int num = materialCopy.Count;
			if (num + -1 >= 0)
			{
				while (true)
				{
					UnityEngine.Object.Destroy(_materialCopy[num + -1]);
					if (num + -1 <= 0)
					{
						break;
					}
					num += -1;
				}
				materialCopy = _materialCopy;
			}
			materialCopy.Clear();
		}

		[Button(null, EButtonEnableMode.Always)]
		public void SetTexture()
		{
			List<Material> materialCopy = _materialCopy;
			int num = 0;
			long num2 = 0L;
			while (num < materialCopy.Count)
			{
				_meshes[(nint)num2].MeshRenderer.material = _materialCopy[num];
				_materialCopy[num].SetTexture(MainTex, _camera.targetTexture);
				materialCopy = _materialCopy;
				num2 = (uint)(num + 1);
				num++;
			}
		}

		public void ManualLateUpdate(bool isStageCameraRenderingThisFrame)
		{
			if (_hasPendingRects)
			{
				ApplyRects(_pendingRects);
				_hasPendingRects = false;
			}
			if (isStageCameraRenderingThisFrame)
			{
				_screenChecker.CalculateRects(_pendingRects);
				_hasPendingRects = true;
			}
		}

		public void DiscardPendingRects()
		{
			_hasPendingRects = false;
		}

		private void ApplyRects(Rect[] rects)
		{
			LiveMonitorCharacterMesh[] meshes = _meshes;
			long num = 0L;
			while (num < meshes.Length && num < rects.Length)
			{
				float x = ((Rect)rects[(nint)num]).x;
				float y = ((Rect)rects[(nint)num]).y;
				float width = ((Rect)rects[(nint)num]).width;
				float height = ((Rect)rects[(nint)num]).height;
				Vector2 zero = Vector2.zero;
				LiveMonitorCharacterMesh[] meshes2 = _meshes;
				LiveMonitorCharacterMesh liveMonitorCharacterMesh;
				Rect rect;
				if ((width - zero.x) * (width - zero.x) + (height - zero.y) * (height - zero.y) < 9.9999994E-11f)
				{
					liveMonitorCharacterMesh = meshes2[(nint)num];
					rect = new Rect(0f, 0f, 1f, 1f);
				}
				else
				{
					liveMonitorCharacterMesh = meshes2[(nint)num];
					rect = rects[(nint)num];
				}
				liveMonitorCharacterMesh.SetRect(rect);
				meshes = _meshes;
				num++;
			}
		}
	}
}

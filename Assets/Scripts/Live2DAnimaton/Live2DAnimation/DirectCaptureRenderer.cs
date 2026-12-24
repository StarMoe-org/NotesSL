using System;
using System.Collections.Generic;
using Live2D.Cubism.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

namespace Live2DAnimation
{
	public class DirectCaptureRenderer : IDisposable
	{
		internal struct SortEntry
		{
			public CubismRenderer Renderer;

			public MeshRenderer MeshRenderer;

			public Material Material;

			public int SortingOrder;
		}

		private const bool ClearDepth = true;

		private const bool ClearColorBuffer = true;

		private static readonly Comparison<SortEntry> SortBySortingOrder = (SortEntry a, SortEntry b) => ((int)a.SortingOrder).CompareTo(b.SortingOrder);

		private readonly Transform _cameraTransform;

		private readonly Transform _root;

		private RenderTexture _targetTexture;

		private MaterialPropertyBlock _sharedPropertyBlock;

		private CommandBuffer _drawBuffer;

		private SortEntry[] _sortBuffer;

		private Color _ClearColor = default;

		public Color ClearColor
		{
			get
			{
				return _ClearColor;
			}
			set
			{
				_ClearColor = value;
			}
		}

		public float OrthographicHalfHeight { get; set; } = 3.5f;

		public Vector2 OrthographicCenterOffset { get; set; } = Vector2.zero;

		public DirectCaptureRenderer(Transform cameraTransform, CubismRenderController renderController)
		{
			_cameraTransform = cameraTransform;
			_root = renderController.transform;
			if (!renderController.SortingMode.SortByOrder())
			{
				Debug.LogError(string.Format("[{0}] SortingMode {1} には対応していません。", "DirectCaptureRenderer", renderController.SortingMode) + "描画順を AppliedSortingOrder で決めるため SortByOrder 系を設定してください", renderController);
			}
			_sortBuffer = CollectSortEntries(renderController);
		}

		public void Initialize(RenderTexture renderTexture)
		{
			_drawBuffer?.Release();
			_targetTexture = renderTexture;
			_sharedPropertyBlock = new MaterialPropertyBlock();
			CommandBuffer commandBuffer = new CommandBuffer();
			commandBuffer.name = "Cubism.OnDemand.DrawToRT";
			_drawBuffer = commandBuffer;
		}

		public void Dispose()
		{
			CommandBuffer drawBuffer = _drawBuffer;
			if (drawBuffer != null)
			{
				drawBuffer.Release();
				_drawBuffer = null;
			}
			_targetTexture = null;
			_sortBuffer = null;
			_sharedPropertyBlock = null;
		}

		public void RenderOnce()
		{
			DrawModelToRenderTexture();
		}

		private static SortEntry[] CollectSortEntries(CubismRenderController renderController)
		{
			List<CubismRenderer> list = new List<CubismRenderer>(64);
			renderController.GetComponentsInChildren(includeInactive: true, list);
			List<SortEntry> list2 = new List<SortEntry>(list.Count);
			if (list.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					CubismRenderer cubismRenderer = list[num];
					MeshRenderer meshRenderer = cubismRenderer.MeshRenderer;
					if (!(meshRenderer == null) && !(cubismRenderer.Mesh == null))
					{
						Material sharedMaterial = meshRenderer.sharedMaterial;
						if (!(sharedMaterial == null))
						{
							list2.Add(new SortEntry
							{
								Renderer = cubismRenderer,
								MeshRenderer = meshRenderer,
								Material = sharedMaterial
							});
						}
					}
					if (num + 1 >= list.Count)
					{
						break;
					}
					num++;
				}
				return list2.ToArray();
			}
			return list2.ToArray();
		}

		private void SortIfDrawOrderChanged()
		{
			SortEntry[] sortBuffer = _sortBuffer;
			if (sortBuffer == null)
			{
				return;
			}
			int num = sortBuffer.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = int.MinValue;
			bool flag = true;
			int appliedSortingOrder;
			while (true)
			{
				appliedSortingOrder = sortBuffer[(nint)num2].Renderer.AppliedSortingOrder;
				sortBuffer[(nint)num2].SortingOrder = appliedSortingOrder;
				if (num == 1)
				{
					break;
				}
				long num4 = num2 + 1L;
				int num5 = num + -1;
				flag = appliedSortingOrder >= num3 && flag;
				num3 = appliedSortingOrder;
				num = num5;
				num2 = num4;
			}
			if (appliedSortingOrder < num3 || !flag)
			{
				Array.Sort(_sortBuffer, SortBySortingOrder);
			}
		}

		private void DrawModelToRenderTexture()
		{
			_drawBuffer.Clear();
			_drawBuffer.SetRenderTarget(_targetTexture);
			_drawBuffer.ClearRenderTarget(ClearDepth, ClearColorBuffer, ClearColor);
			_drawBuffer.SetViewProjectionMatrices(GetViewMatrix(), GetGpuProjectionMatrix());
			SortIfDrawOrderChanged();
			SortEntry[] entries = _sortBuffer;
			int count = ((entries != null) ? entries.Length : 0);
			Matrix4x4 localToWorldMatrix = _root.localToWorldMatrix;
			for (int i = 0; i < count; i++)
			{
				CubismRenderer renderer = entries[i].Renderer;
				if (renderer.isActiveAndEnabled && entries[i].MeshRenderer.enabled)
				{
					entries[i].MeshRenderer.GetPropertyBlock(_sharedPropertyBlock);
					_drawBuffer.DrawMesh(renderer.Mesh, localToWorldMatrix, entries[i].Material, 0, 0, _sharedPropertyBlock);
				}
			}
			Graphics.ExecuteCommandBuffer(_drawBuffer);
		}

		private Matrix4x4 GetViewMatrix()
		{
			Matrix4x4 worldToLocalMatrix = _cameraTransform.worldToLocalMatrix;
			return new Matrix4x4
			{
				m00 = 1f,
				m11 = 1f,
				m22 = -1f,
				m33 = 1f
			} * worldToLocalMatrix;
		}

		private Matrix4x4 GetGpuProjectionMatrix()
		{
			float num = ((_targetTexture.height < 1) ? 1f : ((float)_targetTexture.width / (float)_targetTexture.height));
			float num2 = OrthographicHalfHeight;
			float x = OrthographicCenterOffset.x;
			float y = OrthographicCenterOffset.y;
			return GL.GetGPUProjectionMatrix(Matrix4x4.Ortho(x - num * num2, x + num * num2, y - num2, num2 + y, 0.01f, 50f), renderIntoTexture: false);
		}
	}
}

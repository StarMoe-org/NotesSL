using System;
using System.Linq;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Rendering
{
	[ExecuteInEditMode]
	[RequireComponent(typeof(CubismPart))]
	public class CubismPartColorsEditor : MonoBehaviour
	{
		private CubismRenderController _renderController;

		private CubismRenderer[] _renderers;

		private CubismPart _part;

		[SerializeField]
		[HideInInspector]
		private CubismRenderer[] _childDrawableRenderers;

		[SerializeField]
		[HideInInspector]
		private CubismPartColorsEditor[] _childParts;

		[SerializeField]
		[HideInInspector]
		private bool _isOverriddenPartMultiplyColors;

		[SerializeField]
		[HideInInspector]
		private bool _isOverriddenPartScreenColors;

		[SerializeField]
		[HideInInspector]
		private Color _multiplyColor = new Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[SerializeField]
		[HideInInspector]
		private Color _screenColor = default;

		public void TryInitialize(CubismModel model)
		{
			CubismDrawable[] drawables = model.Drawables;
			_renderController = model.GetComponent<CubismRenderController>();
			_renderers = _renderController.Renderers;
			_part = (_part = GetComponent<CubismPart>());
			_childDrawableRenderers = Array.Empty<CubismRenderer>();
			CubismRenderer[] renderers = _renderers;
			int num = 0;
			long num2 = 0L;
			while (num < renderers.Length)
			{
				if (drawables[(nint)num2].ParentPartIndex == _part.UnmanagedIndex)
				{
					Array.Resize(array: ref _childDrawableRenderers, newSize: _childDrawableRenderers.Length + 1);
					CubismRenderer[] childDrawableRenderers = _childDrawableRenderers;
					if (childDrawableRenderers == null)
					{
						throw new NullReferenceException();
					}
					CubismRenderer[] renderers2 = _renderers;
					if ((uint)num >= (uint)renderers2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					int num3 = childDrawableRenderers.Length;
					if ((long)(uint)num3 == 0L)
					{
						throw new IndexOutOfRangeException();
					}
					childDrawableRenderers[num3 + -1] = renderers2[(nint)num2];
				}
				renderers = _renderers;
				num2 = (uint)(num + 1);
				num++;
			}
			_childParts = Array.Empty<CubismPartColorsEditor>();
			foreach (CubismPart item in model.Parts.Where((CubismPart e) => e.UnmanagedParentIndex == _part.UnmanagedIndex))
			{
				Array.Resize(array: ref _childParts, newSize: _childParts.Length + 1);
				CubismPartColorsEditor component = item.GetComponent<CubismPartColorsEditor>();
				CubismPartColorsEditor[] childParts = _childParts;
				if (childParts == null)
				{
					throw new NullReferenceException();
				}
				if (component is not null)
				{
					object obj = component;
					if (((!childParts.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new ArrayTypeMismatchException();
					}
				}
				int num4 = childParts.Length;
				if ((long)(uint)num4 == 0L)
				{
					throw new IndexOutOfRangeException();
				}
				childParts[num4 + -1] = component;
			}
		}

		private void OnEnable()
		{
			CubismRenderer[] childDrawableRenderers = _childDrawableRenderers;
			if (childDrawableRenderers != null)
			{
				if (childDrawableRenderers.Contains(null))
				{
					TryInitialize(gameObject.FindCubismModel(includeParents: true));
				}
			}
			else
			{
				TryInitialize(gameObject.FindCubismModel(includeParents: true));
			}
		}
	}
}

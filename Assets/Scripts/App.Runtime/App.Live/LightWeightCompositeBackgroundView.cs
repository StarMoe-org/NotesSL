using System;
using App.BlurGenerator;
using UnityEngine;
using UnityEngine.UI;

namespace App.Live
{
	public sealed class LightWeightCompositeBackgroundView : MonoBehaviour
	{
		[SerializeField]
		private RectTransform _root;

		[SerializeField]
		private Image _layerJacketLarge;

		[SerializeField]
		private Image _layerBaseWhite;

		[SerializeField]
		private Image _layerJacketSmall;

		[SerializeField]
		private Image _layerStageBg;

		public RenderTexture CreateCompositedRenderTexture(Texture jacketTexture, Texture stageBgTexture)
		{
			if (_root == null)
			{
				return null;
			}
			if (_layerJacketLarge == null)
			{
				return null;
			}
			if (_layerBaseWhite == null)
			{
				return null;
			}
			if (_layerJacketSmall == null)
			{
				return null;
			}
			if (_layerStageBg == null)
			{
				return null;
			}
			Shader shader = Shader.Find("Hidden/CompositeRectBlit");
			Shader shader2 = Shader.Find("Hidden/SimpleGaussianBlur");
			if (shader == null)
			{
				return null;
			}
			if (shader2 == null)
			{
				return null;
			}
			int num = Mathf.RoundToInt(_root.rect.width);
			int num2 = Mathf.RoundToInt(_root.rect.height);
			Texture2D whiteTexture = Texture2D.whiteTexture;
			bool flag = jacketTexture != null;
			bool flag2 = stageBgTexture != null;
			Texture2D overrideTexture = ((_layerBaseWhite.sprite != null) ? _layerBaseWhite.sprite.texture : whiteTexture);
			RuntimeCompositeBackgroundGenerator.Layer[] array = new RuntimeCompositeBackgroundGenerator.Layer[4];
			RuntimeCompositeBackgroundGenerator.Layer layer = BuildLayer(_layerJacketLarge, _root, (!flag) ? whiteTexture : jacketTexture);
			int num3 = array.Length;
			array[0] = layer;
			RuntimeCompositeBackgroundGenerator.Layer layer2 = BuildLayer(_layerBaseWhite, _root, overrideTexture);
			int num4 = array.Length;
			array[1] = layer2;
			RuntimeCompositeBackgroundGenerator.Layer layer3 = BuildLayer(_layerJacketSmall, _root, (!flag) ? whiteTexture : jacketTexture);
			int num5 = array.Length;
			array[2] = layer3;
			RuntimeCompositeBackgroundGenerator.Layer layer4 = BuildLayer(_layerStageBg, _root, (!flag2) ? whiteTexture : stageBgTexture);
			int num6 = array.Length;
			array[3] = layer4;
			return RuntimeCompositeBackgroundGenerator.CreateCompositeBlurredBackgroundRenderTexture((num <= 1) ? 1 : num, (num2 <= 1) ? 1 : num2, default, array, shader, shader2);
		}

		private static RuntimeCompositeBackgroundGenerator.Layer BuildLayer(Image image, RectTransform root, Texture overrideTexture)
		{
			Color color = image.color;
			Rect normalizedRect = ComputeNormalizedRect(image.rectTransform, root);
			return new RuntimeCompositeBackgroundGenerator.Layer
			{
				Texture = overrideTexture,
				Tint = color,
				NormalizedRect = normalizedRect
			};
		}

		private static Rect ComputeNormalizedRect(RectTransform child, RectTransform parent)
		{
			Vector3[] array = new Vector3[4];
			child.GetWorldCorners(array);
			Matrix4x4 worldToLocalMatrix = parent.worldToLocalMatrix;
			int num = array.Length;
			if (num == 0)
			{
				throw new IndexOutOfRangeException();
			}
			if (2u >= (uint)num)
			{
				throw new IndexOutOfRangeException();
			}
			float x = array[0].x;
			float y = array[0].y;
			float z = array[0].z;
			float x2 = array[2].x;
			float y2 = array[2].y;
			float z2 = array[2].z;
			Rect rect = parent.rect;
			if (!(rect.width <= 0f))
			{
				if (rect.height <= 0f)
				{
					return new Rect(0f, 0f, 1f, 1f);
				}
				return new Rect(((worldToLocalMatrix.m03 + (worldToLocalMatrix.m00 * x + worldToLocalMatrix.m01 * y + worldToLocalMatrix.m02 * z)) * (1f / (worldToLocalMatrix.m33 + (worldToLocalMatrix.m30 * x + worldToLocalMatrix.m31 * y + worldToLocalMatrix.m32 * z))) - rect.x) / rect.width, ((worldToLocalMatrix.m13 + (worldToLocalMatrix.m10 * x + worldToLocalMatrix.m11 * y + worldToLocalMatrix.m12 * z)) * (1f / (worldToLocalMatrix.m33 + (worldToLocalMatrix.m30 * x + worldToLocalMatrix.m31 * y + worldToLocalMatrix.m32 * z))) - rect.y) / rect.height, ((worldToLocalMatrix.m03 + (worldToLocalMatrix.m00 * x2 + worldToLocalMatrix.m01 * y2 + worldToLocalMatrix.m02 * z2)) * (1f / (worldToLocalMatrix.m33 + (worldToLocalMatrix.m30 * x2 + worldToLocalMatrix.m31 * y2 + worldToLocalMatrix.m32 * z2))) - rect.x) / rect.width - ((worldToLocalMatrix.m03 + (worldToLocalMatrix.m00 * x + worldToLocalMatrix.m01 * y + worldToLocalMatrix.m02 * z)) * (1f / (worldToLocalMatrix.m33 + (worldToLocalMatrix.m30 * x + worldToLocalMatrix.m31 * y + worldToLocalMatrix.m32 * z))) - rect.x) / rect.width, ((worldToLocalMatrix.m13 + (worldToLocalMatrix.m10 * x2 + worldToLocalMatrix.m11 * y2 + worldToLocalMatrix.m12 * z2)) * (1f / (worldToLocalMatrix.m33 + (worldToLocalMatrix.m30 * x2 + worldToLocalMatrix.m31 * y2 + worldToLocalMatrix.m32 * z2))) - rect.y) / rect.height - ((worldToLocalMatrix.m13 + (worldToLocalMatrix.m10 * x + worldToLocalMatrix.m11 * y + worldToLocalMatrix.m12 * z)) * (1f / (worldToLocalMatrix.m33 + (worldToLocalMatrix.m30 * x + worldToLocalMatrix.m31 * y + worldToLocalMatrix.m32 * z))) - rect.y) / rect.height);
			}
			return new Rect(0f, 0f, 1f, 1f);
		}
	}
}

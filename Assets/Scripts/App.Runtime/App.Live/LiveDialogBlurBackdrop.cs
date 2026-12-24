using System;
using App.BlurGenerator;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace App.Live
{
	public static class LiveDialogBlurBackdrop
	{
		public static async UniTask<Texture2D?> CaptureBlurredTextureAsync()
		{
			await UniTask.WaitForEndOfFrame();
			Texture2D texture2D = ScreenCapture.CaptureScreenshotAsTexture();
			Texture2D result = RuntimeBlurGenerator.CreateBlurredTexture(texture2D, Shader.Find("Hidden/SimpleGaussianBlur"), 2, 2f, 0.5f);
			UnityEngine.Object.Destroy(texture2D);
			return result;
		}

		public static GameObject CreateBackdrop(string name, int sortingOrder, Texture2D texture)
		{
			Type[] array = new Type[3]
			{
				typeof(RectTransform),
				null,
				null
			};
			Type typeFromHandle = typeof(Canvas);
			if (typeFromHandle is not null && !(typeFromHandle is Type))
			{
				throw new ArrayTypeMismatchException();
			}
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = typeFromHandle;
			array[2] = typeof(GraphicRaycaster);
			GameObject gameObject = new GameObject(name, array);
			Canvas component = gameObject.GetComponent<Canvas>();
			component.renderMode = RenderMode.ScreenSpaceOverlay;
			component.sortingOrder = sortingOrder;
			Type[] array2 = new Type[2]
			{
				typeof(RectTransform),
				null
			};
			Type typeFromHandle2 = typeof(RawImage);
			if (typeFromHandle2 is not null && !(typeFromHandle2 is Type))
			{
				throw new ArrayTypeMismatchException();
			}
			if ((uint)array2.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array2[1] = typeFromHandle2;
			GameObject gameObject2 = new GameObject("Image", array2);
			gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
			RawImage component2 = gameObject2.GetComponent<RawImage>();
			component2.texture = texture;
			component2.raycastTarget = true;
			Transform transform = gameObject2.transform;
			if (transform is not null && !(transform is RectTransform))
			{
				throw new InvalidCastException();
			}
			RectTransform rectTransform = transform as RectTransform;
			rectTransform.anchorMin = Vector2.zero;
			rectTransform.anchorMax = Vector2.one;
			rectTransform.offsetMin = Vector2.zero;
			rectTransform.offsetMax = Vector2.zero;
			return gameObject;
		}

		public static void Destroy(GameObject? backdrop, Texture2D? texture)
		{
			if (backdrop != null)
			{
				UnityEngine.Object.Destroy(backdrop);
			}
			if (texture != null)
			{
				UnityEngine.Object.Destroy(texture);
			}
		}
	}
}

using System;
using Fwk.Utility;
using UnityEngine;

namespace SiriusAsset.Live
{
	public class GekisouBgMaterialSetter : MonoBehaviour
	{
		private static readonly int _maskTexPropertyID = Shader.PropertyToID("_MaskTex");

		private static readonly int _cutoffPropertyID = Shader.PropertyToID("_Cutoff");

		private static readonly int _softWidthPropertyID = Shader.PropertyToID("_SoftWidth");

		[SerializeField]
		private float _visible;

		[SerializeField]
		private Sprite _backgroundVideoMaskSprite;

		private float _currentVisible;

		private float _softWidth;

		private Material _material;

		public void SetMaterial(Material material, float softWidth)
		{
			_material = material;
			float visible = _visible;
			Material material2 = _material;
			_currentVisible = visible;
			_softWidth = softWidth;
			material2.SetTexture(_maskTexPropertyID, _backgroundVideoMaskSprite.texture);
			_material.SetFloat(_softWidthPropertyID, softWidth);
			SetVisible(0f, force: true);
		}

		public void ManualUpdate()
		{
			if (!(_material == null))
			{
				SetVisible(_visible, force: false);
			}
		}

		public void SetVisible(float visible, bool force)
		{
			if (!force)
			{
				float currentVisible = _currentVisible;
				float visible2 = _visible;
				float num = ((!(Math.Abs(currentVisible) > Math.Abs(visible2))) ? Math.Abs(visible2) : Math.Abs(currentVisible)) * 1E-06f;
				float epsilon = Mathf.Epsilon;
				if (Math.Abs(visible2 - currentVisible) < ((!(num > epsilon * 8f)) ? (epsilon * 8f) : num))
				{
					return;
				}
			}
			float value = MathUtility.EarlyFloatLerp(_softWidth + 1f, 0f, _visible);
			_material.SetFloat(_cutoffPropertyID, value);
			_currentVisible = visible;
		}
	}
}

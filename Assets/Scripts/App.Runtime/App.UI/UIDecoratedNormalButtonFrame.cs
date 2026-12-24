using System;
using System.Collections.Generic;
using Fwk.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace App.UI
{
	public sealed class UIDecoratedNormalButtonFrame : MonoBehaviour
	{
		public enum FrameType
		{
			Normal,
			Positive
		}

		[Serializable]
		internal struct FrameParam
		{
			public Sprite FrameSprite;

			public Sprite DecorationLeftSprite;

			public Sprite DecorationRightSprite;
		}

		[SerializeField]
		private FrameType _frameType;

		[SerializeField]
		private SerializedDictionary<FrameType, FrameParam> _paramsByType;

		[SerializeField]
		private FrameParam _defaultParam;

		[SerializeField]
		private Image _frameImage;

		[SerializeField]
		private Image _decorationLeftImage;

		[SerializeField]
		private Image _decorationRightImage;

		public void ChangeFrameType(FrameType frameType)
		{
			if (!frameType.Equals(_frameType))
			{
				FrameParam defaultParam = _defaultParam;
				SerializedDictionary<FrameType, FrameParam> paramsByType = _paramsByType;
				_frameType = frameType;
				ApplyFrameParam(paramsByType.GetValueOrDefault(frameType, defaultParam));
			}
		}

		private void ApplyFrameParam(FrameParam param)
		{
			_frameImage.sprite = param.FrameSprite;
			_decorationLeftImage.sprite = param.DecorationLeftSprite;
			_decorationRightImage.sprite = param.DecorationRightSprite;
		}
	}
}

using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace SiriusAsset
{
	public class LiveStageAsset : MonoBehaviour
	{
		[SerializeField]
		private SpriteRenderer[] _applyAmbientColorRenderes;

		[SerializeField]
		private LiveStageItemBase[] _stageItems;

		[SerializeField]
		private VolumeProfile _volumeProfile;

		public VolumeProfile VolumeProfile => _volumeProfile;

		public void SetAmbientColor(Color color)
		{
			Span<LiveStageItemBase> span = _stageItems.AsSpan();
			if (span.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				span[(int)num].SetAmbientColor(color);
				Span<SpriteRenderer> span2 = _applyAmbientColorRenderes.AsSpan();
				if (span2.Length >= 1)
				{
					int num2 = span2.Length;
					int num3 = 0;
					while (true)
					{
						span2[num3].color = color;
						if (num2 == 1)
						{
							break;
						}
						num3++;
						num2 += -1;
					}
				}
				if (num + 1L == (uint)span.Length)
				{
					break;
				}
				num++;
			}
		}
	}
}

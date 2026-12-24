using UnityEngine;

namespace App.Live
{
	public class LuckGauge : MonoBehaviour
	{
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		[SerializeField]
		private Sprite _normalGauge;

		[SerializeField]
		private SpriteRenderer _rushGauge;

		[SerializeField]
		private GameObject[] _rushEffect;

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private ParticleSystem _gaugeEffect;

		[SerializeField]
		private Vector2 _minSize;

		[SerializeField]
		private Vector2 _maxSize;

		[SerializeField]
		private float _start;

		[SerializeField]
		private float _end = 6f;

		public void Initialize()
		{
			_spriteRenderer.size = Vector2.up;
			_rushGauge.size = Vector2.up;
		}

		public void SetGauge(float normalizedValue, bool isRush = false)
		{
			if (isRush)
			{
				float num = ((normalizedValue < 0f) ? 0f : ((!(normalizedValue > 1f)) ? normalizedValue : 1f));
				float num2 = ((!(num < 0f)) ? num : 0f);
				Animator animator = _animator;
				float start = _start;
				float num3 = start + num2 * (_end - start);
				animator.Play(0, -1, 0f);
				ParticleSystem.ShapeModule shape = _gaugeEffect.shape;
				shape.position = new Vector3
				{
					x = num3 * 0.5f
				};
				shape.scale = new Vector3
				{
					x = num3,
					z = 1f
				};
				SpriteRenderer rushGauge = _rushGauge;
				Vector2 minSize = _minSize;
				Vector2 maxSize = _maxSize;
				rushGauge.size = new Vector2
				{
					x = minSize.x + (maxSize.x - minSize.x) * num2,
					y = minSize.y + (maxSize.y - minSize.y) * num2
				};
				_spriteRenderer.size = Vector2.up;
			}
			else
			{
				float num4 = ((normalizedValue < 0f) ? 0f : ((!(normalizedValue > 1f)) ? normalizedValue : 1f));
				float num5 = ((!(num4 < 0f)) ? num4 : 0f);
				SpriteRenderer spriteRenderer = _spriteRenderer;
				Vector2 minSize2 = _minSize;
				Vector2 maxSize2 = _maxSize;
				spriteRenderer.size = new Vector2
				{
					x = minSize2.x + (maxSize2.x - minSize2.x) * num5,
					y = minSize2.y + (maxSize2.y - minSize2.y) * num5
				};
				_rushGauge.size = Vector2.up;
			}
		}

		public void SetRushMode(bool isOn)
		{
			GameObject[] rushEffect = _rushEffect;
			if (rushEffect.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				rushEffect[(nint)num].SetActiveFast(isOn);
				if (num + 1L >= rushEffect.Length)
				{
					break;
				}
				num++;
			}
		}
	}
}

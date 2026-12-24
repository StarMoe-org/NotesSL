using System.Threading;
using App.Utility;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace App.UI
{
	public class UserInteractionTapEffect : MonoBehaviour
	{
		private static readonly int TAP_EFFECT_ANIMATOR_HASH = Animator.StringToHash("tap_effect");

		[SerializeField]
		private Animator _animator;

		private RectTransform? _rectTransform;

		public RectTransform RectTransform
		{
			get
			{
				RectTransform rectTransform = _rectTransform;
				if (rectTransform is null)
				{
					Transform transform = base.transform;
					rectTransform = (_rectTransform = ((transform is null) ? null : (transform as RectTransform)));
				}
				return rectTransform;
			}
		}

		public Vector2 Position
		{
			get
			{
				return RectTransform.anchoredPosition;
			}
			set
			{
				RectTransform.anchoredPosition = value;
			}
		}

		public bool Display
		{
			get
			{
				return gameObject.activeSelf;
			}
			set
			{
				gameObject.SetActiveFast(value);
			}
		}

		public async UniTask SpawnAsync(CancellationToken ct = default(CancellationToken))
		{
			_animator.Play(TAP_EFFECT_ANIMATOR_HASH);
			await _animator.UniTaskWaitForPlayUntil(0, 1f, ct);
		}
	}
}

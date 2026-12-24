using System;
using TMPro;
using UnityEngine;

namespace App.Live
{
	public class UICountInfoElement : MonoBehaviour
	{
		private static readonly int PLAY_ANIMATOR_HASH = Animator.StringToHash("Play");

		private static readonly int PLAY_NEGATIVE_ANIMATOR_HASH;

		[SerializeField]
		private Color _positiveColor;

		[SerializeField]
		private Color _negativeColor;

		[SerializeField]
		private TextMeshProUGUI _countText;

		[SerializeField]
		private Animator _animator;

		private static string _positiveFormat;

		private static string _negativeFormat;

		public bool Pause
		{
			get
			{
				return _animator.speed == 0f;
			}
			set
			{
				_animator.speed = ((!value) ? 1f : 0f);
			}
		}

		public void Reset()
		{
			Pause = false;
		}

		public void Hide()
		{
			if (gameObject.activeInHierarchy)
			{
				_animator.Play(PLAY_ANIMATOR_HASH, 0, 1f);
			}
		}

		public void Play(int num)
		{
			TextMeshProUGUI countText = _countText;
			TextMeshProUGUI countText2;
			Animator animator;
			if ((uint)num >> 31 << 31 == 0)
			{
				if (countText is null)
				{
					throw new NullReferenceException();
				}
				countText.SetText(_positiveFormat, num);
				countText2 = _countText;
				if ((uint)num >> 31 << 31 == 0)
				{
					goto IL_01b5;
				}
				countText2.color = _negativeColor;
				animator = _animator;
				if ((uint)num >> 31 << 31 == 0)
				{
					goto IL_0275;
				}
			}
			else
			{
				countText.SetText(_negativeFormat, num);
				countText2 = _countText;
				if ((uint)num >> 31 << 31 == 0)
				{
					goto IL_01b5;
				}
				countText2.color = _negativeColor;
				animator = _animator;
				if ((uint)num >> 31 << 31 == 0)
				{
					goto IL_0275;
				}
			}
			IL_02cd:
			animator.Play(PLAY_NEGATIVE_ANIMATOR_HASH, 0, 0f);
			Animator animator2 = _animator;
			IL_02fd:
			animator2.speed = 1f;
			return;
			IL_01b5:
			countText2.color = _positiveColor;
			animator = _animator;
			if ((uint)num >> 31 << 31 != 0)
			{
				goto IL_02cd;
			}
			IL_0275:
			if (animator is null)
			{
				throw new NullReferenceException();
			}
			animator.Play(PLAY_ANIMATOR_HASH, 0, 0f);
			animator2 = _animator;
			goto IL_02fd;
		}

		static UICountInfoElement()
		{
			int pLAY_NEGATIVE_ANIMATOR_HASH = Animator.StringToHash("PlayNegative");
			_positiveFormat = "+{0}";
			PLAY_NEGATIVE_ANIMATOR_HASH = pLAY_NEGATIVE_ANIMATOR_HASH;
			_negativeFormat = "{0}";
		}
	}
}

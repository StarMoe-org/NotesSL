using System;
using NaughtyAttributes;
using UnityEngine;

namespace ManualLayout
{
	public sealed class ManualHorizontalLayoutGroup : ManualLayoutGroupBase
	{
		private enum AlignmentAnchor
		{
			Center,
			Left,
			Right
		}

		[SerializeField]
		private AlignmentAnchor _horizontalAlignmentAnchor;

		protected override float _alignmentAnchor
		{
			get
			{
				AlignmentAnchor horizontalAlignmentAnchor = _horizontalAlignmentAnchor;
				if ((uint)horizontalAlignmentAnchor < 3u)
				{
					return horizontalAlignmentAnchor switch
					{
						AlignmentAnchor.Center => 0.5f, 
						AlignmentAnchor.Left => 0f, 
						_ => 1f, 
					};
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		[Button(null, EButtonEnableMode.Always)]
		public override void SetLayout()
		{
			SetLayout(Vector2Axis.X);
		}

		public void SetPadding(int left, int right)
		{
			_padding.left = left;
			_padding.right = right;
		}

		protected override float GetStartPosition(float elementsSize, float minOffset, float maxOffset)
		{
			return _horizontalAlignmentAnchor switch
			{
				AlignmentAnchor.Left => minOffset, 
				AlignmentAnchor.Center => minOffset - maxOffset + elementsSize * -0.5f, 
				AlignmentAnchor.Right => -elementsSize, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}
	}
}

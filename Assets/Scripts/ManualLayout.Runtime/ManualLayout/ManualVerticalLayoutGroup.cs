using System;
using NaughtyAttributes;
using UnityEngine;

namespace ManualLayout
{
	public sealed class ManualVerticalLayoutGroup : ManualLayoutGroupBase
	{
		private enum AlignmentAnchor
		{
			Center,
			Top,
			Bottom
		}

		[SerializeField]
		private AlignmentAnchor _verticalAlignmentAnchor;

		protected override float _alignmentAnchor
		{
			get
			{
				AlignmentAnchor verticalAlignmentAnchor = _verticalAlignmentAnchor;
				if ((uint)verticalAlignmentAnchor < 3u)
				{
					return verticalAlignmentAnchor switch
					{
						AlignmentAnchor.Center => 0.5f, 
						AlignmentAnchor.Top => 1f, 
						_ => 0f, 
					};
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		[Button(null, EButtonEnableMode.Always)]
		public override void SetLayout()
		{
			SetLayout(Vector2Axis.Y);
		}

		protected override float GetStartPosition(float elementsSize, float minOffset, float maxOffset)
		{
			return _verticalAlignmentAnchor switch
			{
				AlignmentAnchor.Top => minOffset, 
				AlignmentAnchor.Center => minOffset - maxOffset + elementsSize * -0.5f, 
				AlignmentAnchor.Bottom => -elementsSize, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}
	}
}

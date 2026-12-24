using System;
using UnityEngine;

namespace App.Live
{
	[Serializable]
	public struct Trapezium
	{
		[SerializeField]
		private Vector3 _topLeft;

		[SerializeField]
		private Vector3 _topRight;

		[SerializeField]
		private Vector3 _bottomLeft;

		[SerializeField]
		private Vector3 _bottomRight;

		public Vector3 TopLeft
		{
			get
			{
				return _topLeft;
			}
			set
			{
				_topLeft = value;
			}
		}

		public Vector3 TopRight
		{
			get
			{
				return _topRight;
			}
			set
			{
				_topRight = value;
			}
		}

		public Vector3 BottomLeft
		{
			get
			{
				return _bottomLeft;
			}
			set
			{
				_bottomLeft = value;
			}
		}

		public Vector3 BottomRight
		{
			get
			{
				return _bottomRight;
			}
			set
			{
				_bottomRight = value;
			}
		}
	}
}

using System;
using UnityEngine;

namespace App.Live
{
	[Serializable]
	public struct NoteLineMeshUnitParam
	{
		[SerializeField]
		private bool _isShow;

		[SerializeField]
		private float _currentViewProgress;

		[SerializeField]
		private float _currentProgress;

		[SerializeField]
		private float _currentLanePoint;

		[SerializeField]
		private Vector3 _left;

		[SerializeField]
		private Vector3 _right;

		[SerializeField]
		private int _fromTimeMs;

		[SerializeField]
		private int _toTimeMs;

		public float CurrentViewProgress
		{
			get
			{
				return _currentViewProgress;
			}
			set
			{
				_currentViewProgress = value;
			}
		}

		public float CurrentProgress
		{
			get
			{
				return _currentProgress;
			}
			set
			{
				_currentProgress = value;
			}
		}

		public float CurrentLanePoint
		{
			get
			{
				return _currentLanePoint;
			}
			set
			{
				_currentLanePoint = value;
			}
		}

		public Vector3 Left
		{
			get
			{
				return _left;
			}
			set
			{
				_left = value;
			}
		}

		public Vector3 Right
		{
			get
			{
				return _right;
			}
			set
			{
				_right = value;
			}
		}

		public int FromTimeMs
		{
			get
			{
				return _fromTimeMs;
			}
			set
			{
				_fromTimeMs = value;
			}
		}

		public int ToTimeMs
		{
			get
			{
				return _toTimeMs;
			}
			set
			{
				_toTimeMs = value;
			}
		}
	}
}

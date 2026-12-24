using UnityEngine;

namespace DG.Tweening.Plugins.Options
{
	public struct PathOptions : IPlugOptions
	{
		public PathMode mode;

		public OrientType orientType;

		public AxisConstraint lockPositionAxis;

		public AxisConstraint lockRotationAxis;

		public bool isClosedPath;

		public Vector3 lookAtPosition;

		public Transform lookAtTransform;

		public float lookAhead;

		public bool hasCustomForwardDirection;

		public Quaternion forward;

		public bool useLocalPosition;

		public Transform parent;

		public bool isRigidbody;

		public bool isRigidbody2D;

		public bool stableZRotation;

		internal Quaternion startupRot;

		internal float startupZRot;

		internal bool addedExtraStartWp;

		internal bool addedExtraEndWp;

		public void Reset()
		{
			mode = PathMode.Ignore;
			orientType = OrientType.None;
			lockPositionAxis = AxisConstraint.None;
			lockRotationAxis = AxisConstraint.None;
			isClosedPath = false;
			Vector3 zero = Vector3.zero;
			lookAtTransform = null;
			lookAtPosition = zero;
			lookAhead = 0f;
			hasCustomForwardDirection = false;
			Quaternion identity = Quaternion.identity;
			parent = null;
			useLocalPosition = false;
			forward = identity;
			isRigidbody = false;
			isRigidbody2D = false;
			stableZRotation = false;
			Quaternion identity2 = Quaternion.identity;
			startupZRot = 0f;
			addedExtraStartWp = false;
			addedExtraEndWp = false;
			startupRot = identity2;
		}
	}
}

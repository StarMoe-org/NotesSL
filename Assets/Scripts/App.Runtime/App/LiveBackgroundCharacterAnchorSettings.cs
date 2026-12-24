using System;
using UnityEngine;

namespace App
{
	[Serializable]
	[CreateAssetMenu(fileName = "LiveBackgroundCharacterAnchors", menuName = "LiveBackground/CameraAnchorSettings")]
	public class LiveBackgroundCharacterAnchorSettings : ScriptableObject
	{
		[Serializable]
		public class TransformData
		{
			public Vector3 Position;

			public Vector3 Rotation;

			public Vector3 Scale = Vector3.one;
		}

		[SerializeField]
		private TransformData[] _anchors;

		public TransformData[] Anchors => _anchors;
	}
}

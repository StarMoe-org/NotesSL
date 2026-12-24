using UnityEngine;

namespace App.Live.Background
{
	public class LiveBackgroundCharacterAnchors : MonoBehaviour, ICharacterCameraAnchors
	{
		[SerializeField]
		private Transform _faceAnchor;

		[SerializeField]
		private Transform _bodyAnchor;

		[SerializeField]
		private Transform[] _additionalAnchors;

		public Transform FaceAnchor => _faceAnchor;

		public Transform BodyAnchor => _bodyAnchor;

		public Transform[] AdditionalAnchors => _additionalAnchors;

		public void SetFaceAnchor(Transform faceAnchor)
		{
			_faceAnchor = faceAnchor;
		}

		public void SetBodyAnchor(Transform bodyAnchor)
		{
			_bodyAnchor = bodyAnchor;
		}

		public void SetAdditionalAnchor(Transform[] additiveAnchors)
		{
			_additionalAnchors = additiveAnchors;
		}
	}
}

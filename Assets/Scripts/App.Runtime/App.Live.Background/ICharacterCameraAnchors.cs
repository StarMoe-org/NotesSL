using UnityEngine;

namespace App.Live.Background
{
	public interface ICharacterCameraAnchors
	{
		Transform FaceAnchor { get; }

		Transform BodyAnchor { get; }

		Transform[] AdditionalAnchors { get; }
	}
}

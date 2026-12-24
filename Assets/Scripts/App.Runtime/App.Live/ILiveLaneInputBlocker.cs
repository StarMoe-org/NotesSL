using UnityEngine;

namespace App.Live
{
	public interface ILiveLaneInputBlocker
	{
		bool IsBlocked(Vector2 screenPosition);
	}
}

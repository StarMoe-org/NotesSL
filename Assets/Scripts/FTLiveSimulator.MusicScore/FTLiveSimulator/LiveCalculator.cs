using System;
using UnityEngine;

namespace FTLiveSimulator
{
	public static class LiveCalculator
	{
		public static Vector2 EarlyVector2Lerp(Vector2 a, Vector2 b, float t, bool isClamp = true)
		{
			float num = ((!(t < 0f)) ? ((!isClamp) ? ((!((t < 0f) & isClamp)) ? t : 0f) : ((t > 1f) ? 1f : t)) : ((!((t < 0f) & isClamp)) ? t : 0f));
			return new Vector2
			{
				x = a.x + (b.x - a.x) * num,
				y = a.y + (b.y - a.y) * num
			};
		}

		public static Vector3 EarlyVector3Lerp(Vector3 a, Vector3 b, float t, bool isClamp = true)
		{
			float num = ((!(t < 0f)) ? ((!isClamp) ? ((!((t < 0f) & isClamp)) ? t : 0f) : ((t > 1f) ? 1f : t)) : ((!((t < 0f) & isClamp)) ? t : 0f));
			return new Vector3
			{
				x = a.x + (b.x - a.x) * num,
				y = a.y + (b.y - a.y) * num,
				z = a.z + (b.z - a.z) * num
			};
		}

		public static float GetNoteLineTypeEasing(float t, NoteLineEaseType noteLineEaseType)
		{
			return noteLineEaseType switch
			{
				NoteLineEaseType.Linear => t, 
				NoteLineEaseType.EaseIn => (2f - t) * t, 
				NoteLineEaseType.EaseOut => t * t, 
				_ => throw new ArgumentOutOfRangeException("noteLineEaseType", noteLineEaseType, null), 
			};
		}
	}
}

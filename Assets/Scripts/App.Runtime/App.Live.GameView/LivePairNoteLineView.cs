using System;
using UnityEngine;

namespace App.Live.GameView
{
	public class LivePairNoteLineView : LiveViewElementBase
	{
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		private Vector3 _spawnPosition;

		private Vector3 _judgementPosition;

		private float _judgementPosViewWidth;

		public void Setup(Vector3 spawnPosition, Vector3 judgementPosition, float judgementPosViewWidth)
		{
			_spawnPosition = spawnPosition;
			_judgementPosition = judgementPosition;
			_judgementPosViewWidth = judgementPosViewWidth;
		}

		public void SetProgress(float viewProgress)
		{
			SpriteRenderer spriteRenderer = _spriteRenderer;
			if (spriteRenderer is null)
			{
				throw new NullReferenceException();
			}
			float z = _judgementPosition.z;
			float judgementPosViewWidth = _judgementPosViewWidth;
			float z2 = _spawnPosition.z;
			float x = _spawnPosition.x;
			float y = _spawnPosition.y;
			float x2 = _judgementPosition.x;
			float y2 = _judgementPosition.y;
			Vector2 size = spriteRenderer.size;
			spriteRenderer.size = new Vector2
			{
				x = judgementPosViewWidth * viewProgress,
				y = size.y
			};
			transform.localPosition = new Vector3
			{
				x = x + (x2 - x) * ((viewProgress < 0f) ? 0f : ((!(viewProgress > 1f)) ? viewProgress : 1f)),
				y = y + (y2 - y) * ((viewProgress < 0f) ? 0f : ((!(viewProgress > 1f)) ? viewProgress : 1f)),
				z = z2 + ((viewProgress < 0f) ? 0f : ((!(viewProgress > 1f)) ? viewProgress : 1f)) * (z - z2)
			};
		}
	}
}

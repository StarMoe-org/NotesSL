using FTLiveSimulator;
using UnityEngine;

namespace App.Live.GameView
{
	public class LiveBarLineView : LiveViewElementBase
	{
		[SerializeField]
		private float _viewProgress;

		[SerializeField]
		private SpriteRenderer _renderer;

		private bool _dirty;

		private float _width;

		private float _laneCenter;

		private Vector3 _liveNoteSpawnRoot;

		private IReadOnlyLiveNoteJudgementRoot _liveNoteJudgementRoot;

		public void Initialize(float noteOneUnitWidth, Vector3 liveNoteSpawnRoot, IReadOnlyLiveNoteJudgementRoot liveNoteJudgementRoot)
		{
			_liveNoteJudgementRoot = liveNoteJudgementRoot;
			_liveNoteSpawnRoot = liveNoteSpawnRoot;
			int laneCount = liveNoteJudgementRoot.LaneCount;
			SpriteRenderer renderer = _renderer;
			_width = (float)laneCount * noteOneUnitWidth;
			Vector2 size = renderer.size;
			renderer.size = new Vector2
			{
				x = (float)laneCount * noteOneUnitWidth,
				y = size.y
			};
		}

		public void SetViewProgress(float progress)
		{
			_viewProgress = progress;
			_dirty = true;
		}

		public void UpdateView()
		{
			if (_dirty)
			{
				IReadOnlyLiveNoteJudgementRoot liveNoteJudgementRoot = _liveNoteJudgementRoot;
				float viewProgress = _viewProgress;
				Vector3 vector = LiveCalculator.EarlyVector3Lerp(_liveNoteSpawnRoot, liveNoteJudgementRoot.GetNoteJudgementPosition(_laneCenter), viewProgress, isClamp: false);
				float x = Vector3.one.x;
				float y = Vector3.one.y;
				float z = Vector3.one.z;
				transform.localPosition = new Vector3
				{
					y = vector.y
				};
				transform.localScale = new Vector3
				{
					x = viewProgress * x,
					y = viewProgress * y,
					z = viewProgress * z
				};
				_dirty = false;
			}
		}
	}
}

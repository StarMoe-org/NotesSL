using System.Collections.Generic;
using UnityEngine;

namespace App.Live
{
	public sealed class LiveLaneInputBlockAreaRegistry : ILiveLaneInputBlocker
	{
		private struct Entry
		{
			public Canvas Canvas;

			public LiveLaneInputBlockArea[] Areas;
		}

		private readonly List<Entry> _entries = new List<Entry>(2);

		public void Register(Canvas canvas, LiveLaneInputBlockArea[] areas)
		{
			if (canvas == null)
			{
				Debug.LogError("LiveLaneInputBlockArea の登録に使う Canvas が未配線です");
			}
			else
			{
				if (areas == null || areas.Length == 0)
				{
					return;
				}
				List<Entry> entries = _entries;
				for (int num = 0; num < entries.Count; num++)
				{
					if (entries[num].Canvas == canvas)
					{
						return;
					}
					entries = _entries;
				}
				if (areas.Length >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						LiveLaneInputBlockArea liveLaneInputBlockArea = areas[(nint)num2];
						string message;
						Behaviour context;
						if (!(liveLaneInputBlockArea == null))
						{
							if (liveLaneInputBlockArea.IsValid)
							{
								if (num3 + 1 >= areas.Length)
								{
									break;
								}
								num2++;
								num3++;
								continue;
							}
							message = "LiveLaneInputBlockArea の Graphic と RectTransform がどちらも未配線です: " + liveLaneInputBlockArea.name;
							context = liveLaneInputBlockArea;
						}
						else
						{
							message = "LiveLaneInputBlockArea の配列に未配線の要素があります: " + canvas.name;
							context = canvas;
						}
						Debug.LogError(message, context);
						return;
					}
					entries = _entries;
				}
				entries.Add(new Entry
				{
					Canvas = canvas,
					Areas = areas
				});
			}
		}

		public bool IsBlocked(Vector2 screenPosition)
		{
			int count = _entries.Count;
			if (count >= 1)
			{
				int num = 0;
				while (true)
				{
					Entry entry = _entries[num];
					if (!(entry.Canvas == null))
					{
						Camera eventCamera = GetEventCamera(entry.Canvas);
						if (entry.Areas.Length >= 1)
						{
							long num2 = 0L;
							while (true)
							{
								LiveLaneInputBlockArea liveLaneInputBlockArea = entry.Areas[(nint)num2];
								if (!(liveLaneInputBlockArea == null) && liveLaneInputBlockArea.Contains(screenPosition, eventCamera))
								{
									return true;
								}
								if (num2 + 1L >= entry.Areas.Length)
								{
									break;
								}
								num2++;
							}
						}
					}
					if (num + 1 == count)
					{
						break;
					}
					num++;
				}
				return false;
			}
			return false;
		}

		private static Camera GetEventCamera(Canvas canvas)
		{
			if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				return canvas.worldCamera;
			}
			return null;
		}
	}
}

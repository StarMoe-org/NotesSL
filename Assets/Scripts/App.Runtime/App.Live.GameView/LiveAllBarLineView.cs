using System;
using System.Collections.Generic;
using App.LiveBase;
using FTLiveSimulator;
using UnityEngine;

namespace App.Live.GameView
{
	public class LiveAllBarLineView : MonoBehaviour
	{
		[SerializeField]
		private LiveBarLineViewContainer _container;

		private IReadOnlyList<int> _barLineMsList;

		private float _beforePlayingTimeMs;

		private readonly List<LiveBarLineView> _activeBarLineViewList = new List<LiveBarLineView>();

		private bool _enabled;

		public void Initialize(float noteOneUnitWidth, Vector3 liveNoteSpawnRoot, IReadOnlyLiveNoteJudgementRoot liveNoteJudgementRoot, IReadOnlyNoteSettings noteSettings, IReadOnlyLiveMusicScore musicScore)
		{
			_enabled = true;
			_barLineMsList = musicScore.BarLineTimeMsList;
			UpdateNoteSpeed(noteSettings);
			_container.BeforeInitialize(noteOneUnitWidth, liveNoteSpawnRoot, liveNoteJudgementRoot);
			_container.Initialize();
			_activeBarLineViewList.Clear();
		}

		public void UpdateNoteSpeed(IReadOnlyNoteSettings noteSettings)
		{
			_beforePlayingTimeMs = NoteBeforePlayingTimeGetter.GetNoteDisplayOffsetTimeMs(noteSettings);
		}

		public void UpdateFrame(IReadOnlyLiveFrameResult liveFrameResult)
		{
			if (!_enabled)
			{
				return;
			}
			IReadOnlyMusicScorePosition simulatePosition = liveFrameResult.ExecutorFrameResult.GetSimulatePosition();
			int timeMs = simulatePosition.TimeMs;
			int bar = simulatePosition.Bar;
			int count = _barLineMsList.Count;
			int count2 = _activeBarLineViewList.Count;
			int num2;
			if (bar + 1 < count)
			{
				int num = bar + 1;
				num2 = 0;
				while (true)
				{
					int num3 = _barLineMsList[num];
					if (_beforePlayingTimeMs + (float)timeMs < (float)num3)
					{
						break;
					}
					LiveBarLineView liveBarLineView;
					if (num2 < count2)
					{
						liveBarLineView = _activeBarLineViewList[num2];
						num2++;
					}
					else
					{
						liveBarLineView = _container.Rent();
						_activeBarLineViewList.Add(liveBarLineView);
						liveBarLineView.SetActive(isActive: true);
					}
					float beforePlayingTimeMs = _beforePlayingTimeMs;
					float num4 = (beforePlayingTimeMs + (float)timeMs - (float)num3) / beforePlayingTimeMs;
					float num5 = 0f;
					float num6 = num4;
					uint num7 = (uint)BitConverter.SingleToInt32Bits(num6);
					uint num8 = (uint)BitConverter.SingleToInt32Bits(num5);
					liveBarLineView.SetViewProgress(LiveGameCurveUtility.ConvertNoteViewProgress((num6 == num5) ? BitConverter.Int32BitsToSingle((int)(num7 & num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num8 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num8)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num7)) : ((!(num6 > num5)) ? num5 : num6)))))));
					liveBarLineView.UpdateView();
					if (num + 1 == count)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				num2 = 0;
			}
			if (count2 + -1 < num2)
			{
				return;
			}
			int num9 = count2 + -1;
			while (true)
			{
				LiveBarLineView liveBarLineView2 = _activeBarLineViewList[num9];
				liveBarLineView2.SetActive(isActive: false);
				_container.Return(liveBarLineView2);
				_activeBarLineViewList.RemoveAt(num9);
				if (num9 + -1 < num2)
				{
					break;
				}
				num9 += -1;
			}
		}

		private void ReturnAllActiveBarLines()
		{
			int num = _activeBarLineViewList.Count;
			if (num + -1 < 0)
			{
				return;
			}
			while (true)
			{
				LiveBarLineView liveBarLineView = _activeBarLineViewList[num + -1];
				liveBarLineView.SetActive(isActive: false);
				_container.Return(liveBarLineView);
				_activeBarLineViewList.RemoveAt(num + -1);
				if (num + -1 <= 0)
				{
					break;
				}
				num += -1;
			}
		}

		public void SetEnabled(bool isEnabled)
		{
			_enabled = isEnabled;
			if (!isEnabled)
			{
				ReturnAllActiveBarLines();
			}
		}
	}
}
